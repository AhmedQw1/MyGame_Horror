using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    public static partial class Outside
    {
        /// <summary>
        /// Finds out from how far away each joined piece is worth drawing. A mesh holds many things, so it is taken apart into the ones that hang together, and the biggest of them counts.
        /// Where many small things share a mesh with big ones they get a mesh of their own.
        /// </summary>
        static void Smalls(Transform on)
        {
            var what = new List<MeshRenderer>(); var until = new List<float>(); int split = 0, still = 0, small = 0;
            foreach (var r in on.GetComponentsInChildren<MeshRenderer>(true).ToArray())
            {
                var filter = r.GetComponent<MeshFilter>(); var mesh = filter.sharedMesh; if (mesh == null || mesh.subMeshCount != 1 || r.sharedMaterial == null) continue; var v = mesh.vertices; var tri = mesh.triangles; if (tri.Length == 0) continue;
                // What hangs together: triangles that share a corner, also where the corner exists twice.
                var up = Enumerable.Range(0, v.Length).ToArray(); int Root_(int i) { while (up[i] != i) i = up[i] = up[up[i]]; return i; } void Tie(int a, int b) { a = Root_(a); b = Root_(b); if (a != b) up[a] = b; }
                var same = new Dictionary<Vector3Int, int>(); for (int i = 0; i < v.Length; i++) { var key = Vector3Int.RoundToInt(v[i] * 100f); if (same.TryGetValue(key, out int o)) Tie(i, o); else same[key] = i; } for (int i = 0; i < tri.Length; i += 3) { Tie(tri[i], tri[i + 1]); Tie(tri[i], tri[i + 2]); }
                var box = new Dictionary<int, Bounds>(); foreach (int i in tri) { int q = Root_(i); if (box.TryGetValue(q, out var b)) { b.Encapsulate(v[i]); box[q] = b; } else box[q] = new Bounds(v[i], Vector3.zero); }
                // Long and thin counts less than wide and flat. Five points on a screen of 1080 lines is where a thing stops being one. What glows is seen from farther away.
                bool glows = r.sharedMaterial.name.StartsWith("lamp"); float Far(Bounds b) { var s = b.size; float a = Mathf.Max(s.x, s.y, s.z), c = Mathf.Min(s.x, s.y, s.z), m = s.x + s.y + s.z - a - c; return Mathf.Clamp(Mathf.Sqrt(a * m) * 180f * (glows ? 4f : 1f), 30f, 400f); }
                var far = box.ToDictionary(q => q.Key, q => Far(q.Value)); float most = far.Values.Max(); int little = 0; for (int i = 0; i < tri.Length; i += 3) if (far[Root_(tri[i])] < 90f) little++;
                if (most > 150f && little > 700)
                {
                    var keep = new List<int>(); var off = new List<int>(); for (int i = 0; i < tri.Length; i += 3) { var to = far[Root_(tri[i])] < 90f ? off : keep; to.Add(tri[i]); to.Add(tri[i + 1]); to.Add(tri[i + 2]); }
                    var second = Part(mesh, off, mesh.name + " small"); AssetDatabase.AddObjectToAsset(second, mesh); var main = Part(mesh, keep, mesh.name); EditorUtility.CopySerialized(main, mesh); Object.DestroyImmediate(main);
                    var g = Object.Instantiate(r.gameObject, r.transform.parent); g.name = second.name; g.GetComponent<MeshFilter>().sharedMesh = second; var own = g.GetComponent<MeshRenderer>(); what.Add(own); until.Add(far.Values.Where(q => q < 90f).Max()); split++;
                }
                if (most < 54f && r.shadowCastingMode != ShadowCastingMode.ShadowsOnly && r.shadowCastingMode != ShadowCastingMode.Off) { r.shadowCastingMode = ShadowCastingMode.Off; still++; }
                what.Add(r); until.Add(most < 260f ? most : 9999f); if (most < 260f) small++;
            }
            var d = on.gameObject.AddComponent<Distant>(); d.what = what.ToArray(); d.until = until.ToArray(); d.middle = what.Select(q => q.bounds.center).ToArray(); d.half = what.Select(q => q.bounds.extents).ToArray();
            Debug.Log("[MonsterSuit] " + on.name + ": " + small + " pieces are only drawn from nearby, " + split + " were taken apart, " + still + " small ones lost their shadow; closer than 60 m: " + until.Count(q => q < 60) + ", 100 m: " + until.Count(q => q < 100));
        }
        static Mesh Part(Mesh from, List<int> tri, string name)
        {
            var v = from.vertices; var n = from.normals; var t = from.tangents; var uv = from.uv; var map = new Dictionary<int, int>(); var order = new List<int>(); var use = new int[tri.Count]; for (int i = 0; i < use.Length; i++) { if (!map.TryGetValue(tri[i], out int k)) { map[tri[i]] = k = order.Count; order.Add(tri[i]); } use[i] = k; }
            var m = new Mesh { name = name, indexFormat = order.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.SetVertices(order.Select(i => v[i]).ToList()); m.SetNormals(order.Select(i => n[i]).ToList()); m.SetTangents(order.Select(i => t[i]).ToList()); m.SetUVs(0, order.Select(i => uv[i]).ToList()); m.SetTriangles(use, 0); m.RecalculateBounds(); return m;
        }
    }
}
