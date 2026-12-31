import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }

// ---- glowing glass, taken from the lamp's own model
sub('Editor/Art.cs',[
 ['            bool Is(string folder) => File.Exists(ArtRoot + folder + key + "_color.jpg") || File.Exists(ArtRoot + folder + key + "_color.png");\n            string set = look != null ? "Surfaces/" + look.tex : Is("Signs/") ? "Signs/" + key : Is("Characters/") ? "Characters/" + key : "Props/" + key;',
  '            // "something lit red" is the picture of something, glowing red.\n            int lit = key.IndexOf(" lit "); string pure = lit > 0 ? key.Substring(0, lit) : key;\n            bool Is(string folder) => File.Exists(ArtRoot + folder + pure + "_color.jpg") || File.Exists(ArtRoot + folder + pure + "_color.png");\n            string set = look != null ? "Surfaces/" + look.tex : Is("Signs/") ? "Signs/" + pure : Is("Characters/") ? "Characters/" + pure : "Props/" + pure;'],
 ['if (key.StartsWith("Lit_")) m.SetTexture("_EmissionMap", color); Color? glow = look != null ? look.glow :','if (key.StartsWith("Lit_") || lit > 0) m.SetTexture("_EmissionMap", color); Color? glow = lit > 0 ? (key.EndsWith("red") ? new Color(1f, 0.10f, 0.045f) * 4.2f : key.EndsWith("cold") ? new Color(0.72f, 0.90f, 1f) * 3f : new Color(1f, 0.70f, 0.38f) * 3f) : look != null ? look.glow :'],
 ['mats.Clear(); batches.Clear(); files.Clear(); written.Clear();','mats.Clear(); batches.Clear(); files.Clear(); written.Clear(); glasses.Clear();'],
 ['        /// <summary>How far the lowest point of a model lies from its own zero point',
  `        static readonly Dictionary<string, Mesh> glasses = new Dictionary<string, Mesh>();
        /// <summary>The glass of a lamp as a mesh of its own, a hair bigger than in the model, so that it can be switched on. It lies where Put puts it.</summary>
        public static Mesh Glass(string name, int part, At anchor, float grow = 0.0015f)
        {
            string file = "Glass of " + name; if (glasses.TryGetValue(file, out var done) && done != null) return done; var asset = Asset(name); var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>(); var move = Matrix4x4.Translate(Center(asset, anchor));
            foreach (var f in asset.GetComponentsInChildren<MeshFilter>())
            {
                var own = f.GetComponent<MeshRenderer>().sharedMaterials; var m = move * f.transform.localToWorldMatrix; var from = f.sharedMesh; var V = from.vertices; var N = from.normals; var U = from.uv;
                for (int s = 0; s < from.subMeshCount; s++)
                {
                    if (own[Mathf.Min(s, own.Length - 1)].name != name + "_" + part) continue; var map = new Dictionary<int, int>(); var list = from.GetTriangles(s);
                    foreach (int i in list) { if (!map.TryGetValue(i, out int k)) { map[i] = k = v.Count; var o = m.MultiplyVector(N[i]).normalized; v.Add(m.MultiplyPoint3x4(V[i]) + o * grow); n.Add(o); uv.Add(U[i]); } tri.Add(k); }
                }
                if (m.determinant < 0) for (int i = 0; i < tri.Count; i += 3) (tri[i], tri[i + 1]) = (tri[i + 1], tri[i]);
            }
            if (tri.Count == 0) throw new System.Exception("no glass " + part + " in " + name);
            Folder(Root + "/Prefabs"); string path = Root + "/Prefabs/" + file + ".asset"; AssetDatabase.DeleteAsset(path); var mesh = new Mesh { name = file }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); mesh.RecalculateTangents(); AssetDatabase.CreateAsset(mesh, path); return glasses[file] = mesh;
        }

        /// <summary>How far the lowest point of a model lies from its own zero point`],
 // a carpet whose pile one can see
 ['{ "merry fur", T(','{ "carpet red", T("curly_teddy_natural", 0.42f, "4c161b", 0.3f) }, { "merry fur", T('],
]);
sub('Editor/Shell.cs',[
 [`            var q = Quaternion.Euler(0, yaw, 0); var at = new Vector3(x, y, z); Put("industrial_wall_lamp", at, yaw, 1, false, At.Back);
            var l = Make("Emergency lamp", at + q * new Vector3(0, 0, 0.09f), q * new Vector3(0, -0.35f, 1), Lamp.Kind.Emergency, red, power, 11f, 160, true, 0, Vector3.zero, new Vector3(0.09f, 0.2f, 0.06f), "lamp red"); l.transform.rotation = q; l.bulb.transform.rotation = Quaternion.LookRotation(q * new Vector3(0, -0.35f, 1)); l.bulb.transform.position += q * Vector3.forward * 0.16f;
        }`,
  `            Bulkhead("Emergency lamp", new Vector3(x, y, z), yaw, new Vector3(0, -0.35f, 1), Lamp.Kind.Emergency, red, power, 11f, 160, true, 0, "red");
        }
        /// <summary>A lamp behind bars on a wall. Its own ribbed glass glows, nothing is stuck in front of it. Aim is seen from the lamp.</summary>
        public static Lamp Bulkhead(string name, Vector3 at, float yaw, Vector3 aim, Lamp.Kind kind, Color c, float power, float range, float angle, bool shadow, float broken, string tone)
        {
            const string model = "industrial_wall_lamp"; var q = Quaternion.Euler(0, yaw, 0); Put(model, at, yaw, 1, false, At.Back); var l = Make(name, at + q * new Vector3(0, 0, 0.25f), q * aim, kind, c, power, range, angle, shadow, broken, Vector3.zero, Vector3.zero, "lamp on");
            var g = Body("Glass", l.transform); g.SetPositionAndRotation(at, q); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Glass(model, 1, At.Back); var r = g.gameObject.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; l.on = Mat(model + "_1 lit " + tone); l.off = Mat(model + "_1"); r.sharedMaterial = l.off; var room = Map.At(l.transform.position); r.renderingLayerMask = (room != null ? Map.Layer(room.index) : 0u) | 1u; l.glass = r; return l;
        }
        /// <summary>This lamp shines into another room too, where nothing is between them.</summary>
        public static void Also(Lamp l, string room) => l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers |= Map.Layer(Map.Get(room).index);`],
 ['public static void Sconce(float x, float y, float z, float yaw, float power,','public static Lamp Sconce(float x, float y, float z, float yaw, float power,'],
 ['l.glass.transform.rotation = q; // the shade hangs in front of its board, the bulb looks out below it','l.glass.transform.rotation = q; return l; // the shade hangs in front of its board, the bulb looks out below it'],
]);
sub('Editor/Furnish.Show.cs',[
 ['Sconce(12.12f, 2.1f, 36.6f, 90, 5f);','Also(Sconce(12.152f, 2.1f, 36.6f, 90, 8f), "Cellar"); Also(Sconce(12.152f, 2.1f, 33.4f, 90, 6f, 0.2f), "Cellar");'],
]);

