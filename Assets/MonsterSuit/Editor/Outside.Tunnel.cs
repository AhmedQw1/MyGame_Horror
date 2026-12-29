using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The way through the old railway bank. Hollow &amp; Sons once closed it at night with two iron gates. One of them still hangs, the other one leans where it fell.</summary>
    public static partial class Outside
    {
        /// <summary>A point in front of the wall: to the right, up, and z towards the driver.</summary>
        static Vector3 F(float x, float y, float z) => T(-deep - z, x, y);
        /// <summary>The same, on the ground.</summary>
        static Vector3 OnF(float x, float z, float up = 0) => T(-deep - z, x, Road.Ground(tunnel - deep - z, x) + up);
        static Vector2 Oval(float deg, float k) { float a = deg * Mathf.Deg2Rad; return new Vector2(Mathf.Cos(a) * (inner + k), straight + Mathf.Sin(a) * (round + k)); }
        static void Paper(string name, Vector3 c, Vector3 o, float w, float h, float spin = 0) { var q = Quaternion.AngleAxis(spin, o); Face(Mat(name), c, q * Right(o) * w, q * Vector3.up * h, c + o, 0, true); }

        static void Tunnel()
        {
            var a = Arch(0); Road.At(tunnel - deep, out var t0); Road.At(tunnel + deep, out var t1); Vector3 back = t0 * Vector3.back, fwd = t1 * Vector3.forward, side = t0 * Vector3.right;
            // Inside: old bricks, black from the smoke of forty years of trucks.
            const int rings = 6; for (int r = 0; r < rings; r++) { float d0 = -deep + r * 2 * deep / rings, d1 = d0 + 2 * deep / rings; for (int i = 0; i + 1 < a.Count; i++) { var mid = (a[i] + a[i + 1]) / 2; var to = T((d0 + d1) / 2, 0, straight) - T((d0 + d1) / 2, mid.x, mid.y); Quad("wall soot brick", T(d0, a[i].x, a[i].y), T(d1, a[i].x, a[i].y), T(d1, a[i + 1].x, a[i + 1].y), T(d0, a[i + 1].x, a[i + 1].y), to, 2); } }
            // The two walls with the hole, and the steps that hold the earth beside them.
            Vector2 Edge(Vector2 p) { if (p.y <= straight + 0.01f) return new Vector2(Mathf.Sign(p.x) * wallHalf, p.y); var d = p - new Vector2(0, straight); float k = Mathf.Min(Mathf.Abs(d.x) > 0.001f ? wallHalf / Mathf.Abs(d.x) : 99, d.y > 0.001f ? (wallTop - straight) / d.y : 99); return new Vector2(d.x * k, straight + d.y * k); }
            foreach (var (ds, look, front) in new[] { (-deep, "wall soot brick", back), (deep, "wall old brick", fwd) })
            {
                for (int i = 0; i + 1 < a.Count; i++) { Vector2 e0 = Edge(a[i]), e1 = Edge(a[i + 1]); Quad_(look, T(ds, a[i].x, a[i].y), T(ds, a[i + 1].x, a[i + 1].y), T(ds, e1.x, e1.y), T(ds, e0.x, e0.y), front); if (Mathf.Abs(e0.x) > wallHalf - 0.01f && e1.y > wallTop - 0.01f || Mathf.Abs(e1.x) > wallHalf - 0.01f && e0.y > wallTop - 0.01f) if ((e0 - e1).sqrMagnitude > 0.01f && Mathf.Abs(e0.y - e1.y) > 0.01f) { float x = Mathf.Sign(e0.x + e1.x) * wallHalf; Quad_(look, T(ds, e0.x, e0.y), T(ds, x, wallTop), T(ds, x, wallTop), T(ds, e1.x, e1.y), front); } }
                var q = ds < 0 ? t0 : t1; int way = ds < 0 ? -1 : 1; if (ds > 0) Beam("wall slab", T(ds, 0, wallTop + 0.1f), V(wallHalf * 2 + 0.5f, 0.24f, 0.8f), q);
                foreach (var s in new[] { -1, 1 }) foreach (var (d, h) in new[] { (1.1f, 6.4f), (3.3f, 4.2f), (5.5f, 2.2f) }) { Beam("wall old brick", T(ds + way * d, s * (wallHalf + 0.1f), h / 2 - 0.6f), V(0.5f, h + 1.2f, 2.24f), q); for (int i = 0; i < 3; i++) if (ds > 0 || (i * 5 + (int)h + s) % 7 != 0) Beam("wall stone", T(ds + way * (d - 0.74f + i * 0.74f), s * (wallHalf + 0.1f), h + 0.05f), V(0.64f, 0.17f, 0.72f), q * Quaternion.Euler(0, (i * 7 + s * 3) % 5 - 2, 0)); }
            }
            Front_(t0, back, side); Inside(t0);
            // The rails on top, on their sleepers. Nothing has come along here for years.
            float Bed(float d, float s) => Mathf.Max(Mathf.Lerp(0, Road.Ground(tunnel, s), Mathf.InverseLerp(5, 12, Mathf.Abs(s))), Mathf.Abs(s) < 9 ? 0 : -9) + BankHigh(d, s);
            using (Track("railway")) { for (float x = -51.6f; x < 52; x += 1.3f) { var c = T(0, x, Bed(0, x) + 0.04f); Beam("wood old", c, V(0.24f, 0.2f, 2.3f), Quaternion.LookRotation(t0 * Vector3.forward, Vector3.Cross(t0 * Vector3.forward, T(0, x + 0.5f, Bed(0, x + 0.5f)) - T(0, x - 0.5f, Bed(0, x - 0.5f)))), 0); }
            for (float x = -52; x < 52; x += 4) foreach (var d in new[] { -0.72f, 0.72f }) { Vector3 A(float s) => T(d, s, Bed(d, s) + 0.2f); Girder("rail", A(x), A(x + 4.05f), 0.13f, 0.07f); } }
            for (float d = -12; d <= 12; d += 1.2f) foreach (var s in new[] { -1, 1 }) { var p = T(d, s * (Mathf.Abs(d) > deep ? wallHalf : inner + 0.45f), 0); posts.Add(V(p.x, 0.5f, p.z)); }
        }
        /// <summary>A flat piece whose bricks lie level, whatever its shape.</summary>
        static void Quad_(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 front) { var m = Mat(look); void Half(Vector3 p, Vector3 q, Vector3 r) { if (Vector3.Cross(q - p, r - p).sqrMagnitude < 1e-8f) return; Three(m, p, q, r, front, (p + q + r) / 3 + front); } Half(a, b, c); Half(a, c, d); }

        static void Front_(Quaternion t0, Vector3 back, Vector3 side)
        {
            // Stones around the hole. Two fell out.
            using (Track("tunnel stones"))
            {
                const int n = 21; for (int i = 0; i < n; i++) { float a0 = 180f * i / n + 0.35f, a1 = 180f * (i + 1) / n - 0.35f; if (i == 5 || i == 18) { var h = Oval((a0 + a1) / 2, 0.27f); Face(Mat("black"), F(h.x, h.y, 0.03f), Quaternion.AngleAxis((a0 + a1) / 2 - 90, back) * side * -0.5f, Quaternion.AngleAxis((a0 + a1) / 2 - 90, back) * Vector3.up * -0.5f, F(h.x, h.y, 3), 0); continue; } float k = i == 10 ? 0.72f : 0.55f; Board("wall stone", "wall stone", F(0, 0, 0.08f), t0, new[] { Oval(a0, 0), Oval(a1, 0), Oval(a1, k), Oval(a0, k) }, i == 10 ? 0.5f : 0.36f); }
                foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { float w = i % 2 == 0 ? 0.72f : 0.55f; Beam("wall stone", F(s * (inner + w / 2), 0.2f + i * 0.52f, 0.08f), V(w, 0.505f, 0.36f), t0); }
            }
            using (Track("tunnel piers")) foreach (var s in new[] { -1, 1 }) { Beam("wall soot brick", F(s * 6.55f, 3.9f, 0.45f), V(1.2f, 9f, 1.0f), t0); Beam("wall stone", F(s * 6.55f, 8.52f, 0.47f), V(1.5f, 0.28f, 1.3f), t0); Beam("wall stone", F(s * 6.55f, 8.76f, 0.47f), V(1.25f, 0.22f, 1.05f), t0); Beam("wall stone", F(s * 6.55f, 0.1f, 0.47f), V(1.42f, 1.7f, 1.22f), t0); Beam("wall stone", F(s * 6.55f, 5.9f, 0.46f), V(1.3f, 0.2f, 1.08f), t0); var p = F(s * 6.45f, 0, 0.45f); posts.Add(V(p.x, 0.5f, p.z)); }
            using (Track("tunnel coping")) { Beam("wall slab", F(0, wallTop - 0.02f, 0.02f), V(wallHalf * 2 + 0.1f, 0.12f, 0.5f), t0); for (int i = 0; i < 15; i++) if (i != 2 && i != 9 && i != 10) Beam("wall stone", F(-7.0f + i, wallTop + 0.17f, 0.02f), V(0.985f, 0.27f, 0.8f), t0 * Quaternion.Euler(i == 11 ? 3 : 0, (i * 5 % 7 - 3) * 0.5f, i == 8 ? -3 : 0)); }
            // The name in iron letters between two rails. One letter is gone, one holds on by a single screw.
            using (Track("iron letters"))
            {
                const float size = 0.62f, up = 7.32f; string[] word = { "H", "O", "L", "L", "O", "W", "", "And", "", "S", "O", "N", "S" }; float Wide(string l) => l == "H" ? 1.029f : l == "O" ? 1.08f : l == "L" ? 0.895f : l == "W" ? 1.443f : l == "S" ? 0.663f : l == "N" ? 1.097f : l == "And" ? 1.031f : 0.34f; float all = word.Sum(Wide) + 0.11f * (word.Length - 1), x = -all / 2; var to = t0 * Quaternion.Euler(0, 180, 0);
                for (int i = 0; i < word.Length; i++) { float w = Wide(word[i]), m = (x + w / 2) * size; x += w + 0.11f; if (word[i] == "" || i == 10) continue; bool hangs = i == 4; Put("Letter_" + word[i], F(m, hangs ? up - 0.27f : up, 0.17f), to * Quaternion.Euler(0, 0, hangs ? -23 : (i * 7 % 5 - 2) * 0.5f), Vector3.one * size, true, At.Origin, "letter iron"); if (!hangs) foreach (var y in new[] { -1, 1 }) Beam("iron", F(m, up + y * 0.36f, 0.15f), V(0.03f, 0.12f, 0.03f), t0, 0); }
                float half = all * size / 2 + 0.3f; foreach (var y in new[] { -0.42f, 0.42f }) { Tube("rust", new[] { F(-half, up + y, 0.15f), F(half, up + y, 0.15f) }, 0.028f, 8, 0); for (int i = 0; i < 7; i++) Beam("rust", F(Mathf.Lerp(-half + 0.1f, half - 0.1f, i / 6f), up + y, 0.07f), V(0.04f, 0.04f, 0.16f), t0, 0); }
            }
            // One lamp was meant for the name. It still tries.
            using (Track("name lamp")) { Tube("iron", new[] { F(0.9f, 9.0f, 0.38f), F(0.9f, 9.32f, 0.9f), F(0.9f, 9.2f, 2.15f) }, 0.022f, 7, 0.25f, 0); Lathe("black", F(0.9f, 9.22f, 2.2f), back * -0.62f + Vector3.down, Line(-0.02f, 0.03f, 0.04f, 0.09f, 0.16f, 0.2f, 0.165f, 0.19f), 16, 0); }
            // The fan of iron in the top of the hole, with spikes that point down.
            using (Track("iron fan"))
            {
                Vector3 E(float deg, float k, float z = 0.16f) { float q = deg * Mathf.Deg2Rad; return F(Mathf.Cos(q) * inner * k, straight + Mathf.Sin(q) * round * k, z); } foreach (var k in new[] { 0.985f, 0.8f }) Tube("rust", Enumerable.Range(0, 25).Select(i => E(Mathf.Lerp(36, 144, i / 24f), k)).ToArray(), 0.03f, 7, 0); foreach (var d in new[] { 36f, 144f }) Tube("rust", new[] { E(d, 0.985f), E(d, 0.8f) }, 0.03f, 7, 0, 0);
                for (int i = 0; i <= 20; i++) { if (i == 13) continue; float d = Mathf.Lerp(37, 143, i / 20f); Tube("iron", new[] { E(d, 0.985f), E(d, 0.79f) }, 0.013f, 6, 0, 0); Lathe("iron", E(d, 0.795f), E(d, 0.7f) - E(d, 0.8f), Line(0, 0.013f, 0.03f, 0.026f, 0.17f, 0), 6, 0); } for (int i = 0; i < 10; i++) { float d = Mathf.Lerp(37, 143, (i * 2 + 1) / 20f); var c = E(d, 0.893f, 0.165f); Curl("thread iron", c, side, Vector3.up, 0.15f, 0.0085f, 1.9f, i % 2 * 2 - 1); }
            }
            // The left half of the gate still hangs. The right one fell off, and somebody leaned it against the wall.
            void Gate(Vector3 at, Quaternion q, int seed)
            {
                using var track_ = Track("tunnel gate " + seed); const float L = 4.2f; Vector3 P(float x, float y, float z = 0) => at + q * V(x, y, z); float Top(float x) => 3.3f + 0.75f * Mathf.Sin(x / L * 1.55f); foreach (var y in new[] { 0.16f, 1.2f, 2.85f }) Beam("rust", P(L / 2, y), V(L, 0.09f, 0.05f), q); foreach (var x in new[] { 0.03f, L - 0.03f }) Beam("rust", P(x, Top(x) / 2 + 0.05f), V(0.075f, Top(x), 0.06f), q); Tube("rust", Enumerable.Range(0, 9).Select(i => P(L * i / 8f, Top(L * i / 8f))).ToArray(), 0.028f, 7, 0);
                for (int i = 1; i < 22; i++) { if ((i * 7 + seed) % 19 == 3) continue; float x = i * L / 22; bool bent = (i * 5 + seed) % 17 == 2; Tube("iron", bent ? new[] { P(x, 0.16f), P(x + 0.05f, 0.7f, 0.12f), P(x, 1.2f), P(x, Top(x) + 0.05f) } : new[] { P(x, 0.16f), P(x, Top(x) + 0.05f) }, 0.015f, 6, 0.1f); Lathe("iron", P(x, Top(x) + 0.05f), q * Vector3.up, Line(0, 0.015f, 0.04f, 0.027f, 0.2f, 0), 6, 0); }
                foreach (var (x, y, k, f) in new[] { (0.75f, 2.0f, 0.34f, 1), (2.1f, 2.05f, 0.36f, -1), (3.45f, 2.0f, 0.34f, 1) }) Curl("thread iron", P(x, y, 0.02f), q * Vector3.right, q * Vector3.up, k, 0.012f, 2.3f, f); Lathe("rust sheet", P(L / 2, 0.68f, -0.02f), q * Vector3.forward, Line(0, 0, 0, 0.3f, 0.04f, 0.3f, 0.04f, 0), 20); foreach (var z in new[] { -1, 1 }) foreach (var u in new[] { -1, 1 }) foreach (var v in new[] { -1, 1 }) Lathe("black", P(L / 2 + u * 0.075f, 0.68f + v * 0.075f, z * 0.0212f), q * V(0, 0, z), Line(0, 0.032f, 0.001f, 0), 8, 0);
            }
            Gate(F(-5.2f, 0.0f, 1.06f), t0 * Quaternion.Euler(0, 87, 0), 4); foreach (var y in new[] { 0.5f, 2.9f }) Beam("iron", F(-5.4f, y, 1.02f), V(0.5f, 0.09f, 0.1f), t0, 0); for (float z = 1.2f; z < 5.3f; z += 0.6f) { var p = F(-5.12f, 0, z); posts.Add(V(p.x, 0.1f, p.z)); }
            Gate(OnF(5.75f, 1.5f, -0.06f), t0 * Quaternion.Euler(0, 92, 0) * Quaternion.Euler(-14f, 0, 0), 9); for (float z = 1.6f; z < 5.8f; z += 0.6f) { var p = F(5.95f, 0, z); posts.Add(V(p.x, 0.25f, p.z)); }

            // The box where somebody once asked for your papers. It is empty, and the window is boarded.
            using (Track("guard box"))
            {
                var o = OnF(-6.35f, 8.1f, -0.12f); var q = t0 * Quaternion.Euler(0, 9, 1.6f); Vector3 P(float x, float y, float z) => o + q * V(x, y, z); void B(string look, float x, float y, float z, float w, float h, float d, Quaternion? t = null, int sh = 1) => Beam(look, P(x, y, z), V(w, h, d), q * (t ?? Quaternion.identity), sh); foreach (var x in new[] { -1, 1 }) foreach (var z in new[] { -1, 1 }) B("pole", x * 0.72f, 1.25f, z * 0.66f, 0.1f, 2.7f, 0.1f);
                for (int i = 0; i < 6; i++) { float y = 0.17f + i * 0.19f; B("wood old", 0, y, -0.7f, 1.46f, 0.175f, 0.03f, Quaternion.Euler(0, 0, i == 4 ? 1.5f : 0)); foreach (var x in new[] { -1, 1 }) B("wood old", x * 0.76f, y, 0, 0.03f, 0.175f, 1.36f); } for (int i = 0; i < 12; i++) if (i != 7) B("wood old", -0.76f, 1.31f + (i - 6) * 0.0f, -0.62f + i * 0.113f, 0.028f, 2.35f, 0.105f); B("wood", 0, 1.22f, -0.74f, 1.7f, 0.05f, 0.34f); B("wood old", 0.05f, 1.72f, -0.725f, 1.62f, 0.17f, 0.028f, Quaternion.Euler(0, 0, 14)); B("wood old", 0.0f, 2.02f, -0.73f, 1.55f, 0.15f, 0.028f, Quaternion.Euler(0, 0, -5)); B("wall corrugated", 0, 2.68f, -0.05f, 2.05f, 0.035f, 2.0f, Quaternion.Euler(-6, 0, 2)); B("wood", 0, 2.5f, -0.68f, 1.6f, 0.12f, 0.08f); B("wood old", 0, 0.08f, 0, 1.5f, 0.05f, 1.4f); foreach (var (dx, dz) in new[] { (0f, -0.35f), (0f, 0.35f) }) { var p = P(dx, 0, dz); posts.Add(V(p.x, 0.75f, p.z)); }
            }
            using (Track("private sign")) { var o = OnF(5.35f, 7.3f, 0); var q = t0 * Quaternion.Euler(7, 6, -4.5f); foreach (var x in new[] { -0.95f, 0.95f }) { Beam("pole", o + q * V(x, 0.62f, 0.06f), V(0.1f, 1.9f, 0.09f), q); var p = o + q * V(x, 0, 0); posts.Add(V(p.x, 0.1f, p.z)); } Beam("wood old", o + q * V(0, 1.28f, 0), V(2.5f, 0.74f, 0.045f), q); Face(Mat("Sign_Private"), o + q * V(0, 1.28f, -0.0235f), q * V(2.46f, 0, 0), q * V(0, 0.723f, 0), o + back * 2, 0, true); }

            // Forty winters.
            Missing(F(-5.3f, 7.9f, 0), back, 1.5f, 1.0f, 18, 51, 0.105f, 0.17f); Missing(F(3.9f, 6.5f, 0), back, 2.7f, 1.1f, 32, 52, 0.105f, 0.17f); Missing(F(-6.55f, 4.2f, 0.95f), back, 0.8f, 0.9f, 9, 53, 0.105f, 0.17f); Missing(F(4.6f, 7.9f, 0), back, 1.1f, 0.6f, 9, 54, 0.105f, 0.17f); Bricks(OnF(4.95f, 1.35f, -0.03f), 0.46f, 0.24f, 36, 55); { var p = OnF(5.1f, 1.3f); posts.Add(V(p.x, 0.3f, p.z)); } Bricks(OnF(-6.9f, 2.0f, -0.04f), 0.5f, 0.22f, 30, 56);
            Stain("Soot0", F(0.2f, 6.0f, 0), back, 7.6f, 2.9f, 0.85f, 0, 110); Stain("Leak1", F(-3.4f, 7.2f, 0), back, 2.0f, 3.4f, 0.9f, 0, 110); Stain("Leak2", F(2.6f, 7.5f, 0), back, 1.6f, 2.8f, 0.9f, 0, 110); Stain("Leak0", F(5.6f, 6.2f, 0), back, 1.6f, 4.4f, 0.9f, 0, 110); { Road.At(tunnel + deep, out var t1); var fwd = t1 * Vector3.forward; foreach (var (n, x, y, w, h) in new[] { ("Leak0", -5.4f, 6.6f, 2.2f, 4.2f), ("Leak1", 2.4f, 7.3f, 2.6f, 3.0f), ("Leak2", 6.2f, 5.6f, 1.8f, 5.0f), ("Soot0", 0f, 6.2f, 7.4f, 2.8f), ("Leak1", -1.8f, 7.6f, 1.6f, 2.4f) }) Stain(n, T(deep, x, y), fwd, w, h, 0.9f, 0, 90); }
            { Road.At(tunnel + deep, out var t1); var fwd = t1 * Vector3.forward; Missing(T(deep, 3.7f, 6.9f), fwd, 2.4f, 1.0f, 24, 57, 0.105f, 0.17f); Missing(T(deep, -5.6f, 5.2f), fwd, 1.4f, 1.3f, 16, 58, 0.105f, 0.17f); Vines(T(deep + 0.02f, -6.3f, 0), fwd, 1.5f, 6.8f, 44, 78, 1.3f); Vines(T(deep + 0.02f, 5.7f, 0), fwd, 1.1f, 4.4f, 20, 79); Vines(T(deep + 0.03f, 1.5f, 5.6f), fwd, 2.2f, 2.6f, 12, 80, 1); }
            foreach (var x in new[] { -1.62f, 0.4f, 1.5f }) Stain("Rust0", F(x, 6.4f, 0), back, 0.7f, 1.3f, 0.75f, 0, 80); Stain("Rust0", F(6.55f, 6.2f, 0.95f), back, 0.8f, 1.6f, 0.8f);
            foreach (var s in new[] { -1, 1 }) foreach (var (d, h, n) in new[] { (1.1f, 6.4f, 5), (3.3f, 4.2f, 5), (5.5f, 2.2f, 4) }) Roots(F(s * (wallHalf - 0.15f), h, d), side * -s, 1.9f, h, n, 60 + s * 3 + (int)h);
            Vines(OnF(-6.5f, 0.98f), back, 1.4f, 6.4f, 46, 71, 1.35f); Vines(F(-7.3f, 4.6f, 0.02f), back, 1.0f, 3.6f, 14, 72, 1); Vines(F(3.2f, 5.0f, 0.02f), back, 1.6f, 1.5f, 9, 73, 1); Vines(F(-1.9f, 5.7f, 0.05f), back, 1.5f, 1.4f, 9, 74, 1); Vines(OnF(7.33f, 5.4f), side * -1, 2.0f, 2.3f, 16, 75); Vines(OnF(-7.33f, 3.4f), side, 2.6f, 3.9f, 24, 76); Vines(OnF(6.75f, 1.0f), back, 0.8f, 3.2f, 10, 77);
            Weeds(OnF(-7.1f, 1.6f), OnF(-6.9f, 6.5f), 7, 81, 0.3f, 1.3f, 0.12f, true); Weeds(OnF(6.9f, 1.4f), OnF(6.9f, 6.6f), 7, 82, 0.3f, 1.3f, 0.12f, true); Weeds(OnF(-5.4f, 9.4f), OnF(-7.4f, 9.4f), 4, 83, 0.25f, 1.3f, 0.12f, true); Weeds(OnF(4.3f, 7.7f), OnF(6.6f, 7.9f), 5, 84, 0.25f, 1.2f, 0.12f, true); Weeds(OnF(-4.7f, 0.5f), OnF(-4.5f, 5.5f), 5, 85, 0.12f, 0.9f, 0.08f, true); Spot("Puddle1", T(-9.6f, -2.0f, 0), 2.9f, 1.9f, 30); Spot("Puddle2", T(-1.5f, 1.4f, 0.02f), 2.6f, 3.4f, 10); foreach (var (x, z, r) in new[] { (-3.4f, 3f, 0f), (1.4f, 4.6f, 110f), (3.9f, 2.4f, 200f), (-1f, 9f, 300f), (3.6f, 9.5f, 30f) }) Spot("Leaves0", OnF(x, z), 2.8f, 2.8f, r, 1f, 45);
        }

        /// <summary>What is left inside: a cable that goes nowhere, lamps in cages, and posters for a show that was forty years ago.</summary>
        static void Inside(Quaternion t0)
        {
            using (Track("tunnel cable")) { Tube("cable", Enumerable.Range(0, 13).Select(i => T(-5.9f + i * 0.98f, -4.83f, 2.35f - (i % 3 == 1 ? 0.07f : 0))).ToArray(), 0.016f, 6, 0.1f, 0); Tube("cable", Enumerable.Range(0, 9).Select(i => T(-5.9f + i * 0.98f, -4.84f, 2.27f - (i % 3 == 1 ? 0.05f : 0))).Append(T(2.3f, -4.7f, 1.5f)).Append(T(2.35f, -4.55f, 0.75f)).ToArray(), 0.013f, 6, 0.1f, 0); for (int i = 0; i < 5; i++) Beam("rust", T(-5.9f + i * 2.94f, -4.87f, 2.31f), V(0.06f, 0.2f, 0.05f), t0, 0); }
            using (Track("tunnel kerb")) foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 8; i++) Beam("wall stone", T(-deep + 0.1f + (i + 0.5f) * (2 * deep - 0.2f) / 8, s * (inner - 0.07f), -0.13f - (i * 5 + s) % 3 * 0.012f), V(0.22f, 0.5f, (2 * deep - 0.2f) / 8 - 0.012f), t0 * Quaternion.Euler(0, (i * 7 + s) % 5 * 0.2f - 0.4f, 0));
            foreach (var d in new[] { -3.6f, 1.5f, 4.6f }) using (Track("tunnel lamp")) { var p = T(d, 0.6f, 5.07f); Lathe("iron", p, Vector3.down, Line(-0.03f, 0.09f, 0.05f, 0.085f, 0.07f, 0.05f, 0.09f, 0.05f), 12, 0); for (int i = 0; i < 4; i++) { var r = Quaternion.Euler(0, i * 45, 0) * Vector3.right; Tube("iron", new[] { p + r * 0.07f + V(0, -0.06f, 0), p + r * 0.085f + V(0, -0.18f, 0), p + V(0, -0.27f, 0), p - r * 0.085f + V(0, -0.18f, 0), p - r * 0.07f + V(0, -0.06f, 0) }, 0.005f, 4, 0.03f, 0); } if (d != 1.5f) Lathe("night glass", p + V(0, -0.08f, 0), Vector3.down, Line(0, 0.035f, 0.07f, 0.045f, 0.12f, 0), 9, 0); }
            void Wall(string n, float d, int s, float y, float w, float h, float a) { Road.At(tunnel + d, out var t); Paper(n, T(d, s * (inner - 0.008f), y), t * Vector3.right * -s, w, h, a); } Wall("Poster_Sunday", -4.2f, 1, 1.45f, 0.82f, 1.16f, 2); Wall("Poster_Family", -3.1f, 1, 1.4f, 0.8f, 1.13f, -3); Wall("Poster_Sunday", -2.0f, 1, 1.5f, 0.82f, 1.16f, 1); Wall("Poster_Sunday", -1.4f, -1, 1.35f, 0.82f, 1.16f, -4); Wall("Poster_Family", 1.8f, 1, 1.45f, 0.8f, 1.13f, 5);
            foreach (var (d, s, n, w, h) in new[] { (-4.6f, -1, "Leak0", 1.8f, 2.6f), (-0.4f, 1, "Leak1", 2.0f, 2.8f), (3.2f, -1, "Leak2", 1.8f, 2.8f), (4.4f, 1, "Leak0", 1.7f, 2.6f) }) { Road.At(tunnel + d, out var t); Stain(n, T(d, s * inner, 1.3f), t * Vector3.right * -s, w, h, 0.9f, 0, 45); }
        }
    }
}
