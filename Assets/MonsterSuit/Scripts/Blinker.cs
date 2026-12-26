using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Old lamps on a string. Some of them still burn, one after the other.</summary>
    public class Blinker : MonoBehaviour
    {
        public Renderer[] groups; public Light glow; public float pace = 1.7f; float full; void Awake() { if (glow != null) full = glow.intensity; }
        void Update()
        {
            bool calm = Options.Now.calmLights; float t = Time.time * pace; int on = 0; for (int i = 0; i < groups.Length; i++) { bool lit = calm || (int)(t + i) % groups.Length != 0 && Mathf.PerlinNoise(t * 1.3f, i * 7.7f) > 0.3f; if (groups[i].enabled != lit) groups[i].enabled = lit; if (lit) on++; }
            if (glow != null) glow.intensity = full * on / Mathf.Max(1, groups.Length);
        }
    }
}
