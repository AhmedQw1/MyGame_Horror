using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Moths around a lamp. One small mesh that is moved by hand and rests while nobody is near.</summary>
    public class Moths : MonoBehaviour
    {
        public int count = 6; public float wide = 0.5f; Mesh mesh; Vector3[] v; Renderer drawn; float seed;
        void Awake()
        {
            seed = transform.position.x * 3.7f + transform.position.z; mesh = new Mesh { name = "Moths" }; mesh.MarkDynamic(); v = new Vector3[count * 6]; var t = new int[count * 12]; var n = new Vector3[v.Length]; for (int i = 0; i < count; i++) for (int s = 0; s < 2; s++) { int a = i * 6 + s * 3, k = i * 12 + s * 6; t[k] = a; t[k + 1] = a + 1; t[k + 2] = a + 2; t[k + 3] = a; t[k + 4] = a + 2; t[k + 5] = a + 1; } for (int i = 0; i < n.Length; i++) n[i] = Vector3.up;
            mesh.vertices = v; mesh.normals = n; mesh.triangles = t; mesh.bounds = new Bounds(Vector3.zero, Vector3.one * wide * 3f); GetComponent<MeshFilter>().sharedMesh = mesh; drawn = GetComponent<Renderer>();
        }
        void OnDestroy() { if (mesh != null) Destroy(mesh); }
        void Update()
        {
            var cam = Camera.main; bool close = cam != null && OpenAir.On && (cam.transform.position - transform.position).sqrMagnitude < 22f * 22f; if (drawn.enabled != close) drawn.enabled = close; if (!close || !drawn.isVisible) return; float t = Time.time + seed;
            for (int i = 0; i < count; i++)
            {
                float a = t * (1.7f + i * 0.31f) + i * 2.4f, r = wide * (0.35f + 0.4f * Mathf.PerlinNoise(t * 0.7f, i * 7.1f)); var at = new Vector3(Mathf.Cos(a) * r, (Mathf.PerlinNoise(t * 0.9f + 40f, i * 3.3f) - 0.62f) * wide * 1.3f, Mathf.Sin(a * 1.13f) * r); var way = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)); var side = new Vector3(way.z, 0, -way.x); float up = Mathf.Sin(t * 47f + i * 1.9f), size = 0.016f + 0.004f * (i % 3);
                for (int s = 0; s < 2; s++) { var o = (s == 0 ? side : -side) * size * Mathf.Sqrt(1f - up * up * 0.8f) + Vector3.up * up * size * 0.9f; int k = i * 6 + s * 3; v[k] = at; v[k + 1] = at + o + way * size * 0.55f; v[k + 2] = at + o * 0.7f - way * size * 0.6f; }
            }
            mesh.vertices = v;
        }
    }
}