// ---- the fire
sub('Editor/Furnish.cs',[
 ['Glow("Fire", new Vector3(21.2f, 0.9f, -10.6f), new Color(1f, 0.42f, 0.12f), 7, 8, Lamp.Kind.Always);','Shell.Make("Fire", new Vector3(20.8f, 0.85f, -10.6f), Vector3.down, Lamp.Kind.Always, new Color(1f, 0.42f, 0.12f), 6, 8, 180, false, 0, Vector3.zero, Vector3.zero, "lamp on", false);'],
 ['Lathe("ember", fire, west, Line(-0.8f, 0.33f, -0.78f, 0.2f, -0.76f, 0), 20, 0);','Face(Mat("Lit_Fire"), fire + new Vector3(0.78f, 0, 0), Vector3.back * 0.7f, Vector3.up * 0.7f, fire + west, 0, true);'],
 // the round stage
 ['Tube("wood", new[] { new Vector3(4.2f, 0, 16.4f), new Vector3(4.2f, 0.22f, 16.4f) }, 1.3f, 26, 0); Disc("cloth red", new Vector3(4.2f, 0.222f, 16.4f), 1.28f, 26); Solid("Stage", new Vector3(4.2f, 0.11f, 16.4f), new Vector3(2.1f, 0.22f, 2.1f));',
  'using (Track("round stage")) { var stage = new Vector3(4.2f, 0, 16.4f); Lathe("wood", stage, Vector3.up, Line(0, 1.3f, 0.03f, 1.3f, 0.04f, 1.26f, 0.165f, 1.26f, 0.175f, 1.31f, 0.212f, 1.31f, 0.222f, 1.3f, 0.222f, 1.13f), 44, 1); Disc("carpet red", stage + Vector3.up * 0.226f, 1.14f, 44); Lathe("brass", stage, Vector3.up, Line(0.221f, 1.165f, 0.23f, 1.16f, 0.23f, 1.128f, 0.224f, 1.12f), 44, 0); for (int i = 0; i < 18; i++) { float a = i * Mathf.PI / 9; Lathe("brass", stage + new Vector3(Mathf.Cos(a) * 1.258f, 0.102f, Mathf.Sin(a) * 1.258f), new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), Line(0, 0.012f, 0.006f, 0.009f, 0.009f, 0), 8, 0); } for (int i = 0; i < 6; i++) Solid("Stage", stage + Vector3.up * 0.111f, new Vector3(0.673f, 0.222f, 2.51f), Quaternion.Euler(0, i * 30, 0)); }'],
 // bollards of steel, not of wood
 ['foreach (var x in new[] { -13f, -5f }) { Beam("yellow", new Vector3(x, 0.5f, -23.2f), new Vector3(0.18f, 1, 0.18f)); }',
  'foreach (var x in new[] { -13f, -5f }) using (Track("bollard")) { var foot = new Vector3(x, 0, -23.2f); Lathe("yellow", foot, Vector3.up, Line(0, 0.09f, 0.9f, 0.09f, 0.955f, 0.074f, 0.985f, 0.042f, 0.995f, 0), 22); foreach (var h in new[] { 0.56f, 0.76f }) Lathe("black", foot, Vector3.up, Line(h, 0.09f, h, 0.0915f, h + 0.09f, 0.0915f, h + 0.09f, 0.09f), 22, 0); Beam("iron", foot + Vector3.up * 0.008f, new Vector3(0.32f, 0.016f, 0.32f)); foreach (var s in new[] { -1, 1 }) foreach (var t in new[] { -1, 1 }) Lathe("steel", foot + new Vector3(s * 0.125f, 0.016f, t * 0.125f), Vector3.up, Line(0, 0.016f, 0.014f, 0.016f, 0.016f, 0), 6, 0); Solid("Bollard", foot + Vector3.up * 0.5f, new Vector3(0.17f, 1f, 0.17f)); }'],
]);
sub('Editor/Works.cs',[
 ['o.fire = l; o.flames = Puff(','l.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>()\n#if VOLUMETRIC_FOG\n            .affectsVolumetricFog = false\n#endif\n            ; o.fire = l; o.flames = Puff('],
]);

