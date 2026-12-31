import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
let f=root+'Editor/Furnish.Show.cs', t=fs.readFileSync(f,'utf8'); const a=t.indexOf('        static void Machines()'); if(a<0) throw 'no Machines'; let i=t.indexOf('{',a), d=0, j=i; for(;j<t.length;j++){ if(t[j]=='{') d++; else if(t[j]=='}'){ d--; if(!d) break; } } let from=a; const c=t.lastIndexOf('\n',a-2); const line=t.slice(c+1,a-0); if(line.trim().startsWith('///')) from=c+1; console.log('removing', j-from, 'characters:', t.slice(from,from+160).replace(/\n/g,' | ')); fs.writeFileSync('C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/new/old_Machines.txt', t.slice(from,j+1)); t=t.slice(0,from)+t.slice(j+1).replace(/^\r?\n/,''); fs.writeFileSync(f,t);
f=root+'Editor/Art.Shapes.cs'; t=fs.readFileSync(f,'utf8'); const mark='        /// <summary>The shape of a ball to bump into, with the same holes.</summary>'; if(t.split(mark).length!==2) throw 'mark';
t=t.replace(mark,()=>`        /// <summary>A flat board sawn to a shape. Its front looks along z of the turn. The outline goes once around, either way. Both sides are painted, the edge stays bare.</summary>
        public static void Board(string front, string edge, Vector3 at, Quaternion turn, IList<Vector2> outline, float thick, int shadows = 1)
        { using var track_ = Track("board " + front);
            var p = outline.ToList(); float area = 0; for (int i = 0; i < p.Count; i++) { var a = p[i]; var c = p[(i + 1) % p.Count]; area += a.x * c.y - c.x * a.y; } if (area < 0) p.Reverse(); var tri = Ears(p); Vector3 W(Vector2 q, float z) => at + turn * new Vector3(q.x, q.y, z);
            foreach (int s in new[] { 1, -1 })
            {
                var n = turn * Vector3.forward * s; var r = turn * Vector3.right * -s; var b = In(Mat(front), at + n * 0.1f, shadows); int k = b.v.Count; foreach (var q in p) { b.v.Add(W(q, s * thick / 2)); b.n.Add(n); b.t.Add(new Vector4(r.x, r.y, r.z, -1)); b.uv.Add(new Vector2(-s * q.x, q.y)); }
                for (int i = 0; i < tri.Count; i += 3) b.tri.AddRange(s > 0 ? new[] { k + tri[i], k + tri[i + 1], k + tri[i + 2] } : new[] { k + tri[i], k + tri[i + 2], k + tri[i + 1] });
            }
            var e = In(Mat(edge), at, shadows); float along = 0; for (int i = 0; i < p.Count; i++)
            {
                var a = p[i]; var c = p[(i + 1) % p.Count]; var d = c - a; float L = d.magnitude; if (L < 1e-5f) continue; var n = turn * new Vector3(d.y, -d.x, 0).normalized; var r = turn * new Vector3(d.x, d.y, 0).normalized; int k = e.v.Count; foreach (var (q, z, u) in new[] { (a, thick / 2, along), (c, thick / 2, along + L), (c, -thick / 2, along + L), (a, -thick / 2, along) }) { e.v.Add(W(q, z)); e.n.Add(n); e.t.Add(new Vector4(r.x, r.y, r.z, -1)); e.uv.Add(new Vector2(u, z)); }
                bool way = Vector3.Dot(Vector3.Cross(e.v[k + 1] - e.v[k], e.v[k + 2] - e.v[k]), n) > 0; e.tri.AddRange(way ? new[] { k, k + 1, k + 2, k, k + 2, k + 3 } : new[] { k, k + 2, k + 1, k, k + 3, k + 2 }); along += L;
            }
        }
        /// <summary>Cuts a shape into triangles, one ear after the other.</summary>
        static List<int> Ears(IList<Vector2> p)
        {
            var left = Enumerable.Range(0, p.Count).ToList(); var tri = new List<int>(); float C(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); int guard = 0;
            while (left.Count > 3 && guard++ < 10000)
            {
                bool cut = false; for (int i = 0; i < left.Count; i++)
                {
                    int a = left[(i + left.Count - 1) % left.Count], b = left[i], c = left[(i + 1) % left.Count]; if (C(p[a], p[b], p[c]) <= 1e-9f) continue; bool free = true;
                    foreach (int o in left) if (o != a && o != b && o != c && C(p[a], p[b], p[o]) >= 0 && C(p[b], p[c], p[o]) >= 0 && C(p[c], p[a], p[o]) >= 0) { free = false; break; }
                    if (!free) continue; tri.AddRange(new[] { a, b, c }); left.RemoveAt(i); cut = true; break;
                }
                if (!cut) break;
            }
            tri.AddRange(left.Take(3)); return tri;
        }

`+mark); fs.writeFileSync(f,t); console.log('ok');
