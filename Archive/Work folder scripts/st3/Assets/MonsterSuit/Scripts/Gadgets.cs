using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The machine in the foyer. It sells five things, and nobody needs one of them.</summary>
    public class Vending : Interactable
    {
        public Item[] stock; public Transform slot; public Light lit; public readonly NetworkVariable<byte> Sold = new NetworkVariable<byte>(); float again; byte[] order; static readonly string[] thanks = { "", "", "", "You bought one shoe. The other one is sold separately.", "You bought a can. The label says maybe.", "You bought used air. Mostly clean.", "You bought a clockwork hen. It has no switch." };
        public override Vector3 Point => transform.position; public override string Prompt(PlayerAvatar who) => "Push a button"; public override string Blocked(PlayerAvatar who) => GameDirector.Instance.Power.Value ? null : "It needs power"; public override bool Bare => false; public override float Reach => 2.3f;
        public override void ServerUse(PlayerAvatar who)
        {
            if (Time.time < again) return; again = Time.time + 2f; SoundRpc(); if (Sold.Value >= stock.Length) { who.ServerTell("Sold out. Thank you for your trust."); return; } if (order == null) { order = new byte[stock.Length]; for (byte i = 0; i < order.Length; i++) order[i] = i; for (int i = order.Length - 1; i > 0; i--) { int k = Random.Range(0, i + 1); (order[i], order[k]) = (order[k], order[i]); } } var it = stock[order[Sold.Value]]; Sold.Value++; StartCoroutine(Drop(it, who));
        }
        System.Collections.IEnumerator Drop(Item it, PlayerAvatar who) { yield return new WaitForSeconds(0.9f); it.ServerDrop(slot.position); GameDirector.Instance.ServerNoise(slot.position, 7f); if (who != null && who.IsSpawned) who.ServerTell(it.variant < thanks.Length && thanks[it.variant].Length > 0 ? thanks[it.variant] : "You bought " + it.title + "."); }
        [Rpc(SendTo.Everyone)] void SoundRpc() => Sfx.At("vend", transform.position); void Update() { if (lit != null && GameDirector.Instance != null) lit.enabled = GameDirector.Instance.Power.Value; }
    }

    /// <summary>Switch it on and it makes popcorn. It has no plan for stopping.</summary>
    public class Popcorn : Interactable
    {
        public ParticleSystem pops; public Transform heap; public readonly NetworkVariable<double> Since = new NetworkVariable<double>(-1); float next; public const float Full = 110f; float Part => Since.Value < 0 ? 0 : Mathf.Clamp01((float)(GameDirector.Instance.Now - Since.Value) / Full);
        public override Vector3 Point => transform.position; public override string Prompt(PlayerAvatar who) => Since.Value < 0 ? "Make popcorn" : "Switch it off"; public override string Blocked(PlayerAvatar who) => !GameDirector.Instance.Power.Value ? "It needs power" : Since.Value >= 0 ? "The switch came off" : null; public override bool Bare => false;
        public override void ServerUse(PlayerAvatar who) { if (Since.Value >= 0) return; Since.Value = GameDirector.Instance.Now; GameDirector.Instance.ServerNoise(transform.position, 6f); }
        void Update() { if (!IsSpawned || GameDirector.Instance == null) return; float p = Part; bool on = p > 0 && p < 1; if (pops.isEmitting != on) { if (on) pops.Play(); else pops.Stop(); } if (heap.gameObject.activeSelf != p > 0) heap.gameObject.SetActive(p > 0); if (p > 0) { float s = Mathf.Pow(p, 0.45f); heap.localScale = new Vector3(s, Mathf.Pow(p, 0.7f), s); } if (on && Time.time > next) { next = Time.time + Random.Range(0.09f, 0.5f); Sfx.At("pop", transform.position, 0.22f, Random.Range(1.5f, 2.1f), 13f); } }
    }

    /// <summary>Toys lie somewhere else every night. Most of them exactly where you put your foot.</summary>
    public class Toybox : NetworkBehaviour
    {
        public Item[] toys; public Transform[] spots; bool done;
        void Update() { if (done || !IsSpawned || !IsServer || GameDirector.Instance == null || !GameDirector.Instance.IsSpawned) return; done = true; var bag = new List<Transform>(spots); foreach (var t in toys) { int k = Random.Range(0, bag.Count); t.ServerPlace(bag[k].position, Random.value * 360f); bag.RemoveAt(k); } }
    }

    /// <summary>A lever, a barrel and four kilos of confetti. It has no use at all.</summary>
    public class Cannon : Interactable
    {
        public ParticleSystem blast; public Transform barrel; public readonly NetworkVariable<bool> Empty = new NetworkVariable<bool>(); float again, kick; Vector3 at; void Awake() => at = barrel.localPosition;
        public override Vector3 Point => transform.position; public override string Prompt(PlayerAvatar who) => "Pull the lever"; public override string Blocked(PlayerAvatar who) => Empty.Value ? "It is thinking about it" : null; public override bool Bare => false;
        public override void ServerUse(PlayerAvatar who) { if (Empty.Value) return; Empty.Value = true; again = Time.time + 30f; BoomRpc(); GameDirector.Instance.ServerNoise(transform.position, 34f); who.ShoveRpc((who.transform.position - transform.position).normalized * 2.6f, false); }
        [Rpc(SendTo.Everyone)] void BoomRpc() { kick = 1f; blast.Play(); Sfx.At("bonk", transform.position, 1f, 0.5f, 60f); Sfx.At("fanfare", transform.position, 1f, 1f, 60f); }
        void Update() { if (IsSpawned && IsServer && Empty.Value && Time.time > again) Empty.Value = false; if (kick > 0) { kick = Mathf.Max(0, kick - Time.deltaTime * 1.6f); barrel.localPosition = at - barrel.localRotation * Vector3.forward * (0.3f * kick); } }
    }

    /// <summary>A pile that comes down when somebody runs into it. Boxes fall over, barrels roll away and take your feet with them.</summary>
    public class Tumble : NetworkBehaviour
    {
        public Transform[] parts; public Collider[] block; public bool rolls; public Vector3 way = Vector3.forward; public float far = 6f, wide = 0.85f; public readonly NetworkVariable<bool> Fell = new NetworkVariable<bool>(); float at = -1; Vector3[] from; Quaternion[] turned; bool clean, hit;
        static GameDirector G => GameDirector.Instance;
        public override void OnNetworkSpawn() { Fell.OnValueChanged += (_, on) => { if (on) Fall(false); }; if (Fell.Value) Fall(true); }
        void Update()
        {
            if (!IsSpawned || G == null) return; if (IsServer && !Fell.Value) foreach (var p in PlayerAvatar.Players) { if (!p.InPlay || p.ServerSpeed < 3.4f) continue; var d = p.transform.position - transform.position; if (Mathf.Abs(d.y) < 1f && new Vector2(d.x, d.z).magnitude < wide) { Fell.Value = true; G.ServerNoise(transform.position, 15f); break; } } if (IsServer && !Fell.Value) foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && Vector3.Distance(m.transform.position, transform.position) < 0.8f) { Fell.Value = true; break; }
            if (at < 0 || clean) return; float t = Time.time - at; if (rolls) Roll(t); else if (t > 6f) { clean = true; foreach (var q in parts) { var b = q.GetComponent<Rigidbody>(); if (b != null) Destroy(b); foreach (var c in q.GetComponents<Collider>()) Destroy(c); } }
        }
        void Fall(bool late)
        {
            foreach (var b in block) b.enabled = false; at = late ? Time.time - 5f : Time.time; from = System.Array.ConvertAll(parts, p => p.position); turned = System.Array.ConvertAll(parts, p => p.rotation); if (!late) { Sfx.At("boxes", transform.position + Vector3.up * 0.6f, 1f, rolls ? 0.7f : 1f); if (rolls) Sfx.At("barrel", transform.position, 1f); } if (rolls) return; var r = new System.Random(parts.Length * 31 + (int)(transform.position.x * 7)); float R(float a, float b) => Mathf.Lerp(a, b, (float)r.NextDouble());
            foreach (var p in parts) { var f = p.GetComponentInChildren<MeshFilter>(); var c = p.gameObject.AddComponent<BoxCollider>(); if (f != null) { var m = f.sharedMesh.bounds; c.center = p.InverseTransformPoint(f.transform.TransformPoint(m.center)); c.size = Vector3.Scale(m.size, f.transform.lossyScale) / p.lossyScale.x; } var b = p.gameObject.AddComponent<Rigidbody>(); b.mass = 2; b.linearVelocity = new Vector3(R(-1.6f, 1.6f), R(0.2f, 1.5f), R(-1.6f, 1.6f)) + way * 1.2f; b.angularVelocity = new Vector3(R(-4, 4), R(-4, 4), R(-4, 4)); foreach (var q in PlayerAvatar.Players) foreach (var k in q.GetComponents<Collider>()) Physics.IgnoreCollision(c, k); }
        }
        void Roll(float t)
        {
            if (t > 5f) clean = true; float k = 1f - Mathf.Exp(-Mathf.Min(t, 5f) * 0.85f); for (int i = 0; i < parts.Length; i++) { float d = far * k * (1f - i * 0.17f); var side = Vector3.Cross(Vector3.up, way).normalized; parts[i].SetPositionAndRotation(from[i] + way * d + side * (Mathf.Sin(t * 0.8f + i * 2f) * 0.25f * k) + Vector3.down * Mathf.Min(from[i].y - transform.position.y - 0.3f, t * t * 4.9f) * (from[i].y - transform.position.y > 0.4f ? 1f : 0f), Quaternion.AngleAxis(d / 0.29f * Mathf.Rad2Deg, side) * turned[i]); }
            var me = PlayerAvatar.Local; if (me == null || hit || t > 2.6f || !me.InPlay) return; foreach (var p in parts) { var d = me.transform.position + Vector3.up * 0.3f - p.position; if (new Vector2(d.x, d.z).magnitude < 0.62f && Mathf.Abs(d.y) < 0.9f && t > 0.25f) { hit = true; me.Trip(); return; } }
        }
    }

    /// <summary>A belt that carries heads past you, all night. Sometimes one of them is somebody you know.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Conveyor : MonoBehaviour
    {
        static readonly List<Conveyor> all = new List<Conveyor>(); public Transform[] heads; public Vector3 a, b; public float pace = 0.42f, wide = 0.74f, spin = 5f; float run; Vector3 dir; float length; Quaternion[] face;
        void Awake() { dir = (b - a).normalized; length = Vector3.Distance(a, b); face = System.Array.ConvertAll(heads, h => h.rotation); } void OnEnable() => all.Add(this); void OnDisable() => all.Remove(this);
        void Update()
        {
            var g = GameDirector.Instance; if (g == null || !g.IsSpawned || !g.Power.Value) return; float t = (float)((g.Now - g.PowerSince.Value) * pace); float gap = length / heads.Length; for (int i = 0; i < heads.Length; i++) { float d = Mathf.Repeat(t + i * gap, length); heads[i].position = a + dir * d; heads[i].rotation = Quaternion.Euler(0, Mathf.Sin((t + i * 9.1f) * 0.9f) * spin * 3f, 0) * face[i]; }
        }
        /// <summary>Whoever stands on it goes where the heads go.</summary>
        public static Vector3 Carry(Vector3 p) { var g = GameDirector.Instance; if (g == null || !g.IsSpawned || !g.Power.Value) return Vector3.zero; foreach (var c in all) { var d = p - c.a; float along = Vector3.Dot(d, c.dir); var off = d - c.dir * along; if (along > -0.1f && along < c.length + 0.1f && Mathf.Abs(off.y) < 0.3f && new Vector2(off.x, off.z).magnitude < c.wide / 2 + 0.1f) return c.dir * c.pace * 1.6f; } return Vector3.zero; }
    }

    /// <summary>If nobody came home, the last picture of the night is your crew. They have good seats.</summary>
    [DefaultExecutionOrder(9000)]
    public class LostCrew : MonoBehaviour
    {
        public Puppet[] bodies; public Transform eye; float since = -1, clap; void Start() { foreach (var b in bodies) b.gameObject.SetActive(false); }
        void LateUpdate()
        {
            var g = GameDirector.Instance; bool on = g != null && g.IsSpawned && g.State.Value == Phase.Lost; if (!on) { since = -1; return; } if (since < 0) { since = Time.time; for (int i = 0; i < bodies.Length; i++) { bool here = i < Mathf.Max(1, PlayerAvatar.Players.Count); bodies[i].gameObject.SetActive(here); if (here) bodies[i].Hold("sitting-idle", 0.8f); } if (Audience.Instance != null && g.IsServer) Audience.Instance.ServerSeat(52, Audience.Instance.Seated.Value, 1ul << 48 | 1ul << 49 | 1ul << 54 | 1ul << 55); clap = Time.time + 1.2f; } if (Time.time > clap) { clap = Time.time + 5f; Sfx.At("applause", eye.position + eye.forward * 6f, 0.7f); }
            var cam = Camera.main; if (cam == null) return; float t = Time.time - since; cam.transform.SetPositionAndRotation(eye.position + eye.right * Mathf.Sin(t * 0.13f) * 0.5f + eye.forward * Mathf.Min(t * 0.06f, 1.6f), eye.rotation); cam.fieldOfView = 46f;
        }
    }

    /// <summary>One night in twenty somebody sits in the back of the car. When you look again, nobody does.</summary>
    public class Passenger : MonoBehaviour
    {
        public Puppet body; bool seen, gone; void Start() => body.gameObject.SetActive(false);
        void Update()
        {
            if (gone) return; var n = Nonsense.Me; var a = Arrival.Instance; var me = PlayerAvatar.Local; if (n == null || !n.IsSpawned || a == null || me == null) return; bool on = n.Tonight.Value == Nonsense.Night.Passenger && a.Riding && PlayerAvatar.Players.Count < 4; if (body.gameObject.activeSelf != on) { body.gameObject.SetActive(on); if (on) body.Hold("sitting-idle", 0.4f); } if (!on) { if (seen) gone = true; return; }
            var cam = Camera.main; if (cam == null) return; float off = Vector3.Angle(cam.transform.forward, body.transform.position + Vector3.up * 0.9f - cam.transform.position); body.watch = cam.transform.position; if (off < 38f) seen = true; else if (seen && off > 80f) { gone = true; body.gameObject.SetActive(false); Sfx.At("cloth", body.transform.position + Vector3.up, 0.8f, 0.8f); }
        }
    }

    /// <summary>What everybody remembers about the night. One line for each of you.</summary>
    public static class Awards
    {
        public static List<(string who, string what)> Make()
        {
            var all = PlayerAvatar.Players; var list = new List<(float worth, PlayerAvatar who, string what)>(); if (all.Count == 0) return new List<(string, string)>(); void Add(PlayerAvatar p, float worth, string what) => list.Add((worth, p, what)); float most = 0, least = float.MaxValue; foreach (var p in all) { most = Mathf.Max(most, p.Meters.Value); least = Mathf.Min(least, p.Meters.Value); }
            foreach (var p in all)
            {
                if (p.Hugs.Value > 0) Add(p, 40 + p.Hugs.Value * 12, p.Hugs.Value == 1 ? "Hugged by a monster, and nobody took a picture" : "Most hugged by a monster, " + p.Hugs.Value + " times"); if (p.Falls.Value > 1) Add(p, 30 + p.Falls.Value * 6, "Fell over " + p.Falls.Value + " times"); if (p.Bumps.Value > 0) Add(p, 32 + p.Bumps.Value * 8, "Argued with " + (p.Bumps.Value == 1 ? "a door frame" : p.Bumps.Value + " door frames") + " and lost"); if (p.Tall.Value > 40) Add(p, 34 + p.Tall.Value * 0.12f, "Biggest head of the crew, for " + Span(p.Tall.Value)); if (p.Hid.Value > 45) Add(p, 28 + p.Hid.Value * 0.16f, "Knows the lockers by name, " + Span(p.Hid.Value) + " inside"); if (p.Jobs.Value > 5) Add(p, 26 + p.Jobs.Value * 1.5f, "Did the work, " + p.Jobs.Value + " times, and nobody noticed"); if (p.Stain.Value > 0) Add(p, 45, "Still " + new[] { "red", "blue", "yellow", "green" }[(p.Stain.Value - 1) % 4]); if (p.Meters.Value >= most && most > 300) Add(p, 27, "Walked " + p.Meters.Value + " meters to end up here"); if (all.Count > 1 && p.Meters.Value <= least) Add(p, 29, "Did nothing, looked good"); Add(p, 1, "Was there. Probably");
            }
            list.Sort((x, y) => y.worth.CompareTo(x.worth)); var result = new List<(string, string)>(); var had = new Dictionary<PlayerAvatar, int>(); int each = all.Count == 1 ? 3 : all.Count == 2 ? 2 : 1; for (int round = 1; round <= each; round++) foreach (var (worth, who, what) in list) { had.TryGetValue(who, out int n); if (n >= round || n > 0 && worth < 2 || result.Contains((who.Called, what))) continue; had[who] = n + 1; result.Add((who.Called, what)); } return result;
        }
        static string Span(int s) => s < 90 ? s + " seconds" : Mathf.RoundToInt(s / 60f) + " minutes";
    }
}
