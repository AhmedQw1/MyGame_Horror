import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
// Cloth that hangs in soft folds instead of a zigzag of flat boards.
let t=fs.readFileSync(R+'Editor/Shell.Show.cs','utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n');
const a=t.indexOf('            var d = b - a; int n = Mathf.Max(2, Mathf.RoundToInt(d.magnitude / fold)); var side = Vector3.Cross'); const b=t.indexOf('        }\n',a); if(a<0||b<0) throw 'drape';
t=t.slice(0,a)+`            // Every wave is round and has its own depth. The folds are narrow at the top, where the cloth is gathered, and wide at the hem.
            a.y = b.y = 0; var d = b - a; float W = d.magnitude, wave = fold * 2, seed = a.x * 1.7f + a.z * 3.1f + W; int waves = Mathf.Max(1, Mathf.RoundToInt(W / wave)), cols = waves * 9 + 1, rows = Mathf.Clamp(Mathf.RoundToInt((top - bottom) / 0.9f) + 1, 3, 9); wave = W / waves; var along = d / W; var side = Vector3.Cross(Vector3.up, along);
            var net = new Vector3[rows, cols]; float Rough(float x, float y) => Mathf.PerlinNoise(x + seed + 50, y + 9.3f) - 0.5f;
            for (int r = 0; r < rows; r++) for (int c = 0; c < cols; c++)
            {
                float t = r / (rows - 1f), s = c / (cols - 1f) * W, turn = s / wave * Mathf.PI * 2 + Rough(s / wave * 0.45f, t * 1.4f) * 2.2f, end = Mathf.Clamp01(Mathf.Min(s, W - s) / (wave * 0.5f)); float depth = deep * (0.72f + 0.9f * (Rough(s / wave * 0.37f + 20, 4) + 0.5f)) * Mathf.Lerp(1.12f, 0.8f, t);
                net[r, c] = a + along * (s - Mathf.Sin(turn * 2) * wave * 0.05f * end) + side * (Mathf.Sin(turn) * depth + Rough(s * 0.5f, t * 1.2f + 30) * deep * 0.7f * (1 - t)) + Vector3.up * (Mathf.Lerp(bottom, top, t) + (r == 0 ? Rough(s / wave * 0.8f, 60) * 0.03f + 0.012f : 0));
            }
            var mid = (a + b) / 2 + Vector3.up * ((top + bottom) / 2); Net(look, net, mid + side * 20, room ?? mid, 2); Net(look, net, mid - side * 20, room ?? mid, 0);
`+t.slice(b); fs.writeFileSync(R+'Editor/Shell.Show.cs',crlf?t.replace(/\n/g,'\r\n'):t);
let f=fs.readFileSync(R+'Editor/Furnish.cs','utf8'); const i=f.indexOf('            void Curtain(Vector3 a, Vector3 b, string look) {'), j=f.indexOf('\n',i); if(i<0) throw 'curtain';
f=f.slice(0,i)+`            void Curtain(Vector3 a, Vector3 b, string look) { Shell.Drape(look, a, b, 0.03f, 2.88f, 0.12f, 0.05f); Tube("brass", new[] { a + Vector3.up * 2.93f, b + Vector3.up * 2.93f }, 0.016f, 10); var d = b - a; int n = Mathf.Max(3, Mathf.RoundToInt(d.magnitude / 0.24f)); for (int i = 0; i <= n; i++) Lathe("brass", Vector3.Lerp(a, b, Mathf.Lerp(0.02f, 0.98f, i / (float)n)) + Vector3.up * 2.922f, d.normalized, Line(-0.005f, 0.017f, -0.005f, 0.03f, 0.005f, 0.03f, 0.005f, 0.017f), 14, 0); }`+(f[j-1]==='\r'?'\r':'')+f.slice(j); fs.writeFileSync(R+'Editor/Furnish.cs',f);
// Calm wood for furniture, columns and frames, smooth paint on rails and machines, a woven carpet.
ed('Editor/Art.cs',[[`{ "wood", T("wood_peeling_paint_weathered", 1.6f, "6a5238"`,`{ "carpet", T("poly_wool_herringbone", 1.1f, "6e1c22", 0.5f) }, { "carpet edge", T("poly_wool_herringbone", 1.1f, "8a6430", 0.5f) }, { "wood", T("wood_table_worn", 0.9f, "6a5038"`],[`{ "yellow", T("rusty_painted_metal", 1.6f, "9a7420", 0.8f)`,`{ "yellow", T("green_metal_rust", 1.4f, "9a7420", 0.8f)`],[`{ "redpaint", T("rusty_painted_metal", 1.6f, "7a231c", 0.8f)`,`{ "redpaint", T("green_metal_rust", 1.5f, "7a231c", 0.8f)`],[`{ "cloth black", T("velour_velvet", 0.8f, "17161a"`,`{ "cloth black", T("velour_velvet", 0.8f, "26262e"`]]);
// Round bulbs.
ed('Editor/Shell.cs',[[`PrimitiveType.Cylinder : PrimitiveType.Cube); g.name = "Glass";`,`PrimitiveType.Cylinder : Mathf.Abs(glassSize.x - glassSize.z) < 0.02f ? PrimitiveType.Sphere : PrimitiveType.Cube); g.name = "Glass";`]]);
ed('Editor/Furnish.Show.cs',[[`90 : 270, 3.4f, 0, Lamp.Kind.Main, true); Sconce(s * 11.848f, 3.1f, 48.1f, s < 0 ? 90 : 270, 3f, s < 0 ? 0.3f : 0, Lamp.Kind.Main, true); }`,`90 : 270, 7f, 0, Lamp.Kind.Main, true); Sconce(s * 11.848f, 3.1f, 48.1f, s < 0 ? 90 : 270, 7f, s < 0 ? 0.3f : 0, Lamp.Kind.Main, true); Sconce(s * 11.848f, 2.9f, 42.0f, s < 0 ? 90 : 270, 6f, 0, Lamp.Kind.Main, true); }`],
[`            Beam("cloth red", V(0, 0.006f, 34.9f), V(1.5f, 0.012f, 11.2f), null, 0); foreach (var s in new[] { -1, 1 }) Beam("cloth red", V(s * 7.75f, 0.006f, 34.2f), V(1.9f, 0.012f, 9.8f), null, 0);`,`            foreach (var (x, z, w, l) in new[] { (0f, 34.9f, 1.5f, 11.2f), (-7.75f, 34.2f, 1.9f, 9.8f), (7.75f, 34.2f, 1.9f, 9.8f) }) { Beam("carpet", V(x, 0.006f, z), V(w, 0.012f, l), null, 0); foreach (var s in new[] { -1, 1 }) { Beam("carpet edge", V(x + s * (w / 2 - 0.1f), 0.0075f, z), V(0.05f, 0.012f, l - 0.15f), null, 0); Beam("carpet edge", V(x, 0.0075f, z + s * (l / 2 - 0.1f)), V(w - 0.15f, 0.012f, 0.05f), null, 0); } }`],
[`Red(-11.85f, 3.2f, 38.4f, 90, 9); Red(11.35f, 4.4f, 40.85f, 180, 9);`,`foreach (var x in new[] { -9.4f, 9.4f }) Sconce(x, 2.3f, 29.152f, 0, 5f); Red(-11.85f, 3.2f, 38.4f, 90, 9); Red(11.35f, 4.4f, 40.85f, 180, 9);`]]);
ed('Editor/Furnish.Cellar.cs',[[`Red(-7.85f, -0.95f, 43.8f, 90, 6); Red(11.85f, -0.95f, 41.4f, 270, 6);`,`Sconce(9.9f, -0.9f, 48.848f, 180, 5f); Red(-7.85f, -0.95f, 43.8f, 90, 6); Red(11.85f, -0.95f, 41.4f, 270, 6);`]]);
// Farther from the ceiling, so that no light of the floor above mixes in.
ed('Editor/Setup.cs',[[`normalBias.value = 0.3f`,`normalBias.value = 0.4f`]]);
// One pass with more rays, evened out afterwards, instead of two passes.
ed('Editor/Factory.cs',[[`s.lightProbeSampleCountMultiplier = 2;`,`s.lightProbeSampleCountMultiplier = 4;`],[`            // Twice: the first time shows which points of light are far too bright, the second time fills them from their neighbours.
            for (int pass = 0; pass < 2; pass++)
            {
                foreach (var on in new[] { false, true })
                {
                    Power(on);`,`            foreach (var on in new[] { false, true })
                {
                    Power(on);`],[`                int marked = Calm.Mark(set); Say(marked + " points of light too bright"); if (marked == 0) break; EditorSceneManager.MarkSceneDirty(scene);
            }
`,`            Say(Calm.Smooth(set));
`]]);
