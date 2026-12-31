import fs from 'fs'; const D='st2/Assets/MonsterSuit/'; const E=(f,...rs)=>{ let t=fs.readFileSync(D+f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+' '+t.split(a).length+' '+a.slice(0,90); t=t.replace(a,()=>b); } fs.writeFileSync(D+f,t); };
E('Editor/Art.cs',[`            var m = Mat(look); var q = turn ?? Quaternion.identity; var where = room ?? at; var h = size / 2;
            for (int ax = 0; ax < 3; ax++)
                foreach (var s in new[] { -1, 1 })
                {
                    Vector3 n = Vector3.zero, r, u; n[ax] = s;
                    if (ax == 1) { r = Vector3.right * size.x; u = Vector3.forward * size.z * s; }
                    else if (ax == 0) { r = Vector3.forward * size.z * s; u = Vector3.up * size.y; }
                    else { r = Vector3.left * size.x * s; u = Vector3.up * size.y; }
                    Face(m, at + q * Vector3.Scale(n, h), q * r, q * u, where, shadows);
                }
        }`,`            var m = Mat(look); var q = turn ?? Quaternion.identity; var where = room ?? at; var h = size / 2; float thin = Mathf.Min(size.x, Mathf.Min(size.y, size.z)), cut = shadows == 3 || thin < 0.012f ? 0f : Mathf.Clamp(thin * 0.2f, 0.003f, 0.014f);
            // Nothing real has edges like a knife. Every edge is cut and shaded round, so it catches a thin line of light.
            var b = In(m, where, shadows); var corner = new int[3, 8]; var side = new (Vector3 r, Vector3 u)[6];
            for (int ax = 0; ax < 3; ax++)
                foreach (var s in new[] { -1, 1 })
                {
                    Vector3 n = Vector3.zero, r, u; n[ax] = s;
                    if (ax == 1) { r = Vector3.right; u = Vector3.forward * s; }
                    else if (ax == 0) { r = Vector3.forward * s; u = Vector3.up; }
                    else { r = Vector3.left * s; u = Vector3.up; }
                    var qr = q * r; var qu = q * u; var qn = q * n; side[ax * 2 + (s + 1) / 2] = (qr, qu); int first = b.v.Count;
                    foreach (var (cx, cy) in new[] { (-1, -1), (-1, 1), (1, 1), (1, -1) })
                    {
                        var to = n + r * cx + u * cy; var p = Vector3.Scale(to, h); for (int k = 0; k < 3; k++) if (k != ax) p[k] -= to[k] * cut; p = at + q * p;
                        corner[ax, (to.x > 0 ? 1 : 0) | (to.y > 0 ? 2 : 0) | (to.z > 0 ? 4 : 0)] = b.v.Count; b.v.Add(p); b.n.Add(qn); b.t.Add(new Vector4(qr.x, qr.y, qr.z, -1)); b.uv.Add(new Vector2(Vector3.Dot(p, qr), Vector3.Dot(p, qu)));
                    }
                    b.tri.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                }
            if (cut <= 0f) return;
            // The strips between two sides carry the picture of the first side on, so nothing is stretched.
            int Turned(int ax, int from, int c) { var (r, u) = side[from * 2 + (c >> from & 1)]; int k = corner[ax, c]; b.v.Add(b.v[k]); b.n.Add(b.n[k]); b.t.Add(new Vector4(r.x, r.y, r.z, -1)); b.uv.Add(new Vector2(Vector3.Dot(b.v[k], r), Vector3.Dot(b.v[k], u))); return b.v.Count - 1; }
            void Tri(int i, int j, int k) { var n = b.n[i] + b.n[j] + b.n[k]; bool ok = Vector3.Dot(Vector3.Cross(b.v[j] - b.v[i], b.v[k] - b.v[i]), n) > 0; b.tri.Add(i); b.tri.Add(ok ? j : k); b.tri.Add(ok ? k : j); }
            var next = new int[3, 8]; foreach (var (one, two) in new[] { (0, 1), (0, 2), (1, 2) }) { int along = 3 - one - two; for (int c = 0; c < 8; c++) { if ((c >> along & 1) != 0) continue; int e = c | 1 << along, p = Turned(two, one, c), o = Turned(two, one, e); if (one == 0) { next[two, c] = p; next[two, e] = o; } Tri(corner[one, c], corner[one, e], p); Tri(corner[one, e], o, p); } }
            for (int c = 0; c < 8; c++) Tri(corner[0, c], next[1, c], next[2, c]);
        }`]);
