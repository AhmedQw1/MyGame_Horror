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
            if (w == What.Alive) { var s = Closest(out var p); if (s == null) return; s.ServerGo(p, AliveLong); } was = w; fell = false; if (w == What.Disco) foreach (var q in G.workers) if (q.Up.Value) q.ServerDance(true); Since.Value = G.Now; Now_.Value = w; Debug.Log("[MonsterSuit] nonsense: " + w); if (w == What.Disco) Intercom.Me?.ServerSay("Employee of the week! Everybody dance!");
        }

        /// <summary>For tests.</summary>
        public void ServerNow(What w) { if (IsServer) Begin(w); }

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
}
