using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;
using static MonsterSuit.EditorTools.Shell;

namespace MonsterSuit.EditorTools
{
    /// <summary>Under the stage: the old machinery that moved the scenery, and the shapes it is made of.</summary>
    public static partial class Furnish
    {
        // ---------- shapes ----------

        /// <summary>A cast iron wheel with spokes. With teeth it drives another one, without it carries a belt.</summary>
        public static void Cog(string look, Vector3 at, Vector3 axis, float r, float wide, int spokes, int teeth, float spin = 0, Vector3? room = null)
        {
            using var track_ = Track("wheel"); axis = axis.normalized; var q = Quaternion.LookRotation(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.forward : Vector3.up); float rim = Mathf.Max(0.045f, r * 0.12f), h = wide / 2; var where = room ?? at;
            Lathe(look, at, axis, Line(-h, r - rim, -h, r, h, r, h, r - rim, -h, r - rim), Mathf.Clamp(Mathf.RoundToInt(r * 46), 18, 46), 1, where); Lathe(look, at, axis, Line(-h * 1.35f, 0, -h * 1.35f, r * 0.17f, h * 1.35f, r * 0.17f, h * 1.35f, 0), 16, 1, where);
            float from = r * 0.12f, to = r - rim * 0.5f; for (int i = 0; i < spokes; i++) { var a = q * Quaternion.Euler(0, 0, spin + i * 360f / spokes); Beam(look, at + a * V(0, (from + to) / 2, 0), V(0.03f + r * 0.07f, to - from, wide * 0.45f), a, 1, where); }
            for (int i = 0; i < teeth; i++) { var a = q * Quaternion.Euler(0, 0, spin + i * 360f / teeth); Beam(look, at + a * V(0, r + 0.022f, 0), V(6.283f * r / teeth * 0.46f, 0.07f, wide * 0.92f), a, 1, where); }
        }

        /// <summary>A leather belt around two wheels that turn the same way.</summary>
        public static void Belt(Vector3 a, float ra, Vector3 b, float rb, Vector3 axis, float wide)
        {
            using var track_ = Track("belt"); axis = axis.normalized; var d = b - a; float L = d.magnitude; var u = d / L; var n = Vector3.Cross(axis, u); float turn = Mathf.Acos(Mathf.Clamp((ra - rb) / L, -1, 1)); var line = new List<(Vector3 p, Vector3 n)>();
            void Arc(Vector3 c, float r, float from, float to) { for (int i = 0; i <= 9; i++) { float t = Mathf.Lerp(from, to, i / 9f); var o = u * Mathf.Cos(t) + n * Mathf.Sin(t); line.Add((c + o * (r + 0.004f), o)); } }
            Arc(a, ra, turn, Mathf.PI * 2 - turn); Arc(b, rb, -turn, turn); var w = axis * wide / 2;
            for (int i = 0; i < line.Count; i++) { var (p, pn) = line[i]; var (q, qn) = line[(i + 1) % line.Count]; if ((q - p).sqrMagnitude < 1e-7f) continue; var o = (pn + qn).normalized; Quad("leather", p + w + pn * 0.007f, q + w + qn * 0.007f, q - w + qn * 0.007f, p - w + pn * 0.007f, o); Quad("leather", p + w, q + w, q - w, p - w, -o); }
        }

        /// <summary>A drum with rope wound around it.</summary>
        static void Drum(Vector3 at, Vector3 axis, float r, float len)
        {
            var line = new List<Vector2>(); int n = Mathf.RoundToInt(len / 0.034f); for (int i = 0; i < n; i++) { float a = -len / 2 + i * len / n; line.Add(new Vector2(a, r)); line.Add(new Vector2(a + len / n * 0.25f, r + 0.011f)); line.Add(new Vector2(a + len / n * 0.75f, r + 0.011f)); } line.Add(new Vector2(len / 2, r)); Lathe("rope", at, axis, line, 20);
            foreach (var s in new[] { -1, 1 }) Lathe("iron", at + axis.normalized * s * (len / 2 + 0.012f), axis, Line(-0.014f, 0, -0.014f, r + 0.07f, 0.014f, r + 0.07f, 0.014f, 0), 24);
        }

