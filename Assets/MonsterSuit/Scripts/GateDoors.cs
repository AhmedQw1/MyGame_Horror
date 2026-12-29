using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The iron doors of the gatehouse. Nobody touched them for years, and they open for the car all the same: a jerk, a wait, and then all the way.
    /// How far they are open only comes from where the car is, so it looks the same for everybody and nothing has to be sent. Once the car is in, they stay open: that is the way home.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class GateDoors : MonoBehaviour
    {
        public Transform left, right; public float wide = 90f; float part = -1f; int said; /* only for test pictures */ public static float test = -1f;
        const float Start = -90f, End = -51f;

        static float Want()
        {
            if (test >= 0) return test;
            var a = Arrival.Instance; var van = Van.Instance; if (a == null || van == null || !a.IsSpawned || !van.IsSpawned || a.Stage.Value > Trip.Yard) return 1f;
            return Mathf.InverseLerp(Start, End, van.transform.position.z);
        }
        /// <summary>Rust: first it only jumps a little, then it holds, then it gives.</summary>
        static float Ease(float t) => t < 0.1f ? 0.05f * Mathf.SmoothStep(0, 1, t / 0.1f) : t < 0.2f ? 0.05f : Mathf.Lerp(0.05f, 1f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.2f, 1f, t)));

        void Update()
        {
            float want = Want(); if (part == want) return; bool first = part < 0; part = first ? want : Mathf.MoveTowards(part, want, Time.deltaTime * 0.7f); if (want < 0.01f) said = 0;
            left.localRotation = Quaternion.Euler(0, -wide * Ease(Mathf.Clamp01(part * 1.12f)), 0); right.localRotation = Quaternion.Euler(0, 180f + wide * Ease(Mathf.Clamp01(part * 1.12f - 0.12f)), 0);
            if (first) { if (want >= 1f) said = 3; return; }
            if (said == 0 && part > 0.01f) { said = 1; Sfx.At("gate", transform.position + Vector3.up, 0.7f, 0.62f, 90f); } else if (said == 1 && part > 0.22f) { said = 2; Sfx.At("door_open", transform.position + Vector3.up, 1f, 0.42f, 90f); } else if (said == 2 && part > 0.97f) { said = 3; Sfx.At("locker_shut", transform.position + Vector3.up, 0.9f, 0.5f, 70f); }
        }
    }
}
