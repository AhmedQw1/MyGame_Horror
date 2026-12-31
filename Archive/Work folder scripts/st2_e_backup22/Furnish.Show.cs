using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;
using static MonsterSuit.EditorTools.Shell;

namespace MonsterSuit.EditorTools
{
    /// <summary>What stands in the rooms where the show was made, and the head everybody meets at.</summary>
    public static partial class Furnish
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Quaternion Turn(float y) => Quaternion.Euler(0, y, 0);

        /// <summary>A stage lamp in a black can, aimed at a point.</summary>
        static Lamp Beamer(Vector3 at, Vector3 aim, Color c, float power, float angle, bool shadow = true, Lamp.Kind kind = Lamp.Kind.Main, float up = 0.24f)
        {
            var d = (aim - at).normalized; up = (Art.Over(at.x, at.z, at.y + 0.15f, at.y + 3f) ?? at.y + up) - at.y + 0.02f; Lathe("black", at - d * 0.26f, d, Line(0, 0.02f, 0, 0.1f, 0.05f, 0.12f, 0.3f, 0.13f, 0.32f, 0.15f, 0.36f, 0.15f), 16); Lathe("black", at + d * 0.1f, -d, Line(0, 0.148f, 0.33f, 0.115f), 16, 0); Tube("iron", new[] { at - d * 0.05f, V(at.x, at.y + up, at.z) }, 0.012f, 6, 0, 0);
            var l = Make("Stage light", at, d, kind, c, power, 13f, angle, shadow, 0, Vector3.zero, new Vector3(0.2f, 0.2f, 0.02f), "lamp on"); l.transform.rotation = Quaternion.LookRotation(d); l.bulb.transform.rotation = l.transform.rotation; l.bulb.transform.position = at + d * 0.14f; return l;
        }

        // ---------- the head in the sewing hall ----------

        /// <summary>Big Merry. Five meters tall, no eyes yet, and his mouth is the way down.</summary>
        static void Merry()
        {
            var c = V(0, 2f, 5f); var size = V(5f, 6f, 3.6f); var q = Turn(180);
            bool Mouth(Vector3 u) => u.z > 0 && Sq(u.x / 0.4f) + Sq((u.y + 0.25f) / 0.25f) < 1; bool Eye(Vector3 u) => u.z > 0 && Sq((Mathf.Abs(u.x) - 0.36f) / 0.17f) + Sq((u.y - 0.42f) / 0.165f) < 1; bool Cut(Vector3 u) => Mouth(u) || Eye(u) || u.y < -0.72f; float Sq(float x) => x * x;
            Vector3 On(float x, float y, float off = 0) { var u = V(x, y, Mathf.Sqrt(Mathf.Max(0, 1 - x * x - y * y))); var n = V(u.x / size.x, u.y / size.y, u.z / size.z).normalized; return c + q * (Vector3.Scale(u, size / 2) + n * off); }
            Ball("merry", c, size, 84, 60, Cut, q); Ball("black", c, size * 0.965f, 60, 44, Cut, q, true, 0);
            void Loop(string look, float x, float y, float rx, float ry, float thick, float off = 0) { var p = new List<Vector3>(); for (int i = 0; i <= 44; i++) { float a = i * Mathf.PI * 2 / 44; p.Add(On(x + Mathf.Cos(a) * rx, y + Mathf.Sin(a) * ry, off)); } Tube(look, p, thick, 10, 0); }
            Loop("cloth red", 0, -0.25f, 0.4f, 0.25f, 0.15f); foreach (var s in new[] { -1, 1 }) Loop("merry light", s * 0.36f, 0.42f, 0.17f, 0.165f, 0.085f);
            // Teeth along the upper lip, cheeks, ears, a seam over the top and a collar that hides where he comes out of the floor.
            Solid("Merrys sign", V(-2.55f, 0.95f, 3.15f), V(1.4f, 1.9f, 0.14f), Quaternion.Euler(0, 12, 0));
            foreach (var s in new[] { -1, 1 }) { Ball("cloth red", On(s * 0.68f, -0.02f, -0.06f), V(0.85f, 0.7f, 0.34f), 20, 14, null, Turn(s * 38)); var ear = V(s * 1.72f, 4.55f, 5.15f); Ball("merry", ear, V(1.5f, 1.5f, 0.6f), 26, 18, null, Quaternion.Euler(0, 0, -s * 20)); Ball("merry light", ear + V(s * 0.03f, 0.04f, -0.12f), V(0.95f, 0.95f, 0.5f), 22, 14, null, Quaternion.Euler(0, 0, -s * 20)); }
            var seam = new List<Vector3>(); for (int i = 0; i <= 22; i++) { float a = Mathf.Lerp(0.62f, 2.2f, i / 22f); seam.Add(c + V(0, Mathf.Sin(a) * 3.01f, -Mathf.Cos(a) * 1.81f)); } Tube("leather", seam, 0.018f, 6, 0); for (int i = 1; i < 22; i += 2) Beam("leather", seam[i], V(0.26f, 0.022f, 0.03f), Quaternion.LookRotation(seam[i + 1 > 22 ? 22 : i + 1] - seam[i - 1]), 0);
            var collar = new List<Vector3>(); for (int i = 0; i <= 40; i++) { float a = i * Mathf.PI * 2 / 40, r = i % 2 == 0 ? 1.03f : 0.97f; collar.Add(V(Mathf.Cos(a) * 1.9f * r, 0.16f, 5f + Mathf.Sin(a) * 1.4f * r)); } Tube("cloth red", collar, 0.17f, 9, 0.12f);
            Beam("cloth red", V(0, 0.42f, 3.42f), V(1.3f, 0.12f, 0.7f), Quaternion.Euler(12, 0, 0));
            SolidBall("Merry", c, size, 28, 20, Cut, q); Solid("Rail", V(0, 1.2f, 3.6f), V(1.9f, 1.7f, 0.1f)).gameObject.layer = 2;
            Beamer(V(-3.1f, 5.7f, -0.2f), V(-0.2f, 2.7f, 3.8f), Styles.Lamp, 95, 62, true, Lamp.Kind.Main, 1.2f); Beamer(V(3.3f, 5.7f, -0.1f), V(0.4f, 2.3f, 3.8f), Styles.Lamp, 55, 62, false, Lamp.Kind.Main, 1.2f); Beamer(V(0, 5.9f, 1.1f), V(0, 1.6f, 3.4f), Styles.Emergency, 34, 74, false, Lamp.Kind.Emergency, 1f);
            Glow("Throat glow", V(0, 1.15f, 4.3f), new Color(1f, 0.13f, 0.08f), 1.5f, 4.4f, Lamp.Kind.Always);
        }

