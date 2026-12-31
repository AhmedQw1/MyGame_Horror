using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>One lamp of the factory. Main lamps need the power, red ones only burn while it is off, the rest always do.</summary>
    public partial class Lamp : MonoBehaviour
    {
        public enum Kind { Main, Emergency, Always }
        public Kind kind;
        public Light bulb;
        public Renderer glass;
        public int slot;
        public Material on, off;
        /// <summary>0 steady, 1 a dying tube.</summary>
        public float broken;
        public bool mayShadow;
        /// <summary>Nobody sees the room it is in.</summary>
        [System.NonSerialized] public bool hidden;

        [AutoStaticsCleanup] public static readonly List<Lamp> all = new List<Lamp>();
        [AutoStaticsCleanup] public static bool power;
        /// <summary>How many lamps near you may cast shadows. Set by the graphics options.</summary>
        [AutoStaticsCleanup] public static int shadows = 4;
        [AutoStaticsCleanup] static float nextSort;

        float full, seed, darkUntil, nextFail, last = -1; bool colored; Color tone; Color Hue(int n) => Color.HSVToRGB(Mathf.Repeat(n * 0.382f + seed * 0.13f, 1f), 0.86f, 1f);

        void Awake() { full = bulb != null ? bulb.intensity : 1f; seed = Random.value * 100f; }
        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        /// <summary>Lamps near this spot go out for a moment. That is how you know he is close.</summary>
        public static void Scare(Vector3 at, float radius, float seconds)
        {
            foreach (var l in all) if (l.kind != Kind.Emergency && (l.transform.position - at).sqrMagnitude < radius * radius) l.darkUntil = Mathf.Max(l.darkUntil, Time.time + seconds * Random.Range(0.4f, 1f));
        }

        float sink = 1f, goneUntil; [AutoStaticsCleanup] static float nextGone; [AutoStaticsCleanup] static int hisFrame = -1; [AutoStaticsCleanup] static Hush his;
        /// <summary>The light gets weaker around him, softly, and comes back when he has gone on. When he hunts, the lamps behind him go out one after another, never more than two in a second.</summary>
        float Around()
        {
            if (hisFrame != Time.frameCount) { hisFrame = Time.frameCount; his = GameDirector.Instance != null && GameDirector.Instance.IsSpawned ? GameDirector.Instance.hush as Hush : null; if (his != null && (his.Away || his.Rides)) his = null; }
            float want = 1f, pace = Options.Now.calmLights ? 0.12f : 0.2f; if (his != null)
            {
                var h = HushHabits.Now; var d = transform.position - his.transform.position; float far = new Vector2(d.x, d.z).magnitude; if (Mathf.Abs(d.y - 2f) < 3f && far < h.sinkFar) { want = Mathf.Lerp(h.sinkTo, 1f, Mathf.InverseLerp(h.sinkFar * 0.45f, h.sinkFar, far)); pace = Options.Now.calmLights ? 0.3f : 0.9f; }
                if (his.State.Value == Mood.Chase && Time.time > nextGone && Time.time > goneUntil && far > 1f && far < 7f && Mathf.Abs(d.y - 2f) < 3f && Vector3.Dot(his.transform.forward, d) < -0.5f) { nextGone = Time.time + 0.55f; goneUntil = Time.time + h.lampsGone; Sfx.At("lamp_fail", transform.position, 0.5f, 0.8f); }
            }
            if (Time.time < goneUntil) { want = 0.03f; pace = Options.Now.calmLights ? 0.4f : 2.4f; } return sink = Mathf.MoveTowards(sink, want, pace * Time.deltaTime);
        }
        void Update() => Burn();
        /// <summary>Also called the moment its room comes into view, so nobody sees it dark for a frame.</summary>
        public void Burn()
        {
            bool burns = !hidden && (kind == Kind.Always || (kind == Kind.Main ? power : !power));
            float want = burns ? 1f : 0f;
            if (burns)
            {
                if (Time.time < darkUntil) want = Mathf.PerlinNoise(Time.time * 24f, seed) > 0.62f ? 0.5f : 0f;
                else if (broken > 0)
                {
                    if (Time.time > nextFail) nextFail = Time.time + Random.Range(0.3f, 7f) / broken;
                    if (nextFail - Time.time < 0.35f) want = Mathf.PerlinNoise(Time.time * 30f, seed) > 0.5f ? 1f : 0.06f;
                }
                if (kind == Kind.Emergency) want *= 0.72f + 0.28f * Mathf.Sin(Time.time * 1.7f + seed);
            }
            float party = kind == Kind.Main && burns ? Nonsense.Disco : 0f; if (party > 0 && bulb != null)
            {
                // Two changes a second at most, and soft ones. That is slower than what is dangerous for people with epilepsy.
                if (!colored) { colored = true; tone = bulb.color; } float beat = Time.time * (Options.Now.calmLights ? 0.5f : 1.05f) + seed; int n = Mathf.FloorToInt(beat); var c = Color.Lerp(Hue(n), Hue(n + 1), Mathf.SmoothStep(0, 1, Mathf.Clamp01((beat - n) * 2.2f - 0.6f))); bulb.color = Color.Lerp(tone, c, party); want *= Mathf.Lerp(1f, 1.35f, party);
            }
            else if (colored) { colored = false; bulb.color = tone; }
            if (kind != Kind.Emergency) want *= Around();
            if (!Mathf.Approximately(want, last))
            {
                if (bulb != null) { bulb.intensity = full * want; bulb.enabled = want > 0.001f; }
                if (glass != null && (want > 0.3f) != (last > 0.3f)) { var m = glass.sharedMaterials; m[slot] = want > 0.3f ? on : off; glass.sharedMaterials = m; }
                last = want;
            }
            if (all.Count > 0 && all[0] == this && Time.time > nextSort) { nextSort = Time.time + 0.4f; Sort(); }
        }

        static readonly List<(float, Lamp)> near = new List<(float, Lamp)>();
        /// <summary>Only the few lamps that matter for what you see now cast shadows.</summary>
        static void Sort()
        {
            var cam = Camera.main; if (cam == null) return;
            var p = cam.transform.position; var f = cam.transform.forward; near.Clear();
            foreach (var l in all) if (l.mayShadow && l.bulb != null && l.bulb.enabled) { var d = l.transform.position - p; float s = d.magnitude; if (Vector3.Dot(d, f) < -3f) s += 12f; near.Add((s, l)); }
            near.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            for (int i = 0; i < near.Count; i++) near[i].Item2.bulb.shadows = i < shadows && near[i].Item1 < 26f ? LightShadows.Soft : LightShadows.None;
        }
    }
}
