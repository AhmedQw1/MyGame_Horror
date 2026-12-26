using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What you tell your friends about the drive: the billboards, Merry Gas, a parade float in a tree, the tunnel with a mouth, Merry on the roof and the bus stop.</summary>
    public static partial class Outside
    {
        /// <summary>Where nothing may grow: from, to, side from, side to, and if the grass stays away as well.</summary>
        static readonly (float s0, float s1, float a, float b, bool all)[] clear =
        {
            (96, 125, 5, 13, false), (229, 264, 3.5f, 24, true), (206, 231, 5, 14, false), (292, 321, -13, -5, false), (352, 380, -14.2f, -5, false), (450, 479, 5, 13, false), (565, 594, 5, 13, false), (650, 689, -60, 60, true)
        };
        static bool Clear(float s, float side, bool plant) { foreach (var c in clear) if (s > c.s0 && s < c.s1 && side > c.a && side < c.b && (c.all || !plant)) return true; return false; }

        const float gas = 246f, tunnel = Road.Tunnel, treeFloat = 374f; static readonly Vector3 big = new Vector3(-8f, 19.1f, -16.4f), stop = new Vector3(-16.7f, 0, -46.2f);

        /// <summary>A drawing that moves by itself, so it is its own object.</summary>
        static int loose;
        static Transform Loose(string name, Transform parent, Action draw)
        {
            string folder = Root + "/Prefabs/Road parts"; if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(Root + "/Prefabs", "Road parts"); float was = cell; cell = 60f; int before = parent.childCount; draw(); Save("Road parts/" + name + " " + ++loose, parent, false); cell = was; var t = parent.GetChild(before); t.name = name;
            foreach (var r in t.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Map.Outdoors; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } return t;
        }
        static float Under(Vector3 p) { float s = Road.Near(p), side = Road.Side(p, s); return Road.At(s, out _).y + Road.Ground(s, side); }

        static void Drive() { using (Track("billboard")) { Bill("Bill_Else", 122, 8.4f); Bill("Bill_Face", 318, -8.6f); Bill("Bill_Kids", 476, 8.4f); Bill("Bill_Size", 591, 8.6f); } using (Track("gas station")) Gas(); using (Track("lost float")) Stuck(); using (Track("clown tunnel")) Tunnel(); using (Track("big merry")) Stand(); using (Track("bus stop")) Stop(); using (Track("mural")) Mural(); using (Track("street end")) End_(); }

        /// <summary>Behind the van the street is closed: a bar that goes up for the car, and a fence on both sides of it. Nobody on foot gets any further.</summary>
        static void End_()
        {
            const float z = bar; Fence(V(-20.35f, 0.1f, z), V(-14.1f, 0.1f, z)); Fence(V(-3.7f, 0.1f, z), V(2.95f, 0.1f, z)); var room = V(-9, 1, z);
            // The box with the motor, and the fork that catches the other end.
            Beam("iron", V(-4.14f, 0.15f, z - 0.24f), V(0.46f, 0.05f, 0.5f), null, 1, room); Beam("yellow", V(-4.14f, 0.66f, z - 0.24f), V(0.34f, 0.98f, 0.36f), null, 1, room); Beam("iron", V(-4.14f, 1.17f, z - 0.24f), V(0.4f, 0.05f, 0.42f), null, 1, room); Beam("black", V(-4.14f, 0.7f, z - 0.054f), V(0.2f, 0.3f, 0.016f), null, 0, room); Lathe("steel", V(-4.25f, 1.0f, z - 0.08f), Vector3.forward, Line(0, 0.07f, 0.03f, 0.07f, 0.03f, 0.055f, 0.16f, 0.055f, 0.18f, 0.04f, 0.18f, 0), 14, 0, room);
            Beam("iron", V(-13.74f, 0.14f, z), V(0.3f, 0.04f, 0.3f), null, 1, room); Tube("yellow", new[] { V(-13.74f, 0.1f, z), V(-13.74f, 0.86f, z) }, 0.045f, 10, 0); Tube("yellow", new[] { V(-13.74f, 1.1f, z - 0.09f), V(-13.74f, 0.93f, z - 0.085f), V(-13.74f, 0.87f, z), V(-13.74f, 0.93f, z + 0.085f), V(-13.74f, 1.1f, z + 0.09f) }, 0.02f, 8, 0);
            posts.Add(V(-4.14f, 0.28f, z - 0.2f)); posts.Add(V(-13.74f, 0.1f, z));
        }
        const float bar = -50.45f;
        /// <summary>The bar itself, seen from its hinge.</summary>
        static void Bar(Transform on)
        {
            var hinge = Body("Boom", on); hinge.position = V(-4.25f, 1f, bar); Loose("Boom arm", hinge, () =>
            {
                const float to = -9.52f; int n = 15; for (int i = 0; i < n; i++) { float a = Mathf.Lerp(-0.1f, to, i / (float)n), b = Mathf.Lerp(-0.1f, to, (i + 1) / (float)n); Tube(i % 2 == 0 ? "redpaint" : "whitepaint", new[] { V(a, 0, 0), V(b, 0, 0) }, 0.04f, 12, 0); } Lathe("redpaint", V(to, 0, 0), Vector3.left, Line(0, 0.04f, 0.012f, 0.03f, 0.018f, 0), 12, 0);
                Tube("whitepaint", new[] { V(-0.5f, 0, 0), V(-0.62f, -0.48f, 0), V(-9.0f, -0.48f, 0), V(-9.12f, 0, 0) }, 0.02f, 8, 0.05f); for (int i = 1; i < 14; i++) { float x = Mathf.Lerp(-0.62f, -9.0f, i / 14f); if (Mathf.Abs(x + 4.81f) > 0.62f) Tube("whitepaint", new[] { V(x, 0, 0), V(x, -0.48f, 0) }, 0.011f, 6, 0, 0); }
                Tube("iron", new[] { V(-0.1f, 0, 0), V(0.42f, 0, 0) }, 0.045f, 10, 0); Beam("iron", V(0.6f, -0.02f, 0), V(0.38f, 0.3f, 0.2f));
                Beam("sign back", V(-4.81f, -0.24f, 0), V(1.24f, 0.68f, 0.05f)); Face(Mat("Boom_Out"), V(-4.81f, -0.24f, 0.026f), V(-1.2f, 0, 0), V(0, 0.646f, 0), V(-4.8f, 0, 1), 0, true); Face(Mat("Boom_In"), V(-4.81f, -0.24f, -0.026f), V(1.2f, 0, 0), V(0, 0.646f, 0), V(-4.8f, 0, -1), 0, true);
                foreach (var x in new[] { -4.81f, -9.3f }) { Lathe("black", V(x, 0.035f, 0), Vector3.up, Line(0, 0.045f, 0.05f, 0.045f, 0.06f, 0.036f), 12, 0); Ball("lamp red", V(x, 0.125f, 0), V(0.085f, 0.1f, 0.085f), 12, 8, null, null, false, 0); }
            }); hinge.gameObject.AddComponent<Boom>();
        }

        // ---------- billboards ----------

        static void Turned(float s, float side, out Vector3 p, out Quaternion r) { p = Road.At(s, side, out var t); r = t * Quaternion.Euler(0, side > 0 ? 14 : -14, 0); }
        static void Bill(string sign, float s, float side)
        {
            Turned(s, side, out var p, out var r); const float w = 6, h = 3, up = 3.5f; Vector3 P(float x, float y, float z) => p + r * V(x, y, z); var c = P(0, up, 0);
            foreach (var x in new[] { -2.1f, 0f, 2.1f }) { Beam("wood", P(x, 2.1f, 0.2f), V(0.2f, 6.0f, 0.2f), r); Tube("wood", new[] { P(x, 3.4f, 0.28f), P(x, -0.7f, 2.0f) }, 0.07f, 6, 0); }
            Beam("board", P(0, up, 0.05f), V(w + 0.1f, h + 0.1f, 0.08f), r); Face(Mat(sign), P(0, up, -0.004f), r * V(w, 0, 0), r * V(0, h, 0), c, 0, true); foreach (var y in new[] { -1, 1 }) Beam("whitepaint", P(0, up + y * (h / 2 + 0.08f), 0), V(w + 0.34f, 0.16f, 0.16f), r); foreach (var x in new[] { -1, 1 }) Beam("whitepaint", P(x * (w / 2 + 0.08f), up, 0), V(0.16f, h + 0.3f, 0.16f), r);
            // A plank to stand on for whoever changes the words, and three lamps over the picture.
            Beam("board", P(0, up - 1.86f, -0.42f), V(w - 0.4f, 0.05f, 0.5f), r); foreach (var x in new[] { -2.3f, 0f, 2.3f }) { Beam("iron", P(x, up - 1.92f, -0.3f), V(0.05f, 0.06f, 0.8f), r, 0); Tube("iron", new[] { P(x, up + 1.62f, 0), P(x, up + 2.0f, -0.5f), P(x, up + 1.95f, -1.0f) }, 0.025f, 6, 0.2f, 0); Lathe("iron", P(x, up + 1.96f, -1.0f), r * V(0, -1, 0.45f), Line(0, 0.03f, 0.05f, 0.09f, 0.16f, 0.17f), 12, 0); }
            foreach (var x in new[] { -2.1f, 2.1f }) { var q = P(x, 0, 0.2f); posts.Add(V(q.x, 0.2f, q.z)); }
        }
        static void BillLamp(string sign, float s, float side, float broken)
        {
            Turned(s, side, out var p, out var r); Vector3 P(float x, float y, float z) => p + r * V(x, y, z); Out(Shell.Make("Lamp " + sign, P(0.1f, 5.34f, -1.16f), r * V(0, -1.75f, 1f), Lamp.Kind.Always, Styles.Lamp, 22, 9, 134, false, broken, V(0, -0.01f, 0), V(0.2f, 0.03f, 0.2f), "lamp on", false));
        }
        static void Out(Lamp l) { l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; if (l.glass != null) l.glass.renderingLayerMask = Map.Outdoors; }

        /// <summary>The long board on the hall before the gate: everybody who was employee of the year.</summary>
        static readonly Vector3 mural = new Vector3(2.66f, 5.9f, -62f); const float muralLong = 27f;
        static void Mural()
        {
            var room = mural + V(-6, 0, 0); Beam("board", mural + V(0.05f, 0, 0), V(0.08f, 3.5f, muralLong + 0.1f), null, 1, room); Face(Mat("Mural_Years"), mural + V(-0.004f, 0, 0), V(0, 0, -muralLong), V(0, 3.375f, 0), room, 0, true); foreach (var y in new[] { -1, 1 }) Beam("whitepaint", mural + V(0, y * 1.76f, 0), V(0.16f, 0.16f, muralLong + 0.34f), null, 0, room); foreach (var s in new[] { -1, 1 }) Beam("whitepaint", mural + V(0, 0, s * (muralLong / 2 + 0.08f)), V(0.16f, 3.68f, 0.16f), null, 0, room);
            for (int i = -2; i <= 2; i++) { var a = mural + V(0, 1.8f, i * 5.6f); Tube("iron", new[] { a, a + V(-0.5f, 0.42f, 0), a + V(-1.25f, 0.36f, 0) }, 0.025f, 6, 0.2f, 0); Lathe("iron", a + V(-1.25f, 0.37f, 0), V(0.4f, -1, 0), Line(0, 0.03f, 0.05f, 0.09f, 0.16f, 0.18f), 12, 0); }
        }

        // ---------- Merry Gas ----------

        static Vector3 GasAt(float x, float y, float z, out Quaternion q) { var o = Road.At(gas, out q); var p = o + q * V(x, 0, z); p.y = o.y + y; return p; }
        static void Gas()
        {
            GasAt(0, 0, 0, out var q); Vector3 P(float x, float y, float z) => GasAt(x, y, z, out _); void B(string look, float x, float y, float z, float w, float h, float d, int shadow = 1, Quaternion? t = null) => Beam(look, P(x, y, z), V(w, h, d), q * (t ?? Quaternion.identity), shadow); void Post(float x, float z, float r) { var p = P(x, 0, z); posts.Add(V(p.x, r, p.z)); }
            B("wall concrete", 12.6f, -0.72f, 0, 15.4f, 1.6f, 25f, 0); float g = 0.08f; for (int i = 0; i < 3; i++) B("soot", 9.4f, g + 0.004f, -7f + i * 6.2f, 5.2f, 0.01f, 2.2f, 0);
            // The shop. The door is boarded up, the window is not.
            B("whitepaint", 18f, g + 1.6f, 1f, 4.4f, 3.2f, 9f); B("wall slab", 18f, g + 3.26f, 1f, 4.9f, 0.16f, 9.6f); B("redpaint", 15.76f, g + 2.72f, 1f, 0.06f, 0.42f, 9.02f); B("wall slab", 15.76f, g + 0.2f, 1f, 0.08f, 0.4f, 9.04f, 0); var left = q * Vector3.left; var room = P(18, 1.5f, 1); var rnd = new System.Random(31);
            Window(P(15.78f, g + 1.5f, 3.1f), left, 3.2f, 1.6f, 1, room, rnd); B("board", 15.75f, g + 1.06f, -1.7f, 0.05f, 2.1f, 1.0f); foreach (var (y, a) in new[] { (0.7f, 8f), (1.3f, -11f), (1.8f, 5f) }) B("wood", 15.71f, g + y, -1.7f, 0.03f, 0.17f, 1.5f, 0, Quaternion.Euler(a, 0, 0)); B("wood", 15.3f, g + 0.24f, 0.2f, 0.4f, 0.07f, 1.5f); foreach (var z in new[] { -0.4f, 0.8f }) B("iron", 15.3f, g + 0.1f, z, 0.36f, 0.21f, 0.05f);
            // Two pumps under a roof on two legs.
            foreach (var z in new[] { -3.4f, 3.4f }) { B("whitepaint", 9.4f, g + 1.95f, z, 0.26f, 3.9f, 0.26f); B("redpaint", 9.4f, g + 0.5f, z, 0.28f, 0.7f, 0.28f, 0); Post(9.4f, z, 0.22f); } B("wall slab", 9.4f, g + 4.05f, 0, 5.6f, 0.34f, 10f); foreach (var z in new[] { -5.03f, 5.03f }) B("redpaint", 9.4f, g + 4.05f, z, 5.66f, 0.36f, 0.06f, 0); foreach (var x in new[] { 6.57f, 12.23f }) B("redpaint", x, g + 4.05f, 0, 0.06f, 0.36f, 10.1f, 0);
            B("wall slab", 9.4f, g + 0.09f, 0, 1.1f, 0.18f, 4.6f, 0); foreach (var z in new[] { -1.1f, 1.1f })
            {
                B("redpaint", 9.4f, g + 0.88f, z, 0.5f, 1.4f, 0.62f); B("whitepaint", 9.4f, g + 1.66f, z, 0.54f, 0.18f, 0.66f); foreach (var s in new[] { -1, 1 }) { B("black", 9.4f + s * 0.252f, g + 1.2f, z, 0.01f, 0.34f, 0.44f, 0); B("bone", 9.4f + s * 0.256f, g + 1.24f, z, 0.01f, 0.1f, 0.36f, 0); }
                Ball("bone", P(9.4f, g + 2.0f, z), V(0.52f, 0.52f, 0.52f), 16, 12); Ball("hazard red", P(9.14f, g + 2.0f, z), V(0.16f, 0.16f, 0.16f), 10, 8, null, null, false, 0); foreach (var e in new[] { -1, 1 }) Ball("black", P(9.16f, g + 2.09f, z + e * 0.1f), V(0.06f, 0.08f, 0.07f), 8, 6, null, null, false, 0);
                Tube("black", new[] { P(9.4f, g + 1.4f, z + 0.32f), P(9.3f, g + 0.7f, z + 0.52f), P(9.3f, g + 0.34f, z + 0.42f), P(9.2f, g + 1.0f, z + 0.33f) }, 0.018f, 6, 0.12f, 0); Post(9.4f, z, 0.4f);
            }
            foreach (var x in new[] { 9.2f, 9.6f }) Tube("iron", new[] { P(x, g + 4.1f, -5.05f), P(x, g + 4.36f, -6.44f) }, 0.018f, 6, 0, 0);
            // The name on the roof, for whoever comes along.
            foreach (var x in new[] { 7.6f, 11.2f }) B("iron", x, g + 4.8f, -4.84f, 0.08f, 1.3f, 0.08f); B("sign back", 9.4f, g + 4.98f, -4.9f, 5.0f, 1.26f, 0.07f); Face(Mat("Sign_Gas"), P(9.4f, g + 4.98f, -4.945f), q * V(4.9f, 0, 0), V(0, 1.2f, 0), P(9.4f, 5, -4.9f), 0, true);
            // Old tires, and the fence behind that keeps nothing in.
            for (int i = 0; i < 4; i++) Lathe("black", P(14.2f + (i % 2) * 0.05f, g + 0.005f + i * 0.2f, -5.6f), Vector3.up, Line(0, 0.22f, 0, 0.33f, 0.04f, 0.38f, 0.15f, 0.38f, 0.19f, 0.33f, 0.19f, 0.22f), 18); Post(14.2f, -5.6f, 0.45f); foreach (var z in new[] { -3.4f, -1.2f, 1, 3.2f, 5.4f }) Post(15.9f, z, 0.6f);
            Merry_(P(6.6f, g, -9.4f), q); Post(6.6f, -9.4f, 0.8f);
        }
        /// <summary>Merry, sawn out of boards and painted, as tall as the roof. The arm that waves is made on its own.</summary>
        static void Merry_(Vector3 p, Quaternion q)
        {
            Vector3 P(float x, float y, float z = 0) => p + q * V(x, y, z); void Oval(string look, float x, float y, float w, float h, float z = 0, float thick = 0.06f, int shadow = 1) => Ball(look, P(x, y, z), V(w, h, thick), 26, 14, null, q, false, shadow);
            foreach (var s in new[] { -1, 1 }) { Beam("sign gold", P(s * 0.42f, 0.55f), V(0.4f, 1.2f, 0.05f), q); Oval("redpaint", s * 0.52f, 0.12f, 0.8f, 0.34f, -0.02f); Oval("sign gold", s * 0.78f, 4.5f, 0.72f, 0.72f); Oval("bone", s * 0.78f, 4.5f, 0.42f, 0.42f, -0.03f); }
            Oval("sign gold", 0, 1.95f, 2.0f, 2.4f); Oval("bone", 0, 1.85f, 1.3f, 1.6f, -0.03f); Oval("sign gold", 0, 3.75f, 2.2f, 2.0f, -0.02f); foreach (var (x, look) in new[] { (-0.38f, "sign blue"), (0.38f, "sign green") }) { Oval("whitepaint", x, 4.05f, 0.56f, 0.64f, -0.05f, 0.05f, 0); Oval(look, x + 0.04f, 4.05f, 0.3f, 0.34f, -0.07f, 0.05f, 0); Oval("black", x + 0.05f, 4.05f, 0.15f, 0.18f, -0.09f, 0.05f, 0); }
            Oval("redpaint", 0, 3.3f, 1.5f, 0.78f, -0.045f, 0.05f, 0); Oval("black", 0, 3.31f, 1.34f, 0.62f, -0.055f, 0.05f, 0); for (int i = -3; i <= 3; i++) Beam("bone", P(i * 0.16f, 3.5f - Mathf.Abs(i) * 0.012f, -0.09f), V(0.145f, 0.2f, 0.02f), q, 0); Ball("hazard red", P(0, 3.72f, -0.1f), V(0.42f, 0.42f, 0.2f), 18, 12, null, q); Beam("redpaint", P(0, 2.82f, -0.06f), V(0.9f, 0.3f, 0.03f), q * Quaternion.Euler(0, 0, 4), 0);
            // The other arm is on the hip. Two struts hold him from behind.
            Tube("sign gold", new[] { P(-0.85f, 2.5f), P(-1.5f, 1.9f), P(-0.85f, 1.35f) }, 0.13f, 8, 0.1f); foreach (var s in new[] { -1, 1 }) Tube("wood", new[] { P(s * 0.5f, 3.2f, 0.05f), P(s * 0.7f, -0.3f, 1.7f) }, 0.05f, 6, 0);
        }

        // ---------- the float in the tree ----------

        static Vector3 StuckAt(out Quaternion q) { var p = Road.At(treeFloat, -10.5f, out var t); q = t * Quaternion.Euler(14, 28, 21); return p + Vector3.up * 4.7f; }
        /// <summary>The two trees that hold it: one bit into its low edge, the other one caught its low end.</summary>
        static Vector3 StuckTrunk(int n) { var c = StuckAt(out var q); var p = c + q * (n == 0 ? V(-1.04f, 0, 0.15f) : V(-0.25f, 0, 2.18f)); float s = Road.Near(p); return Road.At(s, Road.Side(p, s), out _); }
        static void Stuck()
        {
            var c = StuckAt(out var q); Vector3 P(float x, float y, float z) => c + q * V(x, y, z);
            Beam("board", c, V(1.9f, 0.16f, 3.8f), q); foreach (var s in new[] { -1, 1 }) { Beam("cloth red", P(s * 0.96f, -0.24f, 0), V(0.04f, 0.5f, 3.84f), q); Beam("cloth red", P(0, -0.24f, s * 1.92f), V(1.96f, 0.5f, 0.04f), q); } for (int i = 0; i < 8; i++) foreach (var s in new[] { -1, 1 }) Ball("sign gold", P(s * 0.98f, -0.06f, -1.68f + i * 0.48f), V(0.1f, 0.34f, 0.4f), 10, 7, null, q, false, 0);
            foreach (var (x, z) in new[] { (-0.8f, -1.2f), (0.8f, -1.2f), (-0.8f, 1.2f) }) Lathe("iron", P(x, -0.55f, z), q * Vector3.right, Line(-0.05f, 0, -0.05f, 0.3f, 0.05f, 0.3f, 0.05f, 0), 16); Beam("iron", P(0, -0.55f, 1.2f), V(1.7f, 0.06f, 0.06f), q, 0); Beam("iron", P(0, -0.55f, -1.2f), V(1.7f, 0.06f, 0.06f), q, 0);
            Rest(4, P(0, 0.08f, -0.9f), q * Quaternion.Euler(8, 200, 0), 1.7f, 20, q * Vector3.up); Lathe("sign gold", P(0, 0.08f, 0.9f), q * Vector3.up, Line(0, 0.72f, 0.24f, 0.72f, 0.26f, 0.55f, 0.52f, 0.55f, 0.54f, 0.36f, 0.8f, 0.36f, 0.82f, 0), 22); foreach (var x in new[] { -0.85f, 0.85f }) Tube("iron", new[] { P(x, 0.08f, 1.7f), P(x, 1.9f, 1.75f) }, 0.03f, 6, 0); for (int i = 0; i < StuckLamps; i++) Ball("bone", StuckLamp(i), V(0.09f, 0.09f, 0.09f), 8, 6, null, null, false, 0);
            // It hangs on thick limbs, and where it hit the trunk the boards are broken.
            foreach (var (n, x, y, z, up) in new[] { (0, 0.86f, -0.66f, -0.35f, -0.25f), (0, 0.62f, -0.64f, 0.62f, -0.4f), (1, 0.7f, -0.7f, 1.55f, -0.1f), (1, -1.25f, -0.55f, 1.3f, -0.2f) }) { var t = StuckTrunk(n); var end = P(x, y, z); var at = V(t.x, end.y + up, t.z); var way = end - at; Tube("FirBark", new[] { at, at + way * 0.5f + Vector3.down * 0.05f, end, end + way * 0.12f }, 0.085f, 8, 0.2f); Tube("FirBark", new[] { end + way * 0.1f, end + way * 0.24f + Vector3.up * 0.06f }, 0.045f, 6, 0); Tube("FirBark", new[] { at + way * 0.6f, at + way * 0.75f + Vector3.up * 0.3f }, 0.035f, 6, 0); }
            foreach (var (z, yaw, tilt) in new[] { (-0.34f, 24f, 16f), (-0.16f, -8f, 28f), (0.5f, 12f, 22f), (0.68f, -22f, 12f) }) Beam("wood", P(-0.8f, 0.1f, z), V(0.42f, 0.035f, 0.13f), q * Quaternion.Euler(0, yaw, tilt)); foreach (var (x, len) in new[] { (0.85f, 2.6f), (-0.85f, 1.2f) }) Tube("rope", new[] { P(x, 1.88f, 1.75f), P(x, 1.0f, 1.95f) + V(0.1f, 0, 0), P(x, 1.0f, 1.95f) + V(0.16f, -len, 0.05f) }, 0.016f, 5, 0.3f, 0);
            // What is left of the branches it fell through.
            var r = new System.Random(5); for (int i = 0; i < 7; i++) { var from = P(-0.7f + (float)r.NextDouble() * 0.4f, -0.2f, -1.6f + i * 0.5f); Tube("wood", new[] { from, from + V(-0.9f + (float)r.NextDouble() * 0.6f, -0.5f - (float)r.NextDouble() * 0.5f, (float)r.NextDouble() - 0.5f) }, 0.035f, 5, 0); }
        }
        const int StuckLamps = 22; static Vector3 StuckLamp(int i) { var c = StuckAt(out var q); if (i < 14) { int s = i % 2 * 2 - 1; return c + q * V(s * 0.98f, 0.14f, -1.75f + i / 2 * 0.58f); } float f = (i - 14) / 7f; return c + q * V(-0.85f + 1.7f * f, 1.9f - 0.8f * f * (1 - f), 1.75f); }

        // ---------- the tunnel ----------

        const float inner = 4.9f, straight = 2.1f, round = 3.0f, wallHalf = Road.TunnelWall, wallTop = 8.9f, deep = Road.TunnelDeep;
        static Vector3 T(float ds, float side, float y) { var p = Road.At(tunnel + ds, out var t) + t * Vector3.right * side; p.y += y; return p; }
        static List<Vector2> Arch(float grow) { var l = new List<Vector2> { new Vector2(-inner - grow, -0.8f), new Vector2(-inner - grow, 0.9f) }; for (int i = 0; i <= 14; i++) { float a = Mathf.PI - i * Mathf.PI / 14; l.Add(new Vector2(Mathf.Cos(a) * (inner + grow), straight + Mathf.Sin(a) * (round + grow))); } l.Add(new Vector2(inner + grow, 0.9f)); l.Add(new Vector2(inner + grow, -0.8f)); return l; }
        /// <summary>How high the old railway bank is. The rails run over the road and into the forest on both sides.</summary>
        static float BankHigh(float ds, float side) { float a = Mathf.Abs(side); return 8.1f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(13f, 3f, Mathf.Abs(ds))) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(58, 40, a)); }
        static void Tunnel()
        {
            var a = Arch(0); Road.At(tunnel - deep, out var t0); Road.At(tunnel + deep, out var t1); Vector3 back = t0 * Vector3.back, fwd = t1 * Vector3.forward;
            // Inside: red like a throat at first, then only old bricks.
            const int rings = 6; for (int r = 0; r < rings; r++) { float d0 = -deep + r * 2 * deep / rings, d1 = d0 + 2 * deep / rings; for (int i = 0; i + 1 < a.Count; i++) { var mid = (a[i] + a[i + 1]) / 2; var to = T((d0 + d1) / 2, 0, straight) - T((d0 + d1) / 2, mid.x, mid.y); Quad(r < 2 ? "redpaint" : "wall old brick", T(d0, a[i].x, a[i].y), T(d1, a[i].x, a[i].y), T(d1, a[i + 1].x, a[i + 1].y), T(d0, a[i + 1].x, a[i + 1].y), to, 2); } }
            // The two walls with the hole, and the steps that hold the earth beside them.
            Vector2 Edge(Vector2 p) { if (p.y <= straight + 0.01f) return new Vector2(Mathf.Sign(p.x) * wallHalf, p.y); var d = p - new Vector2(0, straight); float k = Mathf.Min(Mathf.Abs(d.x) > 0.001f ? wallHalf / Mathf.Abs(d.x) : 99, d.y > 0.001f ? (wallTop - straight) / d.y : 99); return new Vector2(d.x * k, straight + d.y * k); }
            foreach (var (ds, look, front) in new[] { (-deep, "sign cream", back), (deep, "wall old brick", fwd) })
            {
                for (int i = 0; i + 1 < a.Count; i++) { Vector2 e0 = Edge(a[i]), e1 = Edge(a[i + 1]); Quad(look, T(ds, a[i].x, a[i].y), T(ds, a[i + 1].x, a[i + 1].y), T(ds, e1.x, e1.y), T(ds, e0.x, e0.y), front, 2); if (Mathf.Abs(e0.x) > wallHalf - 0.01f && e1.y > wallTop - 0.01f || Mathf.Abs(e1.x) > wallHalf - 0.01f && e0.y > wallTop - 0.01f) if ((e0 - e1).sqrMagnitude > 0.01f && Mathf.Abs(e0.y - e1.y) > 0.01f) { float x = Mathf.Sign(e0.x + e1.x) * wallHalf; Quad(look, T(ds, e0.x, e0.y), T(ds, x, wallTop), T(ds, x, wallTop), T(ds, e1.x, e1.y), front, 2); } }
                var q = ds < 0 ? t0 : t1; Beam("wall slab", T(ds, 0, wallTop + 0.1f), V(wallHalf * 2 + 0.5f, 0.24f, 0.8f), q); int way = ds < 0 ? -1 : 1; foreach (var s in new[] { -1, 1 }) foreach (var (d, h) in new[] { (1.1f, 6.4f), (3.3f, 4.2f), (5.5f, 2.2f) }) Beam("wall old brick", T(ds + way * d, s * (wallHalf + 0.1f), h / 2 - 0.6f), V(0.5f, h + 1.2f, 2.24f), q);
            }
            // The face around the hole. The road is his tongue.
            var lip = Arch(0.34f).Skip(1).ToList(); lip.RemoveAt(lip.Count - 1); Tube("hazard red", lip.Select(p => T(-deep - 0.2f, p.x, p.y)).ToArray(), 0.42f, 12, 0); foreach (var i in Enumerable.Range(0, 11)) { float an = Mathf.Lerp(150, 30, i / 10f) * Mathf.Deg2Rad; var p = new Vector2(Mathf.Cos(an) * inner, straight + Mathf.Sin(an) * round); float h = i % 2 == 0 ? 0.8f : 0.66f; if (i == 3) continue; Beam("bone", T(-deep - 0.12f, p.x, p.y - h * 0.32f), V(0.74f, h, 0.3f), t0 * Quaternion.Euler(0, 0, (p.x > 0 ? -1 : 1) * Mathf.Abs(p.x) * 4f)); }
            Vector3 F(float x, float y, float z) => T(-deep - z, x, y); foreach (var s in new[] { -1, 1 }) { Ball("whitepaint", F(s * 3.0f, 7.15f, 0.06f), V(2.3f, 2.5f, 0.7f), 30, 18, null, t0); Ball(s < 0 ? "sign blue" : "sign green", F(s * 2.7f, 6.85f, 0.36f), V(1.15f, 1.3f, 0.3f), 22, 12, null, t0, false, 0); Ball("black", F(s * 2.64f, 6.75f, 0.5f), V(0.6f, 0.7f, 0.16f), 16, 10, null, t0, false, 0); Tube("black", new[] { F(s * 1.7f, 8.3f, 0.2f), F(s * 3.0f, 8.72f, 0.2f), F(s * 4.3f, 8.15f, 0.2f) }, 0.16f, 8, 0.5f, 0); Ball("hazard red", F(s * 5.9f, 4.4f, 0.0f), V(1.9f, 1.9f, 0.5f), 22, 12, null, t0, false, 0); }
            Ball("hazard red", F(0, 6.15f, 0.55f), V(1.9f, 1.8f, 1.8f), 26, 18); var rnd = new System.Random(12); foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 9; i++) { float f = i / 8f; Ball("sign green", F(s * (7.0f + Mathf.Sin(f * 3.1f) * 0.9f), 5.6f + f * 3.9f, 0.1f + (float)rnd.NextDouble() * 0.4f), V(1, 1, 1) * (1.5f + (float)rnd.NextDouble() * 0.7f), 14, 9, null, Quaternion.Euler(i * 40, i * 70, 0)); }
            Beam("wood", F(0, 10.05f, 0.02f), V(6.6f, 1.68f, 0.12f), t0); foreach (var x in new[] { -2.6f, 2.6f }) Beam("iron", F(x, 9.9f, -0.12f), V(0.12f, 2.0f, 0.12f), t0); Face(Mat("Sign_Tunnel"), F(0, 10.05f, 0.09f), t0 * V(6.4f, 0, 0), V(0, 1.6f, 0), F(0, 10, 0), 0, true);
            const float tw = 3.1f; for (int i = 0; i < 7; i++) { float d0 = -deep - 0.4f - i * 1.15f, d1 = d0 - 1.15f; float W(int k) => tw / 2 * Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Max(0, k - 4) / 3f, 2))); for (int k = 0; k < 6; k++) { float x0 = k / 3f - 1, x1 = (k + 1) / 3f - 1; Vector3 G(float d, float x) => T(d, x, Road.Ground(tunnel + d, x) + 0.022f); Quad("redpaint", G(d0, x0 * W(i)), G(d0, x1 * W(i)), G(d1, x1 * W(i + 1)), G(d1, x0 * W(i + 1)), Vector3.up, 0); } }
            // The rails on top. Nothing has come along here for years.
            for (float x = -52; x < 52; x += 4) foreach (var d in new[] { -0.72f, 0.72f }) { Vector3 A(float s) => T(d, s, Mathf.Max(0, Mathf.Lerp(0, Road.Ground(tunnel, s), Mathf.InverseLerp(5, 12, Mathf.Abs(s)))) + BankHigh(d, s) + 0.2f); Girder("rail", A(x), A(x + 4.05f), 0.13f, 0.07f); }
            for (float d = -12; d <= 12; d += 1.2f) foreach (var s in new[] { -1, 1 }) { var p = T(d, s * (Mathf.Abs(d) > deep ? wallHalf : inner + 0.45f), 0); posts.Add(V(p.x, 0.5f, p.z)); }
        }
        /// <summary>The earth of the bank, in the same skin as the ground.</summary>
        static void Bank_()
        {
            string path = Root + "/Prefabs/Road bank.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Road bank" }, path); var all = Body("Bank", world); var m = Skin(); var ds = new[] { -13f, -11f, -9f, -7.5f, -6f, -4.5f, -3f, 0, 3, 4.5f, 6, 7.5f, 9, 11, 13 };
            void Piece(string name, float[] d, float[] sides)
            {
                var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>(); int w = sides.Length; foreach (var q in d) foreach (var s in sides) { float g = Mathf.Lerp(0, Road.Ground(tunnel + q, s), Mathf.InverseLerp(5, 12, Mathf.Abs(s))); v.Add(T(q, s, Mathf.Max(g, Mathf.Abs(s) < 9 ? 0 : -9) + BankHigh(q, s) - (Mathf.Abs(q) > 12.9f ? 0.5f : 0.02f))); uv.Add(new Vector2(Mathf.Max(20, Mathf.Abs(s)), 300 + q)); }
                for (int i = 0; i + 1 < d.Length; i++) for (int k = 0; k + 1 < w; k++) { int a = i * w + k; tri.AddRange(new[] { a, a + w, a + 1, a + 1, a + w, a + w + 1 }); }
                var mesh = new Mesh { name = name }; mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateNormals(); mesh.SetTangents(Enumerable.Repeat(new Vector4(1, 0, 0, -1), v.Count).ToList()); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path); var o = Body(name, all).gameObject; o.AddComponent<MeshFilter>().sharedMesh = mesh; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.TwoSided;
            }
            Piece("Bank over the road", ds.Where(x => Mathf.Abs(x) <= deep).ToArray(), new[] { -7.7f, -5, -2.5f, 0, 2.5f, 5, 7.7f }); var far = new[] { 7.7f, 9.5f, 12, 15, 19, 24, 30, 36, 42, 48, 54, 60 }; Piece("Bank right", ds, far); Piece("Bank left", ds, far.Select(x => -x).Reverse().ToArray());
        }

        // ---------- the roof and the bus stop ----------

        /// <summary>The iron frame on the roof of the factory. The head on it is made on its own, because it turns.</summary>
        static void Stand()
        {
            foreach (var x in new[] { -1, 1 }) foreach (var z in new[] { -1, 1 }) Girder("iron", big + V(x * 2.9f, -9.0f, z * 2.7f), big + V(x * 1.9f, -5.1f, z * 1.9f), 0.28f, 0.18f); foreach (var s in new[] { -1, 1 }) { Girder("iron", big + V(-2.6f, -7.8f, s * 2.4f), big + V(2.1f, -5.6f, s * 2.0f), 0.12f, 0.08f); Girder("iron", big + V(2.6f, -7.8f, s * 2.4f), big + V(-2.1f, -5.6f, s * 2.0f), 0.12f, 0.08f); Girder("iron", big + V(s * 2.6f, -7.8f, -2.4f), big + V(s * 2.0f, -5.6f, 2.0f), 0.12f, 0.08f); }
            // Two lamps on long arms over the street, so everybody can see his face.
            foreach (var s in new[] { -1, 1 }) { Girder("iron", big + V(s * 5.2f, -8.7f, -3.8f), big + V(s * 5.2f, -8.3f, -8.3f), 0.12f, 0.08f); Tube("iron", new[] { big + V(s * 5.2f, -7.2f, -4.2f), big + V(s * 5.2f, -8.25f, -8.0f) }, 0.02f, 6, 0, 0); Tube("iron", new[] { big + V(s * 5.2f, -8.9f, -4.2f), big + V(s * 5.2f, -7.2f, -4.2f) }, 0.05f, 8, 0); }
            Lathe("iron", big + V(0, -5.25f, 0), Vector3.up, Line(0, 0, 0, 3.0f, 0.3f, 3.0f, 0.3f, 2.2f, 0.6f, 2.2f, 0.6f, 0), 32);
        }
        static void Stop()
        {
            Vector3 P(float x, float y, float z) => stop + V(x, y, z); foreach (var z in new[] { -2.1f, 2.1f }) foreach (var x in new[] { -0.75f, 0.75f }) Beam("iron", P(x, 1.25f, z), V(0.08f, 2.5f, 0.08f)); Beam("wall corrugated", P(0.05f, 2.56f, 0), V(1.9f, 0.07f, 4.6f), Quaternion.Euler(0, 0, 4)); Beam("board", P(-0.78f, 1.3f, 0), V(0.05f, 2.1f, 4.2f)); foreach (var z in new[] { -2.12f, 2.12f }) Beam("board", P(-0.28f, 1.3f, z), V(1.0f, 2.1f, 0.05f)); Beam("wall slab", P(0, 0.05f, 0), V(1.9f, 0.1f, 4.6f), null, 0);
            Beam("wood", P(-0.36f, 0.5f, 0), V(0.46f, 0.06f, 3.9f)); foreach (var z in new[] { -1.6f, 0, 1.6f }) Beam("iron", P(-0.36f, 0.28f, z), V(0.4f, 0.38f, 0.06f)); Face(Mat("Poster_Sunday"), P(-0.745f, 1.65f, 1.35f), V(0, 0, 0.82f), V(0, 1.16f, 0), P(-1, 1.6f, 1.35f), 0, true); Face(Mat("Note_Cast"), P(-0.745f, 1.72f, -1.45f), V(0, 0, 0.42f), V(0, 0.42f, 0), P(-1, 1.6f, -1.4f), 0, true);
            Tube("pole", new[] { P(2.4f, -0.1f, -2.9f), P(2.4f, 2.9f, -2.9f) }, 0.045f, 8, 0); foreach (var s in new[] { -1, 1 }) Face(Mat("Sign_Bus"), P(2.4f, 2.45f, -2.9f + s * 0.052f), V(-s * 0.8f, 0, 0), V(0, 0.8f, 0), P(2.4f, 2.45f, -2.9f), 0, true); Beam("iron", P(2.4f, 2.45f, -2.9f), V(0.84f, 0.84f, 0.1f), null, 0); posts.Add(V(stop.x + 2.4f, 0.12f, stop.z - 2.9f));
            Block("Bus stop", P(-0.8f, 1.3f, 0), V(0.12f, 2.6f, 4.4f)); Block("Bus stop", P(-0.36f, 0.27f, 0), V(0.5f, 0.54f, 4.0f)); foreach (var z in new[] { -2.12f, 2.12f }) Block("Bus stop", P(-0.28f, 1.3f, z), V(1.0f, 2.6f, 0.1f)); Block("Bus sign", P(2.4f, 1.4f, -2.9f), V(0.12f, 2.8f, 0.12f));
        }

        // ---------- wind and rain ----------

        static readonly Vector3[] poles = { V(28.4f, 5, 8), V(28.6f, 5, 27), V(29f, 5, 42), V(42.6f, 5.2f, 25), V(52, 5, 8), V(52, 5, 34), V(41.6f, 5, 50) };
        /// <summary>The bunting between the poles of the float graveyard. Every line hangs on its own, so the wind can take it.</summary>
        static void Bunting(Transform on)
        {
            foreach (var (a, b) in new[] { (0, 1), (1, 2), (1, 3), (3, 4), (3, 5), (2, 6), (0, 3), (5, 6) })
            {
                Vector3 p = poles[a], r = poles[b]; float L = Vector3.Distance(p, r); int n = Mathf.RoundToInt(L / 0.55f); var t = Body("Bunting", on); t.SetPositionAndRotation(p, Quaternion.LookRotation(r - p)); t.gameObject.AddComponent<Sway>().late = p.x * 0.05f; Vector3 On(float f) => V(0, -3.2f * f * (1 - f) * L / 16, f * L);
                Loose("Line " + a + " " + b, t, () => { Tube("cable", Enumerable.Range(0, 13).Select(i => On(i / 12f)).ToArray(), 0.012f, 4, 0, 0); for (int i = 1; i < n; i++) { if ((i * 7 + a * 3 + b) % 9 == 0) continue; var c = On(i / (float)n); var u = V(0, 0, 0.17f); string look = new[] { "cloth red", "bone", "cloth blue", "felt yellow" }[i % 4]; var tip = c + V(0.05f * Mathf.Sin(i), -0.36f, 0); foreach (var f in new[] { 1, -1 }) Three(Mat(look), c - u, c + u, tip, V(f, 0, 0), c); } });
            }
        }
        /// <summary>The light of his eye, to be seen from the end of the road.</summary>
        static void Searchlight(Transform eye, float down)
        {
            const float far = 74, r0 = 0.5f; float r1 = r0 + far * Mathf.Tan(6.4f * Mathf.Deg2Rad); string path = Root + "/Prefabs/Searchlight.asset"; AssetDatabase.DeleteAsset(path); var mesh = new Mesh { name = "Searchlight" }; var v = new List<Vector3>(); var no = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>(); const int around = 40, long_ = 14;
            for (int k = 0; k <= long_; k++) for (int i = 0; i <= around; i++) { float f = Mathf.Pow(k / (float)long_, 1.6f), a = i * Mathf.PI * 2 / around, r = Mathf.Lerp(r0, r1, f); var o = V(Mathf.Cos(a), Mathf.Sin(a), 0); v.Add(o * r + Vector3.forward * (f * far)); no.Add((o - Vector3.forward * 0.11f).normalized); uv.Add(new Vector2(i / (float)around, f)); if (k < long_ && i < around) { int s = k * (around + 1) + i, u = s + around + 1; tri.AddRange(new[] { s, u, s + 1, s + 1, u, u + 1 }); } }
            mesh.SetVertices(v); mesh.SetNormals(no); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh, path); var t = Body("Searchlight", eye); t.localPosition = V(0, 0, 0.45f); t.localRotation = Quaternion.Euler(down, 0, 0); var up = eye.lossyScale; t.localScale = V(1 / up.x, 1 / up.y, 1 / up.z); t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; var rend = t.gameObject.AddComponent<MeshRenderer>(); rend.sharedMaterial = Saved("searchlight", "Monster Suit/Beam"); rend.shadowCastingMode = ShadowCastingMode.Off; rend.receiveShadows = false; rend.lightProbeUsage = LightProbeUsage.Off; rend.reflectionProbeUsage = ReflectionProbeUsage.Off; rend.renderingLayerMask = Map.Outdoors;
        }
        /// <summary>The drizzle hangs around the viewer on two drums of air, the wind and the far sounds have no place at all.</summary>
        static void Weather_()
        {
            var t = Body("Weather", null); var w = t.gameObject.AddComponent<Weather>(); w.fair = Body("Fairground", t); w.fair.position = V(200, 20, 90); var r = Body("Drizzle", t); string path = Root + "/Prefabs/Rain.asset"; AssetDatabase.DeleteAsset(path); var mesh = new Mesh { name = "Rain" }; var v = new List<Vector3>(); var uv = new List<Vector2>(); var k = new List<Vector2>(); var tri = new List<int>();
            foreach (var (layer, radius, columns) in new[] { (0, 3.3f, 190), (1, 6.4f, 330) }) for (int i = 0; i <= 28; i++) { float a = i / 28f, x = Mathf.Sin(a * Mathf.PI * 2) * radius, z = Mathf.Cos(a * Mathf.PI * 2) * radius; int s = v.Count; for (int y = 0; y <= 1; y++) { v.Add(V(x, y == 0 ? -4 : 5.5f, z)); uv.Add(new Vector2(a * columns, y * 9.5f)); k.Add(new Vector2(layer, y)); } if (i < 28) tri.AddRange(new[] { s, s + 1, s + 2, s + 2, s + 1, s + 3 }); }
            mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetUVs(1, k); mesh.SetTriangles(tri, 0); mesh.bounds = new Bounds(Vector3.zero, V(14, 14, 14)); AssetDatabase.CreateAsset(mesh, path); r.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; w.rain = r.gameObject.AddComponent<MeshRenderer>(); w.rain.sharedMaterial = Saved("rain", "Monster Suit/Rain"); w.rain.shadowCastingMode = ShadowCastingMode.Off; w.rain.receiveShadows = false; w.rain.lightProbeUsage = LightProbeUsage.Off; w.rain.reflectionProbeUsage = ReflectionProbeUsage.Off; w.rain.enabled = false;
        }

        // ---------- what moves and what shines ----------

        static void Alive()
        {
            loose = 0; var on = Body("Sights", world); var was = Shell.lamps; Shell.lamps = Body("Drive lamps", world); BillLamp("else", 122, 8.4f, 0.2f); BillLamp("face", 318, -8.6f, 1.2f); BillLamp("kids", 476, 8.4f, 0); BillLamp("size", 591, 8.6f, 0.4f);
            Bunting(on); Bar(on); Weather_();
            // He still waves.
            var arm = Body("Merrys arm", on); arm.position = GasAt(6.6f, 0.08f, -9.4f, out var q) + q * V(0.86f, 2.5f, -0.02f); arm.rotation = q; Loose("Arm", arm, () => { Tube("sign gold", new[] { Vector3.zero, V(0.6f, 0.5f, 0), V(0.75f, 1.35f, 0) }, 0.14f, 9, 0.2f); Ball("sign gold", V(0.78f, 1.62f, -0.02f), V(0.6f, 0.62f, 0.1f), 20, 12); foreach (var a in new[] { -38f, -12f, 14f, 40f }) Ball("sign gold", V(0.78f, 1.62f, -0.02f) + Quaternion.Euler(0, 0, a) * V(0, 0.38f, 0), V(0.17f, 0.34f, 0.09f), 10, 8, null, Quaternion.Euler(0, 0, a)); }); var w = arm.gameObject.AddComponent<Swinger>(); w.axis = Vector3.forward; w.swing = 24; w.every = 1.15f; w.rest = 2.2f;
            Out(Shell.Make("Gas lamp", GasAt(9.4f, 3.86f, 0, out _), Vector3.down, Lamp.Kind.Always, Styles.Strip, 26, 13, 150, false, 0.9f, V(0, 0, 0), V(0.16f, 0.05f, 1.3f), "lamp cold"));
            // Half of its lamps still burn.
            var fl = Body("Float lamps", on); var bl = fl.gameObject.AddComponent<Blinker>(); bl.groups = Enumerable.Range(0, 3).Select(g => (Renderer)Loose("Bulbs " + g, fl, () => { for (int i = 0; i < StuckLamps; i++) if (i * 7 % 6 == g) Ball(g == 1 ? "lamp red" : "lamp on", StuckLamp(i), V(0.12f, 0.12f, 0.12f), 8, 6, null, null, false, 0); }).GetComponentInChildren<MeshRenderer>()).ToArray();
            var gl = new GameObject("Glow").AddComponent<Light>(); gl.transform.SetParent(fl, false); gl.transform.position = StuckAt(out var fq) + fq * V(0.5f, 1.3f, 0); gl.type = LightType.Point; gl.range = 7; gl.intensity = 5; gl.color = Styles.Lamp; gl.shadows = LightShadows.None; gl.gameObject.AddComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; bl.glow = gl;
            // One stage lamp fell off. It still points at the place it fell from.
            { var at = Road.At(treeFloat - 3.4f, -6.6f, out _) + V(0, 0.22f, 0); Out(Shell.Make("Fallen lamp", at, StuckAt(out _) + V(0, 0.7f, 0) - at, Lamp.Kind.Always, Styles.Lamp, 75, 15, 64, false, 0.7f, V(0, 0, 0), V(0.26f, 0.14f, 0.26f), "lamp on", false)); }
            // Merry of Merry Gas, and his name, for everybody who is short on fuel.
            { GasAt(0, 0, 0, out var gq); Out(Shell.Make("Merry lamp", GasAt(4.9f, 0.3f, -12.9f, out _), gq * V(0.42f, 0.62f, 1f), Lamp.Kind.Always, Styles.Lamp, 46, 11, 84, false, 0.3f, V(0, 0, 0), V(0.22f, 0.12f, 0.22f), "lamp on", false)); Out(Shell.Make("Gas sign lamp", GasAt(9.4f, 4.5f, -6.5f, out _), gq * V(0, 0.42f, 1f), Lamp.Kind.Always, Styles.Lamp, 15, 7, 128, false, 1f, V(0, 0, 0), V(0.5f, 0.07f, 0.14f), "lamp on", false)); }
            // Two lamps over the long board are dead, the one over tonight is not.
            foreach (var (i, broken) in new[] { (-2, 0f), (0, 1.3f), (1, 0.25f) }) Out(Shell.Make("Mural lamp", mural + V(-1.31f, 2.08f, i * 5.6f), V(1f, -1.55f, 0), Lamp.Kind.Always, Styles.Lamp, 24, 8.5f, 132, false, broken, V(0, -0.01f, 0), V(0.2f, 0.03f, 0.2f), "lamp on", false));
            // The face of the tunnel is lit from below, and one lamp is left inside.
            Road.At(tunnel - deep, out var t); Out(Shell.Make("Face lamp", T(-deep - 7f, -5.2f, 0.4f), t * V(0.55f, 0.62f, 1f), Lamp.Kind.Always, Styles.Lamp, 95, 19, 96, true, 0.5f, V(0, 0, 0), V(0.24f, 0.08f, 0.24f), "lamp on", false)); Out(Shell.Make("Throat lamp", T(1.5f, 0.6f, 4.86f), Vector3.down, Lamp.Kind.Always, Styles.Emergency, 9, 9, 140, false, 1.4f, V(0, 0, 0), V(0.3f, 0.06f, 0.16f), "lamp red", false));
            // Merry on the roof. One eye is lit and looks for you.
            var m = Body("Big Merry", on); m.position = big; m.rotation = Quaternion.Euler(0, 182, 0); m.localScale = Vector3.one * 1.5f; var turn = m.gameObject.AddComponent<Swinger>(); turn.swing = 44; turn.every = 17; turn.rest = 5; Loose("Head", m, () =>
            {
                // The same face as in the hall. He sits on his ring, one eye has come loose, and his teeth are too long.
                const float s6 = 6f; Vector3 M(float x, float y, float z) => V(x, y, z) * s6 + V(0, -0.55f, 0); Put("Merry_mid", M(0, 0, 0), Quaternion.identity, Vector3.one * s6, true, At.Origin);
                Ball("bone", M(-0.18f, 0.2f, 0.3f), V(1.16f, 1.16f, 1.16f), 22, 14, null, null, false, 0); Lathe("dye green", M(-0.18f, 0.2f, 0.3f), V(-0.12f, -0.45f, 1), Line(0.47f, 0.34f, 0.53f, 0.26f, 0.57f, 0.14f, 0.59f, 0), 20, 0); Lathe("black", M(-0.18f, 0.2f, 0.3f), V(-0.12f, -0.45f, 1), Line(0.555f, 0.19f, 0.58f, 0.12f, 0.6f, 0), 16, 0); Ball("iron", M(0.18f, 0.252f, 0.235f), V(1.2f, 1.2f, 0.9f), 20, 14, null, null, false, 0);
                Ball("hazard red", M(0, 0.084f, 0.405f), V(1.2f, 1.1f, 1.1f), 24, 16); for (int i = -3; i <= 3; i++) { float a = Mathf.PI / 2 + i * 0.27f; Beam("bone", M(Mathf.Cos(a) * 0.185f, -0.165f + Mathf.Sin(a) * 0.12f, 0.33f - Mathf.Abs(i) * 0.008f), V(0.27f, 0.42f, 0.13f), Quaternion.Euler(0, -i * 7f, i * 6f)); }
                foreach (var s in new[] { -1, 1 }) Lathe("cloth red", V(0, -2.86f, 2.1f), V(s, 0.12f, 0), Line(0, 0.2f, 0.4f, 0.34f, 1.5f, 0.85f, 1.52f, 0), 14);
            });
            var eye = Shell.Make("Merrys eye", big, V(0, 0, 1), Lamp.Kind.Always, new Color(1f, 0.82f, 0.45f), 260, 78, 24, false, 0.12f, V(0, 0, 0), V(0.1f, 0.1f, 0.1f), "lamp on"); eye.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = 1u << 14; eye.transform.SetParent(m, false); eye.transform.localPosition = V(1.08f, 0.96f, 1.62f); eye.transform.localRotation = Quaternion.identity; eye.bulb.transform.localRotation = Quaternion.Euler(17, 0, 0); Searchlight(eye.transform, 17); eye.bulb.transform.localPosition = V(0, 0, 0.6f); var pane = eye.glass.GetComponent<MeshFilter>(); Loose("Lit eye", eye.transform, () => Ball("lamp on", Vector3.zero, V(1.08f, 1.08f, 0.7f), 22, 14, null, null, false, 0)); if (pane != null) pane.transform.localScale = Vector3.one * 0.01f;
            Out(Shell.Make("Roof lamp", big + V(-5.2f, -8.12f, -8.2f), V(0.5f, 0.8f, 0.55f), Lamp.Kind.Always, Styles.Lamp, 230, 26, 84, false, 0.2f, V(0, 0, 0), V(0.34f, 0.14f, 0.34f), "lamp on", false)); Out(Shell.Make("Roof lamp 2", big + V(5.2f, -8.12f, -8.2f), V(-0.5f, 0.8f, 0.55f), Lamp.Kind.Always, Styles.Strip, 80, 26, 84, false, 0f, V(0, 0, 0), V(0.34f, 0.14f, 0.34f), "lamp cold", false));
            // The last window.
            var win = Body("Last window", on); win.position = V(-18.375f, 8.8f, -21.185f); Loose("Pane", win, () => Face(Mat("lit pane"), Vector3.zero, V(2.4f, 0, 0), V(0, 2.2f, 0), V(0, 0, 1), 0, true)); var man = Body("Somebody", win); man.localPosition = V(0.3f, -0.4f, -0.006f); Loose("Shape", man, () => { Beam("black", V(0, -0.36f, 0), V(0.66f, 0.7f, 0.004f), null, 0); Ball("black", V(0, 0.22f, 0), V(0.36f, 0.46f, 0.006f), 16, 10, null, null, false, 0); Beam("black", V(0, 0.42f, 0), V(0.6f, 0.05f, 0.004f), null, 0); Beam("black", V(0, 0.58f, 0), V(0.36f, 0.3f, 0.004f), null, 0); }); win.gameObject.AddComponent<LastWindow>().somebody = man;
            // Three wait at the bus stop. The others only come for the way home.
            var bs = Body("Bus stop", on); var b = bs.gameObject.AddComponent<BusStop>(); b.waiting = new[] { ("SuitRabbit", -1.25f), ("SuitGrin", 0.05f), ("SuitGoat", 1.3f) }.Select(k => { var p = Works.Person(k.Item1, bs); p.transform.SetPositionAndRotation(stop + V(-0.3f, 0.06f, k.Item2), Quaternion.Euler(0, 90, 0)); return p; }).ToArray();
            b.late = new[] { ("SuitGrin", 1.35f, 2.9f, 96f), ("SuitGoat", 1.5f, -0.4f, 84f), ("SuitRabbit", 1.25f, -1.75f, 100f), ("SuitGrin", 1.0f, 4.0f, 110f) }.Select(k => { var p = Works.Person(k.Item1, bs); p.transform.SetPositionAndRotation(stop + V(k.Item2, 0, k.Item3), Quaternion.Euler(0, k.Item4, 0)); return p; }).ToArray(); b.names = b.late.Select(p => { var tag = Body("Name", p.transform); tag.localPosition = V(0, 1.18f, 0.27f); Loose("Tag", tag, () => { Beam("paper", V(0, 0, -0.008f), V(0.5f, 0.17f, 0.01f), null, 0); }); return Works.Write(tag, V(0, 0, 0.004f), 0, 0.075f); }).ToArray(); foreach (var p in b.late) p.gameObject.SetActive(false);
            Out(Shell.Make("Bus stop lamp", stop + V(0.1f, 2.46f, 0.3f), Vector3.down, Lamp.Kind.Always, Styles.Strip, 5, 6, 140, false, 1.1f, V(0, 0, 0), V(0.1f, 0.05f, 0.9f), "lamp cold", false)); Shell.lamps = was;
        }
    }
}
