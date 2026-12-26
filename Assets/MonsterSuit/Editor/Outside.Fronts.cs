using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What makes a wall a building: lamps on bent pipes, doors with steps, gutters, vents, fire ladders, painted names, and a few windows where somebody forgot the light.</summary>
    public static partial class Outside
    {
        // ---------- parts for a wall. O points away from it ----------

        static Vector3 Right(Vector3 o) => Vector3.Cross(Vector3.up, -o);

        /// <summary>A lamp on a bent pipe. At is where the pipe leaves the wall. Power 0: it has been dead for years.</summary>
        static void Goose(Vector3 at, Vector3 o, float power = 15, float broken = 0, float reach = 0.75f, bool fog = true, float range = 10)
        {
            var head = at + o * reach; Vector3 up = Vector3.up; Lathe("iron", at, o, Line(0, 0.075f, 0.018f, 0.075f, 0.035f, 0.03f), 12, 0);
            Tube("iron", new[] { at, at + o * 0.14f + up * 0.02f, at + o * 0.26f + up * 0.34f, at + o * reach * 0.86f + up * 0.4f, head + up * 0.1f }, 0.017f, 8, 0.13f, 0);
            Lathe("black", head + up * 0.13f, Vector3.down, Line(0, 0, 0, 0.035f, 0.045f, 0.05f, 0.075f, 0.12f, 0.13f, 0.19f, 0.16f, 0.205f, 0.165f, 0.195f, 0.13f, 0.165f, 0.09f, 0.10f), 20, 0);
            if (power <= 0) { Lathe("night glass", head + up * 0.03f, Vector3.down, Line(0, 0.04f, 0.05f, 0.045f, 0.08f, 0), 10, 0); return; }
            Out(Shell.Make("Wall lamp", head - up * 0.03f, Vector3.down + o * 0.12f, Lamp.Kind.Always, Styles.Lamp, power, range, 148, false, broken, V(0, 0.01f, 0), V(0.2f, 0.03f, 0.2f), "lamp on", fog));
        }

        /// <summary>A door for people, on two steps. At is on the ground in front of the wall.</summary>
        static void Entrance(Vector3 at, Vector3 o, string look, Vector3 room, bool roof = true, bool steps = true)
        {
            var r = Right(o); var turn = Quaternion.LookRotation(-o); float up = steps ? 0.34f : 0.04f; Vector3 P(float x, float y, float z) => at + r * x + Vector3.up * y + o * z;
            if (steps) { Beam("wall slab", P(0, 0.07f, 0.55f), V(1.7f, 0.24f, 1.1f), turn, 1, room); Beam("wall slab", P(0, 0.24f, 0.36f), V(1.5f, 0.2f, 0.72f), turn, 1, room); foreach (var s in new[] { -1 }) Tube("rust", new[] { P(s * 0.72f, 0.05f, 0.95f), P(s * 0.72f, 1.05f, 0.95f), P(s * 0.72f, 1.25f, 0.08f) }, 0.022f, 7, 0.12f, 0); }
            else Beam("wall slab", P(0, 0.0f, 0.2f), V(1.3f, 0.09f, 0.42f), turn, 0, room);
            Beam(look, P(0, up + 1.02f, 0.03f), V(0.94f, 2.04f, 0.05f), turn, 0, room); foreach (var s in new[] { -1, 1 }) Beam("iron", P(s * 0.53f, up + 1.06f, 0.05f), V(0.13f, 2.16f, 0.14f), turn, 1, room); Beam("iron", P(0, up + 2.13f, 0.05f), V(1.2f, 0.13f, 0.14f), turn, 1, room);
            Beam("iron", P(0, up + 0.17f, 0.058f), V(0.88f, 0.26f, 0.012f), turn, 0, room); foreach (var y in new[] { 0.35f, 1.7f }) Beam("iron", P(-0.42f, up + y, 0.065f), V(0.09f, 0.13f, 0.03f), turn, 0, room); Beam("iron", P(0, up + 1.62f, 0.058f), V(0.44f, 0.5f, 0.014f), turn, 0, room); Face(Mat("night glass"), P(0, up + 1.62f, 0.067f), r * 0.36f, Vector3.up * 0.42f, room, 0);
            Beam("brass", P(0.38f, up + 1.02f, 0.07f), V(0.06f, 0.2f, 0.03f), turn, 0, room); Tube("brass", new[] { P(0.38f, up + 1.04f, 0.08f), P(0.38f, up + 1.04f, 0.13f), P(0.26f, up + 1.04f, 0.13f) }, 0.011f, 7, 0.02f, 0);
            if (roof) { Beam("rust", P(0, up + 2.52f, 0.46f), V(1.7f, 0.04f, 0.98f), turn * Quaternion.Euler(-14, 0, 0), 1, room); foreach (var s in new[] { -1, 1 }) Tube("iron", new[] { P(s * 0.72f, up + 2.02f, 0.02f), P(s * 0.72f, up + 2.4f, 0.8f) }, 0.018f, 6, 0, 0); }
        }

        /// <summary>Rain water: from the gutter down the wall, with clamps and a foot that points into the yard.</summary>
        static void Spout(Vector3 at, Vector3 o, float top, float off = 0.13f)
        {
            Vector3 P(float y, float z) => at + Vector3.up * y + o * z; Beam("rust", P(top - 0.32f, off + 0.05f), V(0.24f, 0.26f, 0.2f), Quaternion.LookRotation(-o), 0); Tube("rust", new[] { P(top, off + 0.16f), P(top - 0.24f, off + 0.05f), P(top - 0.5f, off), P(0.42f, off), P(0.16f, off + 0.2f) }, 0.055f, 9, 0.12f);
            for (float y = 1.1f; y < top - 0.7f; y += 1.9f) Beam("iron", P(y, off - 0.03f), V(0.17f, 0.05f, 0.15f), Quaternion.LookRotation(-o), 0);
        }

        /// <summary>A vent with slats.</summary>
        static void Louver(Vector3 c, Vector3 o, float w, float h, Vector3 room)
        {
            var r = Right(o); var turn = Quaternion.LookRotation(-o); Face(Mat("black"), c + o * 0.014f, r * w, Vector3.up * h, room, 0); foreach (var s in new[] { -1, 1 }) { Beam("iron", c + r * s * w / 2 + o * 0.05f, V(0.07f, h + 0.07f, 0.12f), turn, 0, room); Beam("iron", c + Vector3.up * s * h / 2 + o * 0.05f, V(w, 0.07f, 0.12f), turn, 0, room); }
            for (float y = -h / 2 + 0.1f; y < h / 2 - 0.04f; y += 0.12f) Beam("rust", c + Vector3.up * y + o * 0.05f, V(w - 0.04f, 0.014f, 0.12f), turn * Quaternion.Euler(38, 0, 0), 0, room);
        }

        /// <summary>A box that blew warm air out once: a fan behind a guard, on two brackets, with a pipe into the wall.</summary>
        static void Fan(Vector3 c, Vector3 o, Vector3 room)
        {
            var r = Right(o); var turn = Quaternion.LookRotation(-o); Beam("whitepaint", c + o * 0.3f, V(1.0f, 0.74f, 0.46f), turn, 1, room); foreach (var s in new[] { -1, 1 }) { Beam("iron", c + r * s * 0.36f + Vector3.down * 0.4f + o * 0.27f, V(0.05f, 0.05f, 0.54f), turn, 0, room); Tube("iron", new[] { c + r * s * 0.36f + Vector3.down * 0.76f + o * 0.02f, c + r * s * 0.36f + Vector3.down * 0.42f + o * 0.48f }, 0.016f, 5, 0, 0); }
            var f = c + r * -0.14f + o * 0.531f; Lathe("black", f, o, Line(0, 0, 0.004f, 0.27f), 24, 0); foreach (var q in new[] { 0.29f, 0.2f, 0.11f }) Lathe("iron", f + o * 0.02f, o, Line(-0.008f, q - 0.008f, 0, q, 0.008f, q - 0.008f), 24, 0); for (int i = 0; i < 4; i++) { var a = Quaternion.AngleAxis(i * 45, o) * r; Beam("iron", f + o * 0.02f, V(0.6f, 0.012f, 0.012f), Quaternion.LookRotation(o, Vector3.Cross(o, a)), 0, room); }
            for (int i = 0; i < 5; i++) { var a = Quaternion.AngleAxis(i * 72 + 20, o); Beam("rust", f + a * r * 0.13f + o * 0.008f, V(0.2f, 0.1f, 0.006f), Quaternion.LookRotation(o, a * Vector3.Cross(o, r)) * Quaternion.Euler(16, 0, 0), 0, room); } Tube("pipe", new[] { c + r * 0.42f + o * 0.2f + Vector3.down * 0.3f, c + r * 0.66f + o * 0.2f + Vector3.down * 0.3f, c + r * 0.66f + o * -0.02f + Vector3.down * 0.3f }, 0.035f, 8, 0.08f, 0);
        }

        /// <summary>The way down if it burns: a ladder in a cage. It ends too high, like all of them.</summary>
        static void Fire(Vector3 at, Vector3 o, float low, float top)
        {
            var r = Right(o); Vector3 P(float x, float y, float z) => at + r * x + Vector3.up * y + o * z; foreach (var s in new[] { -0.24f, 0.24f }) { Tube("rust", new[] { P(s, low, 0.22f), P(s, top + 0.9f, 0.22f), P(s, top + 0.95f, -0.35f) }, 0.022f, 7, 0.2f); for (float y = low + 0.3f; y < top; y += 2.4f) Beam("rust", P(s, y, 0.11f), V(0.04f, 0.04f, 0.22f), Quaternion.LookRotation(-o), 0); }
            for (float y = low + 0.15f; y < top + 0.4f; y += 0.3f) Tube("rust", new[] { P(-0.24f, y, 0.22f), P(0.24f, y, 0.22f) }, 0.013f, 5, 0, 0);
            var ring = Enumerable.Range(0, 9).Select(i => { float a = Mathf.Lerp(-10, 190, i / 8f) * Mathf.Deg2Rad; return V(Mathf.Cos(a) * 0.36f, 0, 0.3f + Mathf.Sin(a) * 0.5f); }).ToArray(); for (float y = low + 2.2f; y < top + 0.8f; y += 1.05f) Tube("rust", ring.Select(p => P(p.x, y, p.z)).ToArray(), 0.014f, 5, 0, 0); foreach (int i in new[] { 1, 4, 7 }) Tube("rust", new[] { P(ring[i].x, low + 2.2f, ring[i].z), P(ring[i].x, top + 0.75f, ring[i].z) }, 0.012f, 5, 0, 0);
        }

        /// <summary>The name of a firm on a board with an iron frame.</summary>
        static void Firm(string sign, Vector3 c, Vector3 o, float w, float h, Vector3 room)
        {
            var r = Right(o); var turn = Quaternion.LookRotation(-o); Beam("sign back", c + o * 0.1f, V(w + 0.04f, h + 0.04f, 0.05f), turn, 1, room); Face(Mat(sign), c + o * 0.127f, r * w, Vector3.up * h, room, 0, true); foreach (var s in new[] { -1, 1 }) { Beam("iron", c + Vector3.up * s * (h / 2 + 0.03f) + o * 0.1f, V(w + 0.14f, 0.07f, 0.09f), turn, 0, room); Beam("iron", c + r * s * (w / 2 + 0.03f) + o * 0.1f, V(0.07f, h + 0.1f, 0.09f), turn, 0, room); Beam("iron", c + r * s * w * 0.33f + o * 0.04f, V(0.06f, h * 0.5f, 0.09f), turn, 0, room); }
        }

        /// <summary>Paint on a wall that has seen a lot of rain. Big, so it is seen from far away.</summary>
        static void Ghost(string name, Vector3 c, Vector3 o, float w, float h, float fade = 0.85f)
        {
            int n = level.childCount; Decal(name, c, -o, w, h, 0, fade); var d = level.GetChild(n).GetComponent<UnityEngine.Rendering.Universal.DecalProjector>(); d.drawDistance = 120f; d.fadeScale = 0.9f; d.renderingLayerMask = Map.Outdoors;
        }

        static void Pipes(Vector3 at, Vector3 o, float along, float top, Vector3 room)
        {
            // Two thin pipes that come out of a box, climb the wall and run away along it.
            var r = Right(o); var turn = Quaternion.LookRotation(-o); Put("power_box_01", at + Vector3.up * 1.45f, Quaternion.LookRotation(o), Vector3.one, false, At.Back); foreach (var k in new[] { 0, 1 }) { float x = -0.08f + k * 0.16f, y = top - k * 0.14f; Tube("iron", new[] { at + r * x + Vector3.up * 1.68f + o * 0.06f, at + r * x + Vector3.up * y + o * 0.06f, at + r * (along + x) + Vector3.up * y + o * 0.06f }, 0.017f, 6, 0.08f, 0); } for (float a = 1.2f; a < Mathf.Abs(along); a += 1.8f) Beam("iron", at + r * a * Mathf.Sign(along) + Vector3.up * (top - 0.07f) + o * 0.04f, V(0.03f, 0.24f, 0.08f), turn, 0, room);
        }

        // ---------- the windows with a light ----------

        /// <summary>Which window of which hall burns: the seed of the hall, the bay, the row, and what is behind it.</summary>
        static readonly Dictionary<(int, int, int), string> late = new Dictionary<(int, int, int), string> { { (7, 4, 1), "Lit_Someone" }, { (7, 6, 0), "Lit_Suits" }, { (13, 3, 1), "Lit_Heads" }, { (5, 1, 0), "Lit_Suits" }, { (11, 2, 0), "Lit_Heads" } };

        // ---------- the street ----------

        /// <summary>Everything that hangs, leans and burns on the first row of halls and at the gate.</summary>
        static void Fronts()
        {
            using var track_ = Track("house front"); Vector3 east = V(-1, 0, 0), west = V(1, 0, 0), south = V(0, 0, -1);
            // East: the hall with the board of the employees of the year.
            {
                const float x = 3f; var room = V(x - 3, 2, -62); Gutter(x, -1, -78, -46, 8.02f); foreach (var z in new[] { -78 + 5.33f, -46 - 5.33f }) Spout(V(x - 0.22f, 0, z), east, 8f, 0.1f); Entrance(V(x, 0, -60.2f), east, "redpaint", room); Goose(V(x, 4.25f, -64.7f), east, 13, 0.5f); Louver(V(x, 2.6f, -70f), east, 1.6f, 1.0f, room); Louver(V(x, 2.6f, -72.4f), east, 1.6f, 1.0f, room); Fan(V(x, 2.5f, -51.2f), east, room); Pipes(V(x, 0, -56.8f), east, 4.4f, 3.4f, room); Face(Mat("Poster_Smile"), V(x - 0.02f, 1.75f, -58.2f), V(0, 0, -0.62f), V(0, 0.87f, 0), room, 0, true);
                // The end of the hall looks at whoever comes up the street.
                var back = V(14, 2, -81); Louver(V(8.2f, 6.2f, -78f), south, 2.0f, 1.3f, back); Louver(V(12.4f, 6.2f, -78f), south, 2.0f, 1.3f, back); Spout(V(4.4f, 0, -78f), south, 8f, 0.1f); Fire(V(16.4f, 0, -78f), south, 2.4f, 8.4f); Ghost("Ghost_No", V(9.6f, 4.3f, -78.05f), south, 10.5f, 2.2f, 0.75f);
            }
            // East: old brick with a saw roof. Eyes.
            {
                const float x = 2.4f; var room = V(x - 3, 2, -103); Gutter(x, -1, -120, -86, 7.22f); foreach (int i in new[] { 1, 4, 6 }) Spout(V(x - 0.22f, 0, -120 + i * 4.857f + 0.34f), east, 7.2f, 0.02f); Goose(V(x, 4.4f, -93.3f), east, 15); Entrance(V(x, 0, -98.15f), east, "sign green", room, true); Firm("Firm_Eyes", V(x, 5.55f, -93.3f), east, 4.2f, 1.3f, room); Fan(V(x, 1.35f, -106.5f), east, room); Pipes(V(x, 0, -89.6f), east, -2.4f, 3.5f, room);
                var back = V(12, 2, -123); Louver(V(6.4f, 5.2f, -120f), south, 1.8f, 1.2f, back); Spout(V(3.2f, 0, -120f), south, 7f, 0.1f); Louver(V(9.4f, 5.2f, -120f), south, 1.8f, 1.2f, back);
            }
            // East: the tall one. Its bare side is the first thing one sees of the street, so somebody painted it.
            {
                const float x = 4.5f; var room = V(x - 3, 2, -171); Gutter(x, -1, -192, -150, 10.2f); foreach (int i in new[] { 0, 3, 7 }) Spout(V(x - 0.22f, 0, -192 + i * 5.25f + 0.36f), east, 10.2f, 0.02f); Goose(V(x, 4.4f, -184.1f), east, 16); Firm("Firm_Teeth", V(x, 4.98f, -178.9f), east, 3.4f, 1.06f, room); Entrance(V(x, 0, -181.5f), east, "wood", room, false); Fire(V(x, 0, -163.12f), east, 2.5f, 10.4f); Fan(V(x, 4.5f, -168.4f), east, room); Pipes(V(x, 0, -187.4f), east, -3.4f, 4.45f, room);
                Ghost("Ghost_Body", V(15.2f, 5.6f, -192.05f), south, 17f, 7.6f, 0.9f); foreach (var u in new[] { 9.4f, 15.2f, 21f }) Goose(V(u, 10.05f, -192f), south, u > 20 ? 0 : 26, u > 10 ? 0 : 0.35f, 1.5f, false, 13); Spout(V(5.2f, 0, -192f), south, 10f, 0.1f);
                // A water tank on the roof, for the outline against the moon.
                Tank(V(13f, 10.15f, -176f)); Cowl(V(8.4f, 10.15f, -160f)); Cowl(V(10.6f, 10.15f, -161f)); Cowl(V(8.8f, 10.15f, -186f));
            }
            // West: old brick, a saw roof, foam.
            {
                const float x = -20.6f; var room = V(x + 3, 2, -66); Gutter(x, 1, -84, -48, 7.62f); foreach (int i in new[] { 1, 5 }) Spout(V(x + 0.22f, 0, -84 + i * 5.143f + 0.34f), west, 7.6f, 0.02f); Goose(V(x, 4.4f, -66f), west, 16, 0.15f); Firm("Firm_Foam", V(x, 5.45f, -66f), west, 4.2f, 1.3f, room); Entrance(V(x, 0, -71.15f), west, "sign blue", room); Fan(V(x, 1.35f, -58.3f), west, room); Pipes(V(x, 0, -62.6f), west, 2.2f, 3.6f, room);
                Louver(V(-26, 5.2f, -84f), south, 1.8f, 1.2f, V(-26, 2, -87));
            }
            // West: sheet iron. Nobody there any more.
            {
                const float x = -21.5f; var room = V(x + 3, 2, -104); Gutter(x, 1, -116, -92, 6.02f); Spout(V(x + 0.22f, 0, -92 - 4.8f), west, 6f, 0.1f); Goose(V(x, 4.3f, -108.8f), west, 0); Firm("Firm_Let", V(x, 2.6f, -103.9f), west, 2.4f, 1.5f, room); Louver(V(x, 3.4f, -99.2f), west, 1.5f, 1.0f, room); Louver(V(x, 3.4f, -96.8f), west, 1.5f, 1.0f, room); Entrance(V(x, 0, -94.2f), west, "redpaint", room, false, false);
            }
            // West: concrete, two floors. Zippers.
            {
                const float x = -22f; var room = V(x + 3, 2, -172); Gutter(x, 1, -194, -150, 11.2f); foreach (int i in new[] { 0, 4, 8 }) Spout(V(x + 0.22f, 0, -194 + i * 4.889f + 0.36f), west, 11.2f, 0.02f); Goose(V(x, 4.4f, -162.2f), west, 15, 0.6f); Firm("Firm_Zip", V(x, 4.62f, -176.9f), west, 7.6f, 0.95f, room); Entrance(V(x, 0, -167.1f), west, "sign cream", room); Fire(V(x, 0, -159.77f), west, 2.5f, 11.4f); Fan(V(x, 4.55f, -186.7f), west, room); Pipes(V(x, 0, -157.3f), west, 3.2f, 4.5f, room);
                Ghost("Ghost_Six", V(-28.5f, 6.4f, -194.05f), south, 6.5f, 6.5f, 0.7f); Cowl(V(-25, 11.15f, -170f)); Cowl(V(-27f, 11.15f, -171f)); Tank(V(-31f, 11.15f, -184f)); Spout(V(-23f, 0, -194f), south, 11f, 0.1f);
            }
            // The gate: two lamps on its piers and one over the name, so the way in is the brightest thing in the street.
            foreach (var s in new[] { -1, 1 }) Goose(V(-9 + s * 2.95f, 3.35f, -36.41f), south, s < 0 ? 17 : 15, s < 0 ? 0f : 0.45f, 0.6f); foreach (var s in new[] { -1, 1 }) Goose(V(-9 + s * 1.3f, 5.95f, -36.04f), south, 9, 0, 0.7f, false, 5); Louver(V(3.8f, 2.9f, -36.15f), south, 0.9f, 0.6f, V(3.8f, 2, -40)); Face(Mat("Poster_Sunday"), V(-4.35f, 1.8f, -36.17f), V(0.78f, 0, 0), V(0, 1.1f, 0), V(-4, 2, -40), 0, true); Face(Mat("Poster_Family"), V(-14.95f, 1.8f, -36.17f), V(0.78f, 0, 0), V(0, 1.1f, 0), V(-15, 2, -40), 0, true);
        }
        static void Gutter(float x, float q, float z0, float z1, float y) { Tube("rust", new[] { V(x + q * 0.3f, y, z0 - 0.1f), V(x + q * 0.3f, y, z1 + 0.1f) }, 0.075f, 8, 0); }
        /// <summary>A water tank on legs.</summary>
        static void Tank(Vector3 at)
        {
            foreach (var a in new[] { -0.95f, 0.95f }) foreach (var b in new[] { -0.95f, 0.95f }) Girder("rust", at + V(a, 0, b), at + V(a * 0.92f, 2.1f, b * 0.92f), 0.14f, 0.12f); foreach (var s in new[] { -0.95f, 0.95f }) { Tube("rust", new[] { at + V(-0.95f, 0.2f, s), at + V(0.9f, 1.9f, s) }, 0.025f, 5, 0, 0); Tube("rust", new[] { at + V(s, 0.2f, 0.95f), at + V(s, 1.9f, -0.9f) }, 0.025f, 5, 0, 0); }
            Beam("board", at + V(0, 2.14f, 0), V(2.7f, 0.09f, 2.7f)); Lathe("bench", at + V(0, 2.18f, 0), Vector3.up, Line(0, 0, 0, 1.22f, 2.3f, 1.14f, 2.3f, 0), 26); foreach (var y in new[] { 0.25f, 0.95f, 1.65f, 2.15f }) Lathe("iron", at + V(0, 2.18f + y, 0), Vector3.up, Line(-0.03f, 1.12f, -0.03f, 1.245f - y * 0.035f, 0.03f, 1.245f - y * 0.035f, 0.03f, 1.12f), 26, 0); Lathe("roof felt", at + V(0, 4.46f, 0), Vector3.up, Line(0, 1.32f, 0.06f, 1.32f, 0.85f, 0.08f, 0.95f, 0.08f, 1.0f, 0), 26); Tube("pipe", new[] { at + V(0, 2.2f, 0), at + V(0, -0.1f, 0) }, 0.06f, 8, 0, 0);
        }
        /// <summary>A mushroom of sheet iron that lets the bad air out.</summary>
        static void Cowl(Vector3 at) { Lathe("pipe", at, Vector3.up, Line(-0.1f, 0.24f, 0.75f, 0.24f, 0.75f, 0), 16); Lathe("rust", at + V(0, 0.82f, 0), Vector3.up, Line(0, 0.2f, 0, 0.44f, 0.05f, 0.45f, 0.24f, 0.1f, 0.26f, 0), 18); for (int i = 0; i < 4; i++) { var a = Quaternion.Euler(0, i * 90 + 45, 0) * Vector3.right * 0.22f; Tube("iron", new[] { at + a + V(0, 0.7f, 0), at + a + V(0, 0.86f, 0) }, 0.012f, 5, 0, 0); } }
    }
}
