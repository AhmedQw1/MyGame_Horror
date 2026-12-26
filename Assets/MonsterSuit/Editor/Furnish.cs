using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;
using static MonsterSuit.EditorTools.Shell;

namespace MonsterSuit.EditorTools
{
    /// <summary>What stands, hangs and lies in every room. Nothing in here can be picked up; the working parts come from Works.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Furnish
    {
        static System.Random dice;
        static float D(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());
        static string Any(params string[] q) => q[dice.Next(q.Length)];
        static readonly string[] suits = { "SuitGrin", "SuitRabbit", "SuitGoat" };

        /// <summary>A thing on the floor or on a table, with a box to bump into.</summary>
        static Bounds P(string name, float x, float z, float yaw = 0, float y = 0, float scale = 1, bool solid = true, bool shadow = true)
        {
            if (y != 0 && y != 4 && y != 1 && y != -3) y = Rest(name, new Vector3(x, y, z), yaw, scale);
            var b = Put(name, new Vector3(x, y, z), yaw, scale, shadow);
            if (solid) Solid(name, b.center, Vector3.Scale(b.size, new Vector3(0.94f, 1, 0.94f)));
            return b;
        }
        /// <summary>Drawers in an iron frame. The model came without legs that anybody could see.</summary>
        static void Cabinet(float x, float z, float yaw, float y) { P("drawer_cabinet", x, z, yaw, y); var q = Quaternion.Euler(0, yaw, 0); foreach (var a in new[] { -0.545f, 0.545f }) foreach (var b in new[] { -0.21f, 0.21f }) Beam("iron", new Vector3(x, y + 0.93f, z) + q * new Vector3(a, 0, b), new Vector3(0.03f, 1.86f, 0.03f), q); }
        static void Small(string name, float x, float y, float z, float yaw = 0, float scale = 1) => P(name, x, z, yaw, y, scale, false, false);
        static void OnWall(string name, float x, float y, float z, float yaw, float scale = 1) => Put(name, new Vector3(x, y, z), yaw, scale, false, At.Back);

        /// <summary>A printed sign or poster. It looks towards yaw.</summary>
        internal static void Sign(string name, float x, float y, float z, float yaw, float w, float h, bool board = true)
        {
            var q = Quaternion.Euler(0, yaw, 0); var p = new Vector3(x, y, z); if (board) Beam("iron", p - q * Vector3.forward * 0.008f, new Vector3(w + 0.03f, h + 0.03f, 0.06f), q, 0);
            Face(Mat(name), p + q * Vector3.forward * (board ? 0.026f : 0.008f), q * Vector3.left * w, Vector3.up * h, p + q * Vector3.forward * 0.3f, 0, true);
        }

        static void Table(float x, float z, float w, float d, float h, string top, bool shelf, float yaw = 0, float floor = 0)
        {
            var q = Quaternion.Euler(0, yaw, 0); var c = new Vector3(x, floor, z); Beam(top, c + Vector3.up * (h - 0.03f), new Vector3(w, 0.06f, d), q); Beam("iron", c + Vector3.up * (h - 0.1f), new Vector3(w - 0.12f, 0.08f, d - 0.12f), q);
            foreach (var sx in new[] { -1, 1 }) foreach (var sz in new[] { -1, 1 }) Beam("iron", c + q * new Vector3(sx * (w / 2 - 0.08f), h / 2 - 0.04f, sz * (d / 2 - 0.08f)), new Vector3(0.06f, h - 0.08f, 0.06f), q);
            if (shelf) Beam(top, c + Vector3.up * 0.22f, new Vector3(w - 0.1f, 0.035f, d - 0.1f), q);
            Solid("Table", c + Vector3.up * h / 2, new Vector3(w, h, d), q);
        }

        /// <summary>The outline of a flat metal ring around something round.</summary>
        public static Vector2[] Ring2(float y0, float y1, float inner, float outer) => Line(y0, inner, y0, outer, y1, outer, y1, inner);

        /// <summary>A bolt of cloth lying down.</summary>
        static void Bolt(string look, Vector3 at, float yaw, float len = 1.4f, float r = 0.085f)
        {
            var d = Quaternion.Euler(0, yaw, 0) * Vector3.right * len / 2; Tube(look, new[] { at - d, at + d }, r, 10, 0); Tube("paper", new[] { at - d * 1.06f, at + d * 1.06f }, 0.025f, 6, 0, 0);
            foreach (var s in new[] { -1, 1 }) { var n = d.normalized * s; var b = Vector3.up; var side = Vector3.Cross(b, n); for (int i = 0; i < 5; i++) Face(Mat(look), at + d * s * 1.001f, (Quaternion.AngleAxis(i * 36, n) * side) * r * 1.6f, (Quaternion.AngleAxis(i * 36, n) * b) * r * 1.6f, at, 0); }
        }
        static readonly string[] cloths = { "cloth red", "cloth blue", "cloth green", "cloth white", "cloth gray", "fur brown", "fur gray", "fur black", "hessian" };

        /// <summary>Folded cloth, a soft heap.</summary>
        static void Pile(float x, float y, float z, int n, float yaw, float wide = 0.44f)
        {
            y = Under(new[] { new Vector2(x, z), new Vector2(x + 0.1f, z), new Vector2(x - 0.1f, z), new Vector2(x, z + 0.1f), new Vector2(x, z - 0.1f) }, y + 0.12f, y - 0.3f) ?? y;
            for (int i = 0; i < n; i++) { float h = D(0.035f, 0.06f); Beam(cloths[dice.Next(cloths.Length)], new Vector3(x + D(-0.03f, 0.03f), y + h / 2, z + D(-0.03f, 0.03f)), new Vector3(wide + D(-0.06f, 0.06f), h, D(0.3f, 0.4f)), Quaternion.Euler(0, yaw + D(-9, 9), 0)); y += h; }
        }

        static void Suit(int kind, float x, float y, float z, float yaw, float bar, float? barZ = null) { Solid("Suit", new Vector3(x, y + 1.1f, z), new Vector3(0.6f, 1.9f, 0.42f)); Put(suits[kind % 3] + "_Hung", new Vector3(x, y, z), yaw, 1); Tube("iron", new[] { new Vector3(x, y + 1.62f, z) - Quaternion.Euler(0, yaw, 0) * Vector3.forward * 0.2f, new Vector3(x, bar - 0.12f, barZ ?? z), new Vector3(x, bar, barZ ?? z) }, 0.011f, 5, 0, 0); }
        /// <summary>The empty hook in a row of suits. That is where a player can hang and hide.</summary>
        static void FreeHook(float x, float bar, float z) => Tube("iron", new[] { new Vector3(x, bar, z), new Vector3(x, bar - 0.42f, z), new Vector3(x, bar - 0.52f, z - 0.06f), new Vector3(x, bar - 0.46f, z - 0.12f) }, 0.013f, 7, 0.04f, 0);
        static void Head(int kind, float x, float y, float z, float yaw, float scale = 1) { string name = suits[kind % 3] + "_Head"; var at = new Vector3(x, y, z); if (y != 0) at.y = Rest(name, at, yaw, scale) + 0.006f; var b = Put(name, at, yaw, scale); if (at.y < 1.6f) Solid("Head", b.center, b.size * 0.62f); }
        /// <summary>Holds a pipe on the wall.</summary>
        static void Clamp(Vector3 pipe, Vector3 wall) { var d = wall - pipe; Beam("iron", (pipe + wall) / 2, new Vector3(0.05f, 0.05f, d.magnitude + 0.02f), Quaternion.LookRotation(d), 0); }

        public static void Build()
        {
            dice = new System.Random(31);
            Hall(); BreakRoom(); Clock(); Wash(); Store(); Fitting(); Dye(); Boiler(); Pattern(); Dock(); Office(); Records(); Yard(); RoomSigns(); Dirt(); Entry();
            Merry(); Theater(); Stage(); Backstage(); Foyer(); Heads(); Laundry(); Film(); Booth(); Cloak(); Machines(); Hidden(); Throat(); NewSigns(); Notes();
        }

        static void RoomSigns()
        {
            // Every door says where it leads, on both sides.
            void S(string room, float x, float z, float yaw, float y = 2.6f) => Sign("Room_" + room, x, y, z, yaw, 1.05f, 0.35f);
            S("Hall", -12.15f, 1, 270, 3.02f); S("Break", -17, -0.85f, 0); S("Break", -15.5f, -9.15f, 180); S("Dock", -15.5f, -8.85f, 0); S("Wash", -19, 2.85f, 180); S("Wash", -11.85f, 6, 90); S("Hall", -12.15f, 6, 270);
            S("Store", -1, 8.85f, 180); S("Store", -5.2f, 8.85f, 180); S("Fitting", 7.5f, 8.85f, 180); S("Hall", 7.5f, 9.15f, 0); S("Hall", -1, 9.15f, 0); S("Dye", 11.85f, 0.8f, 270, 3.1f); S("Boiler", 11.85f, -6, 270); S("Hall", 12.15f, -6, 90); S("Dock", -5, -8.85f, 0, 3.25f); S("Hall", -5, -9.15f, 180, 3.25f);
            S("Pattern", 7, -8.85f, 0); S("Hall", 7, -9.15f, 180); S("Dye", 20, -3.15f, 180); S("Boiler", 20, -2.85f, 0); S("Boiler", 11.85f, -13, 270); S("Pattern", 12.15f, -13, 90); S("Dock", 2.15f, -15, 90); S("Pattern", 1.85f, -15, 270); S("Fitting", 1.85f, 15.9f, 270, 2.4f); S("Store", 2.15f, 15.9f, 90, 2.4f); S("Fitting", 12.15f, 9.2f, 90, 2.4f);
            S("Office", -11.85f, -1.2f, 90, 6.5f); S("Records", -11.85f, 4, 90, 6.5f);
            Sign("Sign_Exit", -9, 3.62f, -20.55f, 0, 0.9f, 0.34f);
        }

        // ---------- sewing hall ----------

        static void Station(float x, float z, bool away, int i)
        {
            float s = away ? -1 : 1; P("sewing", x, z, away ? 90 : 270, 0, 1); if (i % 5 != 3) P(i % 2 == 0 ? "metal_stool_02" : "folding_wooden_stool", x + D(-0.15f, 0.15f), z - s * D(0.55f, 0.75f), D(0, 360));
            // The machine stands on one half of the table; only the other half has room.
            float side = away ? 1 : -1; if (i % 4 == 2) Head(i, x + side * 0.42f, 0.88f, z, side * 90 + D(-14, 14)); else if (i % 3 != 1) Pile(x + side * 0.37f, 0.88f, z, 1 + i % 3, D(-6, 6), 0.32f);
        }

        static void Hall()
        {
            int i = 0;
            foreach (var x in new[] { -1.7f, 0.5f, 2.7f, 4.7f }) Station(x, -7.1f, true, i++);
            foreach (var x in new[] { -1.4f, 0.8f, 4.4f, 6.4f, 8.9f }) Station(x, -3.7f, false, i++);
            foreach (var x in new[] { -4.6f, 4.6f, 6.8f }) Station(x, 2.5f, true, i++);
            foreach (var x in new[] { -4.4f, 4.4f, 6.6f }) Station(x, 5f, false, i++);
            foreach (var x in new[] { -0.6f, 3.7f }) Hang(x, -7f, 7.5f, 4.4f, 26, true, x > 3 ? 0.6f : 0);
            foreach (var x in new[] { -0.3f, 5.4f }) Hang(x, -3.6f, 7.5f, 4.4f, 26, true);
            foreach (var x in new[] { -4.4f, 5.7f }) Hang(x, 3.8f, 7.5f, 4.4f, 28, true, x < 0 ? 0.5f : 0);
            Hang(-7f, 1.2f, 7.5f, 3f, 20, true); Hang(9.4f, -1f, 7.5f, 3.2f, 20, true);
            Red(-8f, 3.2f, -8.85f, 0, 9); Red(11.85f, 3.2f, -3.4f, 270, 9); Red(-11.85f, 6.2f, 2, 90, 8); Red(3f, 5.8f, 8.85f, 180, 8);
            // Under the catwalk: finished suits waiting for a buyer, and the cloth store.
            for (int k = 0; k < 5; k++) if (k != 2) Suit(k + 1, 2.1f + k * 0.92f, 0.42f, 8.35f, 180 + D(-14, 14), 2.97f, 8.3f); Tube("iron", new[] { new Vector3(1.4f, 2.95f, 8.3f), new Vector3(6.6f, 2.95f, 8.3f) }, 0.022f, 8);
            FreeHook(3.94f, 2.95f, 8.3f); foreach (var hx in new[] { 1.6f, 6.4f }) Tube("iron", new[] { new Vector3(hx, 2.95f, 8.3f), new Vector3(hx, 3.98f, 8.3f) }, 0.015f, 6);
            P("worn_metal_rack", -10.9f, 4.2f, 90); P("worn_metal_rack", -10.9f, 3.1f, 90); for (int k = 0; k < 8; k++) Bolt(cloths[(k * 5) % 9], new Vector3(-10.9f, 0.518f + (k / 2) * 0.49f, 3.1f + (k % 2) * 1.1f), 90, 0.95f);
            P("industrial_storage_cart", -8.1f, -7.3f, 90); Pile(-8.1f, 1.3f, -7f, 4, 10); P("tool_cart", 9.4f, 1.2f, 20); Head(1, 9.3f, 0.95f, 1.2f, 215); P("industrial_storage_cart", 3.2f, 0.6f, 4);
            P("cardboard_box_01", 10.9f, -8.1f, 10); P("cardboard_box_01", 10.4f, -7.4f, 60); P("trashbag", -2.45f, -8.35f, 40); P("industrial_pastic_container", 11.2f, -4.4f, 5); Pile(11.2f, 0.36f, -4.4f, 3, 5, 0.27f); P("ladder_sectioned_01", -11.73f, 7.9f, 90, 0, 1.2f);
            P("dressform", -8.7f, 7.7f, 30); P("dressform", -9.4f, 7.2f, 80); P("korean_fire_extinguisher_01", -3.2f, -8.6f, 0); P("utility_box_01", 11.6f, 3.4f, 270);
            Sign("Sign_Company", 0, 6.35f, -8.83f, 0, 5.2f, 1.34f); Sign("Poster_Family", 4.6f, 2.1f, -8.84f, 0, 0.85f, 1.2f); Sign("Poster_Noise", -11.84f, 2.85f, 3.6f, 90, 0.8f, 1.13f); Sign("Poster_Still", 11.84f, 2.2f, -8f, 270, 0.8f, 1.13f); OnWall("wall_clock", 0, 5.1f, 8.84f, 180, 2.6f);
            // Pipes and cables high on the walls.
            Tube("pipe", new[] { new Vector3(-11.6f, 7f, -8.6f), new Vector3(11.6f, 7f, -8.6f), new Vector3(11.6f, 7f, 8.6f), new Vector3(-11.6f, 7f, 8.6f) }, 0.1f, 12, 0.35f, 1, true); Tube("rust", new[] { new Vector3(11.68f, 0, -2.6f), new Vector3(11.68f, 6.7f, -2.6f), new Vector3(11.68f, 6.7f, 8.7f) }, 0.055f, 10, 0.2f, 1, true);
            foreach (var a in new[] { -9f, -3f, 3f, 9f }) foreach (var s in new[] { -1, 1 }) Clamp(new Vector3(a, 7, s * 8.6f), new Vector3(a, 7, s * 8.87f)); foreach (var a in new[] { -5f, 0f, 5f }) foreach (var s in new[] { -1, 1 }) Clamp(new Vector3(s * 11.6f, 7, a), new Vector3(s * 11.87f, 7, a));
            for (int k = 0; k < 7; k++) { float x0 = -9 + k * 3; Tube("cable", new[] { new Vector3(x0, 6.35f, -3), new Vector3(x0 + 1, 6.0f, -2.9f), new Vector3(x0 + 2, 6.05f, -2.9f), new Vector3(x0 + 3, 6.35f, -3) }, 0.014f, 5, 0.5f, 0); }
            // On the catwalk.
            P("wooden_crate_01", -11.2f, 7.9f, 12, 4); P("cardboard_box_01", 4f, 8.3f, 30, 4); P("dressform", 2.2f, 8.3f, 200, 4); Tubes(-10.95f, 6.6f, 2.5f, true, 7, false, 0, Lamp.Kind.Main, 7.5f); Tubes(1.5f, 6.6f, 7.9f, false, 7, false, 0.8f, Lamp.Kind.Main, 7.5f);
        }

        // ---------- the west wing ----------

        static void BreakRoom()
        {
            P("wooden_table_02", -18.2f, -5.2f, 0, 0, 1.15f); P("plastic_monobloc_chair_01", -18.5f, -6.1f, 5); P("plastic_monobloc_chair_01", -17.7f, -4.2f, 170); P("plastic_monobloc_chair_01", -19.5f, -5.1f, 75); Small("clipboard", -18.4f, 0.92f, -5.2f, 25); Small("modified_thermos", -17.8f, 0.92f, -5.3f); Small("russian_food_cans_01", -18.1f, 0.92f, -4.95f, 40); Small("vintage_flashlight", -17.9f, 0.92f, -4.98f, 60);
            Table(-19.2f, -8.45f, 1.9f, 0.65f, 0.9f, "wood", true); Small("vintage_microwave", -19.65f, 0.9f, -8.5f, 0, 0.62f); Small("vintage_electric_kettle", -18.95f, 0.9f, -8.4f, 40); Small("russian_food_cans_01", -18.65f, 0.9f, -8.35f, 10, 1.3f); Small("bleach_bottle", -18.45f, 0.9f, -8.6f); P("electric_stove", -17.85f, -8.45f, 0);
            P("CoffeeCart_01", -13.1f, -7.7f, 270, 0, 0.9f); P("Shelf_01", -15.3f, -1.29f, 180); Small("russian_food_cans_01", -15.5f, 1.35f, -1.3f, 70, 1.2f); Small("modified_thermos", -15.05f, 1.35f, -1.3f); Small("oil_tin", -15.55f, 0.95f, -1.3f, 30); Small("stationery_supplies", -15.1f, 0.95f, -1.29f, 0); Table(-21.4f, -2.6f, 0.6f, 1.1f, 0.74f, "wood", false); P("Television_01", -21.4f, -2.6f, 100, 0.74f); P("metal_trash_can", -13.1f, -1.5f, 0, 0, 0.7f); P("trashbag", -12.7f, -8.55f, 0);
            Sign("Board_Night", -21.84f, 1.95f, -4.6f, 90, 1.9f, 1.42f); Sign("Poster_Suit", -20.2f, 1.95f, -1.16f, 180, 0.75f, 1.05f); Sign("Poster_Air", -14.1f, 1.95f, -1.16f, 180, 0.75f, 1.05f); OnWall("wall_clock", -18.6f, 2.6f, -1.16f, 180, 1.2f);
            Tube("iron", new[] { new Vector3(-12.6f, 2.72f, -6.6f), new Vector3(-12.6f, 2.72f, -2f) }, 0.024f, 8); foreach (var z in new[] { -6.5f, -4.3f, -2.1f }) Tube("iron", new[] { new Vector3(-12.6f, 2.72f, z), new Vector3(-12.6f, 3.4f, z) }, 0.015f, 6);
            Hang(-18.1f, -5.1f, 3.4f, 1.36f, 9, true, 0, Lamp.Kind.Always); Tubes(-14.4f, 3.3f, -4.4f, true, 5.5f, false, 0.25f, Lamp.Kind.Always); Glow("Board light", new Vector3(-20.9f, 2.9f, -4.6f), new Color(1f, 0.85f, 0.62f), 0.8f, 4f, Lamp.Kind.Always);
        }

        static void Clock()
        {
            for (int k = 0; k < 3; k++) P("locker", -21.12f + k * 1.36f, -0.58f, 0); P("wheelchair_01", -13.4f, -0.2f, 220); P("korean_fire_extinguisher_01", -14.2f, 2.6f, 180); Table(-15.4f, 2.6f, 1.7f, 0.42f, 0.46f, "bench", false); P("metal_trash_can", -21.2f, 2.13f, 90, 0, 0.75f);
            Beam("wood", new Vector3(-15.5f, 1.55f, -0.8f), new Vector3(1.2f, 0.9f, 0.06f)); for (int k = 0; k < 10; k++) Sign("Card_Time", -15.97f + (k % 5) * 0.23f, 1.75f - (k / 5) * 0.42f, -0.776f, 0, 0.17f, 0.32f, false);
            Sign("Poster_Still", -17.4f, 1.9f, 2.84f, 180, 0.8f, 1.13f); Sign("Poster_Noise", -14f, 1.9f, 2.84f, 180, 0.8f, 1.13f); OnWall("vintage_telephone_wall_clock", -13.9f, 1.55f, -0.84f, 0, 1.1f); OnWall("fire_alarm", -12.6f, 1.5f, 2.84f, 180, 1.4f);
            Tubes(-19.6f, 3.3f, 1f, false, 6, true, 0.3f); Tubes(-14.6f, 3.3f, 1f, false, 6, true, 0); Red(-16.2f, 2.7f, 2.85f, 180, 6);
            Tube("pipe", new[] { new Vector3(-21.8f, 3.15f, 2.6f), new Vector3(-12.2f, 3.15f, 2.6f) }, 0.06f, 10, 0.1f, 0, true); Tube("rust", new[] { new Vector3(-21.8f, 3.2f, 2.42f), new Vector3(-12.2f, 3.2f, 2.42f) }, 0.035f, 8, 0.1f, 0); foreach (var x in new[] { -20.5f, -17.2f, -13.6f }) Clamp(new Vector3(x, 3.19f, 2.39f), new Vector3(x, 3.19f, 2.87f));
        }

        static void Wash()
        {
            // A long trough with taps, mirrors above it, and three stalls.
            Beam("tile", new Vector3(-17.4f, 0.72f, 8.5f), new Vector3(4.4f, 0.34f, 0.6f)); Beam("water", new Vector3(-17.4f, 0.885f, 8.5f), new Vector3(4.2f, 0.012f, 0.44f), null, 0); foreach (var x in new[] { -19.3f, -17.4f, -15.5f }) Beam("tile", new Vector3(x, 0.28f, 8.6f), new Vector3(0.2f, 0.56f, 0.36f)); Solid("Trough", new Vector3(-17.4f, 0.5f, 8.5f), new Vector3(4.4f, 1f, 0.65f));
            for (int k = 0; k < 4; k++) { float x = -19 + k * 1.08f; Tube("chrome", new[] { new Vector3(x, 1.2f, 8.84f), new Vector3(x, 1.2f, 8.6f), new Vector3(x, 1.1f, 8.56f) }, 0.016f, 7, 0.05f, 0); Beam("iron", new Vector3(x, 1.75f, 8.835f), new Vector3(0.64f, 0.84f, 0.02f), null, 0); Face(Mat("mirror"), new Vector3(x, 1.75f, 8.82f), Vector3.right * 0.58f, Vector3.up * 0.78f, new Vector3(x, 1, 8), 0); }
            Tube("pipe", new[] { new Vector3(-19.6f, 1.32f, 8.82f), new Vector3(-15.2f, 1.32f, 8.82f), new Vector3(-15.2f, 3.3f, 8.82f) }, 0.024f, 8, 0.1f, 0);
            for (int k = 0; k < 4; k++) { float z = 3.9f + k * 1.15f; Beam("stall", new Vector3(-21.1f, 1.1f, z), new Vector3(1.5f, 1.9f, 0.04f)); foreach (var fx in new[] { -20.42f, -21.2f }) { Beam("iron", new Vector3(fx, 0.09f, z), new Vector3(0.035f, 0.18f, 0.035f), null, 0); Beam("iron", new Vector3(fx, 0.008f, z), new Vector3(0.09f, 0.016f, 0.09f), null, 0); } Beam("iron", new Vector3(-20.36f, 1.1f, z), new Vector3(0.03f, 1.94f, 0.06f), null, 0); Solid("Stall", new Vector3(-21.1f, 1.1f, z), new Vector3(1.5f, 1.9f, 0.06f)); if (k < 3) { Beam("stall", new Vector3(-20.36f, 1.1f, z + 0.2f), new Vector3(0.04f, 1.9f, 0.36f)); Beam("tile", new Vector3(-21.45f, 0.22f, z + 0.56f), new Vector3(0.5f, 0.44f, 0.36f)); Beam("tile", new Vector3(-21.75f, 0.62f, z + 0.56f), new Vector3(0.18f, 0.5f, 0.44f)); Beam("black", new Vector3(-21.42f, 0.45f, z + 0.56f), new Vector3(0.44f, 0.03f, 0.34f)); } }
            P("locker", -14.2f, 3.55f, 0); P("locker", -15.6f, 3.55f, 0); Table(-15.4f, 5.5f, 1.8f, 0.4f, 0.46f, "bench", false); P("rubber_boots", -16.82f, 3.5f, 0); P("WetFloorSign_01", -17.8f, 5.2f, 30); P("plastic_broom", -14.72f, 8.57f, 180, 0, 1, false); P("dustpan", -14.36f, 8.3f, 40, 0, 1, false); Small("all_purpose_cleaner", -15.6f, 0.9f, 8.55f, 30);
            Tubes(-17.2f, 3.3f, 6.2f, false, 6.5f, true, 1.2f); Red(-12.15f, 2.8f, 4.6f, 270, 5);
        }

        // ---------- north ----------

        static void Store()
        {
            // Racks make narrow lanes. The figures that move stand between them.
            foreach (var (x, z, yaw) in new[] { (-3.4f, 11.6f, 0f), (-0.6f, 11.6f, 0f), (-3.4f, 17.2f, 0f), (-0.6f, 17.2f, 0f), (-10.6f, 11.62f, 90f), (-10.6f, 17f, 90f), (-4.6f, 20.2f, 0f), (-8.8f, 20.2f, 0f), (0.9f, 20.6f, 90f) }) P(Mathf.Abs(x) > 4 && yaw > 0 ? "steel_frame_shelves_03" : "worn_metal_rack", x, z, yaw, 0, yaw == 0 ? 1.15f : 1);
            // The tall heads only fit on top. The small ones look out between the shelves.
            for (int k = 0; k < 6; k++) { float x = new[] { -3.4f, -0.6f, -3.4f, -0.6f, -4.6f, -8.8f }[k], z = new[] { 11.6f, 11.6f, 17.2f, 17.2f, 20.2f, 20.2f }[k]; Head(k % 2 == 0 ? 1 : 0, x + D(-0.08f, 0.08f), 2.2f, z, D(-30, 30) + (k % 2) * 180); Head(k % 2 == 0 ? 0 : 2, x + 0.1f, 1.08f, z, D(-10, 10) + (k % 2) * 180, 0.78f); Pile(x - 0.2f, 0.5f, z, 3 + k % 3, D(-8, 8)); Pile(x + 0.22f, 1.63f, z, 2 + k % 4, D(-8, 8)); Pile(x - 0.25f, 1.63f, z, 1 + k % 3, D(-8, 8)); }
            P("wooden_military_crate", -11.1f, 22.12f, 90); P("wooden_crate_02", -9.8f, 22.2f, 10); P("wooden_crate_01", -9.9f, 22.2f, 20, 0.46f); P("cardboard_box_01", -1.5f, 22.3f, 5); P("cardboard_box_01", -1.4f, 22.2f, 30, 0.34f); P("cardboard_box_01", -2.1f, 22.4f, 80); P("dressform", -11.2f, 14.2f, 90); P("dressform", -11.3f, 15f, 60); P("dressform", 1.2f, 9.8f, 200); P("hand_truck", 1.3f, 17.4f, 250); P("throw_pillows_01", -4.9f, 22.3f, 10, 0, 1.2f);
            // Sheets thrown over something tall.
            foreach (var (x, z, k) in new[] { (-9.2f, 18.6f, 0), (-5.2f, 12.2f, 1), (-2.2f, 21f, 2), (-11.1f, 9.78f, 0) }) { Put("Sheet_" + k, new Vector3(x, 0, z), Quaternion.Euler(0, x * 37, 0), Vector3.one, true, At.Floor, k == 1 ? "cloth gray thin" : "cloth white thin"); Solid("Sheet", new Vector3(x, 1, z), new Vector3(0.7f, 2, 0.6f)); }
            Hang(-8.8f, 12f, 4.6f, 1.7f, 12, true, 0.4f); Hang(-2f, 14.6f, 4.6f, 1.7f, 12, true); Hang(-4.9f, 18.8f, 4.6f, 1.7f, 11, true, 1f); Red(-11.85f, 3f, 19.4f, 90, 7); Red(1.85f, 3.2f, 11.4f, 270, 7);
            Sign("Poster_Sunday", -11.84f, 2.2f, 14.6f, 90, 0.85f, 1.2f);
        }

        static void Fitting()
        {
            // A round stage in front of three tall mirrors, red curtains, and the hooks he uses.
            using (Track("round stage")) { var stage = new Vector3(4.2f, 0, 16.4f); Lathe("wood", stage, Vector3.up, Line(0, 1.3f, 0.03f, 1.3f, 0.04f, 1.26f, 0.165f, 1.26f, 0.175f, 1.31f, 0.212f, 1.31f, 0.222f, 1.3f, 0.222f, 1.13f), 44, 1); Disc("carpet red", stage + Vector3.up * 0.226f, 1.14f, 44); Lathe("brass", stage, Vector3.up, Line(0.221f, 1.165f, 0.23f, 1.16f, 0.23f, 1.128f, 0.224f, 1.12f), 44, 0); for (int i = 0; i < 18; i++) { float a = i * Mathf.PI / 9; Lathe("brass", stage + new Vector3(Mathf.Cos(a) * 1.258f, 0.102f, Mathf.Sin(a) * 1.258f), new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), Line(0, 0.012f, 0.006f, 0.009f, 0.009f, 0), 8, 0); } for (int i = 0; i < 6; i++) Solid("Stage", stage + Vector3.up * 0.111f, new Vector3(0.673f, 0.222f, 2.51f), Quaternion.Euler(0, i * 30, 0)); }
            for (int k = -1; k <= 1; k++) { var q = Quaternion.Euler(0, 180 + k * 32, 0); var p = new Vector3(4.2f + k * 1.15f, 1.3f, 18.35f - Mathf.Abs(k) * 0.32f); Beam("wood", p, new Vector3(1.05f, 2.3f, 0.06f), q); Face(Mat("mirror"), p + q * Vector3.forward * 0.035f, q * Vector3.left * 0.92f, Vector3.up * 2.16f, p + q * Vector3.forward * 0.4f, 0); foreach (var s in new[] { -1, 1 }) Beam("wood", new Vector3(p.x, 0.09f, p.z) + q * new Vector3(s * 0.4f, 0, 0), new Vector3(0.07f, 0.18f, 0.42f), q); Solid("Mirror", p, new Vector3(1.05f, 2.4f, 0.1f), q); }
            void Curtain(Vector3 a, Vector3 b, string look, Vector3 wall) { Shell.Drape(look, a, b, 0.03f, 2.898f, 0.12f, 0.05f); Tube("brass", new[] { a + Vector3.up * 2.93f, b + Vector3.up * 2.93f }, 0.016f, 10); foreach (var e in new[] { a, b }) { var p = Vector3.Lerp(e, (a + b) / 2, 0.02f) + Vector3.up * 2.93f; Tube("brass", new[] { p, p + wall }, 0.011f, 8, 0, 0); Lathe("brass", p + wall, -wall.normalized, Line(0, 0.034f, 0.008f, 0.034f, 0.014f, 0.012f), 14, 0); Lathe("brass", e + Vector3.up * 2.93f, (e - (a + b) / 2).normalized, Line(-0.004f, 0.016f, 0.004f, 0.026f, 0.022f, 0.028f, 0.036f, 0.016f, 0.04f, 0), 12, 0); } var d = b - a; int n = Mathf.Max(3, Mathf.RoundToInt(d.magnitude / 0.24f)); for (int i = 0; i <= n; i++) Lathe("brass", Vector3.Lerp(a, b, Mathf.Lerp(0.02f, 0.98f, i / (float)n)) + Vector3.up * 2.922f, d.normalized, Line(-0.005f, 0.017f, -0.005f, 0.03f, 0.005f, 0.03f, 0.005f, 0.017f), 14, 0); }
            Curtain(new Vector3(2.42f, 0, 18.7f), new Vector3(3.5f, 0, 18.7f), "cloth red", Vector3.forward * 0.15f); Curtain(new Vector3(8.5f, 0, 18.7f), new Vector3(11.7f, 0, 18.7f), "cloth red", Vector3.forward * 0.15f); Curtain(new Vector3(2.3f, 0, 16.6f), new Vector3(2.3f, 0, 18.58f), "cloth red", Vector3.left * 0.15f);
            Tube("iron", new[] { new Vector3(8.2f, 2.72f, 17.4f), new Vector3(11.6f, 2.72f, 17.4f) }, 0.035f, 9); foreach (var x in new[] { 8.4f, 11.4f }) Tube("iron", new[] { new Vector3(x, 2.72f, 17.4f), new Vector3(x, 4.6f, 17.4f) }, 0.025f, 7);
            P("sewing", 3f, 11.6f, 0, 0, 1); P("metal_stool_02", 3.7f, 11.7f, 10); P("dressform", 3.1f, 13f, 60); P("tool_cart", 10.9f, 13.6f, 90); Small("medical_box", 10.9f, 0.95f, 13.4f, 100); Small("pliers", 10.7f, 0.95f, 13.9f, 40); Small("measuring_tape_01", 11.1f, 0.95f, 14f, 10); P("wheelchair_01", 9.6f, 15.6f, 200); P("Shelf_01", 11.71f, 15.8f, 270); for (int k = 0; k < 4; k++) Bolt(cloths[k * 2], new Vector3(4.7f + k * 0.21f, 0.09f, 9.45f), 90, 0.9f);
            Head(0, 11.3f, 0, 14.8f, 250); Hang(4.2f, 16f, 4.6f, 1.6f, 14, true); Hang(3.25f, 11.6f, 4.6f, 2.3f, 6, false); Hang(9.8f, 12.2f, 4.6f, 1.7f, 10, true, 0.7f); Tube("cable", new[] { new Vector3(9.8f, 4.6f, 15f), new Vector3(9.8f, 3.02f, 15f) }, 0.012f, 6, 0, 0); Lathe("black", new Vector3(9.8f, 2.94f, 15f), Vector3.up, Line(0, 0, 0, 0.026f, 0.09f, 0.026f, 0.11f, 0), 12, 0); Lathe("lamp on", new Vector3(9.8f, 2.83f, 15f), Vector3.up, Line(0, 0, 0.012f, 0.03f, 0.045f, 0.042f, 0.08f, 0.034f, 0.12f, 0.016f), 14, 0); Glow("Hook light", new Vector3(9.8f, 2.8f, 15f), new Color(1f, 0.74f, 0.46f), 5f, 6.5f, Lamp.Kind.Always); Red(9.9f, 3.4f, 18.85f, 180, 8);
            Sign("Poster_Suit", 10.2f, 2f, 9.16f, 0, 0.85f, 1.2f); Sign("Poster_Smile", 5.4f, 2f, 9.16f, 0, 0.85f, 1.2f);
        }

