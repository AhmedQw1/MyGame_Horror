using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// A line of bunting in the wind. The whole line swings a little, and every flag on it flutters on its own: calm air lets them hang, a gust
    /// lifts them and runs along the line from one flag to the next.
    /// </summary>
    public class Sway : MonoBehaviour
    {
        public float wide = 22f, late; Quaternion start; float swing, beat, wind; Mesh mesh; Vector3[] rest, now; float[] low, own; float length; Renderer drawn;
        /// <summary>How hard the wind blows right now, from 0 to 1.</summary>
        public static float Gust(float t) => Mathf.Clamp01(Mathf.PerlinNoise(t * 0.13f, 3.1f) * 1.5f - 0.35f);

        void Awake()
        {
            start = transform.localRotation; swing = late * 5f; beat = late * 9f; wind = Gust(Time.time - late); var f = GetComponentInChildren<MeshFilter>(); if (f == null || f.sharedMesh == null || !f.sharedMesh.isReadable) return;
            // How far below the line a point hangs says how much the air can move it. The line itself is where the flags have their upper edge.
            drawn = f.GetComponent<Renderer>(); mesh = f.mesh; mesh.MarkDynamic(); rest = mesh.vertices; now = (Vector3[])rest.Clone(); low = new float[rest.Length]; own = new float[rest.Length]; foreach (var p in rest) length = Mathf.Max(length, p.z);
            for (int i = 0; i < rest.Length; i++) { float k = Mathf.Clamp01(rest[i].z / length), line = -3.2f * k * (1 - k) * length / 16f; low[i] = Mathf.Clamp01((line - rest[i].y - 0.03f) / 0.33f); own[i] = Mathf.Round(rest[i].z / 0.55f); }
            var b = mesh.bounds; b.Expand(0.8f); mesh.bounds = b;
        }

        void Update()
        {
            // The steps are added up. Multiplying the whole time by a speed that changes made the flags jump, and more so the longer the night lasted.
            float dt = Mathf.Min(Time.deltaTime, 0.05f); wind = Mathf.Lerp(wind, Gust(Time.time - late), 1f - Mathf.Exp(-1.2f * dt)); swing += dt * (1.1f + wind * 0.9f); beat += dt * (2.2f + wind * 5.5f);
            transform.localRotation = start * Quaternion.AngleAxis((wind * 0.42f + (0.07f + wind * 0.1f) * Mathf.Sin(swing)) * wide, Vector3.forward);
            if (mesh == null || !drawn.isVisible) return; float lift = 0.05f + wind * 0.13f, flap = 0.012f + wind * 0.05f;
            for (int i = 0; i < rest.Length; i++)
            {
                float d = low[i]; if (d <= 0) continue; float n = own[i], a = Mathf.Sin(beat - n * 0.7f), b = Mathf.Sin(beat * 1.63f - n * 1.9f); var p = rest[i]; float out_ = (lift * (1f + 0.35f * a) + flap * b) * d;
                now[i] = new Vector3(p.x + out_, p.y + out_ * out_ * 1.6f * d, p.z + flap * 0.8f * a * d);
            }
            mesh.SetVertices(now);
        }
    }
}