        /// <summary>The wheel under a ceiling that a rope runs over.</summary>
        static void Sheave(Vector3 at, Vector3 axis, float roof)
        {
            Lathe("iron", at, axis, Line(-0.022f, 0, -0.022f, 0.085f, -0.006f, 0.07f, 0.006f, 0.07f, 0.022f, 0.085f, 0.022f, 0), 16); var a = axis.normalized; var q = Quaternion.LookRotation(a); foreach (var s in new[] { -1, 1 }) Beam("iron", new Vector3(at.x, (at.y - 0.04f + roof) / 2, at.z) + a * s * 0.036f, V(0.05f, roof - at.y + 0.04f, 0.012f), q);
        }

        static void Rope(float r, params Vector3[] p) => Tube("rope", p, r, 6, 0.05f);

        /// <summary>A lamp in a cage on two chains.</summary>
        static void Cage(float x, float z, float ceiling, float power, float yaw = 0, bool shadow = true, float broken = 0, Lamp.Kind kind = Lamp.Kind.Main, float down = 0)
        {
            float roof = Over(x, z, ceiling - 0.4f, ceiling + 1.6f) ?? ceiling; var top = V(x, ceiling - down, z); var q = Quaternion.Euler(0, yaw, 0); if (roof > top.y + 0.01f) foreach (var s in new[] { -1, 1 }) Tube("iron", new[] { top + q * V(s * 0.36f, -0.01f, 0), top + q * V(s * 0.36f, roof - top.y + 0.02f, 0) }, 0.007f, 5, 0, 0);
            Put("caged_hanging_light", top + V(0, 0.004f, 0), yaw, 1, false, At.Top); var l = Make("Cage lamp", top + V(0, -0.68f, 0), Vector3.down, kind, Styles.Lamp, power, 10.5f, 146, shadow, broken, V(0, -0.005f, 0), V(0.92f, 0.03f, 0.07f), "lamp on"); l.transform.rotation = q; l.bulb.transform.rotation = Quaternion.LookRotation(Vector3.down);
        }

        // ---------- the machine room ----------

