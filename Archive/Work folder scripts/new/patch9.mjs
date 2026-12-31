// Stage 5: weather, wind in the bunting.
import fs from 'fs';const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',R=S+'st2/Assets/MonsterSuit/';let bad=0;
function f(p,list){let t=fs.readFileSync(p,'utf8');for(const [a,b] of list){const n=t.split(a).length-1;if(n!==1){console.log(p.split('/').pop(),n,'x',a.slice(0,90));bad++;continue}t=t.replace(a,()=>b)}fs.writeFileSync(p,t)}
let g=fs.readFileSync(R+'Editor/Grounds.cs','utf8'); const i=g.indexOf('            foreach (var (a, b) in new[] { (0, 1), (1, 2), (1, 3)'), j=g.indexOf('\n',i); if(i<0) throw 'bunting'; g=g.slice(0,i)+g.slice(j+1); g=g.replace('var poles = new[] { V(28.4f, 5, 8), V(28.6f, 5, 27), V(29f, 5, 42), V(42.6f, 5.2f, 25), V(52, 5, 8), V(52, 5, 34), V(41.6f, 5, 50) }; foreach','foreach'); fs.writeFileSync(R+'Editor/Grounds.cs',g);
f(R+'Editor/Outside.Drive.cs',[['        // ---------- what moves and what shines ----------\n',`        // ---------- wind and rain ----------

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
        /// <summary>The drizzle hangs around the viewer on two drums of air, the wind and the far sounds have no place at all.</summary>
        static void Weather_()
        {
            var t = Body("Weather", null); var w = t.gameObject.AddComponent<Weather>(); w.fair = Body("Fairground", t); w.fair.position = V(200, 20, 90); var r = Body("Drizzle", t); string path = Root + "/Prefabs/Rain.asset"; AssetDatabase.DeleteAsset(path); var mesh = new Mesh { name = "Rain" }; var v = new List<Vector3>(); var uv = new List<Vector2>(); var k = new List<Vector2>(); var tri = new List<int>();
            foreach (var (layer, radius, columns) in new[] { (0, 3.3f, 190), (1, 6.4f, 330) }) for (int i = 0; i <= 28; i++) { float a = i / 28f, x = Mathf.Sin(a * Mathf.PI * 2) * radius, z = Mathf.Cos(a * Mathf.PI * 2) * radius; int s = v.Count; for (int y = 0; y <= 1; y++) { v.Add(V(x, y == 0 ? -4 : 5.5f, z)); uv.Add(new Vector2(a * columns, y * 9.5f)); k.Add(new Vector2(layer, y)); } if (i < 28) tri.AddRange(new[] { s, s + 1, s + 2, s + 2, s + 1, s + 3 }); }
            mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetUVs(1, k); mesh.SetTriangles(tri, 0); mesh.bounds = new Bounds(Vector3.zero, V(14, 14, 14)); AssetDatabase.CreateAsset(mesh, path); r.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; w.rain = r.gameObject.AddComponent<MeshRenderer>(); w.rain.sharedMaterial = Saved("rain", "Monster Suit/Rain"); w.rain.shadowCastingMode = ShadowCastingMode.Off; w.rain.receiveShadows = false; w.rain.lightProbeUsage = LightProbeUsage.Off; w.rain.reflectionProbeUsage = ReflectionProbeUsage.Off; w.rain.enabled = false;
        }

        // ---------- what moves and what shines ----------
`],['            // He still waves.\n','            Bunting(on); Weather_();\n            // He still waves.\n']]);
f(R+'Editor/Sounds.cs',[['train|A|.7|0|A train far away";','train|A|.7|0|A train far away\nrain|A|.5|0|\nrain_roof|A|.5|0|";']]);
let r=fs.readFileSync(S+'new/Shaders/Rain.shader','utf8').replace('Cull Front ZWrite Off Blend One One','Cull Off ZWrite Off Blend One One'); fs.writeFileSync(S+'new/Shaders/Rain.shader',r);
console.log(bad?'NOT all':'ok');
