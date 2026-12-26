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
            // Sewn from teddy, see ArtSource/Costume Works/big.py. One unit of it is five meters. His eyes, his nose and his teeth belong to the first order.
            Put("Merry", c, q, Vector3.one * 5f, true, At.Origin);
            // What you see through his mouth is in Shell.Show.cs, because it goes on below the floor.
            Solid("Merrys sign", V(-2.55f, 0.95f, 3.15f), V(1.4f, 1.9f, 0.14f), Quaternion.Euler(0, 12, 0));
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
                Put("Seat", p, 0, 1, true, At.Origin);
            }
            foreach (var z in Seats().Select(p => p.z).Distinct()) foreach (var s in new[] { -1, 1 }) for (int i = 0; i <= 6; i++) Put("Seat_side", V(s * (1.45f + (i - 0.5f) * 0.86f), 0, z), 0, 1, true, At.Origin);
            foreach (var z in new[] { 32.55f, 33.85f, 35.15f, 36.45f, 37.75f }) foreach (var s in new[] { -1, 1 }) { Solid("Seats", V(s * 3.6f, 0.255f, z + 0.08f), V(5.1f, 0.51f, 0.31f)); Solid("Seats", V(s * 3.6f, 0.575f, z - 0.195f), V(5.1f, 1.15f, 0.24f)); } // the cushions and the backs, so that things lie on a cushion
            foreach (var (x, z, w, l) in new[] { (0f, 34.9f, 1.5f, 11.2f), (-7.75f, 34.2f, 1.9f, 9.8f), (7.75f, 34.2f, 1.9f, 9.8f) }) { Beam("carpet", V(x, 0.006f, z), V(w, 0.012f, l), null, 0); foreach (var s in new[] { -1, 1 }) { Beam("carpet edge", V(x + s * (w / 2 - 0.1f), 0.0075f, z), V(0.05f, 0.012f, l - 0.15f), null, 0); Beam("carpet edge", V(x, 0.0075f, z + s * (l / 2 - 0.1f)), V(w - 0.15f, 0.012f, 0.05f), null, 0); } }
            foreach (var x in new[] { -4.4f, 4.4f }) Hang(x, 35.4f, 8f, 3.6f, 30, true, x > 0 ? 0.3f : 0); foreach (var x in new[] { -2.4f, 2.4f }) Hang(x, 30.6f, 3.85f, 1.36f, 8, false, x > 0 ? 0.6f : 0);
            foreach (var (x, z, br) in new[] { (-11.848f, 33.95f, 0f), (-11.848f, 39.4f, 0.4f), (11.848f, 32.9f, 0f), (11.848f, 35.0f, 0f), (11.848f, 39.4f, 0f) }) Sconce(x, z == 35f ? 4.5f : 2.5f, z, x < 0 ? 90 : 270, 5f, br); foreach (var x in new[] { -9.4f, 9.4f }) Sconce(x, 2.3f, 29.152f, 0, 5f); Red(-11.85f, 3.2f, 38.4f, 90, 9); Red(11.35f, 4.4f, 40.85f, 180, 9); Red(-2.2f, 2.9f, 29.15f, 0, 7); Sign("Sign_Exit", -11.83f, 2.62f, 35f, 90, 0.9f, 0.34f);
            foreach (var (n, x, z, yaw) in new[] { ("Poster_Still", -11.84f, 32.9f, 90f), ("Poster_Family", -11.84f, 37f, 90f) }) Sign(n, x, 1.75f, z, yaw, 0.85f, 1.2f);
            foreach (var p in SideSeats()) { P("plastic_monobloc_chair_01", p.x, p.z, p.x < 0 ? 12 : -12); }
            // The balcony, where nobody has sat for a long time.
            foreach (var x in new[] { -8.6f, -7.4f, 3.2f, 4.4f, 5.6f, 7.4f }) P("plastic_monobloc_chair_01", x, 31.1f, x * 7 % 24, 4); P("cardboard_box_01", 8.9f, 29.7f, 20, 4); P("projector_screen", -10.6f, 29.9f, 20, 4); Tubes(6.5f, 6.4f, 30.2f, false, 6, false, 0.5f, Lamp.Kind.Main, 8f); Red(-11.85f, 6.2f, 29.6f, 90, 6);
        }

        static void Stage()
        {
            foreach (var (x, tx) in new[] { (-5f, -2f), (5f, 2f) }) Beamer(V(x, 7.36f, 43.6f), V(tx, 1f, 45.2f), Styles.Lamp, 60, 52); Beamer(V(0, 7.36f, 47.2f), V(0, 1f, 44.4f), new Color(0.42f, 0.6f, 1f), 46, 60, false); Red(-11.85f, 4.4f, 45.4f, 90, 9); Red(11.85f, 4.9f, 45.5f, 270, 6);
            // Footlights: tin shells along the edge of the stage. They light the folds of the curtain from below.
            for (int i = 0; i < 9; i++) { float x = -7.2f + i * 1.8f; Solid("Footlight", V(x, 1.09f, 41.2f), V(0.24f, 0.18f, 0.2f)); using (Track("footlight")) { Lathe("brass", V(x, 1.0f, 41.2f), Vector3.up, Line(0, 0.07f, 0.02f, 0.07f, 0.03f, 0.035f, 0.05f, 0.035f, 0.05f, 0), 12, 0); Ball("brass", V(x, 1.09f, 41.2f), V(0.26f, 0.26f, 0.26f), 14, 9, u => u.z > 0.1f || u.y < -0.35f, null, false, 0); Ball("brass", V(x, 1.09f, 41.2f), V(0.25f, 0.25f, 0.25f), 14, 9, u => u.z > 0.1f || u.y < -0.35f, null, true, 0); } if (i % 4 != 0) continue; var l = Make("Footlight", V(x, 1.1f, 41.26f), V(0, 0.75f, 1), Lamp.Kind.Main, Styles.Lamp, i == 4 ? 7 : 6, 9, 150, false, i == 8 ? 0.25f : 0, Vector3.zero, V(0.09f, 0.09f, 0.09f), "lamp on", false); }
            // Blue lamps in the wings, so that nobody walks into a rope.
            foreach (var s in new[] { -1, 1 }) { Sconce(s * 11.848f, 3.1f, 43.8f, s < 0 ? 90 : 270, 7f, 0, Lamp.Kind.Main, true); Sconce(s * 11.848f, 3.1f, 48.1f, s < 0 ? 90 : 270, 7f, s < 0 ? 0.3f : 0, Lamp.Kind.Main, true); Sconce(s * 11.848f, 2.9f, 42.0f, s < 0 ? 90 : 270, 6f, 0, Lamp.Kind.Main, true); }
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
            Hang(17f, 33.6f, 6f, 2.8f, 22, true); Hang(18.4f, 40.3f, 6f, 2.2f, 16, true, 0.5f); Hang(17f, 45.8f, 6f, 2.8f, 22, true); Also(Sconce(12.152f, 2.1f, 36.6f, 90, 8f), "Cellar"); Also(Sconce(12.152f, 2.1f, 33.4f, 90, 6f, 0.2f), "Cellar"); Red(21.85f, 3.4f, 37.6f, 270, 9); Red(12.15f, 4.4f, 42.2f, 90, 7);
        }

        // ---------- between the old rooms and the theater ----------

        static void Foyer()
        {
            // The ticket counter, a machine that sells nonsense, and popcorn.
            Beam("wall wood", V(0, 0.52f, 26.4f), V(3.4f, 1.04f, 0.7f)); Beam("wood", V(0, 1.07f, 26.4f), V(3.6f, 0.06f, 0.86f)); Solid("Counter", V(0, 0.55f, 26.4f), V(3.5f, 1.1f, 0.8f)); P("CashRegister_01", -0.9f, 26.4f, 180, 1.1f, 0.9f); Small("vintage_telephone_wall_clock", 1.2f, 1.1f, 26.5f, 200); foreach (var x in new[] { -1.72f, 1.72f }) Tube("brass", new[] { V(x, 1.1f, 26.1f), V(x, 2.5f, 26.1f) }, 0.025f, 8); Beam("wood", V(0, 2.6f, 26.1f), V(3.6f, 0.34f, 0.08f));
            using (Track("vending machine")) { Beam("redpaint", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f)); Beam("black", V(3.4f, 1.18f, 28.08f), V(0.78f, 1.1f, 0.03f)); Beam("merry light", V(3.4f, 1.82f, 28.08f), V(0.8f, 0.2f, 0.04f)); Beam("black", V(3.4f, 0.36f, 28.08f), V(0.6f, 0.22f, 0.03f)); for (int r = 0; r < 3; r++) for (int k = 0; k < 4; k++) Beam(new[] { "card red", "merry light", "card blue", "bone" }[(r + k) % 4], V(3.13f + k * 0.18f, 0.82f + r * 0.32f, 28.06f), V(0.1f, 0.18f, 0.03f), null, 0); } Solid("Vending machine", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f));
            using (Track("popcorn machine")) { Beam("redpaint", V(-3.4f, 0.45f, 28.4f), V(0.8f, 0.7f, 0.6f)); foreach (var s in new[] { -1, 1 }) foreach (var u in new[] { -1, 1 }) Beam("redpaint", V(-3.4f + s * 0.37f, 1.15f, 28.4f + u * 0.27f), V(0.05f, 0.74f, 0.05f)); Beam("redpaint", V(-3.4f, 1.6f, 28.4f), V(0.86f, 0.2f, 0.66f)); Beam("glass", V(-3.4f, 1.16f, 28.12f), V(0.7f, 0.68f, 0.01f), null, 0); Heap("bone", V(-3.4f, 0.8f, 28.4f), 0.28f, 0.16f, 60, 0.045f, 3); Lathe("steel", V(-3.4f, 1.24f, 28.4f), Vector3.up, Line(0, 0, 0, 0.12f, 0.2f, 0.16f, 0.2f, 0), 16); foreach (var s in new[] { -1, 1 }) { Lathe("iron", V(-3.4f + s * 0.45f, 0.24f, 28.4f), Vector3.right, Line(-0.02f, 0, -0.02f, 0.24f, 0.02f, 0.24f, 0.02f, 0), 20); Beam("iron", V(-3.4f + s * 0.34f, 0.06f, 28.2f), V(0.06f, 0.12f, 0.06f)); } } Solid("Popcorn machine", V(-3.4f, 0.85f, 28.4f), V(0.95f, 1.7f, 0.66f));
            foreach (var x in new[] { -10.4f, -3.6f, 3.6f, 10.3f }) Table(x, 23.5f, 1.8f, 0.42f, 0.46f, "bench", false); foreach (var x in new[] { -7f, 7f }) Beam("cloth red", V(x, 0.006f, 26f), V(1.9f, 0.012f, 5.6f), null, 0);
            foreach (var x in new[] { -1.9f, 1.9f }) { foreach (var z in new[] { 24.2f, 25.6f }) { Lathe("brass", V(x, 0, z), Vector3.up, Line(0, 0.15f, 0.03f, 0.15f, 0.05f, 0.02f, 0.94f, 0.02f, 0.96f, 0.045f, 1.02f, 0f), 16); } var rope = new List<Vector3>(); for (int i = 0; i <= 8; i++) { float u = i / 8f; rope.Add(V(x, 0.92f - 0.22f * Mathf.Sin(u * Mathf.PI), Mathf.Lerp(24.2f, 25.6f, u))); } Tube("cloth red", rope, 0.022f, 7, 0.05f); }
            OnWall("korean_public_payphone_01", -11.84f, 1.4f, 27.6f, 90); foreach (var (n, x, z, yaw) in new[] { ("Poster_Sunday", -9.9f, 28.84f, 180f), ("Poster_Smile", 9.9f, 28.84f, 180f), ("Poster_Still", 10.3f, 23.16f, 0f), ("Poster_Noise", -10.4f, 23.16f, 0f) }) Sign(n, x, 1.95f, z, yaw, 0.85f, 1.2f);
            foreach (var x in new[] { -9.6f, 0f, 9.6f }) Hang(x, x == 0 ? 24.9f : 25.9f, 3.6f, 1.36f, x == 0 ? 11 : 9, x == 0, x > 0 ? 0.5f : 0); Red(-1.2f, 2.9f, 23.15f, 0, 7); Red(11.85f, 2.9f, 27.8f, 270, 6);
        }

        static void Cloak()
        {
            // Coats nobody came back for. The rail with the suits runs right through.
            foreach (var (x, z) in new[] { (3.7f, 19.9f), (3.7f, 21.9f), (10.2f, 21.9f) }) { Tube("iron", new[] { V(x - 1.35f, 0, z), V(x - 1.35f, 1.82f, z), V(x + 1.35f, 1.82f, z), V(x + 1.35f, 0, z) }, 0.02f, 8, 0.08f); for (int k = 0; k < 9; k++) if (z < 21 && (k * 7 + (int)(x + z)) % 5 != 0) Coat(cloths[(k * 3 + (int)z) % 5], V(x - 1.1f + k * 0.27f, 1.8f, z), 90 + D(-12, 12), D(0.85f, 1.1f), k % 3 == 1); if (z > 21) { foreach (int k in x < 5 ? new[] { 1, 6 } : new[] { 2, 7 }) Coat(cloths[(k * 3 + (int)z) % 5], V(x - 1.1f + k * 0.27f, 1.8f, z), 84 + k * 3, 0.9f + k * 0.02f, k == 6); foreach (int k in new[] { 0, 3, 4, 5 }) { var h = V(x - 1.02f + k * 0.29f, 1.8f, z); var q = Quaternion.Euler(0, 66 + k * k * 9 % 47, 0); Tube("steel", new[] { h + V(0, 0.022f, 0), h + q * V(0.024f, 0.004f, 0), h + V(0, -0.05f, 0) }, 0.0025f, 5, 0.02f, 0); Tube("board", new[] { h + q * V(-0.2f, -0.13f, 0), h + V(0, -0.055f, 0), h + q * V(0.2f, -0.13f, 0) }, 0.008f, 6, 0.04f); } } foreach (var s in new[] { -1.35f, 1.35f }) Solid("Rack", V(x + s, 0.9f, z), V(0.08f, 1.8f, 0.3f)); Solid("Coats", V(x, 1.15f, z), V(2.4f, 1.2f, z > 21 ? 0.1f : 0.4f)); }
            Table(10.3f, 19.9f, 2.2f, 0.6f, 0.95f, "wood", true); Small("office_notepads", 10.1f, 0.952f, 19.9f, 4, 0.7f); Pile(10.9f, 0.95f, 19.9f, 2, 0, 0.34f); P("rubber_boots", 4.4f, 21f, 40); P("folding_wooden_stool", 11.42f, 20.8f, 84);
            Hang(4.2f, 20.9f, 4.6f, 1.8f, 11, true); Hang(9.8f, 20.9f, 4.6f, 1.8f, 11, true, 0.7f); Red(11.85f, 3.1f, 21f, 270, 6);
        }
        /// <summary>A coat on a hanger.</summary>
        public static void Coat(string look, Vector3 hook, float yaw, float len, bool belt = false)
        { using var track_ = Track("coat");
            Put(belt ? "Coat_belt" : "Coat_long", hook, Turn(yaw), V(1, len, 1), true, At.Origin, look);
        }

        static void Heads()
        {
            foreach (var z in new[] { 17.6f, 21.4f }) { Table(17.6f, z, 3.2f, 1.1f, 0.86f, "wood", true); for (int k = 0; k < 3; k++) Head(k + (z > 20 ? 1 : 0), 16.5f + k * 1.05f, 0.92f, z + D(-0.1f, 0.1f), D(0, 360)); P("metal_stool_01", 16.8f, z - 0.95f, 0); P("metal_stool_03", 18.4f, z + 0.95f, 50); }
            // A whole wall of heads that look at whoever comes in.
            foreach (var y in new[] { 0.3f, 1.3f, 2.3f }) { Beam("wood", V(12.52f, y, 19.1f), V(0.7f, 0.05f, 10f)); for (int k = 0; k < 10; k++) if ((k * 5 + (int)(y * 3)) % 7 != 2) Head(k + (int)y, 12.56f, y + 0.12f, 14.6f + k, 90 + D(-14, 14), 0.88f); } foreach (var z in new[] { 14.12f, 17.1f, 20.1f, 22.1f, 24.08f }) foreach (var x in new[] { 12.2f, 12.84f }) Beam("wood", V(x, 1.5f, z), V(0.07f, 3f, 0.07f)); Solid("Shelf", V(12.52f, 1.5f, 19.1f), V(0.72f, 3f, 10f));
            // A belt that carries heads past the wall and out of sight.
            for (int k = 0; k < 8; k++) { float z = 19.8f + k * 1.1f; Tube("steel", new[] { V(24.44f, 0.72f, z), V(25.36f, 0.72f, z) }, 0.06f, 12, 0); foreach (var x in new[] { 24.44f, 25.36f }) if (k % 2 == 0) { Beam("iron", V(x, 0.36f, z), V(0.06f, 0.72f, 0.06f)); } } Beam("strip", V(24.9f, 0.79f, 23.65f), V(0.74f, 0.02f, 8.1f)); Beam("strip", V(24.9f, 0.655f, 23.65f), V(0.74f, 0.012f, 8.1f)); foreach (var x in new[] { 24.44f, 25.36f }) Beam("yellow", V(x, 0.74f, 23.65f), V(0.05f, 0.16f, 8.2f)); Solid("Belt", V(24.9f, 0.4f, 23.65f), V(1f, 0.8f, 8.2f)); foreach (var z in new[] { 19.72f, 27.58f }) Chute(V(24.9f, 0, z), z < 23 ? 0 : 180, 0.8f);
            // A second one, behind the window to the dye works. Whoever works there sees them pass.
            for (int k = 0; k < 7; k++) { float x = 13.9f + k * 1.13f; Tube("steel", new[] { V(x, 1.245f, 13.32f), V(x, 1.245f, 14.12f) }, 0.055f, 12, 0); if (k % 2 == 0) foreach (var z in new[] { 13.32f, 14.12f }) Beam("iron", V(x, 0.62f, z), V(0.06f, 1.24f, 0.06f)); } Beam("strip", V(17.3f, 1.31f, 13.72f), V(7.6f, 0.02f, 0.62f)); Beam("strip", V(17.3f, 1.185f, 13.72f), V(7.6f, 0.012f, 0.62f)); foreach (var z in new[] { 13.32f, 14.12f }) Beam("yellow", V(17.3f, 1.26f, z), V(7.7f, 0.15f, 0.05f)); Solid("Belt", V(17.3f, 0.68f, 13.72f), V(8.1f, 1.36f, 0.9f)); Solid("Behind the belt", V(12.65f, 1.3f, 13.7f), V(1.2f, 2.6f, 1.1f)); /* the corner behind the chute: whoever fell in there never got out */ Tubes(19.75f, 2.95f, 14.3f, false, 3.4f, false, 0.06f, Lamp.Kind.Main, 5.5f); foreach (var x in new[] { 13.46f, 21.14f }) Chute(V(x, 0, 13.72f), x < 17 ? 90 : 270, 1.32f);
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
            const float y = 4; foreach (var z in new[] { 14f, 21f }) { P("Shelf_01", -14.7f, z, 90, y); foreach (var (h, o) in new[] { (0.412f, -0.2f), (0.412f, 0.2f), (0.975f, 0f), (1.538f, -0.22f) }) Reel(V(-14.685f, y + h, z + o), 0.115f, Quaternion.Euler(90, 0, 0)); } P("cardboard_box_01", -14.55f, 17.6f, 80, y); P("folding_wooden_stool", -12.5f, 24.4f, 10, y);
            foreach (var (n, z) in new[] { ("Poster_Family", 12.4f), ("Poster_Still", 17.4f), ("Poster_Suit", 22.6f) }) Sign(n, -12.16f, y + 1.75f, z, 270, 0.75f, 1.05f); foreach (var z in new[] { 13f, 21f, 29f }) Tubes(-13.5f, y + 2.8f, z, true, 4.6f, z == 21f, z > 28 ? 0.8f : 0.1f); Red(-14.85f, y + 2.3f, 25.6f, 90, 5);
        }
        /// <summary>A film reel, lying or standing.</summary>
        static void Reel(Vector3 at, float r, Quaternion turn)
        { // Two tin plates with a rim, a hub and five spokes, and the film wound between them.
            using var track_ = Track("reel"); var up = turn * Vector3.forward; foreach (float h in new[] { 0f, 0.026f }) { var o = at + up * h; Lathe("steel", o, up, Line(0, r * 0.86f, 0, r, 0.004f, r, 0.004f, r * 0.86f, 0, r * 0.86f), 30); Lathe("steel", o, up, Line(0, 0.012f, 0, r * 0.3f, 0.004f, r * 0.3f, 0.004f, 0.012f, 0, 0.012f), 20); for (int k = 0; k < 5; k++) { var q = turn * Quaternion.Euler(0, 0, k * 72 + 11); Beam("steel", o + q * Vector3.up * (r * 0.58f) + up * 0.002f, new Vector3(r * 0.17f, r * 0.62f, 0.0036f), q, 0); } }
            Lathe("black", at, up, Line(0.005f, 0.02f, 0.005f, r * 0.78f, 0.025f, r * 0.78f, 0.025f, 0.02f), 26, 0); }

        /// <summary>A flat tin for a film, with a lid and a label.</summary>
        static void Tin(Vector3 at, float r, int k)
        {
            using var track_ = Track("film tin"); Lathe(k % 4 == 1 ? "rust" : "steel", at, Vector3.up, Line(0, 0, 0, r - 0.004f, 0.002f, r, 0.014f, r, 0.015f, r + 0.003f, 0.031f, r + 0.003f, 0.033f, r, 0.033f, r - 0.012f, 0.031f, r - 0.016f, 0.031f, 0), 28); var q = Quaternion.Euler(0, k * 67f, 0); Beam("paper", at + V(0, 0.032f, 0) + q * V(0, 0, r * 0.3f), V(r * 0.9f, 0.0012f, r * 0.45f), q, 0);
        }
        /// <summary>A film projector as tall as a person: a foot of cast iron, the house of its lamp with a chimney, the head with the lens, and a drum for the film above and below. The one in the middle waits for a reel.</summary>
        static void Cinema(Vector3 f, bool full)
        {
            using var track_ = Track("cinema projector"); const string coat = "band green";
            Beam("iron", f + V(0, 0.04f, 0.02f), V(0.5f, 0.08f, 1.1f)); foreach (float x in new[] { -0.2f, 0.2f }) foreach (float z in new[] { -0.45f, 0.49f }) Lathe("steel", f + V(x, 0.08f, z), Vector3.up, Line(0, 0.022f, 0.016f, 0.022f, 0.016f, 0), 6, 0);
            Lathe(coat, f + V(0, 0, -0.08f), Vector3.up, Line(0.08f, 0.2f, 0.12f, 0.2f, 0.2f, 0.145f, 0.45f, 0.12f, 0.85f, 0.11f, 1.0f, 0.13f, 1.07f, 0.17f, 1.07f, 0), 26); Beam(coat, f + V(0, 1.13f, -0.08f), V(0.3f, 0.12f, 1.1f));
            // The house of the lamp: door, vents, handle, chimney.
            Beam(coat, f + V(0, 1.48f, -0.42f), V(0.42f, 0.58f, 0.58f)); Beam(coat, f + V(0, 1.785f, -0.42f), V(0.36f, 0.04f, 0.5f)); Beam("black", f + V(0.213f, 1.48f, -0.42f), V(0.008f, 0.45f, 0.45f), null, 0); Beam(coat, f + V(0.219f, 1.48f, -0.42f), V(0.012f, 0.43f, 0.43f), null, 0); foreach (float h in new[] { 1.34f, 1.62f }) Tube("iron", new[] { f + V(0.226f, h - 0.03f, -0.21f), f + V(0.226f, h + 0.03f, -0.21f) }, 0.012f, 8, 0, 0); Tube("brass", new[] { f + V(0.224f, 1.42f, -0.59f), f + V(0.255f, 1.42f, -0.59f), f + V(0.255f, 1.54f, -0.59f), f + V(0.224f, 1.54f, -0.59f) }, 0.008f, 8, 0.012f, 0); Lathe("brass", f + V(0.224f, 1.54f, -0.4f), Vector3.right, Line(0, 0.05f, 0.012f, 0.05f, 0.012f, 0.036f, 0.004f, 0.036f), 20, 0); Lathe("black", f + V(0.224f, 1.54f, -0.4f), Vector3.right, Line(0, 0.037f, 0.004f, 0.037f, 0.004f, 0), 18, 0);
            for (int i = 0; i < 6; i++) Beam("black", f + V(0, 1.36f + i * 0.045f, -0.711f), V(0.26f, 0.014f, 0.006f), null, 0); Lathe("iron", f + V(0, 1.8f, -0.42f), Vector3.up, Line(0, 0.105f, 0.03f, 0.105f, 0.05f, 0.08f), 20); Tube("pipe", new[] { f + V(0, 1.8f, -0.42f), f + V(0, 3.02f, -0.42f) }, 0.07f, 16, 0, 1, true); Lathe("iron", f + V(0, 2.96f, -0.42f), Vector3.up, Line(0, 0.07f, 0, 0.13f, 0.03f, 0.13f), 20, 0);
            // The head: gears, a wheel to turn it by hand, a motor and the lens.
            Beam("black", f + V(0, 1.46f, 0.13f), V(0.2f, 0.54f, 0.34f)); Beam(coat, f + V(0, 1.46f, -0.085f), V(0.14f, 0.24f, 0.1f)); Beam("steel", f + V(0.103f, 1.46f, 0.13f), V(0.008f, 0.48f, 0.28f), null, 0); foreach (var (h, z, r) in new[] { (1.64f, 0.1f, 0.032f), (1.5f, 0.2f, 0.022f), (1.38f, 0.08f, 0.022f), (1.27f, 0.14f, 0.032f) }) Lathe("brass", f + V(0.106f, h, z), Vector3.right, Line(0, r * 0.6f, 0.012f, r * 0.6f, 0.012f, r, 0.02f, r, 0.02f, r * 0.7f, 0.045f, r * 0.7f, 0.045f, r, 0.053f, r, 0.053f, 0), 18, 0);
            Lathe("steel", f + V(-0.1f, 1.42f, 0.13f), Vector3.left, Line(0, 0.02f, 0.03f, 0.02f, 0.03f, 0.1f, 0.055f, 0.1f, 0.055f, 0.08f, 0.04f, 0.075f, 0.04f, 0.025f, 0.075f, 0.025f, 0.075f, 0), 26, 0); Lathe("iron", f + V(-0.2f, 1.2f, -0.18f), Vector3.forward, Line(0, 0, 0, 0.055f, 0.02f, 0.075f, 0.2f, 0.075f, 0.22f, 0.055f, 0.22f, 0.012f, 0.27f, 0.012f, 0.27f, 0), 20);
            Lathe("black", f + V(0, 1.5f, 0.29f), Vector3.forward, Line(0, 0.075f, 0.05f, 0.075f, 0.05f, 0.052f, 0.2f, 0.052f, 0.2f, 0), 24); Lathe("brass", f + V(0, 1.5f, 0.35f), Vector3.forward, Line(0, 0.052f, 0, 0.06f, 0.03f, 0.06f, 0.03f, 0.052f), 24, 0); Lathe("brass", f + V(0, 1.5f, 0.46f), Vector3.forward, Line(0, 0.052f, 0, 0.066f, 0.05f, 0.07f, 0.05f, 0.054f, 0.03f, 0.05f), 24, 0); Ball("glass", f + V(0, 1.5f, 0.488f), V(0.1f, 0.1f, 0.02f), 18, 8, null, null, false, 0);
            // Two open drums, and the film that runs from one to the other.
            foreach (var c in new[] { f + V(0, 2.03f, 0.1f), f + V(0, 0.8f, 0.36f) }) { Lathe("black", c + V(-0.055f, 0, 0), Vector3.right, Line(0, 0, 0, 0.25f, 0.012f, 0.262f, 0.1f, 0.262f, 0.1f, 0.248f, 0.014f, 0.242f, 0.014f, 0), 38); Lathe("steel", c + V(-0.04f, 0, 0), Vector3.right, Line(0, 0.012f, 0.085f, 0.012f, 0.085f, 0), 12, 0); }
            Beam("black", f + V(0, 1.75f, 0.1f), V(0.08f, 0.06f, 0.12f)); Beam("iron", f + V(0, 1.07f, 0.36f), V(0.08f, 0.06f, 0.12f)); Reel(f + V(-0.022f, 0.8f, 0.36f), 0.2f, Quaternion.Euler(0, 90, 0)); if (full) { Reel(f + V(-0.022f, 2.03f, 0.1f), 0.21f, Quaternion.Euler(0, 90, 0)); Beam("black", f + V(0.13f, 1.74f, 0.13f), V(0.03f, 0.22f, 0.003f), Quaternion.Euler(8, 0, 0), 0); Beam("black", f + V(0.13f, 1.12f, 0.2f), V(0.03f, 0.3f, 0.003f), Quaternion.Euler(-24, 0, 0), 0); }
        }

        static void Booth()
        {
            const float y = 4; Cinema(V(0, y, 27.45f), false); Cinema(V(-0.95f, y, 27.45f), true); Solid("Projectors", V(-0.475f, y + 1.15f, 27.5f), V(1.5f, 2.3f, 1.35f));
            // The board both of them hang on, under the window.
            using (Track("switchboard")) { var b = V(0.75f, y + 0.72f, 28.8f); Beam("panel", b, V(0.52f, 0.62f, 0.09f)); Beam("black", b + V(0, 0.02f, -0.047f), V(0.42f, 0.44f, 0.006f), null, 0); foreach (float x in new[] { -0.11f, 0.11f }) { Beam("brass", b + V(x, 0.1f, -0.06f), V(0.05f, 0.1f, 0.02f), null, 0); Beam("brass", b + V(x, 0.02f, -0.085f), V(0.012f, 0.13f, 0.012f), Quaternion.Euler(28, 0, 0), 0); Beam("wood", b + V(x, -0.05f, -0.12f), V(0.07f, 0.022f, 0.022f), Quaternion.Euler(28, 0, 0), 0); } for (int i = 0; i < 4; i++) Lathe("black", b + V(-0.15f + i * 0.1f, -0.15f, -0.05f), Vector3.back, Line(0, 0.026f, 0.024f, 0.022f, 0.024f, 0), 14, 0); foreach (float x in new[] { 0.14f, -0.81f }) Tube("cable", new[] { V(x, y + 0.05f, 28.02f), V(x, y + 0.012f, 28.2f), V(x + 0.1f, y + 0.012f, 28.72f), V(b.x + (x > 0 ? 0.08f : -0.08f), y + 0.012f, 28.78f), V(b.x + (x > 0 ? 0.08f : -0.08f), b.y - 0.29f, 28.8f) }, 0.011f, 6, 0.08f, 0); }
            // The bench where films were wound back, and what is left of the last one.
            Table(0.9f, 23.52f, 2.2f, 0.62f, 0.86f, "bench", true, 0, y); float top = y + 0.86f; foreach (var (x, r) in new[] { (0.35f, 0.19f), (1.25f, 0.15f) }) using (Track("rewinder")) { Beam("iron", V(x, top + 0.012f, 23.45f), V(0.14f, 0.024f, 0.2f)); Beam("iron", V(x, top + 0.14f, 23.4f), V(0.045f, 0.26f, 0.035f)); Tube("steel", new[] { V(x, top + 0.25f, 23.38f), V(x, top + 0.25f, 23.5f) }, 0.012f, 10, 0); Reel(V(x, top + 0.25f, 23.44f), r, Quaternion.identity); }
            Tube("iron", new[] { V(1.25f, top + 0.25f, 23.49f), V(1.33f, top + 0.31f, 23.5f), V(1.33f, top + 0.31f, 23.56f) }, 0.008f, 7, 0.02f, 0); Tube("wood", new[] { V(1.33f, top + 0.31f, 23.53f), V(1.33f, top + 0.31f, 23.6f) }, 0.014f, 9, 0); Beam("black", V(0.8f, top + 0.095f, 23.455f), V(0.9f, 0.002f, 0.032f), Quaternion.Euler(0, 0, 1.6f), 0); Beam("steel", V(0.8f, top + 0.022f, 23.455f), V(0.17f, 0.044f, 0.1f)); Beam("iron", V(0.84f, top + 0.056f, 23.48f), V(0.13f, 0.012f, 0.02f), Quaternion.Euler(0, 0, 9), 0);
            P("filmstrip_projector_8mm", 1.72f, 23.5f, 205, top, 1f, false); for (int i = 0; i < 4; i++) Tin(V(-0.02f + (i % 2) * 0.012f, top + i * 0.034f, 23.47f + (i % 3) * 0.008f), 0.15f, i); for (int i = 0; i < 3; i++) Tin(V(0.5f + (i % 2) * 0.01f, y + 0.24f + i * 0.034f, 23.52f), 0.17f, i + 2); for (int i = 0; i < 5; i++) Tin(V(1.3f - (i % 2) * 0.014f, y + 0.24f + i * 0.034f, 23.5f), 0.15f, i + 1);
            P("folding_wooden_stool", 0.75f, 24.25f, 12, y); using (Track("film bin")) { Lathe("band green", V(2.4f, y, 23.52f), Vector3.up, Line(0, 0, 0, 0.13f, 0.3f, 0.165f, 0.304f, 0.171f, 0.312f, 0.168f, 0.308f, 0.158f, 0.02f, 0.124f, 0.02f, 0), 28); } Solid("Film bin", V(2.4f, y + 0.155f, 23.52f), V(0.27f, 0.31f, 0.27f)); for (int k = 0; k < 3; k++) { var o = V(2.4f, y + 0.27f, 23.52f); Tube("black", Enumerable.Range(0, 15).Select(i => { float a = i * 0.62f + k * 2.1f; return o + V(Mathf.Cos(a) * (0.152f - k * 0.012f), 0.02f + 0.04f * Mathf.Sin(a * 0.7f + k) + i * 0.004f, Mathf.Sin(a) * (0.152f - k * 0.02f)); }).ToArray(), 0.006f, 5, 0, 0); }
            Make("Bench lamp", V(0.8f, y + 2.02f, 23.42f), V(0, -1, 0.12f), Lamp.Kind.Main, Styles.Lamp, 2.6f, 3.6f, 96, false, 0, V(0, -0.01f, 0), V(0.07f, 0.05f, 0.07f), "lamp on"); using (Track("bench lamp")) { Tube("iron", new[] { V(0.8f, y + 2.2f, 23.15f), V(0.8f, y + 2.2f, 23.42f), V(0.8f, y + 2.1f, 23.42f) }, 0.011f, 8, 0.05f, 0); Lathe("band green", V(0.8f, y + 2.12f, 23.42f), Vector3.down, Line(0, 0.02f, 0.02f, 0.045f, 0.06f, 0.075f, 0.12f, 0.15f, 0.125f, 0.15f, 0.07f, 0.07f, 0.03f, 0.03f), 22, 0); Lathe("iron", V(0.8f, y + 2.2f, 23.15f), Vector3.forward, Line(0, 0.05f, 0.012f, 0.05f, 0.012f, 0), 14, 0); }
            P("Shelf_01", 4.7f, 26.35f, 270, y); int tin = 0; foreach (var (h, o, n) in new[] { (0.381f, -0.2f, 5), (0.381f, 0.2f, 3), (0.662f, 0.2f, 4), (0.944f, -0.2f, 2), (0.944f, 0.2f, 6), (1.225f, -0.21f, 5), (1.507f, -0.18f, 4), (1.507f, 0.21f, 1) }) for (int i = 0; i < n; i++) Tin(V(4.67f + (tin % 3) * 0.004f, y + h + i * 0.034f, 26.35f + o * 0.9f + (tin++ % 2) * 0.006f), 0.115f, tin);
            Sign("Poster_Still", -2.1f, y + 1.72f, 23.16f, 0, 0.75f, 1.05f); Sign("Poster_Noise", 3.05f, y + 1.72f, 23.16f, 0, 0.6f, 0.84f);
            P("Shelf_01", 4.7f, 25.2f, 270, y); foreach (var (h, o) in new[] { (0.412f, -0.2f), (0.412f, 0.2f), (0.975f, -0.2f), (0.975f, 0.22f), (1.538f, 0f) }) Reel(V(4.685f, y + h, 25.2f + o), 0.115f, Quaternion.Euler(90, 0, 0)); Table(-3.9f, 24f, 1.7f, 0.7f, 0.76f, "wood", false, 0, y); P("cassette_player", -4.2f, 24f, 170, y + 0.76f, 1, false); P("plastic_monobloc_chair_01", -3.4f, 25.1f, 190, y); P("vintage_radio_transceiver", -3.5f, 24f, 180, y + 0.76f, 0.9f, false); P("wooden_crate_01", 3.9f, 23.5f, 0, y);
            Hang(1.0f, 26.2f, y + 3f, 0.8f, 11, true, 0.2f); Sconce(-4.848f, y + 2.1f, 27.85f, 90, 5f, 0, Lamp.Kind.Main, true); Red(4.85f, y + 2.4f, 27.6f, 270, 5); Sign("Poster_Sunday", -4.84f, y + 1.75f, 26.6f, 90, 0.75f, 1.05f);
        }

        // ---------- below ----------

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