        static void Machines()
        {
            const float y = -3, top = -0.3f;
            // What carries the boards of the stage.
            for (float x = -7.5f; x < 11.9f; x += 1f) foreach (var (a, b) in new[] { (38.02f, 41.28f), (41.52f, 45.48f), (45.72f, 48.98f) }) { if (Mathf.Abs(x) < 1.7f && b > 44f) { if (b < 46f) Beam("board", V(x, top - 0.075f, (a + 44.6f) / 2), V(0.1f, 0.15f, 44.6f - a)); else if (a > 45.6f) Beam("board", V(x, top - 0.075f, (47.4f + b) / 2), V(0.1f, 0.15f, b - 47.4f)); continue; } Beam("board", V(x, top - 0.075f, (a + b) / 2), V(0.1f, 0.15f, b - a)); }

            // The great wheels at the back wall, a motor that turns them, and the ropes to the lift.
            {
                Vector3 one = V(-3.6f, y + 1.24f, 48.5f), two = one + Quaternion.Euler(0, 0, -20) * V(1.56f, 0, 0), motor = V(-6.35f, y + 0.36f, 48.42f); Cog("rust", one, Vector3.back, 0.94f, 0.13f, 6, 40, 4); Cog("rust", two, Vector3.back, 0.55f, 0.13f, 5, 23, 11);
                foreach (var c in new[] { one, two }) { Tube("steel", new[] { V(c.x, c.y, 48.97f), V(c.x, c.y, c == one ? 47.62f : 48.1f) }, 0.045f, 12, 0); Lathe("iron", V(c.x, c.y, 48.94f), Vector3.back, Line(0, 0, 0, 0.16f, 0.06f, 0.16f, 0.06f, 0.08f, 0.12f, 0.08f, 0.12f, 0), 16); }
                Drum(V(one.x, one.y, 48.0f), Vector3.back, 0.3f, 0.52f); foreach (var s in new[] { -1, 1 }) Girder("iron", V(one.x + s * 0.52f, y, 47.66f), V(one.x + s * 0.07f, one.y - 0.02f, 47.66f), 0.12f, 0.09f, Vector3.back); Beam("iron", V(one.x, one.y, 47.66f), V(0.24f, 0.24f, 0.13f)); Beam("board", V(one.x, y + 0.05f, 47.66f), V(1.5f, 0.1f, 0.26f));
                foreach (var s in new[] { -1, 1 }) Girder("iron", V(two.x + s * 0.36f, y, 48.16f), V(two.x + s * 0.05f, two.y - 0.02f, 48.16f), 0.1f, 0.08f, Vector3.back); Beam("board", V(two.x, y + 0.04f, 48.16f), V(1f, 0.08f, 0.22f));
                // The motor with its belt.
                Beam("board", V(motor.x, y + 0.05f, 48.4f), V(0.72f, 0.1f, 0.74f)); Lathe("band green", motor, Vector3.back, Line(-0.3f, 0, -0.3f, 0.16f, -0.26f, 0.21f, 0.2f, 0.21f, 0.24f, 0.16f, 0.24f, 0), 22); for (int i = 0; i < 9; i++) { var a = Quaternion.Euler(0, 0, 20 + i * 40f); Beam("band green", motor + V(0, 0, 0.03f) + a * V(0, 0.21f, 0), V(0.012f, 0.05f, 0.4f), a, 0); } foreach (var s in new[] { -1, 1 }) Beam("iron", motor + V(s * 0.17f, -0.2f, 0.02f), V(0.1f, 0.14f, 0.34f)); Beam("panel", motor + V(0.05f, 0.25f, 0.05f), V(0.18f, 0.12f, 0.16f));
                Tube("steel", new[] { motor, motor + V(0, 0, -0.5f) }, 0.03f, 10, 0); Cog("iron", motor + V(0, 0, -0.42f), Vector3.back, 0.13f, 0.11f, 4, 0); Vector3 pulley = V(one.x, one.y, motor.z - 0.42f); Belt(motor + V(0, 0, -0.42f), 0.13f, V(one.x, one.y, motor.z - 0.42f) + V(0, 0, 0), 0.38f, Vector3.back, 0.085f); Tube("cable", new[] { motor + V(0.05f, 0.3f, 0.05f), motor + V(0.05f, 0.7f, 0.05f), V(-6.3f, y + 1.1f, 48.855f), V(-6.3f, top - 0.02f, 48.855f) }, 0.014f, 6, 0.12f);
                // Over the wheels under the ceiling to the frame of the lift.
                foreach (var s in new[] { -1, 1 }) { float x = one.x + s * 0.31f, h = top - 0.3f; Sheave(V(x, h, 48.0f), Vector3.forward, top - 0.01f); Rope(0.013f, V(x, one.y, 48.0f), V(x, h, 48.0f)); Rope(0.013f, V(x, h + 0.075f, 48.0f), V(-1.42f, h + 0.075f, 48.0f + s * 0.04f)); }
                foreach (var z in new[] { 44.9f, 47.1f }) { Sheave(V(-1.42f, top - 0.3f, z), Vector3.forward, top - 0.01f); Rope(0.013f, V(-1.42f, top - 0.225f, 48.0f), V(-1.42f, top - 0.225f, z)); Rope(0.013f, V(-1.34f, top - 0.3f, z), V(-1.34f, y + 0.12f, z)); Beam("iron", V(-1.34f, y + 0.08f, z), V(0.08f, 0.16f, 0.08f)); } Sheave(V(-1.42f, top - 0.3f, 48.0f), Vector3.right, top - 0.01f);
                Solid("Wheels", V(-3.1f, y + 1.2f, 48.3f), V(3.6f, 2.4f, 1.3f)); Solid("Motor", V(-6.35f, y + 0.4f, 48.3f), V(0.8f, 0.8f, 1.1f)); Solid("Belt", V(-5f, y + 0.8f, 48.0f), V(2f, 1.6f, 0.2f)); Solid("Belt", V(-5.42f, y + 0.8f, 48.45f), V(1.1f, 1.6f, 0.8f)); /* nobody climbs out from behind the belt */
            }

            // Levers for whoever worked the scenery, and iron weights that balanced it.
            {
                var c = V(-7.2f, y, 45.0f); Beam("iron", c + V(0, 0.09f, 0), V(0.42f, 0.18f, 1.5f)); foreach (var s in new[] { -1, 1 }) Beam("iron", c + V(0, 0.45f, s * 0.7f), V(0.3f, 0.56f, 0.05f)); Beam("steel", c + V(0, 0.71f, 0), V(0.32f, 0.03f, 1.45f)); string[] grip = { "redpaint", "yellow", "band blue", "redpaint", "whitepaint" }; float[] lean = { -16, 14, -13, 17, -15 };
                for (int i = 0; i < 5; i++) { var foot = c + V(0, 0.24f, (i - 2) * 0.27f); var q = Quaternion.Euler(0, 0, lean[i]); Tube("steel", new[] { foot, foot + q * V(0, 1.02f, 0) }, 0.017f, 8, 0); Lathe(grip[i], foot + q * V(0, 1.0f, 0), q * Vector3.up, Line(0, 0, 0, 0.024f, 0.05f, 0.031f, 0.15f, 0.028f, 0.19f, 0.018f, 0.2f, 0), 12); Tube("iron", new[] { foot + q * V(0.018f, 0.78f, 0), foot + q * V(0.05f, 0.98f, 0) }, 0.007f, 5, 0); }
                Solid("Levers", c + V(0, 0.7f, 0), V(0.6f, 1.4f, 1.5f));
            }
            {
                const float z = 48.72f; int[] load = { 9, 5, 11, 7, 4, 10 }; float[] up = { 0.2f, 1.05f, 0.12f, 0.7f, 1.3f, 0.35f }; for (int i = 0; i <= 6; i++) Beam("iron", V(3.7f + i * 0.62f, (y + top) / 2, z + 0.12f), V(0.045f, top - y, 0.05f)); foreach (var h in new[] { 0.03f, 2.52f }) Beam("iron", V(5.56f, y + h, z + 0.16f), V(3.8f, 0.06f, 0.05f));
                for (int i = 0; i < 6; i++)
                {
                    float x = 4.01f + i * 0.62f, b = y + up[i], t = b + 1.12f; Beam("iron", V(x, b, z), V(0.42f, 0.045f, 0.15f)); Beam("iron", V(x, t, z), V(0.42f, 0.045f, 0.12f)); foreach (var s in new[] { -1, 1 }) Tube("steel", new[] { V(x + s * 0.17f, b, z), V(x + s * 0.17f, t, z) }, 0.01f, 6, 0); for (int k = 0; k < load[i]; k++) Beam(k % 4 == 3 ? "rust" : "iron", V(x + D_(i * 7 + k) * 0.014f, b + 0.052f + k * 0.0615f, z + D_(i * 5 + k * 3) * 0.008f), V(0.29f, 0.06f, 0.13f), Quaternion.Euler(0, D_(k * 11 + i) * 2f, 0));
                    Rope(0.011f, V(x, t - 0.01f, z), V(x, top + 0.01f, z)); if (up[i] > 0.15f) Rope(0.011f, V(x, b + 0.01f, z), V(x, y - 0.01f, z)); Rope(0.011f, V(x + 0.02f, top + 0.01f, z - 0.3f), V(x + 0.02f, y - 0.01f, z - 0.3f)); var turn = Quaternion.Euler(i % 3 == 1 ? 34 : -28, 0, 0); Beam("iron", V(x + 0.02f, y + 1.02f, z - 0.31f), V(0.075f, 0.16f, 0.09f)); Tube(i % 3 == 1 ? "yellow" : "redpaint", new[] { V(x + 0.02f, y + 1.02f, z - 0.36f), V(x + 0.02f, y + 1.02f, z - 0.36f) + turn * V(0, 0.17f, -0.05f) }, 0.014f, 7, 0);
                }
                Beam("iron", V(5.56f, y + 0.92f, z - 0.31f), V(3.75f, 0.07f, 0.09f)); foreach (var x in new[] { 3.72f, 5.56f, 7.4f }) Beam("iron", V(x, y + 0.46f, z - 0.31f), V(0.06f, 0.9f, 0.06f)); Solid("Weights", V(5.56f, y + 1.3f, z - 0.05f), V(3.9f, 2.6f, 0.75f));
            }

            // The sea. Four rows of painted waves on a frame, turned by a crank, with three swimmers who stayed in.
            {
                var c = V(5.3f, y, 39.1f); foreach (var s in new[] { -1, 1 }) { Beam("wood", c + V(s * 2f, 0.3f, 0), V(0.07f, 0.6f, 1.15f)); Beam("board", c + V(s * 2f, 0.04f, 0), V(0.14f, 0.08f, 1.4f)); } Beam("board", c + V(0, 0.1f, 0.42f), V(4f, 0.12f, 0.05f)); Beam("board", c + V(0, 0.1f, -0.42f), V(4f, 0.12f, 0.05f));
                for (int k = 0; k < 4; k++)
                {
                    float o = k * 0.17f, z = -0.36f + k * 0.24f, high = 0.56f - k * 0.035f; var line = new List<Vector2> { new Vector2(-1.94f, 0.08f), new Vector2(1.94f, 0.08f) }; var foam = new List<Vector2>(); const int n = 48;
                    for (int i = n; i >= 0; i--) { float x = -1.94f + 3.88f * i / n, w = Mathf.Repeat((x + o) / 0.647f, 1), h = high + 0.13f * Mathf.Pow(Mathf.Abs(Mathf.Cos(w * Mathf.PI)), 1.7f) - 0.02f; line.Add(new Vector2(x, h)); foam.Add(new Vector2(x, h)); } var under = foam.Select((p, i) => new Vector2(p.x, p.y - 0.045f - 0.02f * Mathf.Sin(i * 1.3f))).Reverse();
                    var at = c + V(0, 0, z); Board(k % 2 == 0 ? "sign blue" : "band blue", "board", at, Quaternion.identity, line, 0.022f); Board("sign cream", "sign cream", at + V(0, 0, 0.0145f), Quaternion.identity, foam.AsEnumerable().Reverse().Concat(under.Reverse()).ToList(), 0.007f, 0);
                }
                Cog("redpaint", c + V(2.14f, 0.36f, 0), Vector3.right, 0.27f, 0.04f, 5, 0); Tube("steel", new[] { c + V(1.9f, 0.36f, 0), c + V(2.2f, 0.36f, 0) }, 0.02f, 8, 0); Tube("wood", new[] { c + V(2.14f, 0.57f, 0.02f), c + V(2.32f, 0.57f, 0.02f) }, 0.018f, 8, 0);
                foreach (var (kind, x, z, yaw, size) in new[] { (0, -1.05f, -0.24f, 8f, 0.92f), (2, 0.2f, 0f, -14f, 0.92f), (1, 1.2f, -0.24f, 4f, 0.92f) }) using (Track("swimmer")) Put(suits[kind] + "_Head", c + V(x, 0.42f, z), yaw, size); Solid("Sea", c + V(0, 0.4f, 0), V(4.3f, 0.8f, 1.3f));
                // Their sky leans against the wall.
                var sun = new List<Vector2>(); for (int i = 0; i < 32; i++) { float a = i * Mathf.PI / 16, r = i % 2 == 0 ? 0.62f : 0.47f; sun.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r); } var tilt = Quaternion.Euler(-9, 0, 0); var hang = V(8.7f, y + 0.63f, 38.18f); Board("sign gold", "board", hang, tilt, sun, 0.02f); var face = new List<Vector2>(); for (int i = 0; i < 26; i++) { float a = i * Mathf.PI / 13; face.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.38f); } Board("yellow", "board", hang + tilt * V(0, 0, 0.018f), tilt, face, 0.016f);
                foreach (var s in new[] { -1, 1 }) Lathe("black", hang + tilt * V(s * 0.13f, 0.08f, 0.024f), tilt * Vector3.forward, Line(0, 0.034f, 0.006f, 0.034f, 0.006f, 0), 14, 0); Tube("black", Enumerable.Range(0, 9).Select(i => { float a = Mathf.Lerp(200, 340, i / 8f) * Mathf.Deg2Rad; return hang + tilt * V(Mathf.Cos(a) * 0.23f, Mathf.Sin(a) * 0.23f, 0.028f); }).ToArray(), 0.012f, 6, 0, 0);
                var cloud = new List<Vector2>(); foreach (var (x, h, r, a0, a1) in new[] { (0.52f, 0.14f, 0.2f, -70f, 100f), (0.18f, 0.27f, 0.26f, 20f, 150f), (-0.24f, 0.24f, 0.24f, 40f, 175f), (-0.55f, 0.12f, 0.19f, 85f, 255f) }) for (int i = 0; i <= 7; i++) { float a = Mathf.Lerp(a0, a1, i / 7f) * Mathf.Deg2Rad; cloud.Add(new Vector2(x + Mathf.Cos(a) * r, Mathf.Max(-0.06f, h + Mathf.Sin(a) * r))); } var lean2 = Quaternion.Euler(-8, 0, 0); Board("sign cream", "board", V(10.0f, y + 0.07f, 38.22f), lean2, cloud, 0.02f);
            }

