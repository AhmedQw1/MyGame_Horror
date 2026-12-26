using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Things that look as if they could be used, but are broken. Close to one of them a short line says so, without a key in front of it.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Duds : MonoBehaviour
    {
        public static Duds Instance { get; private set; }
        public Vector3[] at; public string[] text;
        void OnEnable() => Instance = this;

        /// <summary>The line for the thing right in front of these eyes, or null.</summary>
        public string Near(Transform eyes)
        {
            string found = null; float best = 16f;
            for (int i = 0; i < at.Length; i++)
            {
                var to = at[i] - eyes.position; float d = to.magnitude; if (d > 1.9f || d < 0.05f) continue; float off = Vector3.Angle(eyes.forward, to); if (off >= best) continue;
                if (d > 0.7f && Physics.Linecast(eyes.position, at[i] - to.normalized * 0.5f, 1, QueryTriggerInteraction.Ignore)) continue; best = off; found = text[i];
            }
            return found;
        }
    }
}
