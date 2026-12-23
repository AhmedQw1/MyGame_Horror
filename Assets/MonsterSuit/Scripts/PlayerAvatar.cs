using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace MonsterSuit
{
    public struct Controls { public Vector2 move, look; public bool run, crouch, jump, use, useHeld, light, suit, drop, order, struggle; }

    /// <summary>Free, carried away on the rail, stuck on a hook in the fitting room, out of the night, or safely outside.</summary>
    public enum Fate : byte { Free, Rail, Hook, Out, Safe }

    /// <summary>One player. Everyone is the same worker with the same suit. The owner moves, the server judges.</summary>
    [DefaultExecutionOrder(50)]
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class PlayerAvatar : Interactable
    {
        public static readonly List<PlayerAvatar> Players = new List<PlayerAvatar>();
        public static PlayerAvatar Local { get; private set; }
        public const float AirSeconds = 65f, DressSeconds = 1.5f, WalkSuit = 2.5f, WalkBare = 3.1f, RunBare = 5.3f, Creep = 1.6f;
        const int StitchLimit = 3;

        public GameObject person; public GameObject[] suits; public GameObject[] backHeads; public Light torch; public Transform torchPivot, torchModel; public GameObject armsPrefab; public Material[] tags;

        public readonly NetworkVariable<int> Number = new NetworkVariable<int>();
        public readonly NetworkVariable<FixedString32Bytes> Name = new NetworkVariable<FixedString32Bytes>("", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public readonly NetworkVariable<bool> Suit = new NetworkVariable<bool>();
        public readonly NetworkVariable<float> Air = new NetworkVariable<float>(1f);
        public readonly NetworkVariable<int> Stitches = new NetworkVariable<int>();
        public readonly NetworkVariable<Fate> State = new NetworkVariable<Fate>();
        public readonly NetworkVariable<double> HungSince = new NetworkVariable<double>();
        public readonly NetworkVariable<float> HungFrom = new NetworkVariable<float>();
        /// <summary>Why he got you, so that the game can say it.</summary>
        public readonly NetworkVariable<Blame> Why = new NetworkVariable<Blame>();
        public readonly NetworkVariable<bool> Inspected = new NetworkVariable<bool>();
        public readonly NetworkVariable<bool> Crouched = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public readonly NetworkVariable<bool> Torch = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public readonly NetworkVariable<bool> Dressing = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public readonly NetworkVariable<bool> Busy = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public readonly NetworkVariable<sbyte> Pitch = new NetworkVariable<sbyte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        /// <summary>Set by the automatic test instead of the keyboard.</summary>
        public System.Func<Controls> Bot;
        /// <summary>True while a menu is open, so the keys go to the menu.</summary>
        public static bool Frozen;

        public float ServerSpeed { get; private set; }
        public float Stamina { get; private set; } = 1f;
        public Interactable Target { get; private set; }
        public float Black { get; private set; }
        public float DressPart { get; private set; }
        public float Struggle { get; private set; }
        public bool OrderUp { get; private set; }
        public Camera Cam { get; private set; }
        public Vector3 HandSway { get; private set; }
        public Item InHand { get; private set; }
        public bool Scared => scared;
        /// <summary>Server: he does not touch you for a moment after you got free.</summary>
        public float SafeUntil { get; set; }

        CharacterController body; Puppet[] puppets; Puppet puppet; AudioSource breath, heart, dread; Hands hands;
        float yaw, pitch, fall, stride, eye = 1.6f, beatIn, shake, jolt, holdFor, torchPower, torchReach = 0.5f, coughIn, tilt, lastStruggle, bobAt, torchFail, airSent, view;
        bool winded, scared, holdDone, runLatch, crouchLatch, lastSide; Interactable held; Vector3 lastPos, lastServerPos; Vector2 lag; int watching;

        // ---------- questions others ask ----------

        /// <summary>Not a free, playing person any more.</summary>
        public bool Gone => State.Value != Fate.Free;
        public bool InPlay => State.Value != Fate.Out && State.Value != Fate.Safe;
        public string Called => Name.Value.Length > 0 ? Name.Value.ToString() : "Worker " + (Number.Value + 1);
        public static readonly Color[] Tag = { new Color(0.95f, 0.72f, 0.25f), new Color(0.35f, 0.75f, 0.9f), new Color(0.6f, 0.85f, 0.4f), new Color(0.93f, 0.45f, 0.42f) };
        public Hide HiddenIn { get { foreach (var h in Hide.All) if (h.Who.Value == NetworkObjectId) return h; return null; } }
        public Item Big { get { foreach (var i in Item.All) if (i.big && i.Holder.Value == NetworkObjectId) return i; return null; } }
        public int Pocket { get { int n = 0; foreach (var i in Item.All) if (!i.big && i.Holder.Value == NetworkObjectId) n++; return n; } }
        public Item Has(ItemKind kind, int variant = -1) { foreach (var i in Item.All) if (i.kind == kind && i.Holder.Value == NetworkObjectId && (variant < 0 || i.variant == variant)) return i; return null; }
        public bool CanTake(Item i) => i.big ? Big == null : Pocket < 4;
        /// <summary>Walking around with his first pattern. No suit helps against that.</summary>
        public bool Marked => Has(ItemKind.Pattern) != null;
        public Vector3 Chest => transform.position + Vector3.up * (Crouched.Value ? 0.7f : 1.25f);

        /// <summary>How far away you can be heard right now.</summary>
        public float NoiseRange
        {
            get
            {
                if (Gone || HiddenIn != null || ServerSpeed < 0.35f) return 0f;
                if (Suit.Value) return 3.5f;
                return Crouched.Value ? 1.2f : ServerSpeed < 3.7f ? 5f : 14f;
            }
        }

        void Awake()
        {
            body = GetComponent<CharacterController>(); torchPower = torch.intensity;
            puppets = new Puppet[4]; puppets[3] = person.GetComponent<Puppet>(); for (int i = 0; i < 3; i++) puppets[i] = suits[i].GetComponent<Puppet>();
        }

        public override void OnNetworkSpawn()
        {
            Players.Add(this); if (IsServer) Number.Value = FreeNumber();
            Number.OnValueChanged += (_, __) => ShowBody(); Suit.OnValueChanged += (_, on) => { ShowBody(); Sfx.At(on ? "suit_on" : "suit_off", Chest); }; State.OnValueChanged += Changed; Stitches.OnValueChanged += (a, b) => { if (b > a) Sfx.At("stitch", Chest); };
            ShowBody(); lastPos = lastServerPos = transform.position; body.enabled = IsOwner; breath = Sfx.Endless(gameObject, "breath_suit", 0f, IsOwner ? 0f : 9f); if (!IsOwner) return;
            var beam = torch.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(); beam.customShadowLayers = true; beam.shadowRenderingLayers = beam.renderingLayers & ~Map.Own;
            Local = this; Frozen = false; Cam = Camera.main; view = Options.Now.view; dread = Sfx.Endless(gameObject, "dread", 0f, 0f); heart = Sfx.Endless(gameObject, "winded", 0f, 0f);
            Name.Value = Options.Now.name.Length > 0 ? new FixedString32Bytes(Options.Now.name.Substring(0, Mathf.Min(14, Options.Now.name.Length))) : "";
            if (armsPrefab != null && Cam != null) { hands = Instantiate(armsPrefab, Cam.transform).GetComponent<Hands>(); hands.owner = this; }
            var spot = GameDirector.Instance.StartSpot(Number.Value); Teleport(spot.position, spot.eulerAngles.y);
        }

        public override void OnNetworkDespawn()
        {
            if (IsServer) { if (Van.Instance != null && Van.Instance.IsSpawned) Van.Instance.ServerEmpty(this); foreach (var i in Item.All) if (i.IsSpawned && i.Holder.Value == NetworkObjectId) i.ServerDrop(transform.position); var h = HiddenIn; if (h != null && h.IsSpawned) h.ServerClear(); }
            Players.Remove(this); if (Local != this) return; Local = null; if (hands != null) Destroy(hands.gameObject);
        }

        int FreeNumber() { for (int n = 0; n < 4; n++) { bool taken = false; foreach (var p in Players) if (p != this && p.Number.Value == n) taken = true; if (!taken) return n; } return 0; }

        /// <summary>Look at the clothes again: somebody took a suit, or sat down.</summary>
        public void Refresh() { if (IsSpawned) ShowBody(); }

        void ShowBody()
        {
            int kind = Number.Value % 3; for (int i = 0; i < 3; i++) { suits[i].SetActive(Suit.Value && i == kind && InPlay); backHeads[i].SetActive(!Suit.Value && i == kind && !Riding && (Arrival.Instance == null || Arrival.Instance.Has(this))); }
            person.SetActive(!Suit.Value && (InPlay || Riding)); puppet = Suit.Value ? puppets[kind] : puppets[3];
            // Cap and arm bands have a color for each player, so you know who runs past you.
            foreach (var r in person.GetComponentsInChildren<Renderer>(true)) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) if (System.Array.IndexOf(tags, m[i]) >= 0) m[i] = tags[Number.Value % tags.Length]; r.sharedMaterials = m; }
            foreach (var r in GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = IsOwner ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On; if (IsOwner) r.renderingLayerMask = 1u | Map.Own; }
            if (IsOwner && Riding) OwnBody();
        }

        void Changed(Fate was, Fate now)
        {
            ShowBody(); if (IsOwner) { body.enabled = now == Fate.Free; if (now == Fate.Hook) Struggle = 0f; }
        }

        // ---------- every frame ----------

        void Update()
        {
            if (!IsSpawned || puppet == null) return; float dt = Time.deltaTime; if (Ride(dt)) return; if (IsServer && dt > 0) ServerUpdate(dt);
            Footsteps(); Animate(); InHand = Big; if (InHand == null && Torch.Value == false) InHand = null;
            Sfx.Fade(breath, Suit.Value && InPlay ? Mathf.Lerp(1f, 0.35f, Air.Value) : 0f, Mathf.Lerp(1.45f, 0.95f, Air.Value));
            torch.enabled = Torch.Value && !Gone; if (torch.enabled) TorchLight(dt); if (IsOwner) OwnerUpdate(dt);
        }

        void ServerUpdate(float dt)
        {
            float d = Vector3.Distance(transform.position, lastServerPos); lastServerPos = transform.position; if (d < 2f) ServerSpeed = Mathf.Lerp(ServerSpeed, d / dt, 1f - Mathf.Exp(-7f * dt));
            var g = GameDirector.Instance; if (State.Value == Fate.Rail && g.Now - HungSince.Value > RailSeconds) State.Value = Fate.Hook;
            airSent += dt; if (airSent < 0.2f) return; float step = airSent; airSent = 0; bool night = g.State.Value == Phase.Night || g.State.Value == Phase.Escape;
            float air = Mathf.Clamp01(Air.Value + (Suit.Value ? (night && !Gone ? -step / AirSeconds : 0f) : step / 16f)); if (!Mathf.Approximately(air, Air.Value)) Air.Value = air;
            if (air > 0 || !Suit.Value || Gone) { coughIn = 0.8f; return; }
            coughIn -= step; if (coughIn > 0) return; coughIn = 2.7f; CoughRpc(); g.ServerNoise(Chest, 12f); g.hush.ServerDoubt(this, 0.45f);
        }
        [Rpc(SendTo.Everyone)] void CoughRpc() { Sfx.At("cough", Chest); if (IsOwner) jolt = 1f; }

        void Footsteps()
        {
            var p = transform.position; float drop = p.y; p.y = 0; var from = lastPos; from.y = 0; float moved = Vector3.Distance(p, from); lastPos = transform.position; if (moved > 2f || Gone || HiddenIn != null) return;
            stride += moved; float len = Suit.Value ? 1.15f : Crouched.Value ? 1.1f : puppet.Speed > 3.8f ? 1.75f : 1.35f; if (stride < len) return; stride = 0;
            float loud = Suit.Value ? 0.55f : Crouched.Value ? 0.18f : puppet.Speed > 3.8f ? 1f : 0.5f; Sfx.At(Suit.Value ? "step_suit" : drop > 2f ? "step_metal" : "step", transform.position + Vector3.up * 0.1f, loud * (IsOwner ? 0.7f : 1f));
        }

        void Animate()
        {
            puppet.crouch = Crouched.Value; var g = GameDirector.Instance; var arm = puppet.Arm; if (arm != null) { arm.lit = Torch.Value && !Gone; arm.free = Big == null && !Dressing.Value; arm.pitch = Pitch.Value; }
            string want = State.Value == Fate.Rail || State.Value == Fate.Hook ? "idle-hurt" : HiddenIn is Hide h && h.hook ? "idle-subtle" : Inspected.Value ? "idle-subtle" : Busy.Value ? "interact" : Dressing.Value ? "help-two-arms" : Big != null && puppet.Speed < 0.2f ? "idle-lantern" : null;
            if (want != puppet.Holding) { if (want == null) puppet.Release(); else puppet.Hold(want); }
            puppet.walk = Big != null ? "walk-carry" : Suit.Value ? "walk-large" : "walk"; puppet.watch = State.Value == Fate.Free && !IsOwner ? transform.position + Vector3.up * 1.6f + Quaternion.Euler(Pitch.Value, transform.eulerAngles.y, 0) * Vector3.forward * 4f : null;
        }

        /// <summary>The flashlight goes where the hand is, after the body has moved. For friends the light itself shines from there too.</summary>
        void LateUpdate()
        {
            if (!IsSpawned || puppet == null || torchModel == null) return; var arm = puppet.Arm; bool on = Torch.Value && !Gone && arm != null; if (torchModel.gameObject.activeSelf != on) torchModel.gameObject.SetActive(on); if (!on) return;
            torchModel.SetPositionAndRotation(arm.Tip, arm.Aim); if (!IsOwner) torchPivot.SetPositionAndRotation(arm.Tip + arm.Aim * Vector3.forward * 0.16f, transform.rotation * Quaternion.Euler(Pitch.Value, 0, 0));
        }

        void TorchLight(float dt)
        {
            // The beam gutters when he is near. Friends see the warning too. No flicker for players who asked for calm lights.
            float near = Closeness(); if (Time.time > torchFail) torchFail = near > 0.35f && Random.value < near * 0.5f ? Time.time + Random.Range(0.05f, 0.28f) : Time.time + 0.2f; bool dip = near > 0.35f && torchFail - Time.time < 0.12f && !Options.Now.calmLights;
            // Eyes get used to a bright wall. So the beam is weaker on things right in front of you, and reaches far in an open hall.
            float far = Physics.Raycast(torchPivot.position, torchPivot.forward, out var wall, 9f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? wall.distance : 9f; if (Riding) far = CabinReach(far); torchReach = Mathf.Lerp(torchReach, Mathf.Lerp(0.07f, 1f, Mathf.Clamp01(far / 8f)), 1f - Mathf.Exp(-6f * dt)); torch.intensity = Mathf.MoveTowards(torch.intensity, torchPower * torchReach * (dip ? 0.25f : 1f - near * 0.2f), dt * torchPower * 9f);
        }

        // ---------- the owner ----------

        Controls Read()
        {
            if (Bot != null) return Bot(); var c = new Controls(); if (Frozen || Cursor.lockState != CursorLockMode.Locked) { runLatch = false; return c; } var o = Options.Now;
            c.move = Vector2.ClampMagnitude(Keys.Move.ReadValue<Vector2>(), 1f); c.look = Keys.Turn(Time.deltaTime); bool pad = Keys.Pad;
            if (o.holdRun && !pad) c.run = Keys.Run.IsPressed(); else { if (Keys.Run.WasPressedThisFrame()) runLatch = !runLatch; if (c.move.magnitude < 0.3f) runLatch = false; c.run = runLatch; }
            if (o.holdCrouch && !pad) c.crouch = Keys.Crouch.IsPressed(); else { if (Keys.Crouch.WasPressedThisFrame()) crouchLatch = !crouchLatch; c.crouch = crouchLatch; }
            c.jump = Keys.Jump.WasPressedThisFrame(); c.use = Keys.Use.WasPressedThisFrame(); c.useHeld = Keys.Use.IsPressed(); c.light = Keys.Light.WasPressedThisFrame(); c.suit = Keys.Suit.IsPressed(); c.drop = Keys.Drop.WasPressedThisFrame(); c.order = Keys.Order.IsPressed(); c.struggle = Keys.Struggle.IsPressed(); return c;
        }

        void OwnerUpdate(float dt)
        {
            var c = Read(); if (scared) c = default; if (Cam == null) { Cam = Camera.main; if (Cam == null) return; }
            if (!InPlay) { Watch(c, dt); return; }
            yaw += c.look.x; pitch = Mathf.Clamp(pitch - c.look.y, -82f, 80f); var box = HiddenIn; if (box != null && !box.hook) { float ahead = box.inside.eulerAngles.y, side = Mathf.Clamp(Mathf.DeltaAngle(ahead, yaw), -34f, 34f); yaw = ahead + side; pitch = Mathf.Clamp(pitch, -20f, 24f); LockerLook = new Vector2(side, pitch); } transform.rotation = Quaternion.Euler(0, yaw, 0); sbyte look = (sbyte)Mathf.RoundToInt(pitch); if (Mathf.Abs(look - Pitch.Value) > 3) Pitch.Value = look;
            lag = Vector2.Lerp(lag, new Vector2(Mathf.Clamp(-c.look.x, -9, 9), Mathf.Clamp(-c.look.y, -9, 9)), 1f - Mathf.Exp(-9f * dt)); HandSway = new Vector3(lag.x, lag.y, 0) * 0.005f; OrderUp = c.order;
            var hide = HiddenIn; bool suit = Suit.Value;
            if (State.Value == Fate.Rail || State.Value == Fate.Hook) { Hanging(c, dt); if (!scared) Look(dt, false, 0); Dread(dt); return; }
            Dress(c, dt); bool crouch = c.crouch && !suit && hide == null; if (!crouch && Crouched.Value && Physics.CheckSphere(transform.position + Vector3.up * 1.4f, 0.24f, 1, QueryTriggerInteraction.Ignore)) crouch = true;
            if (Crouched.Value != crouch) Crouched.Value = crouch; body.height = crouch ? 1f : 1.72f; body.center = Vector3.up * body.height * 0.5f; if (c.light) { Torch.Value = !Torch.Value; Sfx.Here("click", 0.7f); }
            if (Stamina <= 0) winded = true; else if (Stamina > 0.3f) winded = false; bool run = c.run && c.move.y > 0.1f && !crouch && !winded && !suit && !Dressing.Value && !Busy.Value && Big == null; Stamina = Mathf.Clamp01(Stamina + (run ? -dt / 8.5f : dt / 9f)); Sfx.Fade(heart, winded ? 0.9f : Stamina < 0.4f ? 0.45f : 0f);
            float speed = suit ? WalkSuit : crouch ? Creep : run ? RunBare : winded ? 2.8f : WalkBare; if (Dressing.Value) speed *= 0.4f; if (Busy.Value) speed = 0; if (Big != null) speed *= 0.85f;
            var move = transform.rotation * new Vector3(c.move.x, 0, c.move.y) * (c.move.y < -0.1f ? 0.8f : 1f);
            if (body.isGrounded) { if (fall < -7f) { jolt = 1.4f; Sfx.At("land", transform.position); NoiseRpc(10f); } fall = c.jump && !crouch && !suit ? 4.1f : -1.5f; } else fall -= 13f * dt;
            if (body.enabled && hide == null) body.Move((move * speed + Vector3.up * fall) * dt); if (run && move.sqrMagnitude > 0.5f) Barge();
            if (hide != null) FindTarget(hide); else FindTarget(null); Interact(c, dt); if (c.drop && Big != null) DropRpc(); if (!scared) Look(dt, run, body.enabled && hide == null ? move.magnitude * speed : 0f); Dread(dt);
        }

        /// <summary>Hold the suit key. It takes a moment to climb in or out, and you are slow while you do.</summary>
        void Dress(Controls c, float dt)
        {
            bool can = c.suit && !holdDone && HiddenIn == null && Big == null && !Busy.Value && GameDirector.Instance.SuitAllowed;
            if (can) { if (DressPart <= 0) Sfx.Here(Suit.Value ? "zip_off" : "zip_on", 0.8f); DressPart += dt / (Suit.Value ? DressSeconds * 0.65f : DressSeconds); } else DressPart = 0; if (!c.suit && !c.useHeld) holdDone = false;
            bool busy = DressPart > 0; if (Dressing.Value != busy) Dressing.Value = busy; if (DressPart < 1f) return; DressPart = 0; holdDone = true; Dressing.Value = false; if (!Suit.Value) { Torch.Value = false; if (Crouched.Value) Crouched.Value = false; } SuitRpc(!Suit.Value);
        }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void SuitRpc(bool on) { if (Gone || Suit.Value == on || on && Big != null) return; Suit.Value = on; GameDirector.Instance.ServerDressed(this, on); }

        /// <summary>Running into a closed door bangs it open.</summary>
        void Barge() { foreach (var d in Door.All) if (d.Shut && Vector3.Distance(d.Point, Chest) < 1.05f) { BargeRpc(d); return; } }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void BargeRpc(NetworkBehaviourReference what) { if (what.TryGet(out Door d) && Vector3.Distance(d.Point, Chest) < 2f) d.ServerOpen(transform.position, 1); }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void NoiseRpc(float range) => GameDirector.Instance.ServerNoise(transform.position, Mathf.Min(range, 16f));

        void FindTarget(Interactable only)
        {
            Target = null; if (Dressing.Value) return; if (only != null) { Target = only; return; } float best = 99f; var eyes = Cam.transform.position; var dir = Cam.transform.forward;
            foreach (var it in Everything)
            {
                if (it == this || !it.IsSpawned) continue; var to = it.Point - eyes; float d = to.magnitude; if (d > it.Reach + 0.5f || d < 0.05f) continue; float off = Vector3.Angle(dir, to); if (off > Mathf.Lerp(50f, 24f, d / 2.4f)) continue;
                float score = d + off * 0.08f + it.Bias; if (score >= best || it.Prompt(this) == null) continue;
                if (d > 0.7f && Physics.Linecast(eyes, it.Point - to.normalized * 0.45f, 1, QueryTriggerInteraction.Ignore)) continue; best = score; Target = it;
            }
        }

        /// <summary>Why the thing in front of you cannot be used, or null.</summary>
        public string Reason => Target == null ? null : Target.Bare && Suit.Value ? "gloves" : Target.Blocked(this);
        /// <summary>How full the hold ring is, from 0 to 1.</summary>
        public float HoldPart => Target == null ? 0f : Target.Progress >= 0f ? Target.Progress : Target.KeepHeld || holdFor <= 0 ? 0f : Mathf.Clamp01(holdFor / Target.HoldTime(this));

        void Interact(Controls c, float dt)
        {
            bool can = Target != null && Reason == null; if (held != null && (Target != held || !c.useHeld || !can)) { if (held.KeepHeld && held.IsSpawned) HoldRpc(held, false); held = null; holdFor = 0; } bool busy = held != null && (held.KeepHeld || held.HoldTime(this) > 0.4f); if (Busy.Value != busy) Busy.Value = busy;
            if (c.use && Target != null && !can) Sfx.Here("no", 0.6f); if (!can || !c.useHeld || holdDone) return;
            if (held == null) { if (!c.use) return; held = Target; holdFor = 0; if (held.KeepHeld) HoldRpc(held, true); }
            if (held.KeepHeld) return; float need = held.HoldTime(this); if (need <= 0) { UseRpc(held); held = null; holdDone = true; return; }
            holdFor += dt; if (holdFor >= need) { holdDone = true; holdFor = 0; UseRpc(held); held = null; }
        }
        bool CanUse(Interactable it) => it.IsSpawned && !Gone && it != this && it.Prompt(this) != null && !(it.Bare && Suit.Value) && it.Blocked(this) == null && Vector3.Distance(it.Point, Chest) < it.Reach + 1.2f;
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void HoldRpc(NetworkBehaviourReference what, bool on) { if (what.TryGet(out Interactable it) && (!on || CanUse(it))) it.ServerHold(this, on); }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void UseRpc(NetworkBehaviourReference what) { if (what.TryGet(out Interactable it) && CanUse(it)) it.ServerUse(this); }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void DropRpc() { if (Big != null) Big.ServerDrop(transform.position + transform.forward * 0.55f); }
        /// <summary>A figure got hold of you: no running for a while.</summary>
        [Rpc(SendTo.Owner)] public void GrabbedRpc(Vector3 from) { Stamina = 0; winded = true; jolt = 2.5f; Keys.Rumble(0.8f, 0.8f, 0.5f); var to = from - transform.position; yaw = Quaternion.LookRotation(new Vector3(to.x, 0, to.z)).eulerAngles.y; }
        [Rpc(SendTo.Owner)] public void MoveRpc(Vector3 to, float facing) => Teleport(to, facing);

        void Teleport(Vector3 to, float facing)
        {
            bool on = body.enabled; body.enabled = false; yaw = facing; pitch = 0; fall = 0; var rot = Quaternion.Euler(0, facing, 0); transform.SetPositionAndRotation(to, rot); GetComponent<NetworkTransform>().Teleport(to, rot, transform.localScale); body.enabled = on; lastPos = to;
        }

        // ---------- caught ----------

        public float RailSeconds => Mathf.Repeat(GameDirector.FittingRail - HungFrom.Value, Map.RailLength) / Rail.Fast;

        public void ServerCatch(Blame why = Blame.Seen)
        {
            if (Gone) return; Why.Value = why; foreach (var i in Item.All) if (i.Holder.Value == NetworkObjectId) i.ServerDrop(transform.position); var h = HiddenIn; if (h != null) h.ServerClear(); if (Van.Instance != null) Van.Instance.ServerEmpty(this);
            Suit.Value = false; Inspected.Value = false; HungFrom.Value = Map.RailNear(transform.position); HungSince.Value = GameDirector.Instance.Now + 2.9; State.Value = Fate.Rail; CaughtRpc(); GameDirector.Instance.ServerCaught(this);
        }
        /// <summary>Told to you the moment you are hidden: did he watch you do it?</summary>
        [Rpc(SendTo.Owner)] public void HidRpc(bool watched) { HidAt = Time.time; HidWatched = watched; }
        public float HidAt { get; private set; } public bool HidWatched { get; private set; }
        [Rpc(SendTo.Owner)] void CaughtRpc() => StartCoroutine(Scare());

        IEnumerator Scare()
        {
            scared = true; OrderUp = false; Torch.Value = false; var hush = GameDirector.Instance.hush; bool soft = Options.Now.softScares; Sfx.Fade(dread, 0f);
            var glow = new GameObject("Face light").AddComponent<Light>(); glow.type = LightType.Point; glow.range = 2.6f; glow.color = new Color(0.86f, 0.93f, 1f); glow.intensity = 0;
            // One silent beat face to face with him, close enough to see the stitches. Then they tear.
            const float still = 0.95f, total = 2.15f; bool loud = false; var start = Cam.transform.position; var startTurn = Cam.transform.rotation; var him = hush.Puppet; var side = Random.value < 0.5f ? -1f : 1f; var way = hush.transform.forward; way.y = 0; way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward; var seat = him.Face; seat.y = Mathf.Clamp(seat.y, transform.position.y + 1.3f, transform.position.y + 2.1f);
            for (float t = 0; t < total; t += Time.deltaTime)
            {
                bool lunge = t > still; float k = Mathf.Clamp01((t - still) / 0.16f); if (lunge && !loud) { loud = true; Sfx.Here("scare", soft ? 0.35f : 1f); Keys.Rumble(1f, 1f, 1.1f); him.Act("zombie-yell", 1.5f); }
                if (Cam != null && him.Head != null)
                {
                    seat = Vector3.Lerp(seat, him.Face, 1f - Mathf.Exp(-(lunge ? 26f : 9f) * Time.deltaTime)); float near = Mathf.Lerp(Mathf.Lerp(0.95f, 0.72f, t / still), Mathf.Lerp(0.46f, 0.34f, (t - still) / (total - still)), k * k); var from = seat + way * near + Vector3.down * Mathf.Lerp(0.08f, 0.01f, k) + (lunge ? Random.insideUnitSphere * (soft ? 0.002f : 0.011f) : Vector3.zero);
                    him.stare = from; him.roll = lunge ? side * 10f + (soft ? 0 : Random.Range(-3f, 3f)) : side * Mathf.SmoothStep(0, 24f, t / still); him.mouth = lunge ? Mathf.Clamp01(k * 1.1f) * (soft ? 0.5f : Random.Range(0.88f, 1f)) : 0f; var turn = Quaternion.LookRotation(seat + Vector3.down * 0.03f * k - from) * Quaternion.Euler(0, 0, lunge && !soft ? Random.Range(-3.5f, 3.5f) : 0f);
                    float ease = Mathf.SmoothStep(0, 1, t / 0.2f); Cam.transform.SetPositionAndRotation(Vector3.Lerp(start, from, ease), Quaternion.Slerp(startTurn, turn, ease)); Cam.fieldOfView = Mathf.Lerp(view, lunge ? 64f : 50f, ease);
                    glow.transform.position = from + Vector3.down * 0.22f + hush.transform.right * 0.16f * side; glow.intensity = lunge ? (Options.Now.calmLights ? 0.09f : Random.Range(0.05f, 0.14f)) : 0.13f * ease;
                }
                yield return null;
            }
            him.stare = null; him.mouth = 0;
            Destroy(glow.gameObject); Black = 1f; if (Cam != null) Cam.fieldOfView = view; yield return new WaitForSeconds(1.3f); scared = false; pitch = 14f;
            while (Black > 0) { Black = Mathf.Max(0, Black - Time.deltaTime / 1.8f); yield return null; }
        }

        /// <summary>Carried along the rail, then stuck on a hook. Pull left and right to tear yourself loose, or wait for a friend.</summary>
        void Hanging(Controls c, float dt)
        {
            float t = (float)(GameDirector.Instance.Now - HungSince.Value); Vector3 to; float face;
            if (State.Value == Fate.Rail) { var p = Map.Rail(HungFrom.Value + Mathf.Max(0, t) * Rail.Fast, out var dir); to = p + Vector3.down * 2.35f; face = Quaternion.LookRotation(dir).eulerAngles.y; }
            else { var h = GameDirector.Instance.HookSpot(Number.Value); to = h.position; face = h.eulerAngles.y; }
            transform.position = Vector3.Distance(transform.position, to) > 3f ? to : Vector3.Lerp(transform.position, to, 1f - Mathf.Exp(-8f * dt)); tilt = Mathf.Sin(Time.time * 1.9f) * 3.5f; if (State.Value != Fate.Hook || scared) { Struggle = 0; return; }
            float add = 0; bool left = c.move.x < -0.4f, right = c.move.x > 0.4f; if ((left && !lastSide || right && lastSide) && Time.time - lastStruggle > 0.08f) { lastSide = left; lastStruggle = Time.time; add = 0.052f; jolt = 0.7f; Sfx.At("struggle", Chest, 0.8f); }
            if (c.struggle) add += dt / 15f; Struggle = Mathf.Clamp01(Struggle + add - (Time.time - lastStruggle > 0.7f && !c.struggle ? dt * 0.06f : 0f)); if (Struggle >= 1f) { Struggle = 0; TornRpc(); }
        }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void TornRpc()
        {
            if (State.Value != Fate.Hook) return; Stitches.Value++; if (Stitches.Value >= StitchLimit) { State.Value = Fate.Out; GameDirector.Instance.ServerLost(this); return; } ServerFree();
        }
        void ServerFree() { bool rail = State.Value == Fate.Rail; var to = rail ? Map.Ground(transform.position) : GameDirector.Instance.HookSpot(Number.Value).position + Vector3.forward * -0.9f; to.y = 0.05f; State.Value = Fate.Free; SafeUntil = Time.time + 7f; MoveRpc(to, 180f); GameDirector.Instance.ServerNoise(to, 7f); }
        public void ServerDropAll() { foreach (var i in Item.All) if (i.big && i.Holder.Value == NetworkObjectId) i.ServerDrop(transform.position); }
        public void ServerSafe() { if (State.Value == Fate.Free) State.Value = Fate.Safe; }

        // A friend holds the key on you to cut you down.
        public override Vector3 Point => transform.position + Vector3.up * 1.2f;
        public override string Prompt(PlayerAvatar who) => State.Value == Fate.Hook || State.Value == Fate.Rail ? "Cut " + Called + " down" : null;
        public override float HoldTime(PlayerAvatar who) => 2.2f;
        public override float Bias => -0.6f;
        public override void ServerUse(PlayerAvatar who) { if (State.Value == Fate.Hook || State.Value == Fate.Rail) ServerFree(); }

        // ---------- eyes and fear ----------

        /// <summary>How far you turned your head behind the locker door, in degrees.</summary>
        public Vector2 LockerLook { get; private set; }

        void Look(float dt, bool run, float speed)
        {
            var box = HiddenIn; var lean = box != null && !box.hook ? box.inside.forward * 0.32f : Vector3.zero;
            var o = Options.Now; bool hanging = State.Value != Fate.Free; eye = Mathf.MoveTowards(eye, Crouched.Value ? 0.88f : Suit.Value ? 1.7f : 1.62f, dt * 3.6f); jolt = Mathf.MoveTowards(jolt, 0, dt * 5f); if (!hanging) tilt = Mathf.Lerp(tilt, 0, dt * 4f);
            bobAt += speed * dt * (run ? 2.1f : 2.7f); float amount = Mathf.Clamp01(speed / 3f) * o.bob * (Suit.Value ? 1.7f : 1f); var bob = new Vector3(Mathf.Sin(bobAt) * 0.022f, -Mathf.Abs(Mathf.Cos(bobAt)) * (run ? 0.05f : 0.028f), 0) * amount; var jitter = Random.insideUnitSphere * shake * o.shake;
            var turn = Quaternion.Euler(pitch + jitter.y + jolt * 1.6f * o.shake, yaw + jitter.x, jitter.z + tilt + Mathf.Sin(bobAt) * 0.35f * amount); Cam.transform.SetPositionAndRotation(transform.position + lean + Vector3.up * (eye - 0.05f * jolt * o.shake) + Quaternion.Euler(0, yaw, 0) * bob + jitter * 0.012f, turn); torchPivot.SetPositionAndRotation(Cam.transform.TransformPoint(0.22f, -0.2f, 0.1f), Quaternion.Slerp(torchPivot.rotation, turn, 1f - Mathf.Exp(-14f * dt)));
            view = Mathf.Lerp(view, o.view + (run ? 6f : 0f) - (Suit.Value ? 4f : 0f), dt * 5f); Cam.fieldOfView = view;
            if (Picture.Instance != null) { Picture.Instance.fear = Mathf.Lerp(Picture.Instance.fear, Closeness(), dt * 2f); Picture.Instance.choke = Mathf.Lerp(Picture.Instance.choke, Suit.Value ? Mathf.Clamp01(1f - Air.Value * 4f) : 0f, dt * 2f); }
        }

        /// <summary>0 when he is far away or not hunting, 1 when he is on top of you.</summary>
        public float Closeness()
        {
            var h = GameDirector.Instance != null ? GameDirector.Instance.hush : null; if (h == null || h.Away || Gone) return 0f;
            return Mathf.Clamp01(1f - Vector3.Distance(h.transform.position, transform.position) / (h.Angry ? 15f : 9f)) * (h.Angry ? 1f : 0.6f);
        }

        /// <summary>His weight comes through the floor.</summary>
        public void FeelStep(Vector3 from, bool running) { float d = Vector3.Distance(from, transform.position); if (d < 8f && !scared) { jolt = Mathf.Max(jolt, (1f - d / 8f) * (running ? 0.9f : 0.5f)); if (d < 5f) Keys.Rumble(0.35f * (1f - d / 5f), 0f, 0.12f); } }

        /// <summary>Fear you hear and feel. Nothing on the screen warns you.</summary>
        void Dread(float dt)
        {
            float close = Closeness(); var h = GameDirector.Instance.hush; bool chased = h.Hunts(this); shake = Mathf.Lerp(shake, chased ? 0.35f + close * 0.5f : Inspected.Value ? 0.12f : close * 0.15f, dt * 3f); Sfx.Fade(dread, chased ? 1f : Inspected.Value ? 0.8f : close * 0.6f, chased ? 1.25f : 1f);
            beatIn -= dt; if (beatIn <= 0 && (close > 0.2f || chased || Inspected.Value)) { beatIn = Mathf.Lerp(1.05f, 0.46f, Mathf.Max(close, chased ? 0.7f : 0f)); Sfx.Here("heart", 0.25f + close * 0.6f); }
        }

        /// <summary>Out of the night: you see through the eyes of friends who are still in.</summary>
        void Watch(Controls c, float dt)
        {
            Sfx.Fade(dread, 0); Sfx.Fade(heart, 0); if (Picture.Instance != null) { Picture.Instance.fear = 0; Picture.Instance.choke = 0; } if (Black > 0 && !scared) Black = Mathf.Max(0, Black - dt); var living = new List<PlayerAvatar>(); foreach (var p in Players) if (p != this && p.InPlay) living.Add(p);
            var van = Van.Instance; if (living.Count == 0 && van != null && van.Mode.Value == Gear.Leave) { var from = new Vector3(-6.3f, 1.9f, -30.4f); var to = van.transform.position + Vector3.up * 1.2f - from; Cam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to)); Cam.fieldOfView = Mathf.Lerp(52f, 30f, to.magnitude / 70f); Watched = null; return; }
            if (living.Count == 0) { yaw += dt * 4f; Cam.transform.SetPositionAndRotation(new Vector3(-9f, 3.2f, -30f), Quaternion.Euler(4f, Mathf.Sin(Time.time * 0.1f) * 12f, 0)); Watched = null; return; }
            if (c.use || c.jump) watching++; var who = living[watching % living.Count]; Watched = who; yaw += c.look.x; pitch = Mathf.Clamp(pitch - c.look.y, -40f, 60f); var turn = Quaternion.Euler(pitch, yaw, 0); var at = who.Chest + Vector3.up * 0.4f; float far = 2.4f; if (Physics.SphereCast(at, 0.2f, turn * Vector3.back, out var hit, far, 1, QueryTriggerInteraction.Ignore)) far = hit.distance; Cam.transform.SetPositionAndRotation(at + turn * Vector3.back * far, turn);
        }
        public PlayerAvatar Watched { get; private set; }
    }
}