            // Where it was all kept going: a bench, tools on the wall, and a lamp over it.
            {
                Table(-7.47f, 41.4f, 2.1f, 0.78f, 0.86f, "bench", true, 90, y); Beam("wall ply", V(-7.866f, y + 1.52f, 41.4f), V(0.03f, 0.86f, 1.9f)); Put("bench_vice_01", V(-7.36f, y + 0.86f, 40.62f), 90, 1); Put("metal_toolbox", V(-7.62f, y + 0.86f, 41.9f), 82, 1); Put("industrial_pipe_lamp", V(-7.66f, y + 0.86f, 41.28f), 64, 1); Put("Drill_01", V(-7.42f, y + 0.86f, 42.26f), 30, 1); Put("oil_tin", V(-7.7f, y + 0.86f, 40.95f), 20, 1); Put("small_oil_can_01", V(-7.36f, y + 0.86f, 41.06f), 130, 1);
                foreach (var (n, z, h) in new[] { ("adjustable_wrench", 40.72f, 1.66f), ("pipe_wrench", 40.98f, 1.62f), ("crowbar_01", 41.28f, 1.56f), ("bolt_cutters_01", 41.62f, 1.5f), ("sledgehammer_01", 42.02f, 1.58f) }) { OnWall(n, -7.849f, y + h, z, 90); Tube("iron", new[] { V(-7.852f, y + h + 0.05f, z - 0.03f), V(-7.815f, y + h + 0.05f, z - 0.03f) }, 0.006f, 5, 0, 0); } P("folding_wooden_stool", -6.78f, 41.3f, 82, y); P("metal_tool_chest", -7.64f, 43.1f, 90, y); Beam("board", V(-6.75f, y + 0.02f, 41.4f), V(0.9f, 0.03f, 2f));
                var l = Make("Bench lamp", V(-7.56f, y + 1.16f, 41.28f), V(0.75f, -1, 0.15f), Lamp.Kind.Main, Styles.Lamp, 3.4f, 5, 100, false, 0, V(0, -0.01f, 0), V(0.05f, 0.05f, 0.05f), "lamp on");
            }

