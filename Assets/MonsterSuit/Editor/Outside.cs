using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The way to the factory: the road, the forest, the dead industrial area and the front of the Costume Works.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Outside
    {
        static System.Random dice; static float D(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble()); static Transform world;
        /// <summary>Where a place in the industrial area is. The road runs straight there, so it can be measured from the gate.</summary>
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static Transform Build()
        {
            dice = new System.Random(417); world = Body("Road world", null); solids = Body("Grounds", null); var old = level; level = world; cell = 46f;
            posts.Clear(); Ground(); Land(); Bank_(); Earth(); Things();
            Save("Road world", world, false); foreach (var r in world.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Map.Outdoors; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); }
            Smalls(world.Find("Road world")); Lamps(); Smalls(world.Find("Lamp posts")); Alive(); Trees(); var o = world.gameObject.AddComponent<OpenAir>(); o.woods = world.GetComponentInChildren<Woods>(); o.sky = Sky(); o.look = Air(); o.night = Factory.NightSky(); o.dark = Factory.Dark(); level = old; cell = 13f; return world;
        }

        static void Things() { Street(); Poles(); Edges(); OldFences(); Town(); Gaps(); Front(); Fronts(); Signs(); Industry(); FarTrees(); Grounds(); Yard(); Drive(); }
        /// <summary>Only the pieces, for the check. Nothing is saved.</summary>
        public static void Draw(Transform on) { dice = new System.Random(417); world = on; solids = Body("Grounds", on); cell = 46f; posts.Clear(); Things(); cell = 13f; }

        // ---------- the ground ----------

        static readonly float[] across = { 0, 1.7f, 3.3f, 3.9f, 4.6f, 5.4f, 6.1f, 6.9f, 7.9f, 9.4f, 11.5f, 14.5f, 19f, 26f, 36f, 52f };
        /// <summary>Things a car can hit that are not trees: x, how thick, z.</summary>
        static readonly List<Vector3> posts = new List<Vector3>();
        /// <summary>Solid ground in front of the gate, for people on foot. It ends in an invisible wall, you came by car.</summary>
        static void Street() { Solid("Street", V(-9, -0.47f, -46.1f), V(70, 1, 20.2f)); Solid("End of the street", V(-9, 2, -50.85f), V(70, 5, 0.5f)); Solid("Side of the street", V(3.32f, 2, -44), V(0.5f, 5, 17)); Solid("Side of the street", V(-20.4f, 2, -48.1f), V(0.5f, 5, 8.8f)); Solid("Side of the street", V(-20.4f, 2, -38.6f), V(0.5f, 5, 5.2f)); }

        /// <summary>How high the ground is where one sees it. It is drawn in triangles, and in a bend of the ditch they lie some centimeters off the real curve: enough for a small plant to float.</summary>
        static float Drawn(float s, float a)
        {
            const float step = 2.5f; if (s <= Road.Before || s >= Road.Length - 0.01f || Mathf.Abs(a) >= across[across.Length - 1]) return Road.At(s, a, out _).y; float H(float ss, float aa) => Road.At(ss, aa, out _).y;
            float s0 = Road.Before + Mathf.Floor((s - Road.Before) / step) * step, u = (s - s0) / step; int k = 0; float b = Mathf.Abs(a); while (k < across.Length - 2 && across[k + 1] < b) k++; float a0 = across[k], a1 = across[k + 1]; if (a < 0) (a0, a1) = (-a1, -a0); float v = Mathf.Clamp01((a - a0) / (a1 - a0));
            return u + v <= 1 ? H(s0, a0) * (1 - u - v) + H(s0 + step, a0) * u + H(s0, a1) * v : H(s0 + step, a1) * (u + v - 1) + H(s0, a1) * (1 - u) + H(s0 + step, a0) * (1 - v);
        }
        static void Ground()
        {
            string path = Root + "/Prefabs/Road ground.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Road ground" }, path); var all = Body("Ground", world); var m = Skin();
            var side = across.Skip(1).Reverse().Select(q => -q).Concat(across).ToArray(); int w = side.Length; const float step = 2.5f, piece = 60f;
            Vector3 At(float s, float a) { var p = Road.At(s, out var t); var q = p + t * Vector3.right * a; q.y = p.y + Road.Ground(s, a); return q; }
            for (float from = Road.Before; from < Road.Length - 0.01f; from += piece)
            {
                float to = Mathf.Min(from + piece, Road.Length); int n = Mathf.CeilToInt((to - from) / step); var v = new List<Vector3>(); var nn = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var tri = new List<int>();
                for (int i = 0; i <= n; i++) { float s = Mathf.Lerp(from, to, i / (float)n); foreach (var a in side) { v.Add(At(s, a)); uv.Add(new Vector2(a, s)); var dx = At(s, a + 0.3f) - At(s, a - 0.3f); var dz = At(Mathf.Min(s + 0.5f, Road.Length), a) - At(s - 0.5f, a); nn.Add(Vector3.Cross(dz, dx).normalized); var r = dx.normalized; t.Add(new Vector4(r.x, r.y, r.z, -1)); } }
                for (int i = 0; i < n; i++) for (int k = 0; k < w - 1; k++) { int q = i * w + k; tri.AddRange(new[] { q, q + w, q + 1, q + 1, q + w, q + w + 1 }); }
                var mesh = new Mesh { name = "Ground " + from }; mesh.SetVertices(v); mesh.SetNormals(nn); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path); var g = Body(mesh.name, all).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = m; g.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        // ---------- everything beyond the forest ----------

        /// <summary>How far a point is from the road, and for the land behind the factory how far from its walls.</summary>
        static float Off(Vector3 p, out float s, out float side)
        {
            s = Road.Near(p); if (p.z > Road.Gate.z - 0.5f) { float dx = Mathf.Max(0, Mathf.Max(-86 - p.x, p.x - 88)), dz = Mathf.Max(0, p.z - 82); side = Mathf.Sign(p.x + 9) * 52; return 52 + Mathf.Sqrt(dx * dx + dz * dz); }
            var c = Road.At(s, out _); side = Road.Side(p, s); return Mathf.Sqrt((p.x - c.x) * (p.x - c.x) + (p.z - c.z) * (p.z - c.z));
        }
        static float High(Vector3 p, out float s, out float far)
        {
            far = Off(p, out s, out float side); s = Mathf.Clamp(s, Road.Before, Road.Length); float edge = Road.At(s, out _).y + Road.Ground(s, Mathf.Clamp(side, -52, 52)); float rise = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(62, 200, far));
            return Mathf.Lerp(edge - (far < 50 ? 1.4f : 0.12f), 0, rise * 0.6f) + rise * (9 + 34 * Mathf.PerlinNoise(p.x * 0.0085f + 40, p.z * 0.0085f + 90)) + Mathf.InverseLerp(56, 90, far) * 1.6f * (Mathf.PerlinNoise(p.x * 0.06f + 7, p.z * 0.06f + 3) - 0.4f);
        }
        /// <summary>The land goes on past the strip beside the road and rises into hills. So there is never an edge, only a dark line against the sky.</summary>
        static void Land()
        {
            const float cell = 12, block = 10, wide = 235; float x0 = 1e9f, x1 = -1e9f, z0 = 1e9f; for (float s = Road.Before; s <= Road.Length; s += 5) { var p = Road.At(s, out _); x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.z); } x0 -= wide; x1 += wide; z0 -= 20; const float z1 = 200;
            string path = Root + "/Prefabs/Land.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(new Mesh { name = "Land" }, path); var all = Body("Land", world); var m = Skin(); int nx = Mathf.CeilToInt((x1 - x0) / cell), nz = Mathf.CeilToInt((z1 - z0) / cell); var at = new Vector3[nx + 1, nz + 1]; var far = new float[nx + 1, nz + 1]; var along = new float[nx + 1, nz + 1];
            for (int i = 0; i <= nx; i++) for (int k = 0; k <= nz; k++) { var p = new Vector3(x0 + i * cell, 0, z0 + k * cell); p.y = High(p, out along[i, k], out far[i, k]); at[i, k] = p; }
            Vector3 Up(int i, int k) { int a = Mathf.Max(i - 1, 0), b = Mathf.Min(i + 1, nx), c = Mathf.Max(k - 1, 0), d = Mathf.Min(k + 1, nz); return Vector3.Cross(at[i, d] - at[i, c], at[b, k] - at[a, k]).normalized; }
            for (int bi = 0; bi < nx; bi += (int)block) for (int bk = 0; bk < nz; bk += (int)block)
            {
                var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var tri = new List<int>(); var map = new Dictionary<(int, int), int>();
                int V(int i, int k) { if (map.TryGetValue((i, k), out int q)) return q; map[(i, k)] = q = v.Count; v.Add(at[i, k]); var u = Up(i, k); n.Add(u); var r = Vector3.Cross(u, Vector3.forward).normalized; t.Add(new Vector4(r.x, r.y, r.z, -1)); uv.Add(new Vector2(Mathf.Max(far[i, k], 20), Mathf.Min(along[i, k], 600))); return q; }
                for (int i = bi; i < Mathf.Min(bi + block, nx); i++) for (int k = bk; k < Mathf.Min(bk + block, nz); k++)
                {
                    float near = Mathf.Min(Mathf.Min(far[i, k], far[i + 1, k]), Mathf.Min(far[i, k + 1], far[i + 1, k + 1])), most = Mathf.Max(Mathf.Max(far[i, k], far[i + 1, k]), Mathf.Max(far[i, k + 1], far[i + 1, k + 1])); if (most < 46 || near > wide) continue; if (at[i, k].z > -39 && most <= 52.01f) continue;
                    int a = V(i, k), b = V(i, k + 1), c = V(i + 1, k), d = V(i + 1, k + 1); tri.AddRange(new[] { a, b, c, c, b, d });
                }
                if (tri.Count == 0) continue; var mesh = new Mesh { name = "Land " + bi + " " + bk }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, path); var g = Body(mesh.name, all).gameObject; g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        /// <summary>The forest farther away than anybody can go: pictures of trees in three rows, the last one along the hills.</summary>
        /// <summary>Behind the float graveyard somebody once cut a lane through the forest, straight to the fairground. Nothing tall grows there, so from between the floats you can see it.</summary>
        static bool OpenLane(float x, float z, float extra = 0) { var d = new Vector2(x - 36, z - 27); var to = new Vector2(0.93f, 0.37f).normalized; float along = Vector2.Dot(d, to), side = Mathf.Abs(d.x * to.y - d.y * to.x); return along > 16 && side < 3.2f + along * 0.125f + extra; }

        static void FarTrees()
        {
            var rnd = new System.Random(88); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); var m = Mat("Treeline"); const float w = 64, h = 16; int count = 0;
            void Card(Vector3 p, Vector3 look, float size) { p.y = High(p, out _, out float far); if (far < 50 || OpenLane(p.x, p.z, w * size * 0.42f)) return; var r = Vector3.Cross(look, Vector3.up).normalized; using (Track("backdrop trees")) Face(m, p + Vector3.up * (h * size * 0.5f - 1.6f), r * w * size, Vector3.up * h * size, p, 0, true); count++; }
            foreach (var (d0, d1, step, size) in new[] { (57f, 64f, 30f, 0.86f), (84f, 98f, 38f, 1.02f), (128f, 150f, 46f, 1.2f) })
                for (float s = Road.Before; s < Road.Length - 6; s += step) foreach (var q in new[] { -1f, 1f })
                {
                    float d = R(d0, d1); var c = Road.At(s + R(-5, 5), out var t); var p = c + t * Vector3.right * d * q; bool town = s > 640; if (town && d < 80) p += t * Vector3.right * q * 22; if (Off(p, out _, out _) < d - 6) continue; Card(p, c - p, size * R(0.92f, 1.1f));
                }
            // Behind the factory, for whoever looks up from the yard.
            for (float a = -100; a <= 100; a += 14) foreach (var d in new[] { 104f, 150f }) { var dir = Quaternion.Euler(0, a, 0) * Vector3.forward; var p = V(-9, 0, -8) + dir * d; Card(p, -dir, d < 120 ? 1 : 1.25f); }
            // Where the straight street ends, for whoever looks back along it: the road bends away and the forest closes behind the bend.
            foreach (var side in new[] { 0f, -52f, 52f }) for (float d = 205; d < 268; d += 3)
            {
                var p = V(-9 + side, 0, -36 - d); bool free = true; for (float x = -32; x <= 32; x += 8) if (Off(p + Vector3.right * x, out _, out _) < 11) free = false; if (!free) continue;
                p.y = High(p, out _, out _); using (Track("backdrop trees")) Face(m, p + Vector3.up * 6.6f, Vector3.left * 64, Vector3.up * 16, p, 0, true); count++; Debug.Log("[MonsterSuit] end of the street closed at " + p); break;
            }
            Debug.Log("[MonsterSuit] far forest: " + count + " pictures");
        }

        static Material Skin()
        {
            var m = Saved("road ground", "Monster Suit/Road"); Texture2D S(string n) => Tex("Surfaces/" + n); m.SetTexture("_TarColor", S("asphalt_02_color")); m.SetTexture("_TarNormal", S("asphalt_02_normal")); m.SetTexture("_TarMask", S("asphalt_02_arm")); m.SetTexture("_SoilColor", S("forrest_ground_03_color")); m.SetTexture("_SoilNormal", S("forrest_ground_03_normal")); m.SetTexture("_StoneColor", S("gravel_floor_color")); m.SetTexture("_StoneNormal", S("gravel_floor_normal")); m.SetTexture("_LeafColor", S("forest_leaves_03_color")); EditorUtility.SetDirty(m); return m;
        }
        static Material Sky() { var m = Saved("night sky", "Monster Suit/Night sky"); EditorUtility.SetDirty(m); return m; }
        static Volume Air()
        {
            var v = Body("Air", world).gameObject.AddComponent<Volume>(); v.isGlobal = true; v.priority = 5; string path = Root + "/Settings/Open air.asset"; var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path); if (p == null) { p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path); }