        // ---------- east ----------

        public static readonly (float, float, string)[] vats = { (15f, 3.2f, "red"), (15f, 7.8f, "blue"), (23.4f, 3.2f, "yellow"), (23.4f, 7.8f, "green") };
        static void Dye()
        {
            foreach (var (x, z, c) in vats)
            {
                var p = new Vector3(x, 0, z); Tube("vat", new[] { p, p + Vector3.up * 1.05f }, 1.25f, 28, 0); for (int s = 0; s < 14; s++) { var q = Quaternion.Euler(0, s * 360f / 14, 0); Beam("rust", p + q * new Vector3(0, 0.52f, 1.265f), new Vector3(0.05f, 1.02f, 0.03f), q, 0); } Lathe("rust", p, Vector3.up, Line(1.02f, 1.24f, 1.02f, 1.31f, 1.1f, 1.31f), 28, 0); Lathe("rust", p, Vector3.up, Line(0.42f, 1.24f, 0.42f, 1.28f, 0.48f, 1.28f, 0.48f, 1.24f), 28, 0); Disc("dye " + c, p + Vector3.up * 0.93f, 1.24f, 28, 0); Disc("rust", p + Vector3.up * 1.1f, 1.31f, 28, 0);
                Disc("dye " + c, p + Vector3.up * 1.104f, 1.18f, 28, 0); foreach (var a in new[] { 0f, 90f, 45f, 135f }) Solid("Vat", p + Vector3.up * 0.55f, new Vector3(2.36f, 1.1f, 1.05f), Quaternion.Euler(0, a, 0));
                float wall = x < 19 ? 12.35f : 25.65f; Tube("pipe", new[] { new Vector3(wall, 3.4f, z), new Vector3(wall + (x < 19 ? 1.4f : -1.4f), 3.4f, z), new Vector3(wall + (x < 19 ? 1.4f : -1.4f), 1.5f, z) }, 0.07f, 10, 0.3f, 1, true);
            }
            foreach (var x in new[] { 12.35f, 25.65f }) Tube("pipe", new[] { new Vector3(x, 3.4f, x < 19 ? 1.6f : -2.7f), new Vector3(x, 3.4f, 12.8f), new Vector3(x, 0, 12.8f) }, 0.09f, 11, 0.3f, 1, true);
            // Cloth drying high under the roof.
            for (int k = 0; k < 7; k++) { float z = 1.4f + k * 1.6f, x0 = k % 2 == 0 ? 20.6f : 16.2f; Tube("cable", new[] { new Vector3(12.1f, 4.7f, z), new Vector3(25.9f, 4.7f, z) }, 0.008f, 4, 0, 0); for (int j = 0; j < 2; j++) { float wx = x0 + j * 1.9f + D(-0.3f, 0.3f); foreach (var s in new[] { -0.24f, 0.24f }) Beam("wood", new Vector3(wx + s, 4.69f, z), new Vector3(0.022f, 0.1f, 0.1f), null, 0); Put("Wet_" + (k + j) % 3, new Vector3(wx, 4.71f, z), Quaternion.Euler(0, dice.Next(2) * 180, 0), Vector3.one, true, At.Top, cloths[(k * 3 + j) % 5] + " thin"); if ((k + j) % 3 == 2) Beam("wood", new Vector3(wx, 4.7f, z), new Vector3(0.84f, 0.03f, 0.17f), null, 0); } }
            P("Barrel_01", 13f, 11.9f, 0); P("Barrel_02", 13.7f, 12.3f, 50); P("barrel_03", 25.2f, 11.8f, 20); P("barrel_03", 24.5f, 12.3f, 80); P("Barrel_01", 25.2f, 0.3f, 80); P("plastic_container", 21.2f, 12.4f, 10); P("plastic_jerrycan", 20.4f, 12.5f, 30); P("steel_frame_shelves_02", 17.2f, 12.5f, 180); P("steel_frame_shelves_02", 17.9f, 12.5f, 180); foreach (var k in new[] { 0, 1, 2, 3 }) { Small("plastic_jerrycan", 17.2f + (k % 2) * 0.7f, 0.67f + (k / 2) * 0.51f, 12.5f, k * 70, 0.8f); }
            P("utility_box_02", 25.6f, -1.8f, 270); Put("garden_hose_wall_mounted_01", new Vector3(13.4f, 1.53f, -2.85f), 0, 1.2f, true, At.Back); P("wooden_ladder", 21.4f, 9.4f, 50); P("rubber_boots", 14.2f, -2.4f, 10); P("metal_trash_can", 16.2f, -2.4f, 5, 0, 0.8f); P("WetFloorSign_01", 17.4f, 5.4f, 70);
            Hang(15.2f, 5.5f, 6f, 2.4f, 18, true); Hang(23f, 5.5f, 6f, 2.4f, 18, true, 0.6f); Hang(19f, 0.8f, 6f, 2.2f, 15, true); Hang(19f, 10.6f, 6f, 2.2f, 14, true, 1.1f); Red(25.85f, 3.8f, 5.5f, 270, 9); Red(16.4f, 3.6f, -2.85f, 0, 8); Sign("Poster_Air", 17.9f, 2f, -2.84f, 0, 0.85f, 1.2f);
        }

