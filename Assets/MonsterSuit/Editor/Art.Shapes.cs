using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Round and soft shapes that are not on any lathe: heads, pipes seen from inside.</summary>
    public static partial class Art
    {
        /// <summary>The strip between two rings of a pipe, seen from inside.</summary>
        static internal void Skin(string look, Vector3[] a, Vector3[] an, Vector3[] b, Vector3[] bn, float la, float lb, Vector3 along, Vector3 room)
        {
            var q = In(Mat(look), room, 1); int w = a.Length, s = q.v.Count; float wide = (a[1] - a[0]).magnitude;
            for (int r = 0; r < 2; r++) for (int k = 0; k < w; k++) { q.v.Add(r == 0 ? a[k] : b[k]); q.n.Add(r == 0 ? an[k] : bn[k]); q.t.Add(new Vector4(along.x, along.y, along.z, 1)); q.uv.Add(new Vector2(r == 0 ? la : lb, k * wide)); }
            for (int k = 0; k < w - 1; k++) { int i = s + k; q.tri.AddRange(new[] { i, i + 1, i + w, i + 1, i + w + 1, i + w }); }
        }

        /// <summary>A skin over a net of points, shaded round. Its front is the side of the eye. Rows may close to rings.</summary>
        public static void Net(string look, Vector3[,] p, Vector3 eye, Vector3 room, int shadows = 1)
        { using var track_ = Track("net " + look);
            int a = p.GetLength(0), c = p.GetLength(1); var q = In(Mat(look), room, shadows); int s = q.v.Count; bool ring = (p[a / 2, 0] - p[a / 2, c - 1]).sqrMagnitude < 1e-8f; var u = new float[a]; var w = new float[c]; for (int i = 1; i < a; i++) u[i] = u[i - 1] + (p[i, c / 2] - p[i - 1, c / 2]).magnitude; for (int k = 1; k < c; k++) w[k] = w[k - 1] + (p[a / 2, k] - p[a / 2, k - 1]).magnitude;
            Vector3 Along(int i, int k) => p[Mathf.Min(i + 1, a - 1), k] - p[Mathf.Max(i - 1, 0), k]; Vector3 Across(int i, int k) => p[i, k < c - 1 ? k + 1 : ring ? 1 : k] - p[i, k > 0 ? k - 1 : ring ? c - 2 : k];
            float side = Vector3.Dot(Vector3.Cross(Along(a / 2, c / 2), Across(a / 2, c / 2)), eye - p[a / 2, c / 2]) > 0 ? 1 : -1;
            for (int i = 0; i < a; i++) for (int k = 0; k < c; k++) { var l = Along(i, k); var r = Across(i, k); if (r.sqrMagnitude < 1e-10f) r = Across(Mathf.Clamp(i, 1, a - 2), k); var n = Vector3.Cross(l, r).normalized * side; var t = l.normalized; q.v.Add(p[i, k]); q.n.Add(n); q.t.Add(new Vector4(t.x, t.y, t.z, Vector3.Dot(Vector3.Cross(n, t), r) > 0 ? 1 : -1)); q.uv.Add(new Vector2(u[i], w[k])); }
            for (int i = 0; i < a - 1; i++) for (int k = 0; k < c - 1; k++) { int A = s + i * c + k, B = A + c; q.tri.AddRange(side > 0 ? new[] { A, B, B + 1, A, B + 1, A + 1 } : new[] { A, B + 1, B, A, A + 1, B + 1 }); }
        }

        /// <summary>A flat piece with four free corners, in order around it.</summary>
        public static void Quad(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 front, int shadows = 1)
        { using var track_ = Track("quad " + look);
            var q = In(Mat(look), (a + c) / 2, shadows); int s = q.v.Count; var n = Vector3.Cross(b - a, d - a).normalized; bool flip = Vector3.Dot(n, front) < 0; if (flip) n = -n; var r = (b - a).normalized; float w = (b - a).magnitude, h = (d - a).magnitude; foreach (var (p, uv) in new[] { (a, new Vector2(0, h)), (b, new Vector2(w, h)), (c, new Vector2(w, 0)), (d, Vector2.zero) }) { q.v.Add(p); q.n.Add(n); q.t.Add(new Vector4(r.x, r.y, r.z, -1)); q.uv.Add(uv); } q.tri.AddRange(flip ? new[] { s, s + 2, s + 1, s, s + 3, s + 2 } : new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
        }

        /// <summary>One tile of a picture on a card, both sides. The light sees it as if it looked along n, so that leaves on a wall do not each get a brightness of their own.</summary>
        public static void Card(string look, Vector3 c, Vector3 right, Vector3 up, Rect tile, Vector3 n, int shadows = 0)
        { using var track_ = Track("card " + look);
            var b = In(Mat(look), c + n * 0.2f, shadows); int k = b.v.Count; var r = right.normalized; foreach (var (x, y) in new[] { (-1, -1), (-1, 1), (1, 1), (1, -1) }) { b.v.Add(c + right * 0.5f * x + up * 0.5f * y); b.n.Add(n); b.t.Add(new Vector4(r.x, r.y, r.z, -1)); b.uv.Add(new Vector2(x < 0 ? tile.xMin : tile.xMax, y < 0 ? tile.yMin : tile.yMax)); }
            bool front = Vector3.Dot(Vector3.Cross(up, right), n) > 0; b.tri.AddRange(front ? new[] { k, k + 1, k + 2, k, k + 2, k + 3 } : new[] { k, k + 2, k + 1, k, k + 3, k + 2 });
        }

        /// <summary>A flat board sawn to a shape. Its front looks along z of the turn. The outline goes once around, either way. Both sides are painted, the edge stays bare.</summary>
        public static void Board(string front, string edge, Vector3 at, Quaternion turn, IList<Vector2> outline, float thick, int shadows = 1)
        { using var track_ = Track("board " + front);
            var p = outline.ToList(); float area = 0; for (int i = 0; i < p.Count; i++) { var a = p[i]; var c = p[(i + 1) % p.Count]; area += a.x * c.y - c.x * a.y; } if (area < 0) p.Reverse(); var tri = Ears(p); Vector3 W(Vector2 q, float z) => at + turn * new Vector3(q.x, q.y, z);
            foreach (int s in new[] { 1, -1 })
            {
                var n = turn * Vector3.forward * s; var r = turn * Vector3.right * -s; var b = In(Mat(front), at + n * 0.1f, shadows); int k = b.v.Count; foreach (var q in p) { b.v.Add(W(q, s * thick / 2)); b.n.Add(n); b.t.Add(new Vector4(r.x, r.y, r.z, -1)); b.uv.Add(new Vector2(-s * q.x, q.y)); }
                for (int i = 0; i < tri.Count; i += 3) b.tri.AddRange(s > 0 ? new[] { k + tri[i], k + tri[i + 1], k + tri[i + 2] } : new[] { k + tri[i], k + tri[i + 2], k + tri[i + 1] });
            }
            var e = In(Mat(edge), at, shadows); float along = 0; for (int i = 0; i < p.Count; i++)
            {
                var a = p[i]; var c = p[(i + 1) % p.Count]; var d = c - a; float L = d.magnitude; if (L < 1e-5f) continue; var n = turn * new Vector3(d.y, -d.x, 0).normalized; var r = turn * new Vector3(d.x, d.y, 0).normalized; int k = e.v.Count; foreach (var (q, z, u) in new[] { (a, thick / 2, along), (c, thick / 2, along + L), (c, -thick / 2, along + L), (a, -thick / 2, along) }) { e.v.Add(W(q, z)); e.n.Add(n); e.t.Add(new Vector4(r.x, r.y, r.z, -1)); e.uv.Add(new Vector2(u, z)); }
                bool way = Vector3.Dot(Vector3.Cross(e.v[k + 1] - e.v[k], e.v[k + 2] - e.v[k]), n) > 0; e.tri.AddRange(way ? new[] { k, k + 1, k + 2, k, k + 2, k + 3 } : new[] { k, k + 2, k + 1, k, k + 3, k + 2 }); along += L;
            }
        }
        /// <summary>Cuts a shape into triangles, one ear after the other.</summary>
        static List<int> Ears(IList<Vector2> p)
        {
            var left = Enumerable.Range(0, p.Count).ToList(); var tri = new List<int>(); float C(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); int guard = 0;
            while (left.Count > 3 && guard++ < 10000)
            {
                bool cut = false; for (int i = 0; i < left.Count; i++)
                {
                    int a = left[(i + left.Count - 1) % left.Count], b = left[i], c = left[(i + 1) % left.Count]; if (C(p[a], p[b], p[c]) <= 1e-9f) continue; bool free = true;
                    foreach (int o in left) if (o != a && o != b && o != c && C(p[a], p[b], p[o]) >= 0 && C(p[b], p[c], p[o]) >= 0 && C(p[c], p[a], p[o]) >= 0) { free = false; break; }
                    if (!free) continue; tri.AddRange(new[] { a, b, c }); left.RemoveAt(i); cut = true; break;
                }
                if (!cut) break;
            }
            tri.AddRange(left.Take(3)); return tri;
        }

        /// <summary>The shape of a ball to bump into, with the same holes.</summary>
        public static void SolidBall(string name, Vector3 at, Vector3 size, int sides, int rows, Func<Vector3, bool> cut, Quaternion turn)
        {
            Vector3 Unit(int i, int k) { float u = k * Mathf.PI * 2 / sides, v = i * Mathf.PI / rows; return new Vector3(Mathf.Sin(v) * Mathf.Sin(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Cos(u)); } var p = new List<Vector3>(); var t = new List<int>(); int w = sides + 1;
            for (int i = 0; i <= rows; i++) for (int k = 0; k <= sides; k++) p.Add(Vector3.Scale(Unit(i, k), size / 2)); for (int i = 0; i < rows; i++) for (int k = 0; k < sides; k++) if (cut == null || !cut(((Unit(i, k) + Unit(i + 1, k + 1)) / 2).normalized)) { int q = i * w + k; t.AddRange(new[] { q, q + w, q + 1, q + 1, q + w, q + w + 1 }); }
            var m = new Mesh { name = name + " solid" }; m.SetVertices(p); m.SetTriangles(t, 0); m.RecalculateBounds(); var g = Body(name, level); g.localPosition = at; g.localRotation = turn; g.gameObject.AddComponent<MeshCollider>().sharedMesh = m;
        }

        /// <summary>A round body with three sizes. Cut leaves out the parts it says yes to, for a mouth or eye holes. Shape can push every point in or out.</summary>
        public static void Ball(string look, Vector3 at, Vector3 size, int sides = 32, int rows = 20, Func<Vector3, bool> cut = null, Quaternion? turn = null, bool inside = false, int shadows = 1, Func<Vector3, float> shape = null, Vector3? room = null)
        { using var track_ = Track("ball " + look);
            var b = In(Mat(look), room ?? at, shadows); var q = turn ?? Quaternion.identity; int s = b.v.Count; float around = Mathf.PI * (size.x + size.z) / 2;
            Vector3 Unit(int i, int k) { float u = k * Mathf.PI * 2 / sides, v = i * Mathf.PI / rows; return new Vector3(Mathf.Sin(v) * Mathf.Sin(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Cos(u)); }
            Vector3 Point(Vector3 u) => Vector3.Scale(u, size / 2) * (shape != null ? shape(u) : 1f);
            for (int i = 0; i <= rows; i++) for (int k = 0; k <= sides; k++)
            {
                var u = Unit(i, k); var n = new Vector3(u.x / size.x, u.y / size.y, u.z / size.z).normalized; if (shape != null && i > 0 && i < rows) { var dx = Point(Unit(i, k) + Vector3.Cross(Vector3.up, u).normalized * 0.02f) - Point(Unit(i, k) - Vector3.Cross(Vector3.up, u).normalized * 0.02f); var ty = Vector3.Cross(u, Vector3.Cross(Vector3.up, u)).normalized * 0.02f; var dy = Point(u + ty) - Point(u - ty); var m = Vector3.Cross(dy, dx).normalized; n = Vector3.Dot(m, u) < 0 ? -m : m; }
                float a = k * Mathf.PI * 2 / sides; var t = q * new Vector3(Mathf.Cos(a), 0, -Mathf.Sin(a)); b.v.Add(at + q * Point(u)); b.n.Add(q * (inside ? -n : n)); b.t.Add(new Vector4(t.x, t.y, t.z, -1)); b.uv.Add(new Vector2(k * around / sides, -i * Mathf.PI * size.y / 2 / rows));
            }
            int w = sides + 1; for (int i = 0; i < rows; i++) for (int k = 0; k < sides; k++) { if (cut != null && cut(((Unit(i, k) + Unit(i + 1, k + 1)) / 2).normalized)) continue; int p = s + i * w + k; b.tri.AddRange(inside ? new[] { p, p + 1, p + w, p + 1, p + w + 1, p + w } : new[] { p, p + w, p + 1, p + 1, p + w, p + w + 1 }); }
        }
    }
}
