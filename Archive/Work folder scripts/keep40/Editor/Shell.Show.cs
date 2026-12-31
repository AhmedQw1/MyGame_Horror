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
            var d = b - a; int n = Mathf.Max(2, Mathf.RoundToInt(d.magnitude / fold)); var side = Vector3.Cross(Vector3.up, d.normalized) * deep; var up = Vector3.up * (top - bottom); float y = (top + bottom) / 2;
            for (int i = 0; i < n; i++) { var p0 = Vector3.Lerp(a, b, i / (float)n) + side * (i % 2 == 0 ? 1 : -1); var p1 = Vector3.Lerp(a, b, (i + 1) / (float)n) + side * (i % 2 == 0 ? -1 : 1); var c = (p0 + p1) / 2; c.y = y; p0.y = p1.y = 0; Face(Mat(look), c, p1 - p0, up, room ?? c, 2); Face(Mat(look), c, p0 - p1, up, room ?? c, 0); }
        }

        static void Theater()
        {
            const float top = 8f, up = 4f;
            foreach (var x in new[] { -9.8f, 9.8f }) foreach (var z in new[] { 33.6f, 37.2f }) { Tube("wood", new[] { V(x, 0, z), V(x, top, z) }, 0.15f, 14, 0); Lathe("brass", V(x, 0, z), Vector3.up, Line(0, 0.23f, 0.1f, 0.23f, 0.16f, 0.16f), 18); Lathe("brass", V(x, top, z), Vector3.down, Line(0, 0.26f, 0.12f, 0.24f, 0.3f, 0.155f), 18); Solid("Column", V(x, 2, z), V(0.3f, 4, 0.3f)); }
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
            Shaft("black", -0.9f, 0.9f, 3.9f, 6.1f, -0.3f, 0f, V(0, 0.5f, 3));
            var ring = new List<Vector3>(); float end = 0; while (Slide.At(end, out _).z < Slide.Mouth + 0.12f) end += 0.05f; for (float d = 0.55f; d < end; d += 0.5f) ring.Add(Slide.At(d, out _) + Vector3.up * (Slide.Radius - 0.06f)); ring.Add(Slide.At(end, out _) + Vector3.up * (Slide.Radius - 0.06f)); Gut("redpaint", ring, Slide.Radius, 18);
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
                var d = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized; side = (side - d * Vector3.Dot(side, d)).normalized; var up = Vector3.Cross(side, d); if (i > 0) L += (path[i] - path[i - 1]).magnitude; float r = radius * (i % 2 == 0 ? 1f : 0.955f);
                var p = new Vector3[sides + 1]; var n = new Vector3[sides + 1]; for (int k = 0; k <= sides; k++) { float a = k * Mathf.PI * 2 / sides; var o = side * Mathf.Cos(a) + up * Mathf.Sin(a); p[k] = path[i] + o * r; n[k] = -o; }
                if (last != null) Skin(look, last, lastN, p, n, lastL, L, d, path[i]); last = p; lastN = n; lastL = L;
            }
        }

        static void Film() { }
    }
}
