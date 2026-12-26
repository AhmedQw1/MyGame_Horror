using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>What the car is doing. The driver only has the wheel in Drive.</summary>
    public enum Gear : byte { Parked, Glide, Drive, Park, Leave }

    /// <summary>
    /// The crew's car. The computer of the driver moves it, everyone else follows. There is no physics engine behind it: it knows the road,
    /// feels the ground under each wheel and bounces off trees, so it can never roll over or fall through the world.
    /// </summary>
    [DefaultExecutionOrder(-20)]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Van : NetworkBehaviour
    {
        public static Van Instance { get; private set; }
        public Transform shell, column, wheel; public Transform[] wheels, doors, seats, exits; public Light head, cabin; public Renderer body; public int headSlot, tailSlot; public float wheelRadius = 0.396f;
        public const float Top = 15.5f, Base = 2.37f, /* nobody drives back further than this: a fallen tree lies across the road */ Back = -47f; public const int Driver = 0;

        public readonly NetworkVariable<Gear> Mode = new NetworkVariable<Gear>();
        /// <summary>Who sits where: four bits each, the player's number plus one.</summary>
        public readonly NetworkVariable<ushort> Seats = new NetworkVariable<ushort>();
        /// <summary>1 lights, 2 engine, 4 cabin lamp, and from 16 on one bit for each open door.</summary>
        public readonly NetworkVariable<byte> Look = new NetworkVariable<byte>(5);
        readonly NetworkVariable<sbyte> steer = new NetworkVariable<sbyte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        readonly NetworkVariable<bool> brake = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        /// <summary>Meters per second, forward is positive. The same on every computer.</summary>
        public float Speed { get; private set; }
        /// <summary>How far along the road it is, in meters.</summary>
        public float Along { get; private set; }
        /// <summary>How hard you are pressed forward and to the side right now.</summary>
        public Vector2 Pull { get; private set; }
        public float SteerAngle => turnNow; /* only for the tests: how far the front wheels stand to the side */ public static float? TestTurn; public void TestPlace(Vector3 at, float facing) { PlaceRpc(at, facing, 0); transform.SetPositionAndRotation(at, Quaternion.Euler(0, facing, 0)); } public bool Lights => (Look.Value & 1) != 0; public bool Running => (Look.Value & 2) != 0; public bool Braking => brake.Value;
        /// <summary>The headlights go out for a moment.</summary>
        public float DarkUntil { get; set; }

        // owner
        Vector3 pos; float yaw, v, angle, tiltX, tiltZ, high, stuck, hitAt; bool mine; int path; Vector2 pedals;
        // everyone
        Vector3 last; float lastSpeed, lastYaw, turnNow, roll, sway, swayV, lean, leanV, bump, yardly = 1f, headReach = 1f, headPower, cabinPower, swing; readonly float[] open = new float[4]; AudioSource engine, tires, idle; Material headMat, tailMat; Color headGlow, tailGlow; Quaternion wheelRest;

        void Awake()
        {
            Instance = this; headPower = head.intensity; cabinPower = cabin.intensity; var m = body.materials; headMat = m[headSlot]; tailMat = m[tailSlot]; headGlow = headMat.GetColor("_EmissionColor"); tailGlow = tailMat.GetColor("_EmissionColor"); wheelRest = wheel.localRotation; last = transform.position; lastYaw = transform.eulerAngles.y;
        }
        public override void OnDestroy() { base.OnDestroy(); if (Instance == this) Instance = null; }
        public override void OnNetworkSpawn() { engine = Sfx.Endless(gameObject, "engine", 0f); idle = Sfx.Endless(gameObject, "engine_idle", 0f); tires = Sfx.Endless(gameObject, "tires", 0f); NetworkObject.DontDestroyWithOwner = true; }

        // ---------- seats ----------

        public int SeatOf(PlayerAvatar p) { if (!IsSpawned) return -1; int n = p.Number.Value + 1; for (int i = 0; i < 4; i++) if ((Seats.Value >> (i * 4) & 15) == n) return i; return -1; }
        public PlayerAvatar At(int seat) { int n = (Seats.Value >> (seat * 4) & 15) - 1; if (n >= 0) foreach (var p in PlayerAvatar.Players) if (p.Number.Value == n) return p; return null; }
        public int Riders { get { int n = 0; for (int i = 0; i < 4; i++) if ((Seats.Value >> (i * 4) & 15) != 0) n++; return n; } }
        void Set(int seat, int number) => Seats.Value = (ushort)(Seats.Value & ~(15 << (seat * 4)) | number << (seat * 4));
        public void ServerSeat(PlayerAvatar p, int seat = -1)
        {
            int was = SeatOf(p); if (seat < 0) for (int i = 1; i <= 4 && seat < 0; i++) if ((Seats.Value >> (i % 4 * 4) & 15) == 0) seat = i % 4; if (seat < 0 || (Seats.Value >> (seat * 4) & 15) != 0) return; if (was >= 0) Set(was, 0); Set(seat, p.Number.Value + 1); if (seat == Driver) ServerOwner(p.OwnerClientId);
        }
        public void ServerEmpty(PlayerAvatar p) { int was = SeatOf(p); if (was >= 0) Set(was, 0); }
        public void ServerEmpty() => Seats.Value = 0;
        /// <summary>Everyone changes places and somebody gets the wheel, just by chance.</summary>
        public void ServerShuffle()
        {
            var all = new System.Collections.Generic.List<PlayerAvatar>(PlayerAvatar.Players); for (int i = all.Count - 1; i > 0; i--) { int k = Random.Range(0, i + 1); (all[i], all[k]) = (all[k], all[i]); } Seats.Value = 0; for (int i = 0; i < all.Count && i < 4; i++) Set(i, all[i].Number.Value + 1); if (all.Count > 0) ServerOwner(all[0].OwnerClientId);
        }
        void ServerOwner(ulong id) { graceUntil = Time.time + 1.5f; if (NetworkObject.OwnerClientId != id) NetworkObject.ChangeOwnership(id); }
        /// <summary>The server takes the car back, for everything that happens without a driver.</summary>
        public void ServerTake() => ServerOwner(NetworkManager.ServerClientId);
        public void ServerDoors(int bits) => Look.Value = (byte)(Look.Value & 15 | bits << 4);
        public void ServerLook(bool lights, bool engineOn, bool lamp) => Look.Value = (byte)(Look.Value & 240 | (lights ? 1 : 0) | (engineOn ? 2 : 0) | (lamp ? 4 : 0));
        /// <summary>The server puts the car somewhere else.</summary>
        public void ServerPlace(Vector3 at, float facing, float speed) { graceUntil = Time.time + 2.5f; PlaceRpc(at, facing, speed); }
        [Rpc(SendTo.Owner)] void PlaceRpc(Vector3 at, float facing, float speed) { pos = at; yaw = facing; v = speed; angle = 0; path = 0; mine = true; Along = Road.Near(at); Sit(1f); }

        // ---------- the computer that drives ----------

        /// <summary>For pictures in the editor.</summary>
        public void Place(Vector3 at, Quaternion turn) => transform.SetPositionAndRotation(at, turn);

        static float Height(Vector3 p, ref float s) { if (p.z > Road.Gate.z - 0.4f) return 0f; s = Road.Near(p, s); var c = Road.At(s, out var t); return c.y + Road.Ground(s, Vector3.Dot(p - c, t * Vector3.right)); }

        void Drive(float dt)
        {
            if (!mine) { mine = true; pos = transform.position; yaw = transform.eulerAngles.y; v = Speed; Along = Road.Near(pos); Sit(1f); }
            var mode = Mode.Value; var me = PlayerAvatar.Local; bool wheelMan = me != null && me.Seat == Driver; float want = 0, gas = 0; bool stop = false;
            if (mode == Gear.Drive && wheelMan) { pedals = Running ? me.Pedals : new Vector2(me.Pedals.x, 0); want = Mathf.Sign(pedals.x) * Mathf.Pow(Mathf.Abs(pedals.x), 1.4f) * Mathf.Lerp(31f, 4.6f, Mathf.Pow(Mathf.Clamp01(Mathf.Abs(v) / Top), 0.6f)); gas = pedals.y; }
            else if (mode == Gear.Glide || mode == Gear.Drive) { want = Aim(Road.At(Along + 7f + v * 0.7f, Road.Lane, out _)); gas = v < 11f ? 1f : -0.1f; }
            else if (mode == Gear.Park) (want, gas) = Parking();
            else if (mode == Gear.Leave) { if (pos.z > Road.Gate.z - 6f) want = Aim(new Vector3(Road.Gate.x, 0, Road.Gate.z - 12f)); else want = Aim(Road.At(Along - 9f - v * 0.7f, -Road.Lane, out _)); gas = v < 12f ? 1f : 0f; }
            else { v = Mathf.MoveTowards(v, 0, dt * 9f); stop = Mathf.Abs(v) > 0.2f; }
            if (mode == Gear.Park && v < 0) v = 0; { float gap = Mathf.Abs(want - angle), quick = Mathf.Lerp(62f, 20f, Mathf.Clamp01(Mathf.Abs(v) / Top)); angle = Mathf.MoveTowards(angle, want, dt * (mode == Gear.Drive && wheelMan ? quick * Mathf.Clamp(gap / 6f, 0.25f, 1f) : Mathf.Lerp(85f, 40f, Mathf.Abs(v) / Top))); } float side = pos.z > Road.Gate.z ? 0 : Road.Side(pos, Along); bool rough = Mathf.Abs(side) > Road.Half + 0.45f && Along < Road.District;
            if (gas > 0) v += (v < -0.3f ? 9f : 4.7f * Mathf.Clamp01(1.08f - v / (rough ? 8.5f : Top))) * gas * dt; else if (gas < 0) { if (v > 0.4f) { v = Mathf.Max(0, v + 10.5f * gas * dt); stop = true; } else if (mode == Gear.Park) { v = Mathf.MoveTowards(v, 0, 2f * dt); stop = true; } else v = Mathf.Max(-4.2f, v + 3.4f * gas * dt); }
            v -= v * (0.045f + (rough ? 0.2f : 0)) * dt + Mathf.Sign(v) * Mathf.Min(Mathf.Abs(v), (gas == 0 ? 0.75f : 0.1f) * dt);
            // The tires only hold so much. Turn too sharply and it slides wide.
            float rate = v * Mathf.Tan(angle * Mathf.Deg2Rad) / Base, hold = (rough ? 4.6f : 7.2f) / Mathf.Max(1f, Mathf.Abs(v)); rate = Mathf.Clamp(rate, -hold, hold); yaw += rate * Mathf.Rad2Deg * dt; pos += Quaternion.Euler(0, yaw, 0) * Vector3.forward * v * dt;
            if (mode != Gear.Parked) Hit(gas); Along = Road.Near(pos, Along); Sit(1f - Mathf.Exp(-13f * dt)); transform.SetPositionAndRotation(new Vector3(pos.x, high, pos.z), Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(tiltX, 0, tiltZ));
            sbyte st = (sbyte)Mathf.RoundToInt(angle * 3f); if (Mathf.Abs(st - steer.Value) > 2 || st == 0 && steer.Value != 0) steer.Value = st; if (brake.Value != stop) brake.Value = stop;
            // Wedged between two trees: put back onto the road.
            if (mode == Gear.Drive && Mathf.Abs(gas) > 0.4f && Mathf.Abs(v) < 0.5f && Running) stuck += dt; else stuck = 0; if (stuck > 3.2f && pos.z < Road.Gate.z - 2f) { stuck = 0; pos = Road.At(Along, Road.Lane, out var t); yaw = t.eulerAngles.y; v = 0; angle = 0; Sit(1f); }
        }

        float Aim(Vector3 to) { var d = to - pos; return Mathf.Clamp(Mathf.DeltaAngle(yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg) * 1.35f, -33f, 33f); }

        /// <summary>Through the gate and to its place in the yard.</summary>
        public static readonly Vector3 Spot = new Vector3(-6.4f, 0, -27.2f); static readonly Vector3[] way = { new Vector3(-9f, 0, -44f), new Vector3(-9.1f, 0, -35.4f), new Vector3(-8.2f, 0, -30.6f), new Vector3(-6.0f, 0, -25.6f) };
        (float, float) Parking() { while (path < way.Length - 1 && pos.z > way[path].z - 1.6f) path++; float left = way[way.Length - 1].z - 1.9f - pos.z, want = left < 0.05f ? 0 : Mathf.Clamp(Mathf.Sqrt(left * 2.1f), 0.5f, pos.z > -52f ? 4.2f : 9f); return (Aim(way[path]), v > want + 0.15f ? -Mathf.Clamp01((v - want) * 0.6f) : want <= 0 ? -1f : Mathf.Clamp01((want - v) * 0.5f)); }
        public bool Stopped => Mathf.Abs(Speed) < 0.12f;

        void Sit(float k)
        {
            var q = Quaternion.Euler(0, yaw, 0); float s = Along; float H(float x, float z) => Height(pos + q * new Vector3(x, 0, z), ref s); float a = H(-0.75f, 1.13f), b = H(0.75f, 1.13f), c = H(-0.75f, -1.24f), d = H(0.75f, -1.24f);
            high = Mathf.Lerp(high, (a + b + c + d) / 4, k); tiltX = Mathf.Lerp(tiltX, -Mathf.Atan2((a + b - c - d) / 2, Base) * Mathf.Rad2Deg, k); tiltZ = Mathf.Lerp(tiltZ, -Mathf.Atan2((a + c - b - d) / 2, 1.5f) * Mathf.Rad2Deg, k);
        }

        /// <summary>
        /// How strong the headlights may be, from 0 to 1. Light gets four times as strong at half the way, so a post right in front of the car was
        /// a white hole in the picture. The eyes get used to it: the closest thing in the beam says how much is left.
        /// </summary>
        float HeadReach()
        {
            Vector3 at = head.transform.position, f = head.transform.forward; f.y = 0; f.Normalize(); var r = new Vector3(f.z, 0, -f.x); float best = 99f;
            for (int i = -2; i <= 2; i++) { var way = Quaternion.AngleAxis(i * 15f, Vector3.up) * f; if (Physics.Raycast(at, way, out var hit, 12f, ~(1 << 2), QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(transform)) best = Mathf.Min(best, hit.distance * (1f + 0.22f * i * i)); }
            if (OpenAir.Instance != null && at.z < Road.Gate.z + 4f) foreach (var t in OpenAir.Instance.woods.trunks) { float x = t.x - at.x, z = t.z - at.z; if (x * x + z * z > 150f) continue; float ahead = x * f.x + z * f.z, aside = Mathf.Abs(x * r.x + z * r.z) - t.y; if (ahead < 0.05f) continue; aside = Mathf.Max(0, aside) / ahead; if (aside < 1.1f) best = Mathf.Min(best, ahead * (1f + aside * aside * 2.2f)); }
            float s = Along + 2.5f, d = Road.Tunnel - s; if (d > 0 && d < 24f && Mathf.Abs(Road.Side(transform.position, Along)) > Road.TunnelWall - 1f) best = Mathf.Min(best, Mathf.Max(0.3f, d - Road.BankFoot + 2f));
            best = Mathf.Max(0.35f, best); return Mathf.Clamp(best * best / 120f, 0.008f, 1f);
        }

        /// <summary>For the test: lets the car roll on without a driver and says how deep it got into the railway bank and how far it came.</summary>
        public float TryDrive(float from, float side, int way, float aim, out float far)
        {
            var (p0, yaw0, v0, a0, m0) = (pos, yaw, v, Along, transform.position); float deep = 0; var start = Road.At(from, side, out var t); pos = start; yaw = t.eulerAngles.y + (way > 0 ? 0 : 180) + aim; v = 9f;
            for (int i = 0; i < 260; i++) { pos += Quaternion.Euler(0, yaw, 0) * Vector3.forward * 0.2f; v = 9f; Along = Road.Near(pos); Hit(1f); foreach (float k in new[] { -2.2f, 0f, 2.2f }) { var c = pos + Quaternion.Euler(0, yaw, 0) * Vector3.forward * k; float s = Road.Near(c), d = Mathf.Abs(s - Road.Tunnel), a = Mathf.Abs(Road.Side(c, s)); if (d < Road.BankFoot && a > Road.TunnelWall) deep = Mathf.Max(deep, Mathf.Min(Road.BankFoot - d, a - Road.TunnelWall)); } }
            far = Mathf.Abs(Road.Near(pos) - from); (pos, yaw, v, Along) = (p0, yaw0, v0, a0); return deep;
        }

        /// <summary>Trees, posts and walls. The car is three circles in a row.</summary>
        void Hit(float gas)
        {
            var f = Quaternion.Euler(0, yaw, 0) * Vector3.forward; float hard = 0; Vector3 push = default;
            void Out(Vector3 n, float deep) { float into = -Vector3.Dot(f * v, n); push += n * deep; if (into > 0.5f) { hard = Mathf.Max(hard, into); v *= Mathf.Lerp(1f, -0.22f, into / Mathf.Max(0.1f, Mathf.Abs(v))); } }
            if (OpenAir.Instance != null && pos.z < Road.Gate.z + 4f) foreach (var t in OpenAir.Instance.woods.trunks) { float dx = t.x - pos.x, dz = t.z - pos.z; if (dx * dx + dz * dz > 14f) continue; for (int i = -1; i <= 1; i++) { var c = pos + f * i * 1.32f; var n = new Vector3(c.x - t.x, 0, c.z - t.z); float gap = n.magnitude - 0.97f - t.y; if (gap < 0) Out(n.normalized, -gap); } }
            // The railway bank: one way leads through it, and that is the tunnel. Beside it the car stops at the foot of the hill.
            if (Mathf.Abs(Along - Road.Tunnel) < 22f) { Road.At(Along, out var way); Vector3 on = way * Vector3.forward, right = way * Vector3.right; float here = Road.Side(pos, Along); for (int i = -1; i <= 1; i++) { float ds = Along - Road.Tunnel + Vector3.Dot(f, on) * i * 1.32f, side = here + Vector3.Dot(f, right) * i * 1.32f, along = Road.BankFoot + 1f - Mathf.Abs(ds), across = Mathf.Abs(side) - (Road.TunnelWall - 1.1f); if (along <= 0 || across <= 0) continue; if (along < across + 1.5f) Out(on * Mathf.Sign(ds), along); else Out(-right * Mathf.Sign(side), across); } }
            if (pos.z < Road.Gate.z - 3f) { var c = Road.At(Along, out var turn); var r = turn * Vector3.right; float side = Vector3.Dot(pos - c, r), lim = Mathf.Lerp(15f, 9f, Mathf.InverseLerp(Road.District - 20, Road.District + 20, Along)); if (Mathf.Abs(side) > lim) Out(-r * Mathf.Sign(side), Mathf.Abs(side) - lim); if (Along < Back) Out(turn * Vector3.forward, Back - Along); }
            else if (pos.z < Road.Gate.z + 3f) { float off = pos.x - Road.Gate.x; if (Mathf.Abs(off) > 1.4f) Out(Vector3.left * Mathf.Sign(off), Mathf.Abs(off) - 1.4f); }
            else foreach (float z in new[] { 2.2f, -2.2f }) { var c = pos + f * z; if (c.x < -22.6f) Out(Vector3.right, -22.6f - c.x); if (c.x > 4.6f) Out(Vector3.left, c.x - 4.6f); if (c.z > -22.6f) Out(Vector3.back, c.z + 22.6f); }
            pos += Vector3.ClampMagnitude(push, 0.6f); if (hard > 1.2f && Time.time > hitAt) { hitAt = Time.time + 0.5f; CrashRpc(Mathf.Clamp01(hard / 9f)); }
        }
        [Rpc(SendTo.Everyone)] void CrashRpc(float hard) { Sfx.At("crash", transform.position + transform.forward * 1.8f + Vector3.up, 0.35f + hard * 0.65f); swayV += hard * 20f; leanV += (Random.value - 0.5f) * hard * 28f; bump = Mathf.Max(bump, hard); if (PlayerAvatar.Local != null && PlayerAvatar.Local.Riding) PlayerAvatar.Local.Jolt(hard * 1.6f); }

        /// <summary>He is outside and wants in.</summary>
        [Rpc(SendTo.Everyone)] public void BangRpc(Vector3 from) { Sfx.At("van_bang", from + Vector3.up * 1.2f); leanV += (transform.InverseTransformPoint(from).x > 0 ? 1 : -1) * 34f; if (PlayerAvatar.Local != null && PlayerAvatar.Local.Riding) PlayerAvatar.Local.Jolt(1.4f); }
        [Rpc(SendTo.Everyone)] public void HornRpc() => Sfx.At("horn", transform.position + Vector3.up + transform.forward * 2f);

        /// <summary>The computer of the driver moves the car. The host makes sure that it never moves faster than it can.</summary>
        void Honest(float dt)
        {
            var step = transform.position - last; step.y = 0; if (Mode.Value == Gear.Parked || Time.time < graceUntil) { reserve = 70f; return; } reserve = Mathf.Min(70f, reserve + (Top + 2f) * dt) - step.magnitude; if (reserve > 0) return; Debug.LogWarning("[MonsterSuit] the car was too fast and is put back"); PlaceRpc(last, transform.eulerAngles.y, 0); graceUntil = Time.time + 2f; transform.position = last;
        }
        float reserve = 70f, graceUntil;

        // ---------- everyone ----------

        void Update()
        {
            float dt = Time.deltaTime; if (!IsSpawned || dt <= 0) return;
            // If the driver leaves the game on the way, the next one takes the wheel.
            if (IsServer && Mode.Value != Gear.Parked && Mode.Value != Gear.Park && At(Driver) == null) for (int i = 1; i < 4; i++) { var next = At(i); if (next == null) continue; ServerSeat(next, Driver); break; }
            if (IsOwner) Drive(dt); else { mine = false; if (IsServer) Honest(dt); }
            // How it moves is measured, not sent. So it looks right on every computer.
            var step = transform.position - last; last = transform.position; float now = step.magnitude > 12f ? 0 : Vector3.Dot(step, transform.forward) / dt; Speed = IsOwner ? v : Mathf.Lerp(Speed, now, 1f - Mathf.Exp(-9f * dt)); if (!IsOwner) Along = Road.Near(transform.position); float spin = Mathf.DeltaAngle(lastYaw, transform.eulerAngles.y) / dt; lastYaw = transform.eulerAngles.y; if (Mathf.Abs(spin) > 200) spin = 0;
            float push = Mathf.Clamp((Speed - lastSpeed) / dt, -12, 12); lastSpeed = Speed; Pull = Vector2.Lerp(Pull, new Vector2(-spin * Mathf.Deg2Rad * Speed, -push), 1f - Mathf.Exp(-6f * dt));
            float side = transform.position.z > Road.Gate.z ? 0 : Road.Side(transform.position, Along); bool rough = Mathf.Abs(side) > Road.Half + 0.45f; float shakeBy = Mathf.Clamp01(Mathf.Abs(Speed) / 11f) * (rough ? 1f : 0.24f); bump = Mathf.MoveTowards(bump, 0, dt * 1.6f);
            // The body hangs on soft springs above the wheels.
            swayV += ((-Pull.y * -0.36f - sway) * 46f - swayV * 8f) * dt; sway += swayV * dt; leanV += ((Pull.x * -0.38f - lean) * 42f - leanV * 7.5f) * dt; lean += leanV * dt; float t = Time.time; float n1 = Mathf.PerlinNoise(t * 7.3f, 3) - 0.5f, n2 = Mathf.PerlinNoise(t * 5.9f, 31) - 0.5f, n3 = Mathf.PerlinNoise(t * 9.1f, 77) - 0.5f; float hum = Running ? Mathf.Sin(t * 88f) * 0.0009f : 0;
            shell.localRotation = Quaternion.Euler(Mathf.Clamp(sway, -4.5f, 4.5f) + n1 * shakeBy * 2f, 0, Mathf.Clamp(lean, -5.5f, 5.5f) + n2 * shakeBy * 2.3f); shell.localPosition = new Vector3(0, n3 * shakeBy * 0.05f + hum, 0);
            turnNow = TestTurn ?? Mathf.Lerp(turnNow, steer.Value / 3f, 1f - Mathf.Exp(-14f * dt)); roll += Speed / wheelRadius * Mathf.Rad2Deg * dt; for (int i = 0; i < 4; i++) wheels[i].localRotation = Quaternion.Euler(0, i < 2 ? turnNow : 0, 0) * Quaternion.Euler(roll, 0, 0); wheel.localRotation = wheelRest * Quaternion.Euler(0, turnNow * SeatPose.Wheel, 0);
            for (int i = 0; i < 4; i++) { float want = (Look.Value >> (4 + i) & 1) != 0 ? 1f : 0f; float before = open[i]; open[i] = Mathf.MoveTowards(open[i], want, dt * (want > 0 ? 1.9f : 2.8f)); if (before == 0 && open[i] > 0) Sfx.At("van_open", doors[i].position); if (before > 0 && open[i] == 0) Sfx.At("van_shut", doors[i].position); float e = open[i] * open[i] * (3 - 2 * open[i]); doors[i].localRotation = Quaternion.Euler(0, e * (i == 0 ? 66f : i == 1 ? -66f : i == 2 ? 104f : -104f), 0); }
            bool lit = Lights && t > DarkUntil; float power = t < DarkUntil + 0.5f && Lights ? (Mathf.PerlinNoise(t * 26f, 9) > 0.45f ? 0.7f : 0.05f) : 1f; head.enabled = lit; yardly = Mathf.MoveTowards(yardly, transform.position.z > Road.Gate.z - 4f ? 0.11f : 1f, dt * 0.5f); if (lit) { float see = HeadReach(); headReach = Mathf.Lerp(headReach, see, 1f - Mathf.Exp(-(see < headReach ? 16f : 4f) * dt)); } head.intensity = headPower * power * yardly * headReach * (Running ? 1f : 0.72f); headMat.SetColor("_EmissionColor", lit ? headGlow * power : Color.black); tailMat.SetColor("_EmissionColor", brake.Value ? tailGlow * 7f : Lights ? tailGlow : Color.black); bool lamp = (Look.Value & 4) != 0; cabin.enabled = lamp || Running; cabin.intensity = cabinPower * (lamp ? Running ? 1f + n1 * 0.12f : 0.8f : 0.3f) * power;
            float load = Mathf.Clamp01(Mathf.Abs(Speed) / Top), gear = Mathf.Repeat(load * 2.6f, 1f) * 0.35f + load * 0.5f; Sfx.Fade(engine, Running ? 0.15f + 0.85f * Mathf.Clamp01(load * 2.2f) : 0f, 0.72f + gear); Sfx.Fade(idle, Running ? 1f - Mathf.Clamp01(load * 3f) * 0.8f : 0f, 1f + load * 0.4f); Sfx.Fade(tires, Mathf.Clamp01(Mathf.Abs(Speed) / 9f) * (rough ? 1f : 0.6f), 0.8f + load * 0.4f);
        }
    }
}
