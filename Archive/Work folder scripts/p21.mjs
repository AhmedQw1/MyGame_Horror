import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');const crlf=t.includes('\r\n');if(crlf)t=t.replace(/\r\n/g,'\n');if(t.split(a).length!=2)throw f+': '+t.split(a).length+' '+a.slice(0,80);t=t.replace(a,()=>b);fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t);};
const O='Editor/Outside.cs';
rep('Scripts/Road.cs','Before = -70f','Before = -300f');
// the tree across the road is the real end; the number behind it only catches a car that finds a way around
rep('Scripts/Van.cs','if (Along < -44f) Out(turn * Vector3.forward, -44f - Along);','if (Along < Back) Out(turn * Vector3.forward, Back - Along);');
rep('Scripts/Van.cs','public const float Top = 15.5f, Base = 2.37f;','public const float Top = 15.5f, Base = 2.37f, /* nobody drives back further than this: a fallen tree lies across the road */ Back = -47f;');
rep(O,'posts.Clear(); Ground(); Things();','posts.Clear(); Ground(); Land(); Things();');
rep(O,'static void Things() { Street(); Poles(); Edges(); Town(); Front(); Signs(); }','static void Things() { Street(); Poles(); Edges(); Town(); Gaps(); Front(); Signs(); FarTrees(); }');
rep(O,'        static Material Skin()\n',`
        // ---------- everything beyond the forest ----------

        /// <summary>How far a point is from the road, and for the land behind the factory how far from its walls.</summary>
        static float Off(Vector3 p, out float s, out float side)
        {
            s = Road.Near(p); if (p.z > Road.Gate.z - 0.5f) { float dx = Mathf.Max(0, Mathf.Abs(p.x + 9) - 53), dz = Mathf.Max(0, p.z - 40); side = Mathf.Sign(p.x + 9) * 52; return 52 + Mathf.Sqrt(dx * dx + dz * dz); }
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
        static void FarTrees()
        {
            var rnd = new System.Random(88); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); var m = Mat("Treeline"); const float w = 64, h = 16; int count = 0;
            void Card(Vector3 p, Vector3 look, float size) { p.y = High(p, out _, out float far); if (far < 50) return; var r = Vector3.Cross(Vector3.up, look).normalized * (rnd.Next(2) == 0 ? 1 : -1); using (Track("backdrop trees")) Face(m, p + Vector3.up * (h * size * 0.5f - 1.6f), r * w * size, Vector3.up * h * size, p, 0, true); count++; }
            foreach (var (d0, d1, step, size) in new[] { (57f, 64f, 30f, 0.86f), (84f, 98f, 38f, 1.02f), (128f, 150f, 46f, 1.2f) })
                for (float s = Road.Before; s < Road.Length - 6; s += step) foreach (var q in new[] { -1f, 1f })
                {
                    float d = R(d0, d1); var c = Road.At(s + R(-5, 5), out var t); var p = c + t * Vector3.right * d * q; bool town = s > 640; if (town && d < 80) p += t * Vector3.right * q * 22; if (Off(p, out _, out _) < d - 6) continue; Card(p, c - p, size * R(0.92f, 1.1f));
                }
            // Behind the factory, for whoever looks up from the yard.
            for (float a = -100; a <= 100; a += 14) foreach (var d in new[] { 104f, 150f }) { var dir = Quaternion.Euler(0, a, 0) * Vector3.forward; var p = V(-9, 0, -8) + dir * d; Card(p, -dir, d < 120 ? 1 : 1.25f); }
            Debug.Log("[MonsterSuit] far forest: " + count + " pictures");
        }

        static Material Skin()
`);
// industrial area
rep(O,'        static void Silo(Vector3 at, float r, float h)\n        {\n',`        /// <summary>What closes the openings between the halls, so that no look ends in nothing: walls with gates, fences, containers, and a second row of halls behind them.</summary>
        static void Gaps()
        {
            // The second row. It stands wall to wall.
            foreach (var (look, trim, x, z0, z1, deep, h, roof, glass, seed) in new[] {
                ("wall slab", "wall slab", 31f, -99f, -37.5f, 16f, 9.6f, 0, true, 21), ("wall corrugated", "rust", 32f, -162f, -99f, 18f, 10.8f, 1, false, 22), ("wall old brick", "wall slab", 34f, -238f, -162f, 18f, 12.6f, 0, true, 23),
                ("wall brick", "wall slab", -50f, -101f, -37.5f, 16f, 10.4f, 0, true, 24), ("wall sheet", "rust", -48f, -160f, -101f, 18f, 9.4f, 1, false, 25), ("wall old brick", "wall brick", -51f, -238f, -160f, 18f, 13f, 0, true, 26) }) Hall(look, trim, x, z0, z1, deep, h, roof, glass, -1, seed);
            // A yard wall with piers and a closed gate. Gate says where the middle of the gate is, as a z.
            void Wall(string look, float x, float z0, float z1, float h, float gate)
            {
                using var track_ = Track("house wall"); float q = x > Road.Gate.x ? -1 : 1; var room = V(x, 2, (z0 + z1) / 2); void Part(float a, float b) { if (b - a < 0.05f) return; Beam(look, V(x, h / 2, (a + b) / 2), new Vector3(0.3f, h, b - a), null, 1, room); Beam("wall slab", V(x, h + 0.06f, (a + b) / 2), new Vector3(0.44f, 0.14f, b - a), null, 1, room); }
                if (gate == 0) Part(z0, z1); else { Part(z0, gate - 2f); Part(gate + 2f, z1); foreach (var s in new[] { -1, 1 }) { Beam(look, V(x, h / 2 + 0.15f, gate + s * 2.2f), new Vector3(0.6f, h + 0.3f, 0.6f), null, 1, room); Beam("wall slab", V(x, h + 0.36f, gate + s * 2.2f), new Vector3(0.74f, 0.14f, 0.74f), null, 1, room); Beam("wall sheet", V(x + q * 0.02f, 1.36f, gate + s * 0.98f), new Vector3(0.07f, 2.6f, 1.9f), null, 1, room); foreach (var y in new[] { 0.3f, 1.4f, 2.5f }) Beam("rust", V(x + q * 0.07f, y, gate + s * 0.98f), new Vector3(0.05f, 0.09f, 1.88f), null, 0, room); } Beam("rust", V(x + q * 0.12f, 1.25f, gate), new Vector3(0.05f, 0.1f, 1.1f), null, 0, room); }
            }
            Wall("wall old brick", 3.4f, -46.2f, -36.2f, 3.4f, -41.4f); Wall("wall brick", -20.4f, -48.2f, -36.2f, 3.5f, -42.6f); Wall("wall slab", 3f, -86.2f, -77.8f, 3f, -82f); Wall("wall slab", -21f, -92.2f, -83.8f, 2.8f, 0);
            Wall("wall slab", 15.8f, -150, -120, 3.6f, 0); Wall("wall brick", -31f, -150, -116, 3.4f, 0);
            // Containers, one or two high.
            void Stack(float x, float z, float yaw, int high, int c) { string[] looks = { "band red", "band blue", "band green", "rust" }; for (int i = 0; i < high; i++) Container(V(x + (i * 0.14f), i * 2.6f, z + i * 0.2f), yaw + i * 2.4f, looks[(c + i * 3) % 4]); }
            Stack(8.6f, -82f, 1, 2, 0); Stack(-27f, -88f, 91, 2, 1);
            Stack(-26f, -147.4f, 84, 2, 3); Stack(-25f, -134.6f, 90, 1, 3); Stack(-25.4f, -118.4f, 92, 2, 0);
            Stack(8f, -196.5f, 90, 2, 1); Stack(8.4f, -200f, 88, 1, 0); Stack(8f, -206.4f, 93, 2, 2); Stack(8.6f, -213f, 90, 1, 3); Stack(8.2f, -219.4f, 87, 2, 0); Stack(-26f, -198f, 90, 2, 2); Stack(-26.4f, -204.6f, 92, 1, 1); Stack(-26f, -211.4f, 88, 2, 0); Stack(-26.6f, -218f, 90, 2, 3); Stack(-26f, -224.4f, 93, 1, 1);
            Fence(V(3.5f, 0, -222), V(4.6f, 0, -238), true); Fence(V(-20.5f, 0, -226), V(-21.4f, 0, -238));
        }
        static void Silo(Vector3 at, float r, float h)
        {
`);
rep(O,'        static void Hall(string wall, string trim, float x, float z0, float z1, float deep, float h, int roof, bool glass, int door, int seed)\n        {\n','        static void Hall(string wall, string trim, float x, float z0, float z1, float deep, float h, int roof, bool glass, int door, int seed)\n        {\n            using var track_ = Track("house");\n');
rep(O,'Wall(6.4f, 44, 3.4f, "wall old brick"); Wall(-62, -24.4f, 3.4f, "wall old brick");','Wall(6.4f, 68, 3.4f, "wall old brick"); Wall(-86, -24.4f, 3.4f, "wall old brick");');
rep(O,'Chimney(V(20.5f, 4.9f, -12f), 24, 1.7f);','Chimney(V(20.5f, 5.2f, -12f), 24, 1.7f);');
// the tree that fell behind the car
rep(O,'            // A guard rail where the bank drops',`            // It came down right behind the car. Nobody goes back this way tonight.
            { var p = Road.At(-51.5f, 9.4f, out var t); Put("Fir1_0", p + Vector3.up * 0.42f, t * Quaternion.Euler(0, 7, 0) * Quaternion.Euler(0, 0, 88.5f), Vector3.one * 1.12f); for (float a = -9.5f; a <= 9.4f; a += 0.7f) { var q = Road.At(-51.5f - (9.4f - a) * -0.12f, a, out _); posts.Add(new Vector3(q.x, 0.5f, q.z)); } Lie("tree_stump_02", -50.6f, 10.6f, 40, 0.1f, 1.3f); }
            // A guard rail where the bank drops`);
rep(O,'if (!Free(p, ss, 7.4f)) continue;\n','if (!Free(p, ss, 7.4f) || ss > -56 && ss < -47 && Mathf.Abs(side) < 13) continue;\n');
rep(O,'fog.analyticFogDensity.Override(0.012f); fog.analyticFogColor.Override(new Color(0.012f, 0.017f, 0.024f));','fog.analyticFogDensity.Override(0.0135f); fog.analyticFogColor.Override(new Color(0.0135f, 0.0195f, 0.0285f));');
