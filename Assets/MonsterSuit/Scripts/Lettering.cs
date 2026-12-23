using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Stencilled text and numbers on things in the world. Made of flat pieces from one picture, so lamps and flashlights light it like paint.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class Lettering : MonoBehaviour
    {
        public const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789+-./:!?#%&() "; public const int Columns = 8, Rows = 7;
        [SerializeField] string text = ""; public float size = 0.1f, step = 0.62f; Mesh mesh; string shown;
        public string Text { get => text; set { if (text == value && shown == value) return; text = value; Build(); } }
        void OnEnable() => Build();
        void OnDestroy() { if (mesh != null) { if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh); } }

        /// <summary>The text looks along the object's forward axis.</summary>
        public void Build()
        {
            shown = text; if (mesh == null) mesh = new Mesh { name = "Lettering", hideFlags = HideFlags.DontSave }; mesh.Clear(); var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var u = new List<Vector2>(); var k = new List<int>(); string s = text.ToUpperInvariant(); float w = s.Length * step * size;
            for (int i = 0; i < s.Length; i++)
            {
                int c = Letters.IndexOf(s[i]); if (c < 0 || s[i] == ' ') continue; float x = w / 2 - (i + 0.5f) * step * size, h = size / 2; int b = v.Count; v.Add(new Vector3(x + h, -h, 0)); v.Add(new Vector3(x - h, -h, 0)); v.Add(new Vector3(x - h, h, 0)); v.Add(new Vector3(x + h, h, 0));
                float u0 = (c % Columns) / (float)Columns, v0 = 1f - (c / Columns + 1) / (float)Rows; u.Add(new Vector2(u0, v0)); u.Add(new Vector2(u0 + 1f / Columns, v0)); u.Add(new Vector2(u0 + 1f / Columns, v0 + 1f / Rows)); u.Add(new Vector2(u0, v0 + 1f / Rows)); for (int q = 0; q < 4; q++) { n.Add(Vector3.forward); t.Add(new Vector4(-1, 0, 0, -1)); } k.AddRange(new[] { b, b + 2, b + 1, b, b + 3, b + 2 });
            }
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, u); mesh.SetTriangles(k, 0); mesh.RecalculateBounds(); GetComponent<MeshFilter>().sharedMesh = mesh;
        }
    }
}
