using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What Harrow Lane was busy with once: a railway siding that crosses the street, a dock for trucks, pipes over the road, and everything that was left standing when the last shift went home.</summary>
    public static partial class Outside
    {
        // ---------- the siding ----------

        static readonly Vector2[] siding = { new Vector2(-48, -141), new Vector2(-36, -141), new Vector2(-24, -140.4f), new Vector2(-14, -137.4f), new Vector2(-6, -132f), new Vector2(0.6f, -126.2f), new Vector2(5.0f, -120.6f), new Vector2(7.0f, -114f) };
        /// <summary>A point on the siding, 0 behind the wall in the west, 5 at the door of the hall in the east.</summary>
        static Vector3 Siding(float t, out Quaternion q)
        {
            Vector2 C(float u) { int i = Mathf.Clamp((int)u, 0, 4); float f = u - i; Vector2 a = siding[i], b = siding[i + 1], c = siding[i + 2], d = siding[i + 3]; return 0.5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f); }
            var p = C(t); var w = (C(Mathf.Min(t + 0.02f, 5)) - C(Mathf.Max(t - 0.02f, 0))).normalized; q = Quaternion.LookRotation(V(w.x, 0, w.y)); return V(p.x, Under(V(p.x, 0, p.y)), p.y);
        }
        static void Rails()
        {
            using var track_ = Track("siding"); worn = new System.Random(71); var stops = new List<float>(); { float t = 0; var last = Siding(0, out _); stops.Add(0); while (t < 4.99f) { t += 0.004f; var p = Siding(t, out _); if ((p - last).magnitude >= 0.62f) { stops.Add(t); last = p; } } }
            bool Street(Vector3 p) => p.x > -14.9f && p.x < -2.6f;
            for (int i = 0; i + 1 < stops.Count; i++)
            {
                var a = Siding(stops[i], out var qa); var b = Siding(stops[i + 1], out var qb); if (a.x < -30.7f || a.z > -119.9f) continue; bool flat = Street(a);
                if (!flat) Beam("wood old", a + V(O(-0.05f, 0.05f), 0.02f, 0), V(2.2f + O(-0.15f, 0.2f), 0.12f, 0.22f), qa * Quaternion.Euler(0, O(-4, 4), 0), 0);
                // In the street old planks lie between the rails, some of them are gone.
                else for (int k = 0; k < 4; k++) if (O(0, 1) > 0.16f) Beam("wood old", (a + b) / 2 + qa * V(-0.48f + k * 0.32f, -0.03f - O(0, 0.008f), 0), V(0.29f, 0.09f, (b - a).magnitude + 0.02f), Quaternion.LookRotation(b - a), 0);
                foreach (float s in new[] { -0.72f, 0.72f }) { float up = flat ? -0.035f : 0.13f; Girder("rail", a + qa * V(s, up, 0), b + qb * V(s, up, 0), 0.13f, 0.07f); if (flat) Beam("black", (a + b) / 2 + qa * V(s - Mathf.Sign(s) * 0.075f, 0.004f, 0), V(0.06f, 0.012f, (b - a).magnitude), Quaternion.LookRotation(b - a), 0); }
            }
            for (int i = 0; i < 9; i++) { var p = Siding(O(1.0f, 4.7f), out var q); if (!Street(p)) Weeds(p + q * V(-1.1f, 0, 0), p + q * V(1.1f, 0, 0.6f), 4, 7200 + i, 0.4f, 1.3f, 0.05f, true); }
            // A cross of two planks and a double lamp, on both sides of the road. The lamps have been dark for as long as anybody remembers.
            foreach (var (x, z, yaw, lean) in new[] { (-3.75f, -139.4f, 0f, 4f), (-14.3f, -129.6f, 180f, -6f) })
            {
                var p = V(x, 0, z); p.y = Under(p); var q = Quaternion.Euler(0, yaw, lean); Vector3 P(float a, float b, float c) => p + q * V(a, b, c); Tube("rust", new[] { P(0, -0.3f, 0), P(0, 3.35f, 0) }, 0.05f, 8, 0); foreach (float s in new[] { -1f, 1f }) { var c = q * Quaternion.Euler(0, 0, s * 42 + 90); Beam("whitepaint", P(0, 2.95f, -0.06f - s * 0.012f), V(0.15f, 1.3f, 0.022f), c); foreach (float e in new[] { -0.5f, 0.5f }) Beam("redpaint", P(0, 2.95f, -0.06f - s * 0.012f) + c * V(0, e * 1.08f, -0.002f), V(0.152f, 0.24f, 0.024f), c, 0); }
                Beam("black", P(0, 2.12f, -0.07f), V(0.92f, 0.36f, 0.03f), q); foreach (float s in new[] { -0.28f, 0.28f }) { Lathe("black", P(s, 2.12f, -0.08f), q * Vector3.back, Line(0, 0.13f, 0.16f, 0.14f, 0.16f, 0.125f, 0.03f, 0.115f, 0.03f, 0), 14, 0); if (s < 0) Lathe("redpaint", P(s, 2.12f, -0.112f), q * Vector3.back, Line(0, 0.112f, 0.03f, 0.06f, 0.036f, 0), 14, 0); } posts.Add(V(p.x, 0.1f, p.z)); Weeds(P(-0.3f, 0, 0), P(0.3f, 0, 0), 3, 7300 + (int)x, 0.2f, 1.1f, 0.05f, true);
            }
        }

        /// <summary>The last wagon. It was never unloaded.</summary>
        static void Wagon()
        {
            using var track_ = Track("wagon"); worn = new System.Random(72); var c = Siding(4.12f, out var q); c.y += 0.2f; Vector3 P(float x, float y, float z) => c + q * V(x, y, z);
            foreach (var z in new[] { -1.35f, 1.35f }) { foreach (var x in new[] { -0.72f, 0.72f }) { Lathe("rust", P(x - Mathf.Sign(x) * 0.05f, 0.42f, z), q * V(Mathf.Sign(x), 0, 0), Line(0, 0, 0, 0.46f, 0.035f, 0.46f, 0.035f, 0.42f, 0.11f, 0.42f, 0.11f, 0.35f, 0.07f, 0.33f, 0.07f, 0.09f, 0.13f, 0.08f, 0.13f, 0), 22); Beam("iron", P(Mathf.Sign(x) * 0.92f, 0.52f, z), V(0.16f, 0.24f, 0.3f), q); Beam("iron", P(Mathf.Sign(x) * 0.92f, 0.72f, z), V(0.07f, 0.05f, 1.0f), q, 0); } Tube("rust", new[] { P(-0.8f, 0.42f, z), P(0.8f, 0.42f, z) }, 0.05f, 8, 0); }
            foreach (var x in new[] { -0.92f, 0.92f }) Girder("rust", P(x, 0.92f, -2.45f), P(x, 0.92f, 2.45f), 0.22f, 0.1f); Beam("board", P(0, 1.05f, 0), V(2.1f, 0.08f, 5f), q); foreach (var z in new[] { -2.5f, 2.5f }) { Beam("rust", P(0, 0.92f, z), V(2.1f, 0.24f, 0.1f), q); foreach (var x in new[] { -0.6f, 0.6f }) Lathe("iron", P(x, 0.92f, z), q * V(0, 0, Mathf.Sign(z)), Line(0, 0.07f, 0.24f, 0.07f, 0.24f, 0.17f, 0.28f, 0.16f, 0.3f, 0), 14, 0); }
            foreach (var s in new[] { -1, 1 }) { for (int i = 0; i < 4; i++) if (!(s < 0 && i == 3)) Beam("wood old", P(s * 1.04f, 1.22f + i * 0.25f, O(-0.03f, 0.03f)), V(0.05f, 0.235f, 5f), q * Quaternion.Euler(O(-0.6f, 0.6f), 0, 0)); foreach (var z in new[] { -2.3f, -0.8f, 0.8f, 2.3f }) Beam("rust", P(s * 1.09f, 1.55f, z), V(0.05f, 1.15f, 0.1f), q, 0); } foreach (var z in new[] { -2.48f, 2.48f }) for (int i = 0; i < 4; i++) Beam("wood old", P(0, 1.22f + i * 0.25f, z), V(2.08f, 0.235f, 0.05f), q);
            // Under the wet cloth are heads. One sees it only by the ears.
            var n = new Vector3[9, 17]; for (int i = 0; i < 9; i++) for (int k = 0; k < 17; k++) { float u = i / 8f - 0.5f, v = k / 16f - 0.5f, edge = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) * 2; float up = 0.34f + 0.20f * Mathf.Sin(u * 9 + 1) * Mathf.Sin(v * 15) + 0.10f * Mathf.Cos(v * 27 + u * 5); n[i, k] = P(u * 2.16f, 2.1f + up * (1 - Mathf.Pow(edge, 4)) - (edge > 0.99f ? 0.24f : 0), v * 5.08f); } Net("hessian dark", n, c + Vector3.up * 9, c + Vector3.up * 9);
            foreach (var (x, z, look, tilt) in new[] { (-0.35f, -1.55f, "fur gray", 8f), (-0.08f, -1.52f, "fur gray", -7f), (0.4f, 0.55f, "fur brown", 16f), (0.62f, 0.7f, "fur brown", -4f), (-0.55f, 1.6f, "fur black", -12f) }) Ball(look, P(x, 2.52f, z), V(0.15f, 0.56f, 0.08f), 12, 8, null, q * Quaternion.Euler(-10, 0, tilt)); foreach (var z in new[] { -1.7f, 0.1f, 1.75f }) Tube("rope", Enumerable.Range(0, 7).Select(i => { float u = i / 6f - 0.5f; return P(u * 2.24f, 2.12f + 0.52f * (1 - Mathf.Pow(Mathf.Abs(u) * 2, 3)), z + O(-0.04f, 0.04f)); }).ToArray(), 0.014f, 5, 0.1f, 0);
            // A shoe of iron before the wheel, so that it does not roll away.
            Beam("redpaint", P(0.72f, 0.09f, 1.98f), V(0.13f, 0.14f, 0.3f), q * Quaternion.Euler(-18, 0, 0), 0);
        }

        // ---------- the dock ----------

        /// <summary>Trucks backed up here. Along the hall with the eyes.</summary>
        static void Dock()
        {
            using var track_ = Track("loading dock"); worn = new System.Random(73); const float x = 2.4f, z0 = -119.3f, z1 = -109.4f, deep = 2.1f, h = 1.08f; float mid = (z0 + z1) / 2, L = z1 - z0; var room = V(x - 5, 3, mid); var east = V(-1, 0, 0);
            Beam("wall concrete", V(x - deep / 2, h / 2 - 0.1f, mid), V(deep, h + 0.2f, L), null, 1, room); Beam("floor worn", V(x - deep / 2, h + 0.03f, mid), V(deep + 0.06f, 0.07f, L + 0.06f), null, 1, room); Beam("rust", V(x - deep - 0.02f, h, mid), V(0.06f, 0.16f, L + 0.06f), null, 0, room);
            for (float z = z0 + 0.4f; z < z1; z += 0.8f) Beam("hazard red", V(x - deep - 0.052f, h - 0.02f, z), V(0.008f, 0.09f, 0.34f), Quaternion.Euler(O(-20, 20), 0, 0), 0, room);
            foreach (float z in new[] { -117.6f, -115.4f, -112.6f, -110.5f }) if (z != -112.6f) Tyre(V(x - deep - 0.17f, 0.62f + O(-0.05f, 0.05f), z), V(1, O(-0.08f, 0.08f), O(-0.08f, 0.08f)), 0.33f, 0.2f); else Beam("rubber", V(x - deep - 0.1f, 0.55f, z), V(0.14f, 0.5f, 0.3f), null, 0, room);
            for (int i = 0; i < 4; i++) Beam("wall concrete", V(x - 0.62f, h * (4 - i) / 5f / 2, z1 + 0.16f + i * 0.31f), V(1.2f, h * (4 - i) / 5f, 0.33f), null, 1, room); Tube("rust", new[] { V(x - 1.2f, 0.05f, z1 + 1.35f), V(x - 1.2f, 1.0f, z1 + 1.35f), V(x - 1.2f, h + 1f, z1), V(x - 1.2f, h + 0.02f, z1 - 0.06f) }, 0.024f, 7, 0.12f, 0);
            // A roof on struts. Two sheets are gone, one hangs down.
            for (int i = 0; i < 11; i++) { float z = z0 + (i + 0.5f) * L / 11; if (i == 4 || i == 8) continue; bool hangs = i == 5; Beam("wall sheet", V(x - 1.15f, 4.28f, z) + (hangs ? V(-0.25f, -0.42f, 0) : V(0, O(-0.02f, 0.02f), 0)), V(2.5f, 0.035f, L / 11 + 0.05f), Quaternion.Euler(0, 0, hangs ? 34 : 9), 1, room); }
            foreach (float z in new[] { z0 + 0.3f, mid, z1 - 0.3f }) { Girder("rust", V(x, 4.36f, z), V(x - 2.35f, 4.0f, z), 0.12f, 0.08f); Tube("rust", new[] { V(x, 3.1f, z), V(x - 1.75f, 4.02f, z) }, 0.03f, 6, 0, 0); } Girder("rust", V(x - 2.3f, 4.0f, z0), V(x - 2.3f, 4.0f, z1), 0.1f, 0.06f); Goose(V(x, 3.9f, -114.2f), east, 0, 0, 0.6f);
            Set2("wooden_crate_01", x - 0.7f, h + 0.065f, -118.3f, 12); Set2("wooden_crate_02", x - 0.62f, h + 0.065f, -117.1f, 78); Set2("Barrel_01", x - 0.5f, h + 0.065f, -111.0f, 30); Set2("Barrel_02", x - 1.15f, h + 0.065f, -110.7f, 80); Set2("trashbag", x - 0.6f, h + 0.065f, -112.4f, 200); Set2("industrial_storage_cart", x - 0.9f, h + 0.065f, -115.2f, 84);
            for (int i = 0; i < 4; i++) Crate_(V(x - 3.5f + O(-0.05f, 0.05f), i * 0.131f, -108.2f), 20 + O(-5, 5)); Weeds(V(x - deep - 0.1f, 0, z0), V(x - deep - 0.1f, 0, z1), 14, 7400, 0.2f, 1.1f, 0.05f, true); Stain("Leak1", V(x - deep - 0.02f, 0.6f, -114f), east, 1.8f, 1.2f, 0.7f); Vines(V(x, h, -118.9f), east, 2.2f, 3.4f, 26, 7401);
        }
        static void Set2(string n, float x, float y, float z, float yaw) => Put(n, V(x, y, z), yaw);
        /// <summary>One pallet.</summary>
        static void Crate_(Vector3 at, float yaw) { var r = Quaternion.Euler(0, yaw, 0); for (int i = 0; i < 5; i++) Beam("board", at + V(0, 0.13f, 0) + r * V(-0.5f + i * 0.25f, 0, 0), V(0.12f, 0.022f, 0.95f), r, 0); foreach (var k in new[] { -0.42f, 0, 0.42f }) Beam("board", at + V(0, 0.06f, 0) + r * V(0, 0, k), V(1.12f, 0.1f, 0.08f), r, 0); }

        // ---------- pipes over the street ----------

        static void PipeBridge()
        {
            using var track_ = Track("pipe bridge"); worn = new System.Random(74); const float z = -155.4f, x0 = -21.9f, x1 = 4.4f, y = 7.7f; var room = V(-9, 4, z);
            foreach (var x in new[] { -16.9f, -1.4f }) { foreach (var s in new[] { -0.7f, 0.7f }) { Girder("rust", V(x, -0.2f, z + s), V(x, y, z + s), 0.2f, 0.18f); Beam("wall concrete", V(x, 0.12f, z + s), V(0.62f, 0.5f, 0.62f), null, 1, room); } for (float h = 0.6f; h < y - 1; h += 2.3f) { Tube("rust", new[] { V(x, h, z - 0.7f), V(x, h + 2.2f, z + 0.7f) }, 0.022f, 5, 0, 0); Tube("rust", new[] { V(x, h, z + 0.7f), V(x, h + 2.2f, z - 0.7f) }, 0.022f, 5, 0, 0); } Beam("rust", V(x, y, z), V(0.2f, 0.18f, 1.7f), null, 1, room); Beam("yellow", V(x - 0.02f, 1.3f, z - 0.81f), V(0.24f, 1.5f, 0.02f), null, 0, room); posts.Add(V(x, 0.8f, z)); }
            foreach (var s in new[] { -0.75f, 0.75f }) { Girder("rust", V(x0, y + 0.18f, z + s), V(x1, y + 0.18f, z + s), 0.2f, 0.12f); Girder("rust", V(x0, y + 1.5f, z + s), V(x1, y + 1.5f, z + s), 0.14f, 0.1f); int n = 14; for (int i = 0; i < n; i++) { float a = Mathf.Lerp(x0, x1, i / (float)n), b = Mathf.Lerp(x0, x1, (i + 1) / (float)n); if (!(s < 0 && i == 5)) Tube("rust", new[] { V(i % 2 == 0 ? a : b, y + 0.2f, z + s), V(i % 2 == 0 ? b : a, y + 1.5f, z + s) }, 0.03f, 5, 0); Beam("rust", V(b, y + 0.85f, z + s), V(0.05f, 1.3f, 0.05f), null, 0, room); } }
            foreach (var (d, r, look, up) in new[] { (-0.36f, 0.27f, "pipe", 0.5f), (0.28f, 0.2f, "rust", 0.45f), (0.5f, 0.1f, "old enamel", 0.9f) }) { Tube(look, new[] { V(x0, y + up, z + d), V(x1, y + up, z + d) }, r, 14, 0); for (float x = x0 + 2; x < x1; x += 4.1f) Lathe("iron", V(x, y + up, z + d), Vector3.right, Line(0, r, 0, r + 0.06f, 0.08f, r + 0.06f, 0.08f, r), 14, 0); }
            // The warm coat of the big pipe came off and hangs down in rags.
            for (float x = x0 + 1; x < x1 - 1; x += O(1.6f, 3.4f)) { float w = O(0.5f, 1.3f); Lathe("hessian", V(x, y + 0.5f, z - 0.36f), Vector3.right, Line(0, 0.3f, w * 0.5f, 0.325f, w, 0.295f), 14, 0); if (O(0, 1) < 0.6f) { var n = new Vector3[4, 3]; float l = O(0.6f, 1.7f), b = O(0.12f, 0.3f); for (int i = 0; i < 4; i++) for (int k = 0; k < 3; k++) n[i, k] = V(x + w * 0.5f + (k - 1) * b * (1 - i * 0.22f), y + 0.24f - i * l / 3, z - 0.42f + 0.05f * Mathf.Sin(i * 2 + k)); foreach (var e in new[] { -1, 1 }) Net("hessian", n, V(x, y - 1, z + e * 9), V(x, y - 1, z + e * 9), 0); } }
            // How high a truck may be. Someone was higher.
            using (Track("height bar")) { var q = Quaternion.Euler(0, 0, -3.5f); Tube("cable", new[] { V(-10.6f, y + 0.1f, z - 0.8f), V(-10.6f, 6.12f, z - 0.8f) }, 0.01f, 4, 0, 0); Tube("cable", new[] { V(-7.4f, y + 0.1f, z - 0.8f), V(-7.4f, 5.93f, z - 0.8f) }, 0.01f, 4, 0, 0); for (int i = 0; i < 8; i++) Beam(i % 2 == 0 ? "yellow" : "black", V(-9, 5.95f, z - 0.8f) + q * V(-1.75f + i * 0.5f, 0, 0), V(0.5f, 0.2f, 0.03f), q, 0, V(-9, 5, z - 9)); }
        }

        // ---------- the tanks ----------

        static void Tanks()
        {
            using var track_ = Track("tank fittings"); worn = new System.Random(75); var at = Enumerable.Range(0, 3).Select(i => V(9.5f + (i % 2) * 1.5f, 0, -126.5f - i * 7.6f)).ToArray(); float[] top = { 12.5f, 13.5f, 12.5f };
            // A walk over the tops, a railing, and the pipes in which grain, or something like it, came down.
            for (int i = 0; i < 2; i++) { var a = at[i] + Vector3.up * (top[i] - 0.35f); var b = at[i + 1] + Vector3.up * (top[i + 1] - 0.35f); var way = b - a; var q = Quaternion.LookRotation(way); foreach (var s in new[] { -0.42f, 0.42f }) { Girder("rust", a + q * V(s, 0, 0), b + q * V(s, 0, 0), 0.14f, 0.07f); foreach (var h in new[] { 0.55f, 1.05f }) Tube("rust", new[] { a + q * V(s, h, 0), b + q * V(s, h, 0) }, 0.018f, 5, 0, 0); for (float f = 0; f <= 1.01f; f += 0.2f) Tube("rust", new[] { Vector3.Lerp(a, b, f) + q * V(s, 0, 0), Vector3.Lerp(a, b, f) + q * V(s, 1.05f, 0) }, 0.018f, 5, 0, 0); } for (float f = 0.04f; f < 1; f += 0.07f) if (O(0, 1) > 0.12f) Beam("wood old", Vector3.Lerp(a, b, f) + q * V(0, 0.08f, 0), V(0.95f, 0.04f, way.magnitude * 0.06f), q, 0); }
            foreach (var (i, r) in new[] { (0, 3.1f), (1, 3.1f), (2, 3.1f) }) { var c = at[i]; Tube("rust", new[] { c + V(0, 1.0f, 0), c + V(0, 0.55f, 0), c + V(-2.2f, 0.42f, 0.4f) }, 0.2f, 10, 0.3f); Lathe("rust", c + V(0, top[i] - 0.95f, 0), Vector3.up, Line(0, 0.52f, 0, 0.62f, 0.5f, 0.62f, 0.62f, 0.3f, 0.7f, 0), 14, 0); for (int k = 0; k < 5; k++) { float a = O(150, 215) * Mathf.Deg2Rad; var o = V(Mathf.Cos(a), 0, Mathf.Sin(a)); Stain(k % 2 == 0 ? "Rust0" : "Leak0", c + o * (r + 0.02f) + Vector3.up * O(4.4f, top[i] - 3.6f), o, O(1.4f, 2.2f), O(3.4f, 5.2f), 0.9f, 0, 95); } }
            // Letters as tall as a man. One tank for each thing a costume needs.
            foreach (var (i, word) in new[] { (0, "Ghost_Felt"), (1, "Ghost_Foam"), (2, "Ghost_Glue") }) { var o = V(-1, 0, 0); Ghost(word, at[i] + o * 3.12f + Vector3.up * 7.6f, o, 4.6f, 2.3f, 0.95f); }
            foreach (var (x, z, s) in new[] { (5.2f, -131.2f, 1f), (6.0f, -138.6f, 0.8f) }) Heap(V(x, 0, z), 2.6f * s, 0.75f * s, 76 + (int)z);
        }
        /// <summary>Something that was poured out here and has a skin by now.</summary>
        static void Heap(Vector3 at, float r, float h, int seed) { at.y = Under(at) - 0.08f; Ball("coal", at, V(r * 2, h * 2, r * 1.8f), 22, 12, u => u.y < -0.05f, Quaternion.Euler(0, seed * 37, 0), false, 1, u => 0.86f + 0.22f * Mathf.PerlinNoise(u.x * 2.3f + seed, u.z * 2.3f + u.y)); worn = new System.Random(seed + 7500); for (int i = 0; i < 6; i++) { float a = O(0, 6.28f), d = O(0.1f, 0.72f), k = 0.84f; Put(new[] { "Sward1", "Weed0", "Sward2", "Herb0" }[i % 4], at + V(Mathf.Cos(a) * d * r * k, h * k * Mathf.Sqrt(1 - d * d) - 0.1f, Mathf.Sin(a) * d * r * 0.9f * k), Quaternion.Euler(0, O(0, 360), 0), Vector3.one * O(0.6f, 1f), false); } }

        // ---------- what was left standing ----------

        static void Tyre(Vector3 c, Vector3 axis, float r, float w, bool rim = false) { axis = axis.normalized; Lathe("rubber", c - axis * w / 2, axis, Line(w * 0.5f, r * 0.56f, 0, r * 0.62f, 0, r * 0.9f, w * 0.16f, r * 0.985f, w * 0.84f, r * 0.985f, w, r * 0.9f, w, r * 0.62f, w * 0.5f, r * 0.56f), 20); if (rim) foreach (var s in new[] { -1, 1 }) Lathe("rust", c, axis * s, Line(w * 0.2f, 0, w * 0.2f, r * 0.2f, w * 0.05f, r * 0.24f, w * 0.05f, r * 0.5f, w * 0.42f, r * 0.62f), 14, 0); }
        /// <summary>A wooden wheel for cable.</summary>
        static void Reel(Vector3 at, float r, float wide, float yaw, bool lies)
        {
            using var track_ = Track("cable reel"); at.y = Under(at); var q = Quaternion.Euler(0, yaw, 0); var axis = lies ? Vector3.up : q * Vector3.right; var c = at + Vector3.up * (lies ? wide / 2 + 0.05f : r); foreach (var s in new[] { -1, 1 }) { Lathe("wood old", c + axis * (s * wide / 2 - 0.03f), axis, Line(0, 0, 0, r, 0.06f, r, 0.06f, 0), 20); Lathe("iron", c + axis * (s * (wide / 2 + 0.03f)), axis * s, Line(0, 0.13f, 0.02f, 0.12f, 0.02f, 0.05f, 0, 0), 10, 0); } Lathe("cable", c - axis * wide * 0.44f, axis, Line(0, r * 0.62f, wide * 0.44f, r * 0.68f, wide * 0.88f, r * 0.6f), 18, 0);
            var e = lies ? q * V(r * 0.6f, 0, 0) : V(0, -r * 0.66f, 0); var f = c + e; var g = f + q * V(0, 0, 0.9f); g.y = Under(g) + 0.02f; Tube("cable", new[] { f, f + q * V(0, -0.1f, 0.5f), g, g + q * V(0.4f, 0, 0.5f), g + q * V(0.2f, 0, 1.0f) }, 0.016f, 5, 0.2f, 0);
        }
        /// <summary>Drain pipes of concrete that nobody laid. Three below, two on top.</summary>
        static void Drains(Vector3 at, float yaw, int n, float r = 0.42f, float L = 2.2f) { using var track_ = Track("concrete pipes"); at.y = Under(at) - 0.03f; var q = Quaternion.Euler(0, yaw, 0); for (int row = 0; row < 2; row++) for (int i = 0; i < n - row; i++) { var c = at + q * V((i - (n - row - 1) / 2f) * r * 2.02f, r + row * r * 1.74f, O(-0.12f, 0.12f)); Lathe("wall concrete", c - q * V(0, 0, L / 2), q * Vector3.forward, Line(0, r * 0.76f, 0, r, L, r, L, r * 0.76f, 0.02f, r * 0.76f), 20); } foreach (var s in new[] { -1, 1 }) Beam("wood old", at + q * V(s * (n * r + 0.06f), 0.09f, 0), V(0.14f, 0.18f, 0.3f), q, 0); }
        /// <summary>An open box of steel for rubbish. What did not sell went in here.</summary>
        static void Skip(Vector3 at, float yaw, string look)
        {
            using var track_ = Track("skip"); at.y = Under(at) - 0.01f; var q = Quaternion.Euler(0, yaw, 0); Vector3 P(float x, float y, float z) => at + q * V(x, y, z); var room = P(0, 1, 0);
            void Wall(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { var n = Vector3.Cross(b - a, d - a).normalized; foreach (var e in new[] { -1, 1 }) Net(e < 0 ? "rust" : look, new[,] { { a, d }, { b, c } }, (a + c) / 2 + n * e * 5, (a + c) / 2 + n * e * 5); }
            foreach (var s in new[] { -1, 1 }) { Wall(P(s * 0.8f, 0.15f, -0.9f), P(s * 0.8f, 0.15f, 0.9f), P(s * 0.95f, 1.35f, 1.6f), P(s * 0.95f, 1.35f, -1.6f)); Wall(P(-0.8f, 0.15f, s * 0.9f), P(0.8f, 0.15f, s * 0.9f), P(0.95f, 1.35f, s * 1.6f), P(-0.95f, 1.35f, s * 1.6f)); Beam("rust", P(s * 0.96f, 1.36f, 0), V(0.08f, 0.08f, 3.28f), q); Beam("rust", P(0, 1.36f, s * 1.61f), V(1.98f, 0.08f, 0.08f), q); Beam("rust", P(s * 0.6f, 0.08f, 0), V(0.12f, 0.16f, 1.9f), q, 0); foreach (var z in new[] { -0.6f, 0.6f }) Lathe("iron", P(s * 0.93f, 0.9f, z), q * V(s, 0, 0), Line(0, 0.05f, 0.14f, 0.05f, 0.14f, 0.075f, 0.18f, 0.07f, 0.18f, 0), 10, 0); }
            Ball("coal", P(0, 0.72f, 0), V(1.66f, 0.7f, 2.5f), 18, 10, u => u.y < 0, q, false, 1, u => 0.86f + 0.2f * Mathf.PerlinNoise(u.x * 3 + yaw, u.z * 3)); Put("trashbag", P(-0.3f, 1.0f, -0.6f), yaw + 40); Put("trashbag", P(0.25f, 0.98f, 0.5f), yaw + 170); for (int i = 0; i < 3; i++) Beam("wood old", P(O(-0.4f, 0.4f), 1.15f + i * 0.07f, O(-0.4f, 0.6f)), V(0.12f, 0.03f, O(1.2f, 2f)), q * Quaternion.Euler(O(-24, 24), O(0, 180), O(-20, 20)), 0);
            // Somebody waves. It is only an arm made of foam.
            var a0 = P(0.5f, 1.02f, -0.2f); Tube("fur brown", new[] { a0, a0 + q * V(0.1f, 0.4f, 0.05f), a0 + q * V(0.28f, 0.72f, 0) }, 0.085f, 10, 0.12f); Ball("fur brown", a0 + q * V(0.33f, 0.84f, 0), V(0.24f, 0.26f, 0.16f), 14, 10); for (int i = 0; i < 4; i++) Ball("fur brown", a0 + q * V(0.24f + i * 0.075f, 0.99f - Mathf.Abs(i - 1.4f) * 0.03f, 0), V(0.075f, 0.17f, 0.08f), 9, 7, null, q * Quaternion.Euler(0, 0, 12 - i * 11));
        }
        /// <summary>The bed of a truck. The truck itself is long gone.</summary>
        static void Trailer(Vector3 at, float yaw)
        {
            using var track_ = Track("trailer"); at.y = Under(at); var q = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(2.6f, 0, 1.4f); Vector3 P(float x, float y, float z) => at + q * V(x, y, z); foreach (var s in new[] { -0.45f, 0.45f }) Girder("rust", P(s, 0.92f, -3f), P(s, 0.92f, 3f), 0.22f, 0.1f); for (int i = 0; i < 20; i++) if (i != 6 && i != 13) Beam("wood old", P(O(-0.02f, 0.02f), 1.08f, -2.85f + i * 0.3f), V(2.2f, 0.06f, 0.28f), q); foreach (var s in new[] { -1, 1 }) Beam("rust", P(s * 1.1f, 1.02f, 0), V(0.06f, 0.18f, 6.1f), q);
            foreach (var z in new[] { 1.2f, 2.1f }) { Tube("rust", new[] { P(-0.95f, 0.48f, z), P(0.95f, 0.48f, z) }, 0.06f, 8, 0); foreach (var s in new[] { -1, 1 }) if (!(s > 0 && z > 2)) Tyre(P(s * 0.92f, 0.44f, z), q * Vector3.right, 0.44f, 0.24f, true); } Beam("wood old", P(0.9f, 0.24f, 2.1f), V(0.5f, 0.5f, 0.4f), q); foreach (var s in new[] { -0.45f, 0.45f }) Tube("rust", new[] { P(s, 0.9f, -2.2f), P(s, -0.02f, -2.2f) }, 0.05f, 7, 0); Girder("rust", P(0, 0.9f, -3f), P(0, 0.72f, -4.2f), 0.12f, 0.1f);
            // Three letters of some name, and the space where the others stood.
            foreach (var (l, x, z, tilt) in new[] { ("Letter_S", -0.3f, -1.4f, -80f), ("Letter_O", 0.2f, 0.4f, -84f) }) Put(l, P(x, 1.2f, z), q * Quaternion.Euler(tilt, 20, 0), Vector3.one * 0.62f); Weeds(P(-1.2f, 0, -2), P(-1.2f, 0, 2.6f), 9, 7600 + (int)yaw, 0.3f, 1.4f, 0.05f, true);
        }

        /// <summary>Everything above, and where it stands. All of it is behind the kerbs: neither the car nor anybody on foot gets there.</summary>
        static void Industry()
        {
            Rails(); Wagon(); Dock(); PipeBridge(); Tanks(); worn = new System.Random(77);
            // Where the forest ends and the street begins: an empty lot on both sides.
            Drains(V(0.6f, 0, -199.5f), 12, 4); Reel(V(-1.0f, 0, -206.6f), 0.95f, 0.85f, 62, false); Reel(V(1.2f, 0, -208.8f), 0.7f, 0.6f, 10, true); Trailer(V(0.4f, 0, -215.5f), 8); Heap(V(0.8f, 0, -223.6f), 2.6f, 1.1f, 81); Heap(V(-18.4f, 0, -203.8f), 1.9f, 0.9f, 82); Skip(V(-18.2f, 0, -198.6f), 4, "paint blue"); Drains(V(-18.3f, 0, -211.4f), -6, 3, 0.36f, 1.8f); foreach (var (x, z) in new[] { (-17.6f, -217.2f), (-18.6f, -218.0f), (-17.9f, -218.7f) }) Put(x < -18 ? "Barrel_01" : "barrel_03", V(x, Under(V(x, 0, z)), z), z * 40);
            // In front of the halls.
            Skip(V(0.9f, 0, -152.6f), 90, "paint red"); Reel(V(1.6f, 0, -172.6f), 0.62f, 0.5f, 80, true); for (int i = 0; i < 6; i++) Crate_(V(2.9f + O(-0.05f, 0.05f), i * 0.131f + Under(V(2.9f, 0, -175.2f)) - 0.012f, -175.2f), O(-6, 6)); Crate_(V(1.5f, Under(V(1.5f, 0, -176.8f)) - 0.02f, -176.8f), 47); foreach (var (x, z, n) in new[] { (3.4f, -188.9f, "Barrel_02"), (3.5f, -190f, "Barrel_01"), (2.7f, -189.6f, "barrel_03") }) Put(n, V(x, Under(V(x, 0, z)), z), z * 33);
            Drains(V(-18.6f, 0, -178.8f), 90, 3, 0.36f, 1.8f); for (int i = 0; i < 3; i++) Crate_(V(-20.6f, i * 0.131f + Under(V(-20.6f, 0, -191.4f)) - 0.012f, -191.4f), O(-8, 8)); Heap(V(-19.4f, 0, -152.8f), 1.5f, 0.6f, 83); foreach (var (x, z, n) in new[] { (-20.6f, -98.1f, "Barrel_01"), (-20.5f, -99.1f, "Barrel_02") }) Put(n, V(x, 0, z), z * 21); Skip(V(-18.6f, 0, -89.0f), 92, "paint green");
            // Paint on the walls from three owners ago, soot over dead windows, rust below every gutter.
            var east = V(-1, 0, 0); var west = V(1, 0, 0); var south = V(0, 0, -1); Ghost("Ghost_Mills", V(4.42f, 9.2f, -158.6f), east, 13f, 1.5f, 0.9f); Ghost("Ghost_Orton", V(-21.92f, 10.3f, -172f), west, 17f, 1.7f, 0.85f); Ghost("Ghost_Buttons", V(12.4f, 3.0f, -120.05f), south, 8.6f, 2.6f, 0.85f);
            foreach (var (x, y, z, o, w, h, n) in new[] { (4.45f, 8.6f, -181f, east, 2.4f, 3.4f, "Rust0"), (4.45f, 8.8f, -155.4f, east, 2.2f, 3.2f, "Rust0"), (4.45f, 7.2f, -170.6f, east, 3.4f, 1.8f, "Soot0"), (2.35f, 5.6f, -88.4f, east, 1.8f, 3f, "Rust0"), (2.35f, 6.0f, -104.6f, east, 3.6f, 1.7f, "Soot0"), (-21.95f, 9.2f, -188f, west, 2.6f, 4f, "Rust0"), (-21.95f, 9.4f, -160.4f, west, 2.4f, 3.8f, "Leak1"), (-20.55f, 6.2f, -79.6f, west, 2.2f, 3f, "Rust0"), (-20.55f, 5.9f, -52.2f, west, 3.4f, 1.7f, "Soot0"), (-21.45f, 4.4f, -112.8f, west, 1.8f, 3.2f, "Rust0"), (2.95f, 5.4f, -76.2f, east, 1.7f, 4.2f, "Rust0") }) Stain(n, V(x, y, z), o, w, h, 0.85f);
            Vines(V(4.5f, 0, -151.6f), east, 2.6f, 6.4f, 46, 7701); Vines(V(-22f, 0, -192.4f), west, 3f, 7f, 50, 7702); Vines(V(-20.6f, 0, -83f), west, 2.2f, 5.4f, 38, 7703); Vines(V(2.4f, 0, -87f), east, 2f, 4.8f, 32, 7704);
            Missing(V(4.45f, 9.4f, -190.6f), east, 1.8f, 1.2f, 14, 7705); Missing(V(-20.572f, 6.9f, -49.4f), west, 1.6f, 1f, 11, 7706); Bricks(V(3.6f, Under(V(3.6f, 0, -190.8f)) + 0.01f, -191.3f), 0.7f, 0.25f, 26, 7707);
            // Wires from hall to hall, and a lamp on them that nobody switched on again.
            foreach (var (z, y0, y1, lamp) in new[] { (-101.6f, 6.4f, 5.6f, true), (-74.6f, 6.6f, 7.2f, false), (-180.4f, 8.4f, 9.2f, true) }) using (Track("street wire")) { var a = V(z < -150 ? -21.9f : -20.6f, y1, z); var b = V(z < -150 ? 4.47f : 2.4f, y0 + 0.6f, z + 1.2f); Vector3 At_(float f) => Vector3.Lerp(a, b, f) + Vector3.down * 0.75f * 4 * f * (1 - f); Tube("cable", Enumerable.Range(0, 13).Select(i => At_(i / 12f)).ToArray(), 0.012f, 4, 0, 0); if (!lamp) continue; var c = At_(0.46f); Tube("cable", new[] { c, c + Vector3.down * 0.34f }, 0.012f, 4, 0, 0); Lathe("old enamel", c + Vector3.down * 0.3f, Vector3.down, Line(0, 0.05f, 0.12f, 0.07f, 0.17f, 0.25f, 0.22f, 0.29f, 0.225f, 0.27f, 0.15f, 0.07f), 18); }
        }
    }
}
