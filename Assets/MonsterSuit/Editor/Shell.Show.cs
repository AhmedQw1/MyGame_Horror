using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The part of the building where the show was made: theater, stage, backstage, what lies under them, and the pipe that leads there.</summary>
    public static partial class Shell
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        /// <summary>The smooth slope under steps, or a ramp.</summary>
        static void Slope(Vector3 a, Vector3 b, float w) { var d = b - a; var q = Quaternion.LookRotation(new Vector3(d.x, 0, d.z)); var up = Vector3.Cross(d, q * Vector3.right).normalized; Solid("Slope", (a + b) / 2 - up * 0.1f, new Vector3(w, 0.2f, d.magnitude), Quaternion.LookRotation(d, up)); }
        /// <summary>The four sides of a hole between two floors, seen from inside.</summary>
        static void Shaft(string look, float x0, float x1, float z0, float z1, float y0, float y1, Vector3 room)
        {
            float w = x1 - x0, d = z1 - z0, h = y1 - y0, y = (y0 + y1) / 2, x = (x0 + x1) / 2, z = (z0 + z1) / 2; var up = Vector3.up * h;
            Face(Mat(look), V(x0, y, z), Vector3.forward * d, up, room, 2); Face(Mat(look), V(x1, y, z), Vector3.back * d, up, room, 2); Face(Mat(look), V(x, y, z0), Vector3.left * w, up, room, 2); Face(Mat(look), V(x, y, z1), Vector3.right * w, up, room, 2);
        }
        /// <summary>Heavy cloth in folds, seen from both sides.</summary>
        public static void Drape(string look, Vector3 a, Vector3 b, float bottom, float top, float fold = 0.17f, float deep = 0.075f, Vector3? room = null)
        { using var track_ = Track("drape " + look);
            // Every wave is round and has its own depth. The folds are narrow at the top, where the cloth is gathered, and wide at the hem.
            a.y = b.y = 0; var d = b - a; float W = d.magnitude, wave = fold * 2, seed = a.x * 1.7f + a.z * 3.1f + W; int waves = Mathf.Max(1, Mathf.RoundToInt(W / wave)), cols = waves * 9 + 1, rows = Mathf.Clamp(Mathf.RoundToInt((top - bottom) / 0.9f) + 1, 3, 9); wave = W / waves; var along = d / W; var side = Vector3.Cross(Vector3.up, along);
            var net = new Vector3[rows, cols]; float Rough(float x, float y) => Mathf.PerlinNoise(x + seed + 50, y + 9.3f) - 0.5f;
            for (int r = 0; r < rows; r++) for (int c = 0; c < cols; c++)
            {
                float t = r / (rows - 1f), s = c / (cols - 1f) * W, turn = s / wave * Mathf.PI * 2 + Rough(s / wave * 0.45f, t * 1.4f) * 2.2f, end = Mathf.Clamp01(Mathf.Min(s, W - s) / (wave * 0.5f)); float depth = deep * (0.72f + 0.9f * (Rough(s / wave * 0.37f + 20, 4) + 0.5f)) * Mathf.Lerp(1.12f, 0.8f, t);
                net[r, c] = a + along * (s - Mathf.Sin(turn * 2) * wave * 0.05f * end) + side * (Mathf.Sin(turn) * depth + Rough(s * 0.5f, t * 1.2f + 30) * deep * 0.7f * (1 - t)) + Vector3.up * (Mathf.Lerp(bottom, top, t) + (r == 0 ? Rough(s / wave * 0.8f, 60) * 0.03f + 0.012f : 0));
            }
            var mid = (a + b) / 2 + Vector3.up * ((top + bottom) / 2); Net(look, net, mid + side * 20, room ?? mid, 2); Net(look, net, mid - side * 20, room ?? mid, 0);
        }

        static void Theater()
        {
            const float top = 8f, up = 4f;
            foreach (var x in new[] { -9.8f, 9.8f }) foreach (var z in new[] { 33.6f, 37.2f }) { Tube("wood", new[] { V(x, 0, z), V(x, top, z) }, 0.15f, 14, 0); Lathe("brass", V(x, 0, z), Vector3.up, Line(0, 0.23f, 0.1f, 0.23f, 0.16f, 0.16f), 18); Lathe("brass", V(x, top, z), Vector3.down, Line(0, 0.26f, 0.12f, 0.24f, 0.3f, 0.155f), 18); Solid("Column", V(x, top / 2, z), V(0.3f, top, 0.3f)); /* all the way up, or somebody jumps from the balcony into it */ }
            foreach (var z in new[] { 33.6f, 37.2f, 40.2f }) Girder("wood", V(-12, top - 0.17f, z), V(12, top - 0.17f, z), 0.32f, 0.2f);
            // The balcony hangs over the last rows.
            var room = V(0, 1, 35); Face(Mat("floor wood"), V(0, up, 30.58f), Vector3.right * 23.7f, Vector3.forward * 2.86f, room, 2); Face(Mat("ceiling"), V(0, up - 0.15f, 30.58f), Vector3.right * 23.7f, Vector3.back * 2.86f, room, 0); Solid("Walk", V(0, up - 0.08f, 30.58f), V(23.7f, 0.16f, 2.86f));
            Beam("wood", V(0, up - 0.08f, 32.03f), V(23.7f, 0.26f, 0.08f), null, 1, room); Beam("wall red", V(-0.72f, up + 0.52f, 31.95f), V(22.2f, 0.92f, 0.1f), null, 1, room); Beam("wood", V(-0.72f, up + 1.0f, 31.95f), V(22.26f, 0.07f, 0.2f), null, 1, room); Tube("brass", new[] { V(-11.82f, up + 1.08f, 31.95f), V(10.38f, up + 1.08f, 31.95f) }, 0.022f, 8); Solid("Parapet", V(-0.72f, up + 0.55f, 31.95f), V(22.2f, 1.1f, 0.14f));
            foreach (var x in new[] { -9.8f, -3.5f, 3.5f, 9.8f }) { Tube("wood", new[] { V(x, 0, 31.85f), V(x, up - 0.15f, 31.85f) }, 0.085f, 12, 0); Lathe("brass", V(x, 0, 31.85f), Vector3.up, Line(0, 0.14f, 0.07f, 0.14f, 0.11f, 0.09f), 14); Solid("Post", V(x, 2, 31.85f), V(0.18f, 3.9f, 0.18f)); }
            Stairs(V(11.1f, 0, 39f), V(11.1f, up, 32f), 1.4f);
            // The frame around the stage.
            var front = V(0, 1, 39); foreach (var s in new[] { -1, 1 }) { Beam("wood", V(s * 10.32f, 3.25f, 40.74f), V(0.62f, 6.5f, 0.24f), null, 1, front); Tube("brass", new[] { V(s * 10.06f, 0.02f, 40.6f), V(s * 10.06f, 6.2f, 40.6f) }, 0.035f, 9); Tube("brass", new[] { V(s * 10.58f, 0.02f, 40.6f), V(s * 10.58f, 6.2f, 40.6f) }, 0.022f, 8); Solid("Frame", V(s * 10.32f, 3.25f, 40.74f), V(0.62f, 6.5f, 0.24f)); }
            Beam("wood", V(0, 6.52f, 40.74f), V(21.5f, 0.66f, 0.26f), null, 1, front); Tube("brass", new[] { V(-10.7f, 6.24f, 40.58f), V(10.7f, 6.24f, 40.58f) }, 0.035f, 9); Tube("brass", new[] { V(-10.7f, 6.8f, 40.58f), V(10.7f, 6.8f, 40.58f) }, 0.022f, 8);
            Beam("wood", V(0, 0.965f, 40.9f), V(20.3f, 0.08f, 0.36f), null, 1, front); foreach (var s in new[] { -1, 1 }) Beam("wood", V(s * 10.05f, 3.6f, 41.02f), V(0.12f, 5.3f, 0.36f), null, 1, front); Beam("wood", V(0, 6.25f, 41.02f), V(20.3f, 0.12f, 0.36f), null, 1, front);
            foreach (var s in new[] { -1, 1 }) { for (int i = 0; i < 5; i++) Beam("wood", V(s * 9f, 0.1f * (i + 1), 39.2f + 0.33f * (i + 0.5f)), V(1.6f, 0.2f * (i + 1), 0.33f), null, 1, front); Slope(V(s * 9f, 0, 39.1f), V(s * 9f, 1f, 40.86f), 1.6f); }
        }

        static void Stage()
        {
            var room = V(0, 2, 45);
            // The curtain is open. Its two halves hang at the sides, and black cloth hides the wings.
            foreach (var s in new[] { -1, 1 }) { foreach (var z in new[] { 43.6f, 47.2f }) Drape("cloth black", V(s * 11.8f, 0, z), V(s * 9.9f, 0, z), 1.03f, 7.4f, 0.24f, 0.05f, room); }
            Drape("cloth red", V(-9.95f, 0, 41.2f), V(9.95f, 0, 41.2f), 5.35f, 6.4f, 0.26f, 0.08f, room); Drape("cloth black", V(-11.7f, 0, 48.55f), V(11.7f, 0, 48.55f), 1.03f, 7.6f, 0.3f, 0.06f, room);
            foreach (var z in new[] { 42.3f, 43.6f, 45.4f, 47.2f, 48.55f }) { Tube("iron", new[] { V(-11.9f, 7.62f, z), V(11.9f, 7.62f, z) }, 0.03f, 8); foreach (var x in new[] { -9f, -3f, 3f, 9f }) Tube("cable", new[] { V(x, 7.62f, z), V(x, 9f, z) }, 0.007f, 4, 0, 0); }
            // The square hole of the lift.
            Shaft("wall concrete", -1.2f, 1.2f, 44.8f, 47.2f, -0.3f, 1f, room); foreach (var s in new[] { -1, 1 }) { Solid("Shaft", V(s * 1.27f, 0.2f, 46), V(0.14f, 1f, 2.7f)); Solid("Shaft", V(0, 0.2f, 46 + s * 1.27f), V(2.7f, 1f, 0.14f)); Beam("yellow", V(s * 1.25f, 1.002f, 46), V(0.09f, 0.012f, 2.6f), null, 0, room); Beam("yellow", V(0, 1.002f, 46 + s * 1.25f), V(2.42f, 0.012f, 0.09f), null, 0, room); }
        }

        static void Backstage()
        {
            // From the stage door a landing and a ramp, wide enough for a float.
            Beam("ply", V(13.08f, 0.5f, 45.55f), V(1.85f, 1f, 2.9f)); Solid("Landing", V(13.08f, 0.5f, 45.55f), V(1.85f, 1f, 2.9f)); var a = V(13.08f, 0, 40.4f); var b = V(13.08f, 1f, 44.1f); Beam("ply", (a + b) / 2 + V(0, -0.045f, 0), V(1.85f, 0.07f, (b - a).magnitude), Quaternion.LookRotation(b - a)); foreach (var z in new[] { 41.9f, 43.2f }) Beam("wood", V(13.08f, (z - 40.4f) / 3.7f / 2 - 0.05f, z), V(1.7f, (z - 40.4f) / 3.7f - 0.06f, 0.08f)); Slope(a, b, 1.85f);
            Handrail(V(13.97f, 1, 44.1f), V(13.97f, 1, 47f)); Handrail(V(12.2f, 1, 46.97f), V(13.97f, 1, 46.97f)); Handrail(V(13.97f, 0, 40.5f), V(13.97f, 1, 44.1f));
            // The stairs into the cellar.
            Shaft("floor worn", 12.15f, 13.85f, 32.6f, 37.8f, -0.3f, 0f, V(17, 1, 40)); Handrail(V(13.95f, 0, 32.6f), V(13.95f, 0, 37.86f)); Handrail(V(12.2f, 0, 37.9f), V(13.95f, 0, 37.9f));
        }

        /// <summary>Everything below the floor.</summary>
        static void Under()
        {
            Stairs(V(13, -3, 37.6f), V(13, 0, 32.6f), 1.66f, false); Tube("yellow", new[] { V(12.22f, -2.05f, 37.6f), V(12.22f, 0.95f, 32.6f) }, 0.02f, 7); foreach (var k in new[] { 0.1f, 0.5f, 0.9f }) { var p = Vector3.Lerp(V(12.22f, -2.05f, 37.6f), V(12.22f, 0.95f, 32.6f), k); Tube("iron", new[] { p, p + V(-0.12f, -0.03f, 0) }, 0.012f, 5, 0); }
            foreach (var x in new[] { -4.6f, 4.6f, 8.6f }) foreach (var z in new[] { 41.4f, 45.6f }) { Girder("girder", V(x, -3, z), V(x, -0.42f, z), 0.2f, 0.2f); Beam("iron", V(x, -2.97f, z), V(0.36f, 0.06f, 0.36f)); Solid("Column", V(x, -1.7f, z), V(0.24f, 2.6f, 0.24f)); }
            foreach (var z in new[] { 41.4f, 45.6f }) { Girder("girder", V(-8, -0.42f, z), V(-1.32f, -0.42f, z), 0.24f, 0.18f); Girder("girder", V(1.32f, -0.42f, z), V(12, -0.42f, z), 0.24f, 0.18f); } foreach (var z in new[] { 44.72f, 47.28f }) Girder("girder", V(-1.5f, -0.4f, z), V(1.5f, -0.4f, z), 0.2f, 0.12f);
            // What the lift runs in.
            foreach (var x in new[] { -1.28f, 1.28f }) foreach (var z in new[] { 44.72f, 47.28f }) { Beam("iron", V(x, -1.65f, z), V(0.09f, 2.7f, 0.09f)); Solid("Guide", V(x, -1.65f, z), V(0.12f, 2.7f, 0.12f)); } Beam("hazard red", V(0, -2.994f, 46), V(2.4f, 0.012f, 2.4f), null, 0);
        }

        /// <summary>The pipe from Merry's mouth to the cellar, seen from inside, and what closes it off at both ends.</summary>
        static void Throat()
        {
            Shaft("black", -0.9f, 0.9f, 3.6f, 6.1f, -0.3f, 0f, V(0, 0.5f, 3));
            // Behind his lips the mouth is wide, the pipe is round. One soft skin goes from one to the other, so no edge is left to see. Upper line, lower line, half as wide.
            const float joint = 2.5f; Vector3 End(int s) { var p = Slide.At(joint, out _); var d = (Slide.At(joint + 0.25f, out _) - Slide.At(joint - 0.25f, out _)).normalized; return p + Vector3.up * (Slide.Radius - 0.06f) + Vector3.Cross(d, Vector3.right) * (s * Slide.Radius); }
            var line = new (Vector3 t, Vector3 b, float w)[] { (V(0, 1.884f, 3.235f), V(0, 0.616f, 3.235f), 0.846f), (V(0, 1.985f, 3.5f), V(0, 0.522f, 3.42f), 0.97f), (V(0, 1.965f, 3.78f), V(0, 0.525f, 3.58f), 0.95f), (V(0, 1.9f, 4.08f), V(0, 0.515f, 3.72f), 0.93f), (V(0, 1.77f, 4.38f), V(0, 0.45f, 3.84f), 0.905f), (V(0, 1.57f, 4.66f), V(0, 0.3f, 3.93f), 0.885f), (V(0, 1.32f, 4.9f), V(0, 0.08f, 3.985f), 0.87f), (V(0, 1.05f, 5.1f), V(0, -0.16f, 4.02f), 0.862f), (V(0, 0.7f, 5.32f), V(0, -0.38f, 4.06f), 0.86f), (End(1), End(-1), Slide.Radius) };
            if (line[9].t.y < line[9].b.y) line[9] = (line[9].b, line[9].t, line[9].w);
            (Vector3 t, Vector3 b, float w) Ring_(float u) { int i = Mathf.Clamp((int)u, 0, 8); float f = u - i; var a = line[Mathf.Max(i - 1, 0)]; var b = line[i]; var c = line[i + 1]; var d = line[Mathf.Min(i + 2, 9)]; Vector3 C(Vector3 w, Vector3 x, Vector3 y, Vector3 z) => 0.5f * (2 * x + (y - w) * f + (2 * w - 5 * x + 4 * y - z) * f * f + (3 * x - w - 3 * y + z) * f * f * f); return (C(a.t, b.t, c.t, d.t), C(a.b, b.b, c.b, d.b), Mathf.Lerp(b.w, c.w, f)); }
            Vector3 On(float u, float a, float puff = 0) { var r = Ring_(u); float k = 1 + puff * Mathf.Sin(Mathf.Clamp01(u / 9) * Mathf.PI) * Mathf.Cos(a * 12); return (r.t + r.b) / 2 + Vector3.right * (r.w * k * Mathf.Cos(a)) + (r.b - r.t) / 2 * (k * Mathf.Sin(a)); }
            const int rows = 24, around = 72; var skin = new Vector3[rows + 1, around + 1]; for (int i = 0; i <= rows; i++) for (int k = 0; k <= around; k++) skin[i, k] = On(9f * i / rows, (k % around) * Mathf.PI * 2 / around, 0.011f); var near = V(0, 0.5f, 3); Net("gum", skin, V(0, 0.9f, 4.4f), near); Tube("gum", Enumerable.Range(0, 49).Select(k => On(0, (k % 48) * Mathf.PI / 24)).ToList(), 0.02f, 8, 0); Tube("iron", Enumerable.Range(0, 37).Select(k => Vector3.Lerp(On(9, (k % 36) * Mathf.PI / 18), (End(1) + End(-1)) / 2, 0.015f)).ToList(), 0.026f, 8, 0);
            // His tongue. It lies on the lower side and hangs down into the throat.
            const int cells = 18; var tongue = new Vector3[25, cells + 1]; for (int i = 0; i <= 24; i++) { float u = 0.02f + 7f * i / 24, tip = Mathf.Min(1, u / 1.3f), root = Mathf.InverseLerp(7.2f, 4.6f, u), half = 0.47f * Mathf.Sqrt(1 - (1 - tip) * (1 - tip)) * Mathf.Lerp(0.55f, 1, root), thick = 0.125f * Mathf.Sqrt(Mathf.Min(1, u / 0.5f)) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(7.1f, 5f, u)); var r = Ring_(u); var up = (r.t - r.b).normalized; for (int k = 0; k <= cells; k++) { float t = k * 2f / cells - 1; tongue[i, k] = On(u, Mathf.Acos(Mathf.Clamp(t * half / r.w, -1, 1))) + up * (thick * Mathf.Sqrt(Mathf.Max(0, 1 - t * t)) - 0.035f * tip * Mathf.Exp(-t * t / 0.016f) * thick / 0.125f + 0.004f); } } Net("tongue", tongue, V(0, 1.4f, 3.6f), near);
            var ring = new List<Vector3>(); float end = 0; while (Slide.At(end, out _).z < Slide.Mouth - 0.5f) end += 0.05f; for (float d = joint; d < end; d += 0.25f) ring.Add(Slide.At(d, out _) + Vector3.up * (Slide.Radius - 0.06f)); ring.Add(V(0, -2.04f, 37.95f)); ring.Add(V(0, -2.04f, 38.24f)); Gut("redpaint", ring, Slide.Radius, 32); // the last two rings fill the round hole in the wall, or there is a gap above the pipe
            // The other end: a round mouth in the wall of the cellar.
            var m = V(0, -2.02f, 38.17f); Holed("redpaint", m, Vector3.forward, 1.28f, m + V(0, -0.02f, 0), Slide.Radius - 0.01f); var lip = new List<Vector3>(); for (int i = 0; i <= 28; i++) { float a = i * Mathf.PI * 2 / 28; lip.Add(m + V(Mathf.Cos(a) * (Slide.Radius + 0.05f), Mathf.Sin(a) * (Slide.Radius + 0.05f), 0.03f)); } Tube("cloth red", lip, 0.1f, 9, 0);
            Solid("Rail", V(0, -2f, 38.1f), V(1.8f, 1.9f, 0.1f)).gameObject.layer = 2;
        }
        /// <summary>A pipe seen from inside, with ribs.</summary>
        static void Gut(string look, IList<Vector3> path, float radius, int sides)
        { using var track_ = Track("gut");
            Vector3 side = Vector3.right; float L = 0; Vector3[] last = null, lastN = null; float lastL = 0;
            for (int i = 0; i < path.Count; i++)
            {
                var d = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized; side = (side - d * Vector3.Dot(side, d)).normalized; var up = Vector3.Cross(side, d); if (i > 0) L += (path[i] - path[i - 1]).magnitude; float r = radius * (i >= path.Count - 3 ? 1f : 0.978f + 0.022f * Mathf.Cos(i * Mathf.PI / 2));
                var p = new Vector3[sides + 1]; var n = new Vector3[sides + 1]; for (int k = 0; k <= sides; k++) { float a = k * Mathf.PI * 2 / sides; var o = side * Mathf.Cos(a) + up * Mathf.Sin(a); p[k] = path[i] + o * r; n[k] = -o; }
                if (last != null) Skin(look, last, lastN, p, n, lastL, L, d, path[i]); last = p; lastN = n; lastL = L;
            }
        }

        static void Film() { }
    }
}
