using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The overhead rail: a slow ring of empty suits. Every copy of the game works out the same places from the shared clock.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Rail : MonoBehaviour
    {
        public static Rail Instance { get; private set; }
        public Transform[] suits;
        /// <summary>Meters per second with the power on, and the speed for someone he has caught.</summary>
        public const float Pace = 0.42f, Fast = 3.7f;
        float moving, off; readonly List<float> swing = new List<float>(), riders = new List<float>(); bool[] swung; Vector3[] aside, force; AudioSource hum; Vector3 hookAt; float cloth;
        void Awake() { Instance = this; foreach (var s in suits) swing.Add(Random.value * 6f); }
        void Start() => hum = Sfx.Endless(gameObject, "rail", 0f, 26f);

        /// <summary>Where the suit with this number hangs. Used by the game to keep hooks free of each other.</summary>
        public float At(int i) => (i + 0.5f) * Map.RailLength / suits.Length + off;

        /// <summary>How far somebody at these feet moves a suit that hangs from this hook out of the way: nothing from 80 cm on, all of it when they stand in it.</summary>
        static void Push(Vector3 feet, Vector3 hook, ref Vector3 sum)
        {
            if (feet.y + 1.8f < hook.y - 2.1f || feet.y > hook.y - 0.6f) return; var d = hook - feet; d.y = 0; float far = d.magnitude; if (far > 0.8f) return; sum += (far > 0.03f ? d / far : Vector3.right) * (1f - far / 0.8f);
        }

        void Update()
        {
            var g = GameDirector.Instance; bool on = g != null && g.Power.Value; moving = Mathf.MoveTowards(moving, on ? 1f : 0f, Time.deltaTime * 0.25f);
            if (g != null && g.IsSpawned && on) { float t = (float)(g.Now - g.PowerSince.Value); off = Mathf.Max(0f, t < 4f ? t * t * Pace / 8f : (t - 2f) * Pace); }
            riders.Clear(); foreach (var r in PlayerAvatar.Players) if (r.OnRail is float at) riders.Add(at); swung ??= new bool[suits.Length]; aside ??= new Vector3[suits.Length]; force ??= new Vector3[suits.Length]; float step = Mathf.Min(Time.deltaTime, 0.05f); var cam = Camera.main; float best = 99f; Vector3 near = transform.position;
            for (int i = 0; i < suits.Length; i++)
            {
                var p = Map.Rail(At(i), out var dir); float a = Time.time * 1.7f + swing[i]; float sway = moving * 3.2f + 0.5f;
                // A suit leans back a little while it is pulled along, and swings when the hook crosses a joint.
                var q = Quaternion.LookRotation(dir) * Quaternion.Euler(Mathf.Sin(a) * sway + moving * 2.5f, Mathf.Sin(a * 0.31f) * 16f * (0.4f + moving), Mathf.Cos(a * 0.8f) * sway);
                // Whoever comes along the rail knocks the suits aside.
                float lift = 0; foreach (var r in riders) lift = Mathf.Max(lift, 1f - Mathf.Abs(Mathf.Repeat(At(i) - r + Map.RailLength * 0.5f, Map.RailLength) - Map.RailLength * 0.5f) / 1.7f); if (lift > 0) q *= Quaternion.Euler(0, 0, (i % 2 == 0 ? 74f : -74f) * Mathf.SmoothStep(0, 1, lift)); if (lift > 0.25f != swung[i]) { swung[i] = !swung[i]; if (swung[i]) Sfx.At("hook", p, 0.55f, 1.35f); }
                // Whoever walks into a suit pushes it away. It swings back, the way heavy cloth does.
                var want = Vector3.zero; foreach (var a_ in PlayerAvatar.Players) Push(a_.transform.position, p, ref want); if (g != null && g.hush != null) Push(g.hush.transform.position, p, ref want);
                if (want.sqrMagnitude > 0.05f && aside[i].sqrMagnitude < 0.02f && Time.time > cloth) { cloth = Time.time + 0.5f; Sfx.At("cloth", p + Vector3.down * 1.2f, 0.5f, 0.85f); }
                force[i] += ((want - aside[i]) * (want == Vector3.zero ? 26f : 90f) - force[i] * (want == Vector3.zero ? 3.2f : 13f)) * step; aside[i] += force[i] * step; if (aside[i].sqrMagnitude > 1e-5f) q = Quaternion.AngleAxis(Mathf.Min(46f, aside[i].magnitude * 40f), Vector3.Cross(aside[i], Vector3.up).normalized) * q;
                suits[i].SetPositionAndRotation(p, q);
                if (cam != null) { float d = (p - cam.transform.position).magnitude; if (d < best) { best = d; near = p; } }
            }
            hookAt = Vector3.Lerp(hookAt, near, Time.deltaTime * 4f); if (hum != null) { hum.transform.position = hookAt; Sfx.Fade(hum, moving); }
        }
    }
}