#if VOLUMETRIC_FOG
            if (!p.TryGet<FogVolumeComponent>(out var fog)) { fog = p.Add<FogVolumeComponent>(); AssetDatabase.AddObjectToAsset(fog, p); } fog.volumetricFogDensity.Override(0.02f); fog.volumetricFogAlbedo.Override(new Color(0.38f, 0.46f, 0.58f)); fog.anisotropy.Override(0.45f); fog.cutoffDistance.Override(60f); fog.analyticFogDensity.Override(0.0135f); fog.analyticFogColor.Override(new Color(0.0135f, 0.0195f, 0.0285f)); EditorUtility.SetDirty(fog);
#endif
            EditorUtility.SetDirty(p); v.sharedProfile = p; return v;
        }

        // ---------- along the road ----------

        static void Edges()
        {
            // Small white posts with a reflector, the way country roads have them.
            for (float s = Road.Before + 20; s < 670; s += 24f) foreach (var q in new[] { -1f, 1f }) { if (D(0, 1) < 0.22f) continue; var p = Road.At(s + D(-1, 1), q * 4.25f, out var t); var r = t * Quaternion.Euler(D(-9, 9), 0, D(-9, 9)); int own = Mathf.RoundToInt(s * 2 + q); if (own % 7 == 3) r = t * Quaternion.Euler(own % 5 * 6 - 12, own * 17 % 60 - 30, q * -(62 + own % 3 * 9)); /* some were run over */ if (s > 652 || q > 0 && s > 228 && s < 265) continue; Beam("whitepaint", p + r * Vector3.up * 0.4f, new Vector3(0.1f, 0.95f, 0.07f), r); Beam("black", p + r * Vector3.up * 0.72f, new Vector3(0.104f, 0.16f, 0.074f), r, 0); Beam("reflector", p + r * new Vector3(0, 0.72f, -0.04f), new Vector3(0.05f, 0.1f, 0.01f), r, 0); }
            // Fallen things lie the way the ground slopes.
            void Lie(string n, float s, float side, float yaw, float sink = 0.05f, float size = 1) { Vector3 G(float ds, float da) { var g = Road.At(s + ds, out var q); float y = g.y + Road.Ground(s + ds, side + da); g += q * Vector3.right * (side + da); g.y = y; return g; } var p = G(0, 0); Road.At(s, out var t); float reach = n.StartsWith("dead") ? 1.9f : 0.7f; var up = Vector3.Cross(G(reach, 0) - G(-reach, 0), G(0, reach) - G(0, -reach)).normalized; Put(n, p - up * sink, Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0, t.eulerAngles.y + yaw, 0), Vector3.one * size); }
            foreach (var (s, side, yaw) in new[] { (64f, 9.6f, 70f), (212f, -10.4f, 20f), (396f, 9.2f, 110f), (533f, -9.4f, 160f) }) Lie(D(0, 1) < 0.5f ? "dead_tree_trunk" : "dead_tree_trunk_02", s, side, yaw, 0.12f, 1.25f);
            foreach (var (s, side) in new[] { (28f, -9f), (118f, 8.8f), (165f, -11f), (273f, 9.4f), (322f, -8.6f), (441f, 10.5f), (487f, -10f), (601f, 9f) }) Lie(D(0, 1) < 0.5f ? "tree_stump_01" : "tree_stump_02", s, side, D(0, 360), 0.06f, D(0.9f, 1.4f));
            // It came down right behind the car. Nobody goes back this way tonight.
            { var p = Road.At(-51.5f, 9.4f, out var t); Put("Fir1_0", p + Vector3.up * 0.42f, t * Quaternion.Euler(0, 7, 0) * Quaternion.Euler(0, 0, 88.5f), Vector3.one * 1.12f); for (float a = -9.5f; a <= 9.4f; a += 0.7f) { var q = Road.At(-51.5f - (9.4f - a) * -0.12f, a, out _); posts.Add(new Vector3(q.x, 0.5f, q.z)); } Lie("tree_stump_02", -50.6f, 10.6f, 40, 0.1f, 1.3f); }
            // A guard rail where the bank drops, bent where somebody did not make the turn.
            // Steel pressed into two waves on short posts, and at both ends it dives into the ground.
            foreach (var (a, b, side) in new[] { (292f, 340f, 4.9f), (500f, 540f, -4.9f), (-18f, 14f, -4.9f) })
            {
                float way = Mathf.Sign(side); Vector3 At(float s, float lift, float off, out Quaternion t) { var p = Road.At(s, side, out t); float k = s - (a + b) / 2 - 4, bent = Mathf.Exp(-k * k / 14f), end = Mathf.Clamp01(Mathf.Max(a - s, s - b) / 3.6f); return p + t * Vector3.right * way * (bent * 1.1f - 0.08f - off + end * 0.35f) + Vector3.up * (Mathf.Lerp(0.6f, -0.22f, end * end * (3 - 2 * end)) - bent * 0.2f + lift); }
                for (float s = a; s <= b; s += 4f) { var foot = At(s, 0, -0.08f, out var t); float k = s - (a + b) / 2 - 4, bent = Mathf.Exp(-k * k / 14f); var turn = t * Quaternion.Euler(0, 0, -way * bent * 38); foot.y = Road.At(s, side, out _).y; Beam("rust", foot + Vector3.up * (0.27f - 0.15f * bent), new Vector3(0.09f, 0.92f + 0.4f * bent, 0.12f), turn); Lathe("iron", At(s, 0, 0.012f, out _), t * Vector3.right * -way, new[] { new Vector2(0, 0), new Vector2(0, 0.026f), new Vector2(0.012f, 0.022f), new Vector2(0.016f, 0) }, 8, 0); }
                var wave = new[] { (-0.156f, 0.004f), (-0.144f, 0.010f), (-0.126f, 0.050f), (-0.108f, 0.078f), (-0.086f, 0.084f), (-0.064f, 0.078f), (-0.044f, 0.048f), (-0.024f, 0.010f), (0f, 0f), (0.024f, 0.010f), (0.044f, 0.048f), (0.064f, 0.078f), (0.086f, 0.084f), (0.108f, 0.078f), (0.126f, 0.050f), (0.144f, 0.010f), (0.156f, 0.004f) };
                int n = Mathf.RoundToInt((b - a + 7.2f) / 0.8f); foreach (var (inside, shade) in new[] { (0f, 1), (-0.006f, 0) }) { var grid = new Vector3[n + 1, wave.Length]; for (int i = 0; i <= n; i++) for (int k = 0; k < wave.Length; k++) grid[i, k] = At(a - 3.6f + i * 0.8f, wave[k].Item1, wave[k].Item2 + inside, out _); var mid = At((a + b) / 2, 0, 0, out var q); Net("rail", grid, mid + q * Vector3.right * way * (inside < 0 ? 6 : -6), mid, shade); }
            }
        }

        // ---------- the industrial area ----------

        /// <summary>A long hall beside the road. The front looks at the road, so only that side has windows and doors.</summary>
        static void Hall(string wall, string trim, float x, float z0, float z1, float deep, float h, int roof, bool glass, int door, int seed)
        {
            using var track_ = Track("house");
            // toward the road, away from it
            float q = x > Road.Gate.x ? -1 : 1, mid = (z0 + z1) / 2, L = z1 - z0; Vector3 o = V(q, 0, 0), along = V(0, 0, q); var room = V(x, 2, mid); var rnd = new System.Random(seed); float R() => (float)rnd.NextDouble();
            Face(Mat(wall), V(x, h / 2, mid), along * L, Vector3.up * h, room); foreach (var s in new[] { -1, 1 }) { float z = s < 0 ? z0 : z1; Face(Mat(wall), V(x - q * deep / 2, h / 2, z), V(-s * deep, 0, 0), Vector3.up * h, room); }
            Beam("wall slab", V(x + q * 0.05f, 0.3f, mid), new Vector3(0.14f, 0.7f, L + 0.1f), null, 0, room); Beam(trim, V(x + q * 0.08f, h - 0.1f, mid), new Vector3(0.34f, 0.32f, L + 0.3f), null, 1, room);
            int n = Mathf.Max(2, Mathf.RoundToInt(L / 5f)); float bay = L / n;
            for (int i = 0; i <= n; i++) Beam(trim, V(x + q * 0.1f, h / 2, z0 + i * bay), new Vector3(0.24f, h, 0.42f), null, 1, room);
            for (int i = 0; i < n; i++)
            {
                float z = z0 + (i + 0.5f) * bay;
                if (i == door) { Beam("shutter", V(x + q * 0.06f, 1.9f, z), new Vector3(0.1f, 3.8f, 3.4f), null, 1, room); foreach (var s in new[] { -1, 1 }) Beam("yellow", V(x + q * 0.13f, 1.95f, z + s * 1.78f), new Vector3(0.2f, 3.9f, 0.16f), null, 0, room); Beam("yellow", V(x + q * 0.13f, 3.95f, z), new Vector3(0.24f, 0.26f, 3.8f), null, 0, room); continue; }
                if (!glass) { if (R() < 0.4f) Tube("rust", new[] { V(x + q * 0.2f, 0, z + 1.6f), V(x + q * 0.2f, h, z + 1.6f) }, 0.07f, 7, 0); continue; }
                int row = 0; foreach (var (y0, y1) in h > 8.5f ? new[] { (1.5f, 3.9f), (5.2f, h - 1.3f) } : new[] { (1.7f, h - 1.6f) })
                {
                    late.TryGetValue((seed, i, row++), out var lit);
                    float w = bay - 1.5f; Window(V(x + q * 0.02f, (y0 + y1) / 2, z), o, w, y1 - y0, R() < 0.24f ? 2 : R() < 0.45f ? 1 : 0, room, rnd, lit);
                }
            }
            float top = h; if (roof == 0) { Face(Mat("roof felt"), V(x - q * deep / 2, h - 0.25f, mid), V(deep, 0, 0), V(0, 0, L), room, 0); return; }
            if (roof == 1) { foreach (var s in new[] { -1, 1 }) { var a = V(x - q * deep / 2, top + deep * 0.16f, mid); var b = V(x - q * deep / 2 + s * (deep / 2 + 0.5f), top - 0.05f, mid); Face(Mat("wall sheet"), (a + b) / 2, V(0, 0, s * (L + 0.8f)), a - b, room); /* its underside, and boards along the edges: from the street you look up under the eaves, and there was nothing */ Face(Mat("wall sheet"), (a + b) / 2 + Vector3.down * 0.1f, V(0, 0, -s * (L + 0.8f)), a - b, room, 0); Beam("iron", b + V(0, -0.05f, 0), new Vector3(0.05f, 0.18f, L + 0.84f), null, 0, room); foreach (var e in new[] { -1, 1 }) Girder("iron", a + V(0, -0.05f, e * (L / 2 + 0.4f)), b + V(0, -0.05f, e * (L / 2 + 0.4f)), 0.18f, 0.05f); } foreach (var s in new[] { -1, 1 }) Gable(wall, V(x - q * deep / 2, top, s < 0 ? z0 : z1), deep, deep * 0.16f, s, room); }
            else { int teeth = Mathf.Max(2, Mathf.RoundToInt(L / 6f)); float t = L / teeth; for (int i = 0; i < teeth; i++) Tooth(x, q, z0 + i * t, t, deep, top - 0.1f, 2.1f, wall, room); }
        }
        static void Gable(string wall, Vector3 at, float wide, float high, int s, Vector3 room) => Three(Mat(wall), at + V(-wide / 2, 0, 0), at + V(wide / 2, 0, 0), at + V(0, high, 0), V(0, 0, s), room);
        /// <summary>One tooth of a saw roof: a slope and an upright window.</summary>
        static void Tooth(float x, float q, float z, float t, float deep, float y, float up, string wall, Vector3 room)
        {
            var c = V(x - q * deep / 2, y, z); Face(Mat("roof felt"), c + V(0, up / 2, t / 2), V(deep, 0, 0), V(0, -up, t), room); Face(Mat("night glass"), c + V(0, up / 2, 0), V(deep, 0, 0), V(0, up, 0), room); foreach (var s in new[] { -1, 1 }) { float e = x - q * deep / 2 + s * deep / 2; Three(Mat(wall), V(e, y, z), V(e, y, z + t), V(e, y + up, z), V(s, 0, 0), room); }
            for (float u = 1.5f; u < deep; u += 1.6f) Beam("iron", V(x - q * u, y + up / 2, z - 0.03f), new Vector3(0.07f, up, 0.06f), null, 0, room); Beam("iron", c + V(0, up, 0), new Vector3(deep + 0.2f, 0.12f, 0.16f), null, 1, room);
        }
        static void Three(Material m, Vector3 a, Vector3 b, Vector3 c, Vector3 n, Vector3 room) { if (Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0) (a, b) = (b, a); Corner(m, a, b, c, n, room); }
        /// <summary>A factory window with many small panes. State: 0 whole, 1 some panes gone, 2 boarded up.</summary>
        static void Window(Vector3 c, Vector3 outward, float w, float h, int state, Vector3 room, System.Random rnd, string lit = null)
        {
            var right = Vector3.Cross(Vector3.up, -outward); var turn = Quaternion.LookRotation(-outward); float R() => (float)rnd.NextDouble(); if (lit != null) state = 0; Face(Mat(lit ?? "night glass"), c + outward * 0.012f, right * w, Vector3.up * h, room, 0, lit != null); Beam("wall slab", c + Vector3.down * (h / 2 + 0.07f) + outward * 0.1f, new Vector3(w + 0.3f, 0.14f, 0.3f), turn, 0, room); foreach (var s in new[] { -1, 1 }) Beam("iron", c + right * s * w / 2 + outward * 0.03f, new Vector3(0.08f, h, 0.08f), turn, 0, room); Beam("iron", c + Vector3.up * h / 2 + outward * 0.03f, new Vector3(w, 0.08f, 0.08f), turn, 0, room);
            int nx = Mathf.Max(2, Mathf.RoundToInt(w / 0.75f)), ny = Mathf.Max(2, Mathf.RoundToInt(h / 0.7f)); for (int i = 1; i < nx; i++) Beam("iron", c + right * (i / (float)nx - 0.5f) * w + outward * 0.025f, new Vector3(0.04f, h, 0.04f), turn, 0, room); for (int i = 1; i < ny; i++) Beam("iron", c + Vector3.up * (i / (float)ny - 0.5f) * h + outward * 0.025f, new Vector3(w, 0.04f, 0.04f), turn, 0, room);
            if (state == 1) for (int i = 0; i < nx; i++) for (int k = 0; k < ny; k++) if (R() < 0.3f) Face(Mat("black"), c + right * ((i + 0.5f) / nx - 0.5f) * w + Vector3.up * ((k + 0.5f) / ny - 0.5f) * h + outward * 0.016f, right * w / nx, Vector3.up * h / ny, room, 0);
            if (state == 2) for (float y = -h / 2 + 0.2f; y < h / 2; y += 0.36f + R() * 0.2f) Beam("board", c + Vector3.up * y + outward * 0.069f, new Vector3(w * (0.9f + R() * 0.16f), 0.22f, 0.03f), turn * Quaternion.Euler(0, 0, R() * 10 - 5), 0, room);
        }

        static void Fence(Vector3 a, Vector3 b, bool broken = false)
        {
            var d = b - a; float L = d.magnitude; int n = Mathf.Max(1, Mathf.RoundToInt(L / 2.6f)); var u = d / L; for (int i = 0; i <= n; i++) { var p = a + d * i / n; Tube("rust", new[] { p + Vector3.down * 0.25f, p + Vector3.up * 2.15f, p + Vector3.up * 2.45f + Vector3.Cross(u, Vector3.up) * 0.22f }, 0.032f, 6, 0.04f); }
            for (int i = 0; i < n; i++) { if (broken && i % 5 == 3) continue; var c = a + d * (i + 0.5f) / n; Face(Mat("Chainlink"), c + Vector3.up * 1.08f, u * L / n, Vector3.up * 2.1f, c, 1); } Tube("rust", new[] { a + Vector3.up * 2.1f, b + Vector3.up * 2.1f }, 0.018f, 5, 0); for (int k = 0; k < 2; k++) { var o = Vector3.up * (2.25f + k * 0.14f) + Vector3.Cross(u, Vector3.up) * (0.073f + k * 0.103f); Tube("cable", new[] { a + o, b + o }, 0.008f, 3, 0, 0); }
        }

        static void Town()
        {
            // East side of the road.
            Hall("wall corrugated", "rust", 3f, -78, -46, 22, 8.2f, 1, false, 2, 3); Hall("wall old brick", "wall slab", 2.4f, -120, -86, 20, 7.4f, 2, true, 5, 11); Hall("wall works brick", "wall works brick", 4.5f, -192, -150, 24, 10.4f, 0, true, 1, 7);
            for (int i = 0; i < 3; i++) Silo(V(9.5f + (i % 2) * 1.5f, 0, -126.5f - i * 7.6f), 3.1f, 12.5f + i % 2); Fence(V(1.2f, 0, -121), V(1.2f, 0, -123.4f)); Fence(V(1.2f, 0, -128.6f), V(1.2f, 0, -149), true); RailGate(V(1.2f, 0, -123.4f), V(1.2f, 0, -128.6f), 70); Fence(V(3.5f, 0, -193), V(3.5f, 0, -222));
            // West side.
            Hall("wall old brick", "wall works brick", -20.6f, -84, -48, 24, 7.8f, 2, true, 3, 5); Hall("wall sheet", "rust", -21.5f, -116, -92, 18, 6.2f, 1, false, 1, 9); Hall("wall slab", "wall slab", -22f, -194, -150, 26, 11.4f, 0, true, 6, 13); Fence(V(-19.6f, 0, -118), V(-19.6f, 0, -136.8f)); Fence(V(-19.6f, 0, -141.8f), V(-19.6f, 0, -148), true); RailGate(V(-19.6f, 0, -136.8f), V(-19.6f, 0, -141.8f), -105); Fence(V(-20.5f, 0, -196), V(-20.5f, 0, -226), true);
            Chimney(V(-37, 0, -66), 27, 1.9f); Chimney(V(17, 0, -171), 22, 1.5f);
            // Containers behind the fence.
            foreach (var (x, y, z, yaw, c) in new[] { (-25f, 0f, -124f, 90f, "band red"), (-25.2f, 0f, -131f, 88f, "band blue"), (-25f, 2.583f, -124.6f, 93f, "band green") }) Container(V(x, y, z), yaw, c);
            // Kerbs on both sides, with gaps where trucks drove in.
            foreach (var q in new[] { -1f, 1f }) for (float z = -205; z < -39; z += 3f) { if (D(0, 1) < 0.16f) continue; for (int i = 0; i < 4; i++) D(0, 1); /* the dice go on as they always did, or everything after this would lie somewhere else */ } Pavement();
            void S(string n, float x, float z, float yaw, float y = 0, float size = 1) => Put(n, V(x, y, z), yaw, size);
            S("concrete_road_barrier", -14.6f, -146, 84, 0.12f); S("concrete_road_barrier", -14.9f, -143.2f, 97, 0.12f); S("concrete_road_barrier_02", -3.6f, -148, 100, 0.12f); S("concrete_road_barrier", -3.2f, -82.4f, 92); S("concrete_road_barrier_02", -14.5f, -88.4f, 84, 0.12f); S("barrel_03", -1.4f, -80.6f, 0); S("Barrel_01", -0.8f, -81.3f, 40); S("Barrel_02", -18.6f, -85.6f, 0); S("old_tyre", -17.6f, -86.8f, 60); S("wooden_crate_02", 0.6f, -62.4f, 30); S("wooden_crate_01", 0.4f, -62.3f, 50, 0.46f); S("wooden_military_crate", 0.9f, -64.2f, 80); S("trashbag", -18.9f, -60.4f, 0); S("trashbag", -19.2f, -61.2f, 120); S("metal_trash_can", -19.1f, -59f, 0); S("cement_bag", 0.7f, -100.4f, 20); S("cement_bag", 0.8f, -101.3f, 100); S("propane_tank", 1.1f, -124.6f, 0);
            void Pallet(float x, float z, float yaw) { var r = Quaternion.Euler(0, yaw, 0); for (int i = 0; i < 5; i++) Beam("board", V(x, 0.13f, z) + r * V(-0.5f + i * 0.25f, 0, 0), new Vector3(0.12f, 0.022f, 0.95f), r); foreach (var k in new[] { -0.42f, 0, 0.42f }) Beam("board", V(x, 0.06f, z) + r * V(0, 0, k), new Vector3(1.12f, 0.1f, 0.08f), r); } Pallet(-19.4f, -104, 12); Pallet(1f, -90.6f, 80); Pallet(1.1f, -66.4f, 40);
        }
        /// <summary>Kerb stones with a pavement of slabs behind them. In front of a gate both run down to the road, the way they do where trucks drive in.</summary>
        static void Pavement()
        {
            var rnd = new System.Random(77); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); const float first = -205f, last = -38.4f;
            foreach (var q in new[] { -1f, 1f })
            {
                float x = Road.Gate.x + q * 4.35f; var gates = q > 0 ? new[] { -41.4f, -64.7f, -82f, -93.3f, -131.1f, -132.6f, -184.1f } : new[] { -42.6f, -66f, -108.8f, -136.3f, -137.8f, -162.2f }; var room = V(x, 2, -120);
                float Top(float z) { float d = Mathf.Min(z - first, last - z) + 2.4f; foreach (float g in gates) d = Mathf.Min(d, Mathf.Abs(z - g)); return Mathf.Lerp(0.046f /* lower, and the gravel came up through the slabs */, 0.125f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.5f, 3.7f, d))); }
                for (float part = first; part < last - 0.1f; part += 11.9f) using (Track("pavement"))
                {
                    float end = Mathf.Min(part + 11.9f, last);
                    for (float z = part; z < end - 0.05f; z += 0.85f) { float a = Top(z), b = Top(z + 0.85f), low = R(0, 1) < 0.07f ? R(0.01f, 0.03f) : 0; Beam("kerb", V(x + R(-0.01f, 0.01f), (a + b) / 2 - 0.16f - low, z + 0.425f), V(0.17f, 0.32f, 0.838f), Quaternion.Euler(-Mathf.Atan2(b - a, 0.85f) * Mathf.Rad2Deg + R(-0.3f, 0.3f), R(-0.7f, 0.7f), R(-1.2f, 1.2f)), 1); }
                    for (float z = part; z < end - 0.05f; z += 0.85f) for (int k = 0; k < 2; k++) { float a = Top(z), b = Top(z + 0.85f), low = R(0, 1) < 0.1f ? R(0.005f, 0.016f) : 0; Beam("paving", V(x + q * (0.535f + k * 0.875f), (a + b) / 2 - 0.045f - low - k * 0.004f, z + 0.425f), V(0.862f, 0.08f, 0.838f), Quaternion.Euler(-Mathf.Atan2(b - a, 0.85f) * Mathf.Rad2Deg + R(-0.5f, 0.5f), R(-0.35f, 0.35f), R(-0.5f, 0.5f)), 1); }
                    // Sand in the joints. Without it every slab lay in a black frame.
                    for (float z = part; z < end - 0.05f; z += 0.85f) { float a = Top(z), b = Top(z + 0.85f); Beam("joint sand", V(x + q * 0.96f, (a + b) / 2 - 0.061f, z + 0.425f), V(1.72f, 0.06f, 0.856f), Quaternion.Euler(-Mathf.Atan2(b - a, 0.85f) * Mathf.Rad2Deg, 0, 0), 0); }
                    // What people walk on: only the end of the street in front of the gate can be reached.
                    if (end > -56f) for (float z = part; z < end - 0.05f; z += 1.7f) Block("Pavement", V(x + q * 0.88f, (Top(z) + Top(z + 1.7f)) / 2 - 0.2f, z + 0.85f), V(1.94f, 0.4f, 1.7f));
                }
            }
        }
        /// <summary>What closes the openings between the halls, so that no look ends in nothing: walls with gates, fences, containers, and a second row of halls behind them.</summary>
        static void Gaps()
        {
            float Under(float x, float z) { var p = V(x, 0, z); float s = Road.Near(p), side = Road.Side(p, s); return Road.At(s, out _).y + Road.Ground(s, side); }
            // The second row. It stands wall to wall.
            foreach (var (look, trim, x, z0, z1, deep, h, roof, glass, seed) in new[] {
                ("wall slab", "wall slab", 31f, -99f, -37.5f, 16f, 9.6f, 0, true, 21), ("wall corrugated", "rust", 32f, -162f, -99f, 18f, 10.8f, 1, false, 22), ("wall old brick", "wall slab", 34f, -238f, -162f, 18f, 12.6f, 0, true, 23),
                ("wall works brick", "wall slab", -50f, -101f, -37.5f, 16f, 10.4f, 0, true, 24), ("wall sheet", "rust", -48f, -160f, -101f, 18f, 9.4f, 1, false, 25), ("wall old brick", "wall works brick", -51f, -238f, -160f, 18f, 13f, 0, true, 26) }) Hall(look, trim, x, z0, z1, deep, h, roof, glass, -1, seed);
            // A yard wall with piers and a closed gate. Gate says where the middle of the gate is, as a z.
            void Wall(string look, float x, float z0, float z1, float h, float gate, bool ajar = false)
            {
                using var track_ = Track("house wall"); float q = x > Road.Gate.x ? -1 : 1; var room = V(x, 2, (z0 + z1) / 2); void Part(float a, float b) { if (b - a < 0.05f) return; Beam(look, V(x, h / 2, (a + b) / 2), new Vector3(0.3f, h, b - a), null, 1, room); Beam("wall slab", V(x, h + 0.06f, (a + b) / 2), new Vector3(0.44f, 0.14f, b - a), null, 1, room); }
                if (gate == 0) Part(z0, z1); else { Part(z0, gate - 2f); Part(gate + 2f, z1); foreach (var s in new[] { -1, 1 }) { Beam(look, V(x, h / 2 + 0.15f, gate + s * 2.2f), new Vector3(0.6f, h + 0.3f, 0.6f), null, 1, room); Beam("wall slab", V(x, h + 0.36f, gate + s * 2.2f), new Vector3(0.74f, 0.14f, 0.74f), null, 1, room); var hinge = V(x, 0, gate + s * 1.93f); var turn = Quaternion.Euler(0, (s < 0 ? 0 : 180) + (ajar && s < 0 ? -58 : 0), 0); Vector3 L(float o, float y) => hinge + turn * V(o * q * -s, y, 0.95f); Beam("wall sheet", L(0.02f, 1.36f), new Vector3(0.07f, 2.6f, 1.9f), turn, 1, room); foreach (var y in new[] { 0.3f, 1.4f, 2.5f }) Beam("rust", L(0.07f, y), new Vector3(0.05f, 0.09f, 1.88f), turn, 0, room); } if (!ajar) Beam("rust", V(x + q * 0.12f, 1.25f, gate), new Vector3(0.05f, 0.1f, 1.1f), null, 0, room); }
            }
            Wall("wall old brick", 3.4f, -46.2f, -36.2f, 3.4f, -41.4f); Wall("wall works brick", -20.4f, -48.2f, -36.2f, 3.5f, -42.6f, true); Wall("wall slab", 3f, -86.2f, -77.8f, 3f, -82f); Wall("wall slab", -21f, -92.2f, -83.8f, 2.8f, 0);
            Wall("wall slab", 15.8f, -150, -120, 3.6f, 0); Wall("wall works brick", -31f, -150, -116, 3.4f, -141f);
            // Containers, one or two high.
            void Stack(float x, float z, float yaw, int high, int c) { string[] looks = { "band red", "band blue", "band green", "rust" }; float low = 9; foreach (var (dx, dz) in new[] { (-2.9f, -1.2f), (2.9f, -1.2f), (-2.9f, 1.2f), (2.9f, 1.2f) }) low = Mathf.Min(low, Under(x + dx, z + dz)); low = Mathf.Min(0, low + 0.012f); for (int i = 0; i < high; i++) Container(V(x + (i * 0.14f), low + i * 2.583f, z + i * 0.2f), yaw + i * 2.4f, looks[(c + i * 3) % 4]); }
            Stack(8.6f, -82f, 1, 2, 0); Stack(-27f, -88f, 91, 2, 1);
            Stack(-26f, -147.4f, 84, 2, 3); Stack(-25f, -134.6f, 90, 1, 3); Stack(-25.4f, -118.4f, 92, 2, 0);
            Stack(8f, -196.5f, 90, 2, 1); Stack(8.4f, -200f, 88, 1, 0); Stack(8f, -206.4f, 93, 2, 2); Stack(8.6f, -213f, 90, 1, 3); Stack(8.2f, -219.4f, 87, 2, 0); Stack(-26f, -198f, 90, 2, 2); Stack(-26.4f, -204.6f, 92, 1, 1); Stack(-26f, -211.4f, 88, 2, 0); Stack(-26.6f, -218f, 90, 2, 3); Stack(-26f, -224.4f, 93, 1, 1);
            Fence(V(3.5f, 0, -222), V(4.6f, 0, -238), true); Fence(V(-20.5f, 0, -226), V(-21.4f, 0, -238));
        }
        /// <summary>Two leaves of wire on wheels, open since the last train. Turn: how far they stand open.</summary>
        static void RailGate(Vector3 a, Vector3 b, float turn) { using var track_ = Track("rail gate"); foreach (var (h, way, t) in new[] { (a, b - a, turn), (b, a - b, -turn * 0.8f) }) { var u = Quaternion.Euler(0, t, 0) * way.normalized; float L = way.magnitude / 2 - 0.1f; var e = h + u * L; foreach (float y in new[] { 0.15f, 1.1f, 2.0f }) Tube("rust", new[] { h + Vector3.up * y, e + Vector3.up * y }, 0.022f, 6, 0, 0); foreach (var p in new[] { h, e }) Tube("rust", new[] { p, p + Vector3.up * 2.05f }, 0.03f, 6, 0, 0); Tube("rust", new[] { h + Vector3.up * 0.15f, e + Vector3.up * 2f }, 0.016f, 5, 0, 0); Face(Mat("Chainlink"), (h + e) / 2 + Vector3.up * 1.08f, u * L, Vector3.up * 1.85f, (h + e) / 2, 1); } }
        static void Silo(Vector3 at, float r, float h)
        {
            Lathe("wall corrugated", at + Vector3.up * 2.4f, Vector3.up, Line(-1.5f, 0.5f, 0, r, h - 2.4f, r, h - 1.1f, 0.5f, h - 0.9f, 0.5f, h - 0.9f, 0), 22); for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; var p = at + V(Mathf.Cos(a), 0, Mathf.Sin(a)) * (r - 0.1f); Girder("rust", p, p + Vector3.up * 3f, 0.18f, 0.16f); } for (float y = 3.4f; y < h - 0.4f; y += 2.2f) Lathe("rust", at + Vector3.up * y, Vector3.up, Line(0, r, 0, r + 0.05f, 0.09f, r + 0.05f, 0.09f, r), 22, 0);
            var l = at + V(-r - 0.12f, 0, 0); foreach (var s in new[] { -0.22f, 0.22f }) Tube("rust", new[] { l + V(0, 0.2f, s), l + V(0, h, s) }, 0.02f, 5, 0, 0); for (float y = 3.44f; y < h - 1.2f; y += 4.4f) foreach (var s in new[] { -0.22f, 0.22f }) Beam("rust", at + V(-r - 0.03f, y, s), new Vector3(0.24f, 0.04f, 0.04f), null, 0); for (float y = 0.4f; y < h; y += 0.36f) Tube("rust", new[] { l + V(0, y, -0.22f), l + V(0, y, 0.22f) }, 0.013f, 4, 0, 0);
        }
        static void Chimney(Vector3 at, float h, float r) { Lathe("wall old brick", at, Vector3.up, Line(0, r * 1.15f, 1.6f, r * 1.12f, 1.6f, r, h - 1.6f, r * 0.66f, h - 1.6f, r * 0.76f, h - 0.7f, r * 0.8f, h - 0.7f, r * 0.7f, h, r * 0.7f, h, r * 0.5f, h - 1.4f, r * 0.5f, h - 1.4f, 0), 18); /* closed further down, or the moon shines through it and throws a ring on the street */ for (float y = 5; y < h - 2; y += 5) Lathe("rust", at + Vector3.up * y, Vector3.up, Line(0, Mathf.Lerp(r, r * 0.66f, y / h), 0, Mathf.Lerp(r, r * 0.66f, y / h) + 0.04f, 0.12f, Mathf.Lerp(r, r * 0.66f, y / h) + 0.04f, 0.12f, 0.5f), 18, 0); }
        /// <summary>A shipping container, see ArtSource/Costume Works/container.py. Red, blue, green or rust.</summary>
        static void Container(Vector3 at, float yaw, string look, bool far = false) => Put("Container_" + look.Replace("band ", "") + (far ? "_far" : ""), at, yaw);

        // ---------- the front of the factory ----------

        static void Front()
        {
            // The yard wall from the street, and the same wall going on to both sides.
            var room = V(-9, 2, -40); void Wall(float x0, float x1, float h, string look, params float[] piers) { Face(Mat(look), V((x0 + x1) / 2, h / 2, -36.15f), V(x1 - x0, 0, 0), Vector3.up * h, V((x0 + x1) / 2, 2, -40), 2); Beam("wall slab", V((x0 + x1) / 2, h + 0.06f, -36f), new Vector3(x1 - x0, 0.14f, 0.5f), null, 1, V((x0 + x1) / 2, 2, -40)); if (piers.Length == 0) piers = Enumerable.Range(0, 99).Select(i => x0 + 2.4f + i * 4.2f).Where(x => x < x1 - 1).ToArray(); foreach (float x in piers) Beam(look, V(x, h / 2, -36.2f), new Vector3(0.5f, h, 0.2f), null, 1, V((x0 + x1) / 2, 2, -40)); }
            // The walls beside the yard have a back too, one sees it from the forest and from the meadow.
            void Behind(float x0, float x1, float h) { var at = V((x0 + x1) / 2, 2, -34); const float deep = 0.5f; /* the forest floor is lower than the street, and the sky shone through below the wall */ float mid = (h - deep) / 2; var tall = Vector3.up * (h + deep); Face(Mat("wall old brick"), V((x0 + x1) / 2, mid, -35.85f), V(x0 - x1, 0, 0), tall, at, 1); Face(Mat("wall old brick"), V(x0, mid, -36), V(0, 0, -0.3f), tall, at, 1); Face(Mat("wall old brick"), V(x1, mid, -36), V(0, 0, 0.3f), tall, at, 1); } Behind(6.4f, 68, 3.4f); Behind(-86, -31.2f, 3.4f); Behind(-28.2f, -24.4f, 3.4f);
            Wall(-24.4f, -13.5f, 4.2f, "wall gate brick", -23.3f, -20.25f, -16.2f); Wall(-4.5f, 6.4f, 4.2f, "wall gate brick", -2.0f, 2.1f); Wall(6.4f, 68, 3.4f, "wall old brick"); Wall(-86, -31.2f, 3.4f, "wall old brick"); Wall(-28.2f, -24.4f, 3.4f, "wall old brick");
            Gatehouse(); GateLampArms();
            // The factory above the yard: tall dead windows, brick piers, the big painted name and a saw roof.
            var up = V(-9, 9, -23); Face(Mat("wall works brick"), V(-5.5f, 8.8f, -21.15f), V(38, 0, 0), V(0, 3.8f, 0), up, 2); Face(Mat("wall works brick"), V(9.8f, 3.45f, -21.15f), V(7.4f, 0, 0), V(0, 6.9f, 0), up, 2); Beam("wall slab", V(-5.5f, 10.72f, -21.2f), new Vector3(38.4f, 0.24f, 0.6f), null, 1, up); Beam("wall slab", V(-5.5f, 7.0f, -21.25f), new Vector3(38.2f, 0.2f, 0.26f), null, 1, up); var rnd = new System.Random(77);
            for (int i = 0; i <= 10; i++) Beam("wall works brick", V(-24 + i * 3.75f, 7.3f, -21.27f), new Vector3(0.5f, 6.8f, 0.26f), null, 1, up);
            for (int i = 0; i < 10; i++) { float x = -24 + (i + 0.5f) * 3.75f; Window(V(x, 5.45f, -21.16f), Vector3.back, 2.5f, 2.2f, i == 7 ? 2 : i % 3 == 1 ? 1 : 0, up, rnd); if (i < 6) Window(V(x, 8.8f, -21.16f), Vector3.back, 2.5f, 2.3f, i == 4 ? 0 : 1, up, rnd); }
            Beam("sign back", V(6.2f, 8.85f, -21.45f), new Vector3(13.1f, 2.32f, 0.12f), null, 1, up); Face(Mat("Front_Name"), V(6.2f, 8.85f, -21.52f), V(12.9f, 0, 0), V(0, 2.12f, 0), up, 0, true);
            for (int i = 0; i < 6; i++) { float x0 = -24 + i * 6.25f; Slope(x0, 6.25f, -21f, -11.5f, 10.4f, 2.3f, up); }
            // The boiler house and its chimney.
            Face(Mat("wall old brick"), V(20.5f, 4.75f, -17.2f), V(15, 0, 0), V(0, 9.5f, 0), up, 2); Face(Mat("wall old brick"), V(13.2f, 4.75f, -19.2f), V(0, 0, 4f), V(0, 9.5f, 0), up, 2); Beam("wall slab", V(20.5f, 9.5f, -17.2f), new Vector3(15.3f, 0.2f, 0.5f), null, 1, up); Chimney(V(20.5f, 5.0f, -12f), 24, 1.7f);
        }
        /// <summary>One tooth of the saw roof on top of the factory, seen from the yard.</summary>
        static void Slope(float x, float w, float z0, float z1, float y, float up, Vector3 room)
        {
            float d = z1 - z0; Three(Mat("wall works brick"), V(x, y, z0), V(x + w, y, z0), V(x, y + up, z0), Vector3.back, room); Three(Mat("wall works brick"), V(x, y, z1), V(x + w, y, z1), V(x, y + up, z1), Vector3.forward, room); Face(Mat("roof felt"), V(x + w / 2, y + up / 2, (z0 + z1) / 2), V(w, -up, 0), V(0, 0, d), room); Face(Mat("night glass"), V(x, y + up / 2, (z0 + z1) / 2), V(0, 0, -d), V(0, up, 0), room, 0); Beam("iron", V(x, y + up, (z0 + z1) / 2), new Vector3(0.16f, 0.12f, d + 0.2f), null, 1, room);
        }

        static void Lamps()
        {
            var was = Shell.lamps; Shell.lamps = Body("Street lamps", world); int i = 0;
            foreach (var (z, q) in new[] { (-52f, 1f), (-88f, -1f), (-124f, 1f), (-160f, -1f), (-196f, 1f) })
            {
                float x = Road.Gate.x + q * 5.3f; var p = V(x, 0, z); var head = V(x - q * 2.2f, 7.15f, z); posts.Add(new Vector3(p.x, 0.16f, p.z)); Tube("iron", new[] { p, p + Vector3.up * 7.3f, head + Vector3.up * 0.15f }, 0.075f, 9, 1.1f); Beam("iron", head + Vector3.up * 0.06f, new Vector3(0.75f, 0.13f, 0.3f)); Lathe("iron", p, Vector3.up, Line(0, 0.17f, 0.5f, 0.15f, 0.6f, 0.08f), 10); bool burns = i == 0 || i == 3; i++;
                if (!burns) { Face(Mat("black"), head + Vector3.down * 0.01f, V(0.6f, 0, 0), V(0, 0, -0.22f), head, 0); continue; }
                var l = Shell.Make("Road lamp", head, Vector3.down, Lamp.Kind.Always, new Color(1f, 0.72f, 0.42f), 42, 19, 128, true, i == 4 ? 1.6f : 0.25f, V(0, -0.015f, 0), V(0.6f, 0.03f, 0.22f), "lamp on"); l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers = Map.Outdoors; l.glass.renderingLayerMask = Map.Outdoors;
            }
            GroundLamps(); var t = Body("Lamp posts", world); Save("Road lamp posts", t, false); foreach (var r in t.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Map.Outdoors; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } Shell.lamps = was;
        }

        // ---------- the forest ----------

        /// <summary>The material of a plant, a rock or a mushroom for the forest. What has no leaves gets one of its own with the shader of the leaves, because only that one can draw a whole forest at once.</summary>
        static Material Wild(string key, string keep)
        {
            var m = Mat(key); if (m.shader.name == "Monster Suit/Leaves") return m; string name = m.name + " wild"; foreach (var had in AssetDatabase.LoadAllAssetsAtPath(keep)) if (had is Material h && h.name == name) return h;
            var own = new Material(Shader.Find("Monster Suit/Leaves")) { name = name, enableInstancing = true }; foreach (string t in new[] { "_BaseMap", "_BumpMap" }) own.SetTexture(t, m.GetTexture(t)); own.SetTextureScale("_BaseMap", m.GetTextureScale("_BaseMap")); own.SetColor("_BaseColor", m.GetColor("_BaseColor")); own.SetColor("_SpecColor", Color.white); own.SetFloat("_Cutoff", m.GetFloat("_Cutoff")); own.SetFloat("_Cull", m.GetFloat("_Cull"));
            foreach (string word in new[] { "_NORMALMAP", "_ALPHATEST_ON" }) if (m.IsKeywordEnabled(word)) own.EnableKeyword(word); AssetDatabase.AddObjectToAsset(own, keep); return own;
        }
        /// <summary>All models that share a material become one mesh, and every point remembers which model it came from.</summary>
        static Woods.Bulk Melt(Material look, List<(Material look, int kind, int step, Mesh mesh, int sub, Matrix4x4 m)> parts, string keep)
        {
            var at = new List<Vector3>(); var up = new List<Vector3>(); var side = new List<Vector4>(); var pic = new List<Vector2>(); var which = new List<Vector2>(); var tris = new List<int>(); var list = new List<Woods.Part>();
            foreach (var p in parts)
            {
                var v = p.mesh.vertices; var n = p.mesh.normals; var t = p.mesh.tangents; var u = p.mesh.uv; var had = new Dictionary<int, int>(); int start = tris.Count;
                foreach (int i in p.mesh.GetTriangles(p.sub)) { if (!had.TryGetValue(i, out int k)) { had[i] = k = at.Count; at.Add(p.m.MultiplyPoint3x4(v[i])); up.Add(p.m.MultiplyVector(n[i]).normalized); var s = t.Length > 0 ? t[i] : new Vector4(1, 0, 0, 1); Vector3 d = p.m.MultiplyVector(s).normalized; side.Add(new Vector4(d.x, d.y, d.z, s.w)); pic.Add(u[i]); which.Add(new Vector2(p.kind * 3 + p.step, 0)); } tris.Add(k); }
                list.Add(new Woods.Part { kind = p.kind, step = p.step, start = start, count = tris.Count - start });
            }
            var mesh = new Mesh { name = look.name + (parts[0].step == 2 ? " far" : ""), indexFormat = at.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; mesh.SetVertices(at); mesh.SetNormals(up); mesh.SetTangents(side); mesh.SetUVs(0, pic); mesh.SetUVs(3, which); mesh.SetTriangles(tris, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, keep); return new Woods.Bulk { look = look, mesh = mesh, parts = list.ToArray() };
        }

        static void Trees()
        {
            var w = Body("Woods", world).gameObject.AddComponent<Woods>(); var kinds = new List<Woods.Kind>(); var parts = new List<(Material look, int kind, int step, Mesh mesh, int sub, Matrix4x4 m)>(); string keep = Root + "/Prefabs/Woods.asset"; AssetDatabase.DeleteAsset(keep); AssetDatabase.CreateAsset(new Mesh { name = "Woods" }, keep);
            int Kind(string name, float[] until, bool shadow, params string[] models)
            {
                var k = new Woods.Kind { name = name, until = until, shadow = shadow };
                for (int i = 0; i < models.Length; i++) { var f = Asset(models[i]).GetComponentInChildren<MeshFilter>(); var mats = f.GetComponent<MeshRenderer>().sharedMaterials; k.tall = Mathf.Max(k.tall, Mathf.Abs(f.transform.localToWorldMatrix.MultiplyVector(f.sharedMesh.bounds.size).y)); for (int s = 0; s < f.sharedMesh.subMeshCount; s++) parts.Add((Wild(mats[Mathf.Min(s, mats.Length - 1)].name, keep), kinds.Count, i, f.sharedMesh, s, f.transform.localToWorldMatrix)); }
                kinds.Add(k); return kinds.Count - 1;
            }
            var firs = Enumerable.Range(0, 4).Select(i => Kind("Fir" + i, new[] { 17f, 52f, 200f }, true, "Fir" + i + "_0", "Fir" + i + "_1", "Fir" + i + "_2")).ToArray(); int G(string n, float far) => Kind(n, new[] { far }, false, n);
            int[] ferns = { G("Fern0", 44), G("Fern1", 44) }, grass = { G("Sward0", 30), G("Sward1", 32), G("Sward2", 36) }, bush = { G("Shrub0", 62), G("Shrub1", 62), G("Shrub2", 62) }, herbs = { G("Herb0", 28), G("Weed0", 28) }, rocks = Enumerable.Range(0, 5).Select(i => G("RockA" + i, 90)).Concat(Enumerable.Range(0, 4).Select(i => G("RockB" + i, 60))).ToArray();
            int T(string n, float far = 200) => Kind(n, new[] { 17f, 52f, far }, true, n + "_0", n + "_1", n + "_2"); int[] pine = { T("Pine0"), T("Pine1") }, dead = { T("Dead0"), T("Dead1", 120) }, bald = { T("Broad0"), T("Broad1") }; int young = T("Young0", 95), old = T("Fir4");
            int[] thorns = { G("Bramble0", 46), G("Bramble1", 40) }, saps = { G("Sapling0", 58), G("Sapling1", 52) }, sticks = { G("Stick0", 34), G("Stick1", 26), G("Stick2", 44) }, shrooms = { G("Shroom0", 13), G("Shroom1", 13) }; int roots = G("Roots0", 30); bool Big(int k) => kinds[k].until.Length == 3; var thick = new Dictionary<int, float>(); foreach (var (k, r) in new[] { (firs[0], 0.26f), (firs[1], 0.26f), (firs[2], 0.26f), (firs[3], 0.12f), (pine[0], 0.31f), (pine[1], 0.27f), (dead[0], 0.24f), (dead[1], 0.29f), (bald[0], 0.40f), (bald[1], 0.34f), (young, 0.06f), (old, 0.24f) }) thick[k] = r;
            // Which tree stands where. The forest is not one plantation: pines with bare trunks here, old trees without leaves there, and in the dark stretch before the tunnel a lot of it is dead.
            var wild = new System.Random(5050); float W(float a, float b) => Mathf.Lerp(a, b, (float)wild.NextDouble());
            int Sort(int kind, float s, float side)
            {
                float a = Mathf.Abs(side), stand = Mathf.PerlinNoise(s * 0.019f + 130, side > 0 ? 3.3f : 7.7f), roll = W(0, 1), pick = W(0, 1); if (kind == firs[3]) return roll < 0.5f ? young : kind; if (a > 34) return roll < 0.3f ? old : kind; bool dark = s > 410 && s < 612;
                if (dark && roll < 0.30f) return dead[pick < 0.65f ? 0 : 1]; if (roll > 0.95f) return dead[pick < 0.5f ? 0 : 1]; if (stand > 0.54f && roll < 0.74f) return pine[pick < 0.55f ? 0 : 1]; if (a > 9.2f && a < 26 && roll < (stand < 0.36f ? 0.46f : dark ? 0.42f : 0.12f)) return bald[pick < 0.55f ? 0 : 1]; return pick < 0.3f ? old : kind;
            }
            var list = new List<(float s, Vector4 p, float size, byte kind)>(); var trunks = new List<Vector3>();
            bool Free(Vector3 p, float s, float keepOff) { float n = Road.Near(p); return Mathf.Abs(Road.Side(p, n)) > keepOff && (Mathf.Abs(n - s) < 25 || Mathf.Abs(Road.Side(p, n)) > 12); }
            bool Add(int kind, float s, float side, float size, float sink = 0) { var p = Road.At(s, side, out _); p.y = Drawn(s, side); float turn = D(0, 360); if (Clear(s, side, kinds[kind].until.Length < 3)) return false; list.Add((s, new Vector4(p.x, p.y - sink, p.z, turn), size, (byte)kind)); return true; }
            // Trees: a loose edge, then a dark wall of trunks. They end where the industrial area begins.
            for (float s = Road.Before + 1; s < 706; s += 3.9f) foreach (var q in new[] { -1f, 1f }) for (float a = 8.4f; a < 50; a += a < 20 ? 3.9f : 5f)
            {
                float ss = s + D(-1.8f, 1.8f), side = q * (a + D(-1.6f, 1.6f)); float open = Mathf.PerlinNoise(ss * 0.031f + 5, a * 0.05f + (q > 0 ? 9 : 40)); if (open < 0.24f || ss > 660 && D(0, 1) < (ss - 660) / 45) continue; if (a < 9 && D(0, 1) < 0.35f || D(0, 1) < 0.12f) continue; var p = Road.At(ss, side, out _); if (q < 0 && a < 9.8f && NearPole(ss)) continue; if (!Free(p, ss, 7.4f) || ss > -56 && ss < -47 && Mathf.Abs(side) < 13) continue;
                int kind = a < 11 && D(0, 1) < 0.5f || D(0, 1) < 0.16f ? 3 : dice.Next(3); float size = D(0.82f, 1.22f); int what = Sort(firs[kind], ss, side); if (Add(what, ss, side, size, 0.12f) && Mathf.Abs(side) < 16) { trunks.Add(new Vector3(p.x, thick[what] * size, p.z)); if (what != young && what != firs[3] && W(0, 1) < 0.62f) Add(roots, ss, side, size * thick[what] * 3.6f, 0.05f); if (Mathf.Abs(side) < 13 && W(0, 1) < 0.3f) Add(shrooms[wild.Next(2)], ss + W(-0.7f, 0.7f), side - q * W(0.5f, 0.9f), W(0.8f, 1.5f), 0.01f); }
            }
            // The two that caught the float.
            foreach (var (n, k, size) in new[] { (0, 0, 1.15f), (1, 2, 1.1f) }) { var p = StuckTrunk(n); list.Add((Road.Near(p), new Vector4(p.x, p.y - 0.12f, p.z, n * 77 + 20), size, (byte)firs[k])); trunks.Add(new Vector3(p.x, 0.26f * size, p.z)); }
            // The railway bank cuts through the forest. Its slopes were bare, and beside them you saw past the last trees to the painted ones far behind.
            {
                var own = new System.Random(674); float O(float a, float b) => Mathf.Lerp(a, b, (float)own.NextDouble()); int more = list.Count; bool Close(Vector3 p, float d) { foreach (var q in list) if (Big(q.kind)) { float x = q.p.x - p.x, z = q.p.z - p.z; if (x * x + z * z < d * d) return true; } return false; }
                void Plant(int kind, float s, float side, float size, float sink) { var p = Road.At(s, side, out _); float up = Mathf.Abs(s - tunnel) < 13 ? BankHigh(s - tunnel, side) : 0; list.Add((s, new Vector4(p.x, p.y + up - sink, p.z, O(0, 360)), size, (byte)kind)); if (Big(kind) && Mathf.Abs(side) < 16 && up < 0.3f) trunks.Add(new Vector3(p.x, 0.26f * size, p.z)); }
                foreach (var q in new[] { -1f, 1f })
                {
                    // Close rows of trees before and behind the bank.
                    for (float s = 636; s < 714; s += 3.7f) for (float a = 13.5f; a < 56; a += 4.2f) { float ss = s + O(-1.5f, 1.5f), side = q * (a + O(-1.6f, 1.6f)), ds = ss - tunnel; if (Mathf.Abs(ds) < 13.4f || ds > 0 && Mathf.Abs(side) < 17 || ss > 704 && Mathf.Abs(side) < 30 || O(0, 1) < 0.1f) continue; var p = Road.At(ss, side, out _); if (Close(p, 2.7f)) continue; Plant(firs[own.Next(3)], ss, side, O(0.9f, 1.28f), 0.12f); }
                    // On the slopes: young firs, shrubs and ferns. Nothing between the rails.
                    for (float ds = -12.4f; ds <= 12.4f; ds += 1.3f) for (float a = 10.4f; a < 56; a += 1.5f)
                    {
                        float d = ds + O(-0.6f, 0.6f), side = q * (a + O(-0.7f, 0.7f)), s = tunnel + d; if (Mathf.Abs(d) < 2.2f) continue; float roll = O(0, 1); bool front = d < 0 && a < 14f; if (roll < 0.07f && !front && Mathf.Abs(d) > 4) { var p = Road.At(s, side, out _); if (!Close(p, 2.6f)) Plant(firs[own.Next(4)], s, side, O(0.5f, 0.95f), 0.25f); } else if (roll < 0.17f) Plant(bush[own.Next(3)], s, side, O(0.6f, 1.15f), 0.12f); else if (roll < 0.33f) Plant(ferns[own.Next(2)], s, side, O(0.9f, 1.6f), 0.08f); else if (roll < 0.62f) Plant(grass[own.Next(3)], s, side, O(1f, 1.9f), 0.05f);
                    }
                }
                // Where the bank was cut open the rock looks out, with ferns at its foot.
                foreach (var (d, side, k, size) in new[] { (-8.4f, -9.9f, 1, 1.5f), (-6.2f, -10.9f, 3, 1.9f), (-4.4f, -9.4f, 0, 1.4f), (-5.3f, -13.3f, 2, 1.7f), (-10.9f, -11.6f, 4, 1.2f), (-8.2f, -14.8f, 0, 1.5f), (-7.4f, 9.6f, 2, 1.7f), (-5.2f, 10.9f, 0, 1.8f), (-4.3f, 9.2f, 4, 1.3f), (-9.8f, 11.0f, 3, 1.4f), (-6.4f, 13.6f, 1, 1.8f), (-11.3f, 9.8f, 5, 1.3f), (6.2f, -10.2f, 1, 1.6f), (8.4f, -9.6f, 3, 1.3f), (10.6f, -12.2f, 2, 1.4f), (5.0f, 9.8f, 0, 1.6f), (7.7f, 11.0f, 4, 1.7f), (9.9f, 9.7f, 2, 1.2f) }) { Plant(rocks[k], tunnel + d, side, size, 0.32f * size); for (int i = 0; i < 3; i++) Plant(i == 2 ? bush[own.Next(3)] : ferns[own.Next(2)], tunnel + d + Mathf.Sign(d) * O(0.5f, 1.3f) * size, side + O(-1.2f, 1.2f) * size, O(0.9f, 1.5f), 0.1f); }
                Debug.Log("[MonsterSuit] at the tunnel: " + (list.Count - more) + " more plants, " + list.Skip(more).Count(q => Big(q.kind)) + " of them trees");
            }
            // What grows between them, thick beside the road where there is light.
            for (float s = Road.Before + 1; s < 720; s += 1.25f) foreach (var q in new[] { -1f, 1f })
            {
                for (int i = 0; i < 4; i++) { float a = 5.2f + Mathf.Pow(D(0, 1), 1.6f) * 13f, ss = s + D(-0.6f, 0.6f); float patch = Mathf.PerlinNoise(ss * 0.09f + 70, a * 0.14f + q * 8); var p = Road.At(ss, q * a, out _); if (!Free(p, ss, 4.7f)) continue; if (patch > 0.56f) { if (D(0, 1) < 0.55f) Add(ferns[dice.Next(2)], ss, q * Mathf.Max(a, 5.9f), D(0.8f, 1.5f), 0.02f); } else if (patch < 0.42f) Add(grass[dice.Next(3)], ss, q * a, D(0.75f, 1.4f), 0.01f); else if (D(0, 1) < 0.4f) Add(herbs[dice.Next(2)], ss, q * a, D(0.9f, 1.6f), 0.01f); }
                if (D(0, 1) < 0.13f) Add(bush[dice.Next(3)], s, q * D(7.6f, 17), D(0.6f, 1.05f), 0.05f); if (D(0, 1) < 0.075f) Add(rocks[dice.Next(5)], s, q * D(8.6f, 20), D(0.35f, 0.95f), 0.25f); if (D(0, 1) < 0.1f) Add(rocks[5 + dice.Next(4)], s, q * D(5.6f, 12), D(0.2f, 0.6f), 0.08f);
            }
            // What lies and creeps on the floor of the forest: brambles in thickets, branches that came down, small trees that wait for light. Further in it goes on, thinner, because one sees between bare trunks.
            for (float s = Road.Before + 1; s < 712; s += 1.6f) foreach (var q in new[] { -1f, 1f })
            {
                float a = W(6.4f, 15f), ss = s + W(-0.8f, 0.8f), patch = Mathf.PerlinNoise(ss * 0.055f + 300, q * 6 + 11); var p = Road.At(ss, q * a, out _); if (!Free(p, ss, 5.6f)) continue; if (patch > 0.55f && W(0, 1) < 0.8f) { Add(thorns[wild.Next(2)], ss, q * Mathf.Max(a, 7.2f), W(0.75f, 1.35f), 0.05f); if (W(0, 1) < 0.5f) Add(thorns[wild.Next(2)], ss + W(-1, 1), q * (Mathf.Max(a, 7.2f) + W(0.8f, 1.6f)), W(0.7f, 1.2f), 0.05f); }
                if (W(0, 1) < 0.20f) Add(sticks[wild.Next(3)], s, q * W(5.4f, 17f), W(0.7f, 1.25f), 0.03f); if (W(0, 1) < 0.10f) Add(saps[wild.Next(2)], s, q * W(7.2f, 18f), W(0.6f, 1.15f), 0.06f); if (W(0, 1) < 0.05f) Add(young, s, q * W(7.4f, 16f), W(0.45f, 1f), 0.06f); if (W(0, 1) < 0.03f) Add(sticks[1], s, q * W(3.4f, 4.6f), W(0.5f, 0.8f), 0.0f);
                for (int i = 0; i < 2; i++) { float b = W(17.5f, 33f); float far = W(0, 1); Add(far < 0.42f ? ferns[wild.Next(2)] : far < 0.6f ? thorns[wild.Next(2)] : far < 0.72f ? saps[wild.Next(2)] : far < 0.82f ? sticks[2] : far < 0.9f ? young : bush[wild.Next(3)], s + W(-0.8f, 0.8f), q * b, W(0.9f, 1.5f), 0.04f); }
            }
            // Weeds along the walls of the industrial area.
            // Nobody has cut the edge of this road for years: low grass in patches from the gravel to the ditch, thick where the ground is wet, open in between.
            {
                var own = new System.Random(3131); float O(float a, float b) => Mathf.Lerp(a, b, (float)own.NextDouble());
                for (float s = Road.Before + 2; s < 700; s += 0.62f) foreach (var q in new[] { -1f, 1f })
                {
                    float patch = Mathf.PerlinNoise(s * 0.075f + 900, q * 5 + 21), a = 3.95f + Mathf.Pow(O(0, 1), 0.8f) * 3.6f, ss = s + O(-0.4f, 0.4f), roll = O(0, 1), size = O(0.5f, 1.0f), one = O(0, 1); if (patch < 0.40f || roll > (patch - 0.40f) * 4.5f + 0.25f) continue; var p = Road.At(ss, q * a, out _); if (!Free(p, ss, 3.8f)) continue;
                    if (one < 0.80f) Add(grass[own.Next(3)], ss, q * a, size * Mathf.Lerp(0.75f, 1.45f, (a - 3.95f) / 3.6f), 0.02f); else if (one < 0.93f) Add(herbs[own.Next(2)], ss, q * a, size, 0.02f); else if (a > 5.2f) Add(ferns[own.Next(2)], ss, q * a, size, 0.02f);
                }
            }
            for (float s = 706; s < 896; s += 0.9f) foreach (var q in new[] { -1f, 1f }) { if (D(0, 1) < 0.62f) Add(grass[dice.Next(3)], s, q * (D(0, 1) < 0.6f ? D(4.6f, 6f) : D(8.5f, 11f)), D(0.9f, 1.7f), 0.01f); if (D(0, 1) < 0.1f) Add(herbs[dice.Next(2)], s, q * D(4.8f, 11), D(1f, 1.8f)); }
            foreach (var (s, side, k) in new[] { (716f, 14f, 0), (722f, 19f, 2), (712f, -15f, 1), (724f, -18f, 0), (708f, 9.5f, 3), (842f - 60, 17f, 3) }) Add(firs[k], s, side, D(0.8f, 1), 0.1f);
            Grow((kind, p, size) => list.Add((Road.Length + p.z - Road.Gate.z, new Vector4(p.x, p.y, p.z, D(0, 360)), size, (byte)kind)), firs, grass, ferns, bush, herbs, rocks, pine, dead, bald, thorns, saps, sticks, shrooms, young, old); var sorted = list.OrderBy(q => q.s).ToList(); w.from = Road.Before - 10; int pieces = Mathf.CeilToInt((Road.Length + 160 - w.from) / Woods.Piece) + 2; w.starts = new int[pieces]; int at = 0; for (int i = 0; i < pieces; i++) { while (at < sorted.Count && sorted[at].s < w.from + i * Woods.Piece) at++; w.starts[i] = at; } w.starts[pieces - 1] = sorted.Count;
            w.kinds = kinds.ToArray(); w.bulks = parts.GroupBy(q => (q.look, q.step == 2 && kinds[q.kind].until.Length == 3)).Select(q => Melt(q.Key.look, q.OrderBy(p => p.step).ToList(), keep)).ToArray(); w.places = sorted.Select(q => q.p).ToArray(); w.sizes = sorted.Select(q => q.size).ToArray(); w.kind = sorted.Select(q => q.kind).ToArray(); foreach (var (x, z, r) in new[] { (-14.6f, -146f, 0.7f), (-14.9f, -143.2f, 0.7f), (-3.6f, -148f, 0.7f), (-3.2f, -82.4f, 0.7f), (-15f, -88.4f, 0.7f), (-1.2f, -81f, 0.6f) }) posts.Add(new Vector3(x, r, z)); w.trunks = trunks.Concat(posts).ToArray(); Debug.Log("[MonsterSuit] forest: " + sorted.Count(q => Big(q.kind)) + " trees, " + sorted.Count(q => !Big(q.kind)) + " plants and rocks");
        }
    }
}
