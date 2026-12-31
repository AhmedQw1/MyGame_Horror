import fs from 'fs';
let s=fs.readFileSync('art2/people.py','utf8'); fs.writeFileSync('art2/people_before_straps.py',s);
const a=s.indexOf("    def skin(p, lift=.012):"), b=s.indexOf("    only(mesh, ap, *extra); bpy.ops.object.join(); mesh.parent = arm; mouth(mesh)"); if(a<0||b<0)throw 1;
s=s.slice(0,a)+`    # Both lie on the skin: a smooth line through a few points, each pulled to the nearest place on the body.
    def lie(guide, n, lift):
        G = [Vector(p) for p in guide]; G = [G[0] * 2 - G[1]] + G + [G[-1] * 2 - G[-2]]; out = []
        for i in range(n):
            u = i / (n - 1) * (len(G) - 3); k = min(int(u), len(G) - 4); t = u - k; p0, p1, p2, p3 = G[k:k + 4]; out.append((p1 * 2 + (p2 - p0) * t + (p0 * 2 - p1 * 5 + p2 * 4 - p3) * t * t + (p1 * 3 - p0 - p2 * 3 + p3) * t ** 3) * .5)
        for _ in range(3):
            q = []
            for p in out: co, no, i, d = bvh.find_nearest(p); q.append(co + no * lift)
            out = [q[0]] + [(q[i - 1] + q[i] * 2 + q[i + 1]) / 4 for i in range(1, n - 1)] + [q[-1]]
        res = []
        for p in out: co, no, i, d = bvh.find_nearest(p); h = (p - co).dot(no); res.append(p + no * max(0, lift - h))
        return res
    def follow(o):
        W = {v.index: w for v, w in nearest_weights(o, mesh)}; o.vertex_groups.clear()
        for i, w in W.items():
            w = {n: x for n, x in w.items() if x > .02} or {'spine_03': 1}; t = sum(w.values())
            for n, x in w.items(): (o.vertex_groups.get(n) or o.vertex_groups.new(name=n)).add([i], x / t, 'REPLACE')
        return o
    nz = B['neck_01'].z; ny = B['neck_01'].y; extra = []; tl = Vector(Q[0][1].tolist()); tr = Vector(Q[0][-2].tolist())
    for e in (tl, tr):
        q = -1 if e.x < 0 else 1; extra.append(follow(strip_mesh(lie([e + Vector((0, 0, -.02)), (q * .1, ny - .13, nz - .09), (q * .085, ny - .02, nz + .01), (q * .05, ny + .06, nz + .03), (0, ny + .1, nz + .03)], 22, .008), .035, 'HushApron', 'spine_03')))
    extra.append(follow(strip_mesh(lie([(-.13, ny - .2, nz - .52), (-.125, ny - .2, nz - .28), (-.115, ny - .12, nz - .07), (-.085, ny, nz + .02), (0, ny + .1, nz + .05), (.085, ny, nz + .02), (.115, ny - .12, nz - .07), (.12, ny - .2, nz - .24), (.125, ny - .2, nz - .4)], 48, .017), .022, 'HushTape', 'spine_03')))
`+s.slice(b);
fs.writeFileSync('art2/people.py',s);
let h=fs.readFileSync('draft/HudView.cs','utf8'); const q='struggle.Show(on || watching);'; if(!h.includes(q))throw 2;