// ---- outside
sub('Scripts/OpenAir.cs',[
 ['above = new Color(0.070f, 0.094f, 0.140f), beside = new Color(0.042f, 0.056f, 0.084f), below = new Color(0.020f, 0.024f, 0.032f)','above = new Color(0.135f, 0.181f, 0.270f), beside = new Color(0.116f, 0.155f, 0.232f), below = new Color(0.050f, 0.060f, 0.080f)'],
]);
sub('Editor/Outside.cs',[
 ['Solid("Street", V(-9, -0.47f, -46), V(70, 1, 20.4f));','Solid("Street", V(-9, -0.47f, -46.1f), V(70, 1, 20.2f));'],
 ['if (D(0, 1) < 0.16f) continue; Beam("wall slab", V(Road.Gate.x + q * 4.35f, -0.06f + D(-0.03f, 0.03f), z + 1.5f), new Vector3(0.24f, 0.42f, 2.94f), Quaternion.Euler(D(-1, 1), D(-1, 1), D(-3, 3)), 1); }',
  'if (D(0, 1) < 0.16f) continue; for (int i = 0; i < 4; i++) D(0, 1); /* the dice go on as they always did, or everything after this would lie somewhere else */ } Pavement();'],
 ['S("concrete_road_barrier", -14.6f, -146, 84); S("concrete_road_barrier", -14.9f, -143.2f, 97); S("concrete_road_barrier_02", -3.6f, -148, 100);','S("concrete_road_barrier", -14.6f, -146, 84, 0.12f); S("concrete_road_barrier", -14.9f, -143.2f, 97, 0.12f); S("concrete_road_barrier_02", -3.6f, -148, 100, 0.12f);'],
 ['S("concrete_road_barrier_02", -15f, -88.4f, 80);','S("concrete_road_barrier_02", -14.5f, -88.4f, 84, 0.12f);'],
 ['        /// <summary>What closes the openings between the halls, so that no look ends in nothing',
  `        /// <summary>Kerb stones with a pavement of slabs behind them. In front of a gate both run down to the road, the way they do where trucks drive in.</summary>
        static void Pavement()
        {
            var rnd = new System.Random(77); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble()); const float first = -205f, last = -38.4f;
            foreach (var q in new[] { -1f, 1f })
            {
                float x = Road.Gate.x + q * 4.35f; var gates = q > 0 ? new[] { -41.4f, -64.7f, -82f, -93.3f, -184.1f } : new[] { -42.6f, -66f, -108.8f, -162.2f }; var room = V(x, 2, -120);
                float Top(float z) { float d = Mathf.Min(z - first, last - z) + 2.4f; foreach (float g in gates) d = Mathf.Min(d, Mathf.Abs(z - g)); return Mathf.Lerp(0.018f, 0.125f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.5f, 3.7f, d))); }
                for (float part = first; part < last - 0.1f; part += 11.9f) using (Track("pavement"))
                {
                    float end = Mathf.Min(part + 11.9f, last);
                    for (float z = part; z < end - 0.05f; z += 0.85f) { float a = Top(z), b = Top(z + 0.85f), low = R(0, 1) < 0.07f ? R(0.01f, 0.03f) : 0; Beam("wall slab", V(x + R(-0.01f, 0.01f), (a + b) / 2 - 0.16f - low, z + 0.425f), V(0.17f, 0.32f, 0.838f), Quaternion.Euler(-Mathf.Atan2(b - a, 0.85f) * Mathf.Rad2Deg + R(-0.3f, 0.3f), R(-0.7f, 0.7f), R(-1.2f, 1.2f)), 1); }
                    for (float z = part; z < end - 0.05f; z += 0.85f) for (int k = 0; k < 2; k++) { float a = Top(z), b = Top(z + 0.85f), low = R(0, 1) < 0.1f ? R(0.006f, 0.022f) : 0; Beam("floor worn", V(x + q * (0.535f + k * 0.875f), (a + b) / 2 - 0.045f - low - k * 0.004f, z + 0.425f), V(0.862f, 0.08f, 0.838f), Quaternion.Euler(-Mathf.Atan2(b - a, 0.85f) * Mathf.Rad2Deg + R(-0.5f, 0.5f), R(-0.35f, 0.35f), R(-0.5f, 0.5f)), 1); }
                    // What people walk on: only the end of the street in front of the gate can be reached.
                    if (end > -56f) for (float z = part; z < end - 0.05f; z += 1.7f) Block("Pavement", V(x + q * 0.88f, (Top(z) + Top(z + 1.7f)) / 2 - 0.2f, z + 0.85f), V(1.94f, 0.4f, 1.7f));
                }
            }
        }
        /// <summary>What closes the openings between the halls, so that no look ends in nothing`],
]);
sub('Editor/Outside.Drive.cs',[
 ['P(3.0f, -0.1f, -2.9f), P(3.0f, 2.9f, -2.9f)','P(2.4f, -0.1f, -2.9f), P(2.4f, 2.9f, -2.9f)'],['P(3.0f, 2.45f, -2.9f + s * 0.052f)','P(2.4f, 2.45f, -2.9f + s * 0.052f)'],['P(3, 2.45f, -2.9f), 0, true); Beam("iron", P(3.0f, 2.45f, -2.9f)','P(2.4f, 2.45f, -2.9f), 0, true); Beam("iron", P(2.4f, 2.45f, -2.9f)'],['posts.Add(V(stop.x + 3, 0.12f, stop.z - 2.9f))','posts.Add(V(stop.x + 2.4f, 0.12f, stop.z - 2.9f))'],['Block("Bus sign", P(3, 1.4f, -2.9f)','Block("Bus sign", P(2.4f, 1.4f, -2.9f)'],
]);
sub('Editor/Grounds.cs',[
 ['Outer(red, false, -24, -1, -36.3f, -21.1f, 0, 4.2f, false); Outer(red, false, 6, 1, -36.3f, -21.1f, 0, 4.2f, false);','Outer(red, false, -24, -1, -36.3f, -20.8f, 0, 4.2f, false); Outer(red, false, 6, 1, -36.3f, -20.8f, 0, 4.2f, false);'],
 ['Outer(red, false, -24.4f, -1, -21.1f, -11.4f, 1, 10.4f, true);','Outer(red, false, -24.4f, -1, -21.42f, -11.4f, 1, 10.4f, true);'],
 [`Put("industrial_wall_lamp", at, yaw, 1, false, At.Back); bool red = kind == Lamp.Kind.Emergency; Out(Shell.Make("Door lamp", at + q * V(0, 0, 0.22f), q * V(0, -0.9f, 0.6f), kind, red ? Styles.Emergency : new Color(1f, 0.76f, 0.46f), red ? 7 : 9, 10, 150, false, red ? 0 : 0.3f, V(0, 0, -0.13f), V(0.09f, 0.2f, 0.06f), red ? "lamp red" : "lamp on")); }`,
  `bool red = kind == Lamp.Kind.Emergency; Out(Shell.Bulkhead("Door lamp", at, yaw, V(0, -0.9f, 0.6f), kind, red ? Styles.Emergency : new Color(1f, 0.76f, 0.46f), red ? 7 : 9, 10, 150, false, red ? 0 : 0.3f, red ? "red" : "warm")); }`],
 ['            Door(-22.27f, 2.75f, 16.5f, 270, Lamp.Kind.Always);','            // The path in the forest runs along the wall of the yard. One old lamp there is still on.\n            Goose(V(-24.31f, 3.35f, -30.2f), Vector3.left, 13, 0.45f, 0.75f, true, 10);\n            Door(-22.27f, 2.75f, 16.5f, 270, Lamp.Kind.Always);'],
]);