        static void Boiler()
        {
            Kettle(); Pumps();
            Shell.Make("Fire", new Vector3(20.8f, 0.85f, -10.6f), Vector3.down, Lamp.Kind.Always, new Color(1f, 0.42f, 0.12f), 6, 8, 180, false, 0, Vector3.zero, Vector3.zero, "lamp on", false);
            // From the side one looks into the fire hole at a wall of soot. This makes it glow.
            Shell.Make("Embers", new Vector3(22.5f, 1.0f, -10.6f), Vector3.left, Lamp.Kind.Always, new Color(1f, 0.36f, 0.08f), 1.3f, 1.5f, 180, false, 0, Vector3.zero, Vector3.zero, "lamp on", false);
            Tube("rust", new[] { new Vector3(24.9f, 2.3f, -10.6f), new Vector3(24.9f, 5f, -10.6f) }, 0.32f, 20, 0, 1, true); Tube("pipe", new[] { new Vector3(23.4f, 2.8f, -10.6f), new Vector3(23.4f, 3.9f, -10.6f), new Vector3(23.4f, 3.9f, -9f), new Vector3(12.4f, 3.9f, -9f) }, 0.13f, 14, 0.4f, 1, true); Tube("pipe", new[] { new Vector3(25.5f, 0, -4f), new Vector3(25.5f, 4.3f, -4f), new Vector3(12.4f, 4.3f, -4f) }, 0.09f, 11, 0.3f, 1, true); Tube("rust", new[] { new Vector3(25.6f, 0, -4.4f), new Vector3(25.6f, 4.1f, -4.4f), new Vector3(12.4f, 4.1f, -4.4f) }, 0.05f, 9, 0.25f, 1, true);
            P("utility_box_02", 14.6f, -16.5f, 0); P("utility_box_01", 13.7f, -16.5f, 0); P("utility_box_02", 18.2f, -16.5f, 0); P("portable_generator", 20.4f, -15.9f, 90); P("old_military_compressor", 25f, -15.2f, 180); P("Barrel_01", 12.8f, -9.2f, 0); P("barrel_03", 12.9f, -10f, 30); P("propane_tank", 24.6f, -6.2f, 0); P("small_lpg_tank", 25.2f, -6.5f, 40); P("cement_bag", 17.6f, -4f, 80); P("cement_bag", 17.62f, -4.02f, 88, 0.18f); P("cement_bag", 18.5f, -3.9f, 90); P("tool_cart", 13f, -7.6f, 90); Small("pipe_wrench", 13f, 0.97f, -7.5f, 20); Small("oil_tin", 12.9f, 0.97f, -7.9f, 60); Small("small_oil_can_01", 13.1f, 0.97f, -7.2f, 200); P("metal_tool_chest", 19.3f, -16.55f, 0); P("ladder_sectioned_01", 25.7f, -8f, 270, 0, 1.3f); P("metal_jerrycan", 21.4f, -16.4f, 10); P("metal_jerrycan", 21.8f, -16.5f, 25);
            for (int k = 0; k < 9; k++) { float x = 14f + k * 0.5f; Tube("cable", new[] { new Vector3(x, 1.1f, -16.834f), new Vector3(x, 4.7f - k * 0.05f, -16.834f), new Vector3(12.3f, 4.7f - k * 0.05f, -16.834f) }, 0.018f, 5, 0.12f, 0); }
            Hang(16.5f, -14f, 5f, 1.9f, 14, true); Hang(17f, -7.2f, 5f, 1.9f, 13, true, 0.5f); Tubes(20f, 4.4f, -13f, true, 6, false, 0, Lamp.Kind.Main, 5); Red(12.15f, 3.2f, -15.4f, 90, 9); Red(20f, 3.4f, -3.15f, 180, 8); Sign("Poster_Head", 16.6f, 2f, -3.16f, 180, 0.85f, 1.2f);
        }

