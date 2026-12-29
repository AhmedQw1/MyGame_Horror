using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What time did to the two places behind the factory: plants that grow through old heads, chains, heads that are only wire, pressed bales, and the parade of 1961 that falls apart in high grass.</summary>
    public static partial class Outside
    {
        // ---------- pieces ----------

        /// <summary>A chain that hangs or lies. Every second link is turned.</summary>
        static void Chain(Vector3 a, Vector3 b, float sag, float link = 0.055f, string look = "rust")
        {
            Vector3 At(float t) => Vector3.Lerp(a, b, t) + Vector3.down * sag * 4 * t * (1 - t); float len = 0; for (int i = 0; i < 12; i++) len += (At((i + 1) / 12f) - At(i / 12f)).magnitude; int n = Mathf.Max(2, Mathf.CeilToInt(len / link));
            for (int i = 0; i < n; i++) { var p = At(i / (float)n); var r = At((i + 1) / (float)n); var d = r - p; var side = Mathf.Abs(d.normalized.y) > 0.9f ? Vector3.forward : Vector3.up; Beam(look, (p + r) / 2, V(link * 0.6f, link * 0.2f, d.magnitude * 1.38f), Quaternion.LookRotation(d, side) * Quaternion.Euler(0, 0, i % 2 * 90), 0); }
        }
        /// <summary>A head before anybody put paper on it: rings of wire, two ears, and here and there a rest of the skin.</summary>
        static void WireHead(Vector3 at, Quaternion q, float s, int seed, bool ears = true, float skin = 0.35f)
        {
            using var track_ = Track("wire head"); float r = 0.0075f + 0.003f * s; Vector3 P(float x, float y, float z) => at + q * V(x, y, z) * s; Vector3[] Ring(Func<float, Vector3> f, int n = 20) => Enumerable.Range(0, n + 1).Select(i => { var u = f(i * Mathf.PI * 2 / n); return P(u.x, u.y, u.z); }).ToArray();
            for (int k = 0; k < 5; k++) { float a = k * Mathf.PI / 5; Tube("rust", Ring(t => V(Mathf.Cos(a) * Mathf.Cos(t) * 0.5f, Mathf.Sin(t) * 0.54f, Mathf.Sin(a) * Mathf.Cos(t) * 0.5f)), r, 5, 0, 0); } foreach (float y in new[] { -0.4f, -0.16f, 0.1f, 0.34f }) { float w = 0.5f * Mathf.Sqrt(1 - y * y / 0.2916f); Tube("rust", Ring(t => V(Mathf.Cos(t) * w, y, Mathf.Sin(t) * w)), r, 5, 0, 0); }
            Tube("rust", Ring(t => V(Mathf.Cos(t) * 0.19f, -0.13f + Mathf.Sin(t) * 0.13f, 0.62f), 14), r, 5, 0, 0); foreach (var (x, y) in new[] { (-0.19f, -0.13f), (0.19f, -0.13f), (0f, 0f) }) Tube("rust", new[] { P(x, y, 0.62f), P(x * 1.1f, y, 0.42f) }, r, 5, 0, 0); if (ears) foreach (int e in new[] { -1, 1 }) Tube("rust", Ring(t => V(e * (0.33f + Mathf.Cos(t) * 0.13f), 0.56f + Mathf.Sin(t) * 0.17f, 0), 14), r, 5, 0, 0);
            if (skin > 0) Ball("old paper thin", at, V(1.03f, 1.1f, 1.03f) * s, 26, 18, u => Mathf.PerlinNoise(u.x * 1.7f + seed * 3.1f + 9, u.y * 1.9f + u.z * 1.4f + seed + 9) > skin + 0.05f || u.y > 0.93f, q, false, 0);
        }
        /// <summary>Heads out of the press: a block of fur, bound with band iron.</summary>
        static void Bale(Vector3 at, float yaw, int seed)
        {
            using var track_ = Track("bale"); var q = Quaternion.Euler(0, yaw, 0); string[] rags = { "fur gray", "fur brown", "hessian dark", "hessian" }; Ball(rags[seed % 4], at + V(0, 0.48f, 0), V(1.26f, 0.98f, 1.0f), 30, 18, null, q, false, 1, u => Mathf.Pow(Mathf.Pow(Mathf.Abs(u.x), 7) + Mathf.Pow(Mathf.Abs(u.y), 7) + Mathf.Pow(Mathf.Abs(u.z), 7), -1 / 7f) * (0.95f + 0.05f * Mathf.Sin(u.x * 8 + seed) * Mathf.Cos(u.z * 7 + u.y * 6)));
            foreach (var x in new[] { -0.3f, 0.3f }) { Beam("rust", at + q * V(x, 0.97f, 0), V(0.045f, 0.012f, 1.0f), q, 0); foreach (int s in new[] { -1, 1 }) Beam("rust", at + q * V(x, 0.48f, s * 0.5f), V(0.045f, 0.98f, 0.012f), q, 0); }
            Mascot(seed * 3 + 1, at + q * V(-0.02f, 0.5f, 0.3f), q * Quaternion.Euler(0, 0, seed * 50), 0.66f, 9, true); Mascot(seed * 5 + 2, at + q * V(0.42f, 0.42f, -0.12f), q * Quaternion.Euler(0, 90, seed * 70), 0.6f, 9, true); Block("Bale", at + V(0, 0.48f, 0), V(1.2f, 0.98f, 0.98f), q);
        }
        /// <summary>A glass eye as big as a fist. It looks at whoever comes out of the door.</summary>
        static void Eye(Vector3 at, float s, string iris) { var d = (exit + V(O(-3, 3), 0, O(-3, 3)) - at).normalized; at.y += s * 0.42f; Ball("bone", at, V(s, s, s), 14, 10); var q = Quaternion.LookRotation(d); Ball(iris, at + d * s * 0.36f, V(s * 0.56f, s * 0.56f, s * 0.34f), 12, 8, null, q, false, 0); Ball("black", at + d * s * 0.45f, V(s * 0.27f, s * 0.27f, s * 0.18f), 9, 7, null, q, false, 0); }

        // ---------- the scrapyard ----------

        /// <summary>The hill has lain here long enough for a forest to begin on it.</summary>
        static void Overgrown(Func<float, float, Vector3> at, Func<Vector3, Vector3> up)
        {
            var rnd = new System.Random(91); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); using var track_ = Track("plants on the hill"); string[] kinds = { "Weed0", "Sward1", "Fern0", "Sward2", "Bramble0", "Sward0", "Weed1", "Fern1", "Shroom0", "Bramble1" };
            for (int k = 0; k < 44; k++) { string n = kinds[rnd.Next(kinds.Length)]; var p = at(k * 2.39996f + 0.4f, Mathf.Sqrt((k + 0.7f) / 45f)); var u = up(p); if (n.StartsWith("Shroom")) p += u * 0.12f; Put(n, p + u * 0.10f, Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(u, Vector3.up, 0.6f)) * Quaternion.Euler(0, R(0, 360), 0), Vector3.one * R(1.0f, 1.9f) * (n.StartsWith("Bramble") ? 0.6f : 1), false, At.Origin); }
            foreach (var (a, r, s) in new[] { (0.9f, 0.55f, 1.25f), (3.7f, 0.72f, 1.0f), (5.2f, 0.35f, 0.85f) }) Put("Sapling0", at(a, r) + V(0, -0.1f, 0), Quaternion.Euler(R(-8, 8), R(0, 360), R(-8, 8)), Vector3.one * s, true, At.Origin);
        }
        static void Scrap()
        {
            worn = new System.Random(92); Vector3 G(float x, float z, float up = 0) => V(x, On(x, z) + up, z);
            // A chain once kept people away from the hill. It lies on the ground.
            using (Track("chain")) { var stand = new[] { G(-29.0f, 21.6f), G(-26.0f, 25.2f), G(-25.4f, 30.0f) }; foreach (var p in stand) { float lean = O(-9, 9); var q = Quaternion.Euler(lean, 0, O(-9, 9)); Tube("rust", new[] { p - V(0, 0.2f, 0), p + q * V(0, 0.95f, 0) }, 0.035f, 8, 0); Block("Chain post", p + V(0, 0.5f, 0), V(0.14f, 1.0f, 0.14f)); } for (int i = 0; i < 2; i++) { var a = stand[i] + V(0, 0.82f, 0); var m = Vector3.Lerp(stand[i], stand[i + 1], 0.22f) + V(0, 0.03f, 0.2f); var e = Vector3.Lerp(stand[i], stand[i + 1], 0.86f) + V(0.2f, 0.03f, -0.1f); Chain(a, m, 0.12f); Chain(m, Vector3.Lerp(m, e, 0.5f) + V(0.35f, 0, 0.2f), 0); Chain(Vector3.Lerp(m, e, 0.5f) + V(0.35f, 0, 0.2f), e, 0); } }
            // From the crane hangs what it lifted with before the claw, and beside its foot lies the rest.
            using (Track("crane chain")) { var c = crane + CraneTurn * V(-0.62f, 10.75f, -1.9f); Chain(c, c + V(0, -6.4f, 0), 0, 0.09f); Tube("rust", new[] { c + V(0, -6.4f, 0), c + V(0, -6.65f, 0), c + V(0.13f, -6.82f, 0), c + V(0, -6.95f, 0), c + V(-0.12f, -6.83f, 0) }, 0.035f, 7, 0.06f, 0); var o = G(crane.x + 2.0f, crane.z - 1.4f, 0.03f); for (int i = 0; i < 26; i++) { float a = i * 0.52f, r = 0.34f - i * 0.004f; var p = o + V(Mathf.Cos(a) * r, i * 0.0045f, Mathf.Sin(a) * r); var n = o + V(Mathf.Cos(a + 0.52f) * r, (i + 1) * 0.0045f, Mathf.Sin(a + 0.52f) * r); Beam("rust", (p + n) / 2, V(0.055f, 0.02f, (n - p).magnitude * 1.3f), Quaternion.LookRotation(n - p) * Quaternion.Euler(0, 0, i % 2 * 90), 0); } Put("utility_box_02", G(crane.x - 1.62f, crane.z + 0.4f, 0.35f), 270); Tube("cable", new[] { G(crane.x - 1.62f, crane.z + 0.4f, 1.2f), G(crane.x - 1.0f, crane.z + 0.5f, 1.5f), V(crane.x - 0.6f, 4f, crane.z + 0.5f), V(crane.x - 0.6f, 10.4f, crane.z + 0.5f) }, 0.022f, 6, 0.2f, 0); Climb(V(crane.x + 0.55f, 0.5f, crane.z + 0.55f), Vector3.up, 0.09f, 4.6f, 44, 921); Climb(V(crane.x - 0.55f, 0.5f, crane.z - 0.55f), Vector3.up, 0.09f, 2.8f, 28, 922); }
            // A sign for those who still worked here.
            using (Track("scrap sign")) { var p = G(-25.0f, 19.4f); var q = Quaternion.Euler(0, 72, -3); foreach (int s in new[] { -1, 1 }) Tube("pole", new[] { p + q * V(s * 0.72f, -0.2f, 0), p + q * V(s * 0.72f, 1.95f, 0) }, 0.045f, 7, 0); Beam("sign back", p + q * V(0, 1.45f, 0.05f), V(1.74f, 0.88f, 0.04f), q); Face(Mat("Scrap_Heads"), p + q * V(0, 1.45f, 0.072f), q * V(-1.7f, 0, 0), q * V(0, 0.85f, 0), p + q * V(0, 1.45f, 5), 0, true); Block("Sign", p + V(0, 1, 0), V(1.7f, 2, 0.14f), q); Weeds(p + q * V(-0.9f, 0, 0), p + q * V(0.9f, 0, 0), 12, 923, 0.25f, 1.5f); }
            // Heads of wire, bales out of the press, eyes and teeth.
            foreach (var (x, z, s, lie, seed) in new[] { (-43.4f, 27.4f, 1.0f, 74f, 1), (-29.4f, 46.2f, 0.95f, -28f, 2), (-41.8f, 34.8f, 1.15f, 24f, 3), (-20.2f, 38.8f, 0.8f, 100f, 4) }) { WireHead(G(x, z, s * 0.47f), Quaternion.Euler(lie, seed * 77, lie * 0.3f), s, seed); Block("Wire head", G(x, z, s * 0.45f), V(s, s, s) * 0.8f); }
            foreach (var (x, y, z, yaw, seed) in new[] { (-33.4f, 0f, 52.0f, 6f, 1), (-31.9f, 0f, 51.7f, -8f, 2), (-32.7f, 0.97f, 51.9f, 14f, 3), (-34.9f, 0f, 51.0f, 70f, 4) }) Bale(G(x, z, y - 0.02f), yaw, seed);
            using (Track("eyes")) for (int i = 0; i < 15; i++) { float a = -1.9f + i * 0.21f + O(-0.08f, 0.08f), r = O(8.9f, 11.4f); float x = hill.x + Mathf.Cos(a) * r * 1.05f, z = hill.z + Mathf.Sin(a) * r * 0.95f; if (Bare(x, z)) continue; Eye(G(x, z), O(0.10f, 0.2f), new[] { "paint blue", "paint green", "brass" }[i % 3]); }
            using (Track("teeth")) foreach (var (x, z, yaw) in new[] { (-25.9f, 32.8f, 40f), (-32.2f, 20.2f, 200f), (-44.0f, 30.6f, 130f) }) { var p = G(x, z, 0.05f); var q = Quaternion.Euler(O(-8, 8), yaw, O(-8, 8)); Tube("felt pink", Enumerable.Range(0, 11).Select(i => { float a = Mathf.Lerp(-10, 190, i / 10f) * Mathf.Deg2Rad; return p + q * V(Mathf.Cos(a) * 0.3f, 0, Mathf.Sin(a) * 0.34f); }).ToArray(), 0.045f, 7, 0); for (int i = 0; i < 9; i++) if (i != 5) { float a = Mathf.Lerp(8, 172, i / 8f); var t = p + q * V(Mathf.Cos(a * Mathf.Deg2Rad) * 0.3f, 0.075f, Mathf.Sin(a * Mathf.Deg2Rad) * 0.34f); Beam("bone", t, V(0.08f, 0.1f, 0.05f), q * Quaternion.Euler(0, 90 - a, 0), 0); } }
            // Iron that nobody weighed any more.
            using (Track("scrap iron")) { for (int i = 0; i < 6; i++) { var p = G(-46.2f + O(-0.3f, 0.3f), 33.6f + i * 0.14f, 0.09f + i % 3 * 0.12f); var d = Quaternion.Euler(0, 4 + O(-9, 9), 0) * V(0, 0, 1.8f); Girder("rust", p - d, p + d, 0.14f, 0.09f); } Block("Beams", G(-46.2f, 33.95f, 0.12f), V(0.7f, 0.32f, 3.7f)); foreach (var (x, z, yaw, tilt) in new[] { (-45.9f, 17.6f, 20f, 7f), (-24.6f, 49.6f, 110f, 5f), (-40.6f, 48.8f, 65f, 9f) }) Beam("rust sheet", G(x, z, 0.07f), V(1.5f, 0.012f, 0.9f), Quaternion.Euler(tilt, yaw, 0)); }
            foreach (var (n, x, z, w, a) in new[] { ("Oil0", -27.4f, 44.2f, 1.8f, 20f), ("Oil1", -25.2f, 42.6f, 1.5f, 80f), ("Leaves0", -44.6f, 9.6f, 2.4f, 40f), ("Leaves0", -39.2f, 42.6f, 2.2f, 200f), ("Leaves0", -21.0f, 48.6f, 2.0f, 120f), ("Leaves0", -46.0f, 40.6f, 2.4f, 300f) }) Spot(n, G(x, z), w, w, a, 0.9f);
        }

        // ---------- the parade of 1961 ----------

        /// <summary>What hangs from the edge of a wagon after sixty years, and what grew up around it.</summary>
        static void Decay(Vector3 at, Quaternion q, float w, float L)
        {
            using var track_ = Track("torn paper"); var rnd = new System.Random((int)Mathf.Abs(at.x * 13 + at.z * 3)); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); Vector3 P(float x, float y, float z) => at + q * V(x, y, z);
            for (int i = 0; i < 18; i++)
            {
                bool side = i % 3 != 0; int s = rnd.Next(2) * 2 - 1; float u = side ? R(-L / 2 + 0.2f, L / 2 - 0.2f) : R(-w / 2 + 0.2f, w / 2 - 0.2f), b = R(0.06f, 0.2f), l = R(0.35f, 0.78f); var o = side ? V(s, 0, 0) : V(0, 0, s); var r = side ? V(0, 0, 1) : V(1, 0, 0); var n = new Vector3[4, 3]; float bend = R(0.02f, 0.12f), skew = R(-0.12f, 0.12f);
                for (int k = 0; k < 4; k++) for (int j = 0; j < 3; j++) { float t = k / 3f; var p = (side ? V(s * (w / 2 + 0.09f), 0, u) : V(u, 0, s * (L / 2 + 0.09f))) + o * (bend * Mathf.Sin(t * 3.1f) + 0.02f) + r * ((j - 1) * b * (1 - t * R(0.25f, 0.7f)) + skew * t); n[k, j] = P(p.x, 0.87f - l * t + (j == 1 && k == 3 ? -0.05f : 0), p.z); }
                Net("old paper thin", n, P(0, 0, 0) + q * o * 30, P(0, 0, 0) + q * o * 30, 0);
            }
            int seed = (int)Mathf.Abs(at.x * 5 + at.z); Weeds(P(-w / 2 - 0.15f, 0, -L / 2), P(-w / 2 - 0.15f, 0, L / 2), 13, seed + 1, 0.3f, 1.9f); Weeds(P(w / 2 + 0.15f, 0, -L / 2), P(w / 2 + 0.15f, 0, L / 2), 13, seed + 2, 0.3f, 1.9f); Weeds(P(-w / 2, 0, L / 2 + 0.2f), P(w / 2, 0, L / 2 + 0.2f), 8, seed + 3, 0.3f, 1.7f);
            // Boards that rotted through.
            for (int i = 0; i < 3; i++) { float x = (i % 2 * 2 - 1) * (w / 2 + R(0.4f, 0.8f)); var p = P(x, 0, R(-L / 2, L / 2)); p.y = On(p.x, p.z) + 0.03f; Beam("wood old", p, V(R(0.12f, 0.2f), 0.035f, R(0.6f, 1.5f)), q * Quaternion.Euler(R(-3, 3), R(-50, 50), R(-4, 4)), 0); }
        }
        static void Parade()
        {
            worn = new System.Random(93); Vector3 G(float x, float z, float up = 0) => V(x, On(x, z) + up, z);
            // The float they were still building: a head of wire, taller than a man, with half a face.
            { var p = G(50.4f, 31.0f, 1.18f); WireHead(p, Quaternion.Euler(-6, 236, 9), 2.5f, 7, true, 0.52f); Ball("bone", p + Quaternion.Euler(-6, 236, 9) * V(-0.42f, 0.28f, 1.04f), V(0.5f, 0.54f, 0.3f), 16, 11, null, Quaternion.Euler(-6, 236, 9)); Ball("black", p + Quaternion.Euler(-6, 236, 9) * V(-0.42f, 0.26f, 1.17f), V(0.2f, 0.22f, 0.1f), 12, 8, null, Quaternion.Euler(-6, 236, 9), false, 0); Block("Wire giant", p, V(2.1f, 2.3f, 2.1f)); Weeds(p + V(-1.3f, -1.18f, -1.2f), p + V(1.2f, -1.18f, 1.2f), 22, 931, 0.9f, 2.0f, 0.05f); }
            // A line of flags that came down and was never rolled up.
            using (Track("tangled flags")) { var line = new List<Vector3>(); for (int i = 0; i < 40; i++) { float t = i / 39f, x = Mathf.Lerp(30.6f, 37.4f, t) + 0.8f * Mathf.Sin(t * 19), z = Mathf.Lerp(19.6f, 23.4f, t) + 0.9f * Mathf.Cos(t * 23 + 1); line.Add(G(x, z, 0.008f + 0.035f * Mathf.Abs(Mathf.Sin(i * 1.7f)))); } Tube("rope", line.ToArray(), 0.009f, 4, 0, 0); string[] c = { "cloth red", "sign gold", "cloth blue", "cloth white" }; for (int i = 1; i < 39; i += 2) { var p = line[i]; var d = (line[i + 1] - line[i - 1]).normalized * 0.14f; var tip = p + Quaternion.Euler(0, O(50, 130), 0) * d.normalized * 0.32f; tip.y = On(tip.x, tip.z) + 0.02f; Three(Mat(c[i / 2 % 4]), p - d, p + d, tip, Vector3.up, p + Vector3.up * 5); } }
            // Flags in a barrel, a drum without a skin, and the giant that lost its air.
            using (Track("parade flags")) { var b = G(27.4f, 12.8f, 0.7f); for (int i = 0; i < 5; i++) { var d = Quaternion.Euler(0, i * 72 + 15, 0) * V(0.26f + O(0, 0.12f), 1, 0); var top = b + d.normalized * O(1.5f, 2.0f); Tube("pole", new[] { b, top }, 0.016f, 5, 0, 0); Ball("brass", top, V(0.07f, 0.07f, 0.07f), 8, 6, null, null, false, 0); if (i == 3) continue; var n = new Vector3[4, 4]; float l = O(0.55f, 0.95f); var o = Quaternion.Euler(0, i * 72 + 105, 0) * Vector3.right; for (int k = 0; k < 4; k++) for (int j = 0; j < 4; j++) n[k, j] = Vector3.Lerp(top, b, 0.03f + k * 0.14f) + o * j * 0.13f * (1 - k * 0.1f) + V(0, -j * j * 0.05f * l - (j == 3 ? k % 2 * 0.08f : 0), 0) + d.normalized * 0.03f * Mathf.Sin(j * 2 + k); foreach (int e in new[] { -1, 1 }) { var far = top + Quaternion.Euler(0, 90 * e, 0) * o * 20; Net(i % 2 == 0 ? "cloth red" : "cloth white", n, far, far, 0); } } }
            { var c = G(47.0f, 7.4f); float Fold(Vector3 u) => 1 + 0.10f * Mathf.Sin(u.x * 7 + 1) * Mathf.Cos(u.z * 6) + 0.05f * Mathf.Sin(u.x * 15 + u.z * 11); using (Track("empty balloon")) { Ball("old balloon", c, V(4.4f, 0.95f, 2.7f), 34, 14, u => u.y < -0.15f, Quaternion.Euler(0, 14, 0), false, 1, Fold); Ball("old balloon", c + V(-2.5f, 0, 0.5f), V(2.1f, 0.8f, 1.9f), 26, 12, u => u.y < -0.15f, Quaternion.Euler(0, 40, 0), false, 1, Fold); foreach (var (x, z, yaw) in new[] { (-3.5f, 1.35f, 64f), (-3.7f, -0.1f, 100f), (1.7f, 1.5f, 20f), (1.9f, -1.35f, -28f) }) Ball("old balloon", c + V(x, 0, z), V(0.8f, 0.36f, 1.7f), 18, 9, u => u.y < -0.15f, Quaternion.Euler(0, yaw, 0), false, 1, Fold); Ball("coal", c + V(-2.7f, 0.36f, 0.1f), V(0.34f, 0.1f, 0.3f), 12, 7, null, null, false, 0); foreach (var x in new[] { -1.6f, 0.2f, 1.6f }) Tube("rope", new[] { c + V(x, 0.42f, -0.4f), c + V(x + 0.3f, 0.1f, -1.4f), G(c.x + x + 0.9f, c.z - 2.4f, 0.02f) }, 0.012f, 5, 0.2f, 0); } var was = level; level = solids; SolidBall("Empty balloon", c, V(4.3f, 0.85f, 2.6f), 18, 10, null, Quaternion.Euler(0, 14, 0)); SolidBall("Empty balloon", c + V(-2.5f, 0, 0.5f), V(2.0f, 0.7f, 1.8f), 16, 9, null, Quaternion.identity); level = was; Weeds(c + V(-3.4f, 0, 1.9f), c + V(2.6f, 0, 1.6f), 16, 932, 0.3f, 1.8f, 0.09f); }
            foreach (var (x, z, w, a) in new[] { (30.0f, 17.6f, 2.2f, 30f), (44.6f, 29.4f, 2.4f, 140f), (36.6f, 41.6f, 2.0f, 220f), (50.6f, 14.6f, 2.4f, 320f) }) Spot("Leaves0", G(x, z), w, w, a, 0.9f);
        }
    }
}
