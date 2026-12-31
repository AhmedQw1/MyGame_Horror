import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k)throw new Error(f+': '+n+' times: '+a.slice(0,90));s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Editor/Works.cs',[
[`(0.75f, 0.79f, 5f), (-4.7f, 0.79f, 2.6f)`,`(5.95f, 0.79f, 5f), (-4.7f, 0.79f, 2.6f)`],
[`new Vector3(5f, 0.55f, 16.4f), 200)`,`new Vector3(4.2f, 0.55f, 16.4f), 200)`],
[`foreach (var x in new[] { -4.4f, 1.4f, 6.6f }) S(x, 5.95f, 180);`,`foreach (var x in new[] { -4.4f, 6.6f }) S(x, 5.95f, 180);`],
[`S(5f, 14.6f, 0);`,`S(4.2f, 14.4f, 0);`],
[`Walkable("Walkable floor", new Bounds(new Vector3(2, 3, -4), new Vector3(60, 14, 70))); UnityEngine.Object.DestroyImmediate(wall.gameObject);`,`var deck = Solid("Deck", new Vector3(0, 0.85f, 46), new Vector3(2.4f, 0.3f, 2.4f)); Walkable("Walkable floor", new Bounds(new Vector3(1, 3, 12), new Vector3(114, 16, 104))); UnityEngine.Object.DestroyImmediate(wall.gameObject); UnityEngine.Object.DestroyImmediate(deck.gameObject);`],
[`i < 17; i++) { var s = Art.Body("Suit "`,`i < 27; i++) { var s = Art.Body("Suit "`],
[`TimeClock(); People(); Car();`,`TimeClock(); Ways(); People(); Car();`],
]);
fs.writeFileSync(d+'Editor/Works.Ways.cs',`using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The short ways through the building that move people: the slide in Merry's mouth and the lift in the stage floor.</summary>
    public static partial class Works
    {
        static void Ways()
        {
            var t = Art.Body("Slide", root); t.position = new Vector3(0, 1.1f, 3.1f); var slide = Net<Slide>(t); slide.title = "The slide"; slide.marks = new Transform[0]; Work(slide, 0, new Vector3(0, 1.15f, 3.05f), 2.3f);
            var l = Art.Body("Stage lift", root); l.position = new Vector3(0, 0, 46); var lift = Net<Lift>(l); lift.title = "The stage lift"; lift.marks = new Transform[0];
            lift.deck = Art.Body("Deck", l); lift.deck.localPosition = Vector3.up; Part("Deck plate", lift.deck, () =>
            {
                Beam("floor wood", new Vector3(0, -0.04f, 0), new Vector3(2.34f, 0.08f, 2.34f)); foreach (var s in new[] { -1f, 1f }) { Beam("yellow", new Vector3(s * 1.1f, 0.002f, 0), new Vector3(0.1f, 0.006f, 2.3f), null, 0); Beam("yellow", new Vector3(0, 0.002f, s * 1.1f), new Vector3(2.1f, 0.006f, 0.1f), null, 0); Beam("girder", new Vector3(s * 0.8f, -0.12f, 0), new Vector3(0.1f, 0.09f, 2.2f)); }
            });
            var c = lift.deck.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, -0.08f, 0); c.size = new Vector3(2.38f, 0.16f, 2.38f); var body = lift.deck.gameObject.AddComponent<Rigidbody>(); body.isKinematic = true;
            lift.post = Part("Lift post", l, () => { Tube("steel", new[] { Vector3.zero, Vector3.up }, 0.11f, 16, 0); Tube("iron", new[] { Vector3.zero, Vector3.up * 0.5f }, 0.17f, 16, 0); }); lift.post.localPosition = new Vector3(0, -3f, 0);
            lift.hole = l.gameObject.AddComponent<NavMeshObstacle>(); lift.hole.center = Vector3.up; lift.hole.size = new Vector3(2.4f, 0.6f, 2.4f); lift.hole.carving = true; lift.hole.enabled = false;
            // One box at the edge of the stage hole, one below, both with a red knob.
            var box = Part("Lift button", l, () => { Beam("iron", new Vector3(0, 0.55f, 0), new Vector3(0.06f, 1.1f, 0.06f)); Beam("iron", new Vector3(0, 0.012f, 0), new Vector3(0.24f, 0.024f, 0.24f)); Beam("yellow", new Vector3(0, 1.12f, 0), new Vector3(0.18f, 0.24f, 0.13f)); Tube("hazard red", new[] { new Vector3(0, 1.14f, 0.06f), new Vector3(0, 1.14f, 0.1f) }, 0.035f, 14, 0); });
            Copy(box, l, new Vector3(1.62f, 1f, 1.55f), Yaw(215)); Copy(box, l, new Vector3(1.75f, -3f, -1.6f), Yaw(150)); box.gameObject.SetActive(false); foreach (var (x, y, z) in new[] { (1.62f, 1f, 1.55f), (1.75f, -3f, -1.6f) }) Solid2(l, new Vector3(x, y + 0.6f, z), new Vector3(0.18f, 1.2f, 0.18f));
            Work(lift, 0, new Vector3(1.56f, 2.14f, 47.47f)); Work(lift, 1, new Vector3(1.8f, -1.86f, 44.32f)); var on = Work(lift, 2, Vector3.zero, 1.6f, 0.6f); on.transform.SetParent(lift.deck, false); on.transform.localPosition = new Vector3(0, 0.12f, 0);
        }
        /// <summary>Something to bump into that belongs to a working thing.</summary>
        static BoxCollider Solid2(Transform parent, Vector3 at, Vector3 size) { var t = Art.Body("Block", parent); t.localPosition = at; var c = t.gameObject.AddComponent<BoxCollider>(); c.size = size; return c; }
    }
}
`);
fs.writeFileSync(d+'Editor/Furnish.Show.cs',`using System.Collections.Generic;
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
        static Lamp Beamer(Vector3 at, Vector3 aim, Color c, float power, float angle, bool shadow = true, Lamp.Kind kind = Lamp.Kind.Main)
        {
            var d = (aim - at).normalized; Lathe("black", at - d * 0.26f, d, Line(0, 0.02f, 0, 0.1f, 0.05f, 0.12f, 0.3f, 0.13f, 0.32f, 0.15f, 0.36f, 0.15f), 16); Lathe("black", at + d * 0.1f, -d, Line(0, 0.148f, 0.33f, 0.115f), 16, 0); Tube("iron", new[] { at - d * 0.05f, V(at.x, at.y + 0.24f, at.z) }, 0.012f, 6, 0, 0);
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
            for (int i = -3; i <= 3; i++) { float a = Mathf.PI / 2 + i * 0.27f; var at = On(Mathf.Cos(a) * 0.37f, -0.25f + Mathf.Sin(a) * 0.2f, -0.1f); Beam("bone", at + Vector3.down * 0.05f, V(0.21f, 0.3f, 0.1f), Quaternion.Euler(0, i * 7f, -i * 6f)); }
            foreach (var s in new[] { -1, 1 }) { Ball("cloth red", On(s * 0.68f, -0.02f, -0.06f), V(0.85f, 0.7f, 0.34f), 20, 14, null, Turn(s * 38)); var ear = V(s * 1.72f, 4.55f, 5.15f); Ball("merry", ear, V(1.5f, 1.5f, 0.6f), 26, 18, null, Quaternion.Euler(0, 0, -s * 20)); Ball("merry light", ear + V(s * 0.03f, 0.04f, -0.12f), V(0.95f, 0.95f, 0.5f), 22, 14, null, Quaternion.Euler(0, 0, -s * 20)); }
            var seam = new List<Vector3>(); for (int i = 0; i <= 22; i++) { float a = Mathf.Lerp(0.62f, 2.2f, i / 22f); seam.Add(c + V(0, Mathf.Sin(a) * 3.01f, -Mathf.Cos(a) * 1.81f)); } Tube("leather", seam, 0.018f, 6, 0); for (int i = 1; i < 22; i += 2) Beam("leather", seam[i], V(0.26f, 0.022f, 0.03f), Quaternion.LookRotation(seam[i + 1 > 22 ? 22 : i + 1] - seam[i - 1]), 0);
            var collar = new List<Vector3>(); for (int i = 0; i <= 40; i++) { float a = i * Mathf.PI * 2 / 40, r = i % 2 == 0 ? 1.03f : 0.97f; collar.Add(V(Mathf.Cos(a) * 1.9f * r, 0.16f, 5f + Mathf.Sin(a) * 1.4f * r)); } Tube("cloth red", collar, 0.17f, 9, 0.12f);
            Beam("cloth red", V(0, 0.42f, 3.42f), V(1.3f, 0.12f, 0.7f), Quaternion.Euler(12, 0, 0));
            SolidBall("Merry", c, size, 28, 20, Cut, q); Solid("Rail", V(0, 1.2f, 3.6f), V(1.9f, 1.7f, 0.1f)).gameObject.layer = 2;
            Beamer(V(-2.2f, 6.1f, -1.4f), V(-0.4f, 2.9f, 3.6f), Styles.Lamp, 60, 46); Beamer(V(2.6f, 6.1f, -1.1f), V(0.6f, 2.2f, 3.6f), Styles.Lamp, 34, 46, false);
            Glow("Throat glow", V(0, 1.15f, 4.3f), new Color(1f, 0.16f, 0.1f), 3.4f, 5f, Lamp.Kind.Always);
        }

        // ---------- the theater ----------

        public static IEnumerable<Vector3> Seats() { foreach (var z in new[] { 32.55f, 33.85f, 35.15f, 36.45f, 37.75f }) foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 6; i++) yield return V(s * (1.45f + i * 0.86f), 0, z); }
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
            // The balcony, where nobody has sat for a long time.
            foreach (var x in new[] { -8.6f, -7.4f, 3.2f, 4.4f, 5.6f, 7.4f }) P("plastic_monobloc_chair_01", x, 31.1f, x * 7 % 24, 4); P("cardboard_box_01", 8.9f, 29.7f, 20, 4); P("projector_screen", -10.6f, 29.9f, 20, 4); Tubes(6.5f, 6.4f, 30.2f, false, 6, false, 0.5f, Lamp.Kind.Main, 8f); Red(-6.6f, 6.4f, 29.15f, 0, 6);
        }

        static void Stage()
        {
            foreach (var (x, tx) in new[] { (-5f, -2f), (5f, 2f) }) Beamer(V(x, 7.36f, 43.6f), V(tx, 1f, 45.2f), Styles.Lamp, 60, 52); Beamer(V(0, 7.36f, 47.2f), V(0, 1f, 44.4f), new Color(0.42f, 0.6f, 1f), 46, 60, false); Red(-11.85f, 4.4f, 45.4f, 90, 9); Red(5.5f, 4.6f, 48.42f, 180, 5);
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
            foreach (var z in new[] { 38.9f, 41.6f }) { Tube("iron", new[] { V(16.1f, 0.06f, z), V(16.1f, 2.95f, z), V(20.5f, 2.95f, z), V(20.5f, 0.06f, z) }, 0.025f, 8, 0.1f); foreach (var x in new[] { 16.1f, 20.5f }) Beam("iron", V(x, 0.05f, z), V(0.06f, 0.05f, 0.9f)); for (int k = 0; k < 4; k++) Suit(k + (z > 40 ? 1 : 0), 16.8f + k * 1.02f, 0.42f, z, (z > 40 ? 0 : 180) + D(-12, 12), 2.95f); }
            P("wooden_military_crate", 18.6f, 48.2f, 0); P("wooden_crate_01", 17.2f, 48.3f, 8); P("wooden_crate_02", 15.6f, 48f, 85); P("cardboard_box_01", 17.2f, 48.3f, 40, 0.35f); P("ladder_sectioned_01", 12.36f, 39.4f, 90, 0, 1.2f); P("standing_chalkboard_01", 18.9f, 30.2f, 200); P("trashbag", 21.4f, 29.7f, 20); P("tool_cart", 15.1f, 34.8f, 96); P("dressform", 15.2f, 37f, 60);
            Hang(17f, 33.6f, 6f, 2.8f, 22, true); Hang(18.4f, 40.3f, 6f, 2.2f, 16, true, 0.5f); Hang(17f, 45.8f, 6f, 2.8f, 22, true); Red(21.85f, 3.4f, 37.6f, 270, 9); Red(12.15f, 4.4f, 42.2f, 90, 7);
        }

        // ---------- between the old rooms and the theater ----------

        static void Foyer()
        {
            // The ticket counter, a machine that sells nonsense, and popcorn.
            Beam("wall wood", V(0, 0.52f, 26.4f), V(3.4f, 1.04f, 0.7f)); Beam("wood", V(0, 1.07f, 26.4f), V(3.6f, 0.06f, 0.86f)); Solid("Counter", V(0, 0.55f, 26.4f), V(3.5f, 1.1f, 0.8f)); P("CashRegister_01", -0.9f, 26.4f, 180, 1.1f); Small("vintage_telephone_wall_clock", 1.2f, 1.1f, 26.5f, 200); foreach (var x in new[] { -1.72f, 1.72f }) Tube("brass", new[] { V(x, 1.1f, 26.1f), V(x, 2.5f, 26.1f) }, 0.025f, 8); Beam("wood", V(0, 2.6f, 26.1f), V(3.6f, 0.34f, 0.08f));
            using (Track("vending machine")) { Beam("redpaint", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f)); Beam("black", V(3.4f, 1.18f, 28.08f), V(0.78f, 1.1f, 0.03f)); Beam("merry light", V(3.4f, 1.82f, 28.08f), V(0.8f, 0.2f, 0.04f)); Beam("black", V(3.4f, 0.36f, 28.08f), V(0.6f, 0.22f, 0.03f)); for (int r = 0; r < 3; r++) for (int k = 0; k < 4; k++) Beam(new[] { "dye red", "merry light", "dye blue", "bone" }[(r + k) % 4], V(3.13f + k * 0.18f, 0.82f + r * 0.32f, 28.06f), V(0.1f, 0.18f, 0.03f), null, 0); } Solid("Vending machine", V(3.4f, 0.98f, 28.45f), V(0.96f, 1.96f, 0.72f));
            using (Track("popcorn machine")) { Beam("redpaint", V(-3.4f, 0.45f, 28.4f), V(0.8f, 0.7f, 0.6f)); foreach (var s in new[] { -1, 1 }) foreach (var u in new[] { -1, 1 }) Beam("redpaint", V(-3.4f + s * 0.37f, 1.15f, 28.4f + u * 0.27f), V(0.05f, 0.74f, 0.05f)); Beam("redpaint", V(-3.4f, 1.6f, 28.4f), V(0.86f, 0.2f, 0.66f)); Beam("glass", V(-3.4f, 1.16f, 28.12f), V(0.7f, 0.68f, 0.01f), null, 0); Heap("bone", V(-3.4f, 0.8f, 28.4f), 0.28f, 0.16f, 60, 0.045f, 3); Lathe("steel", V(-3.4f, 1.24f, 28.4f), Vector3.up, Line(0, 0, 0, 0.12f, 0.2f, 0.16f, 0.2f, 0), 16); foreach (var s in new[] { -1, 1 }) { Lathe("iron", V(-3.4f + s * 0.45f, 0.24f, 28.4f), Vector3.right, Line(-0.02f, 0, -0.02f, 0.24f, 0.02f, 0.24f, 0.02f, 0), 20); Beam("iron", V(-3.4f + s * 0.34f, 0.06f, 28.2f), V(0.06f, 0.12f, 0.06f)); } } Solid("Popcorn machine", V(-3.4f, 0.85f, 28.4f), V(0.95f, 1.7f, 0.66f));
            foreach (var x in new[] { -10.4f, -3.6f, 3.6f, 10.3f }) Table(x, 23.5f, 1.8f, 0.42f, 0.46f, "bench", false); foreach (var x in new[] { -7f, 7f }) Beam("cloth red", V(x, 0.006f, 26f), V(1.9f, 0.012f, 5.6f), null, 0);
            foreach (var x in new[] { -1.9f, 1.9f }) { foreach (var z in new[] { 24.2f, 25.6f }) { Lathe("brass", V(x, 0, z), Vector3.up, Line(0, 0.15f, 0.03f, 0.15f, 0.05f, 0.02f, 0.94f, 0.02f, 0.96f, 0.045f, 1.02f, 0f), 16); } var rope = new List<Vector3>(); for (int i = 0; i <= 8; i++) { float u = i / 8f; rope.Add(V(x, 0.92f - 0.22f * Mathf.Sin(u * Mathf.PI), Mathf.Lerp(24.2f, 25.6f, u))); } Tube("cloth red", rope, 0.022f, 7, 0.05f); }
            OnWall("korean_public_payphone_01", -11.84f, 1.4f, 27.6f, 90); foreach (var (n, x, z, yaw) in new[] { ("Poster_Family", -9.9f, 28.84f, 180f), ("Poster_Suit", 9.9f, 28.84f, 180f), ("Poster_Still", 10.3f, 23.16f, 0f), ("Poster_Noise", -10.4f, 23.16f, 0f) }) Sign(n, x, 1.95f, z, yaw, 0.85f, 1.2f);
            foreach (var x in new[] { -9.6f, 0f, 9.6f }) Hang(x, 25.9f, 3.6f, 1.36f, x == 0 ? 11 : 9, x == 0, x > 0 ? 0.5f : 0); Red(-1.2f, 2.9f, 23.15f, 0, 7); Red(11.85f, 2.9f, 27.8f, 270, 6);
        }

        static void Cloak()
        {
            // Coats nobody came back for. The rail with the suits runs right through.
            foreach (var (x, z) in new[] { (3.7f, 19.9f), (3.7f, 21.9f), (10.2f, 21.9f) }) { Tube("iron", new[] { V(x - 1.35f, 0, z), V(x - 1.35f, 1.82f, z), V(x + 1.35f, 1.82f, z), V(x + 1.35f, 0, z) }, 0.02f, 8, 0.08f); for (int k = 0; k < 9; k++) if ((k * 7 + (int)(x + z)) % 5 != 0) Coat(cloths[(k * 3 + (int)z) % 5], V(x - 1.1f + k * 0.27f, 1.8f, z), 90 + D(-12, 12), D(0.85f, 1.15f)); foreach (var s in new[] { -1.35f, 1.35f }) Solid("Rack", V(x + s, 0.9f, z), V(0.08f, 1.8f, 0.3f)); Solid("Coats", V(x, 1.15f, z), V(2.4f, 1.2f, 0.4f)); }
            Table(10.3f, 19.9f, 2.2f, 0.6f, 0.95f, "wood", true); Small("office_notepads", 10.1f, 0.95f, 19.9f, 4, 0.7f); Pile(10.9f, 0.95f, 19.9f, 2, 0, 0.34f); P("rubber_boots", 4.4f, 21f, 40); P("folding_wooden_stool", 9.2f, 20.9f, 30);
            Hang(4.2f, 20.9f, 4.6f, 1.8f, 11, true); Hang(9.8f, 20.9f, 4.6f, 1.8f, 11, true, 0.7f); Red(11.85f, 3.1f, 21f, 270, 6);
        }
        /// <summary>A coat on a hanger.</summary>
        static void Coat(string look, Vector3 hook, float yaw, float len)
        { using var track_ = Track("coat");
            var q = Turn(yaw); Tube("iron", new[] { hook + V(0, 0.04f, 0), hook + V(0, -0.1f, 0) }, 0.004f, 5, 0, 0); var top = hook + V(0, -0.12f, 0); Vector3 P(float x, float y, float z) => top + q * V(x, y, z);
            foreach (var s in new[] { -1, 1 }) { var line = new[] { P(0.02f, 0.02f, s * 0.03f), P(0.21f, -0.05f, s * 0.05f), P(0.24f, -len * 0.5f, s * 0.07f), P(0.27f, -len, s * 0.09f) }; var other = new[] { P(-0.02f, 0.02f, s * 0.03f), P(-0.21f, -0.05f, s * 0.05f), P(-0.24f, -len * 0.5f, s * 0.07f), P(-0.27f, -len, s * 0.09f) }; for (int i = 0; i < 3; i++) Quad(look, other[i], line[i], line[i + 1], other[i + 1], q * V(0, 0, s)); foreach (var e in new[] { -1, 1 }) Tube(look, new[] { P(e * 0.2f, -0.06f, 0), P(e * 0.3f, -0.34f, 0.02f), P(e * 0.31f, -0.62f, 0.05f) }, 0.05f, 8, 0.05f); }
        }

        static void Heads()
        {
            foreach (var z in new[] { 17.6f, 21.4f }) { Table(17.6f, z, 3.2f, 1.1f, 0.86f, "wood", true); for (int k = 0; k < 3; k++) Head(k + (z > 20 ? 1 : 0), 16.5f + k * 1.05f, 0.92f, z + D(-0.1f, 0.1f), D(0, 360)); P("metal_stool_01", 16.8f, z - 0.95f, 0); P("metal_stool_03", 18.4f, z + 0.95f, 50); }
            for (int i = 0; i < 3; i++) { float z = 15.2f + i * 2.7f; P("steel_frame_shelves_03", 12.6f, z, 90); for (int k = 0; k < 4; k++) Head(k + i, 12.62f, k < 2 ? 1.18f : 0.55f, z + (k % 2 == 0 ? -0.55f : 0.55f), 90 + D(-20, 20), 0.86f); }
            // A belt that carries heads past the wall and out of sight.
            for (int k = 0; k < 8; k++) { float z = 19.8f + k * 1.1f; Tube("steel", new[] { V(24.5f, 0.72f, z), V(25.3f, 0.72f, z) }, 0.06f, 12, 0); foreach (var x in new[] { 24.44f, 25.36f }) if (k % 2 == 0) { Beam("iron", V(x, 0.36f, z), V(0.06f, 0.72f, 0.06f)); } } Beam("strip", V(24.9f, 0.79f, 23.65f), V(0.74f, 0.02f, 8.1f)); Beam("strip", V(24.9f, 0.655f, 23.65f), V(0.74f, 0.012f, 8.1f)); foreach (var x in new[] { 24.44f, 25.36f }) Beam("yellow", V(x, 0.74f, 23.65f), V(0.05f, 0.16f, 8.2f)); Solid("Belt", V(24.9f, 0.4f, 23.65f), V(1f, 0.8f, 8.2f)); for (int k = 0; k < 4; k++) Head(k, 24.9f, 0.82f, 20.6f + k * 1.9f, 270 + D(-30, 30), 0.95f);
            P("drill_press_01", 20.8f, 28f, 180); P("old_drill_press", 21.8f, 28.2f, 170); P("metal_tool_chest", 22.9f, 28.4f, 180); P("Barrel_02", 25.4f, 13.7f, 0); P("barrel_03", 24.7f, 13.8f, 60); P("industrial_storage_cart", 20.6f, 24.6f, 80); Pile(20.4f, 1.3f, 24.6f, 3, 80); foreach (var (x, y, z, s) in new[] { (13.6f, 0.25f, 24f, 0.5f), (13.5f, 0.74f, 24.02f, 0.44f), (14.1f, 0.2f, 24.5f, 0.4f) }) Beam("foam", V(x, y, z), V(s * 1.3f, s, s), Turn(x * 90)); Solid("Foam", V(13.7f, 0.5f, 24.2f), V(1.1f, 1f, 0.9f));
            Hang(17.6f, 19.4f, 5.5f, 2.5f, 24, true); Hang(17f, 25.6f, 5.5f, 2.5f, 20, true, 0.3f); Hang(22.8f, 16.4f, 5.5f, 2.5f, 18, true); Hang(23.3f, 24f, 5.5f, 2.5f, 18, true, 0.8f); Red(25.85f, 3.4f, 15.2f, 270, 9); Red(19f, 3.4f, 28.85f, 180, 8); Sign("Sign_Exit", 25.83f, 2.62f, 17.5f, 270, 0.9f, 0.34f); Sign("Poster_Family", 14f, 2f, 13.16f, 0, 0.85f, 1.2f);
        }

        static void Laundry()
        {
            // Three drums, big enough for a costume or for somebody in one.
            foreach (var x in new[] { -20.4f, -17.9f, -15.4f }) using (Track("drum")) { Beam("vat", V(x, 1.15f, 26.15f), V(2.1f, 2.3f, 1.3f)); Beam("iron", V(x, 0.06f, 26.15f), V(2.2f, 0.12f, 1.4f)); Lathe("steel", V(x, 1.15f, 25.46f), Vector3.back, Line(0, 0.86f, 0.06f, 0.86f, 0.1f, 0.8f, 0.1f, 0.66f, 0.05f, 0.62f), 30); Lathe("black", V(x, 1.15f, 25.47f), Vector3.back, Line(0.01f, 0.66f, 0.03f, 0.3f, 0.035f, 0), 26, 0); Beam("black", V(x + 0.7f, 2.1f, 25.48f), V(0.5f, 0.2f, 0.03f)); Beam("iron", V(x - 0.8f, 1.15f, 25.4f), V(0.1f, 0.3f, 0.1f)); Tube("pipe", new[] { V(x - 0.6f, 2.3f, 26.3f), V(x - 0.6f, 3.6f, 26.3f) }, 0.07f, 10, 0); } foreach (var x in new[] { -20.4f, -17.9f, -15.4f }) Solid("Drum", V(x, 1.15f, 26.15f), V(2.1f, 2.3f, 1.4f));
            Table(-17.2f, 19.4f, 3.4f, 1.2f, 0.9f, "wood", true); for (int k = 0; k < 4; k++) Pile(-18.4f + k * 0.8f, 0.9f, 19.4f, 2 + k % 3, D(-8, 8)); P("industrial_storage_cart", -20.6f, 13.2f, 90); Pile(-20.6f, 1.3f, 13.2f, 4, 90); P("industrial_storage_cart", -13.4f, 21.6f, 4); P("plastic_container", -14.1f, 13.4f, 80); Pile(-14.1f, 0.4f, 13.4f, 3, 80, 0.4f); P("all_purpose_cleaner", -19.4f, 25.1f, 0, 0, 1, false); P("WetFloorSign_01", -16.6f, 16.2f, 20); P("cement_bag", -21.3f, 10f, 70); P("cement_bag", -21.3f, 10f, 100, 0.2f);
            // Washing on lines across the south half.
            for (int k = 0; k < 3; k++) { float z = 11.6f + k * 1.7f; Tube("cable", new[] { V(-21.9f, 2.95f, z), V(-15.05f, 2.95f, z) }, 0.007f, 4, 0, 0); for (int j = 0; j < 2; j++) Put("Wet_" + (k + j) % 3, V(-19.2f + j * 2.2f + D(-0.2f, 0.2f), 2.96f, z), Turn(dice.Next(2) * 180), Vector3.one, true, At.Top, cloths[(k * 2 + j) % 5] + " thin"); }
            Tubes(-17.4f, 3.46f, 13.6f, false, 6.5f, true, 0.2f, Lamp.Kind.Main, 3.6f); Hang(-17.2f, 20.6f, 3.6f, 1.36f, 11, true); Tubes(-13.6f, 3.46f, 24.4f, true, 5.5f, false, 0.9f, Lamp.Kind.Main, 3.6f); Red(-21.85f, 2.9f, 21.6f, 90, 7); Red(-14f, 2.9f, 9.15f, 0, 5); Sign("Sign_Exit", -21.83f, 2.62f, 16.5f, 90, 0.9f, 0.34f);
        }

        static void Film()
        {
            const float y = 4; foreach (var z in new[] { 14f, 21f }) { P("Shelf_01", -14.7f, z, 90, y); foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, 0f), (1.4f, -0.25f) }) Reel(V(-14.7f, y + h, z + o), 0.15f, Quaternion.Euler(90, 0, 0)); } P("cardboard_box_01", -14.6f, 17.6f, 80, y); P("folding_wooden_stool", -12.5f, 24.4f, 10, y);
            foreach (var (n, z) in new[] { ("Poster_Family", 12.4f), ("Poster_Still", 17.4f), ("Poster_Suit", 22.6f) }) Sign(n, -12.16f, y + 1.75f, z, 270, 0.75f, 1.05f); foreach (var z in new[] { 13f, 21f, 29f }) Tubes(-13.5f, y + 2.8f, z, true, 4.6f, z == 21f, z > 28 ? 0.8f : 0.1f); Red(-14.85f, y + 2.3f, 25.6f, 90, 5);
        }
        /// <summary>A film reel, lying or standing.</summary>
        static void Reel(Vector3 at, float r, Quaternion turn)
        { using var track_ = Track("reel"); var up = turn * Vector3.forward; Lathe("steel", at, up, Line(0, 0.02f, 0, r, 0.004f, r, 0.004f, 0.02f), 22); Lathe("steel", at + up * 0.026f, up, Line(0, 0.02f, 0, r, 0.004f, r, 0.004f, 0.02f), 22); Lathe("black", at, up, Line(0.004f, r * 0.8f, 0.026f, r * 0.8f), 22, 0); }

        static void Booth()
        {
            const float y = 4; Table(0, 27.7f, 1f, 1.1f, 0.86f, "iron", true, 0, y); P("filmstrip_projector_8mm", 0, 27.75f, 0, y + 0.86f, 1.5f, false); foreach (var (x, h) in new[] { (-0.32f, 0.86f), (0.36f, 0.86f) }) Reel(V(x, y + h + 0.002f, 27.35f), 0.17f, Quaternion.Euler(-90, 0, 0));
            P("Shelf_01", 4.7f, 25.2f, 270, y); foreach (var (h, o) in new[] { (0.4f, -0.2f), (0.4f, 0.2f), (0.95f, -0.2f), (0.95f, 0.22f), (1.4f, 0f) }) Reel(V(4.7f, y + h, 25.2f + o), 0.15f, Quaternion.Euler(90, 0, 0)); Table(-3.9f, 24f, 1.7f, 0.7f, 0.76f, "wood", false, 0, y); P("cassette_player", -4.2f, 24f, 170, y + 0.76f, 1, false); P("plastic_monobloc_chair_01", -3.4f, 25.1f, 190, y); P("vintage_radio_transceiver", -3.5f, 24f, 180, y + 0.76f, 0.9f, false); P("wooden_crate_01", 3.9f, 23.5f, 0, y);
            Hang(0.2f, 25.4f, y + 3f, 1.36f, 9, true, 0.2f); Red(4.85f, y + 2.4f, 27.6f, 270, 5); Sign("Poster_Noise", -4.84f, y + 1.75f, 26.6f, 90, 0.75f, 1.05f);
        }

        // ---------- below ----------

        static void Machines()
        {
            const float y = -3; P("old_military_compressor", 10.6f, 47.6f, 90, y); P("portable_generator", 6.6f, 48.2f, 0, y); P("Barrel_01", -7.3f, 48.4f, 0, y); P("Barrel_02", -6.6f, 48.5f, 40, y); P("wooden_military_crate", -7.6f, 40.2f, 90, y); P("wooden_crate_02", -7.4f, 42.4f, 6, y); P("utility_box_02", 3.4f, 48.7f, 180, y); P("ladder_sectioned_01", -7.72f, 45.4f, 90, y, 1.05f);
            // The wheels that once turned the scenery.
            foreach (var (x, h, r) in new[] { (-3.4f, 1.3f, 0.95f), (-1.75f, 0.9f, 0.6f) }) { var c = V(x, y + h, 48.6f); Lathe("rust", c, Vector3.back, Line(0, 0, 0, r, 0.12f, r, 0.12f, 0), 34); for (int i = 0; i < (int)(r * 26); i++) { var q = Quaternion.Euler(0, 0, i * 360f / (int)(r * 26)); Beam("rust", c + V(0, 0, -0.06f) + q * V(0, r + 0.04f, 0), V(0.1f, 0.1f, 0.11f), q); } Lathe("iron", c, Vector3.back, Line(0, 0, 0, 0.1f, 0.2f, 0.1f, 0.2f, 0), 16); Beam("iron", c + V(0, 0, 0.14f), V(0.16f, 0.16f, 0.32f)); } Solid("Wheels", V(-2.9f, -1.9f, 48.6f), V(3.2f, 2.2f, 0.5f));
            foreach (var (x, z) in new[] { (-4.6f, 43.5f), (3.6f, 43.4f), (8.6f, 43.5f) }) Tubes(x, -0.52f, z, x > 0, 6, x == 3.6f, x > 8 ? 0.9f : 0.2f, Lamp.Kind.Main, -0.3f); Red(-7.85f, -0.95f, 43.8f, 90, 6); Red(11.85f, -0.95f, 41.4f, 270, 6); Red(-2.4f, -0.95f, 38.15f, 0, 5);
            Head(0, 6.2f, y, 39.2f, 200); Head(1, 6.9f, y, 39f, 160); Head(2, 6.6f, y, 39.9f, 220);
            Tubes(13f, -0.5f, 38.95f, false, 4, false, 0.6f, Lamp.Kind.Main, -0.3f); Red(13f, -0.95f, 39.85f, 180, 5);
        }
        static void Hidden()
        {
            const float y = -3; Table(16.2f, 43.6f, 1.7f, 1f, 0.76f, "wood", false, 0, y); P("folding_wooden_stool", 15.9f, 42.6f, 5, y); P("folding_wooden_stool", 16.5f, 44.7f, 185, y); Head(0, 15.9f, y + 0.8f, 43.6f, 170, 0.8f); Cabinet(19.7f, 42f, 270, y); P("Shelf_01", 19.7f, 45f, 270, y); P("throw_pillows_01", 18.6f, 46.4f, 0, y, 1.2f); P("throw_pillows_01", 17.4f, 46.5f, 10, y, 1.2f);
            foreach (var (x, h) in new[] { (14f, 1.7f), (15.1f, 1.8f), (16.3f, 1.65f) }) Sign("Paper_Pattern", x, y + h, 40.17f, 0, 0.8f, 0.6f, false); Hang(16.2f, 43.6f, -0.3f, 1.36f, 5f, true, 0.1f, Lamp.Kind.Always);
        }
        static void Throat() { for (int i = 0; i < 6; i++) Glow("Throat light", Slide.At(5.5f + i * 6.1f, out _) + Vector3.up * 1.2f, i % 2 == 0 ? new Color(1f, 0.2f, 0.12f) : new Color(1f, 0.62f, 0.25f), 1.6f, 5f, Lamp.Kind.Always); }

        static void NewSigns()
        {
            void S(string room, float x, float z, float yaw, float y) => Sign("Room_" + room, x, y, z, yaw, 1.05f, 0.35f);
            S("Foyer", -5.2f, 22.85f, 180, 2.7f); S("Store", -5.2f, 23.15f, 0, 2.7f); S("Theater", -5.2f, 28.85f, 180, 2.7f); S("Foyer", -5.2f, 29.15f, 0, 2.7f); S("Theater", 5.2f, 28.85f, 180, 2.7f); S("Foyer", 5.2f, 29.15f, 0, 2.7f); S("Cloak", 5.2f, 23.15f, 0, 2.7f); S("Foyer", 5.2f, 22.85f, 180, 2.7f); S("Cloak", 8.9f, 18.62f, 180, 3.2f); S("Fitting", 5.1f, 19.15f, 0, 2.7f);
            S("Laundry", -13.4f, 8.85f, 180, 2.6f); S("Wash", -13.4f, 9.15f, 0, 2.6f); S("Foyer", -12.15f, 25f, 270, 2.6f); S("Laundry", -11.85f, 25f, 90, 2.6f); S("Heads", 20.9f, 12.85f, 180, 2.5f); S("Dye", 20.9f, 13.15f, 0, 2.5f); S("Backstage", 14f, 28.85f, 180, 2.6f); S("Heads", 14f, 29.15f, 0, 2.6f); S("Heads", 11.85f, 26f, 270, 2.6f); S("Foyer", 12.15f, 26f, 90, 2.6f);
            S("Stage", 12.15f, 43.6f, 90, 3.2f); S("Backstage", 11.85f, 43.2f, 270, 3.4f); S("Booth", -13.5f, 8.85f, 180, 6.5f); S("Records", -13.5f, 9.15f, 0, 6.5f); S("Booth", -3.5f, 29.15f, 0, 6.5f); S("Machines", 11.7f, 40.85f, 180, 2.4f); S("Machines", 14.6f, 31.9f, 180, 2f);
        }
    }
}
`);
let a=fs.readFileSync(d+'Editor/Art.Shapes.cs','utf8'); a=a.replace(`        /// <summary>A round body with three sizes.`,`        /// <summary>A flat piece with four free corners, in order around it.</summary>
        public static void Quad(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 front, int shadows = 1)
        { using var track_ = Track("quad " + look);
            var q = In(Mat(look), (a + c) / 2, shadows); int s = q.v.Count; var n = Vector3.Cross(b - a, d - a).normalized; bool flip = Vector3.Dot(n, front) < 0; if (flip) n = -n; var r = (b - a).normalized; float w = (b - a).magnitude, h = (d - a).magnitude; foreach (var (p, uv) in new[] { (a, new Vector2(0, h)), (b, new Vector2(w, h)), (c, new Vector2(w, 0)), (d, Vector2.zero) }) { q.v.Add(p); q.n.Add(n); q.t.Add(new Vector4(r.x, r.y, r.z, -1)); q.uv.Add(uv); } q.tri.AddRange(flip ? new[] { s, s + 2, s + 1, s, s + 3, s + 2 } : new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
        }

        /// <summary>The shape of a ball to bump into, with the same holes.</summary>
        public static void SolidBall(string name, Vector3 at, Vector3 size, int sides, int rows, Func<Vector3, bool> cut, Quaternion turn)
        {
            Vector3 Unit(int i, int k) { float u = k * Mathf.PI * 2 / sides, v = i * Mathf.PI / rows; return new Vector3(Mathf.Sin(v) * Mathf.Sin(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Cos(u)); } var p = new List<Vector3>(); var t = new List<int>(); int w = sides + 1;
            for (int i = 0; i <= rows; i++) for (int k = 0; k <= sides; k++) p.Add(Vector3.Scale(Unit(i, k), size / 2)); for (int i = 0; i < rows; i++) for (int k = 0; k < sides; k++) if (cut == null || !cut(((Unit(i, k) + Unit(i + 1, k + 1)) / 2).normalized)) { int q = i * w + k; t.AddRange(new[] { q, q + w, q + 1, q + 1, q + w, q + w + 1 }); }
            var m = new Mesh { name = name + " solid" }; m.SetVertices(p); m.SetTriangles(t, 0); m.RecalculateBounds(); var g = Body(name, level); g.localPosition = at; g.localRotation = turn; g.gameObject.AddComponent<MeshCollider>().sharedMesh = m;
        }

        /// <summary>A round body with three sizes.`); fs.writeFileSync(d+'Editor/Art.Shapes.cs',a);
