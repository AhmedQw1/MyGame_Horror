using System;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// What every part of the outside sounds like. Pines along the road, air and drops in the tunnel, a sign that creaks, a lamp that hums, loose iron on a roof, and now and then an animal far away.
    /// There are long moments with nothing at all, above all in the dark stretch before the tunnel. While Mr. Hush hunts somebody, all of it keeps quiet, so nobody takes it for him.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Places : MonoBehaviour
    {
        /// <summary>A sound that comes back at the same place. With a gust means that the wind makes it.</summary>
        [Serializable] public class Spot { public string sound; public Vector3 at; public float every = 12, volume = 0.6f, range = 26; public bool gust; [NonSerialized] public float left; [NonSerialized] public bool blew; }
        [Serializable] public class Hum { public string sound; public Vector3 at; public float volume = 0.4f, range = 9; [NonSerialized] public AudioSource source; }
        public Spot[] spots = new Spot[0]; public Hum[] hums = new Hum[0]; public Vector3 tunnel; /** <summary>Where the siding crosses the street. The wheels tell you so.</summary> */ public float rails = float.NaN; float drove = float.NaN; AudioSource pines, hollow; float rare = 40f, quiet;

        void Start()
        {
            pines = Sfx.Endless(gameObject, "pines", 0f, 0f); hollow = Sfx.Endless(gameObject, "tunnel_air", 0f, 0f); foreach (var h in hums) { var g = new GameObject("Hum"); g.transform.SetParent(transform, false); g.transform.position = h.at; h.source = Sfx.Endless(g, h.sound, 0f, h.range); }
            foreach (var s in spots) s.left = UnityEngine.Random.value * s.every;
        }
        static bool Hunted() { var g = GameDirector.Instance; if (g == null || !g.IsSpawned) return false; foreach (var m in Monster.All) if (m is Hush h && h.IsSpawned && h.State.Value >= Mood.Approach && h.State.Value != Mood.Leave) return true; return false; }
        /// <summary>How much forest there is around a place, from 0 to 1.</summary>
        public static float Forest(Vector3 p)
        {
            if (p.z > -40f) return p.x < -26f && p.z < 2f ? 0.9f : p.x < -24f || p.x > 24f ? 0.42f : 0.25f; float s = Road.Near(p), f = Mathf.InverseLerp(Road.District + 30f, Road.District - 40f, s); f *= 1f - 0.55f * Mathf.InverseLerp(26f, 10f, Mathf.Abs(s - 246f)); /* the clearing of the station */
            return Mathf.Max(0.12f, f * (1f - 0.8f * Mathf.InverseLerp(405f, 450f, s) * Mathf.InverseLerp(640f, 600f, s)));
        }
        void LateUpdate()
        {
            var cam = Camera.main; bool on = cam != null && OpenAir.On; var p = cam != null ? cam.transform.position : default; bool under = on && Sight.Roof(p); var me = PlayerAvatar.Local; bool car = me != null && me.Riding; float g = Sway.Gust(Time.time), dt = Time.deltaTime; quiet = on && Hunted() ? 6f : Mathf.Max(0f, quiet - dt);
            float inside = on ? Mathf.InverseLerp(26f, 8f, Vector3.Distance(p, tunnel)) : 0f, open = !on ? 0f : (under ? 0.15f : car ? 0.5f : 1f) * (quiet > 0 ? 0.4f : 1f); Sfx.Fade(pines, open * Forest(p) * (1f - inside) * (0.5f + 0.8f * g)); Sfx.Fade(hollow, inside * (car ? 0.55f : 1f)); foreach (var h in hums) Sfx.Fade(h.source, on && !under ? h.volume : 0f);
            var van = Van.Instance; if (van != null && van.IsSpawned) { float z = van.transform.position.z; if (on && !float.IsNaN(drove) && (drove - rails) * (z - rails) < 0f && Mathf.Abs(z - drove) < 3f) Sfx.At("rail_bump", van.transform.position, Mathf.Clamp01(Mathf.Abs(van.Speed) / 7f)); drove = z; }
            if (!on || quiet > 0) return;
            foreach (var s in spots)
            {
                if ((s.at - p).sqrMagnitude > s.range * s.range) { s.left = Mathf.Min(s.left, s.every * 0.4f); continue; } bool now; if (s.gust) { bool blows = g > 0.34f; now = blows && !s.blew && UnityEngine.Random.value < 0.8f; s.blew = blows; s.left -= dt; now |= blows && s.left < 0; } else now = (s.left -= dt) < 0;
                if (!now) continue; s.left = s.every * UnityEngine.Random.Range(0.6f, 1.6f); Sfx.At(s.sound, s.at, s.volume * (s.gust ? 0.55f + 0.6f * g : 1f) * (car ? 0.7f : 1f), 1f, s.range);
            }
            // One thing far away, and then nothing for a long time. In the woods an owl, near the houses a dog.
            if (under || inside > 0.3f || (rare -= dt) > 0) return; rare = UnityEngine.Random.Range(65f, 150f); float wood = Forest(p); if (wood < 0.2f && p.z < -40f) { if (Road.Near(p) < Road.District) return; } bool owl = wood > 0.5f; var away = Quaternion.Euler(0, UnityEngine.Random.value * 360f, 0) * Vector3.forward * (owl ? 38f : 60f); Sfx.At(owl ? "owl" : "dog_far", p + away + Vector3.up * 7f, 0.8f, 1f, 110f);
        }
    }
}