            // Painted scenery on a cart: a wood at night on one side, a house on the other.
            using (Track("scenery cart"))
            {
                var c = V(-4.6f, y, 43.5f); foreach (var s in new[] { -1, 1 }) { Beam("board", c + V(s * 0.4f, 0.17f, 0), V(0.07f, 0.1f, 2.5f)); foreach (float z in new[] { -1.05f, 1.05f }) Lathe("iron", c + V(s * 0.4f - 0.02f, 0.065f, z), Vector3.right, Line(0, 0, 0, 0.055f, 0.006f, 0.065f, 0.034f, 0.065f, 0.04f, 0.055f, 0.04f, 0), 16); }
                foreach (float z in new[] { -1.05f, 0, 1.05f }) { Beam("board", c + V(0, 0.17f, z), V(0.87f, 0.08f, 0.08f)); foreach (var s in new[] { -1, 1 }) Beam("board", c + V(s * 0.12f, 1.0f, z), V(0.05f, 1.66f, 0.07f), Quaternion.Euler(0, 0, s * 9f)); } Beam("board", c + V(0, 1.8f, 0), V(0.08f, 0.08f, 2.3f));
                List<Vector2> Of(params float[] n) => Line(n).ToList(); List<Vector2> Round(float x, float h, float r) => Enumerable.Range(0, 26).Select(i => new Vector2(x + Mathf.Cos(i * Mathf.PI / 13) * r, h + Mathf.Sin(i * Mathf.PI / 13) * r)).ToList();
                foreach (var s in new[] { -1, 1 })
                {
                    var q = Quaternion.Euler(-9, s * 90, 0); var o = c + V(s * 0.42f, 0.22f, 0); Vector3 At(float z) => o + q * V(0, 0, z);
                    if (s > 0)
                    {
                        Board("sign blue", "board", At(0), q, Of(-1.12f, 0, 1.12f, 0, 1.12f, 1.62f, -1.12f, 1.62f), 0.024f); Board("sign cream", "sign cream", At(0.018f), q, Round(0.62f, 1.26f, 0.2f), 0.012f, 0);
                        foreach (var (x, h, w, z) in new[] { (-0.72f, 1.42f, 0.62f, 0.02f), (0.05f, 1.2f, 0.56f, 0.02f), (0.78f, 0.92f, 0.5f, 0.02f), (-0.28f, 0.8f, 0.46f, 0.04f) }) { var tree = new List<Vector2> { new Vector2(x - 0.045f, 0.02f), new Vector2(x + 0.045f, 0.02f), new Vector2(x + 0.045f, h * 0.18f) }; for (int i = 0; i < 4; i++) { float b = h * (0.18f + i * 0.2f), g = w * (0.5f - i * 0.105f); tree.Add(new Vector2(x + g, b)); tree.Add(new Vector2(x + g * 0.42f, b + h * 0.19f)); } tree.Add(new Vector2(x, h)); for (int i = 3; i >= 0; i--) { float b = h * (0.18f + i * 0.2f), g = w * (0.5f - i * 0.105f); tree.Add(new Vector2(x - g * 0.42f, b + h * 0.19f)); tree.Add(new Vector2(x - g, b)); } tree.Add(new Vector2(x - 0.045f, h * 0.18f)); Board("sign green", "board", At(z), q, tree, 0.016f, 0); }
                    }
                    else
                    {
                        Board("sign cream", "board", At(0), q, Of(-0.95f, 0, 0.95f, 0, 0.95f, 1.02f, 0, 1.6f, -0.95f, 1.02f), 0.024f); Board("card red", "board", At(0.02f), q, Of(-1.08f, 0.98f, -0.98f, 0.9f, 0, 1.5f, 0.98f, 0.9f, 1.08f, 0.98f, 0, 1.66f), 0.018f, 0); Board("sign green", "board", At(0.018f), q, Of(-0.2f, 0, 0.2f, 0, 0.2f, 0.74f, -0.2f, 0.74f), 0.014f, 0); Beam("yellow", o + q * V(0.13f, 0.36f, 0.032f), V(0.035f, 0.035f, 0.012f), q, 0);
                        foreach (float x in new[] { -0.6f, 0.6f }) { Board("sign blue", "board", At(0.018f), q, Of(x - 0.2f, 0.34f, x + 0.2f, 0.34f, x + 0.2f, 0.76f, x - 0.2f, 0.76f), 0.012f, 0); Beam("sign gold", o + q * V(x, 0.55f, 0.03f), V(0.03f, 0.42f, 0.008f), q, 0); Beam("sign gold", o + q * V(x, 0.55f, 0.03f), V(0.4f, 0.03f, 0.008f), q, 0); }
                    }
                }
                Solid("Scenery", c + V(0, 0.95f, 0), V(1.0f, 1.9f, 2.5f));
            }
            // Backdrops of the last shows, rolled up on two trestles.
            using (Track("backdrops"))
            {
                var c = V(6.6f, y, 43.5f); foreach (float x in new[] { -1.0f, 1.0f }) { Beam("board", c + V(x, 0.56f, 0), V(0.09f, 0.09f, 0.95f)); foreach (var s in new[] { -1, 1 }) { Beam("board", c + V(x, 0.27f, s * 0.36f), V(0.07f, 0.56f, 0.07f), Quaternion.Euler(-s * 8, 0, 0)); Beam("board", c + V(x, 0.76f, s * 0.44f), V(0.06f, 0.34f, 0.05f)); } Beam("board", c + V(x, 0.2f, 0), V(0.04f, 0.07f, 0.78f)); }
                foreach (var (look, h, z, r, shift) in new[] { ("cloth white", 0.735f, -0.27f, 0.13f, 0.05f), ("cloth red", 0.725f, 0.0f, 0.12f, -0.08f), ("cloth blue", 0.735f, 0.265f, 0.13f, 0.1f), ("cloth green", 0.935f, -0.135f, 0.11f, -0.04f), ("cloth white", 0.94f, 0.13f, 0.115f, 0.07f) })
                {
                    var o = c + V(shift - 1.5f, h, z); Lathe(look, o, Vector3.right, Line(0, 0.034f, 0.004f, r * 0.45f, 0, r * 0.5f, 0.006f, r * 0.75f, 0, r * 0.8f, 0, r, 3f, r, 3f, r * 0.8f, 2.994f, r * 0.75f, 3f, r * 0.5f, 2.996f, r * 0.45f, 3f, 0.034f), 26); Tube("wood", new[] { o - V(0.07f, 0, 0), o + V(3.07f, 0, 0) }, 0.034f, 12, 0); foreach (float x in new[] { 0.5f, 1.55f, 2.5f }) Lathe("rope", o + V(x, 0, 0), Vector3.right, Line(0, r - 0.002f, 0.004f, r + 0.008f, 0.016f, r + 0.008f, 0.02f, r - 0.002f), 24, 0); Beam("paper", o + V(-0.012f, -r * 0.55f, 0), V(0.002f, 0.07f, 0.045f), Quaternion.Euler(12, 0, 0), 0);
                }
                Solid("Backdrops", c + V(0, 0.55f, 0), V(3.15f, 1.1f, 0.95f));
            }
            // Rope, hung up on the columns.
            foreach (var (x, z, side) in new[] { (4.6f, 45.6f, -1), (8.6f, 41.4f, 1), (-4.6f, 41.4f, -1) }) using (Track("rope coil"))
            {
                var o = V(x, y + 1.36f, z + side * 0.115f); Tube("iron", new[] { o - V(0, 0, side * 0.03f), o + V(0, 0, side * 0.1f), o + V(0, 0.05f, side * 0.115f) }, 0.009f, 7, 0.02f, 0); for (int k = 0; k < 5; k++) { float r = 0.15f + D_(k * 13 + 3) * 0.012f, sag = 0.045f + 0.01f * (k % 3); Tube("rope", Enumerable.Range(0, 23).Select(i => { float a = i * Mathf.PI * 2 / 22; return o + V(Mathf.Sin(a) * r * 0.82f, 0.012f - r - sag / 2 + Mathf.Cos(a) * (r + sag / 2), side * (0.02f + k * 0.017f)); }).ToArray(), 0.0105f, 6, 0, 0); } Tube("rope", new[] { o + V(-0.05f, -0.16f, side * 0.1f), o + V(0.06f, -0.17f, side * 0.105f), o + V(0.03f, -0.42f, side * 0.08f) }, 0.0105f, 6, 0.03f, 0);
            }

