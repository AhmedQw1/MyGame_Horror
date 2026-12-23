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
        public const float Pace = 0.42f, Fast = 2.3f;
        float moving, off; readonly List<float> swing = new List<float>(); AudioSource hum; Vector3 hookAt;
        void Awake() { Instance = this; foreach (var s in suits) swing.Add(Random.value * 6f); }
        void Start() => hum = Sfx.Endless(gameObject, "rail", 0f, 26f);

        /// <summary>Where the suit with this number hangs. Used by the game to keep hooks free of each other.</summary>
        public float At(int i) => (i + 0.5f) * Map.RailLength / suits.Length + off;

        void Update()
        {
            var g = GameDirector.Instance; bool on = g != null && g.Power.Value; moving = Mathf.MoveTowards(moving, on ? 1f : 0f, Time.deltaTime * 0.25f);
            if (g != null && g.IsSpawned && on) { float t = (float)(g.Now - g.PowerSince.Value); off = Mathf.Max(0f, t < 4f ? t * t * Pace / 8f : (t - 2f) * Pace); }
            var cam = Camera.main; float best = 99f; Vector3 near = transform.position;
            for (int i = 0; i < suits.Length; i++)
            {
                var p = Map.Rail(At(i), out var dir); float a = Time.time * 1.7f + swing[i]; float sway = moving * 3.2f + 0.5f;
                // A suit leans back a little while it is pulled along, and swings when the hook crosses a joint.
                var q = Quaternion.LookRotation(dir) * Quaternion.Euler(Mathf.Sin(a) * sway + moving * 2.5f, Mathf.Sin(a * 0.31f) * 16f * (0.4f + moving), Mathf.Cos(a * 0.8f) * sway);
                suits[i].SetPositionAndRotation(p, q);
                if (cam != null) { float d = (p - cam.transform.position).magnitude; if (d < best) { best = d; near = p; } }
            }
            hookAt = Vector3.Lerp(hookAt, near, Time.deltaTime * 4f); if (hum != null) { hum.transform.position = hookAt; Sfx.Fade(hum, moving); }
        }
    }
}