        /// <summary>The boiler with its furnace. The open fire door looks west, into the room.</summary>
        static void Kettle()
        {
            const float X = 22f, Y = 1.46f, Z = -10.6f; var west = Vector3.left; var east = Vector3.right; var mid = new Vector3(X, Y, Z); var fire = new Vector3(X, 0.95f, Z);
            Beam("wall old brick", new Vector3(23.8f, 0.15f, Z), new Vector3(3.9f, 0.3f, 2.1f)); foreach (var x in new[] { 22.7f, 24.8f }) { Beam("iron", new Vector3(x, 0.42f, Z), new Vector3(0.3f, 0.26f, 1.75f)); Beam("iron", new Vector3(x, 0.62f, Z + 0.74f), new Vector3(0.24f, 0.4f, 0.22f)); Beam("iron", new Vector3(x, 0.62f, Z - 0.74f), new Vector3(0.24f, 0.4f, 0.22f)); }
            Lathe("pipe", mid, east, Line(0.03f, 0.98f, 3.3f, 0.98f, 3.42f, 0.93f, 3.52f, 0.78f, 3.58f, 0.45f, 3.6f, 0), 40);
            foreach (var x in new[] { 1.05f, 2.15f, 3.2f }) { Lathe("rust", mid, east, Line(x - 0.07f, 0.98f, x - 0.07f, 1.0f, x + 0.07f, 1.0f, x + 0.07f, 0.98f), 40); foreach (var o in new[] { -0.035f, 0.035f }) Rivets("rust", mid + east * (x + o), east, east, 0.998f, 36, 0.016f, false); }
            // The front plate with the hole of the fire, and the glow behind it.
            Holed("iron", mid + west * 0.05f, west, 1.06f, fire + west * 0.05f, 0.33f); Lathe("iron", mid, east, Line(-0.05f, 1.06f, 0.05f, 1.06f, 0.05f, 0.98f), 40); Rivets("iron", mid + west * 0.05f, east, west, 1.0f, 32, 0.02f, true);
            Lathe("iron", fire, west, Line(0.05f, 0.42f, 0.1f, 0.42f, 0.12f, 0.4f, 0.12f, 0.33f, 0.05f, 0.33f), 28); Lathe("soot", fire, west, Line(-0.8f, 0.33f, 0.06f, 0.33f).Reverse().ToArray(), 24, 0); Face(Mat("Lit_Fire"), fire + new Vector3(0.78f, 0, 0), Vector3.back * 0.7f, Vector3.up * 0.7f, fire + west, 0, true); Heap("coal", fire + new Vector3(0.4f, -0.3f, 0), 0.3f, 0.12f, 40, 0.07f, 5); Heap("ember", fire + new Vector3(0.42f, -0.27f, 0), 0.26f, 0.1f, 14, 0.055f, 8);
            for (int k = -3; k <= 3; k++) Tube("iron", new[] { fire + new Vector3(0.02f, -0.24f, k * 0.075f), fire + new Vector3(0.75f, -0.24f, k * 0.075f) }, 0.014f, 6, 0);
            // The fire door stands open.
            float open = 118f * Mathf.Deg2Rad; var hinge = fire + new Vector3(-0.12f, 0, 0.42f); var door = hinge + new Vector3(-Mathf.Sin(open), 0, -Mathf.Cos(open)) * 0.42f; var face = new Vector3(-Mathf.Cos(open), 0, Mathf.Sin(open)); Lathe("iron", door, face, Line(-0.035f, 0, -0.035f, 0.35f, 0, 0.4f, 0.03f, 0.4f, 0.045f, 0.37f, 0.045f, 0.12f, 0.07f, 0.1f, 0.07f, 0), 28); Rivets("iron", door + face * 0.04f, face, face, 0.31f, 14, 0.016f, true); Tube("iron", new[] { hinge + Vector3.down * 0.22f, hinge + Vector3.up * 0.22f }, 0.03f, 10, 0);
            // Two small doors for the soot, closed with a bar and a hand nut.
            foreach (var z in new[] { -0.36f, 0.36f })
            {
                var c = new Vector3(X - 0.05f, 2.02f, Z + z); Lathe("iron", c, west, Line(0, 0.25f, 0.03f, 0.25f, 0.045f, 0.235f, 0.06f, 0.1f, 0.065f, 0), 24); Rivets("iron", c + west * 0.035f, west, west, 0.215f, 10, 0.012f, true); Beam("rust", c + west * 0.085f, new Vector3(0.035f, 0.06f, 0.56f), Quaternion.Euler(z > 0 ? 25 : -25, 0, 0)); Wheel("rust", c + west * 0.14f, west, 0.085f); Tube("rust", new[] { c + west * 0.06f, c + west * 0.14f }, 0.014f, 7, 0, 0);
            }
            // Pressure dial, water glasses and the valves around them.
            var dial = new Vector3(X - 0.05f, 1.55f, Z); Tube("brass", new[] { dial, dial + west * 0.07f }, 0.022f, 10, 0); dial += west * 0.07f; Lathe("brass", dial, west, Line(0, 0, 0, 0.15f, 0.05f, 0.15f, 0.062f, 0.142f, 0.062f, 0.126f, 0.042f, 0.126f), 28); Lathe("whitepaint", dial, west, Line(0.04f, 0.127f, 0.0401f, 0), 28, 0); for (int k = 0; k < 11; k++) { float a = (130 - k * 26) * Mathf.Deg2Rad; var r = new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)); Beam(k > 8 ? "hazard red" : "black", dial + west * 0.041f + r * 0.103f, new Vector3(0.002f, 0.022f, k % 5 == 0 ? 0.008f : 0.004f), Quaternion.Euler(a * Mathf.Rad2Deg, 0, 0), 0); } Beam("black", dial + west * 0.044f + Quaternion.Euler(-26, 0, 0) * Vector3.up * 0.035f, new Vector3(0.003f, 0.1f, 0.006f), Quaternion.Euler(-26, 0, 0), 0); Lathe("brass", dial, west, Line(0.041f, 0.012f, 0.05f, 0.011f, 0.052f, 0), 10, 0);
            foreach (var z in new[] { -0.68f, 0.68f }) { var g = new Vector3(X - 0.16f, 1.4f, Z + z); Tube("chrome", new[] { g + Vector3.down * 0.17f, g + Vector3.up * 0.17f }, 0.014f, 8, 0); foreach (var y in new[] { -0.19f, 0.19f }) { Tube("brass", new[] { g + new Vector3(0.12f, y, 0), g + new Vector3(-0.045f, y, 0) }, 0.02f, 8, 0); Tube("brass", new[] { g + new Vector3(0, y - 0.035f, 0), g + new Vector3(0, y + 0.035f, 0) }, 0.026f, 8, 0); Beam("brass", g + new Vector3(-0.055f, y, 0), new Vector3(0.012f, 0.07f, 0.02f), Quaternion.Euler(20, 0, 0), 0); } }
            // The dome for the steam, a safety valve and the main valve on top.
            Lathe("pipe", new Vector3(23.4f, 2.36f, Z), Vector3.up, Line(0, 0.42f, 0.08f, 0.42f, 0.08f, 0.33f, 0.34f, 0.33f, 0.44f, 0.28f, 0.49f, 0.18f, 0.51f, 0), 28); Rivets("pipe", new Vector3(23.4f, 2.44f, Z), Vector3.up, Vector3.up, 0.375f, 16, 0.016f, true); Lathe("brass", new Vector3(22.6f, 2.4f, Z), Vector3.up, Line(0, 0.09f, 0.05f, 0.09f, 0.05f, 0.05f, 0.18f, 0.05f, 0.2f, 0.075f, 0.32f, 0.075f, 0.35f, 0.05f, 0.4f, 0), 16); Beam("rust", new Vector3(22.78f, 2.7f, Z), new Vector3(0.45f, 0.025f, 0.04f)); Lathe("iron", new Vector3(24.9f, 2.28f, Z), Vector3.up, Line(0, 0.5f, 0.09f, 0.5f, 0.1f, 0.34f), 24); Wheel("rust", new Vector3(23.4f, 3.3f, Z + 0.32f), Vector3.forward, 0.16f); Tube("iron", new[] { new Vector3(23.4f, 3.3f, Z), new Vector3(23.4f, 3.3f, Z + 0.33f) }, 0.025f, 8, 0); Lathe("iron", new Vector3(23.4f, 3.14f, Z), Vector3.up, Line(0, 0.13f, 0, 0.2f, 0.05f, 0.2f, 0.07f, 0.17f, 0.25f, 0.17f, 0.27f, 0.2f, 0.32f, 0.2f, 0.32f, 0.13f), 18);
            // Feed pipes along the side, and coal.
            Tube("rust", new[] { new Vector3(25.3f, 0, -9.35f), new Vector3(25.3f, 1.15f, -9.35f), new Vector3(22.35f, 1.15f, -9.35f), new Vector3(22.35f, 1.15f, -9.7f) }, 0.035f, 10, 0.12f, 1, true); Wheel("brass", new Vector3(23.6f, 1.36f, -9.35f), Vector3.up, 0.08f); Tube("brass", new[] { new Vector3(23.6f, 1.12f, -9.35f), new Vector3(23.6f, 1.36f, -9.35f) }, 0.02f, 8, 0); Lathe("brass", new Vector3(23.5f, 1.15f, -9.35f), east, Line(0, 0.036f, 0, 0.055f, 0.2f, 0.055f, 0.2f, 0.036f), 12, 0);
            Heap("coal", new Vector3(22.7f, 0, -14.1f), 0.9f, 0.48f, 210, 0.13f, 3); Mound("Coal", new Vector3(22.7f, 0, -14.1f), 0.94f); Tube("wood", new[] { new Vector3(22.35f, 0.42f, -13.75f), new Vector3(21.95f, 1.4f, -13.25f) }, 0.018f, 8, 0); Beam("iron", new Vector3(22.42f, 0.27f, -13.83f), new Vector3(0.24f, 0.32f, 0.012f), Quaternion.Euler(-24, 38, 0)); Solid("Boiler", new Vector3(23.8f, 1.2f, Z), new Vector3(3.9f, 2.4f, 2.1f));
            // The water tank in the corner.
            var tank = new Vector3(24.6f, 0, -4.6f); Lathe("rust", tank, Vector3.up, Line(0.12f, 0, 0.12f, 0.6f, 2.35f, 0.6f, 2.5f, 0.52f, 2.56f, 0.3f, 2.58f, 0), 28); foreach (var y in new[] { 0.6f, 1.25f, 1.9f }) Lathe("rust", tank, Vector3.up, Line(y, 0.6f, y, 0.62f, y + 0.08f, 0.62f, y + 0.08f, 0.6f), 28); for (int k = 0; k < 3; k++) Beam("iron", tank + Quaternion.Euler(0, k * 120, 0) * new Vector3(0, 0.07f, 0.5f), new Vector3(0.12f, 0.16f, 0.12f), Quaternion.Euler(0, k * 120, 0)); Solid("Tank", tank + Vector3.up * 1.25f, new Vector3(1.15f, 2.5f, 1.15f));
        }

        static void Wheel(string look, Vector3 at, Vector3 axis, float radius)
        {
            float t = radius * 0.11f; Lathe(look, at, axis, Enumerable.Range(0, 9).Select(k => new Vector2(-Mathf.Cos(k * Mathf.PI / 4) * t, radius + Mathf.Sin(k * Mathf.PI / 4) * t)).ToArray(), 24, 0); Lathe(look, at, axis, Line(-t * 1.4f, 0, -t * 1.4f, radius * 0.24f, t * 1.4f, radius * 0.24f, t * 1.4f, 0), 12, 0);
            var turn = Quaternion.LookRotation(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.forward : Vector3.up); for (int k = 0; k < 5; k++) { var d = turn * Quaternion.Euler(0, 0, k * 72) * Vector3.up; Tube(look, new[] { at + d * radius * 0.15f, at + d * radius * 0.98f }, t * 0.75f, 6, 0, 0); }
        }

        /// <summary>Two pumps on a plinth in the middle of the boiler room. Something to walk around, and to stand behind.</summary>
        static void Pumps()
        {
            var c = new Vector3(17f, 0, -10.4f); Beam("floor worn", c + Vector3.up * 0.09f, new Vector3(2.9f, 0.18f, 1.25f)); Beam("yellow", c + new Vector3(0, 0.183f, 0.6f), new Vector3(2.9f, 0.008f, 0.05f), null, 0); Beam("yellow", c + new Vector3(0, 0.183f, -0.6f), new Vector3(2.9f, 0.008f, 0.05f), null, 0);
            for (int k = 0; k < 2; k++)
            {
                var m = c + new Vector3(-0.72f + k * 1.44f, 0.56f, 0.05f); var back = Vector3.back; foreach (var z in new[] { -0.36f, -0.08f, 0.3f }) Beam("iron", m + new Vector3(0, -0.26f, z), new Vector3(0.34f, 0.24f, 0.07f));
                var fins = new System.Collections.Generic.List<Vector2> { new Vector2(0, 0), new Vector2(0, 0.17f), new Vector2(0.05f, 0.2f) }; for (int i = 0; i < 11; i++) { float x = 0.06f + i * 0.032f; fins.Add(new Vector2(x, 0.225f)); fins.Add(new Vector2(x + 0.012f, 0.225f)); fins.Add(new Vector2(x + 0.012f, 0.195f)); fins.Add(new Vector2(x + 0.03f, 0.195f)); } fins.Add(new Vector2(0.43f, 0.21f)); fins.Add(new Vector2(0.5f, 0.17f)); fins.Add(new Vector2(0.52f, 0)); Lathe(k == 0 ? "girder" : "pipe", m + Vector3.forward * -0.02f, back, fins, 24); Beam("iron", m + new Vector3(0.2f, 0.12f, -0.25f), new Vector3(0.14f, 0.13f, 0.18f)); Tube("cable", new[] { m + new Vector3(0.27f, 0.1f, -0.25f), m + new Vector3(0.5f, -0.1f, -0.25f), m + new Vector3(0.55f, -0.37f, -0.3f) }, 0.014f, 6, 0.2f, 0);
                Lathe("iron", m + Vector3.forward * 0.02f, Vector3.forward, Line(0, 0.05f, 0.09f, 0.05f), 12, 0); Lathe("redpaint", m + Vector3.forward * 0.12f, Vector3.forward, Line(0, 0.04f, 0.01f, 0.2f, 0.04f, 0.27f, 0.14f, 0.29f, 0.24f, 0.27f, 0.27f, 0.2f, 0.28f, 0.13f, 0.36f, 0.13f, 0.36f, 0.19f, 0.4f, 0.19f, 0.4f, 0), 28); Rivets("iron", m + Vector3.forward * 0.52f, Vector3.forward, Vector3.forward, 0.16f, 8, 0.018f, true);
                float px = m.x + 0.2f; Tube("pipe", new[] { new Vector3(px, 0.6f, m.z + 0.26f), new Vector3(px, 4.4f, m.z + 0.26f), new Vector3(px, 4.4f, -9f + 0.02f), new Vector3(px, 3.95f, -9f) }, 0.075f, 14, 0.25f, 1, true); Lathe("iron", new Vector3(px, 1.32f, m.z + 0.26f), Vector3.up, Line(0, 0.076f, 0, 0.13f, 0.035f, 0.13f, 0.05f, 0.1f, 0.2f, 0.1f, 0.215f, 0.13f, 0.25f, 0.13f, 0.25f, 0.076f), 16); Tube("iron", new[] { new Vector3(px, 1.445f, m.z + 0.26f), new Vector3(px, 1.445f, m.z + 0.5f) }, 0.02f, 8, 0); Wheel("redpaint", new Vector3(px, 1.445f, m.z + 0.5f), Vector3.forward, 0.12f);
                Tube("rust", new[] { m + new Vector3(0, 0, 0.5f), m + new Vector3(0, 0, 0.72f), new Vector3(m.x, -0.05f, m.z + 0.72f) }, 0.065f, 12, 0.15f, 1, true);
            }
            Solid("Pumps", c + Vector3.up * 0.6f, new Vector3(2.9f, 1.2f, 1.3f));
        }

        // ---------- south ----------

        static void Pattern()
        {
            Table(6.9f, -12.6f, 3.4f, 1.5f, 0.92f, "bench", true); Table(6.9f, -16.8f, 3.4f, 1.5f, 0.92f, "bench", true); Face(Mat("Paper_Pattern"), new Vector3(6.6f, 0.925f, -12.6f), Vector3.right * 1.7f, Vector3.forward * 1.2f, new Vector3(6.6f, 1, -12.6f), 0, true); Face(Mat("Paper_Pattern"), new Vector3(7.4f, 0.925f, -16.7f), Quaternion.Euler(0, 14, 0) * Vector3.right * 1.6f, Quaternion.Euler(0, 14, 0) * Vector3.forward * 1.1f, new Vector3(7, 1, -16.7f), 0, true);
            Pile(5.6f, 0.23f, -12.6f, 5, 0); Pile(7.6f, 0.23f, -12.7f, 4, 10); Pile(6.2f, 0.23f, -16.8f, 5, 5); Head(1, 5.7f, 0.92f, -17.1f, 20); Small("measuring_tape_01", 7.8f, 0.93f, -12.2f, 50); Small("stationery_supplies", 7.9f, 0.99f, -12.8f, 10); Bolt("cloth green", new Vector3(8.1f, 1.02f, -16.9f), 80, 1.2f); Bolt("fur brown", new Vector3(5.2f, 1.02f, -16.4f), 84, 1.2f);
            // Bolts of cloth on a wall rack.
            foreach (var x in new[] { 3.4f, 5.2f, 7f }) Beam("iron", new Vector3(x, 1.3f, -20.6f), new Vector3(0.05f, 2.6f, 0.5f)); for (int k = 0; k < 12; k++) Bolt(cloths[(k * 7) % 9], new Vector3(4.3f + (k % 2) * 1.8f, 0.25f + (k / 2) * 0.42f, -20.6f), 0, 1.7f, 0.12f); Solid("Cloth rack", new Vector3(5.2f, 1.3f, -20.6f), new Vector3(3.8f, 2.6f, 0.55f));
            Table(11.4f, -19.4f, 0.8f, 1.8f, 0.9f, "wood", true); P("drill_press_01", 11.3f, -20.05f, 270, 0.9f); Small("bench_vice_01", 11.3f, 0.9f, -18.66f, 270); P("metal_tool_chest", 11.5f, -17.6f, 270); P("standing_chalkboard_01", 3.4f, -10.65f, 140); P("projector_screen", 9.8f, -19.9f, 200); P("steel_frame_shelves_03", 2.7f, -18.2f, 90); Head(0, 2.7f, 2.32f, -18.8f, 80); Head(1, 2.7f, 2.32f, -17.65f, 100); Head(2, 2.7f, 1.11f, -17.7f, 90, 0.7f); P("dressform", 9.8f, -14.6f, 300); P("dressform", 10.4f, -14.9f, 250); P("metal_stool_01", 4.7f, -12.2f, 0); P("metal_stool_01", 8.8f, -17.3f, 0); P("cardboard_box_01", 11.4f, -10.6f, 85); P("cardboard_box_01", 11.4f, -10.6f, 100, 0.34f); P("trashbag", 11.3f, -11.5f, 20);
            Hang(6.9f, -12.6f, 4.2f, 1.7f, 13, true); Hang(6.9f, -16.8f, 4.2f, 1.7f, 13, true, 0.5f); Red(4.4f, 3f, -9.15f, 180, 7); Red(11.85f, 3f, -16f, 270, 6); Sign("Paper_Pattern", 11.84f, 2f, -15.4f, 270, 1.5f, 1.07f); Sign("Poster_Still", 2.16f, 2f, -12.4f, 90, 0.85f, 1.2f);
        }

        static void Dock()
        {
            // The second shutter never opens. Everything he sold waits in crates.
            Beam("shutter", new Vector3(-15.4f, 1.7f, -20.83f), new Vector3(3.4f, 3.4f, 0.08f)); foreach (var x in new[] { -17.15f, -13.65f }) Beam("yellow", new Vector3(x, 1.75f, -20.8f), new Vector3(0.12f, 3.5f, 0.16f)); Beam("yellow", new Vector3(-15.4f, 3.55f, -20.75f), new Vector3(3.7f, 0.36f, 0.34f)); Beam("yellow", new Vector3(-9f, 3.62f, -20.75f), new Vector3(3.7f, 0.4f, 0.36f));
            P("wooden_military_crate", -18.8f, -12.2f, 90); P("wooden_military_crate", -18.8f, -12.2f, 88, 0.46f); P("wooden_military_crate", -18.9f, -13.7f, 92); P("wooden_crate_02", -18.6f, -15.4f, 10); P("wooden_crate_01", -18.7f, -15.5f, 30, 0.46f); P("wooden_military_crate", -3f, -19.9f, 4); P("wooden_military_crate", -3f, -19.9f, 8, 0.46f); P("wooden_military_crate", -1.6f, -19.8f, 2); P("cardboard_box_01", -0.3f, -20f, 10); P("cardboard_box_01", 0.3f, -20.1f, 70); P("cardboard_box_01", 0f, -20f, 40, 0.34f); P("hand_truck", 1.2f, -17.4f, 280); Solid("Crate of cards", new Vector3(-14.2f, 0.42f, -17.4f), new Vector3(1.3f, 0.86f, 0.84f), Quaternion.Euler(0, 100, 0)); P("barrel_03", 1.3f, -11f, 0); P("Barrel_02", 0.7f, -10.4f, 0); P("Barrel_01", 1.4f, -12f, 0); P("old_tyre", -19.4f, -17.4f, 80, 0, 1.1f); P("trashbag", -19.2f, -18.6f, 0); P("trashbag", -18.7f, -19.1f, 80); P("cement_bag", -9f, -9.6f, 15); P("cement_bag", -9.05f, -9.65f, 24, 0.18f); P("plastic_crate_02", -8.1f, -9.5f, 5); P("plastic_crate_01", -8.02f, -10.05f, 15, 0.26f);
            // An island of racks breaks the long view.
            P("worn_metal_rack", -10.6f, -14.6f, 90, 0, 1.1f); P("worn_metal_rack", -10.6f, -15.7f, 90, 0, 1.1f); P("industrial_storage_cart", -7.6f, -12.6f, 25); P("wooden_crate_02", -5.6f, -16.2f, 40); for (int k = 0; k < 6; k++) P("cardboard_box_01", -10.6f, new[] { -14.38f, -14.84f, -15.7f }[k % 3], 84 + k * 5, 0.49f + (k / 3) * 0.54f, 0.85f, false);
            for (int k = 0; k < 4; k++) Suit(k, new[] { -14.15f, -13.15f, -11.4f, -10.4f }[k], 0.35f, -10.1f, D(-6, 6), 2.9f); FreeHook(-12.3f, 2.88f, -10.1f); Tube("iron", new[] { new Vector3(-14.5f, 2.88f, -10.1f), new Vector3(-9.9f, 2.88f, -10.1f) }, 0.024f, 8); foreach (var x in new[] { -14.3f, -10.1f }) Tube("iron", new[] { new Vector3(x, 2.88f, -10.1f), new Vector3(x, 5.5f, -10.1f) }, 0.015f, 6);
            foreach (var x in new[] { -15.5f, -9.5f, -3.5f }) Girder("girder", new Vector3(x, 5.25f, -21), new Vector3(x, 5.25f, -9), 0.28f); foreach (var (x, z, br) in new[] { (-16.6f, -12.6f, 0.3f), (-9f, -12.5f, 0f), (-2.6f, -15f, 0f) }) Tubes(x, 4.4f, z, false, 11, x > -15, br, Lamp.Kind.Main, 5.5f); Hang(-14.4f, -17.1f, 5.5f, 2.3f, 20, true); Hang(-8.2f, -18f, 5.5f, 2f, 22, true, 0.2f);
            Red(-9f, 4.6f, -20.85f, 0, 10); Red(-19.85f, 3.4f, -16.6f, 90, 8); Red(1.85f, 3.4f, -17.6f, 270, 7); Sign("Poster_Days", -11.8f, 2f, -20.84f, 0, 0.85f, 1.2f); Tube("rust", new[] { new Vector3(-19.7f, 5f, -20.7f), new Vector3(1.7f, 5f, -20.7f), new Vector3(1.7f, 0, -20.7f) }, 0.1f, 12, 0.3f, 1, true);
        }

        // ---------- upstairs ----------

        static void Office()
        {
            const float y = 4; Beam("carpet", new Vector3(-16.4f, y + 0.006f, -5.4f), new Vector3(4.6f, 0.012f, 3.4f), null, 0); P("plastic_monobloc_chair_01", -17.9f, -3.1f, 120, y); P("metal_office_desk", -14.8f, -5.6f, 270, y); Small("vintage_radio_transceiver", -14.7f, y + 0.79f, -6.2f, 100, 0.8f); Small("desk_lamp_arm_01", -14.6f, y + 0.79f, -5f, 200, 0.8f); Small("office_notepads", -14.9f, y + 0.797f, -5.5f, 100, 0.6f); Small("vintage_stapler", -14.6f, y + 0.79f, -5.4f, 40); P("plastic_monobloc_chair_01", -16f, -5.5f, 90, y); Cabinet(-21.5f, -3.6f, 90, y); P("steel_frame_shelves_02", -21.5f, -5.2f, 90, y); P("Shelf_01", -16.4f, -8.71f, 0, y); Small("vintage_stapler", -16.6f, y + 0.95f, -8.71f, 90); Small("oil_tin", -16.15f, y + 1.35f, -8.7f, 20); Small("oil_tin", -16.65f, y + 0.5f, -8.7f, 70); Small("clipboard", -16.2f, y + 0.95f, -8.71f, 84, 0.6f); Small("horse_head", -21.5f, y + 1.17f, -5.2f, 90); Table(-19.6f, -8.5f, 1.3f, 0.6f, 0.74f, "wood", false, 0, y); P("CashRegister_01", -19.6f, -8.5f, 0, y + 0.74f, 0.8f);
            OnWall("hanging_picture_frame_02", -19.7f, y + 1.9f, -8.84f, 0, 1.3f); Face(Mat("Paper_Pattern"), new Vector3(-19.7f, y + 1.9f, -8.816f), Vector3.left * 0.8f, Vector3.up * 0.49f, new Vector3(-19.7f, y + 1.9f, -8), 0, true); OnWall("hanging_picture_frame_03", -21.84f, y + 1.8f, -1.7f, 90, 1.3f); OnWall("wall_clock", -14.2f, y + 2.5f, -0.16f, 180, 1.2f); P("dressform", -13f, -8.2f, 320, y); Suit(2, -20.9f, y + 0.25f, -0.7f, 150, (Over(-20.9f, -0.7f, y + 2.5f, y + 5) ?? y + 3.2f) + 0.02f);
            Hang(-15.9f, -5.2f, y + 3.2f, 1.36f, 9, true, 0.4f); Desk(new Vector3(-14.545f, y + 1.345f, -4.88f), new Vector3(-0.25f, -1, -0.3f), 3); Red(-18.4f, y + 2.6f, -8.85f, 0, 5);
        }

        static void Records()
        {
            const float y = 4; foreach (var z in new[] { 2.2f, 5.4f, 8.2f }) { P("steel_frame_shelves_03", -20.6f, z, 0, y); for (int k = 0; k < 4; k++) P("cardboard_box_01", -21.3f + (k % 2) * 1.5f, z, k * 90, y + (k < 2 ? 0.7f : k == 2 ? 1.12f : 1.36f), 0.8f, false); }
            Cabinet(-15.2f, 8.6f, 180, y); Cabinet(-16.4f, 8.6f, 180, y); Table(-14.2f, 1.1f, 2.2f, 0.75f, 0.76f, "wood", false, 0, y); Small("vintage_microscope", -14.9f, y + 0.76f, 1.1f, 160); P("metal_stool_02", -14.2f, 1.9f, 0, y); P("filmstrip_projector_8mm", -13.4f, 1.1f, 200, y + 0.76f, 1, false);
            Tubes(-17.6f, y + 3.05f, 5.4f, true, 6.5f, true, 0.3f); Hang(-14.3f, 1.75f, y + 3.2f, 1.36f, 11, true, 0.1f); Red(-17f, y + 2.6f, 8.85f, 180, 5);
            // An island of drawers, back to back, and what somebody pulled out of them in a hurry.
            foreach (var z in new[] { 4.4f, 5.52f }) { Cabinet(-16.36f, z, 90, y); Cabinet(-16.84f, z, 270, y); } P("cardboard_box_01", -17.75f, 5.7f, 24, y, 0.85f);
            foreach (var (x, z, a) in new[] { (-17.62f, 4.62f, 12f), (-17.85f, 4.86f, 71f), (-18.12f, 4.4f, 140f), (-17.5f, 5.02f, 38f), (-18.3f, 5.1f, 8f), (-17.95f, 4.12f, 95f), (-15.62f, 5.3f, 52f), (-15.4f, 4.9f, 160f) }) Beam("paper", new Vector3(x, y + 0.0035f, z), new Vector3(0.21f, 0.0014f, 0.297f), Quaternion.Euler(0, a, 0), 0);
        }

        /// <summary>The narrow way from the staff door to the break room. It is the first thing you see of the building.</summary>
        static void Entry()
        {
            Tubes(-21f, 2.96f, -18.6f, true, 3.1f, true, 0.12f, Lamp.Kind.Always); Tubes(-21f, 2.96f, -12.4f, true, 2.6f, false, 0.7f, Lamp.Kind.Always);
            Beam("wood", new Vector3(-21.96f, 1.72f, -14.6f), new Vector3(0.04f, 0.14f, 2.6f)); for (int i = 0; i < 7; i++) { float z = -15.75f + i * 0.38f; Tube("iron", new[] { new Vector3(-21.94f, 1.74f, z), new Vector3(-21.86f, 1.72f, z), new Vector3(-21.84f, 1.79f, z) }, 0.009f, 6, 0.02f); }
            P("rubber_boots", -21.63f, -15.3f, 80); P("rubber_boots", -21.63f, -14.1f, 100); P("cardboard_box_01", -20.4f, -10.6f, 8); P("folding_wooden_stool", -20.45f, -17.2f, 90); P("korean_fire_extinguisher_01", -21.62f, -18.9f, 90); P("WetFloorSign_01", -20.45f, -13.3f, 60);
            Sign("Poster_Suit", -20.16f, 1.85f, -15.2f, 270, 0.75f, 1.05f); foreach (var x in new[] { -21.8f, -21.62f }) Tube("whitepaint", new[] { new Vector3(x, 2.78f, -20.8f), new Vector3(x, 2.78f, -9.2f) }, 0.05f, 9, 0); foreach (var z in new[] { -19.6f, -16.4f, -13.2f, -10f }) Beam("iron", new Vector3(-21.7f, 2.72f, z), new Vector3(0.32f, 0.025f, 0.04f), null, 0);
        }
        static void Yard()
        {
            Glow("Street light", new Vector3(-13.6f, 6.4f, -28.2f), new Color(0.7f, 0.82f, 1f), 55, 26, Lamp.Kind.Always, true); Tube("iron", new[] { new Vector3(-16.6f, 0, -28.2f), new Vector3(-16.6f, 6.8f, -28.2f), new Vector3(-13.6f, 6.8f, -28.2f) }, 0.07f, 9, 0.8f); Beam("iron", new Vector3(-13.6f, 6.7f, -28.2f), new Vector3(0.7f, 0.14f, 0.36f)); Solid("Lamp post", new Vector3(-16.6f, 1.5f, -28.2f), new Vector3(0.2f, 3, 0.2f));
            Shell.Red(-21f, 2.75f, -21.152f, 180, 4f);
            P("metal_trash_can", -14.6f, -22f, 0); P("trashbag", -15.6f, -22.3f, 0); P("wooden_crate_02", -3.8f, -22.6f, 80); P("barrel_03", -4.8f, -22.2f, 0); foreach (var x in new[] { -13f, -5f }) using (Track("bollard")) { var foot = new Vector3(x, 0, -23.2f); Lathe("yellow", foot, Vector3.up, Line(0, 0.09f, 0.9f, 0.09f, 0.955f, 0.074f, 0.985f, 0.042f, 0.995f, 0), 22); foreach (var h in new[] { 0.56f, 0.76f }) Lathe("black", foot, Vector3.up, Line(h, 0.09f, h, 0.0915f, h + 0.09f, 0.0915f, h + 0.09f, 0.09f), 22, 0); Beam("iron", foot + Vector3.up * 0.008f, new Vector3(0.32f, 0.016f, 0.32f)); foreach (var s in new[] { -1, 1 }) foreach (var t in new[] { -1, 1 }) Lathe("steel", foot + new Vector3(s * 0.125f, 0.016f, t * 0.125f), Vector3.up, Line(0, 0.016f, 0.014f, 0.016f, 0.016f, 0), 6, 0); Solid("Bollard", foot + Vector3.up * 0.5f, new Vector3(0.17f, 1f, 0.17f)); }
        }

        // ---------- dirt ----------

        static void Dirt()
        {
            void F(string n, float x, float z, float w, float y = 0, float fade = 1) => Decal(n, new Vector3(x, y + 0.2f, z), Vector3.down, w, w * D(0.8f, 1.1f), D(0, 360), fade);
            void W(string n, float x, float y, float z, float yaw, float w, float h, float fade = 1) => Decal(n, new Vector3(x, y, z) + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 0.2f, Quaternion.Euler(0, yaw, 0) * Vector3.back, w, h, 0, fade);
            // Wet floors where the roof leaks and where the dye runs.
            foreach (var (x, z, w) in new[] { (-6.6f, 1.6f, 3.4f), (-8.4f, -3.4f, 2.6f), (8.6f, -1.4f, 3.2f), (0.4f, 0.4f, 3f), (-2.2f, -5.4f, 2.4f), (18.6f, 3.6f, 4.2f), (18.8f, 8.2f, 3.4f), (13.6f, 0.4f, 2.6f), (-18.2f, 6.4f, 2.6f), (-9f, -19f, 3.4f), (-5f, -11.4f, 3f), (-14.6f, -15.4f, 3.6f), (-6.4f, 16.4f, 2.8f), (-8.8f, -24f, 5f), (-10f, -29f, 6f), (16f, -11f, 3f), (-15.6f, 1.2f, 1.8f) }) F("Puddle" + dice.Next(3), x, z, w);
            foreach (var (x, z, c) in new[] { (18f, 2.3f, 0), (17.9f, 8.8f, 1), (20.6f, 2.2f, 2), (20.6f, 8.9f, 3), (13f, 5.4f, 1), (19.6f, 12f, 0) }) F("Dye" + c, x, z, D(1.6f, 2.3f));
            foreach (var r in Map.rooms) { if (r.open && r.name != "Yard" || r.name == "Throat") continue; int n = Mathf.RoundToInt((r.x1 - r.x0) * (r.z1 - r.z0) / 16f); for (int i = 0; i < n; i++) F("Grime" + dice.Next(3), D(r.x0 + 1, r.x1 - 1), D(r.z0 + 1, r.z1 - 1), D(2f, 4.4f), r.y, 0.9f); for (int i = 0; i < n / 4; i++) F("Crack0", D(r.x0 + 1, r.x1 - 1), D(r.z0 + 1, r.z1 - 1), D(1.4f, 2.4f), r.y); }
            // Old paint on the floor: where the trucks were loaded, where one walked, and where one kept away from the machines.
            void Mark(float x0, float z0, float x1, float z1, float y = 0) { var a = new Vector3(x0, y + 0.2f, z0); var b = new Vector3(x1, y + 0.2f, z1); float len = Vector3.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(len / 3.3f)); float spin = -Mathf.Atan2(x1 - x0, z1 - z0) * Mathf.Rad2Deg; for (int i = 0; i < n; i++) Decal("Line0", Vector3.Lerp(a, b, (i + 0.5f) / n), Vector3.down, 0.11f, len / n, spin + (i % 2) * 180, 0.95f); }
            void Frame(float x0, float z0, float x1, float z1, float y = 0) { Mark(x0, z0, x1, z0, y); Mark(x0, z1, x1, z1, y); Mark(x0, z0, x0, z1, y); Mark(x1, z0, x1, z1, y); }
            Mark(-10.95f, -20.5f, -10.95f, -17.1f); Mark(-7.05f, -20.5f, -7.05f, -17.1f); Mark(-10.95f, -17.1f, -7.05f, -17.1f); Mark(-10.95f, -19.6f, -8.5f, -17.1f); Mark(-10.2f, -20.5f, -7.05f, -17.35f); Mark(-17.3f, -11.35f, 0.4f, -11.35f); Frame(-6.65f, -17.2f, -4.55f, -15.2f); Frame(-15.25f, -18.3f, -13.15f, -16.5f);
            Frame(15.05f, -11.55f, 18.95f, -9.25f); Frame(-1.62f, 44.38f, 1.62f, 47.62f, -3);
            // Someone was dragged from the hall to the fitting room.
            Decal("Drag0", new Vector3(7.5f, 0.2f, 7.6f), Vector3.down, 1.1f, 3.4f); Decal("Drag0", new Vector3(8f, 0.2f, 11f), Vector3.down, 1.1f, 3.6f, 14); Decal("Drag0", new Vector3(9f, 0.2f, 14.4f), Vector3.down, 1.1f, 3.8f, 16); F("Dye0", 9.6f, 17.2f, 2.2f, 0, 0.85f); Decal("Steps0", new Vector3(-17f, 0.2f, -2.4f), Vector3.down, 0.9f, 2.4f); Decal("Steps0", new Vector3(-10f, 0.2f, 1f), Vector3.down, 0.9f, 2.4f, 90);
            foreach (var (x, y, z, yaw, w, h) in new[] { (-6f, 5.6f, -8.85f, 0f, 3.6f, 3.4f), (7f, 5.6f, -8.85f, 0f, 3.2f, 3f), (11.85f, 5.4f, 4f, 270f, 3.4f, 3.6f), (-11.85f, 5.8f, -6f, 90f, 3f, 2.6f), (-3f, 5.6f, 8.85f, 180f, 3.4f, 3.2f), (12.15f, 4.4f, 6f, 90f, 3.4f, 3.2f), (25.85f, 4.4f, 9f, 270f, 3.2f, 3f), (-15f, 4f, -20.85f, 0f, 3.6f, 2.8f), (-3f, 4f, -20.85f, 0f, 3f, 2.8f), (-11.85f, 3.2f, 21f, 90f, 2.8f, 2.8f), (-4f, 3.2f, 22.85f, 180f, 3.4f, 2.8f), (12.15f, 3.6f, -11f, 90f, 3f, 2.8f), (17f, 3.6f, -16.85f, 0f, 3.4f, 2.8f), (-21.85f, 2.4f, 1f, 90f, 2.2f, 2f), (-14.2f, 2.4f, 8.85f, 180f, 2.4f, 2f), (-21.85f, 2.4f, -7.6f, 90f, 2f, 2f), (11.85f, 3f, -20f, 270f, 2.4f, 2.4f) }) W("Leak" + dice.Next(3), x, y, z, yaw, w, h);
            for (int i = 0; i < 26; i++) { var r = Map.rooms[i % 12]; bool a = i % 2 == 0; float yaw = a ? (i % 4 == 0 ? 0 : 180) : (i % 4 == 1 ? 90 : 270); float x = a ? D(r.x0 + 1.5f, r.x1 - 1.5f) : yaw == 90 ? r.x0 + 0.15f : r.x1 - 0.15f, z = a ? (yaw == 0 ? r.z0 + 0.15f : r.z1 - 0.15f) : D(r.z0 + 1.5f, r.z1 - 1.5f); W("Grime" + dice.Next(3), x, r.y + D(0.6f, 1.6f), z, yaw, D(2, 3.4f), D(1.6f, 2.6f)); }
        }
    }
}