        // ---------- the theater ----------

        public static IEnumerable<Vector3> Seats() { foreach (var z in new[] { 32.55f, 33.85f, 35.15f, 36.45f, 37.75f }) foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 6; i++) yield return V(s * (1.45f + i * 0.86f), 0, z); }
        /// <summary>Loose chairs next to the side aisles.</summary>
        public static IEnumerable<Vector3> SideSeats() { foreach (var z in new[] { 32.8f, 34.1f, 35.4f, 36.7f, 38f }) foreach (var s in new[] { -1, 1 }) yield return V(s * 9.6f, 0, z); }
        static void Theater()
        {
            foreach (var p in Seats())
            {
                using (Track("seat")) { foreach (var s in new[] { -1, 1 }) { Beam("wood", p + V(s * 0.4f, 0.32f, -0.02f), V(0.05f, 0.64f, 0.46f)); Beam("wood", p + V(s * 0.4f, 0.66f, 0f), V(0.08f, 0.045f, 0.5f)); } Beam("cloth red", p + V(0, 0.42f, 0.05f), V(0.72f, 0.13f, 0.48f)); Beam("cloth red", p + V(0, 0.78f, -0.2f), V(0.72f, 0.66f, 0.11f), Quaternion.Euler(-9, 0, 0)); Beam("wood", p + V(0, 0.76f, -0.27f), V(0.76f, 0.72f, 0.03f), Quaternion.Euler(-9, 0, 0)); }
            }
            foreach (var z in new[] { 32.55f, 33.85f, 35.15f, 36.45f, 37.75f }) foreach (var s in new[] { -1, 1 }) Solid("Seats", V(s * 3.6f, 0.5f, z - 0.04f), V(5.1f, 1f, 0.55f));
            Beam("cloth red", V(0, 0.006f, 34.9f), V(1.5f, 0.012f, 11.2f), null, 0); foreach (var s in new[] { -1, 1 }) Beam("cloth red", V(s * 7.75f, 0.006f, 34.2f), V(1.9f, 0.012f, 9.8f), null, 0);
            foreach (var x in new[] { -4.4f, 4.4f }) Hang(x, 35.4f, 8f, 3.6f, 30, true, x > 0 ? 0.3f : 0); foreach (var x in new[] { -2.4f, 2.4f }) Hang(x, 30.6f, 3.85f, 1.36f, 8, false, x > 0 ? 0.6f : 0);
            Red(-11.85f, 3.2f, 38.4f, 90, 9); Red(11.35f, 4.4f, 40.85f, 180, 9); Red(-2.2f, 2.9f, 29.15f, 0, 7); Sign("Sign_Exit", -11.83f, 2.62f, 35f, 90, 0.9f, 0.34f);
            foreach (var (n, x, z, yaw) in new[] { ("Poster_Still", -11.84f, 32.9f, 90f), ("Poster_Family", -11.84f, 37f, 90f) }) Sign(n, x, 1.75f, z, yaw, 0.85f, 1.2f);
            foreach (var p in SideSeats()) { P("plastic_monobloc_chair_01", p.x, p.z, p.x < 0 ? 12 : -12); }
            // The balcony, where nobody has sat for a long time.
            foreach (var x in new[] { -8.6f, -7.4f, 3.2f, 4.4f, 5.6f, 7.4f }) P("plastic_monobloc_chair_01", x, 31.1f, x * 7 % 24, 4); P("cardboard_box_01", 8.9f, 29.7f, 20, 4); P("projector_screen", -10.6f, 29.9f, 20, 4); Tubes(6.5f, 6.4f, 30.2f, false, 6, false, 0.5f, Lamp.Kind.Main, 8f); Red(-11.85f, 6.2f, 29.6f, 90, 6);
        }

        static void Stage()
        {
            foreach (var (x, tx) in new[] { (-5f, -2f), (5f, 2f) }) Beamer(V(x, 7.36f, 43.6f), V(tx, 1f, 45.2f), Styles.Lamp, 60, 52); Beamer(V(0, 7.36f, 47.2f), V(0, 1f, 44.4f), new Color(0.42f, 0.6f, 1f), 46, 60, false); Red(-11.85f, 4.4f, 45.4f, 90, 9); Red(11.85f, 4.9f, 45.5f, 270, 6);
            // The stand of the host, in the middle of the front.
            Lathe("iron", V(0, 1, 42f), Vector3.up, Line(0, 0.19f, 0.03f, 0.19f, 0.05f, 0.03f), 20); Tube("chrome", new[] { V(0, 1, 42f), V(0, 2.5f, 42f), V(0, 2.56f, 41.86f) }, 0.012f, 8, 0.04f); Lathe("black", V(0, 2.56f, 41.86f), V(0, 0.5f, -1), Line(0, 0.016f, 0.06f, 0.026f, 0.1f, 0.034f, 0.14f, 0.03f, 0.16f, 0f), 14);
            P("wooden_ladder", 10.6f, 47.95f, 10, 1); P("wooden_crate_01", -10.6f, 48f, 6, 1); P("cardboard_box_01", -9.7f, 48f, 30, 1); P("wooden_military_crate", -10.8f, 44.9f, 88, 1); P("portable_searchlight", -10.8f, 44.9f, 40, 1.47f, 1.6f, false);
        }

        static void Backstage()
        {
            // Dressing tables with lamps around the mirrors.
            foreach (var z in new[] { 31.4f, 33.5f, 35.6f }) { Table(21.42f, z, 1.7f, 0.6f, 0.76f, "wood", false, 90); Beam("wood", V(21.82f, 1.62f, z), V(0.05f, 1.2f, 1.4f)); Face(Mat("mirror"), V(21.79f, 1.62f, z), Vector3.back * 1.16f, Vector3.up * 0.98f, V(21, 1.6f, z), 0); for (int k = 0; k < 4; k++) foreach (var s in new[] { -1, 1 }) Ball("bone", V(21.77f, 1.2f + k * 0.28f, z + s * 0.64f), V(0.07f, 0.07f, 0.07f), 10, 7); P("metal_stool_02", 20.6f, z + 0.1f, z * 40); }
            Head(1, 21.4f, 0.8f, 31.2f, 262); Pile(21.4f, 0.76f, 35.3f, 3, 90, 0.34f); Small("spray_paint_bottles_02", 21.35f, 0.76f, 33.2f, 80); Small("vintage_microwave", 21.4f, 0.76f, 36f, 270, 0.6f);
            // A rail of costumes on wheels.
            foreach (var z in new[] { 38.9f, 41.6f }) { Tube("iron", new[] { V(16.1f, 0.06f, z), V(16.1f, 2.95f, z), V(20.5f, 2.95f, z), V(20.5f, 0.06f, z) }, 0.025f, 8, 0.1f); foreach (var x in new[] { 16.1f, 20.5f }) Beam("iron", V(x, 0.03f, z), V(0.06f, 0.06f, 0.9f)); for (int k = 0; k < 4; k++) Suit(k + (z > 40 ? 1 : 0), 16.8f + k * 1.02f, 0.42f, z, (z > 40 ? 0 : 180) + D(-12, 12), 2.95f); }
            P("wooden_military_crate", 18.6f, 48.2f, 0); P("wooden_crate_01", 17.2f, 48.3f, 8); P("wooden_crate_02", 15.6f, 48f, 85); P("cardboard_box_01", 17.2f, 48.3f, 40, 0.35f); P("ladder_sectioned_01", 12.36f, 39.2f, 90, 0, 1.2f); P("standing_chalkboard_01", 18.9f, 30.2f, 200); P("trashbag", 21.4f, 29.7f, 20); P("tool_cart", 15.1f, 34.8f, 96); P("dressform", 15.2f, 37f, 60);
            Hang(17f, 33.6f, 6f, 2.8f, 22, true); Hang(18.4f, 40.3f, 6f, 2.2f, 16, true, 0.5f); Hang(17f, 45.8f, 6f, 2.8f, 22, true); Red(21.85f, 3.4f, 37.6f, 270, 9); Red(12.15f, 4.4f, 42.2f, 90, 7);
        }

        // ---------- between the old rooms and the theater ----------

        static void Foyer()
        {
            // The ticket counter, a machine that sells nonsense, and popcorn.
            Beam("wall wood", V(0, 0.52f, 26.4f), V(3.4f, 1.04f, 0.7f)); Beam("wood", V(0, 1.07f, 26.4f), V(3.6f, 0.06f, 0.86f)); Solid("Counter", V(0, 0.55f, 26.4f), V(3.5f, 1.1f, 0.8f)); P("CashRegister_01", -0.9f, 26.4f, 180, 1.1f, 0.9f); Small("vintage_telephone_wall_clock", 1.2f, 1.1f, 26.5f, 200); foreach (var x in new[] { -1.72f, 1.72f }) Tube("brass", new[] { V(x, 1.1f, 26.1f), V(x, 2.5f, 26.1f) }, 0.025f, 8); Beam("wood", V(0, 2.6f, 26.1f), V(3.6f, 0.34f, 0.08f));
            using (Track("vending machine")) { Beam("redpaint", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f)); Beam("black", V(3.4f, 1.18f, 28.08f), V(0.78f, 1.1f, 0.03f)); Beam("merry light", V(3.4f, 1.82f, 28.08f), V(0.8f, 0.2f, 0.04f)); Beam("black", V(3.4f, 0.36f, 28.08f), V(0.6f, 0.22f, 0.03f)); for (int r = 0; r < 3; r++) for (int k = 0; k < 4; k++) Beam(new[] { "dye red", "merry light", "dye blue", "bone" }[(r + k) % 4], V(3.13f + k * 0.18f, 0.82f + r * 0.32f, 28.06f), V(0.1f, 0.18f, 0.03f), null, 0); } Solid("Vending machine", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f));
            using (Track("popcorn machine")) { Beam("redpaint", V(-3.4f, 0.45f, 28.4f), V(0.8f, 0.7f, 0.6f)); foreach (var s in new[] { -1, 1 }) foreach (var u in new[] { -1, 1 }) Beam("redpaint", V(-3.4f + s * 0.37f, 1.15f, 28.4f + u * 0.27f), V(0.05f, 0.74f, 0.05f)); Beam("redpaint", V(-3.4f, 1.6f, 28.4f), V(0.86f, 0.2f, 0.66f)); Beam("glass", V(-3.4f, 1.16f, 28.12f), V(0.7f, 0.68f, 0.01f), null, 0); Heap("bone", V(-3.4f, 0.8f, 28.4f), 0.28f, 0.16f, 60, 0.045f, 3); Lathe("steel", V(-3.4f, 1.24f, 28.4f), Vector3.up, Line(0, 0, 0, 0.12f, 0.2f, 0.16f, 0.2f, 0), 16); foreach (var s in new[] { -1, 1 }) { Lathe("iron", V(-3.4f + s * 0.45f, 0.24f, 28.4f), Vector3.right, Line(-0.02f, 0, -0.02f, 0.24f, 0.02f, 0.24f, 0.02f, 0), 20); Beam("iron", V(-3.4f + s * 0.34f, 0.06f, 28.2f), V(0.06f, 0.12f, 0.06f)); } } Solid("Popcorn machine", V(-3.4f, 0.85f, 28.4f), V(0.95f, 1.7f, 0.66f));
            foreach (var x in new[] { -10.4f, -3.6f, 3.6f, 10.3f }) Table(x, 23.5f, 1.8f, 0.42f, 0.46f, "bench", false); foreach (var x in new[] { -7f, 7f }) Beam("cloth red", V(x, 0.006f, 26f), V(1.9f, 0.012f, 5.6f), null, 0);
            foreach (var x in new[] { -1.9f, 1.9f }) { foreach (var z in new[] { 24.2f, 25.6f }) { Lathe("brass", V(x, 0, z), Vector3.up, Line(0, 0.15f, 0.03f, 0.15f, 0.05f, 0.02f, 0.94f, 0.02f, 0.96f, 0.045f, 1.02f, 0f), 16); } var rope = new List<Vector3>(); for (int i = 0; i <= 8; i++) { float u = i / 8f; rope.Add(V(x, 0.92f - 0.22f * Mathf.Sin(u * Mathf.PI), Mathf.Lerp(24.2f, 25.6f, u))); } Tube("cloth red", rope, 0.022f, 7, 0.05f); }
            OnWall("korean_public_payphone_01", -11.84f, 1.4f, 27.6f, 90); foreach (var (n, x, z, yaw) in new[] { ("Poster_Sunday", -9.9f, 28.84f, 180f), ("Poster_Smile", 9.9f, 28.84f, 180f), ("Poster_Still", 10.3f, 23.16f, 0f), ("Poster_Noise", -10.4f, 23.16f, 0f) }) Sign(n, x, 1.95f, z, yaw, 0.85f, 1.2f);
            foreach (var x in new[] { -9.6f, 0f, 9.6f }) Hang(x, x == 0 ? 24.9f : 25.9f, 3.6f, 1.36f, x == 0 ? 11 : 9, x == 0, x > 0 ? 0.5f : 0); Red(-1.2f, 2.9f, 23.15f, 0, 7); Red(11.85f, 2.9f, 27.8f, 270, 6);
        }

        static void Cloak()
        {
            // Coats nobody came back for. The rail with the suits runs right through.
            foreach (var (x, z) in new[] { (3.7f, 19.9f), (3.7f, 21.9f), (10.2f, 21.9f) }) { Tube("iron", new[] { V(x - 1.35f, 0, z), V(x - 1.35f, 1.82f, z), V(x + 1.35f, 1.82f, z), V(x + 1.35f, 0, z) }, 0.02f, 8, 0.08f); for (int k = 0; k < 9; k++) if (z < 21 && (k * 7 + (int)(x + z)) % 5 != 0) Coat(cloths[(k * 3 + (int)z) % 5], V(x - 1.1f + k * 0.27f, 1.8f, z), 90 + D(-12, 12), D(0.85f, 1.15f)); foreach (var s in new[] { -1.35f, 1.35f }) Solid("Rack", V(x + s, 0.9f, z), V(0.08f, 1.8f, 0.3f)); Solid("Coats", V(x, 1.15f, z), V(2.4f, 1.2f, z > 21 ? 0.1f : 0.4f)); }
            Table(10.3f, 19.9f, 2.2f, 0.6f, 0.95f, "wood", true); Small("office_notepads", 10.1f, 0.95f, 19.9f, 4, 0.7f); Pile(10.9f, 0.95f, 19.9f, 2, 0, 0.34f); P("rubber_boots", 4.4f, 21f, 40); P("folding_wooden_stool", 11.42f, 20.8f, 84);
            Hang(4.2f, 20.9f, 4.6f, 1.8f, 11, true); Hang(9.8f, 20.9f, 4.6f, 1.8f, 11, true, 0.7f); Red(11.85f, 3.1f, 21f, 270, 6);
        }
        /// <summary>A coat on a hanger.</summary>
        public static void Coat(string look, Vector3 hook, float yaw, float len)
        { using var track_ = Track("coat");
            var q = Turn(yaw); Tube("iron", new[] { hook + V(0, 0.04f, 0), hook + V(0, -0.1f, 0) }, 0.004f, 5, 0, 0); var top = hook + V(0, -0.12f, 0); Vector3 P(float x, float y, float z) => top + q * V(x, y, z);
            foreach (var s in new[] { -1, 1 }) { var line = new[] { P(0.02f, 0.02f, s * 0.03f), P(0.21f, -0.05f, s * 0.05f), P(0.24f, -len * 0.5f, s * 0.07f), P(0.27f, -len, s * 0.09f) }; var other = new[] { P(-0.02f, 0.02f, s * 0.03f), P(-0.21f, -0.05f, s * 0.05f), P(-0.24f, -len * 0.5f, s * 0.07f), P(-0.27f, -len, s * 0.09f) }; for (int i = 0; i < 3; i++) Quad(look, other[i], line[i], line[i + 1], other[i + 1], q * V(0, 0, s)); foreach (var e in new[] { -1, 1 }) Tube(look, new[] { P(e * 0.2f, -0.06f, 0), P(e * 0.3f, -0.34f, 0.02f), P(e * 0.31f, -0.62f, 0.05f) }, 0.05f, 8, 0.05f); }
        }

        static void Heads()
        {
            foreach (var z in new[] { 17.6f, 21.4f }) { Table(17.6f, z, 3.2f, 1.1f, 0.86f, "wood", true); for (int k = 0; k < 3; k++) Head(k + (z > 20 ? 1 : 0), 16.5f + k * 1.05f, 0.92f, z + D(-0.1f, 0.1f), D(0, 360)); P("metal_stool_01", 16.8f, z - 0.95f, 0); P("metal_stool_03", 18.4f, z + 0.95f, 50); }
            // A whole wall of heads that look at whoever comes in.
            foreach (var y in new[] { 0.3f, 1.3f, 2.3f }) { Beam("wood", V(12.52f, y, 19.1f), V(0.7f, 0.05f, 10f)); for (int k = 0; k < 10; k++) if ((k * 5 + (int)(y * 3)) % 7 != 2) Head(k + (int)y, 12.56f, y + 0.12f, 14.6f + k, 90 + D(-14, 14), 0.88f); } foreach (var z in new[] { 14.12f, 17.1f, 20.1f, 22.1f, 24.08f }) foreach (var x in new[] { 12.2f, 12.84f }) Beam("wood", V(x, 1.5f, z), V(0.07f, 3f, 0.07f)); Solid("Shelf", V(12.52f, 1.5f, 19.1f), V(0.72f, 3f, 10f));
            // A belt that carries heads past the wall and out of sight.
            for (int k = 0; k < 8; k++) { float z = 19.8f + k * 1.1f; Tube("steel", new[] { V(24.44f, 0.72f, z), V(25.36f, 0.72f, z) }, 0.06f, 12, 0); foreach (var x in new[] { 24.44f, 25.36f }) if (k % 2 == 0) { Beam("iron", V(x, 0.36f, z), V(0.06f, 0.72f, 0.06f)); } } Beam("strip", V(24.9f, 0.79f, 23.65f), V(0.74f, 0.02f, 8.1f)); Beam("strip", V(24.9f, 0.655f, 23.65f), V(0.74f, 0.012f, 8.1f)); foreach (var x in new[] { 24.44f, 25.36f }) Beam("yellow", V(x, 0.74f, 23.65f), V(0.05f, 0.16f, 8.2f)); Solid("Belt", V(24.9f, 0.4f, 23.65f), V(1f, 0.8f, 8.2f)); foreach (var z in new[] { 19.72f, 27.58f }) Chute(V(24.9f, 0, z), z < 23 ? 0 : 180, 0.8f);
            // A second one, behind the window to the dye works. Whoever works there sees them pass.
            for (int k = 0; k < 7; k++) { float x = 13.9f + k * 1.13f; Tube("steel", new[] { V(x, 1.245f, 13.32f), V(x, 1.245f, 14.12f) }, 0.055f, 12, 0); if (k % 2 == 0) foreach (var z in new[] { 13.32f, 14.12f }) Beam("iron", V(x, 0.62f, z), V(0.06f, 1.24f, 0.06f)); } Beam("strip", V(17.3f, 1.31f, 13.72f), V(7.6f, 0.02f, 0.62f)); Beam("strip", V(17.3f, 1.185f, 13.72f), V(7.6f, 0.012f, 0.62f)); foreach (var z in new[] { 13.32f, 14.12f }) Beam("yellow", V(17.3f, 1.26f, z), V(7.7f, 0.15f, 0.05f)); Solid("Belt", V(17.3f, 0.68f, 13.72f), V(8.1f, 1.36f, 0.9f)); Tubes(19.75f, 2.95f, 14.3f, false, 3.4f, false, 0.06f, Lamp.Kind.Main, 5.5f); foreach (var x in new[] { 13.46f, 21.14f }) Chute(V(x, 0, 13.72f), x < 17 ? 90 : 270, 1.32f);
            P("drill_press_01", 20.8f, 28f, 180); P("old_drill_press", 21.8f, 28.2f, 170); P("metal_tool_chest", 22.9f, 28.4f, 180); P("Barrel_02", 25.4f, 13.7f, 0); P("barrel_03", 24.7f, 13.8f, 60); P("industrial_storage_cart", 20.6f, 24.6f, 80); Pile(20.4f, 1.3f, 24.6f, 3, 80); foreach (var (x, y, z, s) in new[] { (13.6f, 0.25f, 24f, 0.5f), (13.5f, 0.72f, 24.02f, 0.44f), (14.1f, 0.2f, 24.5f, 0.4f) }) Beam("foam", V(x, y, z), V(s * 1.3f, s, s), Turn(x * 90)); Solid("Foam", V(13.7f, 0.5f, 24.2f), V(1.1f, 1f, 0.9f));
            Hang(17.6f, 19.4f, 5.5f, 2.5f, 24, true); Hang(17f, 25.6f, 5.5f, 2.5f, 20, true, 0.3f); Hang(22.8f, 16.4f, 5.5f, 2.5f, 18, true); Hang(23.3f, 24f, 5.5f, 2.5f, 18, true, 0.8f); Red(25.85f, 3.4f, 15.2f, 270, 9); Red(19f, 3.4f, 28.85f, 180, 8); Sign("Sign_Exit", 25.83f, 2.62f, 17.5f, 270, 0.9f, 0.34f); Sign("Poster_Head", 25.84f, 2.1f, 21.4f, 270, 0.85f, 1.2f);
        }

        /// <summary>The box in which a belt ends. Rubber strips hang in front of it, and nobody has looked behind them.</summary>
        static void Chute(Vector3 at, float yaw, float top) { var q = Turn(yaw); foreach (var s in new[] { -1, 1 }) Beam("panel", at + q * V(s * 0.45f, top + 0.42f, -0.1f), V(0.05f, 0.9f, 0.62f), q); Beam("panel", at + q * V(0, top + 0.88f, -0.1f), V(0.95f, 0.05f, 0.62f), q); Beam("panel", at + q * V(0, top + 0.42f, -0.42f), V(0.95f, 0.95f, 0.04f), q); for (int i = 0; i < 6; i++) Beam("strip", at + q * V(-0.36f + i * 0.144f, top + 0.52f, 0.19f), V(0.13f, 0.68f, 0.008f), q); foreach (var s in new[] { -1, 1 }) Beam("iron", at + q * V(s * 0.45f, top / 2, -0.38f), V(0.06f, top, 0.06f), q); Solid("Chute", at + q * V(0, top + 0.42f, -0.1f), V(0.96f, 0.96f, 0.64f), q); }

        static void Laundry()
        {
            // Three drums, big enough for a costume or for somebody in one.
            foreach (var x in new[] { -20.4f, -17.9f, -15.4f }) using (Track("drum")) { Beam("vat", V(x, 1.15f, 26.15f), V(2.1f, 2.3f, 1.3f)); Beam("iron", V(x, 0.06f, 26.15f), V(2.2f, 0.12f, 1.4f)); Lathe("steel", V(x, 1.15f, 25.46f), Vector3.back, Line(0, 0.86f, 0.06f, 0.86f, 0.1f, 0.8f, 0.1f, 0.66f, 0.05f, 0.62f), 30); Beam("black", V(x + 0.7f, 2.1f, 25.48f), V(0.5f, 0.2f, 0.03f)); Tube("pipe", new[] { V(x - 0.6f, 2.3f, 26.3f), V(x - 0.6f, 3.6f, 26.3f) }, 0.07f, 10, 0); } foreach (var x in new[] { -20.4f, -17.9f, -15.4f }) Solid("Drum", V(x, 1.15f, 26.15f), V(2.1f, 2.3f, 1.4f));
            Table(-17.2f, 19.4f, 3.4f, 1.2f, 0.9f, "wood", true); for (int k = 0; k < 4; k++) Pile(-18.4f + k * 0.8f, 0.9f, 19.4f, 2 + k % 3, D(-8, 8)); P("industrial_storage_cart", -20.6f, 13.2f, 90); Pile(-20.6f, 1.3f, 13.2f, 4, 90); P("industrial_storage_cart", -13.4f, 21.6f, 4); P("plastic_container", -14.1f, 13.4f, 80); Pile(-14.1f, 0.4f, 13.4f, 3, 80, 0.4f); P("all_purpose_cleaner", -19.4f, 25.1f, 0, 0, 1, false); P("WetFloorSign_01", -16.6f, 16.2f, 20); P("cement_bag", -21.3f, 10f, 70); P("cement_bag", -21.3f, 10f, 100, 0.2f);
            // Washing on lines across the south half.
            for (int k = 0; k < 3; k++) { float z = 11.6f + k * 1.7f; Tube("cable", new[] { V(-21.9f, 2.95f, z), V(-15.05f, 2.95f, z) }, 0.007f, 4, 0, 0); for (int j = 0; j < 2; j++) Put("Wet_" + (k + j) % 2, V(-19.2f + j * 2.2f + D(-0.2f, 0.2f), 2.96f, z), Turn(dice.Next(2) * 180), Vector3.one, true, At.Top, cloths[(k * 2 + j) % 5] + " thin"); }
            Tubes(-17.4f, 3.46f, 13.6f, false, 6.5f, true, 0.2f, Lamp.Kind.Main, 3.6f); Hang(-17.2f, 20.6f, 3.6f, 1.36f, 11, true); Tubes(-13.6f, 3.46f, 24.4f, true, 5.5f, false, 0.9f, Lamp.Kind.Main, 3.6f); Red(-21.85f, 2.9f, 21.6f, 90, 7); Red(-14.7f, 2.9f, 9.15f, 0, 5); Sign("Sign_Exit", -21.83f, 2.62f, 16.5f, 90, 0.9f, 0.34f);
        }

        static void Film()
        {
            const float y = 4; foreach (var z in new[] { 14f, 21f }) { P("Shelf_01", -14.7f, z, 90, y); foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, 0f), (1.4f, -0.25f) }) Reel(V(-14.7f, y + h, z + o), 0.15f, Quaternion.Euler(90, 0, 0)); } P("cardboard_box_01", -14.55f, 17.6f, 80, y); P("folding_wooden_stool", -12.5f, 24.4f, 10, y);
            foreach (var (n, z) in new[] { ("Poster_Family", 12.4f), ("Poster_Still", 17.4f), ("Poster_Suit", 22.6f) }) Sign(n, -12.16f, y + 1.75f, z, 270, 0.75f, 1.05f); foreach (var z in new[] { 13f, 21f, 29f }) Tubes(-13.5f, y + 2.8f, z, true, 4.6f, z == 21f, z > 28 ? 0.8f : 0.1f); Red(-14.85f, y + 2.3f, 25.6f, 90, 5);
        }
        /// <summary>A film reel, lying or standing.</summary>
        static void Reel(Vector3 at, float r, Quaternion turn)
        { using var track_ = Track("reel"); var up = turn * Vector3.forward; Lathe("steel", at, up, Line(0, 0.02f, 0, r, 0.004f, r, 0.004f, 0.02f), 22); Lathe("steel", at + up * 0.026f, up, Line(0, 0.02f, 0, r, 0.004f, r, 0.004f, 0.02f), 22); Lathe("black", at, up, Line(0.004f, r * 0.8f, 0.026f, r * 0.8f), 22, 0); }

        static void Booth()
        {
            const float y = 4; Table(0, 27.7f, 1f, 1.1f, 0.86f, "iron", true, 0, y); P("filmstrip_projector_8mm", 0, 27.75f, 0, y + 0.86f, 1.1f, false); foreach (var (x, h) in new[] { (-0.32f, 0.86f), (0.36f, 0.86f) }) Reel(V(x, y + h + 0.002f, 27.35f), 0.17f, Quaternion.Euler(-90, 0, 0));
            P("Shelf_01", 4.7f, 25.2f, 270, y); foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, -0.2f), (0.95f, 0.22f), (1.4f, 0f) }) Reel(V(4.7f, y + h, 25.2f + o), 0.15f, Quaternion.Euler(90, 0, 0)); Table(-3.9f, 24f, 1.7f, 0.7f, 0.76f, "wood", false, 0, y); P("cassette_player", -4.2f, 24f, 170, y + 0.76f, 1, false); P("plastic_monobloc_chair_01", -3.4f, 25.1f, 190, y); P("vintage_radio_transceiver", -3.5f, 24f, 180, y + 0.76f, 0.9f, false); P("wooden_crate_01", 3.9f, 23.5f, 0, y);
            Hang(0.2f, 25.4f, y + 3f, 1.36f, 9, true, 0.2f); Red(4.85f, y + 2.4f, 27.6f, 270, 5); Sign("Poster_Sunday", -4.84f, y + 1.75f, 26.6f, 90, 0.75f, 1.05f);
        }

        // ---------- below ----------

        static void Machines()
        {
            const float y = -3; P("old_military_compressor", 10.6f, 47.6f, 90, y); P("portable_generator", 6.6f, 48.2f, 0, y); P("Barrel_01", -7.3f, 48.4f, 0, y); P("Barrel_02", -6.6f, 48.5f, 40, y); P("wooden_military_crate", -7.6f, 40.2f, 90, y); P("wooden_crate_02", -7.4f, 42.4f, 6, y); P("utility_box_02", 3.4f, 48.6f, 180, y); P("ladder_sectioned_01", -7.72f, 45.4f, 90, y, 1.05f);
            // The wheels that once turned the scenery.
            foreach (var (x, h, r) in new[] { (-3.4f, 1.3f, 0.95f), (-1.75f, 0.9f, 0.6f) }) { var c = V(x, y + h, 48.6f); Lathe("rust", c, Vector3.back, Line(0, 0, 0, r, 0.12f, r, 0.12f, 0), 34); for (int i = 0; i < (int)(r * 26); i++) { var q = Quaternion.Euler(0, 0, i * 360f / (int)(r * 26)); Beam("rust", c + V(0, 0, -0.06f) + q * V(0, r + 0.04f, 0), V(0.1f, 0.1f, 0.11f), q); } Lathe("iron", c, Vector3.back, Line(0, 0, 0, 0.1f, 0.2f, 0.1f, 0.2f, 0), 16); Beam("iron", c + V(0, 0, 0.14f), V(0.16f, 0.16f, 0.32f)); } Solid("Wheels", V(-2.9f, -1.9f, 48.6f), V(3.2f, 2.2f, 0.5f));
            foreach (var (x, z) in new[] { (-4.6f, 43.5f), (3.6f, 43.4f), (8.6f, 43.5f) }) Tubes(x, -0.52f, z, x > 0, 6, x == 3.6f, x > 8 ? 0.9f : 0.2f, Lamp.Kind.Main, -0.3f); Red(-7.85f, -0.95f, 43.8f, 90, 6); Red(11.85f, -0.95f, 41.4f, 270, 6); Red(-2.4f, -0.95f, 38.15f, 0, 5);
            Head(0, 6.2f, y, 39.2f, 200); Head(1, 6.9f, y, 39f, 160); Head(2, 6.6f, y, 39.9f, 220);
            Tubes(13f, -0.5f, 38.95f, false, 4, false, 0.6f, Lamp.Kind.Main, -0.3f); Red(13f, -0.95f, 39.85f, 180, 5);
        }
        static void Hidden()
        {
            const float y = -3; Table(16.2f, 43.6f, 1.7f, 1f, 0.76f, "wood", false, 0, y); P("folding_wooden_stool", 15.9f, 42.6f, 5, y); P("folding_wooden_stool", 16.5f, 44.7f, 185, y); Head(0, 15.9f, y + 0.8f, 43.6f, 170, 0.8f); Cabinet(19.59f, 42f, 270, y); P("Shelf_01", 19.7f, 45f, 270, y); P("throw_pillows_01", 18.6f, 46.4f, 0, y, 1.2f); P("throw_pillows_01", 17.4f, 46.5f, 10, y, 1.2f);
            foreach (var (x, h) in new[] { (14f, 1.7f), (15.1f, 1.8f), (16.3f, 1.65f) }) Sign("Paper_Pattern", x, y + h, 40.15f, 0, 0.8f, 0.6f, false); Hang(16.2f, 43.6f, -0.3f, 1.36f, 5f, true, 0.1f, Lamp.Kind.Always);
        }
        static void Throat() { for (int i = 0; i < 6; i++) Glow("Throat light", Slide.At(5.5f + i * 6.1f, out _) + Vector3.up * 1.2f, i % 2 == 0 ? new Color(1f, 0.2f, 0.12f) : new Color(1f, 0.62f, 0.25f), 1.6f, 5f, Lamp.Kind.Always); }

        static void NewSigns()
        {
            void S(string room, float x, float z, float yaw, float y) => Sign("Room_" + room, x, y, z, yaw, 1.05f, 0.35f);
            S("Foyer", -5.2f, 22.85f, 180, 2.7f); S("Store", -5.2f, 23.15f, 0, 2.7f); S("Theater", -5.2f, 28.85f, 180, 2.7f); S("Foyer", -5.2f, 29.15f, 0, 2.7f); S("Theater", 5.2f, 28.85f, 180, 2.7f); S("Foyer", 5.2f, 29.15f, 0, 2.7f); S("Cloak", 5.2f, 23.15f, 0, 2.7f); S("Foyer", 5.2f, 22.85f, 180, 2.7f); S("Cloak", 5.1f, 18.85f, 180, 2.7f); S("Fitting", 5.1f, 19.15f, 0, 2.7f);
            S("Laundry", -13.4f, 8.85f, 180, 2.6f); S("Wash", -13.4f, 9.15f, 0, 2.6f); S("Foyer", -12.15f, 25f, 270, 2.6f); S("Laundry", -11.85f, 25f, 90, 2.6f); S("Heads", 20.9f, 12.85f, 180, 2.5f); S("Dye", 20.9f, 13.15f, 0, 2.5f); S("Backstage", 14f, 28.85f, 180, 2.6f); S("Heads", 14f, 29.15f, 0, 2.6f); S("Heads", 11.85f, 26f, 270, 2.6f); S("Foyer", 12.15f, 26f, 90, 2.6f);
            S("Stage", 12.15f, 43.6f, 90, 3.2f); S("Backstage", 11.85f, 43.2f, 270, 3.4f); S("Booth", -13.5f, 8.85f, 180, 6.5f); S("Records", -13.5f, 9.15f, 0, 6.5f); S("Booth", -3.5f, 29.15f, 0, 6.5f); S("Machines", 12.15f, 34.4f, 90, 2.1f);
        }
    }
}
