using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The front of the factory and the yard before it: where the family parked, where the trucks were loaded, and where the first shift left its bicycles. The way to the staff door stays free and is the only one that was ever painted.</summary>
    public static partial class Outside
    {
        const float brick = -21.15f; static readonly Vector3 yard = new Vector3(-9, 2, -29); const float wallWest = -23.85f, wallEast = 5.85f, wallSouth = -35.85f;

        static void Yard()
        {
            worn = new System.Random(81); FactoryFront(); StaffDoor(); Parked(); OldTruck(V(3.42f, 0, -29.3f), 187); Bicycles(); Loading(); YardWalls();
        }

        // ---------- the front ----------

        static void FactoryFront()
        {
            using var track_ = Track("factory front"); var o = V(0, 0, -1); var rnd = new System.Random(82); Vector3 W(float x, float y, float z = 0) => V(x, y, brick + z);
            // Downstairs: windows with bars, two of them nailed shut.
            foreach (var (x, w, state) in new[] { (-18.35f, 1.7f, 0), (-15.1f, 1.5f, 1), (-1.05f, 1.7f, 0), (2.25f, 1.7f, 1), (4.75f, 1.2f, 0) }) { Window(W(x, 2.35f, -0.01f), o, w, 1.5f, state, yard, rnd); for (float d = -w / 2 + 0.14f; d < w / 2; d += 0.24f) if (O(0, 1) > 0.08f) Tube("rust", new[] { W(x + d, 1.62f, -0.13f), W(x + d, 3.08f, -0.13f) }, 0.011f, 5, 0, 0); foreach (var y in new[] { 1.72f, 2.98f }) Beam("rust", W(x, y, -0.13f), V(w + 0.06f, 0.035f, 0.014f), null, 0); }
            Planks(W(2.25f, 2.35f, -0.16f), o, 1.8f, 1.4f, 4, 821, "wood old"); Planks(W(-15.1f, 2.4f, -0.16f), o, 1.6f, 1.3f, 3, 822, "wood old");
            // Rain comes down here, the air of the machines went out there, and a ladder ends too high.
            foreach (var x in new[] { -16.02f, -4.78f, 5.72f }) Spout(W(x, 0), o, 10.5f); Fire(W(-12.75f, 0, -0.14f), o, 2.75f, 10.7f); Fan(W(-3.55f, 3.62f), o, yard); Louver(W(-13.75f, 3.72f), o, 1.0f, 0.62f, yard); Louver(W(0.62f, 3.78f), o, 1.2f, 0.55f, yard);
            // Cables to the lamps, a box that hums no more.
            Put("utility_box_02", W(-5.75f, 0.85f, -0.02f), 180); Tube("cable", new[] { W(-5.75f, 1.9f, -0.05f), W(-5.75f, 4.05f, -0.05f), W(-0.2f, 4.12f, -0.05f), W(-0.2f, 7.35f, -0.05f), W(2.6f, 7.4f, -0.08f) }, 0.016f, 5, 0.05f, 0); Tube("cable", new[] { W(-5.75f, 4.05f, -0.05f), W(-20.1f, 4.0f, -0.05f), W(-20.1f, 3.4f, -0.05f) }, 0.014f, 5, 0.05f, 0);
            Put("garden_hose_wall_mounted_01", W(-0.05f, 1.25f, -0.02f), 180, 1, true, At.Back);
            // The name. One of its two lamps still tries.
            Goose(W(3.1f, 10.18f, -0.1f), o, 11, 0.5f, 1.15f, false, 9); Goose(W(9.3f, 10.18f, -0.1f), o, 0, 0, 1.15f);
            // What sixty winters do to a wall: bricks that fell out, water below every sill, plants that found the corner.
            foreach (var (x, y, w, h, seed) in new[] { (-22.9f, 3.6f, 1.6f, 0.9f, 1), (-17.2f, 0.7f, 2.2f, 0.7f, 2), (-3.2f, 1.2f, 1.6f, 0.9f, 3), (3.6f, 0.6f, 2f, 0.6f, 4), (-14.4f, 7.1f, 2.4f, 0.6f, 5) }) Missing(W(x, y), o, w, h, 14, 830 + seed);
            foreach (var (n, x, y, w, h) in new[] { ("Leak0", -18.4f, 3.9f, 2.6f, 2.4f), ("Leak1", -10.8f, 3.9f, 2.4f, 2.6f), ("Leak2", -3.4f, 3.6f, 2.6f, 3.0f), ("Leak1", 3.9f, 3.7f, 2.8f, 2.8f), ("Leak0", -22.2f, 7.2f, 2.2f, 2.8f), ("Leak2", 0.6f, 6.4f, 2.4f, 2.4f), ("Leak0", 8.2f, 8.4f, 3.4f, 2.6f), ("Leak1", 3.4f, 8.7f, 2.2f, 2.2f), ("Rust0", -13.0f, 1.9f, 1.2f, 2.0f) }) Stain(n, W(x, y), o, w, h, 0.75f);
            Vines(W(5.3f, 0, -0.02f), o, 3.2f, 8.4f, 120, 841, 1.7f); Vines(W(-23.6f, 0, -0.02f), o, 1.6f, 6.4f, 60, 842, 1.7f); Weeds(W(-19.6f, 0, -0.12f), W(-11.6f, 0, -0.12f), 20, 843, 0.16f, 1.0f); Weeds(W(-6.2f, 0, -0.12f), W(5.8f, 0, -0.12f), 34, 844, 0.2f, 1.2f);
        }

        /// <summary>A small roof, a sign, and the place where the last smoker sat. The red lamp above the door was there before.</summary>
        static void StaffDoor()
        {
            using var track_ = Track("staff door"); var o = V(0, 0, -1); const float x = -21f; Beam("rust", V(x, 3.12f, brick - 0.55f), V(2.3f, 0.045f, 1.2f), Quaternion.Euler(-11, 0, 0), 1, yard); foreach (var s in new[] { -1f, 1f }) { Tube("iron", new[] { V(x + s * 1.02f, 2.55f, brick), V(x + s * 1.02f, 2.95f, brick - 0.98f) }, 0.02f, 6, 0, 0); Tube("iron", new[] { V(x + s * 1.02f, 3.2f, brick), V(x + s * 1.02f, 3.0f, brick - 1.08f) }, 0.016f, 6, 0, 0); }
            Firm("Staff_Sign", V(x, 3.62f, brick), o, 2.1f, 0.525f, yard); Beam("iron", V(x, 0.012f, brick - 0.62f), V(1.05f, 0.022f, 0.6f), null, 0); for (float d = -0.46f; d < 0.5f; d += 0.092f) Beam("rust", V(x + d, 0.03f, brick - 0.62f), V(0.014f, 0.02f, 0.56f), null, 0);
            Set("metal_stool_03", -22.75f, -21.75f, 40, 0.001f); Put("oil_tin", V(-23.25f, 0, -21.6f), 70); for (int i = 0; i < 9; i++) Tube("bone", new[] { V(-23.1f + O(-0.3f, 0.5f), 0.006f, -21.8f + O(-0.4f, 0.2f)), V(-23.1f + O(-0.3f, 0.5f), 0.006f, -21.8f + O(-0.4f, 0.2f)) }.Select((p, k) => k == 0 ? p : p).Take(1).SelectMany(p => new[] { p, p + Quaternion.Euler(0, O(0, 360), 0) * V(0.032f, 0, 0) }).ToArray(), 0.004f, 5, 0, 0);
            // The only painted way: from the cars to the door.
            void Line(Vector3 a, Vector3 b) { float len = (b - a).magnitude; int n = Mathf.Max(1, Mathf.CeilToInt(len / 3f)); for (int i = 0; i < n; i++) Decal("Line0", Vector3.Lerp(a, b, (i + 0.5f) / n) + Vector3.up * 0.2f, Vector3.down, 0.12f, len / n, Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg + i % 2 * 180, 0.95f); }
            Line(V(-13.2f, 0, -24.9f), V(-20.3f, 0, -24.9f)); Line(V(-13.2f, 0, -26.2f), V(-21.7f, 0, -26.2f)); Line(V(-20.3f, 0, -24.9f), V(-20.3f, 0, -22.4f)); Line(V(-21.7f, 0, -26.2f), V(-21.7f, 0, -22.4f)); Decal("Ghost_Staff", V(-21f, 0.2f, -24.0f), Vector3.down, 1.05f, 1.05f, 0, 0.9f);
        }

        // ---------- the yard ----------

        /// <summary>Three places by the wall for three people. Somebody painted over the last name.</summary>
        static void Parked()
        {
            using var track_ = Track("parking"); var north = V(0, 0, 1); for (int i = 0; i <= 3; i++) for (int k = 0; k < 2; k++) Decal("Line0", V(-23.3f + i * 2.9f, 0.2f, -34.75f + k * 2.3f), Vector3.down, 0.11f, 2.3f, k * 180, 0.9f);
            int n = 0; foreach (var name in new[] { "Plate_Hollow", "Plate_Son", "Plate_Sons" }) { float x = -21.85f + n * 2.9f; var c = V(x, 1.72f + O(-0.02f, 0.02f), wallSouth + 0.005f); var q = Quaternion.Euler(0, 0, n == 1 ? -5 : O(-1, 1)); Beam("iron", c + V(0, 0, 0.012f), V(0.78f, 0.31f, 0.02f), q, 0, yard); Face(Mat(name), c + V(0, 0, 0.024f), q * V(-0.75f, 0, 0), q * V(0, 0.281f, 0), yard, 0, true); Beam("wall slab", V(x, 0.07f, -35.1f), V(1.7f, 0.15f, 0.17f), Quaternion.Euler(0, O(-4, 4), 0), 1); n++; }
            Spot("Oil0", V(-21.9f, 0, -33.6f), 1.3f, 1.3f, 40, 0.85f); Spot("Oil1", V(-18.9f, 0, -33.8f), 1.5f, 1.2f, 110, 0.9f); Spot("Oil0", V(-16.1f, 0, -33.4f), 0.9f, 0.9f, 200, 0.8f); Spot("Oil1", V(3.2f, 0, -28.6f), 2.1f, 1.8f, 30, 0.9f);
            foreach (var (x, z, w, a) in new[] { (-22.9f, -35.0f, 1.9f, 20f), (-13.9f, -35.2f, 1.6f, 130f), (5.2f, -34.9f, 2.2f, 250f), (5.0f, -22.3f, 1.8f, 80f), (-12.0f, -22.0f, 1.3f, 190f), (0.4f, -34.9f, 1.8f, 300f) }) Spot("Leaves0", V(x, 0, z), w, w, a, 0.95f);
            // Water goes down here, slowly.
            foreach (var (x, z, yaw) in new[] { (-14.2f, -29.6f, 8f), (-1.6f, -26.6f, 0f) }) { var q = Quaternion.Euler(0, yaw, 0); Beam("black", V(x, 0.004f, z), V(0.56f, 0.006f, 0.56f), q, 0); foreach (var s in new[] { -0.3f, 0.3f }) { Beam("rust", V(x, 0.008f, z) + q * V(s, 0, 0), V(0.05f, 0.018f, 0.65f), q, 0); Beam("rust", V(x, 0.008f, z) + q * V(0, 0, s), V(0.65f, 0.018f, 0.05f), q, 0); } for (int i = 0; i < 6; i++) Beam("rust", V(x, 0.008f, z) + q * V(-0.21f + i * 0.084f, 0, 0), V(0.03f, 0.016f, 0.56f), q, 0); }
            // The wall opposite of the bays: what hangs there if it burns.
            { var west = V(1, 0, 0); var c = V(wallWest + 0.005f, 1.55f, -24.4f); Beam("paint red", c + V(0.03f, 0.42f, 0), V(0.03f, 0.42f, 0.84f), null, 0, yard); Face(Mat("Yard_Fire"), c + V(0.047f, 0.42f, 0), V(0, 0, 0.8f), V(0, 0.4f, 0), yard, 0, true); Tube("iron", new[] { c + V(0.03f, 0, -0.62f), c + V(0.2f, 0, -0.62f), c + V(0.2f, 0, 0.62f), c + V(0.03f, 0, 0.62f) }, 0.014f, 6, 0.03f, 0); for (int i = 0; i < 3; i++) if (i != 1) { var b = c + V(0.21f, -0.08f, -0.4f + i * 0.4f); Lathe("paint red", b, Vector3.down, Line(0.0f, 0.148f, 0.0f, 0.155f, 0.27f, 0.105f, 0.275f, 0), 16); Lathe("coal", b, Vector3.up, Line(-0.06f, 0.137f, -0.05f, 0), 14, 0); Tube("iron", new[] { b + V(0, 0, -0.15f), b + V(0, 0.09f, -0.06f), b + V(0, 0.09f, 0.06f), b + V(0, 0, 0.15f) }, 0.006f, 5, 0.03f, 0); } Set("metal_trash_can", -23.4f, -25.6f, 60, 0.001f); }
        }

        /// <summary>It was loaded for a Friday. The boxes are still in it.</summary>
        static void OldTruck(Vector3 at, float yaw)
        {
            using var track_ = Track("old truck"); var q = Quaternion.Euler(0, yaw, 0); Put("OldTruck", at + V(0, -0.02f, 0), q * Quaternion.Euler(0, 0, 1.6f), Vector3.one, true, At.Origin); Block("Old truck", at + q * V(0, 1.2f, -0.05f), V(2.12f, 2.5f, 4.85f), q);
            Weeds(at + q * V(-1.12f, 0, -2.3f), at + q * V(-1.12f, 0, 2.2f), 26, 851, 0.22f, 1.35f); Weeds(at + q * V(1.12f, 0, -2.3f), at + q * V(1.12f, 0, 2.2f), 24, 852, 0.22f, 1.3f); Weeds(at + q * V(-0.8f, 0, 2.55f), at + q * V(0.8f, 0, 2.55f), 12, 853, 0.15f, 1.1f); Climb(at + q * V(-1.07f, 0.1f, -1.9f), Vector3.up, 0.05f, 2.2f, 26, 854); Climb(at + q * V(-1.07f, 0.1f, -1.2f), q * V(0, 0.75f, 0.6f).normalized, 0.05f, 1.6f, 18, 855); Spot("Leaves0", at + q * V(0, 0, 2.9f), 2.4f, 1.6f, 15, 0.95f);
        }

        // ---------- bicycles ----------

        static void Bicycles()
        {
            using var track_ = Track("bicycles"); worn = new System.Random(86); const float x = -23.35f; Tube("rust", new[] { V(x + 0.25f, 0.03f, -30.9f), V(x + 0.25f, 0.03f, -27.3f) }, 0.024f, 6, 0); Tube("rust", new[] { V(x - 0.25f, 0.03f, -30.9f), V(x - 0.25f, 0.03f, -27.3f) }, 0.024f, 6, 0); for (int i = 0; i < 7; i++) { float z = -30.7f + i * 0.54f; if (i == 5) continue; foreach (var d in new[] { -0.045f, 0.045f }) Tube("rust", new[] { V(x + 0.25f, 0.03f, z + d), V(x + 0.18f, 0.5f, z + d), V(x - 0.18f, 0.5f, z + d), V(x - 0.25f, 0.03f, z + d) }, 0.012f, 5, 0.12f, 0); }
            Bicycle(V(x + 0.62f, 0, -30.70f), 268, 7, "paint green", true, true); Bicycle(V(x + 0.64f, 0, -29.62f), 271, -9, "rust", true, false); Bicycle(V(x + 0.60f, 0, -28.54f), 266, 6, "paint red", false, true); Block("Bicycles", V(x + 0.55f, 0.55f, -29.6f), V(1.75f, 1.1f, 2.7f));
            Weeds(V(x + 0.9f, 0, -31f), V(x + 0.9f, 0, -27.4f), 22, 861, 0.4f, 1.3f); Vines(V(wallWest + 0.01f, 0, -30.2f), V(1, 0, 0), 2.4f, 3.6f, 46, 862);
        }
        /// <summary>A bicycle of the first shift: at is under the pedals, it looks along yaw and leans.</summary>
        static void Bicycle(Vector3 at, float yaw, float lean, string look, bool front, bool basket)
        {
            var q = Quaternion.Euler(0, yaw, lean); Vector3 P(float x, float y, float z) => at + q * V(x, y, z); void Rod(string l, float r, params Vector3[] p) => Tube(l, p, r, 6, 0.04f, 0);
            void Wheel(float z) { var ring = Enumerable.Range(0, 21).Select(i => { float a = i * Mathf.PI * 2 / 20; return P(0, 0.335f + Mathf.Sin(a) * 0.32f, z + Mathf.Cos(a) * 0.32f); }).ToArray(); Tube("rubber", ring, 0.017f, 6, 0); Lathe("rust", P(-0.035f, 0.335f, z), q * Vector3.right, Line(0, 0, 0, 0.022f, 0.07f, 0.022f, 0.07f, 0), 8, 0); for (int i = 0; i < 12; i++) { float a = i * Mathf.PI * 2 / 12 + 0.1f; Tube("rust", new[] { P(i % 2 * 0.05f - 0.025f, 0.335f, z), P(0, 0.335f + Mathf.Sin(a) * 0.31f, z + Mathf.Cos(a) * 0.31f) }, 0.0022f, 3, 0, 0); } }
            Wheel(-0.52f); if (front) Wheel(0.55f); var head = P(0, 0.86f, 0.36f); var neck = P(0, 0.72f, 0.41f); var crank = P(0, 0.29f, 0); var seat = P(0, 0.80f, -0.17f); Rod(look, 0.016f, seat, P(0, 0.84f, 0.35f)); Rod(look, 0.018f, neck, crank); Rod(look, 0.016f, crank, P(0, 0.93f, -0.21f)); foreach (var s in new[] { -0.05f, 0.05f }) { Rod(look, 0.009f, P(s, 0.335f, -0.52f), P(s * 0.4f, 0.29f, -0.05f)); Rod(look, 0.008f, P(s, 0.335f, -0.52f), P(s * 0.3f, 0.78f, -0.17f)); Rod(look, 0.011f, P(s * 0.6f, 0.72f, 0.41f), P(s, 0.335f, 0.55f)); }
            Rod(look, 0.02f, neck, head); Rod("rust", 0.012f, head, P(0, 1.0f, 0.32f)); Rod("rust", 0.011f, P(-0.27f, 0.98f, 0.12f), P(-0.24f, 1.02f, 0.27f), P(0, 1.01f, 0.32f), P(0.24f, 1.02f, 0.27f), P(0.27f, 0.98f, 0.12f)); foreach (var s in new[] { -1, 1 }) Rod("rubber", 0.016f, P(s * 0.27f, 0.98f, 0.12f), P(s * 0.275f, 0.968f, 0.03f));
            Ball("leather", P(0, 0.965f, -0.24f), V(0.17f, 0.09f, 0.27f), 12, 8, u => u.y > -0.35f, q, false, 0, u => u.z > 0 ? 1 - 0.35f * u.z : 1); Lathe("rust", P(0.045f, 0.29f, 0), q * Vector3.right, Line(0, 0, 0, 0.09f, 0.006f, 0.09f, 0.006f, 0), 16, 0); Rod("rust", 0.009f, P(0.06f, 0.29f, 0), P(0.07f, 0.15f, 0.09f)); Beam("rubber", P(0.12f, 0.15f, 0.09f), V(0.09f, 0.022f, 0.07f), q, 0); Rod("rust", 0.009f, P(-0.05f, 0.29f, 0), P(-0.06f, 0.43f, -0.09f)); Beam("rubber", P(-0.11f, 0.43f, -0.09f), V(0.09f, 0.022f, 0.07f), q, 0);
            var guard = Enumerable.Range(0, 8).Select(i => { float a = Mathf.Lerp(20, 170, i / 7f) * Mathf.Deg2Rad; return P(0, 0.335f + Mathf.Sin(a) * 0.365f, -0.52f - Mathf.Cos(a) * -0.365f); }).ToArray(); for (int i = 0; i < 7; i++) Beam(look, (guard[i] + guard[i + 1]) / 2, V(0.055f, 0.004f, (guard[i + 1] - guard[i]).magnitude + 0.006f), Quaternion.LookRotation(guard[i + 1] - guard[i], q * Vector3.right) * Quaternion.Euler(0, 0, 90), 0);
            if (basket) { Beam("hessian dark", P(0, 0.78f, 0.55f), V(0.34f, 0.02f, 0.24f), q, 0); foreach (var s in new[] { -1, 1 }) { Beam("hessian dark", P(s * 0.17f, 0.89f, 0.55f), V(0.014f, 0.22f, 0.24f), q, 0); Beam("hessian dark", P(0, 0.89f, 0.55f + s * 0.12f), V(0.34f, 0.22f, 0.014f), q, 0); } }
        }

        // ---------- what waited to be loaded ----------

        static void Loading()
        {
            using var track_ = Track("loading"); worn = new System.Random(87); Decal("Ghost_Load", V(-9, 0.2f, -24.4f), Vector3.down, 3.7f, 1.85f, 0, 0.6f);
            // A drain along the gate for goods, and a beam above it to lift what no arm lifts.
            Beam("black", V(-9, 0.004f, -21.95f), V(4.2f, 0.006f, 0.2f), null, 0); foreach (var s in new[] { -0.11f, 0.11f }) Beam("rust", V(-9, 0.008f, -21.95f + s), V(4.26f, 0.018f, 0.035f), null, 0); for (float x = -11.05f; x < -6.9f; x += 0.13f) Beam("rust", V(x, 0.007f, -21.95f), V(0.03f, 0.015f, 0.2f), null, 0);
            Girder("rust", V(-9, 4.08f, brick + 0.1f), V(-9, 4.08f, brick - 1.75f), 0.2f, 0.12f); Tube("rust", new[] { V(-9, 5.3f, brick - 0.13f), V(-9, 4.2f, brick - 1.6f) }, 0.022f, 6, 0, 0); Beam("iron", V(-9, 3.95f, brick - 1.35f), V(0.2f, 0.14f, 0.3f), null, 0); for (int i = 0; i < 9; i++) Lathe("rust", V(-9, 3.84f - i * 0.075f, brick - 1.35f), i % 2 == 0 ? Vector3.right : Vector3.forward, Line(-0.012f, 0.03f, 0.012f, 0.03f), 8, 0); Tube("iron", new[] { V(-9, 3.2f, brick - 1.35f), V(-9, 3.1f, brick - 1.35f), V(-8.91f, 3.03f, brick - 1.35f), V(-9, 2.95f, brick - 1.35f), V(-9.07f, 3.03f, brick - 1.35f) }, 0.018f, 7, 0.04f, 0);
            foreach (var x in new[] { -11.55f, -6.45f }) Lathe("wall slab", V(x, 0, brick - 0.16f), Vector3.up, Line(0, 0.2f, 0.34f, 0.17f, 0.5f, 0.1f, 0.55f, 0), 12);
            // Pallets, and three carts with costumes nobody came for.
            for (int i = 0; i < 6; i++) Crate_(V(0.9f + O(-0.05f, 0.05f), i * 0.131f, -22.2f + O(-0.04f, 0.04f)), 4 + O(-5, 5)); Block("Pallets", V(0.9f, 0.4f, -22.2f), V(1.15f, 0.8f, 1.05f)); { var q = Quaternion.Euler(72, 176, 0); var c = V(2.25f, 0.53f, -21.55f); for (int i = 0; i < 5; i++) Beam("board", c + q * V(-0.5f + i * 0.25f, 0.05f, 0), V(0.12f, 0.022f, 0.95f), q); foreach (var k in new[] { -0.42f, 0, 0.42f }) Beam("board", c + q * V(0, -0.01f, k), V(1.12f, 0.1f, 0.08f), q, 0); }
            Set("wooden_military_crate", 3.55f, -22.0f, 2, 0.001f); CostumeCart(V(-1.55f, 0, -23.55f), 74, "hessian", 1); CostumeCart(V(1.55f, 0, -24.0f), 101, "cloth gray", 2); CostumeCart(V(4.35f, 0, -23.7f), 20, "hessian dark", 3);
        }
        /// <summary>A basket of canvas in a frame on small wheels, the kind a laundry has. Full to the rim.</summary>
        static void CostumeCart(Vector3 at, float yaw, string cloth, int seed)
        {
            var q = Quaternion.Euler(0, yaw, 0); var rnd = new System.Random(880 + seed); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); Vector3 P(float x, float y, float z) => at + q * V(x, y, z); const float w = 0.36f, l = 0.56f;
            foreach (var x in new[] { -w, w }) { Tube("rust", new[] { P(x, 0.17f, -l), P(x, 0.17f, l) }, 0.014f, 5, 0, 0); Tube("rust", new[] { P(x, 0.92f, -l), P(x, 0.92f, l) }, 0.016f, 6, 0); foreach (var z in new[] { -l, l }) { Tube("rust", new[] { P(x, 0.17f, z), P(x, 0.92f, z) }, 0.014f, 5, 0); Lathe("rubber", P(x - 0.018f, 0.075f, z), q * Quaternion.Euler(0, R(-60, 60), 0) * Vector3.right, Line(0, 0, 0, 0.066f, 0.012f, 0.075f, 0.026f, 0.075f, 0.036f, 0.066f, 0.036f, 0), 12, 0); Beam("iron", P(x, 0.135f, z), V(0.03f, 0.07f, 0.05f), q, 0); } } foreach (var z in new[] { -l, l }) { Tube("rust", new[] { P(-w, 0.17f, z), P(w, 0.17f, z) }, 0.014f, 5, 0, 0); Tube("rust", new[] { P(-w, 0.92f, z), P(w, 0.92f, z) }, 0.016f, 6, 0); }
            // The bag hangs from the frame and bulges.
            Ball(cloth, P(0, 0.55f, 0), V(w * 1.97f, 0.76f, l * 1.98f), 26, 14, u => u.y > 0.9f, q, false, 1, u => Mathf.Pow(Mathf.Pow(Mathf.Abs(u.x), 5) + Mathf.Pow(Mathf.Abs(u.y), 5) + Mathf.Pow(Mathf.Abs(u.z), 5), -0.2f) * (0.97f + 0.02f * Mathf.Sin(u.x * 9 + seed) * Mathf.Cos(u.z * 11) - 0.05f * Mathf.Max(0, -u.y)));
            for (int k = 0; k < 7; k++) { var p = P(R(-0.2f, 0.2f), 0.86f + R(-0.03f, 0.07f), R(-0.4f, 0.4f)); Ball(new[] { "fur brown", "cloth red", "fur gray", "felt white", "cloth blue", "fur black", "hessian" }[(k + seed) % 7], p, V(R(0.3f, 0.5f), R(0.2f, 0.32f), R(0.34f, 0.55f)), 14, 9, null, q * Quaternion.Euler(0, R(0, 90), 0), false, 0, u => 1 + 0.12f * Mathf.Sin(u.x * 7 + k) * Mathf.Cos(u.z * 6)); }
            // One sleeve hangs over the rim.
            string fur = new[] { "fur brown", "fur gray", "felt white" }[seed % 3]; var side = q * V(seed % 2 == 0 ? 1 : -1, 0, 0); var rim = P(seed % 2 == 0 ? w : -w, 0.98f, R(-0.3f, 0.3f)); Tube(fur, new[] { rim - side * 0.2f + V(0, 0.02f, 0), rim + V(0, 0.03f, 0), rim + side * 0.09f - V(0, 0.12f, 0), rim + side * 0.1f - V(0, 0.42f, 0) }, 0.055f, 9, 0.12f, 0); Ball(fur, rim + side * 0.1f - V(0, 0.48f, 0), V(0.15f, 0.2f, 0.12f), 11, 8, null, q, false, 0); Block("Costume cart", P(0, 0.52f, 0), V(0.8f, 1.05f, 1.2f), q);
        }

        /// <summary>The walls around the yard, from the inside.</summary>
        static void YardWalls()
        {
            using var track_ = Track("yard walls"); Vector3 west = V(1, 0, 0), east = V(-1, 0, 0), north = V(0, 0, 1);
            Missing(V(wallWest, 2.6f, -33.2f), west, 1.8f, 1.0f, 15, 891); Missing(V(wallWest, 0.6f, -26.4f), west, 2.0f, 0.7f, 12, 892); Missing(V(wallEast, 2.8f, -25.2f), east, 2.0f, 0.9f, 15, 893); Missing(V(wallEast, 0.7f, -32.4f), east, 1.6f, 0.8f, 11, 894); Missing(V(-14.6f, 2.9f, wallSouth), north, 1.4f, 0.8f, 10, 895); Missing(V(1.4f, 1.0f, wallSouth), north, 1.8f, 0.9f, 13, 896);
            foreach (var (n, p, o, w, h) in new[] { ("Leak0", V(wallWest, 2.9f, -27.4f), west, 2.6f, 2.4f), ("Leak2", V(wallWest, 2.9f, -22.6f), west, 1.8f, 2.4f), ("Leak1", V(wallEast, 3f, -23.2f), east, 2.4f, 2.4f), ("Leak2", V(wallEast, 2.9f, -29f), east, 2.8f, 2.4f), ("Leak0", V(-19.6f, 2.9f, wallSouth), north, 2.8f, 2.4f), ("Leak1", V(3f, 2.9f, wallSouth), north, 2.6f, 2.4f) }) Stain(n, p, o, w, h, 0.7f);
            Vines(V(wallEast - 0.01f, 0, -33.6f), east, 3.2f, 3.8f, 70, 897); Vines(V(4.4f, 0, wallSouth + 0.01f), north, 2.6f, 3.6f, 50, 898); Vines(V(wallEast - 0.01f, 0, -26.8f), east, 1.8f, 3.4f, 30, 899);
            Weeds(V(-23.72f, 0, -35.6f), V(-23.72f, 0, -21.6f), 34, 881, 0.16f, 1.1f); Weeds(V(5.72f, 0, -35.6f), V(5.72f, 0, -21.6f), 40, 882, 0.2f, 1.3f); Weeds(V(-23.6f, 0, -35.72f), V(-13.8f, 0, -35.72f), 26, 883, 0.14f, 1.0f); Weeds(V(-1f, 0, -35.72f), V(5.7f, 0, -35.72f), 26, 884, 0.2f, 1.3f);
            // What the first shift read every morning.
            Ghost("Ghost_Smile", V(wallWest + 0.01f, 2.75f, -29.4f), west, 7.6f, 1.9f, 0.8f);
            // Cracks in the yard, and what comes out of them.
            foreach (var (a, b, n, k) in new[] { (V(-23, 0, -31.4f), V(-15, 0, -30.8f), 10, 885), (V(-2.6f, 0, -31.8f), V(1.2f, 0, -27f), 14, 886), (V(-13.4f, 0, -34.6f), V(-12.9f, 0, -27.4f), 7, 887) }) Weeds(a, b, n, k, 0.1f, 0.75f);
        }
    }
}
