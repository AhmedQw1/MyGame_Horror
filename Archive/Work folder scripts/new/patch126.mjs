// the sun visors are found by their shape, not by exact places
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/';
let p=E+'Works.Van.cs',t=fs.readFileSync(p,'utf8');
const a=t.indexOf('            bool Visor(int i) {'),b=t.indexOf('            const string path = Root + "/Prefabs/Van body.asset";'); if(a<0||b<0) throw 'x';
t=t.slice(0,a)+`            // The model has them as loose pieces: as wide as half the windshield and as high as a hand.
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                if (van.body.sharedMaterials[s].name != "VanIn") continue; var was = mesh.GetTriangles(s); var spot = new Dictionary<Vector3Int, int>(); var on = new int[p.Length]; var up = new List<int>(); int Top(int i) { while (up[i] != i) i = up[i] = up[up[i]]; return i; }
                foreach (int i in was) { var c = Vector3Int.RoundToInt(m.MultiplyPoint3x4(p[i]) * 5000f); if (!spot.TryGetValue(c, out int k)) { spot[c] = k = up.Count; up.Add(k); } on[i] = k; } for (int i = 0; i < was.Length; i += 3) { up[Top(on[was[i]])] = Top(on[was[i + 1]]); up[Top(on[was[i + 1]])] = Top(on[was[i + 2]]); }
                var box = new Dictionary<int, Bounds>(); foreach (int i in was) { int k = Top(on[i]); var v = m.MultiplyPoint3x4(p[i]); if (box.TryGetValue(k, out var q)) { q.Encapsulate(v); box[k] = q; } else box[k] = new Bounds(v, Vector3.zero); }
                var out_ = new HashSet<int>(box.Where(q => { Vector3 c = q.Value.center, z = q.Value.size; return Mathf.Abs(Mathf.Abs(c.x) - 0.5f) < 0.08f && z.x > 0.4f && z.x < 0.56f && z.y > 0.1f && z.y < 0.24f && z.z > 0.08f && z.z < 0.24f && c.y > 1.78f && c.y < 1.96f && c.z > 1.4f; }).Select(q => q.Key)); foreach (int k in out_) Debug.Log("[MonsterSuit] old sun visor: " + box[k].min.ToString("0.000") + " to " + box[k].max.ToString("0.000"));
                var keep = new List<int>(); for (int i = 0; i < was.Length; i += 3) if (out_.Contains(Top(on[was[i]]))) gone++; else { keep.Add(was[i]); keep.Add(was[i + 1]); keep.Add(was[i + 2]); } mesh.SetTriangles(keep, s);
            }
`+t.slice(b);
fs.writeFileSync(p,t);
