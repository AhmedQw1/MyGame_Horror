using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A line of bunting in the wind. All lines get the same gusts, one after the other.</summary>
    public class Sway : MonoBehaviour
    {
        public float wide = 22f, late; Quaternion start; void Awake() => start = transform.localRotation;
        /// <summary>How hard the wind blows right now, from 0 to 1.</summary>
        public static float Gust(float t) => Mathf.Clamp01(Mathf.PerlinNoise(t * 0.13f, 3.1f) * 1.5f - 0.35f);
        void Update() { float t = Time.time - late, g = Gust(t); transform.localRotation = start * Quaternion.AngleAxis((g * 0.8f + (0.18f + g * 0.3f) * Mathf.Sin(t * (3.2f + g * 2f)) + 0.1f * Mathf.Sin(t * 7.7f)) * wide, Vector3.forward); }
    }
}
