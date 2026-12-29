using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What forty years without anybody do to a wall: ivy, bricks that fell out, boards over the windows, rust that ran down. All of it with dice of its own, so the rest of the map stays as it was.</summary>
    public static partial class Outside
    {
        static System.Random worn = new System.Random(1); static float O(float a, float b) => Mathf.Lerp(a, b, (float)worn.NextDouble());

        /// <summary>The skin of a wall with real openings in it, and the sides of those openings. A hole is: middle to the right, middle up, width, height, how deep. C is the middle of the wall, O points away from it.</summary>
        static void Punch(string look, Vector3 c, Vector3 o, float w, float h, params (float x, float y, float w, float h, float deep)[] holes)
        {
            using var track_ = Track("wall " + look); var r = Right(o); var xs = new List<float> { -w / 2, w / 2 }; foreach (var q in holes) { xs.Add(q.x - q.w / 2); xs.Add(q.x + q.w / 2); } xs = xs.Distinct().OrderBy(q => q).ToList();
            void Piece(float x0, float x1, float y0, float y1) { if (x1 - x0 > 0.002f && y1 - y0 > 0.002f) Face(Mat(look), c + r * (x0 + x1) / 2 + Vector3.up * (y0 + y1) / 2, r * (x1 - x0), Vector3.up * (y1 - y0), c + o, 2); }
            for (int i = 0; i + 1 < xs.Count; i++) { float m = (xs[i] + xs[i + 1]) / 2, y = -h / 2; foreach (var q in holes.Where(q => Mathf.Abs(q.x - m) < q.w / 2).OrderBy(q => q.y)) { Piece(xs[i], xs[i + 1], y, q.y - q.h / 2); y = q.y + q.h / 2; } Piece(xs[i], xs[i + 1], y, h / 2); }
            foreach (var q in holes)
            {
                if (q.deep <= 0) continue; var k = c + r * q.x + Vector3.up * q.y - o * q.deep / 2; foreach (var s in new[] { -1, 1 }) { Face(Mat(look), k + r * s * q.w / 2, o * q.deep * s, Vector3.up * q.h, c + o, 1); Face(Mat(look), k + Vector3.up * s * q.h / 2, r * q.w, o * q.deep * s, c + o, 1); }
            }
        }

        /// <summary>One tile of the sheet with the ivy: two thick patches, strands that hang, bare twigs.</summary>
        static Rect Tile(int i) => new Rect(i % 2 * 0.5f + 0.004f, i < 2 ? 0.504f : 0.004f, 0.492f, 0.492f);
        /// <summary>Ivy that came up from the ground at the foot of a wall. Thick below, and it thins out where it is still climbing.</summary>
        static void Vines(Vector3 foot, Vector3 o, float w, float h, int leaves, int seed, float climb = 1.5f, float lean = 0, Func<float, float, bool> free = null)
        {
            using var track_ = Track("ivy"); worn = new System.Random(seed); var r = Right(o); var turn = Quaternion.LookRotation(-o);
            for (int i = 0; i < leaves; i++)
            {
                float f = Mathf.Pow(O(0, 1), climb), y = f * h, half = w / 2 * (1.05f - 0.55f * f), x = O(-half, half) + lean * f, size = O(0.62f, 1.05f) * (1 - 0.3f * f); if (free != null && !free(x, y)) continue; int tile = f > 0.72f ? (O(0, 1) < 0.5f ? 3 : 2) : O(0, 1) < 0.14f ? 2 : O(0, 1) < 0.5f ? 0 : 1; var q = turn * Quaternion.Euler(O(-15, 15), O(-22, 22), tile >= 2 ? O(-9, 9) : O(-40, 40));
                Card("Ivy", foot + r * x + Vector3.up * (y + size * 0.3f) + o * O(0.05f, 0.05f + 0.15f * (1 - f)), q * Vector3.right * size, q * Vector3.up * size, Tile(tile), (o + Vector3.up * 0.45f + r * O(-0.3f, 0.3f)).normalized);
            }
            for (int i = 0; i < Mathf.Max(2, Mathf.RoundToInt(w * 1.6f)); i++) { float x = O(-w * 0.42f, w * 0.42f), top = h * O(0.45f, 0.95f); if (free != null && !free(x, 1f)) continue; var p = new List<Vector3>(); for (float y = -0.05f; y < top; y += 0.42f) { p.Add(foot + r * (x + lean * y / h) + Vector3.up * y + o * 0.025f); x += O(-0.17f, 0.17f); } if (p.Count > 2) Tube("FirBark", p, O(0.011f, 0.024f), 5, 0.1f, 0); }
        }

        /// <summary>Places where bricks fell out: dark holes in the pattern of the wall, and a few bricks that are about to follow.</summary>
        static void Missing(Vector3 c, Vector3 o, float w, float h, int n, int seed, float row_ = 0.099f, float long_ = 0.29f)
        {
            using var track_ = Track("missing bricks"); worn = new System.Random(seed); var r = Right(o); var turn = Quaternion.LookRotation(-o); var taken = new HashSet<(int, int)>();
            for (int i = 0; i < n * 3 && taken.Count < n; i++)
            {
                float a = O(0, 6.283f), d = Mathf.Sqrt(O(0, 1)); int row = Mathf.RoundToInt(Mathf.Sin(a) * d * h / 2 / row_), col = Mathf.RoundToInt(Mathf.Cos(a) * d * w / 2 / long_); if (!taken.Add((row, col))) continue; var p = c + r * (col * long_ + (row & 1) * long_ / 2) + Vector3.up * row * row_;
                if (O(0, 1) < 0.16f) Beam("brick", p + o * 0.012f, V(long_ - 0.02f, row_ - 0.013f, 0.05f), turn * Quaternion.Euler(0, O(-9, 9), O(-5, 5)), 0); else { Face(Mat("black"), p + o * 0.005f, r * (long_ - 0.014f), Vector3.up * (row_ - 0.009f), p + o, 0); Face(Mat("joint sand"), p + o * 0.0058f - Vector3.up * (row_ / 2 - 0.0105f), r * (long_ - 0.03f), Vector3.up * 0.012f, p + o, 0); }
            }
        }

        /// <summary>Old paving that nobody looked after: plates that sank, plates that are gone, and grass where they were.</summary>
        static void Plates(float x0, float x1, float z0, float z1, int seed, Func<float, float, bool> free = null)
        {
            worn = new System.Random(seed); int nx = Mathf.RoundToInt((x1 - x0) / 0.875f), nz = Mathf.RoundToInt((z1 - z0) / 0.86f); float w = (x1 - x0) / nx, d = (z1 - z0) / nz; var gaps = new List<Vector3>(); using (Track("old paving")) for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++) { float x = x0 + (i + 0.5f) * w, z = z0 + (k + 0.5f) * d; if (free != null && !free(x, z)) continue; if (Mathf.PerlinNoise(x * 0.55f + seed, z * 0.55f) + O(-0.2f, 0.2f) < 0.36f) { gaps.Add(V(x, 0, z)); continue; } Beam("floor worn", V(x, 0.002f + O(-0.008f, 0.007f), z), V(w - 0.022f, 0.08f, d - 0.022f), Quaternion.Euler(O(-0.7f, 0.7f), O(-0.8f, 0.8f), O(-0.7f, 0.7f)), 0); }
            int n = 0; foreach (var g in gaps) if (n++ % 2 == 0) Weeds(g - V(0.3f, 0, 0), g + V(0.3f, 0, 0), 2, seed * 31 + n, 0.25f, 0.9f);
        }

        /// <summary>Boards nailed over something in a hurry.</summary>
        static void Planks(Vector3 c, Vector3 o, float w, float h, int n, int seed, string look = "wood")
        {
            using var track_ = Track("planks"); worn = new System.Random(seed); var r = Right(o); var turn = Quaternion.LookRotation(-o);
            for (int i = 0; i < n; i++) { float a = O(-9, 9), y = h * ((i + 0.5f) / n - 0.5f) + O(-0.04f, 0.04f), L = w + O(0.1f, 0.34f); var p = c + Vector3.up * y + r * O(-0.05f, 0.05f) + o * (0.02f + i % 2 * 0.026f); var q = turn * Quaternion.Euler(0, 0, a); Beam(look, p, V(L, O(0.13f, 0.19f), 0.025f), q, 1); foreach (var s in new[] { -1, 1 }) foreach (var e in new[] { -0.03f, 0.035f }) Lathe("rust", p + q * V(s * (L / 2 - 0.09f), e, -0.0125f), o, Line(0, 0.008f, 0.004f, 0.005f, 0.005f, 0), 6, 0); }
        }

        /// <summary>Weeds and grass that found a crack, along a line. Little ones, nobody trips over them.</summary>
        static void Weeds(Vector3 a, Vector3 b, int n, int seed, float wide = 0.25f, float size = 1f, float sink = 0.04f, bool follow = false)
        {
            worn = new System.Random(seed); var side = Vector3.Cross(Vector3.up, (b - a).normalized); string[] kinds = { "Sward1", "Sward0", "Weed0", "Sward2", "Herb0", "Sward1", "Weed1", "Fern0" };
            for (int i = 0; i < n; i++) { var p = Vector3.Lerp(a, b, (i + O(0.1f, 0.9f)) / n) + side * O(-wide, wide); if (follow) p.y = Under(p); string k = kinds[worn.Next(kinds.Length)]; float s = O(0.55f, 1.1f) * size; if (k == "Fern0") s *= 0.6f; if (k.StartsWith("Sward")) s *= 0.7f; Put(k, p + Vector3.down * sink, Quaternion.Euler(0, O(0, 360), 0), Vector3.one * s, false); }
        }

        /// <summary>Roots that came over the top of a wall and look for the ground.</summary>
        static void Roots(Vector3 top, Vector3 o, float w, float h, int n, int seed)
        {
            using var track_ = Track("roots"); worn = new System.Random(seed); var r = Right(o);
            for (int i = 0; i < n; i++)
            {
                float x = O(-w / 2, w / 2), L = h * O(0.35f, 0.98f), k = O(0.022f, 0.06f); var p = new List<Vector3> { top + r * x - o * 0.4f + Vector3.up * 0.04f, top + r * x + o * 0.03f + Vector3.up * 0.05f }; for (float y = 0.25f; y < L; y += O(0.26f, 0.45f)) { x += O(-0.17f, 0.17f); p.Add(top + r * x - Vector3.up * y + o * O(0.02f, 0.05f)); }
                if (p.Count < 3) continue; Tube("FirBark", p, k, 6, 0.14f); if (p.Count > 4) { var s = p[p.Count / 2]; Tube("FirBark", new[] { s, s + r * O(-0.3f, 0.3f) - Vector3.up * 0.25f + o * 0.01f, s + r * O(-0.45f, 0.45f) - Vector3.up * O(0.5f, 0.8f) }, k * 0.55f, 5, 0.12f, 0); }
            }
        }

        /// <summary>A stain on the ground that is seen from the car.</summary>
        static void Spot(string name, Vector3 on, float w, float h, float spin, float fade = 0.9f, float far = 55f)
        {
            int n = level.childCount; Decal(name, on + Vector3.up * 0.2f, Vector3.down, w, h, spin, fade); var d = level.GetChild(n).GetComponent<UnityEngine.Rendering.Universal.DecalProjector>(); d.drawDistance = far; d.fadeScale = 0.8f; d.renderingLayerMask = Map.Outdoors;
        }
        /// <summary>A stain on a wall. C is on the wall, O points away from it.</summary>
        static void Stain(string name, Vector3 c, Vector3 o, float w, float h, float fade = 0.8f, float spin = 0, float far = 70f)
        {
            int n = level.childCount; Decal(name, c, -o, w, h, spin, fade); var d = level.GetChild(n).GetComponent<UnityEngine.Rendering.Universal.DecalProjector>(); d.drawDistance = far; d.fadeScale = 0.85f; d.renderingLayerMask = Map.Outdoors;
        }

        /// <summary>A curl of thread, bent from iron. It starts in its middle.</summary>
        static void Curl(string look, Vector3 c, Vector3 r, Vector3 u, float size, float thick, float turns = 2f, int flip = 1, float tail = 0)
        {
            var p = new List<Vector3>(); int n = Mathf.RoundToInt(turns * 9); for (int i = 0; i <= n; i++) { float f = i / (float)n, a = f * turns * Mathf.PI * 2, k = size * (0.12f + 0.88f * f); p.Add(c + r * Mathf.Cos(a) * k * flip + u * Mathf.Sin(a) * k); } if (tail != 0) p.Add(p[p.Count - 1] + u * tail); Tube(look, p, thick, 5, 0, 0);
        }
    }
}
