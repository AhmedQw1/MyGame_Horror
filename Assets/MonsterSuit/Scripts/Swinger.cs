using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Something that turns slowly or swings, only for the eye. Everybody sees the same, because it follows the clock and not the picture.</summary>
    public class Swinger : MonoBehaviour
    {
        public Vector3 axis = Vector3.up; public float speed = 14f, swing, every = 1.6f, rest; /** <summary>Then the wind decides how far it swings.</summary> */ public bool windy; float beat; Quaternion start; void Awake() => start = transform.localRotation;
        void Update()
        {
            float t = Time.time; if (swing <= 0) { transform.localRotation = start * Quaternion.AngleAxis(t * speed % 360f, axis); return; }
            if (windy) { float g = Sway.Gust(t); beat += Mathf.Min(Time.deltaTime, 0.05f) * 6.28318f / every; transform.localRotation = start * Quaternion.AngleAxis((0.12f + 0.88f * g) * swing * Mathf.Sin(beat) + g * swing * 0.25f, axis); return; }
            // It waves, gets tired, and starts again with a jerk.
            float round = every * 4 + rest, at = t % round, a = at < every * 4 ? Mathf.Sin(at / every * Mathf.PI * 2) : 0; transform.localRotation = start * Quaternion.AngleAxis(a * swing + Mathf.Sin(t * 31f) * 0.25f, axis);
        }
    }
}
