import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k){console.log('!!',f+': '+n+' times: '+a.slice(0,110));continue;}s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Editor/Outside.cs',[
[`public static class Outside
`,`public static partial class Outside
`],
[`Things(); 
`,`Things();
`,0],
[`dice = new System.Random(417); world = Body("Road world", null); var old = level; level = world; cell = 46f;
            posts.Clear(); Ground(); Land(); Things();`,`dice = new System.Random(417); world = Body("Road world", null); solids = Body("Grounds", null); var old = level; level = world; cell = 46f;
            posts.Clear(); Ground(); Land(); Earth(); Things();`],
[`Signs(); FarTrees(); }`,`Signs(); FarTrees(); Grounds(); }`],
[`dice = new System.Random(417); world = on; cell = 46f; posts.Clear(); Things(); cell = 13f; }`,`dice = new System.Random(417); world = on; solids = Body("Grounds", on); cell = 46f; posts.Clear(); Things(); cell = 13f; }`],
[`foreach (var s in new[] { -1, 1 }) Solid("Side of the street", V(-9 + s * 9f, 2, -44), V(0.5f, 5, 17)); }`,`Solid("Side of the street", V(0, 2, -44), V(0.5f, 5, 17)); Solid("Side of the street", V(-20.4f, 2, -48.1f), V(0.5f, 5, 8.8f)); Solid("Side of the street", V(-20.4f, 2, -38.6f), V(0.5f, 5, 5.2f)); }`],
[`Mathf.Max(0, Mathf.Abs(p.x + 9) - 53), dz = Mathf.Max(0, p.z - 40);`,`Mathf.Max(0, Mathf.Abs(p.x + 9) - 77), dz = Mathf.Max(0, p.z - 82);`],
[`void Wall(string look, float x, float z0, float z1, float h, float gate)
`,`void Wall(string look, float x, float z0, float z1, float h, float gate, bool ajar = false)
`],
[`Beam("wall sheet", V(x + q * 0.02f, 1.36f, gate + s * 0.98f), new Vector3(0.07f, 2.6f, 1.9f), null, 1, room); foreach (var y in new[] { 0.3f, 1.4f, 2.5f }) Beam("rust", V(x + q * 0.07f, y, gate + s * 0.98f), new Vector3(0.05f, 0.09f, 1.88f), null, 0, room); } Beam("rust", V(x + q * 0.12f, 1.25f, gate), new Vector3(0.05f, 0.1f, 1.1f), null, 0, room); }`,
 `var hinge = V(x, 0, gate + s * 1.93f); var turn = Quaternion.Euler(0, (s < 0 ? 0 : 180) + (ajar && s < 0 ? -58 : 0), 0); Vector3 L(float o, float y) => hinge + turn * V(o * q * -s, y, 0.95f); Beam("wall sheet", L(0.02f, 1.36f), new Vector3(0.07f, 2.6f, 1.9f), turn, 1, room); foreach (var y in new[] { 0.3f, 1.4f, 2.5f }) Beam("rust", L(0.07f, y), new Vector3(0.05f, 0.09f, 1.88f), turn, 0, room); } if (!ajar) Beam("rust", V(x + q * 0.12f, 1.25f, gate), new Vector3(0.05f, 0.1f, 1.1f), null, 0, room); }`],
