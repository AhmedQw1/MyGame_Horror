using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Once or twice a night the factory does something that has no reason. Never while somebody is hunted, never two in a row, and it stops when he comes near.
    /// It also decides if this is one of the rare nights.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Nonsense : NetworkBehaviour
    {
        public enum What : byte { Nothing, Disco, Gravity, Alive, Parade } public enum Night : byte { Normal, Birthday, Small, Passenger, Ovation }
        public static Nonsense Me { get; private set; }
        public Stroller[] things; public Parade parade; public GameObject hat; public Transform[] loose;
        public readonly NetworkVariable<What> Now_ = new NetworkVariable<What>(); public readonly NetworkVariable<double> Since = new NetworkVariable<double>(); public readonly NetworkVariable<Night> Tonight = new NetworkVariable<Night>();
        /// <summary>How many meters loose things hang above the floor right now, from 0 to 1.</summary>
        public static float Lift { get; private set; } public static float Disco { get; private set; }
        static GameDirector G => GameDirector.Instance; float next, tick, parades; int left; What was; AudioSource music; bool fell, hats, small, clapped; Vector3[] floor; Vector3 center = Vector3.one * 999; float[] rise;
        void OnEnable() => Me = this; void OnDisable() { if (Me == this) Me = null; Lift = Disco = 0; }
        const float DiscoLong = 12.5f, Up = 6.2f, AliveLong = 11f;

        public override void OnNetworkSpawn()
        {
            music = Sfx.Endless(gameObject, "disco", 0f, 0f); foreach (var l in loose) l.gameObject.SetActive(false); if (!IsServer) return; left = Random.value < 0.5f ? 1 : 2; string rare = AutoTest.Arg("-msrare"); float r = Random.value; Tonight.Value = rare != null ? (Night)int.Parse(rare) : r < 0.05f ? Night.Birthday : r < 0.1f ? Night.Small : r < 0.15f ? Night.Passenger : r < 0.2f ? Night.Ovation : Night.Normal; if (Tonight.Value != Night.Normal) Debug.Log("[MonsterSuit] a rare night: " + Tonight.Value);
        }
        public float Time_ => (float)(G.Now - Since.Value);

        // ---------- the server picks ----------

        void Think()
        {
            if (Now_.Value != What.Nothing)
            {
                float t = Time_; bool stop = t > (Now_.Value == What.Disco ? DiscoLong : Now_.Value == What.Gravity ? Up + 1.5f : Now_.Value == What.Alive ? AliveLong : Parade.Long); if (Now_.Value != What.Gravity && Now_.Value != What.Parade && !Intercom.Quiet(13f)) stop = true;
                if (Now_.Value == What.Gravity && !fell && t > Up) { fell = true; foreach (var p in PlayerAvatar.Players) if (!p.Gone) { G.ServerNoise(p.transform.position, 13f); break; } } if (!stop) return; if (Now_.Value == What.Disco) foreach (var w in G.workers) if (w.Up.Value) w.ServerDance(false); foreach (var s in things) s.ServerStop(); Now_.Value = What.Nothing; next = Time.time + Random.Range(170f, 320f); return;
            }
            if (!G.Power.Value || G.State.Value != Phase.Night) return; if (next <= 0) next = Time.time + Random.Range(80f, 200f); if (Time.time < tick) return; tick = Time.time + 1f; string force = AutoTest.Arg("-msevent"); if (force != null && was == What.Nothing) { Begin((What)int.Parse(force)); return; } if (Show.Busy || !Intercom.Quiet(18f)) return;
            // The parade comes to those who are outside.
            if (parades < 1 && was != What.Parade) foreach (var p in PlayerAvatar.Players) if (!p.Gone && parade.Near(p.transform.position)) { parades += Random.value < 0.04f ? 1 : 0; if (parades >= 1) { Begin(What.Parade); return; } }
            if (left <= 0 || Time.time < next) return; var can = new List<What> { What.Disco, What.Gravity }; if (Closest(out _) != null) { can.Add(What.Alive); can.Add(What.Alive); } can.RemoveAll(w => w == was); left--; Begin(can[Random.Range(0, can.Count)]);
        }
        Stroller Closest(out PlayerAvatar who) { who = null; Stroller s = null; float near = 13f; foreach (var t in things) foreach (var p in PlayerAvatar.Players) { if (p.Gone || p.HiddenIn != null) continue; float d = Map.Far(p.transform.position, t.transform.position); if (d < near) { near = d; s = t; who = p; } } return s; }
        void Begin(What w)
        {
            was = w; fell = false; if (w == What.Alive) { var s = Closest(out var p); if (s == null) return; s.ServerGo(p, AliveLong); } if (w == What.Disco) foreach (var q in G.workers) if (q.Up.Value) q.ServerDance(true); Since.Value = G.Now; Now_.Value = w; Debug.Log("[MonsterSuit] nonsense: " + w); if (w == What.Disco) Intercom.Me?.ServerSay("Employee of the week! Everybody dance!");
        }

        // ---------- what everybody sees ----------

        void Update()
        {
            if (!IsSpawned || G == null || !G.IsSpawned) return; if (IsServer && Time.deltaTime > 0) Think(); float t = Time_; var w = Now_.Value; Disco = Mathf.MoveTowards(Disco, w == What.Disco && t < DiscoLong - 0.5f ? 1f : 0f, Time.deltaTime * 3f); Sfx.Fade(music, w == What.Disco ? 1f : 0f); Float(w == What.Gravity ? t : -1f); Rare();
        }

        void Float(float t)
        {
            float was_ = Lift; Lift = t < 0 ? 0 : t < Up ? Mathf.SmoothStep(0, 1, Mathf.Min(t / 1.6f, 1f)) : Mathf.Max(0, 1f - (t - Up) * (t - Up) * 9f); if (was_ <= 0 && Lift > 0) { Sfx.Here("gravity", 0.8f); Loose(true); } if (was_ > 0 && Lift <= 0) { var c = Camera.main; if (c != null) { Sfx.At("boxes", c.transform.position + Vector3.down); Sfx.At("fall", c.transform.position + c.transform.forward * 3f); } var me = PlayerAvatar.Local; if (me != null) me.Shake(1.2f); } if (Lift <= 0 && t < 0) { if (floor != null) Loose(false); return; } if (floor == null) return;
            for (int i = 0; i < loose.Length; i++) { float h = rise[i]; loose[i].position = floor[i] + Vector3.up * (h * Lift + Mathf.Sin(Time.time * 1.3f + i) * 0.05f * Lift); loose[i].Rotate(new Vector3(i % 3 - 1, 1, i % 2) * (22f * Lift * Time.deltaTime), Space.World); }
        }
        /// <summary>Small things that nobody noticed before rise from the floor around you.</summary>
        void Loose(bool on)
        {
            if (!on) { floor = null; foreach (var l in loose) l.gameObject.SetActive(false); return; } var me = PlayerAvatar.Local; if (me == null || AutoTest.Silent) return; floor = new Vector3[loose.Length]; rise = new float[loose.Length]; var from = me.transform.position; for (int i = 0; i < loose.Length; i++) { var o = Random.insideUnitCircle; var p = from + new Vector3(o.x, 0, o.y).normalized * Random.Range(1.3f, 6.5f); var eyes = from + Vector3.up * 1.2f; var flat = p + Vector3.up * 1.2f; if (!Map.Clear(eyes, flat) || !Physics.Raycast(flat, Vector3.down, out var hit, 1.6f, 1, QueryTriggerInteraction.Ignore)) { floor[i] = Vector3.down * 50f; continue; } floor[i] = hit.point + Vector3.up * 0.04f; rise[i] = Random.Range(0.5f, 1.7f); loose[i].gameObject.SetActive(true); loose[i].rotation = Random.rotation; }
        }

        void Rare()
        {
            var n = Tonight.Value; if (n == Night.Birthday && !hats && hat != null) { hats = true; foreach (var p in FindObjectsByType<Puppet>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { if (p.GetComponentInParent<Worker>(true) == null && p.GetComponentInParent<Hush>(true) == null) continue; bool he = p.GetComponentInParent<Hush>(true) != null; var bone = p.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head); if (bone == null) continue; var h = Instantiate(hat, bone); h.SetActive(true); h.transform.SetPositionAndRotation(bone.position + p.transform.up * (he ? 0.3f : 0.52f), p.transform.rotation * Quaternion.Euler(0, 0, -9)); } }
            if (n == Night.Small && !small) { small = true; foreach (var m in Monster.All) if (m.Puppet != null) m.Puppet.transform.localScale *= 0.56f; }
            if (n == Night.Ovation && !clapped && G.State.Value == Phase.Night) { clapped = true; if (G.Now - G.StartedAt.Value < 5) StartCoroutine(Clap()); }
        }
        System.Collections.IEnumerator Clap() { yield return new WaitForSeconds(2.4f); Sfx.Here("applause", 0.35f, 0.9f); yield return new WaitForSeconds(3f); Sfx.Here("applause", 0.22f, 0.86f); }
    }

    /// <summary>A thing that is alive for ten seconds. It hops after you, and then it is a thing again.</summary>
    public class Stroller : NetworkBehaviour
    {
        public Transform body; public readonly NetworkVariable<bool> Alive = new NetworkVariable<bool>(); UnityEngine.AI.NavMeshAgent agent; PlayerAvatar who; float until, hop; Vector3 home; Quaternion turned; bool up; NetworkVariable<byte> dummy;
        void Awake() { agent = GetComponent<UnityEngine.AI.NavMeshAgent>(); agent.enabled = false; home = transform.position; turned = transform.rotation; }
        public void ServerGo(PlayerAvatar p, float seconds) { who = p; until = Time.time + seconds; agent.enabled = true; agent.Warp(Map.Ground(transform.position)); Alive.Value = true; }
        public void ServerStop() { if (!Alive.Value) return; Alive.Value = false; agent.enabled = false; }
        void Update()
        {
            if (!IsSpawned) return; if (IsServer) { if (Alive.Value) { if (who == null || who.Gone || Time.time > until) ServerStop(); else { float d = Vector3.Distance(transform.position, who.transform.position); agent.speed = Mathf.Clamp(d * 0.9f, 1.2f, 3f); agent.isStopped = d < 1.5f; if (!agent.isStopped) agent.SetDestination(who.transform.position); } } else if (Time.time > until + 40f && (transform.position - home).sqrMagnitude > 1f) { bool seen = false; foreach (var p in PlayerAvatar.Players) if (p.InPlay && (Vector3.Distance(p.transform.position, transform.position) < 16f || Vector3.Distance(p.transform.position, home) < 12f)) seen = true; if (!seen) GetComponent<Unity.Netcode.Components.NetworkTransform>().Teleport(home, turned, transform.localScale); else until = Time.time - 30f; } }
            if (Alive.Value || hop > 0) { float was = hop; hop += Time.deltaTime * 2.6f; if (Mathf.Floor(hop) > Mathf.Floor(was)) { Sfx.At("bonk", transform.position, 0.45f, 1.5f, 12f); if (!Alive.Value) hop = 0; } float k = hop % 1f; body.localPosition = Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.16f; body.localRotation = Quaternion.Euler(Mathf.Sin(k * Mathf.PI * 2) * 9f, 0, Mathf.Sin(hop * Mathf.PI) * 8f); }
        }
    }

    /// <summary>
    /// The midnight parade: seven empty suits march through the float graveyard to a band that is not there. Stand still, or march along in step.
    /// Whoever runs past them is out of line, and that they do not forgive.
    /// </summary>
    public class Parade : NetworkBehaviour
    {
        public Puppet[] band; public Transform[] path; public Dance[] steps; public const float Long = 52f, Pace = 1.25f, Gap = 1.7f; float length; float[] along; AudioSource drum, organ; float angry = -1, tick; public readonly NetworkVariable<bool> Broken = new NetworkVariable<bool>(); static GameDirector G => GameDirector.Instance;
        void Awake() { along = new float[path.Length]; for (int i = 1; i < path.Length; i++) along[i] = along[i - 1] + Vector3.Distance(path[i].position, path[i - 1].position); length = along[path.Length - 1]; }
        public override void OnNetworkSpawn() { drum = Sfx.Endless(band[0].gameObject, "drum", 0f, 40f); organ = Sfx.Endless(band[3].gameObject, "organ", 0f, 46f); foreach (var b in band) b.gameObject.SetActive(true); Hide(); }
        public bool Near(Vector3 p) { if (p.y > 3f) return false; foreach (var q in path) if (Vector3.Distance(q.position, p) < 13f) return true; return false; }
        void Hide() { foreach (var b in band) foreach (var r in b.GetComponentsInChildren<Renderer>(true)) r.enabled = false; shown = false; } bool shown;
        Vector3 On(float d, out Vector3 dir) { d = Mathf.Clamp(d, 0, length); int i = 1; while (i < path.Length - 1 && along[i] < d) i++; var a = path[i - 1].position; var b = path[i].position; dir = b - a; dir.y = 0; dir.Normalize(); return Vector3.Lerp(a, b, (d - along[i - 1]) / Mathf.Max(0.01f, along[i] - along[i - 1])); }

        void Update()
        {
            var n = Nonsense.Me; if (!IsSpawned || n == null || !n.IsSpawned) return; bool on = n.Now_.Value == Nonsense.What.Parade; float t = on ? n.Time_ : 0; if (on != shown) { if (on) { shown = true; angry = -1; foreach (var b in band) foreach (var r in b.GetComponentsInChildren<Renderer>(true)) r.enabled = true; if (IsServer) Broken.Value = false; } else Hide(); } Sfx.Fade(drum, on ? 0.8f : 0f); Sfx.Fade(organ, on && !Broken.Value ? 1f : 0f); if (!on) return; if (Broken.Value && angry < 0) { angry = t; foreach (var b in band) b.Act("zombie-yell", 1f, 2.2f); Sfx.At("worker_scream", band[2].transform.position + Vector3.up * 1.6f); }
            float d0 = angry < 0 ? t * Pace : angry * Pace + Mathf.Max(0, t - angry - 2.4f) * 3.4f; for (int i = 0; i < band.Length; i++) { float d = d0 - i * Gap + 1f; bool here = d > 0 && d < length; if (band[i].gameObject.activeSelf != here) band[i].gameObject.SetActive(here); if (!here) continue; var p = On(d, out var dir); band[i].transform.position = p; if (dir != Vector3.zero) band[i].transform.rotation = Quaternion.Slerp(band[i].transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 6f); steps[i].power = angry < 0 ? 0.55f : 0f; steps[i].style = 2; steps[i].shift = i * Mathf.PI; band[i].walk = angry < 0 ? "walk-formal" : "zombie-run"; band[i].walkPace = angry < 0 ? 1.25f : 3f; band[i].run = "zombie-run"; }
            if (!IsServer || Broken.Value || Time.time < tick) return; tick = Time.time + 0.25f; foreach (var p in PlayerAvatar.Players)
            {
                if (p.Gone || p.Suit.Value || p.HiddenIn != null || p.ServerSpeed < 0.5f) continue; float near = 99; int k = 0; for (int i = 0; i < band.Length; i++) { if (!band[i].gameObject.activeSelf) continue; float d = Vector3.Distance(band[i].transform.position, p.transform.position); if (d < near) { near = d; k = i; } } if (near > 8f || !Map.Clear(band[k].transform.position + Vector3.up * 1.6f, p.Chest)) continue; if (near < 3.6f && p.ServerSpeed < 2.4f && Vector3.Dot(p.ServerWay, band[k].transform.forward) > 0.6f) continue; Broken.Value = true; G.ServerAlarm(p.transform.position, p); return;
            }
        }
    }
}
