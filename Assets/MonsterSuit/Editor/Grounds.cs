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
    /// <summary>The grounds behind the factory: the scrapyard of heads in the west, the graveyard of parade floats in the east, the lane between them, and what closes them off.</summary>
    public static partial class Outside
    {
        /// <summary>What people bump into out here. It stays when the outside is not drawn.</summary>
        static Transform solids;
        static BoxCollider Block(string name, Vector3 at, Vector3 size, Quaternion? turn = null) { var was = level; level = solids; var c = Solid(name, at, size, turn); level = was; return c; }
        /// <summary>A model on the ground out here, with something to bump into.</summary>
        static Bounds Set(string n, float x, float z, float yaw = 0, float y = 0, float size = 1, bool solid = true) { if (y == 0) y = On(x, z); var b = Put(n, V(x, y, z), yaw, size); if (solid) Block(n, b.center, b.size * 0.86f); return b; }
        /// <summary>The ground there, a hair deeper so nothing hovers.</summary>
        static float On(float x, float z) => z < -36 ? 0 : Level(x, z, z < Bank) - 0.004f;
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

        // ---------- the land ----------

        const float Bank = 2.5f, Lane = 55f;
        static float Ravine(float x, float z) => 9.5f * (1 - S(2.2f, 7.2f, Mathf.Abs(x + 59 - 2.2f * Mathf.Sin(z * 0.11f + 1)))) * (1 - S(58, 64, z)) * S(-35, -24, z);
        static float River(float x, float z) => 2.8f * (1 - S(3.9f, 8.3f, Mathf.Abs(x - Stream(z)) + 0.9f * (Mathf.PerlinNoise(x * 0.3f + 20, z * 0.24f + 5) - 0.5f))) * (1 - S(58, 64, z)) * S(-35, -25, z);
        /// <summary>The middle of the river.</summary>
        static float Stream(float z) => 66 + 1.6f * Mathf.Sin(z * 0.09f);
        /// <summary>How high the ground is. South of the bank it is a step higher, so whoever comes over the hidden path cannot go back.</summary>
        static float Level(float x, float z, bool south)
        {
            float wild = Wild(x, z, south), y = -0.018f - 0.014f * Mathf.PerlinNoise(x * 0.31f + 60, z * 0.31f + 60) + wild * 0.5f * (Mathf.PerlinNoise(x * 0.16f + 9, z * 0.16f + 70) - 0.45f); y -= Ravine(x, z) + River(x, z); y += 4.4f * (1 - S(3.2f, 8.5f, Mathf.Abs(z - 69)));
            if (south && x < -21.9f) y += 1.72f * S(-34, -15, z) * S(-51, -46, x); return y;
        }
        /// <summary>1 in the forest, 0 where trucks drove.</summary>
        static float Wild(float x, float z, bool south) { float w = Mathf.Max(Mathf.Max(1 - S(-53, -48, x), S(55, 59, x)), S(59, 63, z)); if (south) w = Mathf.Max(w, x < 0 ? 1 - S(-35, -31, z) : S(26, 29, x) * S(0, 6, Bank - z)); if (south && x < 0) w = Mathf.Min(1, Mathf.Max(w, S(-34, -30, z))) * S(0.7f, 2.2f, Mathf.Abs(x - Trail(z))); return w; }
        /// <summary>The hidden path: from the hole in the wall to the hole in the fence.</summary>
        static float Trail(float z) => -30.2f - 1.4f * Mathf.Sin((z + 36) * 0.17f);

        /// <summary>Where the road's own ground ends. The ground of the factory goes on a little below it, so no line stays open between the two.</summary>
        const float South = -36f;
        /// <summary>The ground behind the factory in one fine piece.</summary>
        static void Earth()
        {
            string path = Root + "/Prefabs/Grounds.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Grounds" }, path); var xs = Enumerable.Range(0, 90).Select(i => -88f + i * 2).ToList(); var zs = Enumerable.Range(0, 61).Select(i => -36f + i * 2).Concat(new[] { South - 0.9f, -21f, Bank, 27f, 29f, 49f, Lane }).OrderBy(z => z).ToList(); var m = Skin();
            var under = new[] { new Rect(-24, -36, 30, 15), new Rect(-22, -21, 48, 48), new Rect(-12, 27, 38, 2), new Rect(-12, 29, 34, 20) }; bool Under(float a, float b, float c, float e) => under.Any(r => a >= r.xMin - 0.01f && b <= r.xMax + 0.01f && c >= r.yMin - 0.01f && e <= r.yMax + 0.01f);
            for (int part = 0; part < 5; part++)
            {
                var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var tri = new List<int>();
                for (int i = part * 20; i < Mathf.Min(part * 20 + 20, xs.Count - 1); i++) for (int k = 0; k + 1 < zs.Count; k++)
                {
                    if (Under(xs[i], xs[i + 1], zs[k], zs[k + 1])) continue; float mid = (zs[k] + zs[k + 1]) / 2; bool south = mid < Bank; float way = mid < Lane ? -1 : 1; int q = v.Count;
                    foreach (var (x, z) in new[] { (xs[i], zs[k]), (xs[i], zs[k + 1]), (xs[i + 1], zs[k]), (xs[i + 1], zs[k + 1]) })
                    {
                        v.Add(V(x, Level(x, z, south) - (z < South - 0.1f ? 0.16f : 0), z)); var dx = V(0.6f, Level(x + 0.3f, z, south) - Level(x - 0.3f, z, south), 0); var dz = V(0, Level(x, z + 0.3f, south) - Level(x, z - 0.3f, south), 0.6f); n.Add(Vector3.Cross(dz, dx).normalized); var r = dx.normalized; t.Add(new Vector4(r.x, r.y, r.z, -1));
                        // How far from the old lane, and whether trucks or trees own the ground: the road's own surface reads both.
                        float off = 24 * Mathf.Clamp01(Ravine(x, z) + River(x, z)) + 24 * S(6, 12, Mathf.Abs(z - Lane)); uv.Add(new Vector2(way * (Mathf.Abs(z - Lane) + off), Mathf.Lerp(900 + x * 0.5f, 640, Wild(x, z, south))));
                    }
                    tri.AddRange(new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 });
                }
                // The two halves meet at the bank. Where one lies higher, a step of earth joins them.
                for (int i = part * 20; i < Mathf.Min(part * 20 + 20, xs.Count - 1); i++)
                {
                    float x0 = xs[i], x1 = xs[i + 1]; if (x0 >= -22.1f && x1 <= 26.1f) continue; float a0 = Level(x0, Bank, true), b0 = Level(x0, Bank, false), a1 = Level(x1, Bank, true), b1 = Level(x1, Bank, false); if (Mathf.Abs(a0 - b0) + Mathf.Abs(a1 - b1) < 0.002f) continue;
                    foreach (int s in new[] { -1, 1 }) { int q = v.Count; foreach (var (x, y) in new[] { (x0, Mathf.Min(a0, b0) - 0.02f), (x0, Mathf.Max(a0, b0)), (x1, Mathf.Min(a1, b1) - 0.02f), (x1, Mathf.Max(a1, b1)) }) { v.Add(V(x, y, Bank)); n.Add(V(0, 0.5f, s).normalized); t.Add(new Vector4(1, 0, 0, -1)); uv.Add(new Vector2(-(Lane - Bank) - 24 - y, 640 + x * 0.5f)); } tri.AddRange(s < 0 ? new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 } : new[] { q, q + 2, q + 1, q + 2, q + 3, q + 1 }); }
                }
                var mesh = new Mesh { name = "Grounds " + part }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path);
                var g = Body(mesh.name, world.Find("Ground") ?? world).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh; var draw = g.AddComponent<MeshRenderer>(); draw.sharedMaterial = m; draw.shadowCastingMode = ShadowCastingMode.Off; Body("Floor of the grounds", solids).gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            }
        }

        /// <summary>What the ground behind the factory is made of, the way its surface paints it: the old lane, gravel where trucks drove, the forest.</summary>
        internal static Floor.Kind Soil(float x, float z) => Mathf.Abs(z - Lane) < 3.2f && x > -49 && x < 56 ? Floor.Kind.Stone : Wild(x, z, z < Bank) > 0.5f ? Floor.Kind.Dirt : Floor.Kind.Gravel;

        // ---------- the back of the factory ----------

        /// <summary>One outer wall with its doors. Line is where the room ends, way is the side it looks to.</summary>
        static int outers; static readonly List<(string look, bool alongX, float face, int way, float a, float b, float y0, float y1)> walls = new List<(string, bool, float, int, float, float, float, float)>();
        /// <summary>
        /// The outer walls are single sheets, a quarter of a meter in front of the rooms. Where one ended before it met the next there was a slit at the
        /// corner, and through it you saw past the whole house. Here every end is led up to its neighbor, and an end without a neighbor gets a thickness.
        /// </summary>
        static void Corners()
        { using var track_ = Track("house back");
            int led = 0, thick = 0, inside = 0; foreach (var w in walls) foreach (float end in new[] { w.a, w.b })
            {
                float away = end == w.a ? -1 : 1; Vector3 P(float u, float y, float off) => w.alongX ? V(u, y, w.face + off) : V(w.face + off, y, u); var open = new List<(float lo, float hi)> { (w.y0, w.y1) };
                foreach (var n in walls)
                {
                    // The neighbor stands across this wall, and this wall's plane goes through it or close past its end.
                    if (n.alongX == w.alongX) continue; float gap = (n.face - end) * away, past = Mathf.Max(n.a - w.face, w.face - n.b); if (gap < -0.35f || gap > 0.75f || past > 0.75f) continue; float lo = Mathf.Max(w.y0, n.y0), hi = Mathf.Min(w.y1, n.y1); if (hi - lo < 0.05f) continue;
                    if (gap > 0.004f) { float c = end + away * gap / 2; Face(Mat(w.look), P(c, (lo + hi) / 2, 0), (w.alongX ? Vector3.right * -w.way : Vector3.forward * w.way) * gap, Vector3.up * (hi - lo), P(c, (lo + hi) / 2, w.way * 2f), 2); led++; Debug.Log("[MonsterSuit] corner: " + w.look + " led on by " + gap.ToString("0.00") + " at " + P(end, lo, 0).ToString("0.0") + " from " + lo + " to " + hi); }
                    for (int i = open.Count - 1; i >= 0; i--) { var o = open[i]; if (hi <= o.lo || lo >= o.hi) continue; open.RemoveAt(i); if (lo > o.lo) open.Add((o.lo, lo)); if (hi < o.hi) open.Add((hi, o.hi)); }
                }
                foreach (var (lo, hi) in open) if (hi - lo > 0.2f)
                {
                    // Where a room begins behind this wall the piece ends inside the wall. Otherwise a strip of bricks stood in the corner of the room.
                    bool room = Map.rooms.Any(r => !r.open && lo < r.y + r.h - 0.02f && hi > r.y + 0.02f && new[] { -0.15f, 0.15f }.Any(k => new[] { 0.35f, 0.6f }.Any(q => { var p = P(end + k, lo, -w.way * q); return p.x > r.x0 && p.x < r.x1 && p.z > r.z0 && p.z < r.z1; }))); float deep = room ? 0.3f : 0.6f; if (room) inside++;
                    Face(Mat(w.look), P(end - away * 0.004f, (lo + hi) / 2, -w.way * deep / 2), Vector3.Cross((w.alongX ? Vector3.right : Vector3.forward) * away, Vector3.up) * deep, Vector3.up * (hi - lo), P(end + away * 2, (lo + hi) / 2, 0), 2); thick++; }
            }
            Debug.Log("[MonsterSuit] corners of the house: " + led + " led on, " + thick + " open ends closed, " + inside + " of them short because of a room");
        }
        static void Outer(string look, bool alongX, float line, int way, float a, float b, float y0, float y1, bool dressed, params (float at, float w, float y, float h)[] holes)
        { using var track_ = Track("house back");
            float own = 0.045f + 0.011f * (outers++ % 5); float face = line + way * 0.25f; Vector3 P(float u, float y, float off = 0) => alongX ? V(u, y, face + way * off) : V(face + way * off, y, u); Vector3 Size(float along, float up, float deep) => alongX ? V(along, up, deep) : V(deep, up, along); var right = alongX ? Vector3.right * -way : Vector3.forward * way; var room = P((a + b) / 2, (y0 + y1) / 2, 2); walls.Add((look, alongX, face, way, a, b, y0, y1));
            var cuts = new List<float> { a, b }; foreach (var g in holes) { cuts.Add(g.at - g.w / 2); cuts.Add(g.at + g.w / 2); } cuts.Sort();
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float c = (cuts[i] + cuts[i + 1]) / 2, w = cuts[i + 1] - cuts[i], y = y0; if (w < 0.01f) continue; /* The rooms are only solid up to the middle of their walls. Whoever pressed against such a wall from outside had their eyes in it and saw through. */ void Bit(float v0, float v1) { if (v1 - v0 > 0.3f && w > 0.05f) Block("Wall", P(c, (v0 + v1) / 2, -0.005f), Size(w, v1 - v0, 0.25f)); if (v1 - v0 > 0.01f) Face(Mat(look), P(c, (v0 + v1) / 2), right * w, Vector3.up * (v1 - v0), room, 2); }
                foreach (var g in holes.Where(g => Mathf.Abs(g.at - c) < g.w / 2)) { Bit(y, g.y); y = g.y + g.h; } Bit(y, y1);
                // Rooms nobody can see are not drawn, and then the moon shone below the wall: a bright line along its foot and up its corners. This piece only throws a shadow.
                if (!holes.Any(g => Mathf.Abs(g.at - c) < g.w / 2)) { float foot = y0 < 1.2f ? y0 - 0.4f : y0, head = y1 - 0.06f; Beam(look, P(c, (foot + head) / 2, -0.2f), Size(w, head - foot, 0.05f), null, 3, room); }
            }
            foreach (var g in holes) { foreach (var s in new[] { -1, 1 }) Beam("wall slab", P(g.at + s * (g.w / 2 + 0.08f), g.y + g.h / 2, -0.02f), Size(0.24f, g.h + 0.02f, 0.2f), null, 1, room); Beam("wall slab", P(g.at, g.y + g.h + 0.11f, -0.01f), Size(g.w + 0.5f, 0.24f, 0.24f), null, 1, room); }
            Beam("wall slab", P((a + b) / 2, y1 - 0.04f, 0.04f), Size(b - a + 0.2f, 0.2f, 0.3f), null, 1, room); if (!dressed) return; var rnd = new System.Random((int)(line * 7 + a * 3 + 1000)); int n = Mathf.Max(1, Mathf.RoundToInt((b - a) / 4.4f)); float bay = (b - a) / n;
            for (int i = 0; i <= n; i++) { float u = a + i * bay; if (!holes.Any(g => Mathf.Abs(g.at - u) < g.w / 2 + 0.5f)) Beam(look, P(u, (y0 + y1) / 2, own), Size(0.42f + own, y1 - y0, 0.2f), null, 1, room); }
            for (int i = 0; i < n; i++) { float u = a + (i + 0.5f) * bay; float low = Mathf.Max(y0 + 1.5f, 1.7f), high = Mathf.Min(y1 - 0.8f, low + 2.1f); if (high - low < 0.8f) continue; if (!holes.Any(g => Mathf.Abs(g.at - u) < g.w / 2 + bay * 0.42f)) Window(P(u, (low + high) / 2, 0.01f), alongX ? Vector3.forward * way : Vector3.right * way, bay * 0.56f, high - low, rnd.NextDouble() < 0.5 ? 2 : rnd.NextDouble() < 0.5 ? 1 : 0, room, rnd); if (y1 - high > 3.4f) Window(P(u, high + 2.2f, 0.01f), alongX ? Vector3.forward * way : Vector3.right * way, bay * 0.56f, 1.7f, 1, room, rnd); }
        }

        static void Back()
        {
            const string red = "wall works brick", old = "wall old brick"; const float up = 7.9f, tall = 9.8f; outers = 0;
            // West, from the street to the stage.
            Outer(red, false, -24, -1, -36.3f, -20.8f, 0, 4.2f, false); Outer(red, false, 6, 1, -36.3f, -20.8f, 0, 4.2f, false); // The yard wall as the path in the forest and the windows of the boiler house see it.
            Outer(red, false, -24.4f, -1, -21.42f, -11.4f, 1, 10.4f, true); Outer(red, true, -11.4f, 1, -24.65f, -22.2f, 0, 10.4f, false); Outer(red, true, -11.4f, 1, -22.2f, 13.5f, 7.6f, 10.4f, false);
            Outer(old, false, -22, -1, -11.4f, 9.2f, 0, up, true); Outer(old, true, 9, 1, -22.2f, -15.2f, 4.2f, up, false); Outer(old, true, 9, 1, -15.2f, -11.9f, 7.3f, up, false); Outer(old, true, 9, 1, -11.9f, 12, 5f, up, false);
            Outer(old, false, -22, -1, 9.2f, 27.2f, 0, 4.2f, true, (16.5f, 1.3f, 0, 2.25f)); Outer(old, true, 27, 1, -22.25f, -12.1f, 0, 3.9f, false);
            Outer("wall corrugated", false, -15, -1, 9.2f, 32.2f, 3.8f, 7.3f, false); Outer("wall corrugated", false, -12, 1, 9.2f, 23, 4.7f, 7.3f, false); Outer("wall corrugated", true, 32, 1, -15.25f, -12.1f, 3.8f, 7.3f, false); Face(Mat("board"), V(-13.7f, 3.86f, 29.7f), V(3.2f, 0, 0), V(0, 0, -5.2f), V(-13.7f, 2, 29.7f)); foreach (var x in new[] { -15f, -12.6f }) foreach (var z in new[] { 29.4f, 32f }) { Girder("girder", V(x, -0.1f, z), V(x, 3.86f, z), 0.2f, 0.18f); Block("Post", V(x, 1.9f, z), V(0.24f, 4, 0.24f)); } foreach (var z in new[] { 29.4f, 32f }) Girder("girder", V(-15.2f, 3.74f, z), V(-12.2f, 3.74f, z), 0.24f, 0.16f);
            Outer(red, false, -12, -1, 32.2f, 49.25f, 0, tall, true, (35, 1.3f, 0, 2.25f)); Outer(red, false, -12, -1, 27.2f, 32.2f, 0, 3.86f, false); Outer(red, false, -12, -1, 27.2f, 32.2f, 7.3f, tall, false); Outer(red, true, 29, -1, -12, 12, 7.4f, tall, false);
            // North and east.
            Outer(red, true, 49, 1, -12.25f, 12.2f, 0, tall, true); Outer(red, false, 12, 1, 29, 49.2f, 6.5f, tall, false); Outer("wall corrugated", true, 49, 1, 12.2f, 22.25f, 0, 6.6f, true); Outer("wall corrugated", false, 22, 1, 29.24f, 49.25f, 0, 6.6f, true, (45.5f, 1.3f, 0, 2.25f));
            Outer(old, true, 29, 1, 22, 26.25f, 0, 6.1f, false); Outer(old, false, 26, 1, 13, 29.25f, 0, 6.1f, true, (17.5f, 1.3f, 0, 2.25f)); Outer(old, false, 26, 1, -3, 13, 0, 6.6f, true); Outer(old, false, 27.8f, 1, -17.2f, -3, 0, 9.5f, true); Outer(old, true, -3, 1, 26, 28.05f, 0, 9.5f, false); Outer(old, true, -3, 1, 13, 26, 6.4f, 9.5f, false);
            foreach (var (at, size) in new[] { (V(-22.25f, 2, 6), V(0.3f, 5, 6)), (V(-23.3f, 2, -4), V(2.4f, 7, 14)), (V(26.27f, 2, -2), V(0.4f, 5, 30)), (V(27.1f, 2, -10), V(2f, 5, 14.6f)) }) Block("Wall", at, size);
            foreach (var (x, z, h) in new[] { (-22.42f, 11.2f, 4f), (-22.42f, 24.6f, 4f), (-12.42f, 47.6f, 9.4f), (22.42f, 31f, 6.3f), (26.42f, 27.6f, 5.9f) }) { Tube("rust", new[] { V(x, 0, z), V(x, h, z) }, 0.07f, 8, 0); for (float y = 0.8f; y < h; y += 2.2f) Beam("rust", V(x, y, z), V(0.2f, 0.06f, 0.2f), null, 0); }
            foreach (var (room, x, z, yaw) in new[] { ("Laundry", -22.262f, 14.75f, 270f), ("Theater", -12.262f, 33.3f, 270f), ("Backstage", 22.262f, 43.4f, 90f), ("Heads", 26.262f, 19f, 90f) }) { var q = Quaternion.Euler(0, yaw, 0); var c = V(x, 1.9f, z); Beam("iron", c + q * V(0, 0, 0.012f), V(1.1f, 0.4f, 0.03f), q, 0); Face(Mat("Room_" + room), c + q * V(0, 0, 0.032f), q * V(-1.04f, 0, 0), V(0, 0.347f, 0), c, 0, true); }
        }

        // ---------- what closes the grounds off ----------

        static void Bounds_()
        {
            // The bank in the south with the fence on top. Somebody cut a hole in it.
            Beam("wall concrete", V(-34.6f, 0.735f, Bank), V(25, 2.03f, 0.42f)); Block("Wall", V(-34.6f, 0.72f, Bank), V(25, 2.0f, 0.42f)); Lift_(() => { Fence(V(-47, 1.72f, Bank), V(-32.2f, 1.72f, Bank)); Fence(V(-29.9f, 1.72f, Bank), V(-22.4f, 1.72f, Bank)); }); Block("Fence", V(-39.6f, 3.2f, Bank), V(14.8f, 3, 0.3f)); Block("Fence", V(-26.1f, 3.2f, Bank), V(7.6f, 3, 0.3f));
            Fence(V(-47, 0, Bank), V(-47, 0, 51)); Block("Fence", V(-47, 1.5f, 27), V(0.3f, 4, 49)); Fence(V(-47, 0, 59.4f), V(54, 0, 59.4f)); Block("Fence", V(3.5f, 1.5f, 59.4f), V(102, 4, 0.3f)); Fence(V(54, 0, 51), V(54, 0, Bank)); Block("Fence", V(54, 1.5f, 27), V(0.3f, 4, 49)); Fence(V(54, 0, Bank), V(26.6f, 0, Bank)); Block("Fence", V(40, 1.5f, Bank), V(28, 4, 0.3f));
            // Between the end of a fence and the barrier across the lane was a gap a person could walk through, out of the map.
            foreach (var (x0, x1) in new[] { (-47f, -48.5f), (54f, 55.4f) }) foreach (var z in new[] { 51f, 59.4f }) { Fence(V(x0, 0, z), V(x1, 0, z)); Block("Fence", V((x0 + x1) / 2, 1.5f, z), V(2.1f, 4, 0.3f)); }
            // The lane ends at both sides: in the west the bridge is gone, in the east it is under water.
            foreach (var (x, way) in new[] { (-48.5f, -1), (55.4f, 1) }) { foreach (var z in new[] { 52.6f, 55f, 57.4f }) Put("concrete_road_barrier", V(x, On(x, z), z), 90 + z * 7 % 9); Block("Barrier", V(x, 1.5f, 55), V(0.7f, 4, 8.6f)); foreach (var z in new[] { 51.4f, 58.6f }) { Girder("rust", V(x + way * 1.2f, -0.6f, z), V(x + way * 5.6f, 0.1f, z + way * 0.3f), 0.5f, 0.2f); } for (int i = 0; i < 6; i++) Beam("board", V(x + way * (1.6f + i * 0.62f), 0.03f - i * 0.02f, 55 + (i % 3 - 1) * 0.3f), V(0.5f, 0.07f, 7.4f - i * 0.3f), Quaternion.Euler(0, i * 3 - 7, 0)); foreach (var z in new[] { 52.8f, 57.2f }) Beam("rust", V(x + way * 3.2f, -0.1f, z), V(4.6f, 0.16f, 0.14f)); }
            // Water in the east, stones and fog in the west.
            Face(Mat("river"), V(66, -1.55f, 14), V(22, 0, 0), V(0, 0, 100), V(66, 0, 14), 0);
            // The railway on its bank, with a train that has not moved for years.
            for (float x = -88; x < 88; x += 8) foreach (var s in new[] { -0.72f, 0.72f }) Beam("rail", V(x + 4, 4.55f, 69 + s), V(8, 0.14f, 0.07f), null, 0); for (float x = -87; x < 88; x += 1.1f) Beam("board", V(x, 4.42f, 69), V(0.26f, 0.14f, 2.5f), null, 0);
            int k = 0; for (float x = -30; x < 34; x += 7.4f, k++) { if (k == 5) continue; if (k % 3 != 2) Container(V(x, 5.5f, 69), 90, new[] { "band red", "band green", "rust", "band blue" }[k % 4], true); Beam("iron", V(x, 5.36f, 69), V(6.9f, 0.26f, 2.4f)); foreach (var a in new[] { -2.3f, -1.4f, 1.4f, 2.3f }) foreach (var s in new[] { -0.74f, 0.74f }) Lathe("iron", V(x + a, 5.03f, 69 + s), Vector3.forward, Line(-0.05f, 0, -0.05f, 0.42f, 0.05f, 0.42f, 0.05f, 0), 14, 0); }
            // The way from the street: a yard full of rubbish, a hole in the wall and a trodden path.
            Block("Wall", V(-31.8f, 1.5f, -48.1f), V(24, 4, 0.4f)); Block("Wall", V(-43.4f, 1.5f, -42), V(0.6f, 4, 13)); Block("Wall", V(-37.4f, 1.6f, -36.15f), V(12.4f, 3.4f, 0.4f)); Block("Wall", V(-25.8f, 1.6f, -36.15f), V(4.8f, 3.4f, 0.4f)); Container(V(-41.4f, 0, -43.4f), 4, "band blue"); Container(V(-39.2f, 0, -38.2f), 96, "rust"); Block("Container", V(-41.4f, 1.3f, -43.4f), V(2.5f, 2.6f, 6)); Block("Container", V(-39.2f, 1.3f, -38.2f), V(6.1f, 2.6f, 2.6f)); Set("trashbag", -22.4f, -46.8f, 20); Set("metal_trash_can", -24.6f, -47.2f, 180); Set("old_tyre", -26.6f, -37f, 60); Set("wooden_crate_02", -33.4f, -46.9f, 80);
            { var was = level; Bricks(V(-30.9f, 0, -36.8f), 0.9f, 0.34f, 78, 5); level = solids; Mound("Bricks", V(-30.9f, 0, -36.8f), 0.94f); level = was; Bricks(V(-28.4f, 0, -35.5f), 0.8f, 0.4f, 66, 9); level = solids; Mound("Bricks", V(-28.4f, 0, -35.5f), 0.84f); level = was; } Beam("wall old brick", V(-31.3f, 0.7f, -36.1f), V(0.5f, 1.4f, 0.4f), Quaternion.Euler(0, 0, 9)); Beam("wall old brick", V(-28.1f, 0.5f, -36.1f), V(0.5f, 1.0f, 0.4f), Quaternion.Euler(0, 4, -12));
            Block("Trees", V(-41, 3, -17), V(0.6f, 7, 39)); Block("Trees", V(-24.9f, 3, -17), V(0.6f, 7, 39)); for (float z = -31; z < -2; z += 5.2f) { float x = -40.4f + Mathf.Sin(z) * 0.4f; Tube("rust", new[] { V(x, Level(x, z, true) - 0.2f, z), V(x + 0.1f, Level(x, z, true) + 1.7f, z + 0.1f) }, 0.03f, 6, 0); }
        }
        /// <summary>A fence draws from the ground up. This only names what stands on the bank.</summary>
        static void Lift_(Action draw) { using (Track("fence")) draw(); }

        // ---------- mascots ----------

        static readonly string[] furs = { "merry fur", "felt white", "felt pink", "fur black", "felt yellow", "felt blue", "felt green", "fur gray" };
        /// <summary>A mascot head from the outside bin. Kinds: bear, rabbit, pig, cat, duck, clown, frog, wolf.</summary>
        static string HeadName(int kind, int fine, bool old) => "Mascot_" + ((kind % 8 + 8) % 8) + (old ? fine >= 14 ? "_old" : "_oldmid" : fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far");
        static bool twice;
        public static void Mascot(int kind, Vector3 at, Quaternion q, float s, int fine = 14, bool old = false)
        { using var track_ = Track("mascot head");
            // Sculpted heads, see ArtSource/Costume Works/heads.py. How fine says how close people get to it.
            Put(HeadName(kind, fine, old), at, q, Vector3.one * s, true, At.Origin); if (!twice) return;
            // Once more and much simpler, for whoever looks from the street. The game shows only one of the two, see Sight. The map check should not count it as a head inside of a head.
            var told = pieces; pieces = null; Put("Mascot_" + ((kind % 8 + 8) % 8) + "_far", at, q, Vector3.one * s, true, At.Origin, old ? "MascotsOld far" : "Mascots far"); pieces = told; put.RemoveAt(put.Count - 1);
        }
        /// <summary>The same, but it stands on something: the point is where it touches.</summary>
        public static void Rest(int kind, Vector3 on, Quaternion q, float s, int fine = 14, Vector3? up = null, bool old = false)
        {
            var n = up ?? Vector3.up; Mascot(kind, on - n * (Lowest(HeadName(kind, fine, old), q, s, n) + 0.006f), q, s, fine, old);
        }

        // ---------- the scrapyard ----------

        /// <summary>The largest head, on top of the hill. This one blinks.</summary>
        public static Vector3 Topmost(out Quaternion turn, out float size) { turn = Quaternion.LookRotation(exit - hill - V(0, 4, 0)) * Quaternion.Euler(0, 4, 8); size = 2.7f; return hill + V(0.2f, 5.0f, 0); }
        static readonly Vector3 hill = new Vector3(-36, 0, 31), exit = new Vector3(-22, 1.6f, 16.5f);
        static void Scrapyard()
        {
            twice = true; Hill(); Crane();
            var rnd = new System.Random(31); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble());
            Scrap();
            // Racks, containers and rubbish along the fence.
            Container(V(-44.6f, On(-44.6f, 12), 12), 3, "band green"); Block("Container", V(-44.6f, 1.3f, 12), V(2.6f, 2.6f, 6.1f)); Container(V(-43.8f, On(-43.8f, 45.6f), 45.6f), 84, "rust"); Block("Container", V(-43.8f, 1.3f, 45.6f), V(6.1f, 2.6f, 2.8f)); foreach (var (x, z, yaw, seed) in new[] { (-39.6f, 14.6f, 0f, 1), (-33.4f, 41.6f, 90f, 4) }) { var q = Quaternion.Euler(0, yaw, 0); foreach (var y in new[] { 0.35f, 1.35f }) { Beam("board", V(x, y, z) + q * V(0, 0, 0), V(4.4f, 0.06f, 0.8f), q); for (int k = 0; k < 4; k++) if ((k + seed + (y > 1 ? 2 : 0)) % 4 != 0) Rest(k + seed + (y > 1 ? 3 : 0), V(x, y + 0.03f, z) + q * V(-1.6f + k * 1.07f, 0, 0), Quaternion.LookRotation(exit - V(x, y + 0.2f, z)) * Quaternion.Euler(0, R(-20, 20), R(-10, 10)), 0.74f, 12, null, (k + seed) % 3 > 0); } foreach (var a in new[] { -2.15f, 0, 2.15f }) foreach (var b in new[] { -0.36f, 0.36f }) Beam("board", V(x, 0.95f, z) + q * V(a, 0, b), V(0.08f, 2.1f, 0.08f), q); Block("Rack", V(x, 1, z), V(4.4f, 2, 0.8f), q); }
            Set("old_tyre", -30.5f, 21.6f, 30); Set("Barrel_01", -23.6f, 12.4f, 0); Set("Barrel_02", -24.3f, 11.7f, 50); Set("barrel_03", -23.2f, 25.8f, 20); Set("wooden_crate_02", -24f, 23.4f, 86); Set("trashbag", -23.4f, 8.8f, 0); Set("trashbag", -24.1f, 8.2f, 80); Set("hand_truck", -23.5f, 20.6f, 280); Set("old_drill_press", -25.4f, 40.4f, 30); Set("industrial_storage_cart", -14.2f, 40.6f, 88); Set("wheelchair_01", -13.8f, 44.6f, 130); Set("concrete_road_barrier_02", -27.6f, 50.2f, 4);
            foreach (var (x, z, s, kd) in new[] { (-27.4f, 26.2f, 1.1f, 2), (-41.2f, 21f, 0.95f, 6), (-30.6f, 39.4f, 1.0f, 3), (-24.6f, 33.6f, 0.9f, 1), (-17.4f, 45.2f, 1.15f, 0), (-44.8f, 38.4f, 1.2f, 7) }) { Rest(kd, V(x, On(x, z) - 0.04f, z), Quaternion.LookRotation(exit + V(0, -1, 0) - V(x, 0.4f, z)) * Quaternion.Euler(0, 0, R(-24, 24)), s, 16, null, kd != 6 && kd != 1); Block("Head", V(x, s * 0.42f, z), V(s, s, s) * 0.8f); }
            // Gerald. Somebody has to stand out here.
            var g = V(-38.6f, 0, 8.2f); var face = Quaternion.Euler(0, 62, 0); Beam("board", g + V(0, 1.0f, 0), V(0.09f, 2.2f, 0.09f), face); Beam("board", g + face * V(0, 1.7f, 0.085f), V(1.9f, 0.08f, 0.08f), face); Put("SuitGoat_Hung", g + face * V(0, 0.32f, 0.27f), 62, 1); Block("Gerald", g + face * V(0, 1.1f, 0.2f), V(0.8f, 2.2f, 0.7f), face);
            foreach (float turn in new[] { 45f, -45f }) for (int i = -1; i <= 1; i++) Beam("rope", g + face * V(0, 1.7f, 0.04f) + face * Quaternion.Euler(0, 0, turn) * V(i * 0.022f, 0, 0), V(0.018f, 0.17f, 0.2f), face * Quaternion.Euler(0, 0, turn), 0); twice = false;
        }

        /// <summary>Sixty years of heads, old costumes and cloth, thrown on one heap. Every head looks at the door.</summary>
        static void Hill()
        {
            var rnd = new System.Random(31); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); string[] rags = { "hessian", "cloth red", "fur brown", "cloth green", "hessian dark", "cloth blue", "fur gray", "hessian dark", "cloth gray", "leather", "fur brown", "hessian" };
            Vector3 At(float a, float r) => hill + V(Mathf.Cos(a) * 8 * r, -0.9f + 5.2f * Mathf.Sqrt(Mathf.Max(0, 1 - r * r)), Mathf.Sin(a) * 7 * r); Vector3 Up(Vector3 p) { var d = p - hill + V(0, 0.9f, 0); return V(d.x / 64f, d.y / 27f, d.z / 49f).normalized; }
            int Fine(Vector3 p) => Vector3.Dot((p - hill).normalized, (exit - hill).normalized) > 0.15f ? 14 : 9; /* finer where one comes from */
            Func<Vector3, float> Fold(int k) => u => 1 + 0.10f * Mathf.Sin(u.x * 6 + k) * Mathf.Cos(u.z * 5 + k * 1.7f) + 0.045f * Mathf.Sin(u.x * 14 + u.z * 9 + k * 2.3f) - 0.05f * Mathf.Pow(Mathf.Abs(Mathf.Sin(u.x * 5.3f - u.z * 7.1f + k)), 9);
            using (Track("hill of heads"))
            {
                Ball("hessian dark", hill + V(0, -0.9f, 0), V(15.7f, 10.2f, 13.7f), 32, 18, u => u.y < -0.05f, null, false, 1, u => 1 + 0.03f * Mathf.Sin(u.x * 9 + 1) * Mathf.Cos(u.z * 8) + 0.015f * Mathf.Sin(u.x * 21 + u.z * 17));
                // Coats and suits nobody took home.
                for (int k = 0; k < 34; k++) { var p = At(k * 2.39996f + 0.7f, Mathf.Sqrt((k + 0.6f) / 34.5f) * 0.985f); var n = Up(p); Ball(rags[k % rags.Length], p - n * 0.24f, V(R(2.5f, 3.9f), R(1.0f, 1.5f), R(1.8f, 2.8f)), 34, 17, u => u.y < -0.3f, Quaternion.FromToRotation(Vector3.up, n) * Quaternion.Euler(R(-8, 8), R(0, 360), R(-8, 8)), false, 1, Fold(k)); }
                // Arms of costumes hang out of it.
                for (int k = 0; k < 12; k++) { var p = At(k * 2.39996f + 1.9f, R(0.66f, 0.96f)); var n = Up(p); var side = (Vector3.ProjectOnPlane(Vector3.down, n).normalized + Vector3.Cross(n, Vector3.up).normalized * R(-0.7f, 0.7f)).normalized; string fur = new[] { "fur brown", "felt white", "merry fur", "fur black", "felt pink", "fur gray" }[k % 6]; var end = p + n * 0.26f + side * 1.0f; Tube(fur, new[] { p - n * 0.2f, p + n * 0.44f + side * 0.12f, p + n * 0.5f + side * 0.5f, end }, 0.125f, 12, 0.3f); Ball(fur, end + side * 0.08f, V(0.36f, 0.24f, 0.4f), 14, 9, null, Quaternion.LookRotation(side, n)); for (int f = -1; f < 2; f++) Ball(fur, end + side * 0.26f + Vector3.Cross(n, side) * f * 0.1f, V(0.12f, 0.12f, 0.17f), 9, 7, null, Quaternion.LookRotation(side, n)); }
                int i = 0; foreach (var (ring, count, size) in new[] { (0.97f, 19, 1.35f), (0.8f, 15, 1.5f), (0.58f, 10, 1.45f), (0.32f, 5, 1.6f), (0.89f, 18, 1.2f), (0.69f, 13, 1.25f), (0.45f, 8, 1.15f) }) for (int k = 0; k < count; k++, i++) { float a = (k + R(-0.2f, 0.2f)) * Mathf.PI * 2 / count + ring * 9, r = ring + R(-0.04f, 0.04f), s = size * R(0.72f, 1.22f); var p = At(a, r) + V(0, s * 0.24f, 0); p.y = Mathf.Max(p.y, s * 0.42f); Mascot(i * 5 + k, p, Quaternion.LookRotation(exit + V(0, 0.5f, 0) - p) * Quaternion.Euler(R(-12, 12), R(-16, 16), R(-28, 28)), s * (i * 7 % 10 < 7 ? 1.24f : 1f), p.y < 2.4f ? 14 : 9, i * 7 % 10 < 7); }
                // Small ones roll into the gaps.
                for (int k = 0; k < 30; k++) { float s = R(0.55f, 0.9f); var p = At(k * 2.39996f + 2.6f, Mathf.Sqrt((k + 0.5f) / 30f) * 0.96f); p += Up(p) * s * 0.42f; p.y = Mathf.Max(p.y, s * 0.4f); Mascot(k * 3 + 1, p, Quaternion.LookRotation(exit - p) * Quaternion.Euler(R(-30, 30), R(-50, 50), R(-70, 70)), s * (k % 4 > 0 ? 1.2f : 1f), 9, k % 4 > 0); }
                // Along the foot of the hill they lie closest, and earth has washed over the lowest ones.
                for (int k = 0; k < 26; k++) { float a = k * Mathf.PI * 2 / 26 + 0.09f * Mathf.Sin(k * 7), s = 1.02f + 0.24f * Mathf.Sin(k * 2.3f), r = k % 2 == 0 ? 1.0f : 0.88f; var p = At(a, r); p.y = Mathf.Max(p.y + s * 0.22f, s * (k % 2 == 0 ? 0.34f : 0.7f)); Mascot(k * 3 + 2, p, Quaternion.LookRotation(V(Mathf.Cos(a), 0.1f, Mathf.Sin(a))) * Quaternion.Euler(-14 + 30 * Mathf.Sin(k * 5), 34 * Mathf.Sin(k * 3), 60 * Mathf.Sin(k * 1.7f)), s, Fine(p), true); }
                for (int k = 0; k < 22; k++) { float a = (k + 0.5f) * Mathf.PI * 2 / 22 + 0.06f * Mathf.Sin(k * 5), s = 1.22f + 0.2f * Mathf.Sin(k * 3.1f), r = 0.955f + 0.02f * Mathf.Sin(k * 9); var p = At(a, r); p += V(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.12f; p.y = s * 0.5f + 0.55f * (0.5f + 0.5f * Mathf.Sin(k * 2.7f)); Mascot(k * 5 + 4, p, Quaternion.LookRotation(V(Mathf.Cos(a), 0.2f, Mathf.Sin(a))) * Quaternion.Euler(20 * Mathf.Sin(k * 4), 28 * Mathf.Sin(k * 6), 50 * Mathf.Sin(k * 2.2f)), s, Fine(p), true); }
                foreach (var (a, r, s, k) in new[] { (-0.60f, 0.90f, 1.5f, 3), (-0.78f, 0.86f, 1.6f, 9), (-0.46f, 0.84f, 1.5f, 14), (-0.69f, 0.76f, 1.4f, 21), (-0.95f, 0.88f, 1.45f, 27) }) { var p = At(a, r); p += Up(p) * s * 0.2f; Mascot(k, p, Quaternion.LookRotation(V(-23, 1.4f, 20) - p) * Quaternion.Euler(-10 + 14 * Mathf.Sin(k), 24 * Mathf.Sin(k * 3), 40 * Mathf.Sin(k * 2)), s, 14, true); }
                Overgrown(At, Up);
                Mascot(0, Topmost(out var topTurn, out float topSize), topTurn, topSize, 34);
            }
            var was = level; level = solids; SolidBall("Hill of heads", hill + V(0, -0.9f, 0), V(17.2f, 11.4f, 15.2f), 24, 14, null, Quaternion.identity); level = was;
        }

        static readonly Vector3 crane = new Vector3(-26.8f, 0, 43.6f);
        static Quaternion CraneTurn { get { var d = hill - crane; d.y = 0; return Quaternion.LookRotation(d.normalized); } }
        /// <summary>The crane that made the hill. Its driver never went home.</summary>
        static void Crane()
        {
            var c = crane; var turn = CraneTurn; Vector3 C(float x, float y, float z) => c + turn * V(x, y, z);
            using (Track("crane"))
            {
                // The mast on its foot, with a ladder inside.
                Beam("wall concrete", c + V(0, 0.16f, 0), V(2.6f, 0.62f, 2.6f)); foreach (var x in new[] { -0.55f, 0.55f }) foreach (var z in new[] { -0.55f, 0.55f }) { Beam("yellow", c + V(x, 5.5f, z), V(0.13f, 10.2f, 0.13f)); Beam("iron", c + V(x, 0.5f, z), V(0.36f, 0.06f, 0.36f)); foreach (var b in new[] { -0.12f, 0.12f }) Lathe("iron", c + V(x + b, 0.52f, z + b), Vector3.up, Line(0, 0.028f, 0.05f, 0.028f, 0.055f, 0), 6, 0); }
                for (int k = 0; k <= 8; k++) { float y = 0.62f + k * 1.16f; foreach (var s in new[] { -0.55f, 0.55f }) { Beam("yellow", c + V(0, y, s), V(1.04f, 0.07f, 0.07f), null, 0); Beam("yellow", c + V(s, y, 0), V(0.07f, 0.07f, 1.04f), null, 0); if (k == 8) continue; Tube("yellow", new[] { c + V(k % 2 == 0 ? -0.55f : 0.55f, y, s), c + V(k % 2 == 0 ? 0.55f : -0.55f, y + 1.16f, s) }, 0.032f, 6, 0); Tube("yellow", new[] { c + V(s, y, k % 2 == 0 ? 0.55f : -0.55f), c + V(s, y + 1.16f, k % 2 == 0 ? -0.55f : 0.55f) }, 0.032f, 6, 0); } }
                foreach (var s in new[] { -0.2f, 0.2f }) Tube("rust", new[] { c + V(s, 0.47f, -0.36f), c + V(s, 10.4f, -0.36f) }, 0.02f, 6, 0, 0); for (float y = 0.75f; y < 10.3f; y += 0.32f) Tube("rust", new[] { c + V(-0.2f, y, -0.36f), c + V(0.2f, y, -0.36f) }, 0.012f, 5, 0, 0);
                // What turns: a ring, a platform and the frame for the ropes.
                Lathe("iron", c + V(0, 10.5f, 0), Vector3.up, Line(0, 0, 0, 0.74f, 0.05f, 0.8f, 0.2f, 0.8f, 0.24f, 0.7f, 0.3f, 0.66f, 0.3f, 0), 28); Beam("yellow", C(0, 10.88f, -0.2f), V(1.36f, 0.18f, 2.1f), turn); foreach (var s in new[] { -1, 1 }) { Tube("yellow", new[] { C(s * 0.5f, 10.95f, 0.5f), C(s * 0.07f, 13.5f, -0.4f) }, 0.055f, 8, 0); Tube("yellow", new[] { C(s * 0.42f, 11f, -2.4f), C(s * 0.07f, 13.5f, -0.4f) }, 0.045f, 8, 0); Beam("yellow", C(s * 0.42f, 11f, 2.55f), V(0.1f, 0.13f, 12.7f), turn); }
                Lathe("iron", C(-0.16f, 13.5f, -0.4f), turn * Vector3.right, Line(0, 0, 0, 0.13f, 0.32f, 0.13f, 0.32f, 0), 14, 0); Ball("lamp red", C(0, 13.74f, -0.4f), V(0.17f, 0.2f, 0.17f), 12, 8, null, null, false, 0);
                // The arm, its ties and the ropes that hold it.
                Beam("yellow", C(0, 11.82f, 4.0f), V(0.1f, 0.1f, 9.4f), turn); for (int k = 0; k < 9; k++) { float z = -0.5f + k * 1.04f; foreach (var s in new[] { -0.42f, 0.42f }) { Tube("yellow", new[] { C(s, 11f, z), C(0, 11.82f, z + 0.52f), C(s, 11f, z + 1.04f) }, 0.026f, 6, 0); } Beam("yellow", C(0, 11f, z), V(0.8f, 0.05f, 0.05f), turn, 0); } Beam("yellow", C(0, 11.3f, 8.88f), V(0.94f, 0.7f, 0.07f), turn); Lathe("iron", C(-0.1f, 11.1f, 9.02f), turn * Vector3.right, Line(0, 0, 0, 0.17f, 0.05f, 0.13f, 0.15f, 0.13f, 0.2f, 0.17f, 0.2f, 0), 16, 0);
                foreach (var z in new[] { 4.2f, 8.4f }) Tube("cable", new[] { C(0, 13.5f, -0.3f), C(0, 11.86f, z) }, 0.02f, 6, 0, 0); foreach (var s in new[] { -0.4f, 0.4f }) Tube("cable", new[] { C(0, 13.5f, -0.5f), C(s, 11.06f, -3.5f) }, 0.02f, 6, 0, 0);
                // Weights and the winch.
                for (int k = 0; k < 3; k++) { Beam("wall concrete", C(0, 10.5f, -2.72f - k * 0.4f), V(1.12f, 1.24f, 0.36f), turn); foreach (var s in new[] { -0.36f, 0.36f }) Beam("iron", C(s, 11.1f, -2.72f - k * 0.4f), V(0.07f, 0.2f, 0.12f), turn, 0); } Lathe("iron", C(-0.36f, 11.3f, -1.5f), turn * Vector3.right, Line(0, 0, 0, 0.3f, 0.04f, 0.3f, 0.04f, 0.17f, 0.08f, 0.21f, 0.64f, 0.21f, 0.68f, 0.17f, 0.68f, 0.3f, 0.72f, 0.3f, 0.72f, 0), 20); Tube("cable", new[] { C(0.1f, 11.48f, -1.4f), C(0.02f, 11.24f, 8.9f) }, 0.014f, 5, 0, 0);
                // The cab beside the mast, with somebody in it.
                { Vector3 K(float x, float y, float z) => C(1.32f + x, 9.62f + y, 0.45f + z); Beam("yellow", K(0, 0, 0), V(1.14f, 0.1f, 1.44f), turn); Beam("yellow", K(0, 1.74f, 0), V(1.26f, 0.08f, 1.6f), turn); foreach (var x in new[] { -0.53f, 0.53f }) { foreach (var z in new[] { -0.68f, 0.68f }) Beam("yellow", K(x, 0.86f, z), V(0.07f, 1.7f, 0.07f), turn); Beam("yellow", K(x, 0.36f, 0), V(0.05f, 0.66f, 1.34f), turn); Beam("yellow", K(x, 0.72f, 0), V(0.07f, 0.06f, 1.34f), turn, 0); } Beam("yellow", K(0, 0.86f, -0.68f), V(1.02f, 1.68f, 0.05f), turn); Beam("yellow", K(0, 0.3f, 0.69f), V(1.02f, 0.5f, 0.05f), turn); Beam("yellow", K(0, 1.1f, 0.69f), V(0.05f, 1.2f, 0.05f), turn, 0);
                  Beam("iron", K(-0.6f, 1.1f, 0), V(0.3f, 0.14f, 0.9f), turn, 0); Beam("cloth black", K(0, 0.42f, -0.2f), V(0.5f, 0.12f, 0.5f), turn, 0); Beam("cloth black", K(0, 0.76f, -0.46f), V(0.5f, 0.7f, 0.1f), turn, 0); foreach (var s in new[] { -0.3f, 0.3f }) { Tube("iron", new[] { K(s, 0.05f, 0.28f), K(s, 0.78f, 0.2f) }, 0.014f, 6, 0, 0); Ball("hazard red", K(s, 0.8f, 0.2f), V(0.07f, 0.07f, 0.07f), 9, 7, null, null, false, 0); }
                  Ball("fur gray", K(0, 0.72f, -0.16f), V(0.52f, 0.7f, 0.4f), 16, 11, null, turn); Mascot(1, K(0, 1.2f, -0.12f), Quaternion.LookRotation(exit - K(0, 1.2f, 0)) * Quaternion.Euler(0, 0, 7), 0.6f, 12); }
                // The trolley, the ropes, the block and the claw.
                Vector3 H(float x, float y, float z) => C(x, y, 7.4f + z); Beam("iron", H(0, 11.09f, 0), V(1.02f, 0.1f, 0.62f), turn); foreach (var x in new[] { -0.42f, 0.42f }) foreach (var z in new[] { -0.2f, 0.2f }) Lathe("iron", H(x - 0.03f, 11.1f, z), turn * Vector3.right, Line(0, 0, 0, 0.09f, 0.06f, 0.09f, 0.06f, 0), 12, 0); foreach (var s in new[] { -0.13f, 0.13f }) Tube("cable", new[] { H(s, 11.05f, 0), H(s, 9.1f, 0) }, 0.015f, 5, 0, 0);
                foreach (var s in new[] { -0.07f, 0.07f }) Beam("yellow", H(0, 9.02f, s), V(0.46f, 0.42f, 0.03f), turn); Lathe("iron", H(0, 9.06f, -0.05f), turn * Vector3.forward, Line(0, 0, 0, 0.18f, 0.03f, 0.14f, 0.07f, 0.14f, 0.1f, 0.18f, 0.1f, 0), 16, 0); Tube("iron", new[] { H(0, 8.82f, 0), H(0, 8.6f, 0) }, 0.04f, 8, 0); Lathe("iron", H(0, 8.42f, 0), Vector3.up, Line(0, 0, 0, 0.3f, 0.06f, 0.34f, 0.16f, 0.34f, 0.2f, 0.1f, 0.24f, 0), 18);
                for (int k = 0; k < 5; k++) { var q = Quaternion.Euler(0, k * 72, 0); Vector3 L(float o, float y) => H(0, y, 0) + q * V(o, 0, 0); Tube("iron", new[] { L(0.28f, 8.5f), L(0.86f, 8.26f), L(1.0f, 7.7f), L(0.8f, 7.16f), L(0.44f, 6.92f) }, 0.062f, 9, 0.22f); Lathe("rust", L(0.46f, 6.93f), (L(0.3f, 6.8f) - L(0.46f, 6.93f)).normalized, Line(0, 0.07f, 0.05f, 0.08f, 0.22f, 0), 10, 0); Tube("chrome", new[] { L(0.12f, 8.58f), L(0.84f, 8.06f) }, 0.022f, 7, 0, 0); }
                Mascot(5, H(0, 7.72f, 0), Quaternion.LookRotation(exit - H(0, 7.7f, 0)), 1.4f, 12);
            }
            Block("Crane", c + V(0, 2, 0), V(2.4f, 5, 2.4f)); Furnish.Sign("Sign_Crane", c.x + 0.62f, 1.72f, c.z, 90, 0.92f, 0.62f);
        }

        // ---------- the parade floats ----------

        /// <summary>The wagon under every float: a deck, wheels and a skirt that has lost some of its cloth.</summary>
        static Quaternion Wagon(Vector3 at, float yaw, float w, float L, string cloth)
        {
            var q = Quaternion.Euler(0, yaw, 0); Vector3 P(float x, float y, float z) => at + q * V(x, y, z); Beam("wood old", P(0, 0.775f, 0), V(w - 0.02f, 0.06f, L - 0.02f), q); var aged = new System.Random((int)Mathf.Abs(at.x * 7 + at.z)); float G(float a, float b) => Mathf.Lerp(a, b, (float)aged.NextDouble()); { int boards = Mathf.RoundToInt(L / 0.21f); for (int i = 0; i < boards; i++) Beam(i % 4 == 1 ? "board" : "floor wood", P(G(-0.03f, 0.03f), 0.832f + G(-0.004f, 0.004f), -L / 2 + (i + 0.5f) * L / boards), V(w + G(-0.1f, 0.05f), 0.056f, L / boards - 0.012f), q * Quaternion.Euler(0, G(-0.7f, 0.7f), 0), 0); } foreach (var x in new[] { -w / 2 + 0.3f, w / 2 - 0.3f }) { Beam("iron", P(x, 0.66f, 0), V(0.1f, 0.16f, L), q); foreach (var z in new[] { -L * 0.33f, L * 0.33f }) Lathe("rubber", P(x, 0.34f, z), q * Vector3.right, Line(-0.1f, 0, -0.1f, 0.3f, -0.07f, 0.35f, 0.07f, 0.35f, 0.1f, 0.3f, 0.1f, 0), 18); foreach (var z in new[] { -L * 0.33f, L * 0.33f }) Lathe("rust", P(x + Mathf.Sign(x) * 0.09f, 0.34f, z), q * V(Mathf.Sign(x), 0, 0), Line(0, 0.2f, -0.02f, 0.17f, -0.02f, 0.08f, 0.03f, 0.06f, 0.04f, 0), 14, 0); }
            foreach (var x in new[] { -1, 1 }) for (int i = 0; i < 4; i++) if ((i * 3 + (int)Mathf.Abs(at.x) + x) % 5 != 0) Shell.Drape(cloth, P(x * (w / 2 + 0.03f), 0, -L / 2 + i * L / 4), P(x * (w / 2 + 0.03f), 0, -L / 2 + (i + 1) * L / 4), at.y + (G(0, 1) < 0.35f ? G(0.3f, 0.5f) : G(0.08f, 0.16f)), at.y + 0.82f, 0.24f, 0.04f); foreach (var z in new[] { -1, 1 }) Shell.Drape(cloth, P(-w / 2, 0, z * (L / 2 + 0.03f)), P(w / 2, 0, z * (L / 2 + 0.03f)), at.y + 0.14f, at.y + 0.82f, 0.24f, 0.04f);
            int lamp = (int)Mathf.Abs(at.z); void Bulb(float x, float z) { Lathe("brass", P(x, 0.8f, z), q * V(Mathf.Abs(x) > w / 2 ? Mathf.Sign(x) : 0, 0, Mathf.Abs(x) > w / 2 ? 0 : Mathf.Sign(z)), Line(-0.03f, 0.03f, 0.03f, 0.03f), 7, 0); if (lamp % 8 != 0 && lamp * 5 % 7 < 3) { lamp++; return; } Ball(lamp++ % 8 == 0 ? "lamp on" : "bone", P(x + (Mathf.Abs(x) > w / 2 ? Mathf.Sign(x) * 0.05f : 0), 0.8f, z + (Mathf.Abs(x) > w / 2 ? 0 : Mathf.Sign(z) * 0.05f)), V(0.075f, 0.075f, 0.075f), 9, 6, null, null, false, 0); } for (float z = -L / 2 + 0.2f; z < L / 2 - 0.1f; z += 0.42f) foreach (var s in new[] { -1, 1 }) Bulb(s * (w / 2 + 0.005f), z); for (float x = -w / 2 + 0.2f; x < w / 2 - 0.1f; x += 0.42f) foreach (var s in new[] { -1, 1 }) Bulb(x, s * (L / 2 + 0.005f));
            Tube("rust", new[] { P(0, 0.5f, L / 2), P(0, 0.42f, L / 2 + 1.5f) }, 0.05f, 7, 0); Block("Wagon", at + V(0, 0.43f, 0), V(w, 0.86f, L), q); Decay(at, q, w, L); return q;
        }
        static void Floats()
        {
            // The cake.
            { var c = V(38, On(38, 33), 33); var q = Wagon(c, 14, 3.8f, 5.4f, "cloth red"); Put("Float_Cake", c + V(0, 0.882f, 0), Quaternion.Euler(0, 284, 0), Vector3.one * 4, true, At.Origin); Block("Cake", c + V(0, 2.2f, 0), V(2.6f, 3, 2.6f), q); }
            // The duck. It is hollow, and one side is open.
            { var c = V(45, On(45, 15), 15); var q = Wagon(c, -24, 3.6f, 5.6f, "cloth blue"); Vector3 P(float x, float y, float z) => c + q * V(x, y > 1 ? y - 0.3f : y, z); bool Hole(Vector3 u) => u.x < -0.5f && Mathf.Abs(u.z) < 0.4f && u.y < 0.5f || u.y < -0.62f; Put("Float_Duck", c + V(0, 0.882f, 0), q, Vector3.one * 5, true, At.Origin); var was = level; level = solids; SolidBall("Duck", P(0, 2.05f, -0.3f), V(3.1f, 2.9f, 4.3f), 22, 14, Hole, q); level = was; Block("Step", P(-2.1f, 0.2f, -0.3f), V(0.7f, 0.4f, 1.3f), q); for (int i = 0; i < 3; i++) Beam("board", P(-2.33f + i * 0.23f, 0.375f, -0.3f), V(0.215f, 0.05f, 1.34f), q * Quaternion.Euler(0, i - 1, 0)); foreach (var e in new[] { -0.52f, 0.52f }) foreach (var x in new[] { -2.36f, -1.86f }) Beam("board", P(x, 0.17f, -0.3f + e), V(0.09f, 0.38f, 0.09f), q); foreach (var e in new[] { -0.58f, 0.58f }) Beam("board", P(-2.1f, 0.2f, -0.3f + e), V(0.62f, 0.11f, 0.03f), q); }
            // The moon.
            { var c = V(32, On(32, 12), 12); var q = Wagon(c, 32, 3f, 4.6f, "cloth green"); Put("Float_Moon", c + V(0, 0.975f, 0), q, Vector3.one * 4, true, At.Origin); Block("Moon", c + V(0, 2.4f, 0), V(1.2f, 3.2f, 3), q); }
            // Something large under a cloth, and the wagon of the band.
            { var c = V(47.4f, On(47.4f, 45), 45); Wagon(c, 6, 3.4f, 5f, "cloth gray"); Put("Sheet_3", c + V(0, 0.852f, 0), 96); Block("Sheet", c + V(0, 2.2f, 0), V(1.7f, 3, 1.9f)); } { var c = V(33.6f, On(33.6f, 47.4f), 47.4f); var q = Wagon(c, 82, 3f, 5.2f, "cloth red"); foreach (var x in new[] { -1.4f, 1.4f }) foreach (var z in new[] { -2.4f, 2.4f }) Tube("yellow", new[] { c + q * V(x, 0.86f, z), c + q * V(x, 3.185f, z) }, 0.05f, 8, 0); using (Track("band roof")) { Vector3 B(float x, float y, float z) => c + q * V(x, y, z); const int n = 10; for (int i = 0; i < n; i++) { float z0 = -2.62f + i * 5.24f / n, z1 = z0 + 5.24f / n; string stripe = i % 2 == 0 ? "cloth red" : "cloth white"; foreach (var s in new[] { -1, 1 }) { var a = B(s * 1.6f, 3.1f, z0); var b = B(s * 1.6f, 3.1f, z1); var top = B(0, 3.74f, z1); var top0 = B(0, 3.74f, z0); Quad(stripe, a, b, top, top0, q * V(s, 2.4f, 0), 2); Quad(stripe, a, b, top, top0, q * V(-s, -2.4f, 0), 0); } } foreach (var s in new[] { -1, 1 }) { Shell.Drape("cloth red", B(s * 1.61f, 0, -2.62f), B(s * 1.61f, 0, 2.62f), c.y + 2.82f, c.y + 3.13f, 0.26f, 0.03f); Quad("cloth white", B(-1.6f, 3.1f, s * 2.6f), B(1.6f, 3.1f, s * 2.6f), B(0.02f, 3.74f, s * 2.6f), B(-0.02f, 3.74f, s * 2.6f), q * V(0, 0, s), 2); Quad("cloth white", B(-1.6f, 3.1f, s * 2.59f), B(1.6f, 3.1f, s * 2.59f), B(0.02f, 3.74f, s * 2.59f), B(-0.02f, 3.74f, s * 2.59f), q * V(0, 0, -s), 0); } Ball("brass", B(0, 3.82f, 2.6f), V(0.18f, 0.18f, 0.18f), 14, 9); Ball("brass", B(0, 3.82f, -2.6f), V(0.18f, 0.18f, 0.18f), 14, 9); }
              using (Track("bass drum")) { var d = c + q * V(0.72f, 1.36f, 1.72f); var along = q * V(1, 0, 0.25f).normalized; Lathe("paint red", d - along * 0.22f, along, Line(0, 0.47f, 0.44f, 0.47f), 28); foreach (var s in new[] { 0f, 0.44f }) Lathe("wood", d + along * (s - 0.22f), along, Line(-0.03f, 0.465f, -0.03f, 0.5f, 0.03f, 0.5f, 0.03f, 0.465f), 28); foreach (var s in new[] { -1, 1 }) Lathe("bone", d + along * s * 0.222f, along * s, Line(0, 0.465f, 0.004f, 0), 28, 0); for (int k = 0; k < 8; k++) { var e = Quaternion.AngleAxis(k * 45, along) * Vector3.up * 0.485f; Tube("rope", new[] { d - along * 0.2f + e, d + along * 0.2f + Quaternion.AngleAxis(k * 45 + 22, along) * Vector3.up * 0.485f }, 0.008f, 5, 0, 0); } }
              foreach (var (x, z, a) in new[] { (0.62f, -1.5f, 200f), (0.85f, 0.1f, 262f) }) using (Track("music stand")) { var f = c + q * V(x, 0.86f, z); Tube("black", new[] { f, f + V(0, 1.0f, 0) }, 0.012f, 7, 0); for (int k = 0; k < 3; k++) Tube("black", new[] { f + V(0, 0.16f, 0), f + Quaternion.Euler(0, k * 120 + a, 0) * V(0, 0.012f, 0.28f) }, 0.008f, 5, 0, 0); var h = q * Quaternion.Euler(-24, a, 0); Beam("black", f + V(0, 1.12f, 0), V(0.46f, 0.32f, 0.012f), h, 0); Beam("paper", f + V(0, 1.13f, 0) + h * V(0, 0, 0.012f), V(0.4f, 0.27f, 0.004f), h, 0); }
              for (int i = 0; i < 3; i++) Block("Chair", Put("plastic_monobloc_chair_01", c + q * new[] { V(-0.4f, 0.86f, -1.5f), V(0, 0.86f, -0.1f), V(-0.55f, 0.86f, 1.2f) }[i], 82 + i * 30, 1).center, V(0.5f, 0.8f, 0.5f)); }
            Block("Cannon", V(40.6f, 0.6f, 43.4f), V(1.0f, 1.2f, 1.3f), Quaternion.Euler(0, 215, 0));
            Parade();
            // Bunting between poles.
            foreach (var p in poles) { Tube("pole", new[] { V(p.x, -0.2f, p.z), V(p.x, p.y + 0.2f, p.z) }, 0.07f, 8, 0); Block("Pole", V(p.x, 2, p.z), V(0.2f, 5, 0.2f)); }
            Set("wooden_military_crate", 27.6f, 24.2f, 86); Set("Barrel_01", 27.4f, 12.8f, 0); Set("old_tyre", 28.2f, 31.2f, 80); Set("propane_tank", 24.2f, 41.4f, 0); Set("wooden_crate_02", 24f, 38.6f, 12); Set("portable_generator", 41.6f, 37.4f, 40); Set("trashbag", 27.2f, 6.2f, 0); Set("concrete_road_barrier", 30.2f, 51f, 8); Container(V(51.4f, On(51.4f, 24), 24), 2, "band red"); Block("Container", V(51.4f, 1.3f, 24), V(2.6f, 2.6f, 6.1f));
        }

        static void Grounds() { walls.Clear(); Back(); Corners(); Bounds_(); Scrapyard(); Floats(); }

        /// <summary>The few lamps that still burn out there.</summary>
        static void GroundLamps()
        {
            void Out(Lamp l) { l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; if (l.glass != null) l.glass.renderingLayerMask = Map.Outdoors; }
            void Post(float x, float z, float yaw, bool burns, float broken) { var q = Quaternion.Euler(0, yaw, 0); var p = V(x, 0, z); var head = p + q * V(0, 5.6f, 1.5f); Tube("iron", new[] { p + V(0, -0.2f, 0), p + V(0, 5.8f, 0), head + V(0, 0.15f, 0) }, 0.06f, 8, 0.7f); Beam("iron", head + V(0, 0.06f, 0), V(0.3f, 0.13f, 0.7f), q); Block("Lamp post", p + V(0, 2, 0), V(0.2f, 4, 0.2f)); if (burns) Out(Shell.Make("Yard lamp", head, Vector3.down, Lamp.Kind.Always, new Color(1f, 0.72f, 0.42f), 34, 16, 132, true, broken, V(0, -0.015f, 0), V(0.22f, 0.03f, 0.5f), "lamp on")); }
            void Door(float x, float y, float z, float yaw, Lamp.Kind kind) { var at = V(x, y, z); bool red = kind == Lamp.Kind.Emergency; Out(Shell.Bulkhead("Door lamp", at, yaw, V(0, -0.9f, 0.6f), kind, red ? Styles.Emergency : new Color(1f, 0.76f, 0.46f), red ? 7 : 9, 10, 150, false, red ? 0 : 0.3f, red ? "red" : "warm")); }
            // The show lamps in front of the floats. Nobody ever pulled the plug.
            void Foot(float x, float z, Vector3 aim, Color c, float power, float range, float angle, float broken, string glass = "lamp on")
            {
                float g = On(x, z); var at = V(x, g + 0.27f, z); var q = Quaternion.LookRotation(aim - at); var side = q * Vector3.right; var axle = at - q * V(0, 0, 0.12f); var foot = V(axle.x, g + 0.012f, axle.z);
                Lathe("black", at - q * V(0, 0, 0.27f), q * Vector3.forward, Line(0, 0, 0, 0.05f, 0.03f, 0.082f, 0.07f, 0.1f, 0.22f, 0.114f, 0.234f, 0.128f, 0.264f, 0.128f, 0.264f, 0.114f, 0.225f, 0.11f), 24, 0);
                Tube("iron", new[] { axle + side * 0.142f, foot + side * 0.142f, foot - side * 0.142f, axle - side * 0.142f }, 0.009f, 7, 0.03f, 0); foreach (var s in new[] { -1, 1 }) Lathe("iron", axle + side * s * 0.105f, side * s, Line(0, 0.02f, 0.03f, 0.02f, 0.034f, 0.034f, 0.062f, 0.034f, 0.066f, 0), 12, 0);
                var back = at - q * V(0, 0, 0.27f); var away = Vector3.ProjectOnPlane(q * Vector3.back, Vector3.up).normalized; Vector3 Lie(float d, float w) { var p = back + away * d + side * w; p.y = On(p.x, p.z) + 0.012f; return p; } Tube("rubber", new[] { back, back + away * 0.1f + Vector3.down * 0.03f, Lie(0.22f, 0.02f), Lie(0.5f, 0.12f), Lie(0.9f, 0.05f), Lie(1.3f, 0.2f) }, 0.009f, 6, 0.08f, 0);
                var l = Shell.Make("Show lamp", at + q * V(0, 0, 0.03f), aim - at, Lamp.Kind.Always, c, power, range, angle, false, broken, Vector3.zero, V(0.224f, 0.006f, 0.224f), glass, false); l.glass.transform.SetPositionAndRotation(at - q * V(0, 0, 0.03f), q * Quaternion.Euler(90, 0, 0)); Out(l);
            }
            Foot(29.9f, 8.2f, V(32, 3.0f, 12), Styles.Strip, 30, 10, 70, 0f, "lamp cold"); Foot(41.2f, 11.6f, V(45, 2.7f, 15.4f), Styles.Lamp, 42, 11, 74, 0.2f); Foot(36.4f, 28.4f, V(38, 2.7f, 33), Styles.Lamp, 34, 10, 70, 0.6f); Foot(hill.x + 6.4f, hill.z - 9.2f, hill + V(0, 2.4f, 0), Styles.Strip, 27, 17, 72, 0.15f, "lamp cold"); Foot(-36.6f, 5.6f, V(-38.6f, 1.7f, 8.2f), Styles.Lamp, 9, 6, 60, 1f);
            Post(-29.4f, 19.4f, 230, true, 0.35f); Post(-22.8f, 46.8f, 300, true, 0f); Post(-45.6f, 24f, 90, false, 0); Post(28f, 20.6f, 70, true, 0f); Post(43f, 41f, 210, true, 0.5f); Post(6, 58.6f, 180, true, 0.2f); Post(52.6f, 12, 270, false, 0);
            // Gerald's bosses saved on everything but these.
            Goose(V(-22.46f, 4.3f, 5.08f), Vector3.left, 17, 0, 0.85f, false, 11); Goose(V(-22.46f, 3.5f, 22.7f), Vector3.left, 15, 0.2f, 0.85f, false, 10); Goose(V(-12.46f, 4.7f, 40.73f), Vector3.left, 17, 0, 0.85f, false, 11); Goose(V(-4.1f, 4.7f, 49.46f), Vector3.forward, 16, 0, 0.85f, false, 11); Goose(V(8.1f, 4.7f, 49.46f), Vector3.forward, 0); Goose(V(22.46f, 4.3f, 33.05f), Vector3.right, 15, 0.1f, 0.85f, false, 11); Goose(V(26.46f, 4.2f, 25.2f), Vector3.right, 0); Goose(V(26.46f, 4.3f, 9f), Vector3.right, 16, 0, 0.85f, false, 11);
            Put("caged_hanging_light", V(-13.6f, 3.73f, 30.7f), 90, 1, false, At.Top); Out(Shell.Make("Cage lamp", V(-13.6f, 3.04f, 30.7f), Vector3.down, Lamp.Kind.Always, Styles.Lamp, 10, 8, 146, false, 0.15f, V(0, -0.005f, 0), V(0.07f, 0.03f, 0.92f), "lamp on", false));
            // The lamp in the cab of the crane.
            Out(Shell.Make("Cab lamp", crane + CraneTurn * V(1.32f, 11.2f, 0.62f), V(0, -1, 0), Lamp.Kind.Always, Styles.Lamp, 2.4f, 3.2f, 160, false, 0.1f, V(0, 0.06f, 0), V(0.16f, 0.03f, 0.16f), "lamp on", false));
            // The path in the forest runs along the wall of the yard. One old lamp there is still on.
            Goose(V(-24.31f, 3.35f, -30.2f), Vector3.left, 13, 0.45f, 0.75f, true, 10);
            Door(-22.27f, 2.75f, 16.5f, 270, Lamp.Kind.Always); Door(-12.27f, 2.75f, 35, 270, Lamp.Kind.Emergency); Door(26.27f, 2.75f, 17.5f, 90, Lamp.Kind.Always); Door(22.27f, 2.75f, 45.5f, 90, Lamp.Kind.Emergency);
        }

        /// <summary>Where nothing may grow: on the wagons, on the empty balloon, between the flags that lie on the ground, and where the crew has to find something small.</summary>
        static bool Bare(float x, float z)
        {
            foreach (var (a, b, r) in new[] { (38f, 33f, 4.1f), (45f, 15f, 4.0f), (32f, 12f, 3.7f), (47.4f, 45f, 3.6f), (33.6f, 47.4f, 4.4f), (40.6f, 43.4f, 2.0f), (47f, 7.4f, 2.7f), (44.4f, 7.9f, 1.7f), (50.4f, 31f, 1.3f), (27.4f, 12.8f, 0.9f), (32.4f, 20.6f, 2.3f), (35.6f, 22.4f, 2.3f), (33.2f, 44.6f, 1.6f), (25f, 10.2f, 1.6f), (24.8f, 1.2f, 1.6f), (-24f, 23.4f, 1.5f), (-21f, 22.6f, 1.4f), (-19.9f, 8.3f, 1.4f), (-38.6f, 8.2f, 1.6f), (-26.9f, 28.2f, 1.2f), (-27.4f, 34.2f, 1.2f), (-29.8f, 22.8f, 1.2f), (-34.4f, 21.6f, 1.2f), (-39.4f, 21.8f, 1.2f), (-28.8f, 38.2f, 1.2f), (-32.6f, 39.4f, 1.2f), (-24.6f, 31.2f, 1.2f), (-26.4f, 24.2f, 1.2f), (-36.4f, 17.4f, 1.2f) }) if ((x - a) * (x - a) + (z - b) * (z - b) < r * r) return true; return false;
        }

        /// <summary>The forest that closes the view, and what grows between the scrap.</summary>
        static void Grow(Action<int, Vector3, float> add, int[] firs, int[] grass, int[] ferns, int[] bush, int[] herbs, int[] rocks, int[] pine, int[] dead, int[] bald, int[] thorns, int[] saps, int[] sticks, int[] shrooms, int young, int old)
        {
            var every = add; add = (k, p, size) => { if (p.z < 1 || !Bare(p.x, p.z)) every(k, p, size); }; Action<int, Vector3, float> none = (_, _, _) => { }; var rnd = new System.Random(52); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); var wild = new System.Random(61); float W(float a, float b) => Mathf.Lerp(a, b, (float)wild.NextDouble()); void Fir(float x, float z, float y) { int k = firs[rnd.Next(3)]; float roll = W(0, 1), stand = Mathf.PerlinNoise(x * 0.035f + 40, z * 0.035f + 12); if (z < 92 && x > -92 && x < 92) k = roll < 0.06f ? dead[wild.Next(2)] : stand > 0.55f && roll < 0.6f ? pine[wild.Next(2)] : stand < 0.36f && roll < 0.4f ? bald[wild.Next(2)] : roll > 0.8f ? old : k; add(k, V(x, y - 0.14f, z), R(0.85f, 1.3f)); }
            void Wood(float x0, float x1, float z0, float z1, float step, Func<float, float, bool> free) { for (float x = x0; x < x1; x += step) for (float z = z0; z < z1; z += step) { float a = x + R(-1.5f, 1.5f), b = z + R(-1.5f, 1.5f); if (R(0, 1) < 0.14f || free != null && !free(a, b)) continue; if (x > 30 && OpenLane(a, b, 1.4f)) { if (a < 88) add(thorns[wild.Next(2)], V(a, Level(a, b, false) - 0.05f, b), W(0.7f, 1.2f)); continue; } bool fine = a > -86 && a < 88 && b < 82; Fir(a, b, fine ? Level(a, b, b < Bank) : High(V(a, 0, b), out _, out _)); if (R(0, 1) < 0.35f) (free == null || free(a + 1.6f, b + 1.2f) ? add : none)(R(0, 1) < 0.5f ? bush[rnd.Next(3)] : ferns[rnd.Next(2)], V(a + 1.6f, (fine ? Level(a + 1.6f, b + 1.2f, b < Bank) : High(V(a + 1.6f, 0, b + 1.2f), out _, out _)) - 0.03f, b + 1.2f), R(0.7f, 1.3f)); } }
            Wood(-104, -68, -33, 100, 4.6f, null); Wood(-86, 88, 79, 104, 4.8f, null); Wood(76, 104, -33, 100, 4.8f, null); Wood(-56, -26.5f, -33, 0.5f, 3.9f, (x, z) => Mathf.Abs(x - Trail(z)) > 2.2f && x < -26.6f && (x > -51 || Ravine(x, z) < 0.5f)); Wood(31, 57, -33, 0.5f, 4.2f, null);
            for (int i = 0; i < 950; i++)
            {
                bool west = rnd.Next(2) == 0; float x = west ? R(-46.6f, -12.8f) : R(22.8f, 53.6f), z = R(3, 59); if (x > -22.8f && x < -12 && z < 27.8f || x < 26.8f && x > 20 && z < 29.8f || Mathf.Abs(z - Lane) < 3.2f) continue; float patch = Mathf.PerlinNoise(x * 0.13f + 20, z * 0.13f + 8), edge = Mathf.Min(west ? x + 47 : 54 - x, z - 2.5f); if (patch < 0.5f && edge > 2.4f && R(0, 1) < 0.85f) continue; if ((V(x, 0, z) - hill).magnitude < 8.4f) continue;
                var p = V(x, Level(x, z, false) - 0.02f, z); if (R(0, 1) < 0.72f) add(grass[rnd.Next(3)], p, R(0.7f, 1.3f)); else if (R(0, 1) < 0.7f) add(herbs[rnd.Next(2)], p, R(0.9f, 1.8f)); else if (edge < 3 && R(0, 1) < 0.4f) add(bush[rnd.Next(3)], p, R(0.4f, 0.8f));
            }
            // The meadow between the floats was never cut. High grass in waves, with open ground where people still walked.
            for (int i = 0; i < 1150; i++) { float x = W(23.5f, 53.4f), z = W(3.4f, 50.8f); if (x < 27.4f && z < 30.5f || Mathf.PerlinNoise(x * 0.16f + 71, z * 0.16f + 33) < 0.44f || Mathf.Abs(x - 38) < 4.2f && Mathf.Abs(z - 33) < 4.6f) continue; add(grass[wild.Next(3)], V(x, Level(x, z, false) - 0.03f, z), W(1.15f, 2.15f)); }
            for (int i = 0; i < 110; i++) { float z = R(-26, 60), x = -59 + 2.2f * Mathf.Sin(z * 0.11f + 1) + R(-6, 6); add(rocks[rnd.Next(5)], V(x, Level(x, z, false) - 0.3f, z), R(0.5f, 1.7f)); } for (int i = 0; i < 90; i++) { float z = R(-28, 60), x = Stream(z) + (rnd.Next(3) == 0 ? 1 : -1) * R(4.4f, 7.4f); add(rocks[rnd.Next(5)], V(x, Level(x, z, z < Bank) - 0.2f, z), R(0.3f, 0.95f)); }
            // Reeds and long grass along the water, thick in some places and thin in others, and a few bushes that hang over it.
            for (int i = 0; i < 520; i++) { float z = R(-26, 60); bool west = rnd.Next(4) != 0; float x = Stream(z) + (west ? -1 : 1) * R(4.6f, 7.8f); if (Mathf.Abs(z - Lane) < 3.4f || Mathf.PerlinNoise(z * 0.16f + 4, west ? 3 : 9) < 0.36f) continue; var p = V(x, Level(x, z, z < Bank) - 0.04f, z); if (R(0, 1) < 0.86f) add(grass[rnd.Next(3)], p, R(1.1f, 2.0f)); else add(R(0, 1) < 0.5f ? bush[rnd.Next(3)] : ferns[rnd.Next(2)], p, R(0.5f, 0.9f)); }
            // On both sides of the path: brambles that somebody cut back, broken branches that all point the same way, and mushrooms along the edge. Who looks for it finds it.
            for (float z = -32.5f; z < -1; z += 1.3f) foreach (var s in new[] { -1, 1 }) { float x = Trail(z) + s * W(1.9f, 3.4f); if (x > -26.8f) x = -26.8f - W(0, 0.4f); if (Mathf.Abs(x - Trail(z)) < 1.6f) continue; float roll = W(0, 1); var p = V(x, Level(x, z, true) - 0.05f, z); if (roll < 0.5f) add(thorns[wild.Next(2)], p, W(0.6f, 1.0f)); else if (roll < 0.62f) add(saps[wild.Next(2)], p, W(0.6f, 1f)); else if (roll < 0.74f) add(sticks[wild.Next(2)], p, W(0.6f, 0.9f)); if (W(0, 1) < 0.34f) { float m = Trail(z + 0.5f) + s * W(0.75f, 1.05f); add(shrooms[wild.Next(2)], V(m, Level(m, z + 0.5f, true) - 0.01f, z + 0.5f), W(0.8f, 1.4f)); } }
            for (int i = 0; i < 130; i++) { bool west = wild.Next(2) == 0; float x = west ? W(-46.4f, -23f) : W(27f, 53.4f), z = W(3.5f, 58.5f), edge = Mathf.Min(west ? x + 47 : 54 - x, z - 2.5f); if (Mathf.Abs(z - Lane) < 3.6f || edge > 3.2f && W(0, 1) < 0.8f || (V(x, 0, z) - hill).magnitude < 8.8f) continue; add(W(0, 1) < 0.7f ? thorns[wild.Next(2)] : saps[1], V(x, Level(x, z, false) - 0.05f, z), W(0.5f, 0.95f)); }
            for (float z = -33; z < 0; z += 0.8f) foreach (var s in new[] { -1, 1 }) { float x = Trail(z) + s * R(1.0f, 3.6f); add(R(0, 1) < 0.6f ? grass[rnd.Next(3)] : ferns[rnd.Next(2)], V(x, Level(x, z, true) - 0.02f, z), R(0.9f, 1.6f)); }
        }
    }
}