            // Pipes, cables and what else a cellar collects.
            foreach (var (h, z, r, look) in new[] { (-0.62f, 38.16f, 0.055f, "pipe"), (-0.79f, 38.14f, 0.035f, "rust") }) foreach (var (a, b) in new[] { (-7.98f, -1.5f), (1.5f, 11.98f) }) { Tube(look, new[] { V(a, h, z), V(b, h, z) }, r, 10, 0.1f, 1, true); for (float x = a + 0.9f; x < b; x += 2.4f) Clamp(V(x, h, z), V(x, h, 38.0f)); }
            Tube("pipe", new[] { V(1.5f, -0.62f, 38.16f), V(1.5f, y + 0.02f, 38.16f) }, 0.055f, 10, 0); Tube("pipe", new[] { V(-1.5f, -0.62f, 38.16f), V(-1.5f, y + 0.02f, 38.16f) }, 0.055f, 10, 0); Wheel("redpaint", V(1.5f, y + 1.15f, 38.3f), Vector3.forward, 0.13f); Tube("iron", new[] { V(1.5f, y + 1.15f, 38.16f), V(1.5f, y + 1.15f, 38.3f) }, 0.018f, 8, 0);
            P("utility_box_02", 10.2f, 48.62f, 180, y); Tube("iron", new[] { V(10.2f, y + 1.1f, 48.84f), V(10.2f, top, 48.84f) }, 0.022f, 8, 0); P("old_military_compressor", 11.2f, 46.9f, 0, y); P("portable_generator", 8.6f, 48.5f, 0, y); P("Barrel_01", -7.55f, 47.0f, 0, y); P("Barrel_02", -6.94f, 47.1f, 40, y); P("wooden_crate_02", -7.5f, 39.2f, 6, y); P("wooden_military_crate", -5.6f, 38.6f, 2, y); P("ladder_sectioned_01", 11.745f, 45.6f, 270, y, 1.05f);
            foreach (var (x, z, sx, sz) in new[] { (0f, 44.74f, 2.7f, 0.09f), (0f, 47.26f, 2.7f, 0.09f), (-1.3f, 46f, 0.09f, 2.43f), (1.3f, 46f, 0.09f, 2.43f) }) Beam("yellow", V(x, y + 0.004f, z), V(sx, 0.012f, sz), null, 0);

            // One pool of gold over every place where somebody worked, and the red lamps when the power is gone.
            Cage(-6.3f, 41.2f, top, 9, 90); Cage(-3.4f, 46.7f, top, 9); Cage(5.6f, 47.0f, top, 8, 0, false); Cage(5.4f, 40.4f, top, 8); Cage(9.6f, 43.4f, top, 7, 90, false, 0.5f);
            Sconce(9.9f, -0.9f, 48.848f, 180, 5f); Red(-7.85f, -0.95f, 43.8f, 90, 6); Red(11.85f, -0.95f, 41.4f, 270, 6); Red(-2.4f, -1.15f, 38.15f, 0, 5);
            // The cellar at the foot of the stairs.
            Tubes(13f, -0.5f, 38.95f, false, 5, false, 0.35f, Lamp.Kind.Main, -0.3f); Red(13f, -0.95f, 39.85f, 180, 5); Red(13.85f, -0.7f, 35.2f, 270, 4);
        }
        /// <summary>The same small difference every time.</summary>
        static float D_(int i) => Mathf.Repeat(Mathf.Sin(i * 12.9898f) * 43758.547f, 1) * 2 - 1;
    }
}
