using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>What you hear behind the main menu. No music, only the empty factory: air, wind and rain that come and go, water that drips, and far-off things that never come twice in a row.</summary>
    public class MenuAir : MonoBehaviour
    {
        static readonly (string name, float loud)[] far = { ("far_steps", 1f), ("far_door", 1f), ("far_pipe", 0.9f), ("far_groan", 0.85f), ("far_hook", 0.9f), ("far_steam", 0.8f), ("far_sewing", 0.75f), ("train", 0.3f) };
        /// <summary>The lamp that hums and fails.</summary>
        public Transform lamp;
        AudioSource air, wind, draft, roof, hum, rail; readonly List<int> bag = new List<int>(); int last = -1; float open, seed, dark, drip = 1.2f, next = 3.5f;

        void Start()
        {
            seed = Random.value * 100f; air = Sfx.Endless(gameObject, "factory", 0f, 0f); wind = Sfx.Endless(gameObject, "wind", 0f, 0f); draft = Sfx.Endless(gameObject, "wind", 0f, 30f); roof = Sfx.Endless(gameObject, "rain_roof", 0f, 0f); rail = Sfx.Endless(gameObject, "rail", 0f, 0f); hum = Sfx.Endless(lamp.gameObject, "power_hum", 0f, 22f);
            // the same recording at two speeds, once as wind around the building and once as a draft from a broken window on the left
            wind.pitch = 0.62f; draft.pitch = 0.91f; draft.transform.position = lamp.position + new Vector3(-13f, -1f, -2f);
        }

        /// <summary>A number between 0 and 1 that wanders slowly.</summary>
        float Drift(float pace, float at) => Mathf.Clamp01(Mathf.PerlinNoise(Time.time * pace, seed + at) * 1.3f - 0.15f);

        void Update()
        {
            open = Mathf.MoveTowards(open, 1f, Time.deltaTime / 3f); bool held = Time.time < dark; float calm = (held ? 0.3f : 1f) * open;
            Sfx.Fade(air, 0.42f * calm); Sfx.Fade(wind, (0.06f + 0.42f * Drift(0.09f, 0)) * calm); Sfx.Fade(draft, 0.55f * Drift(0.16f, 20) * calm); Sfx.Fade(roof, (0.18f + 0.4f * Drift(0.05f, 40)) * calm); Sfx.Fade(rail, 0.15f * open); Sfx.Fade(hum, held ? 0f : 0.4f * open);
            if ((drip -= Time.deltaTime) < 0) { drip = Random.Range(1.4f, 5.5f) * (Random.value < 0.2f ? 2f : 1f); Play("far_drip", Random.Range(0.5f, 1f)); }
            if ((next -= Time.deltaTime) < 0) { next = Random.Range(6f, 13f); var f = far[Draw()]; Play(f.name, f.loud * Random.Range(0.75f, 1f)); }
        }

        /// <summary>Everything comes once before anything comes again.</summary>
        int Draw()
        {
            if (bag.Count == 0) for (int i = 0; i < far.Length; i++) bag.Add(i);
            int k = Random.Range(0, bag.Count); if (bag[k] == last) k = (k + 1) % bag.Count; last = bag[k]; bag.RemoveAt(k); return last;
        }

        void Play(string name, float loud) { Sfx.Here(name, loud, Random.Range(0.94f, 1.05f)); if (AutoTest.Runs) Debug.Log("[Test] AIR " + Time.time.ToString("0.0") + " " + name); }

        /// <summary>The lamp fails: the building holds its breath.</summary>
        public void Dark(float seconds) { dark = Time.time + seconds; next = Mathf.Max(next, seconds + 2.5f); if (AutoTest.Runs) Debug.Log("[Test] AIR " + Time.time.ToString("0.0") + " dark"); }
        /// <summary>He stands somewhere else now. When you cannot see him, you may hear him walk behind you.</summary>
        public void Moved(Transform he, bool seen) { if (seen) { if (Random.value < 0.45f) Sfx.At("hush_snip", he.position + Vector3.up * 1.2f, 0.9f); } else if (Random.value < 0.75f) Play("far_heavy", 1f); }
        /// <summary>A suit goes past under the lamp.</summary>
        public void Pass(Vector3 at) { if (Random.value < 0.4f) Sfx.At("hook", at, Random.Range(0.3f, 0.6f), 0.9f); }
    }
}