[`Wall("wall brick", -20.4f, -48.2f, -36.2f, 3.5f, -42.6f);`,`Wall("wall brick", -20.4f, -48.2f, -36.2f, 3.5f, -42.6f, true);`],
[`Wall(-86, -24.4f, 3.4f, "wall old brick");`,`Wall(-86, -31.2f, 3.4f, "wall old brick"); Wall(-28.2f, -24.4f, 3.4f, "wall old brick");`],
[`Three(Mat("wall brick"), V(x, y, z0), V(x + w, y, z0), V(x, y + up, z0), Vector3.back, room);`,`Three(Mat("wall brick"), V(x, y, z0), V(x + w, y, z0), V(x, y + up, z0), Vector3.back, room); Three(Mat("wall brick"), V(x, y, z1), V(x + w, y, z1), V(x, y + up, z1), Vector3.forward, room);`],
[`var t = Body("Lamp posts", world); Save(`,`GroundLamps(); var t = Body("Lamp posts", world); Save(`],
[`var sorted = list.OrderBy(q => q.s).ToList();`,`Grow((kind, p, size) => list.Add((Road.Length + p.z - Road.Gate.z, new Vector4(p.x, p.y, p.z, D(0, 360)), size, (byte)kind)), firs, grass, ferns, bush, herbs, rocks); var sorted = list.OrderBy(q => q.s).ToList();`],
[`int pieces = Mathf.CeilToInt((Road.Length - w.from) / Woods.Piece) + 2;`,`int pieces = Mathf.CeilToInt((Road.Length + 160 - w.from) / Woods.Piece) + 2;`],
]);
edit('Editor/Shell.cs',[[`Mathf.Abs(0)`,``,0],[`? 0.4f : 0.19f, back`,`? 0.3f : 0.19f, back`]]);
edit('Editor/Factory.cs',[[`Moon(); Fills(); Probes(); Volumes(); Works.Build(); Outside.Build(); Say("road, forest and industrial area"); Say("doors, items and people");`,`Moon(); Fills(); Probes(); Volumes(); Outside.Build(); Say("road, forest and the grounds"); Works.Build(); Say("doors, items and people");`]]);
edit('Editor/Art.cs',[[`{ "merry light",`,`{ "felt pink", T("curly_teddy_natural", 0.9f, "b0706e") }, { "felt yellow", T("curly_teddy_natural", 0.9f, "c49a26") }, { "felt blue", T("curly_teddy_natural", 0.9f, "3f6c86") }, { "felt green", T("curly_teddy_natural", 0.9f, "4c7446") }, { "felt white", T("curly_teddy_natural", 0.9f, "b9b2a4") }, { "merry light",`]]);
fs.writeFileSync(d+'Editor/Grounds.cs',`using System;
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
        static Bounds Set(string n, float x, float z, float yaw = 0, float y = 0, float size = 1, bool solid = true) { var b = Put(n, V(x, y, z), yaw, size); if (solid) Block(n, b.center, b.size * 0.86f); return b; }
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

        // ---------- the land ----------

        const float Bank = 2.5f, Lane = 55f;
        static float Ravine(float x, float z) => 9.5f * (1 - S(2.2f, 7.2f, Mathf.Abs(x + 59 - 2.2f * Mathf.Sin(z * 0.11f + 1)))) * (1 - S(58, 64, z)) * S(-35, -24, z);
        static float River(float x, float z) => 2.8f * (1 - S(4.5f, 8.5f, Mathf.Abs(x - 66 - 1.6f * Mathf.Sin(z * 0.09f)))) * (1 - S(58, 64, z));
        /// <summary>How high the ground is. South of the bank it is a step higher, so whoever comes over the hidden path cannot go back.</summary>
        static float Level(float x, float z, bool south)
        {
            float wild = Wild(x, z, south), y = -0.03f - 0.05f * Mathf.PerlinNoise(x * 0.31f + 60, z * 0.31f + 60) + wild * 0.5f * (Mathf.PerlinNoise(x * 0.16f + 9, z * 0.16f + 70) - 0.45f); y -= Ravine(x, z) + River(x, z); y += 4.4f * (1 - S(3.2f, 8.5f, Mathf.Abs(z - 69)));
            if (south && x < -21.9f) y += 1.72f * S(-34, -15, z) * S(-51, -46, x); return y;
        }
        /// <summary>1 in the forest, 0 where trucks drove.</summary>
        static float Wild(float x, float z, bool south) { float w = Mathf.Max(Mathf.Max(1 - S(-53, -48, x), S(55, 59, x)), S(59, 63, z)); if (south) w = Mathf.Max(w, x < 0 ? 1 - S(-35, -31, z) : S(26, 29, x)); if (south && x < 0) w = Mathf.Min(1, Mathf.Max(w, S(-34, -30, z))) * S(0.7f, 2.2f, Mathf.Abs(x - Trail(z))); return w; }
        /// <summary>The hidden path: from the hole in the wall to the hole in the fence.</summary>
        static float Trail(float z) => -30.2f - 1.4f * Mathf.Sin((z + 36) * 0.17f);

        /// <summary>The ground behind the factory in one fine piece.</summary>
        static void Earth()
        {
            string path = Root + "/Prefabs/Grounds.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Grounds" }, path); var xs = Enumerable.Range(0, 80).Select(i => -88f + i * 2).ToList(); var zs = Enumerable.Range(0, 61).Select(i => -36f + i * 2).Concat(new[] { Bank, Lane }).OrderBy(z => z).ToList(); var m = Skin();
            var under = new[] { new Rect(-24, -36, 30, 15), new Rect(-22, -21, 48, 50), new Rect(-12, 29, 34, 20) }; bool Under(float a, float b, float c, float e) => under.Any(r => a >= r.xMin - 0.01f && b <= r.xMax + 0.01f && c >= r.yMin - 0.01f && e <= r.yMax + 0.01f);
            for (int part = 0; part < 4; part++)
            {
                var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var tri = new List<int>();
                for (int i = part * 20; i < Mathf.Min(part * 20 + 20, xs.Count - 1); i++) for (int k = 0; k + 1 < zs.Count; k++)
                {
                    if (Under(xs[i], xs[i + 1], zs[k], zs[k + 1])) continue; float mid = (zs[k] + zs[k + 1]) / 2; bool south = mid < Bank; float way = mid < Lane ? -1 : 1; int q = v.Count;
                    foreach (var (x, z) in new[] { (xs[i], zs[k]), (xs[i], zs[k + 1]), (xs[i + 1], zs[k]), (xs[i + 1], zs[k + 1]) })
                    {
                        v.Add(V(x, Level(x, z, south), z)); var dx = V(0.6f, Level(x + 0.3f, z, south) - Level(x - 0.3f, z, south), 0); var dz = V(0, Level(x, z + 0.3f, south) - Level(x, z - 0.3f, south), 0.6f); n.Add(Vector3.Cross(dz, dx).normalized); var r = dx.normalized; t.Add(new Vector4(r.x, r.y, r.z, -1));
                        // How far from the old lane, and whether trucks or trees own the ground: the road's own surface reads both.
                        float off = 24 * Mathf.Clamp01(Ravine(x, z) + River(x, z)) + 24 * S(6, 12, Mathf.Abs(z - Lane)); uv.Add(new Vector2(way * (Mathf.Abs(z - Lane) + off), Mathf.Lerp(900 + x * 0.5f, 640, Wild(x, z, south))));
                    }
                    tri.AddRange(new[] { q, q + 1, q + 2, q + 2, q + 1, q + 3 });
                }
                var mesh = new Mesh { name = "Grounds " + part }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path);
                var g = Body(mesh.name, world.Find("Ground") ?? world).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh; var draw = g.AddComponent<MeshRenderer>(); draw.sharedMaterial = m; draw.shadowCastingMode = ShadowCastingMode.Off; Body("Floor of the grounds", solids).gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            }
        }

        // ---------- the back of the factory ----------

        /// <summary>One outer wall with its doors. Line is where the room ends, way is the side it looks to.</summary>
        static void Outer(string look, bool alongX, float line, int way, float a, float b, float y0, float y1, bool dressed, params (float at, float w, float y, float h)[] holes)
        { using var track_ = Track("house back");
            float face = line + way * 0.25f; Vector3 P(float u, float y, float off = 0) => alongX ? V(u, y, face + way * off) : V(face + way * off, y, u); Vector3 Size(float along, float up, float deep) => alongX ? V(along, up, deep) : V(deep, up, along); var right = alongX ? Vector3.right * -way : Vector3.forward * way; var room = P((a + b) / 2, (y0 + y1) / 2, 2);
            var cuts = new List<float> { a, b }; foreach (var g in holes) { cuts.Add(g.at - g.w / 2); cuts.Add(g.at + g.w / 2); } cuts.Sort();
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float c = (cuts[i] + cuts[i + 1]) / 2, w = cuts[i + 1] - cuts[i], y = y0; if (w < 0.01f) continue; void Bit(float v0, float v1) { if (v1 - v0 > 0.01f) Face(Mat(look), P(c, (v0 + v1) / 2), right * w, Vector3.up * (v1 - v0), room, 2); }
                foreach (var g in holes.Where(g => Mathf.Abs(g.at - c) < g.w / 2)) { Bit(y, g.y); y = g.y + g.h; } Bit(y, y1);
            }
            foreach (var g in holes) { foreach (var s in new[] { -1, 1 }) Beam("wall slab", P(g.at + s * (g.w / 2 + 0.08f), g.y + g.h / 2, -0.02f), Size(0.24f, g.h + 0.02f, 0.2f), null, 1, room); Beam("wall slab", P(g.at, g.y + g.h + 0.11f, -0.01f), Size(g.w + 0.5f, 0.24f, 0.24f), null, 1, room); }
            Beam("wall slab", P((a + b) / 2, y1 - 0.04f, 0.04f), Size(b - a + 0.2f, 0.2f, 0.3f), null, 1, room); if (!dressed) return; var rnd = new System.Random((int)(line * 7 + a * 3 + 1000)); int n = Mathf.Max(1, Mathf.RoundToInt((b - a) / 4.4f)); float bay = (b - a) / n;
            for (int i = 0; i <= n; i++) { float u = a + i * bay; if (!holes.Any(g => Mathf.Abs(g.at - u) < g.w / 2 + 0.5f)) Beam(look, P(u, (y0 + y1) / 2, 0.06f), Size(0.46f, y1 - y0, 0.2f), null, 1, room); }
            for (int i = 0; i < n; i++) { float u = a + (i + 0.5f) * bay; float low = Mathf.Max(y0 + 1.5f, 1.7f), high = Mathf.Min(y1 - 0.8f, low + 2.1f); if (high - low < 0.8f) continue; if (!holes.Any(g => Mathf.Abs(g.at - u) < g.w / 2 + bay * 0.42f)) Window(P(u, (low + high) / 2, 0.01f), alongX ? Vector3.forward * way : Vector3.right * way, bay * 0.56f, high - low, rnd.NextDouble() < 0.5 ? 2 : rnd.NextDouble() < 0.5 ? 1 : 0, room, rnd); if (y1 - high > 3.4f) Window(P(u, high + 2.2f, 0.01f), alongX ? Vector3.forward * way : Vector3.right * way, bay * 0.56f, 1.7f, 1, room, rnd); }
        }

        static void Back()
        {
            const string red = "wall brick", old = "wall old brick"; const float up = 7.9f, tall = 9.8f;
            // West, from the street to the stage.
            Outer(red, false, -24.4f, -1, -21.1f, -11.4f, 1, 10.4f, true); Outer(red, true, -11.4f, 1, -24.65f, -22.2f, 0, 10.4f, false); Outer(red, true, -11.4f, 1, -22.2f, 13.5f, 7.6f, 10.4f, false);
            Outer(old, false, -22, -1, -11.4f, 9.2f, 0, up, true); Outer(old, true, 9, 1, -22.2f, 12, 4.2f, up, false);
            Outer(old, false, -22, -1, 9, 27.2f, 0, 4.2f, true, (16.5f, 1.2f, 0, 2.2f)); Outer(old, true, 27, 1, -22.25f, -12.1f, 0, 3.9f, false);
            Outer("wall corrugated", false, -15, -1, 9.2f, 32.2f, 3.9f, 7.3f, false); Outer("wall corrugated", true, 32, 1, -15.25f, -12.1f, 3.9f, 7.3f, false); Face(Mat("board"), V(-13.7f, 3.86f, 29.7f), V(3.2f, 0, 0), V(0, 0, -5.2f), V(-13.7f, 2, 29.7f)); foreach (var x in new[] { -15f, -12.6f }) foreach (var z in new[] { 29.4f, 32f }) { Girder("girder", V(x, -0.1f, z), V(x, 3.86f, z), 0.2f, 0.18f); Block("Post", V(x, 1.9f, z), V(0.24f, 4, 0.24f)); } foreach (var z in new[] { 29.4f, 32f }) Girder("girder", V(-15.2f, 3.74f, z), V(-12.2f, 3.74f, z), 0.24f, 0.16f);
            Outer(red, false, -12, -1, 27.2f, 49.25f, 0, tall, true, (35, 1.2f, 0, 2.2f)); Outer(red, true, 29, -1, -12, 12, 7.4f, tall, false);
            // North and east.
            Outer(red, true, 49, 1, -12.25f, 12.2f, 0, tall, true); Outer(red, false, 12, 1, 29, 49.2f, 6.5f, tall, false); Outer("wall corrugated", true, 49, 1, 12.2f, 22.25f, 0, 6.6f, true); Outer("wall corrugated", false, 22, 1, 29, 49.25f, 0, 6.6f, true, (45.5f, 2.4f, 0, 3.2f));
            Outer(old, true, 29, 1, 22, 26.25f, 0, 6.1f, false); Outer(old, false, 26, 1, 13, 29.25f, 0, 6.1f, true, (17.5f, 1.2f, 0, 2.2f)); Outer(old, false, 26, 1, -3, 13, 0, 6.6f, true); Outer(old, false, 27.8f, 1, -17.2f, -3, 0, 9.5f, true); Outer(old, true, -3, 1, 26, 28.05f, 0, 9.5f, false); Outer(old, true, -3, 1, 13, 26, 6.4f, 9.5f, false);
            foreach (var (at, size) in new[] { (V(-22.1f, 2, 6), V(0.4f, 5, 6)), (V(-23.2f, 2, -4), V(2.6f, 7, 14)), (V(26.2f, 2, -2), V(0.5f, 5, 30)), (V(27, 2, -10), V(2.4f, 5, 14.6f)) }) Block("Wall", at, size);
            foreach (var (x, z, h) in new[] { (-22.42f, 11.2f, 4f), (-22.42f, 24.6f, 4f), (-12.42f, 47.6f, 9.4f), (22.42f, 31f, 6.3f), (26.42f, 27.6f, 5.9f) }) { Tube("rust", new[] { V(x, 0, z), V(x, h, z) }, 0.07f, 8, 0); for (float y = 0.8f; y < h; y += 2.2f) Beam("rust", V(x, y, z), V(0.2f, 0.06f, 0.2f), null, 0); }
            foreach (var (room, x, z, yaw) in new[] { ("Laundry", -22.29f, 18f, 270f), ("Theater", -12.29f, 36.5f, 270f), ("Backstage", 22.29f, 43.4f, 90f), ("Heads", 26.29f, 19f, 90f) }) { var q = Quaternion.Euler(0, yaw, 0); var c = V(x, 1.9f, z); Beam("iron", c + q * V(0, 0, 0.012f), V(1.1f, 0.4f, 0.03f), q, 0); Face(Mat("Room_" + room), c + q * V(0, 0, 0.032f), q * V(-1.04f, 0, 0), V(0, 0.347f, 0), c, 0, true); }
        }

        // ---------- what closes the grounds off ----------

        static void Bounds_()
        {
            // The bank in the south with the fence on top. Somebody cut a hole in it.
            Beam("wall concrete", V(-34.6f, 0.72f, Bank), V(25, 2.0f, 0.42f)); Block("Wall", V(-34.6f, 0.72f, Bank), V(25, 2.0f, 0.42f)); Lift_(() => { Fence(V(-47, 1.72f, Bank), V(-32.2f, 1.72f, Bank)); Fence(V(-29.9f, 1.72f, Bank), V(-22.4f, 1.72f, Bank)); }); Block("Fence", V(-39.6f, 3.2f, Bank), V(14.8f, 3, 0.3f)); Block("Fence", V(-26.1f, 3.2f, Bank), V(7.6f, 3, 0.3f));
            Fence(V(-47, 0, Bank), V(-47, 0, 51)); Block("Fence", V(-47, 1.5f, 27), V(0.3f, 4, 49)); Fence(V(-47, 0, 59.4f), V(54, 0, 59.4f)); Block("Fence", V(3.5f, 1.5f, 59.4f), V(102, 4, 0.3f)); Fence(V(54, 0, 51), V(54, 0, Bank)); Block("Fence", V(54, 1.5f, 27), V(0.3f, 4, 49)); Fence(V(54, 0, Bank), V(26.6f, 0, Bank)); Block("Fence", V(40, 1.5f, Bank), V(28, 4, 0.3f));
            // The lane ends at both sides: in the west the bridge is gone, in the east it is under water.
            foreach (var (x, way) in new[] { (-48.5f, -1), (55.4f, 1) }) { foreach (var z in new[] { 52.6f, 55f, 57.4f }) Put("concrete_road_barrier", V(x, Level(x, z, false), z), 90 + z * 7 % 9); Block("Barrier", V(x, 1.5f, 55), V(0.7f, 4, 8.6f)); foreach (var z in new[] { 51.4f, 58.6f }) { Girder("rust", V(x + way * 1.2f, -0.6f, z), V(x + way * 5.6f, 0.1f, z + way * 0.3f), 0.5f, 0.2f); } for (int i = 0; i < 6; i++) Beam("board", V(x + way * (1.6f + i * 0.62f), 0.02f - i * i * 0.022f, 55 + (i % 3 - 1) * 0.3f), V(0.5f, 0.07f, 6.6f - i * 0.6f), Quaternion.Euler(0, i * 5 - 9, way * i * -2.4f)); }
            // Water in the east, stones and fog in the west.
            Face(Mat("water"), V(66, -1.55f, 14), V(22, 0, 0), V(0, 0, 100), V(66, 0, 14), 0);
            // The railway on its bank, with a train that has not moved for years.
            for (float x = -88; x < 70; x += 8) foreach (var s in new[] { -0.72f, 0.72f }) Beam("rail", V(x + 4, 4.55f, 69 + s), V(8, 0.14f, 0.07f), null, 0); for (float x = -87; x < 70; x += 1.1f) Beam("board", V(x, 4.42f, 69), V(0.26f, 0.14f, 2.5f), null, 0);
            int k = 0; for (float x = -30; x < 34; x += 7.4f, k++) { if (k == 5) continue; if (k % 3 != 2) Container(V(x, 5.5f, 69), 90, new[] { "band red", "band green", "rust", "band blue" }[k % 4]); Beam("iron", V(x, 5.36f, 69), V(6.9f, 0.26f, 2.4f)); foreach (var a in new[] { -2.3f, -1.4f, 1.4f, 2.3f }) foreach (var s in new[] { -0.74f, 0.74f }) Lathe("iron", V(x + a, 5.05f, 69 + s), Vector3.forward, Line(-0.05f, 0, -0.05f, 0.42f, 0.05f, 0.42f, 0.05f, 0), 14, 0); }
            // The way from the street: a yard full of rubbish, a hole in the wall and a trodden path.
            Block("Wall", V(-31.8f, 1.5f, -48.1f), V(24, 4, 0.4f)); Block("Wall", V(-43.4f, 1.5f, -42), V(0.6f, 4, 13)); Block("Wall", V(-37.4f, 1.6f, -36.15f), V(12.4f, 3.4f, 0.4f)); Block("Wall", V(-25.8f, 1.6f, -36.15f), V(4.8f, 3.4f, 0.4f)); Container(V(-41.4f, 0, -43.4f), 4, "band blue"); Container(V(-39.2f, 0, -38.2f), 96, "rust"); Block("Container", V(-41.4f, 1.3f, -43.4f), V(2.5f, 2.6f, 6)); Block("Container", V(-39.2f, 1.3f, -38.2f), V(6.1f, 2.6f, 2.6f)); Set("trashbag", -22.4f, -46.8f, 20); Set("metal_trash_can", -24.6f, -47.2f, 180); Set("old_tyre", -26.6f, -37f, 60); Set("wooden_crate_02", -33.4f, -46.9f, 80);
            Heap("wall old brick", V(-30.9f, 0, -36.8f), 0.9f, 0.34f, 46, 0.17f, 5); Heap("wall old brick", V(-28.4f, 0, -35.5f), 0.8f, 0.4f, 40, 0.17f, 9); Beam("wall old brick", V(-31.3f, 0.7f, -36.1f), V(0.5f, 1.4f, 0.4f), Quaternion.Euler(0, 0, 9)); Beam("wall old brick", V(-28.1f, 0.5f, -36.1f), V(0.5f, 1.0f, 0.4f), Quaternion.Euler(0, 4, -12));
            Block("Trees", V(-41, 3, -17), V(0.6f, 7, 39)); Block("Trees", V(-24.9f, 3, -17), V(0.6f, 7, 39)); for (float z = -31; z < -2; z += 5.2f) { float x = -40.4f + Mathf.Sin(z) * 0.4f; Tube("rust", new[] { V(x, Level(x, z, true) - 0.2f, z), V(x + 0.1f, Level(x, z, true) + 1.7f, z + 0.1f) }, 0.03f, 6, 0); }
        }
        /// <summary>A fence draws from the ground up. This only names what stands on the bank.</summary>
        static void Lift_(Action draw) { using (Track("fence")) draw(); }

        // ---------- mascots ----------

        static readonly string[] furs = { "merry", "felt white", "felt pink", "fur black", "felt yellow", "felt blue", "felt green", "fur gray" };
        /// <summary>A mascot head from the outside bin. Kinds: bear, rabbit, pig, cat, duck, clown, frog, wolf.</summary>
        static void Mascot(int kind, Vector3 at, Quaternion q, float s, int fine = 14)
        { using var track_ = Track("mascot head");
            kind = ((kind % 8) + 8) % 8; string fur = furs[kind]; Vector3 P(float x, float y, float z) => at + q * (V(x, y, z) * s); void B(string look, float x, float y, float z, float w, float h, float d, int n, Quaternion? t = null) => Ball(look, P(x, y, z), V(w, h, d) * s, n, Mathf.Max(5, n * 2 / 3), null, q * (t ?? Quaternion.identity)); int low = Mathf.Max(8, fine * 2 / 3);
            B(fur, 0, 0, 0, 1, 0.92f, 0.94f, fine); foreach (var e in new[] { -1, 1 }) { B("bone", e * 0.2f, 0.12f, 0.4f, 0.24f, 0.28f, 0.14f, low); B("black", e * 0.19f, 0.11f, 0.455f, 0.11f, 0.13f, 0.07f, 8); }
            if (kind == 4) { B("cloth red", 0, -0.12f, 0.5f, 0.5f, 0.12f, 0.5f, low); B("cloth red", 0, -0.2f, 0.46f, 0.42f, 0.08f, 0.4f, 8); } else { B(kind == 2 ? "felt pink" : "merry light", 0, -0.14f, 0.38f, 0.46f, 0.36f, 0.34f, low); B(kind == 5 || kind == 0 ? "cloth red" : "black", 0, -0.03f, 0.56f, kind == 5 ? 0.24f : 0.15f, kind == 5 ? 0.24f : 0.11f, kind == 5 ? 0.22f : 0.1f, 8); for (int i = -2; i <= 2; i++) Beam("bone", P(i * 0.075f, -0.235f + Mathf.Abs(i) * 0.012f, 0.53f - Mathf.Abs(i) * 0.025f), V(0.06f, 0.09f, 0.04f) * s, q * Quaternion.Euler(0, i * 9, 0), 0); }
            foreach (var e in new[] { -1, 1 }) switch (kind)
            {
                case 0: case 7: B(fur, e * 0.38f, 0.38f, 0, 0.32f, 0.32f, 0.14f, low); break; case 1: B(fur, e * 0.2f, 0.74f, -0.04f, 0.2f, 0.74f, 0.12f, low, Quaternion.Euler(0, 0, -e * 12)); break; case 2: B(fur, e * 0.36f, 0.4f, 0.1f, 0.26f, 0.22f, 0.1f, 8, Quaternion.Euler(30, 0, -e * 30)); break;
                case 3: Lathe(fur, P(e * 0.27f, 0.3f, 0), q * V(e * 0.25f, 1, 0), new[] { new Vector2(0, 0.16f * s), new Vector2(0.34f * s, 0) }, 8); break; case 5: B("felt green", e * 0.48f, 0.16f, -0.08f, 0.36f, 0.4f, 0.4f, low); break; case 6: B(fur, e * 0.24f, 0.4f, 0.12f, 0.3f, 0.3f, 0.3f, low); break;
            }
        }

        // ---------- the scrapyard ----------

        static readonly Vector3 hill = new Vector3(-36, 0, 31), exit = new Vector3(-22, 1.6f, 16.5f);
        static void Scrapyard()
        {
            // The hill. All of them look at the door.
            Ball("hessian dark", hill + V(0, -0.9f, 0), V(16, 10.4f, 14), 26, 16, u => u.y < -0.05f); var rnd = new System.Random(31); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); int i = 0;
            foreach (var (ring, count, size) in new[] { (0.97f, 19, 1.35f), (0.8f, 15, 1.5f), (0.58f, 10, 1.45f), (0.32f, 5, 1.6f) }) for (int k = 0; k < count; k++, i++) { float a = (k + R(-0.2f, 0.2f)) * Mathf.PI * 2 / count + ring * 9, r = ring + R(-0.04f, 0.04f), s = size * R(0.72f, 1.22f); var p = hill + V(Mathf.Cos(a) * 8 * r, -0.9f + 5.2f * Mathf.Sqrt(Mathf.Max(0, 1 - r * r)) + s * 0.24f, Mathf.Sin(a) * 7 * r); p.y = Mathf.Max(p.y, s * 0.42f); var look = Quaternion.LookRotation(exit + V(0, 0.5f, 0) - p) * Quaternion.Euler(R(-12, 12), R(-16, 16), R(-28, 28)); Mascot(i * 5 + k, p, look, s, s > 1.5f ? 16 : 12); }
            Mascot(0, hill + V(0.2f, 5.0f, 0), Quaternion.LookRotation(exit - hill - V(0, 4, 0)) * Quaternion.Euler(0, 4, 8), 2.7f, 26); var was = level; level = solids; SolidBall("Hill of heads", hill + V(0, -0.9f, 0), V(17.2f, 11.4f, 15.2f), 24, 14, null, Quaternion.identity); level = was;
            // The crane that made it.
            var c = V(-26.8f, 0, 43.6f); foreach (var x in new[] { -0.55f, 0.55f }) foreach (var z in new[] { -0.55f, 0.55f }) Beam("yellow", c + V(x, 5.5f, z), V(0.12f, 11, 0.12f)); for (int k = 0; k < 9; k++) { float y = 0.6f + k * 1.2f; foreach (var s in new[] { -0.55f, 0.55f }) { Tube("yellow", new[] { c + V(-0.55f, y, s), c + V(0.55f, y + 1.1f, s) }, 0.035f, 5, 0); Tube("yellow", new[] { c + V(s, y + 1.1f, -0.55f), c + V(s, y, 0.55f) }, 0.035f, 5, 0); } } Beam("wall concrete", c + V(0, 0.2f, 0), V(2.2f, 0.6f, 2.2f)); Block("Crane", c + V(0, 2, 0), V(2f, 5, 2f));
            var jib = (hill - c); jib.y = 0; jib.Normalize(); var turn = Quaternion.LookRotation(jib); foreach (var x in new[] { -0.4f, 0.4f }) Beam("yellow", c + turn * V(x, 11f, 2.6f), V(0.1f, 0.12f, 12.4f), turn); Beam("yellow", c + turn * V(0, 11.8f, 2.4f), V(0.1f, 0.1f, 11.6f), turn); for (int k = 0; k < 10; k++) foreach (var x in new[] { -0.4f, 0.4f }) Tube("yellow", new[] { c + turn * V(x, 11, -3.2f + k * 1.16f), c + turn * V(0, 11.8f, -2.6f + k * 1.16f) }, 0.028f, 5, 0); Beam("wall concrete", c + turn * V(0, 10.7f, -3f), V(1, 0.9f, 1.1f), turn); Beam("wall sheet", c + V(0, 10.1f, 0), V(1.6f, 1.3f, 1.6f), turn);
            var hook = c + turn * V(0, 0, 7.4f); Tube("cable", new[] { hook + V(0, 11, 0), hook + V(0, 8.7f, 0) }, 0.03f, 6, 0); for (int k = 0; k < 4; k++) { var q = Quaternion.Euler(0, k * 90, 0); Tube("iron", new[] { hook + V(0, 8.7f, 0), hook + V(0, 8.4f, 0) + q * V(0.75f, 0, 0), hook + V(0, 7.6f, 0) + q * V(0.8f, 0, 0), hook + V(0, 7.0f, 0) + q * V(0.45f, 0, 0) }, 0.05f, 7, 0.2f); } Mascot(5, hook + V(0, 7.7f, 0), Quaternion.LookRotation(exit - hook - V(0, 5, 0)), 1.4f, 18);
            // Racks, containers and rubbish along the fence.
            Container(V(-44.6f, 0, 12), 3, "band green"); Block("Container", V(-44.6f, 1.3f, 12), V(2.6f, 2.6f, 6.1f)); Container(V(-43.8f, 0, 45.6f), 84, "rust"); Block("Container", V(-43.8f, 1.3f, 45.6f), V(6.1f, 2.6f, 2.8f)); foreach (var (x, z, yaw, seed) in new[] { (-39.6f, 14.6f, 0f, 1), (-33.4f, 41.6f, 90f, 4) }) { var q = Quaternion.Euler(0, yaw, 0); foreach (var y in new[] { 0.35f, 1.35f }) { Beam("board", V(x, y, z) + q * V(0, 0, 0), V(4.4f, 0.06f, 0.8f), q); for (int k = 0; k < 4; k++) if ((k + seed + (y > 1 ? 2 : 0)) % 4 != 0) Mascot(k + seed + (y > 1 ? 3 : 0), V(x, y + 0.36f, z) + q * V(-1.6f + k * 1.07f, 0, 0), Quaternion.LookRotation(exit - V(x, y + 0.2f, z)) * Quaternion.Euler(0, R(-20, 20), R(-10, 10)), 0.74f, 12); } foreach (var a in new[] { -2.15f, 0, 2.15f }) foreach (var b in new[] { -0.36f, 0.36f }) Beam("board", V(x, 1, z) + q * V(a, 0, b), V(0.08f, 2, 0.08f), q); Block("Rack", V(x, 1, z), V(4.4f, 2, 0.8f), q); }
            Set("old_tyre", -30.5f, 21.6f, 30); Set("Barrel_01", -23.6f, 12.4f, 0); Set("Barrel_02", -24.3f, 11.7f, 50); Set("barrel_03", -23.2f, 25.8f, 20); Set("wooden_crate_02", -24f, 23.4f, 86); Set("trashbag", -23.4f, 8.8f, 0); Set("trashbag", -24.1f, 8.2f, 80); Set("hand_truck", -23.5f, 20.6f, 280); Set("old_drill_press", -25.4f, 40.4f, 30); Set("industrial_storage_cart", -14.2f, 40.6f, 88); Set("wheelchair_01", -13.8f, 44.6f, 130); Set("concrete_road_barrier_02", -27.6f, 50.2f, 4);
            foreach (var (x, z, s, kd) in new[] { (-27.4f, 26.2f, 1.1f, 2), (-41.2f, 21f, 0.95f, 6), (-30.6f, 39.4f, 1.0f, 3), (-24.6f, 33.6f, 0.9f, 1), (-17.4f, 45.2f, 1.15f, 0), (-44.8f, 38.4f, 1.2f, 7) }) { Mascot(kd, V(x, s * 0.42f, z), Quaternion.LookRotation(exit + V(0, -1, 0) - V(x, 0.4f, z)) * Quaternion.Euler(0, 0, R(-24, 24)), s, 16); Block("Head", V(x, s * 0.42f, z), V(s, s, s) * 0.8f); }
            // Gerald. Somebody has to stand out here.
            var g = V(-38.6f, 0, 8.2f); Beam("board", g + V(0, 1.1f, 0), V(0.09f, 2.4f, 0.09f)); Beam("board", g + V(0, 1.72f, 0), V(1.7f, 0.08f, 0.08f)); Put("SuitGoat_Hung", g + V(0, 0.32f, 0.12f), 62, 1); Block("Gerald", g + V(0, 1.1f, 0), V(0.7f, 2.2f, 0.6f));
        }

        // ---------- the parade floats ----------

        /// <summary>The wagon under every float: a deck, wheels and a skirt that has lost some of its cloth.</summary>
        static Quaternion Wagon(Vector3 at, float yaw, float w, float L, string cloth)
        {
            var q = Quaternion.Euler(0, yaw, 0); Vector3 P(float x, float y, float z) => at + q * V(x, y, z); Beam("floor wood", P(0, 0.8f, 0), V(w, 0.12f, L), q); foreach (var x in new[] { -w / 2 + 0.3f, w / 2 - 0.3f }) { Beam("iron", P(x, 0.66f, 0), V(0.1f, 0.16f, L), q); foreach (var z in new[] { -L * 0.33f, L * 0.33f }) Lathe("rubber", P(x, 0.34f, z), q * Vector3.right, Line(-0.1f, 0, -0.1f, 0.3f, -0.07f, 0.35f, 0.07f, 0.35f, 0.1f, 0.3f, 0.1f, 0), 18); }
            foreach (var x in new[] { -1, 1 }) for (int i = 0; i < 4; i++) if ((i * 3 + (int)Mathf.Abs(at.x) + x) % 5 != 0) Shell.Drape(cloth, P(x * (w / 2 + 0.03f), 0, -L / 2 + i * L / 4), P(x * (w / 2 + 0.03f), 0, -L / 2 + (i + 1) * L / 4), at.y + 0.12f, at.y + 0.82f, 0.24f, 0.04f); foreach (var z in new[] { -1, 1 }) Shell.Drape(cloth, P(-w / 2, 0, z * (L / 2 + 0.03f)), P(w / 2, 0, z * (L / 2 + 0.03f)), at.y + 0.14f, at.y + 0.82f, 0.24f, 0.04f);
            Tube("rust", new[] { P(0, 0.5f, L / 2), P(0, 0.42f, L / 2 + 1.5f) }, 0.05f, 7, 0); Block("Wagon", at + V(0, 0.43f, 0), V(w, 0.86f, L), q); return q;
        }
        static void Floats()
        {
            // The cake.
            { var c = V(38, 0, 33); var q = Wagon(c, 14, 3.8f, 5.4f, "cloth red"); float y = 0.86f; foreach (var (r, h, look) in new[] { (1.75f, 1.15f, "felt pink"), (1.25f, 1.0f, "felt white"), (0.75f, 0.85f, "felt pink") }) { Lathe(look, c + V(0, y, 0), Vector3.up, Line(0, r, h - 0.08f, r, h, r - 0.08f, h, 0), 32); var ring = new List<Vector3>(); for (int i = 0; i <= 48; i++) { float a = i * Mathf.PI * 2 / 48; ring.Add(c + V(Mathf.Cos(a) * r, y + h - 0.1f - (i % 4 == 0 ? 0.16f : 0), Mathf.Sin(a) * r)); } Tube("bone", ring, 0.1f, 8, 0.05f); y += h; } Tube("cloth red", new[] { c + V(0, y, 0), c + V(0, y + 0.9f, 0) }, 0.11f, 12, 0); Ball("reflector", c + V(0, y + 1.08f, 0), V(0.2f, 0.36f, 0.2f), 12, 8); Block("Cake", c + V(0, 2.2f, 0), V(2.6f, 3, 2.6f), q); }
            // The duck. It is hollow, and one side is open.
            { var c = V(45, 0, 15); var q = Wagon(c, -24, 3.6f, 5.6f, "cloth blue"); Vector3 P(float x, float y, float z) => c + q * V(x, y, z); bool Hole(Vector3 u) => u.x < -0.5f && Mathf.Abs(u.z) < 0.4f && u.y < 0.5f || u.y < -0.62f; Ball("felt yellow", P(0, 2.05f, -0.3f), V(3.1f, 2.9f, 4.3f), 40, 28, Hole, q); Ball("hessian dark", P(0, 2.05f, -0.3f), V(3.0f, 2.8f, 4.2f), 30, 20, Hole, q, true, 0); Ball("felt yellow", P(0, 3.9f, 1.2f), V(1.9f, 1.8f, 1.9f), 30, 20); Ball("cloth red", P(0, 3.7f, 2.3f), V(1.05f, 0.24f, 1.1f), 18, 10, null, q); Ball("cloth red", P(0, 3.5f, 2.2f), V(0.9f, 0.16f, 0.9f), 16, 8, null, q * Quaternion.Euler(12, 0, 0)); foreach (var e in new[] { -1, 1 }) { Ball("bone", P(e * 0.52f, 4.2f, 1.86f), V(0.42f, 0.48f, 0.3f), 16, 10, null, q); Ball("black", P(e * 0.54f, 4.2f, 1.99f), V(0.2f, 0.24f, 0.14f), 12, 8, null, q); } Ball("felt yellow", P(0, 2.7f, -2.5f), V(1.1f, 0.6f, 1.5f), 16, 10, null, q * Quaternion.Euler(38, 0, 0)); var was = level; level = solids; SolidBall("Duck", P(0, 2.05f, -0.3f), V(3.1f, 2.9f, 4.3f), 22, 14, Hole, q); level = was; Block("Step", P(-2.1f, 0.2f, -0.3f), V(0.7f, 0.4f, 1.3f), q); Beam("board", P(-2.1f, 0.2f, -0.3f), V(0.7f, 0.4f, 1.3f), q); }
            // The moon.
            { var c = V(32, 0, 12); var q = Wagon(c, 32, 3f, 4.6f, "cloth green"); for (int i = 0; i <= 14; i++) { float t = i / 14f, a = Mathf.Lerp(-128, 128, t) * Mathf.Deg2Rad, r = 0.12f + 0.62f * Mathf.Sin(t * Mathf.PI); Ball("bone", c + q * V(0, 3f - Mathf.Sin(a) * 1.75f, -Mathf.Cos(a) * 1.75f + 0.7f), V(0.7f + r * 0.5f, r * 1.9f + 0.3f, r * 1.9f + 0.3f), 14, 10, null, q); } Block("Moon", c + V(0, 2.4f, 0), V(1.2f, 3.2f, 3), q); foreach (var e in new[] { -1, 1 }) Ball("black", c + q * V(e * 0.48f, 3.2f, -0.5f), V(0.14f, 0.5f, 0.24f), 10, 8, null, q); }
            // Something large under a cloth, and the wagon of the band.
            { var c = V(47.4f, 0, 45); Wagon(c, 6, 3.4f, 5f, "cloth gray"); Put("Sheet_1", c + V(0, 0.86f, 0.2f), 20, 1.7f); Block("Sheet", c + V(0, 2.2f, 0), V(2.6f, 3, 2.6f)); } { var c = V(33.6f, 0, 47.4f); var q = Wagon(c, 82, 3f, 5.2f, "cloth red"); foreach (var x in new[] { -1.4f, 1.4f }) foreach (var z in new[] { -2.4f, 2.4f }) Tube("yellow", new[] { c + q * V(x, 0.86f, z), c + q * V(x, 3.1f, z) }, 0.05f, 8, 0); Beam("cloth red", c + V(0, 3.16f, 0), V(3.2f, 0.12f, 5.3f), q); for (int i = 0; i < 3; i++) Put("plastic_monobloc_chair_01", c + q * V(-0.4f + i * 0.4f, 0.86f, -1.5f + i * 1.4f), 82 + i * 30, 1); }
            // Bunting between poles.
            var poles = new[] { V(28.4f, 5, 8), V(28.6f, 5, 27), V(29f, 5, 42), V(42.6f, 5.2f, 25), V(52, 5, 8), V(52, 5, 34), V(41.6f, 5, 50) }; foreach (var p in poles) { Tube("pole", new[] { V(p.x, -0.2f, p.z), V(p.x, p.y + 0.2f, p.z) }, 0.07f, 8, 0); Block("Pole", V(p.x, 2, p.z), V(0.2f, 5, 0.2f)); }
            foreach (var (a, b) in new[] { (0, 1), (1, 2), (1, 3), (3, 4), (3, 5), (2, 6), (0, 3), (5, 6) }) { using (Track("bunting")) { Vector3 p = poles[a], r = poles[b]; float L = Vector3.Distance(p, r); int n = Mathf.RoundToInt(L / 0.55f); Vector3 On(float t) => Vector3.Lerp(p, r, t) + Vector3.down * 3.2f * t * (1 - t) * L / 16; Tube("cable", Enumerable.Range(0, 13).Select(i => On(i / 12f)).ToArray(), 0.012f, 4, 0, 0); var side = Vector3.Cross(Vector3.up, (r - p).normalized); for (int i = 1; i < n; i++) { if ((i * 7 + a * 3 + b) % 9 == 0) continue; var c = On(i / (float)n); var u = (r - p).normalized * 0.17f; string look = new[] { "cloth red", "bone", "cloth blue", "felt yellow" }[i % 4]; var tip = c + V(0, -0.36f, 0) + side * 0.05f * Mathf.Sin(i); foreach (var f in new[] { 1, -1 }) Three(Mat(look), c - u, c + u, tip, side * f, c); } } }
            Set("wooden_military_crate", 27.6f, 24.2f, 86); Set("Barrel_01", 27.4f, 12.8f, 0); Set("old_tyre", 28.2f, 31.2f, 80); Set("propane_tank", 24.2f, 41.4f, 0); Set("wooden_crate_02", 24f, 38.6f, 12); Set("portable_generator", 41.6f, 37.4f, 40); Set("trashbag", 27.2f, 6.2f, 0); Set("concrete_road_barrier", 30.2f, 51f, 8); Container(V(51.4f, 0, 24), 2, "band red"); Block("Container", V(51.4f, 1.3f, 24), V(2.6f, 2.6f, 6.1f));
        }

        static void Grounds() { Back(); Bounds_(); Scrapyard(); Floats(); }

        /// <summary>The few lamps that still burn out there.</summary>
        static void GroundLamps()
        {
            void Out(Lamp l) { l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; if (l.glass != null) l.glass.renderingLayerMask = Map.Outdoors; }
            void Post(float x, float z, float yaw, bool burns, float broken) { var q = Quaternion.Euler(0, yaw, 0); var p = V(x, 0, z); var head = p + q * V(0, 5.6f, 1.5f); Tube("iron", new[] { p + V(0, -0.2f, 0), p + V(0, 5.8f, 0), head + V(0, 0.15f, 0) }, 0.06f, 8, 0.7f); Beam("iron", head + V(0, 0.06f, 0), V(0.3f, 0.13f, 0.7f), q); Block("Lamp post", p + V(0, 2, 0), V(0.2f, 4, 0.2f)); if (burns) Out(Shell.Make("Yard lamp", head, Vector3.down, Lamp.Kind.Always, new Color(1f, 0.72f, 0.42f), 34, 16, 132, true, broken, V(0, -0.015f, 0), V(0.22f, 0.03f, 0.5f), "lamp on")); }
            void Door(float x, float y, float z, float yaw, Lamp.Kind kind) { var q = Quaternion.Euler(0, yaw, 0); var at = V(x, y, z); Put("industrial_wall_lamp", at, yaw, 1, false, At.Back); bool red = kind == Lamp.Kind.Emergency; Out(Shell.Make("Door lamp", at + q * V(0, 0, 0.22f), q * V(0, -0.9f, 0.6f), kind, red ? Styles.Emergency : new Color(1f, 0.76f, 0.46f), red ? 7 : 9, 10, 150, false, red ? 0 : 0.3f, V(0, 0, -0.13f), V(0.09f, 0.2f, 0.06f), red ? "lamp red" : "lamp on")); }
            Post(-29.4f, 19.4f, 230, true, 0.35f); Post(-22.8f, 46.8f, 300, true, 0f); Post(-45.6f, 24f, 90, false, 0); Post(28f, 20.6f, 70, true, 0f); Post(43f, 41f, 210, true, 0.5f); Post(6, 58.6f, 180, true, 0.2f); Post(52.6f, 12, 270, false, 0);
            Door(-22.27f, 2.75f, 16.5f, 270, Lamp.Kind.Always); Door(-12.27f, 2.75f, 35, 270, Lamp.Kind.Emergency); Door(26.27f, 2.75f, 17.5f, 90, Lamp.Kind.Always); Door(22.27f, 3.75f, 45.5f, 90, Lamp.Kind.Emergency);
        }

        /// <summary>The forest that closes the view, and what grows between the scrap.</summary>
        static void Grow(Action<int, Vector3, float> add, int[] firs, int[] grass, int[] ferns, int[] bush, int[] herbs, int[] rocks)
        {
            var rnd = new System.Random(52); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); void Fir(float x, float z, float y) => add(firs[rnd.Next(3)], V(x, y - 0.14f, z), R(0.85f, 1.3f));
            void Wood(float x0, float x1, float z0, float z1, float step, Func<float, float, bool> free) { for (float x = x0; x < x1; x += step) for (float z = z0; z < z1; z += step) { float a = x + R(-1.5f, 1.5f), b = z + R(-1.5f, 1.5f); if (R(0, 1) < 0.14f || free != null && !free(a, b)) continue; bool fine = a > -86 && a < 68 && b < 82; Fir(a, b, fine ? Level(a, b, b < Bank) : High(V(a, 0, b), out _, out _)); if (R(0, 1) < 0.35f) add(R(0, 1) < 0.5f ? bush[rnd.Next(3)] : ferns[rnd.Next(2)], V(a + 1.6f, (fine ? Level(a + 1.6f, b + 1.2f, b < Bank) : High(V(a + 1.6f, 0, b + 1.2f), out _, out _)) - 0.03f, b + 1.2f), R(0.7f, 1.3f)); } }
            Wood(-104, -68, -33, 100, 4.6f, null); Wood(-86, 70, 79, 104, 4.8f, null); Wood(76, 104, -33, 100, 4.8f, null); Wood(-56, -26.5f, -33, 0.5f, 3.9f, (x, z) => Mathf.Abs(x - Trail(z)) > 2.2f && x < -26.6f && (x > -51 || Ravine(x, z) < 0.5f)); Wood(31, 57, -33, 0.5f, 4.2f, null);
            for (int i = 0; i < 950; i++)
            {
                bool west = rnd.Next(2) == 0; float x = west ? R(-46.6f, -12.8f) : R(22.8f, 53.6f), z = R(3, 59); if (x > -22.8f && x < -12 && z < 27.8f || x < 26.8f && x > 20 && z < 29.8f || Mathf.Abs(z - Lane) < 3.2f) continue; float patch = Mathf.PerlinNoise(x * 0.13f + 20, z * 0.13f + 8), edge = Mathf.Min(west ? x + 47 : 54 - x, z - 2.5f); if (patch < 0.5f && edge > 2.4f && R(0, 1) < 0.85f) continue; if ((V(x, 0, z) - hill).magnitude < 8.4f) continue;
                var p = V(x, Level(x, z, false) - 0.02f, z); if (R(0, 1) < 0.72f) add(grass[rnd.Next(3)], p, R(1f, 1.9f)); else if (R(0, 1) < 0.7f) add(herbs[rnd.Next(2)], p, R(0.9f, 1.8f)); else if (edge < 3 && R(0, 1) < 0.4f) add(bush[rnd.Next(3)], p, R(0.4f, 0.8f));
            }
            for (int i = 0; i < 110; i++) { float z = R(-26, 60), x = -59 + 2.2f * Mathf.Sin(z * 0.11f + 1) + R(-6, 6); add(rocks[rnd.Next(5)], V(x, Level(x, z, false) - 0.3f, z), R(0.5f, 1.7f)); } for (int i = 0; i < 60; i++) { float z = R(-30, 60), x = 66 + (rnd.Next(2) * 2 - 1) * R(5.5f, 8); add(rocks[rnd.Next(5)], V(x, Level(x, z, false) - 0.2f, z), R(0.3f, 0.9f)); }
            for (float z = -33; z < 0; z += 0.8f) foreach (var s in new[] { -1, 1 }) { float x = Trail(z) + s * R(1.0f, 3.6f); add(R(0, 1) < 0.6f ? grass[rnd.Next(3)] : ferns[rnd.Next(2)], V(x, Level(x, z, true) - 0.02f, z), R(0.9f, 1.6f)); }
        }
    }
}
`);
