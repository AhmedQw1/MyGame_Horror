using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What stands beside the road through the forest: power poles that nobody straightened again, fences that fell down, signs, pipes under the road and the boards of Hollow and Sons.</summary>
    public static partial class Outside
    {
        // ---------- power poles ----------

        const float poleSide = -7.9f; static int poles_ => Mathf.CeilToInt((688 - Road.Before - 8) / 41f);
        /// <summary>Where along the road pole number k stands. The trees keep away from it.</summary>
        static float PoleS(int k) => Road.Before + 8 + k * 41f + Mathf.Lerp(-3.4f, 3.4f, (float)new System.Random(900 + k * 7).NextDouble()) + (k == 15 ? 5f : 0);
        static bool NearPole(float s) { int k = Mathf.RoundToInt((s - Road.Before - 8) / 41f); for (int i = k - 1; i <= k + 1; i++) if (i >= 0 && i < poles_ && Mathf.Abs(PoleS(i) - s) < 2.3f) return true; return false; }

        static void Poles()
        {
            Vector3[] last = null; float[] at = { -0.75f, 0.1f, 0.75f }; const int snapped = 20, can = 13, torn = 17;
            for (int k = 0; k < poles_; k++)
            {
                worn = new System.Random(3100 + k); float s = PoleS(k); var p = Road.At(s, poleSide, out var t); float lean = k % 5 == 2 ? (O(0, 1) < 0.5f ? -1 : 1) * O(5.5f, 8f) : O(-3f, 3f), along = O(-2.5f, 2.5f), tall = O(7.0f, 7.9f); if (k == snapped) { lean = 24; along = -13; tall = 6.3f; }
                var arm = t * Quaternion.Euler(along, O(-6, 6), lean); var up = arm * Vector3.up; Vector3 A(float x, float y, float z) => p + arm * V(x, y, z);
                using (Track("power pole"))
                {
                    if (k == snapped)
                    {
                        // It broke where it was rotten. The wires still hold the upper half.
                        var foot = t * Quaternion.Euler(3, 0, -4); Tube("pole", new[] { p - Vector3.up * 0.4f, p + foot * V(0, 1.7f, 0) }, 0.145f, 9, 0); for (int i = 0; i < 9; i++) { float a = i * 0.7f; Beam("wood", p + foot * V(Mathf.Cos(a) * 0.09f, 1.78f + O(-0.05f, 0.12f), Mathf.Sin(a) * 0.09f), V(0.035f, O(0.2f, 0.5f), 0.03f), foot * Quaternion.Euler(O(-9, 9), 0, O(-9, 9)), 0); }
                        Tube("pole", new[] { A(0, 1.95f, 0), A(0, tall + 0.3f, 0) }, 0.13f, 9, 0); for (int i = 0; i < 7; i++) { float a = i * 0.9f; Beam("wood", A(Mathf.Cos(a) * 0.08f, 1.9f + O(-0.16f, 0.05f), Mathf.Sin(a) * 0.08f), V(0.03f, O(0.25f, 0.5f), 0.03f), arm * Quaternion.Euler(O(-8, 8), 0, O(-8, 8)), 0); }
                    }
                    else { Tube("pole", new[] { p - up * 0.4f, A(0, tall * 0.5f, 0) + arm * V(O(-0.05f, 0.05f), 0, 0), A(0, tall, 0) }, 0.135f, 9, 0.6f); foreach (float h in new[] { 0.45f, 0.95f }) if (O(0, 1) < 0.4f) Lathe("rust", A(0, h, 0), up, Line(0, 0.138f, 0.05f, 0.138f), 9, 0); }
                    float cross = tall - 0.5f, skew = O(0, 1) < 0.35f ? O(-9, 9) : O(-2, 2); var bar = arm * Quaternion.Euler(0, 0, skew); Beam("pole", A(0, cross, -0.1f), V(1.75f, 0.11f, 0.1f), bar); foreach (var q in new[] { -1, 1 }) Beam("rust", A(q * 0.3f, cross - 0.27f, -0.12f), V(0.035f, 0.68f, 0.012f), bar * Quaternion.Euler(0, 0, q * -48), 0);
                    var ends = at.Select(x => A(0, cross, -0.1f) + bar * V(x, 0.18f, 0)).ToArray(); for (int i = 0; i < 3; i++) Lathe("insulator", A(0, cross, -0.1f) + bar * V(at[i], 0.055f, 0), bar * Vector3.up, Line(0, 0.02f, 0.03f, 0.035f, 0.1f, 0.045f, 0.13f, 0.02f, 0.15f, 0), 8, 0);
                    if (k % 4 == 1) { Beam("pole", A(0, cross - 0.75f, 0.09f), V(1.1f, 0.09f, 0.09f), arm * Quaternion.Euler(0, 0, O(-14, 14)), 0); }
                    if (k % 3 == 1) Beam("redpaint", A(0.128f, 1.75f, 0), V(0.012f, 0.16f, 0.22f), arm, 0); if (k % 3 == 0) for (int i = 0; i < 6; i++) Tube("iron", new[] { A(0, 2.6f + i * 0.42f, 0), A((i % 2 * 2 - 1) * 0.27f, 2.62f + i * 0.42f, 0) }, 0.012f, 5, 0, 0);
                    if (k == can)
                    {
                        // The one that feeds the station. It hums no more.
                        Lathe("old enamel", A(0.42f, 4.55f, 0), up, Line(0, 0, 0, 0.27f, 0.05f, 0.29f, 0.84f, 0.29f, 0.9f, 0.31f, 0.94f, 0.27f, 0.98f, 0), 16); foreach (float h in new[] { 4.75f, 5.3f }) Beam("rust", A(0.15f, h, 0), V(0.3f, 0.07f, 0.12f), arm, 0); foreach (var z in new[] { -0.12f, 0.12f }) { Lathe("insulator", A(0.42f, 5.52f, z), up, Line(0, 0.045f, 0.04f, 0.055f, 0.08f, 0.04f, 0.12f, 0.055f, 0.2f, 0.02f, 0.22f, 0), 8, 0); Tube("cable", new[] { A(0.42f, 5.72f, z), A(0.2f, 6.2f, z), ends[z < 0 ? 0 : 1] }, 0.01f, 4, 0.2f, 0); } for (int i = 0; i < 8; i++) Beam("rust", A(0.42f + Mathf.Cos(i * 0.785f) * 0.31f, 5.0f, Mathf.Sin(i * 0.785f) * 0.31f), V(0.05f, 0.66f, 0.012f), arm * Quaternion.Euler(0, 90 - i * 45, 0), 0);
                    }
                    if (last != null) for (int i = 0; i < 3; i++)
                    {
                        if (k == torn && i == 2)
                        {
                            // One wire came down in some storm. It hangs from both poles and ends in the grass.
                            foreach (var (from, to) in new[] { (last[i], ends[i]), (ends[i], last[i]) }) { var way = (to - from).normalized; way.y = 0; var end = from + way * 2.3f; end.y = Under(end) + 0.03f; Tube("cable", new[] { from, from + way * 0.7f + Vector3.down * 1.6f, from + way * 1.3f + Vector3.down * (from.y - end.y) * 0.66f, end, end + way * 0.8f + t * V(0.35f, 0, 0), end + way * 1.2f + t * V(-0.1f, 0, 0) }, 0.014f, 4, 0.3f, 0); }
                            continue;
                        }
                        float sag = 1.0f + i * 0.22f + O(0, 0.35f); var a = last[i]; var b = ends[i]; Tube("cable", Enumerable.Range(0, 9).Select(n => { float f = n / 8f; return Vector3.Lerp(a, b, f) + Vector3.down * sag * 4 * f * (1 - f); }).ToArray(), 0.014f, 3, 0, 0);
                    }
                    last = ends;
                }
                posts.Add(V(p.x, 0.17f, p.z)); if (k % 6 == 4) using (Track("papers on a pole")) { var o = arm * V(1, 0, -0.55f).normalized; Paper(k % 4 == 0 ? "Poster_Sunday" : "Note_Bear", A(0, 1.72f, 0) + o * 0.14f, o, 0.27f, 0.38f, O(-4, 4)); }
                Weeds(p + t * V(-0.45f, 0, -0.35f), p + t * V(0.45f, 0, 0.35f), 4, 3300 + k, 0.35f, 1.2f, 0.06f, true); if (k % 3 == 2 && k != snapped) Climb(p, up, 0.13f, O(2.2f, 4.6f), 13 + k % 5, 3500 + k);
            }
        }

        /// <summary>Ivy that found something thin to climb: a pole or the leg of a sign.</summary>
        static void Climb(Vector3 foot, Vector3 up, float r, float h, int leaves, int seed)
        {
            using var track_ = Track("climbing ivy"); worn = new System.Random(seed); var lie = Quaternion.FromToRotation(Vector3.up, up);
            for (int i = 0; i < leaves; i++) { float f = Mathf.Pow((i + O(0, 1)) / leaves, 1.25f), a = O(0, 360), size = O(0.42f, 0.72f) * (1 - 0.4f * f); var o = lie * Quaternion.Euler(0, a, 0) * Vector3.forward; var turn = Quaternion.LookRotation(-o, up) * Quaternion.Euler(O(-14, 14), O(-18, 18), O(-30, 30)); int tile = f > 0.75f ? 3 : O(0, 1) < 0.5f ? 0 : 1; Art.Card("Ivy", foot + up * (f * h + size * 0.25f) + o * (r + 0.03f), turn * Vector3.right * size, turn * Vector3.up * size, Tile(tile), (o + Vector3.up * 0.4f).normalized); }
        }

        // ---------- fences ----------

        /// <summary>From, to, side, and if it is wire. Trees keep out of these strips, see Clear.</summary>
        static readonly (float s0, float s1, float side, bool wire)[] oldFences = { (-34, -6, 8.0f, false), (20, 62, 8.1f, false), (64, 94, -9.6f, true), (141, 171, 8.2f, true), (402, 441, 8.1f, false), (416, 447, -9.7f, true), (603, 634, 8.1f, false) };
        static void OldFences()
        {
            int n = 0;
            foreach (var (s0, s1, side, wire) in oldFences)
            {
                worn = new System.Random(4000 + n++); using var track_ = Track("old fence"); var heads = new List<(Vector3 foot, Quaternion q, bool stands)>(); float step = wire ? 3.1f : 2.5f;
                for (float s = s0; s <= s1; s += step) { float o = side + O(-0.12f, 0.12f); var p = Road.At(s + O(-0.2f, 0.2f), o, out var t); bool fell = O(0, 1) < 0.12f, gone = !fell && O(0, 1) < 0.07f; var q = t * Quaternion.Euler(fell ? O(-20, 20) : O(-6, 6), O(-8, 8), fell ? Mathf.Sign(side) * -O(52, 74) : O(-7, 7)); heads.Add((p, q, !fell && !gone)); if (gone) { Beam("wood old", p + Vector3.up * 0.06f, V(0.11f, 0.4f, 0.11f), q, 0); continue; } Beam("wood old", p + q * Vector3.up * 0.45f, V(wire ? 0.09f : 0.12f, 1.35f, wire ? 0.09f : 0.12f), q); if (!fell) posts.Add(V(p.x, 0.1f, p.z)); }
                for (int i = 0; i + 1 < heads.Count; i++)
                {
                    var (a, qa, oka) = heads[i]; var (b, qb, okb) = heads[i + 1];
                    foreach (float h in wire ? new[] { 0.4f, 0.72f, 1.03f } : new[] { 0.5f, 0.98f })
                    {
                        if (wire ? O(0, 1) < 0.16f : O(0, 1) < 0.2f) continue; Vector3 x = a + (oka ? qa * V(0, h, 0) : Vector3.up * 0.1f), y = b + (okb ? qb * V(0, h, 0) : Vector3.up * 0.1f);
                        if (wire) { float sag = O(0.02f, 0.16f); Tube("cable", new[] { x, (x + y) / 2 + Vector3.down * sag, y }, 0.006f, 3, 0.4f, 0); continue; }
                        if (O(0, 1) < 0.2f) { if (O(0, 1) < 0.5f) y = b + Vector3.up * 0.06f; else x = a + Vector3.up * 0.06f; } var mid = (x + y) / 2; float low = Under(mid) + 0.06f; if (mid.y < low) mid.y = low; var way = y - x; Beam("wood old", mid + Quaternion.LookRotation(way) * V(-Mathf.Sign(side) * 0.07f, 0, 0), V(0.045f, 0.13f, way.magnitude + 0.22f), Quaternion.LookRotation(way) * Quaternion.Euler(0, 0, O(-6, 6)), 1);
                    }
                }
            }
        }

        // ---------- signs, stones and pipes ----------

        static void Signs()
        {
            void Board(string sign, float s, float side, float w, float h, float up, float yaw = 0, float lean = 0, int ivy = 0)
            {
                using var track_ = Track("road board"); var p = Road.At(s, side, out var t); var r = t * Quaternion.Euler(0, yaw, lean); foreach (var x in new[] { -1, 1 }) Tube("pole", new[] { p + r * V(x * w * 0.38f, -0.4f, 0.07f), p + r * V(x * w * 0.38f, up + h * 0.5f + 0.06f, 0.07f) }, 0.055f, 7, 0); var c = p + r * V(0, up, 0); Beam("rust", c + r * Vector3.forward * 0.016f, V(w, h, 0.03f), r); foreach (var y in new[] { -0.3f, 0.3f }) Beam("wood old", c + r * V(0, y * h, 0.045f), V(w * 0.94f, 0.07f, 0.035f), r, 0); Face(Mat(sign), c - r * Vector3.forward * 0.004f, r * Vector3.right * w, r * Vector3.up * h, c, 0, true);
                Weeds(p + r * V(-w * 0.5f, 0, 0), p + r * V(w * 0.5f, 0, 0), 6, 4100 + (int)s, 0.3f, 1.25f, 0.06f, true); if (ivy != 0) Climb(p + r * V(ivy * w * 0.38f, 0, 0.07f), r * Vector3.up, 0.06f, up + h * 0.4f, 15, 4200 + (int)s);
            }
            Board("Road_Works", 176, 6.3f, 2.5f, 1.25f, 1.75f, 6, -5, 1); Board("Road_End", 548, 5.7f, 1.05f, 0.7f, 1.9f, 4, 7); Board("Road_Area", 638, 6.4f, 2.8f, 1.1f, 2.0f, 5, 3, -1);
            // A plate on one pipe. Round or with three corners, the picture itself is cut out.
            void Plate(string sign, float s, float side, float up, float size, float yaw, float lean, bool round)
            {
                using var track_ = Track("road plate"); var p = Road.At(s, side, out var t); var r = t * Quaternion.Euler(O(-3, 3), yaw, lean); Tube("rust", new[] { p - r * Vector3.up * 0.3f, p + r * Vector3.up * (up + size * 0.36f) }, 0.032f, 8, 0); var c = p + r * V(0, up, -0.04f); Face(Mat(sign), c, r * Vector3.right * size, r * Vector3.up * size, c + r * Vector3.back, 0, true); foreach (float y in round ? new[] { -0.2f, 0.2f } : new[] { -0.28f, 0.05f }) Beam("iron", c + r * V(0, y * size, 0.022f), V(0.1f, 0.05f, 0.03f), r, 0);
                if (round) Lathe("rust", c + r * Vector3.forward * 0.004f, r * Vector3.forward, Line(0, size * 0.486f, 0.004f, size * 0.486f, 0.004f, 0), 26, 1); else { Vector3 K(float x, float y) => c + r * V((x - 0.5f) * size, (y - 0.5f) * size, 0.004f); Three(Mat("rust"), K(0.012f, 0.098f), K(0.988f, 0.098f), K(0.5f, 0.965f), r * Vector3.forward, c + r * Vector3.forward); }
                Weeds(p + r * V(-0.2f, 0, 0), p + r * V(0.2f, 0, 0), 3, 4300 + (int)s, 0.25f, 1.1f, 0.06f, true); posts.Add(V(p.x, 0.05f, p.z));
            }
            worn = new System.Random(43); Plate("Road_Speed", 43, 5.8f, 2.05f, 0.72f, 8, -4, true); Plate("Road_Bend", 134, 5.9f, 2.1f, 0.86f, -6, 5, false); Plate("Road_Bend", 279, 5.7f, 1.95f, 0.86f, 14, -19, false); Plate("Road_Beast", 394, 5.8f, 2.1f, 0.86f, 5, 4, false); Plate("Road_Speed", 616, 5.8f, 2.0f, 0.72f, -18, 11, true);
            // An old stone, half sunk into the ground.
            using (Track("mile stone")) { var p = Road.At(349, 5.0f, out var t); var r = t * Quaternion.Euler(-7, 12, 6); Beam("wall stone", p + r * V(0, 0.24f, 0), V(0.42f, 0.62f, 0.2f), r); Lathe("wall stone", p + r * V(0, 0.55f, 0.1f), r * Vector3.back, Line(0, 0.21f, 0.2f, 0.21f, 0.2f, 0), 20); Face(Mat("Road_Stone"), p + r * V(0, 0.32f, -0.1035f), r * Vector3.right * 0.36f, Vector3.up * 0.54f, p + r * V(0, 0.3f, -1), 0, true); }
            Weeds(Road.At(349, 4.7f, out _), Road.At(349, 5.3f, out _), 4, 4400, 0.25f, 0.9f, 0.05f, true);
            // Pipes that carry the ditch under the road.
            foreach (var (s, side) in new[] { (92f, 1), (92f, -1), (356f, 1), (468f, 1), (468f, -1), (585f, -1) }) using (Track("pipe under the road")) { var p = Road.At(s, side * 5.05f, out var t); p.y = Road.At(s, out _).y - 0.34f; var o = t * V(side, 0, 0); Lathe("wall concrete", p - o * 0.5f, o, Line(0, 0.30f, 0.92f, 0.30f, 0.92f, 0.23f, 0.1f, 0.23f), 16, 1); Lathe("black", p + o * 0.08f, o, Line(0, 0, 0, 0.235f), 16, 0); foreach (var q in new[] { -1, 1 }) Beam("wall stone", p + o * 0.18f + t * V(0, 0.02f, q * 0.55f), V(0.3f, 0.72f, 0.5f), t * Quaternion.Euler(0, q * side * 24, 0)); Beam("wall stone", p + o * 0.12f + Vector3.up * 0.36f, V(0.34f, 0.14f, 1.5f), t); }
        }

        // ---------- the boards of Hollow and Sons ----------

        static void Turned(float s, float side, out Vector3 p, out Quaternion r) { p = Road.At(s, side, out var t); r = t * Quaternion.Euler(0, side > 0 ? 14 : -14, 0); }
        static void Bill(string sign, float s, float side)
        {
            Turned(s, side, out var p, out var r); const float w = 6, h = 3, up = 3.5f; int seed = (int)s; worn = new System.Random(5000 + seed); r *= Quaternion.Euler(0, 0, O(-1.1f, 1.1f)); Vector3 P(float x, float y, float z) => p + r * V(x, y, z); var c = P(0, up, 0);
            foreach (var x in new[] { -2.1f, 0f, 2.1f }) { float foot = Under(P(x, 0, 0.2f)) - P(x, 0, 0.2f).y - 0.3f; Beam("pole", P(x, (5.1f + foot) / 2, 0.2f), V(0.2f, 5.1f - foot, 0.2f), r); var back = P(x, 0, 2.0f); back.y = Under(back) - 0.25f; if (x != 0) Tube("pole", new[] { P(x, 3.4f, 0.28f), back }, 0.07f, 6, 0); }
            Beam("wood old", P(-1.05f, 0.95f, 0.3f), V(2.7f, 0.12f, 0.04f), r * Quaternion.Euler(0, 0, 34), 0); Beam("wood old", P(1.05f, 0.95f, 0.3f), V(2.7f, 0.12f, 0.04f), r * Quaternion.Euler(0, 0, -34), 0);
            Beam("board", P(0, up, 0.05f), V(w + 0.1f, h + 0.1f, 0.08f), r); Face(Mat(sign), P(0, up, -0.004f), r * V(w, 0, 0), r * V(0, h, 0), c, 0, true); foreach (var y in new[] { -1, 1 }) Beam("wood old", P(0, up + y * (h / 2 + 0.08f), 0), V(w + 0.34f, 0.16f, 0.16f), r); foreach (var x in new[] { -1, 1 }) Beam("wood old", P(x * (w / 2 + 0.08f), up, 0), V(0.16f, h + 0.3f, 0.16f), r * Quaternion.Euler(0, 0, x == (seed % 2 * 2 - 1) ? 1.6f : 0));
            // The plank for whoever changes the words lies in two pieces, one of them hangs down.
            float cut = seed % 2 == 0 ? 0.7f : -0.7f, L0 = cut + 2.8f, L1 = 2.8f - cut; Beam("wood old", P(-2.8f + L0 / 2, up - 1.86f, -0.42f), V(L0 - 0.06f, 0.05f, 0.42f), r); Beam("wood old", P(cut + L1 / 2, up - 1.98f, -0.42f), V(L1, 0.05f, 0.4f), r * Quaternion.Euler(0, 0, -5.5f)); foreach (var x in new[] { -2.3f, 0f, 2.3f }) Beam("iron", P(x, up - 1.92f, -0.3f), V(0.05f, 0.06f, 0.8f), r, 0);
            // Three lamps over the picture. One still burns, one is gone, one hangs on its wire.
            foreach (var x in new[] { -2.3f, 0f, 2.3f })
            {
                if (x == 0) { Tube("iron", new[] { P(x, up + 1.62f, 0), P(x, up + 2.0f, -0.5f), P(x, up + 1.95f, -1.0f) }, 0.025f, 6, 0.2f, 0); Lathe("rust", P(x, up + 1.96f, -1.0f), r * V(0, -1, 0.45f), Line(0, 0.03f, 0.05f, 0.09f, 0.16f, 0.17f), 12, 0); continue; }
                bool hangs = x > 0 == (seed % 2 == 0); Tube("iron", new[] { P(x, up + 1.62f, 0), P(x, up + (hangs ? 1.9f : 1.8f), -0.42f), P(x + (hangs ? 0.05f : 0.12f), up + (hangs ? 1.72f : 1.95f), hangs ? -0.72f : -0.6f) }, 0.025f, 6, 0.15f, 0); if (!hangs) continue; Tube("cable", new[] { P(x + 0.05f, up + 1.72f, -0.72f), P(x + 0.09f, up + 1.3f, -0.74f), P(x + 0.06f, up + 1.02f, -0.72f) }, 0.008f, 4, 0.1f, 0); Lathe("rust", P(x + 0.06f, up + 1.04f, -0.72f), r * V(0.2f, -1, 0.1f), Line(0, 0.03f, 0.05f, 0.09f, 0.16f, 0.17f), 12, 0);
            }
            foreach (var x in new[] { -2.1f, 2.1f }) { var q = P(x, 0, 0.2f); posts.Add(V(q.x, 0.2f, q.z)); }
            var a = P(-3f, 0, -0.1f); var b = P(3f, 0, -0.1f); a.y = Under(a); b.y = Under(b); Weeds(a, b, 15, 5100 + seed, 0.5f, 1.5f, 0.06f, true); foreach (var (x, tall, n) in seed % 2 == 0 ? new[] { (-2.1f, 4.4f, 20), (0f, 1.6f, 8) } : new[] { (2.1f, 5.0f, 22), (-2.1f, 1.9f, 9) }) { var f = P(x, 0, 0.2f); f.y = Under(f); Climb(f, r * Vector3.up, 0.12f, tall, n, 5200 + seed + n); }
        }
    }
}
