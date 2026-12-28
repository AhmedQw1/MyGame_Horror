using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The way in: an old gatehouse of brick and stone. On the left they sold tickets for the Sunday show, on the right sat a guard. X counts from the middle of the way, z from the line of the yard wall, minus is the street.</summary>
    public static partial class Outside
    {
        static Vector3 G(float x, float y, float z) => V(x - 9, y, z - 36);
        const float tower = 3.6f, towerWide = 2f, towerFront = -1.1f, towerBack = 0.6f, brickTop = 6.7f, leaf = 2.5f;
        static readonly Vector3 south = Vector3.back, north = Vector3.forward;

        static void Gatehouse()
        {
            void B(string look, float x, float y, float z, float w, float h, float d, Quaternion? t = null, int shadow = 1) => Beam(look, G(x, y, z), V(w, h, d), t, shadow); float mid = (towerFront + towerBack) / 2, tall = brickTop - 0.8f, half = 0.8f + tall / 2;
            foreach (var s in new[] { -1, 1 })
            {
                float x = s * tower; using (Track("tower")) {
                // The foot, the corners and the crown are stone, the rest is brick.
                B("wall stone", x, 0.38f, mid, 2.2f, 0.84f, 1.95f); B("wall stone", x, 0.85f, mid, 2.09f, 0.1f, 1.8f);
                for (int i = 0; i < 14; i++) foreach (var e in new[] { -1, 1 }) foreach (var f in new[] { -1, 1 }) { bool odd = (i + (f > 0 ? 1 : 0)) % 2 == 0; float w = odd ? 0.4f : 0.26f, d = odd ? 0.26f : 0.4f, z = f < 0 ? towerFront - 0.04f + d / 2 : towerBack + 0.04f - d / 2; if (f > 0 && s < 0 && i % 5 == 3) continue; B("wall stone", x + e * (towerWide / 2 + 0.04f - w / 2), 1.1f + i * 0.41f, z, w, 0.395f, d); }
                B("wall stone", x, 6.78f, mid, 2.35f, 0.2f, 2.05f); B("wall gate brick", x, 7.08f, mid, 1.95f, 0.42f, 1.65f); for (int i = 0; i < 5; i++) foreach (var f in new[] { -1, 1 }) { if (s > 0 && f < 0 && i > 2 || s < 0 && f > 0 && i == 1) continue; B("wall stone", x - 0.79f + i * 0.395f, 7.38f, mid + f * 0.68f, 0.37f, 0.2f, 0.34f, Quaternion.Euler(0, (i * 7 + s * 3) % 5 - 2, s > 0 && i == 2 ? 4 : 0)); }
                }
                // The window upstairs. The one on the right is boarded up.
                var front = (x: 0f, y: 5.35f - half, w: 0.72f, h: 1.15f, deep: 0.16f); var low = s < 0 ? (x: 0f, y: 1.755f - half, w: 1f, h: 0.95f, deep: 0.45f) : (x: 0f, y: 1.825f - half, w: 1f, h: 1.15f, deep: 0.25f); var drive = (x: s * -0.0f + 0f, y: 1.85f - half, w: 0.7f, h: 0.8f, deep: 0.25f);
                Punch("wall gate brick", G(x, half, towerFront), south, towerWide, tall, front, low); Punch("wall gate brick", G(x, half, towerBack), north, towerWide, tall); Punch("wall gate brick", G(x + s, half, mid), V(s, 0, 0), towerBack - towerFront, tall); if (s < 0) Punch("wall gate brick", G(x + 1, half, mid), V(1, 0, 0), towerBack - towerFront, tall); else Punch("wall gate brick", G(x - 1, half, mid), V(-1, 0, 0), towerBack - towerFront, tall, drive);
                using (Track("tower window")) { Face(Mat(s < 0 ? "night glass" : "black"), G(x, 5.35f, towerFront + 0.155f), V(0.72f, 0, 0), V(0, 1.15f, 0), G(x, 5, -3), 0); foreach (var e in new[] { -1, 1 }) B("wood", x + e * 0.33f, 5.35f, towerFront + 0.11f, 0.06f, 1.15f, 0.07f, null, 0); foreach (var y in new[] { 4.805f, 5.35f, 5.895f }) B("wood", x, y, towerFront + 0.11f, 0.7f, 0.055f, 0.06f, null, 0); B("wood", x, 5.35f, towerFront + 0.11f, 0.045f, 1.12f, 0.05f, null, 0); B("wall stone", x, 4.72f, towerFront - 0.02f, 1.02f, 0.13f, 0.26f); B("wall stone", x, 6.03f, towerFront + 0.03f, 1.06f, 0.21f, 0.16f); }
                if (s > 0) Planks(G(x, 5.35f, towerFront), south, 0.78f, 1.1f, 4, 9, "wood"); else Face(Mat("black"), G(x - 0.17f, 5.62f, towerFront + 0.148f), V(0.29f, 0, 0), V(0, 0.48f, 0), G(x, 5, -3), 0);
                Block("Gatehouse", G(x, 3.6f, mid), V(towerWide, 7.2f, towerBack - towerFront)); Block("Gatehouse", G(x, 0.4f, mid), V(2.2f, 0.84f, 1.95f));
            }

            // The bridge between them: a flat stone arch, bricks, and the name somebody painted on them long ago.
            using (Track("gate arch"))
            {
                B("wall gate brick", 0, 5.75f, -0.2f, 5.22f, 1.9f, 1.3f); B("wall stone", 0, 6.8f, -0.2f, 5.2f, 0.2f, 1.5f); for (int i = 0; i < 12; i++) if (i != 8 && i != 9) B("wall stone", -2.38f + i * 0.433f, 7.0f, -0.62f, 0.41f, 0.2f, 0.4f, Quaternion.Euler(0, (i * 5 % 7 - 3) * 0.7f, i == 10 ? 5 : 0));
                const int stones = 13; float In(float x) => 4.05f + 0.62f * (1 - x * x / 6.76f); for (int i = 0; i < stones; i++) { float a = Mathf.Lerp(-2.6f, 2.6f, i / (float)stones) + 0.006f, b = Mathf.Lerp(-2.6f, 2.6f, (i + 1) / (float)stones) - 0.006f, lean = 0.05f; Board("wall stone", "wall stone", G(0, 0, -0.2f), Quaternion.identity, new[] { new Vector2(a, In(a)), new Vector2(b, In(b)), new Vector2(Mathf.Clamp(b * (1 + lean), -2.6f, 2.6f), 4.86f + (i % 2) * 0.03f), new Vector2(Mathf.Clamp(a * (1 + lean), -2.6f, 2.6f), 4.86f + (i % 2) * 0.03f) }, 1.42f); }
                B("wall stone", 0, 5.28f, -0.9f, 0.66f, 1.2f, 0.36f); B("wall stone", 0, 5.92f, -0.92f, 0.8f, 0.12f, 0.44f); B("wall stone", 0, 4.65f, -0.9f, 0.5f, 0.12f, 0.34f);
            }
            Block("Gatehouse bridge", G(0, 5.8f, -0.2f), V(5.2f, 2.2f, 1.3f)); Ghost("Ghost_Hollow", G(-0.02f, 6.32f, -0.86f), south, 4.72f, 0.59f, 0.92f);

            // Left: tickets for the Sunday show. The shutter came down and stayed there.
            using (Track("ticket window"))
            {
                const float x = -tower; Face(Mat("black"), G(x, 1.755f, towerFront + 0.445f), V(1, 0, 0), V(0, 0.95f, 0), G(x, 1.7f, -3), 0); foreach (var e in new[] { -1, 1 }) B("wood", x + e * 0.54f, 1.76f, towerFront - 0.02f, 0.1f, 1.12f, 0.09f); B("wood", x, 2.28f, towerFront - 0.02f, 1.18f, 0.1f, 0.09f); B("wall stone", x, 1.2f, towerFront - 0.04f, 1.36f, 0.12f, 0.42f); B("wood old", x, 1.3f, towerFront + 0.2f, 0.98f, 0.03f, 0.36f, null, 0);
                for (int i = 0; i < 4; i++) B("wood old", x + 0.012f * i, 2.17f - i * 0.112f, towerFront + 0.1f, 0.97f, 0.107f, 0.022f, Quaternion.Euler(0, 0, i * 0.5f)); for (int i = 0; i < 9; i++) { float a = x - 0.42f + i * 0.105f; if (i != 6) Tube("iron", new[] { G(a, 1.26f, towerFront + 0.04f), G(a, 1.8f, towerFront + 0.04f) }, 0.009f, 6, 0, 0); else Tube("iron", new[] { G(a, 1.26f, towerFront + 0.04f), G(a + 0.03f, 1.45f, towerFront - 0.02f), G(a + 0.11f, 1.52f, towerFront - 0.05f) }, 0.009f, 6, 0.05f, 0); } Tube("iron", new[] { G(x - 0.49f, 1.62f, towerFront + 0.04f), G(x + 0.49f, 1.62f, towerFront + 0.04f) }, 0.009f, 6, 0, 0);
                Lathe("brass", G(x, 1.318f, towerFront + 0.12f), Vector3.up, Line(0.012f, 0, 0.004f, 0.085f, 0.018f, 0.115f, 0.022f, 0.12f, 0.018f, 0.125f, 0, 0.1f), 16, 0); Beam("wood", G(x - 0.01f, 2.68f, towerFront - 0.03f), V(1.68f, 0.4f, 0.05f), Quaternion.Euler(0, 0, 1.2f)); Face(Mat("Sign_Tickets"), G(x - 0.01f, 2.68f, towerFront - 0.0565f), Quaternion.Euler(0, 0, 1.2f) * V(1.64f, 0, 0), Quaternion.Euler(0, 0, 1.2f) * V(0, 0.354f, 0), G(x, 2, -3), 0, true);
            }
            Goose(G(-tower, 3.6f, towerFront), south, 17, 0, 0.62f); Goose(G(tower + 0.1f, 3.6f, towerFront), south, 0, 0, 0.62f);
            Guard(B);

            // The iron doors stand on hinges in the stone. How they move is told in GateDoors.cs.
            using (Track("gate hinges")) foreach (var s in new[] { -1, 1 }) foreach (var y in new[] { 0.42f, 2.86f }) { B("iron", s * 2.53f, y, 0.2f, 0.2f, 0.09f, 0.1f, null, 0); Tube("iron", new[] { G(s * (leaf + 0.02f), y - 0.1f, 0.2f), G(s * (leaf + 0.02f), y + 0.1f, 0.2f) }, 0.042f, 10, 0, 0); }
            Beam("floor plate", G(0, -0.004f, -0.02f), V(5.1f, 0.03f, 0.46f), null, 0); foreach (var s in new[] { -1, 1 }) { var q = Quaternion.Euler(0, s < 0 ? -90 : 270, 0); Block("Gate leaf", G(s * leaf, 1.7f, 0.2f) + q * V(leaf / 2, 0, 0), V(leaf, 3.4f, 0.1f), q); }

            // On the wall to the left: who is welcome here. On the right: what else you should know.
            using (Track("welcome sign")) { var t = Quaternion.Euler(0, 0, -6.5f); var c = G(-8.95f, 2.5f, -0.21f); Beam("wood", c, V(3.2f, 1.2f, 0.06f), t); Face(Mat("Sign_Welcome"), c + V(0, 0, -0.0315f), t * V(3.16f, 0, 0), t * V(0, 1.185f, 0), c + south, 0, true); foreach (var x in new[] { -1.25f, 1.25f }) Beam("wood", c + t * V(x, 0, 0) + V(0, 0, 0.03f), V(0.12f, 1.1f, 0.05f), t, 0); Tube("rust", new[] { c + t * V(-1.4f, 0.56f, 0), G(-10.31f, 3.6f, -0.17f) }, 0.007f, 5, 0, 0); } Goose(G(-9.05f, 3.62f, -0.16f), south, 0, 0, 0.7f);
            using (Track("notices")) { Beam("wood", G(-5.7f, 1.78f, -0.18f), V(0.84f, 1.06f, 0.05f)); Face(Mat("Board_Show"), G(-5.7f, 1.78f, -0.2065f), V(0.78f, 0, 0), V(0, 1f, 0), G(-6, 2, -3), 0, true); Face(Mat("Poster_Family"), G(-6.62f, 1.82f, -0.166f), Quaternion.Euler(0, 0, 2) * V(0.78f, 0, 0), Quaternion.Euler(0, 0, 2) * V(0, 1.1f, 0), G(-6, 2, -3), 0, true); Face(Mat("Note_Gate"), G(5.25f, 1.75f, -0.166f), Quaternion.Euler(0, 0, -2) * V(0.54f, 0, 0), Quaternion.Euler(0, 0, -2) * V(0, 0.72f, 0), G(6, 2, -3), 0, true); Face(Mat("Poster_Sunday"), G(6.02f, 1.8f, -0.166f), V(0.78f, 0, 0), V(0, 1.1f, 0), G(6, 2, -3), 0, true); }
            Goose(G(8.35f, 3.35f, -0.16f), south, 13, 0.45f, 0.62f); using (Track("closed sign")) { var t = Quaternion.Euler(0, 0, 3); Beam("wood", G(9.75f, 1.9f, -0.235f), V(1.31f, 0.96f, 0.16f), t); Face(Mat("Road_Closed"), G(9.75f, 1.9f, -0.32f), t * V(1.25f, 0, 0), t * V(0, 0.9f, 0), G(9.7f, 2, -3), 0, true); } Louver(G(12.8f, 2.9f, -0.15f), south, 0.9f, 0.6f, V(3.8f, 2, -40));

            // Forty winters.
            Missing(G(1.75f, 5.95f, -0.85f), south, 1.5f, 1.2f, 26, 3); Missing(G(-3.75f, 4.25f, towerFront), south, 0.9f, 0.9f, 12, 5); Missing(G(3.35f, 6.2f, towerFront), south, 1.1f, 0.7f, 16, 7); Missing(G(-10.3f, 1.4f, -0.15f), south, 1.2f, 0.8f, 12, 8); Missing(G(9.0f, 3.2f, -0.15f), south, 1.6f, 0.8f, 14, 11);
            Stain("Rust0", G(tower + 0.05f, 4.0f, towerFront), south, 0.9f, 1.5f, 0.85f); Stain("Rust0", G(-tower, 4.05f, towerFront), south, 0.7f, 1.3f, 0.7f); Stain("Leak1", G(-2.0f, 5.9f, -0.85f), south, 1.1f, 1.9f, 0.9f); Stain("Leak0", G(-11.2f, 2.9f, -0.15f), south, 1.6f, 2.6f, 0.9f); Stain("Leak2", G(7.3f, 2.8f, -0.15f), south, 1.5f, 2.8f, 0.9f); Stain("Rust0", G(9.7f, 0.9f, -0.15f), south, 0.8f, 1.2f, 0.7f); Stain("Grime0", G(-tower, 1.6f, towerFront), south, 2.1f, 1.9f, 0.6f); Stain("Grime1", G(tower, 1.4f, towerFront), south, 2.1f, 1.7f, 0.7f); Stain("Leak1", G(-tower + 0.2f, 5.3f, towerFront), south, 1.7f, 2.9f, 0.9f); Stain("Leak0", G(1.6f, 5.7f, -0.85f), south, 1.5f, 2.1f, 0.9f); Stain("Leak2", G(-7.6f, 3.0f, -0.15f), south, 1.3f, 2.6f, 0.8f); Stain("Grime2", G(-8.6f, 0.7f, -0.15f), south, 6.5f, 1.5f, 0.8f); Stain("Grime2", G(8.6f, 0.7f, -0.15f), south, 6.5f, 1.5f, 0.8f); foreach (var s in new[] { -1, 1 }) { Stain("Leak1", G(s * tower, 5.0f, towerBack), north, 1.9f, 3.4f, 0.9f); Stain("Grime0", G(s * tower, 1.5f, towerBack), north, 2.1f, 2.0f, 0.7f); } Stain("Leak2", G(0.8f, 5.8f, 0.45f), north, 2.4f, 2.0f, 0.9f); Stain("Leak0", G(-1.7f, 5.8f, 0.45f), north, 1.4f, 2.0f, 0.8f);
            Plates(-20.15f, -15.35f, -43.2f, -36.35f, 61); Plates(-15.35f, -13.75f, -38.35f, -36.35f, 62); Plates(-4.25f, -2.65f, -38.35f, -36.35f, 63, (x, z) => z < -37.6f || x > -3.6f); Plates(-2.65f, 3.2f, -43.2f, -36.35f, 64);
            Vines(G(tower + 0.42f, 0.8f, towerFront), south, 1.5f, 5.7f, 74, 21, 1.35f, -0.35f, (a, y) => a > 0.36f || y > 2.35f); Vines(G(4.6f, 0.3f, -0.5f), Vector3.right, 1.3f, 5.6f, 34, 22, 1.2f); Vines(G(7.0f, 0, -0.32f), south, 0.75f, 3.7f, 15, 23); Vines(G(-tower - 0.55f, 3.6f, towerFront), south, 0.7f, 2.9f, 15, 24, 1.1f, 0.2f); Vines(G(1.9f, 5.4f, -0.85f), south, 1.3f, 1.5f, 13, 25, 1.0f, 0.3f); Vines(G(-11.0f, 0, -0.15f), south, 1.1f, 3.9f, 30, 26, 1.25f); Vines(G(11.75f, 0, -0.15f), south, 1.3f, 4.0f, 32, 27, 1.3f); Vines(G(tower + 0.8f, 0, towerBack), north, 0.55f, 5.6f, 24, 29, 1.2f, -0.5f, (a, y) => a > 0 || y > 3.2f);
            Weeds(G(-15, 0, -0.45f), G(-4.9f, 0, -0.45f), 15, 31, 0.22f); Weeds(G(4.95f, 0, -0.45f), G(15, 0, -0.45f), 15, 32, 0.22f); Weeds(G(-4.7f, 0, -1.4f), G(-2.7f, 0, -1.4f), 3, 33, 0.08f, 0.7f); Weeds(G(2.7f, 0, -1.4f), G(4.7f, 0, -1.4f), 4, 34, 0.08f, 0.8f);
            Bricks(G(3.35f, 0, -1.75f), 0.42f, 0.2f, 30, 41); Block("Rubble", G(3.35f, 0.08f, -1.75f), V(0.6f, 0.2f, 0.6f)); Spot("Puddle1", G(-0.9f, 0, -3.3f), 2.6f, 1.7f, 20); Spot("Puddle0", G(1.7f, 0, -6.4f), 3.4f, 2.0f, 75); foreach (var (x, z, a) in new[] { (-3.4f, -2.6f, 0f), (2.9f, -3.1f, 130f), (-6.2f, -1.6f, 60f), (6.4f, -1.7f, 250f), (0.4f, -4.8f, 200f), (-1.9f, 1.3f, 80f), (2.2f, 1.9f, 300f) }) Spot("Leaves0", G(x, 0, z), 2.6f, 2.6f, a, 1f, 40);

            // Behind, to the yard: a board with notices nobody took down, and a pipe for the rain.
            using (Track("yard notices")) { Beam("board", G(-tower - 0.05f, 1.95f, towerBack + 0.03f), V(1.35f, 0.95f, 0.05f)); foreach (var (n, x, y, w, h, a) in new[] { ("Note_Gate", -0.4f, 0.02f, 0.45f, 0.6f, -2f), ("Poster_Sunday", 0.12f, 0.03f, 0.46f, 0.65f, 1.5f), ("Note_Cast", 0.53f, 0.12f, 0.27f, 0.27f, 4f) }) { var t = Quaternion.Euler(0, 180, 0) * Quaternion.Euler(0, 0, a); Face(Mat(n), G(-tower - 0.05f - x, 1.95f + y, towerBack + 0.057f), t * V(w, 0, 0), t * V(0, h, 0), G(-tower, 2, 3), 0, true); } } Spout(G(-tower - 0.75f, 0, towerBack), north, 6.6f, 0.1f);
        }

        /// <summary>The room of the guard. One can look in through two windows, but the door is locked. He left his cap, and the lamp is on.</summary>
        static void Guard(Action<string, float, float, float, float, float, float, Quaternion?, int> B)
        {
            const float x = tower, x0 = 2.85f, x1 = 4.35f, z0 = -0.85f, z1 = 0.35f, lo = 0.82f, hi = 3.1f, cy = (lo + hi) / 2, cz = (z0 + z1) / 2; void Box(string look, float px, float y, float z, float w, float h, float d, int shadow = 0) => B(look, px, y, z, w, h, d, null, shadow);
            Punch("wall plaster", G(x, cy, z0), north, x1 - x0, hi - lo, (0, 1.825f - cy, 1f, 1.15f, 0)); Punch("wall plaster", G(x, cy, z1), south, x1 - x0, hi - lo); Punch("wall plaster", G(x1, cy, cz), Vector3.left, z1 - z0, hi - lo); Punch("wall plaster", G(x0, cy, cz), Vector3.right, z1 - z0, hi - lo, (0, 1.85f - cy, 0.7f, 0.8f, 0)); Face(Mat("wood old"), G(x, lo, cz), V(x1 - x0, 0, 0), V(0, 0, z1 - z0), G(x, 2, cz), 2); Face(Mat("ceiling concrete"), G(x, hi, cz), V(x1 - x0, 0, 0), V(0, 0, z0 - z1), G(x, 2, cz), 2);
            using (Track("guard window"))
            {
                foreach (var e in new[] { -1, 1 }) Box("iron", x + e * 0.475f, 1.825f, towerFront + 0.1f, 0.05f, 1.15f, 0.07f); foreach (var y in new[] { 1.275f, 1.95f, 2.375f }) Box("iron", x, y, towerFront + 0.1f, 1f, 0.05f, 0.06f); Box("iron", x, 1.6f, towerFront + 0.1f, 0.035f, 0.66f, 0.05f); Face(Mat("glass dirty"), G(x + 0.24f, 1.615f, towerFront + 0.1f), V(0.47f, 0, 0), V(0, 0.64f, 0), G(x, 2, -3), 0); Face(Mat("glass dirty"), G(x, 2.165f, towerFront + 0.1f), V(0.92f, 0, 0), V(0, 0.4f, 0), G(x, 2, -3), 0);
                Box("wall stone", x, 1.19f, towerFront - 0.03f, 1.3f, 0.12f, 0.36f, 1); Box("wall stone", x, 2.48f, towerFront + 0.02f, 1.3f, 0.17f, 0.16f, 1); B("wood", x + 0.05f, 2.12f, towerFront - 0.015f, 1.42f, 0.17f, 0.028f, Quaternion.Euler(0, 0, -7), 1); Beam("iron", G(x - 0.02f, 2.78f, towerFront - 0.03f), V(1.04f, 0.33f, 0.04f)); Face(Mat("Sign_Guard"), G(x - 0.02f, 2.78f, towerFront - 0.0515f), V(0.99f, 0, 0), V(0, 0.31f, 0), G(x, 2, -3), 0, true);
                // The small one is for talking to drivers.
                float wx = x - 1; foreach (var e in new[] { -1, 1 }) Box("iron", wx + 0.1f, 1.85f, cz + e * 0.33f, 0.07f, 0.8f, 0.05f); foreach (var y in new[] { 1.475f, 2.225f }) Box("iron", wx + 0.1f, y, cz, 0.06f, 0.05f, 0.7f); Box("iron", wx + 0.1f, 1.85f, cz + 0.02f, 0.05f, 0.75f, 0.04f); Face(Mat("glass dirty"), G(wx + 0.1f, 1.85f, cz + 0.18f), V(0, 0, -0.29f), V(0, 0.7f, 0), G(wx - 1, 2, cz), 0); Box("wall stone", wx - 0.02f, 1.4f, cz, 0.3f, 0.1f, 0.9f, 1); Box("wall stone", wx + 0.02f, 2.32f, cz, 0.14f, 0.15f, 0.95f, 1);
            }
            using (Track("guard desk"))
            {
                // Everybody who came in had to write down his name. Nobody ever wrote down when he left.
                Box("wood", x, 1.22f, z0 + 0.2f, x1 - x0 - 0.01f, 0.04f, 0.4f, 1); Box("wood", x, 1.1f, z0 + 0.37f, x1 - x0 - 0.01f, 0.2f, 0.03f); var t = Quaternion.Euler(0, 7, 0); var book = G(x - 0.16f, 1.253f, z0 + 0.2f); Beam("leather", book + V(0, -0.006f, 0), V(0.47f, 0.012f, 0.32f), t, 0); Beam("paper", book + V(0, 0.008f, 0), V(0.45f, 0.018f, 0.3f), t, 0); Face(Mat("Book_Visitors"), book + V(0, 0.0178f, 0), t * V(0.445f, 0, 0), t * V(0, 0, 0.298f), book + V(0, 1, 0), 0, true); Tube("black", new[] { book + V(0.13f, 0.026f, -0.06f), book + V(0.02f, 0.03f, 0.03f) }, 0.005f, 6, 0, 0); Tube("rope", new[] { book + V(0.02f, 0.03f, 0.03f), book + V(0.2f, 0.02f, 0.12f), G(x1 - 0.1f, 1.25f, z0 + 0.36f) }, 0.0025f, 4, 0.05f, 0);
                var cap = G(x + 0.42f, 1.244f, z0 + 0.19f); Ball("cloth blue", cap + V(0, 0.055f, 0), V(0.27f, 0.12f, 0.28f), 16, 9, null, null, false, 0); Lathe("cloth black", cap, Vector3.up, Line(0, 0.115f, 0.05f, 0.118f, 0.05f, 0.1f), 18, 0); Ball("black", cap + V(-0.02f, 0.012f, -0.13f), V(0.19f, 0.014f, 0.12f), 12, 6, null, null, false, 0); Lathe("brass", cap + V(0, 0.065f, -0.126f), V(0, 0.2f, -1), Line(0, 0.022f, 0.006f, 0.018f, 0.008f, 0), 10, 0);
            }
            using (Track("key board"))
            {
                // Twelve hooks. One key is missing, and the wood behind it is still light.
                var c = G(x - 0.22f, 2.12f, z1 - 0.012f); Beam("board", c, V(0.72f, 0.56f, 0.024f), null, 0); Beam("wood", c + V(0, 0.3f, -0.005f), V(0.78f, 0.04f, 0.04f), null, 0); for (int i = 0; i < 12; i++) { var k = c + V(-0.27f + i % 4 * 0.18f, 0.17f - i / 4 * 0.18f, -0.014f); Tube("brass", new[] { k, k + V(0, -0.004f, -0.02f), k + V(0, 0.01f, -0.026f) }, 0.003f, 5, 0, 0); Beam("bone", k + V(0, 0.034f, 0.002f), V(0.05f, 0.022f, 0.004f), null, 0); if (i == 6) { Beam("wood old", k + V(0, -0.05f, 0.001f), V(0.045f, 0.1f, 0.002f), null, 0); continue; } float a = (i * 37 % 11 - 5) * 1.6f; var q = Quaternion.Euler(0, 0, a); Lathe("brass", k + V(0, -0.012f, -0.018f), south, Line(0, 0.007f, 0, 0.016f, 0.004f, 0.016f, 0.004f, 0.007f), 9, 0); Beam("brass", k + V(0, -0.012f, -0.018f) + q * V(0, -0.044f, 0), V(0.007f, 0.06f, 0.004f), q, 0); Beam("brass", k + V(0, -0.012f, -0.018f) + q * V(0.009f, -0.066f, 0), V(0.015f, 0.014f, 0.004f), q, 0); }
            }
            Put("wall_clock", G(x + 0.45f, 2.55f, z1 - 0.002f), Quaternion.Euler(0, 180, 0), Vector3.one * 1.02f, false, At.Back); Put("folding_wooden_stool", G(x + 0.02f, lo, -0.03f), 60, 1f, false); Put("clipboard", G(x1 - 0.004f, 1.95f, -0.1f), Quaternion.Euler(0, -90, 0) * Quaternion.Euler(-90, 0, 0), Vector3.one, false, At.Origin);
            // The door to the yard, three steps up.
            using (Track("guard door")) { Entrance(G(x, 0.44f, towerBack), north, "door green", G(x, 2, 3), false, true); } for (int i = 0; i < 1; i++) { Box("wall stone", x, 0.2f, towerBack + 0.85f, 1.9f, 0.4f, 1.7f, 1); } Block("Guard steps", G(x, 0.21f, towerBack + 0.85f), V(1.9f, 0.42f, 1.7f)); Block("Guard steps", G(x, 0.5f, towerBack + 0.55f), V(1.7f, 0.24f, 1.1f)); Block("Guard steps", G(x, 0.68f, towerBack + 0.36f), V(1.5f, 0.2f, 0.72f));
        }

        /// <summary>One of the two iron doors, seen from its hinge: riveted sheet below, needles instead of bars above, and thread that winds between them.</summary>
        static void Leaf(bool chain)
        {
            void B(string look, float x, float y, float w, float h, float d, float z = 0, Quaternion? t = null, int shadow = 1) => Beam(look, V(x, y, z), V(w, h, d), t, shadow); float Top(float x) => 3.02f + 0.56f * x / leaf; const float L = leaf - 0.02f;
            B("rust sheet", L / 2, 1.02f, L - 0.06f, 1.82f, 0.014f); foreach (var x in new[] { 0.035f, L - 0.035f }) B("rust", x, Top(x) / 2 + 0.03f, 0.07f, Top(x) - 0.06f, 0.055f); foreach (var (y, h) in new[] { (0.12f, 0.13f), (1.03f, 0.08f), (1.95f, 0.12f) }) B("rust", L / 2, y, L, h, 0.05f); B("rust", L / 2, 1.03f, 0.07f, 1.8f, 0.044f);
            foreach (var z in new[] { -1, 1 }) foreach (var y in new[] { 0.12f, 1.95f }) for (int i = 0; i < 12; i++) Lathe("iron", V(0.12f + i * (L - 0.24f) / 11, y, z * 0.025f), V(0, 0, z), Line(0, 0.019f, 0.009f, 0.013f, 0.012f, 0), 6, 0);
            Tube("rust", new[] { V(0, Top(0), 0), V(L, Top(L), 0) }, 0.03f, 8, 0); for (int i = 1; i < 12; i++) { float x = i * L / 12; bool eye = i % 2 == 0; Tube("iron", new[] { V(x, 2.0f, 0), V(x, Top(x) + (eye ? 0.12f : 0.06f), 0) }, 0.013f, 6, 0); if (eye) { var c = V(x, Top(x) + 0.2f, 0); Tube("iron", Enumerable.Range(0, 9).Select(k => { float a = k * Mathf.PI / 4 - Mathf.PI / 2; return c + V(Mathf.Cos(a) * 0.026f, Mathf.Sin(a) * 0.08f, 0); }).ToArray(), 0.008f, 5, 0, 0); Lathe("iron", c + V(0, 0.08f, 0), Vector3.up, Line(0, 0.012f, 0.1f, 0), 6, 0); } else Lathe("iron", V(x, Top(x) + 0.06f, 0), Vector3.up, Line(0, 0.013f, 0.03f, 0.022f, 0.15f, 0), 6, 0); }
            foreach (var (x, y, s, f) in new[] { (0.42f, 2.42f, 0.17f, 1), (0.42f, 2.8f, 0.12f, -1), (1.98f, 2.5f, 0.18f, -1), (1.98f, 2.98f, 0.15f, 1), (1.19f, 3.12f, 0.1f, 1) }) Curl("thread iron", V(x, y, 0.012f * f), Vector3.right, Vector3.up, s, 0.0085f, 2.1f, f, f * 0.12f);
            // A round plate in the middle: a needle with its thread, the sign of the house.
            Lathe("rust sheet", V(L / 2, 2.52f, -0.016f), Vector3.forward, Line(0, 0, 0, 0.3f, 0.032f, 0.3f, 0.032f, 0), 28); foreach (var z in new[] { -1, 1 }) { Lathe("rust", V(L / 2, 2.52f, z * 0.016f), V(0, 0, z), Line(0, 0.31f, 0.012f, 0.305f, 0.012f, 0.27f, 0, 0.265f), 28, 0); var q = Quaternion.Euler(0, 0, 38); B("iron", L / 2, 2.52f, 0.02f, 0.44f, 0.012f, z * 0.024f, q, 0); Tube("thread iron", Enumerable.Range(0, 13).Select(k => { float f = k / 12f - 0.5f; return V(L / 2, 2.52f, z * 0.03f) + q * V(Mathf.Sin(f * 11) * 0.085f, f * 0.36f, 0); }).ToArray(), 0.006f, 5, 0, 0); }
            // Two buttons hold the sheet, as big as plates.
            foreach (var x in new[] { L * 0.27f, L * 0.75f }) foreach (var z in new[] { -1, 1 }) { Lathe("rust", V(x, 0.57f, z * 0.007f), V(0, 0, z), Line(0, 0.125f, 0.02f, 0.12f, 0.024f, 0.095f, 0.012f, 0.085f, 0.012f, 0), 18, 0); foreach (var a in new[] { -1, 1 }) foreach (var b in new[] { -1, 1 }) Lathe("black", V(x + a * 0.032f, 0.57f + b * 0.032f, z * 0.0195f), V(0, 0, z), Line(0, 0.014f, 0.001f, 0), 8, 0); }
            B("iron", L - 0.17f, 1.32f, 0.2f, 0.28f, 0.075f); foreach (var z in new[] { -1, 1 }) Tube("iron", new[] { V(L - 0.17f, 1.25f, z * 0.035f), V(L - 0.17f, 1.25f, z * 0.1f), V(L - 0.17f, 1.42f, z * 0.1f), V(L - 0.17f, 1.42f, z * 0.035f) }, 0.011f, 6, 0.03f, 0);
            if (!chain) return; for (int i = 0; i < 9; i++) { var c = V(L - 0.03f, 1.62f - i * 0.062f, -0.055f); var r = i % 2 == 0 ? Vector3.right : Vector3.forward; Tube("iron", Enumerable.Range(0, 9).Select(k => { float a = k * Mathf.PI / 4; return c + r * Mathf.Cos(a) * 0.022f + V(0, Mathf.Sin(a) * 0.04f, 0); }).ToArray(), 0.0065f, 5, 0, 0); } Tube("iron", new[] { V(L - 0.03f, 1.66f, -0.055f), V(L - 0.035f, 1.68f, 0), V(L - 0.03f, 1.66f, 0.05f) }, 0.008f, 5, 0, 0);
        }
        static void GateDoors_(Transform on)
        {
            var g = Body("Gate doors", on); var d = g.gameObject.AddComponent<GateDoors>(); g.position = G(0, 0, 0.2f); Transform Hinge(int s) { var h = Body(s < 0 ? "Left" : "Right", g); h.position = G(s * leaf, 0, 0.2f); h.rotation = Quaternion.Euler(0, s < 0 ? 0 : 180, 0); Loose(s < 0 ? "Gate door left" : "Gate door right", h, () => Leaf(s < 0)); return h; } d.left = Hinge(-1); d.right = Hinge(1);
            // One lamp for the name over the gate, one for the room of the guard.
            Out(Shell.Make("Name lamp", G(-0.6f, 4.95f, -2.05f), V(0.1f, 0.76f, 0.63f), Lamp.Kind.Always, Styles.Lamp, 13, 6f, 126, false, 0.25f, V(0, 0, 0), V(0.18f, 0.05f, 0.14f), "lamp on", false)); Out(Shell.Make("Guard lamp", G(tower + 0.12f, 2.72f, -0.32f), Vector3.down, Lamp.Kind.Always, Styles.Lamp, 7.5f, 3.6f, 150, false, 0.12f, V(0, 0, 0), V(0.09f, 0.11f, 0.09f), "lamp on", false));
        }
        /// <summary>What holds those two lamps.</summary>
        static void GateLampArms() { using (Track("name lamp")) { Tube("iron", new[] { G(-0.6f, 5.0f, -0.84f), G(-0.6f, 4.76f, -1.35f), G(-0.6f, 4.88f, -2.0f) }, 0.016f, 7, 0.1f, 0); Lathe("black", G(-0.6f, 4.94f, -2.05f), -V(0.1f, 0.76f, 0.63f), Line(-0.05f, 0.14f, 0.0f, 0.12f, 0.08f, 0.05f, 0.11f, 0), 14, 0); } using (Track("guard lamp")) { Tube("cable", new[] { G(tower + 0.12f, 3.1f, -0.32f), G(tower + 0.12f, 2.82f, -0.32f) }, 0.005f, 5, 0, 0); Lathe("door green", G(tower + 0.12f, 2.86f, -0.32f), Vector3.down, Line(0, 0.02f, 0.03f, 0.04f, 0.1f, 0.16f, 0.105f, 0.155f, 0.035f, 0.03f), 16, 0); } }
    }
}
