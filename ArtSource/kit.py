# Palace parts and quest objects. Beveled shapes with tiling materials, in game axes, y = 0 on the floor, front = +z.
import bpy, bmesh, math, os, sys, json
import numpy as np
from mathutils import Vector, Matrix
A = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, A)
from sculpt import rot
OUT = A + '/out/Kit'; os.makedirs(OUT, exist_ok=True)
want = sys.argv[sys.argv.index('--') + 1:]
tau = math.tau
info = {}

class Kit:
    def __init__(s, name): s.name, s.bm, s.mats, s.uv = name, bmesh.new(), [], None; s.uvl = s.bm.loops.layers.uv.new('UVMap'); s.fixed = set()
    def mat(s, m):
        if m not in s.mats: s.mats.append(m)
        return s.mats.index(m)
    def add(s, V, F, m, smooth=False, UV=None):
        i = s.mat(m); vs = [s.bm.verts.new((-v[0], -v[2], v[1])) for v in V]; out = []
        for k, f in enumerate(F):
            if len(set(f)) < 3: continue
            try: q = s.bm.faces.new([vs[j] for j in f])
            except ValueError: continue
            q.material_index = i; q.smooth = smooth; out.append(q)
            if UV is not None:
                for l, j in zip(q.loops, f): l[s.uvl].uv = UV[j]
                s.fixed.add(q)
        return out
    def box(s, c, size, m, b=.012, R=None, taper=None):
        h = [x / 2 for x in size]; b = min(b, min(h) * .6); V = []
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1):
                    for ax in range(3): V.append([(h[i] - (0 if i == ax else b)) * (sx, sy, sz)[i] for i in range(3)])
        t = bmesh.new(); [t.verts.new(v) for v in V]; bmesh.ops.convex_hull(t, input=t.verts[:]); bmesh.ops.dissolve_limit(t, angle_limit=.02, verts=t.verts[:], edges=t.edges[:]); t.verts.index_update()
        V = np.array([v.co[:] for v in t.verts]); F = [tuple(v.index for v in f.verts) for f in t.faces]; t.free()
        if taper: V[:, 0] *= 1 + (taper - 1) * (V[:, 1] / size[1] + .5); V[:, 2] *= 1 + (taper - 1) * (V[:, 1] / size[1] + .5)
        if R is not None: V = V @ R.T
        s.add(V + np.array(c), F, m); return s
    def lathe(s, prof, m, at=(0, 0, 0), n=16, R=None, wave=None, caps=True):
        """prof: (height, radius) from the bottom up."""
        V, F = [], []
        for y, r in prof:
            for j in range(n): a = tau * j / n; q = r * (wave(a, y) if wave else 1); V.append((math.sin(a) * q, y, math.cos(a) * q))
        for i in range(len(prof) - 1):
            for j in range(n): k = (j + 1) % n; F.append((i * n + j, i * n + k, (i + 1) * n + k, (i + 1) * n + j))
        if caps: F.append(tuple(range(n))[::-1]); F.append(tuple((len(prof) - 1) * n + j for j in range(n)))
        V = np.array(V)
        if R is not None: V = V @ R.T
        s.add(V + np.array(at), F, m, True); return s
    def tube(s, pts, r, m, n=8, closed=False):
        P = [np.array(p, float) for p in pts]; N = len(P); r = r if isinstance(r, (list, tuple)) else [r] * N; V, F = [], []; u = None
        for i in range(N):
            d = P[(i + 1) % N if closed else min(i + 1, N - 1)] - P[(i - 1) % N if closed else max(i - 1, 0)]; d /= max(1e-9, np.linalg.norm(d))
            if u is None: u = np.cross(d, [0, 1, 0] if abs(d[1]) < .9 else [1, 0, 0])
            u = u - d * (u @ d); u /= np.linalg.norm(u); w = np.cross(d, u)
            for j in range(n): a = tau * j / n; V.append(P[i] + (u * math.cos(a) + w * math.sin(a)) * r[i])
        for i in range(N if closed else N - 1):
            for j in range(n): k = (j + 1) % n; q = (i + 1) % N; F.append((i * n + j, i * n + k, q * n + k, q * n + j))
        if not closed: F.append(tuple(range(n))[::-1]); F.append(tuple((N - 1) * n + j for j in range(n)))
        s.add(V, F, m, True); return s
    def ball(s, c, r, m, n=8, R=None):
        r = (r, r, r) if not isinstance(r, tuple) else r; V, F = [], []; w = n * 2
        for i in range(n + 1):
            for j in range(w): a, b = math.pi * i / n, tau * j / w; V.append((math.sin(a) * math.sin(b) * r[0], math.cos(a) * r[1], math.sin(a) * math.cos(b) * r[2]))
        for i in range(n):
            for j in range(w): a, b = i * w + j, i * w + (j + 1) % w; F.append((a, a + w, b + w, b))
        V = np.array(V)
        if R is not None: V = V @ R.T
        s.add(V + np.array(c), F, m, True); return s
    def quad(s, c, w, h, m, R=None, uv=((0, 0), (1, 0), (1, 1), (0, 1)), flip=False):
        """A flat picture facing +z."""
        V = np.array([(w / 2, -h / 2, 0), (-w / 2, -h / 2, 0), (-w / 2, h / 2, 0), (w / 2, h / 2, 0)])
        if R is not None: V = V @ R.T
        s.add(V + np.array(c), [(0, 1, 2, 3)], m, False, uv); return s
    def cloth(s, pts, m, y0, y1, waves=.0, rows=8, back=False, tie=None, freq=1.0):
        """A hanging sheet along a path of (x, z) points; folds get deeper toward the bottom."""
        V, F = [], []; n = len(pts); P = np.array(pts, float); D = np.gradient(P, axis=0); D /= np.maximum(1e-6, np.linalg.norm(D, axis=1))[:, None]; N = np.stack([-D[:, 1], D[:, 0]], 1); mid = P.mean(0)
        for i in range(rows + 1):
            t = i / rows; y = y1 + (y0 - y1) * t; k = 1.0 if tie is None else 1 - (1 - tie[1]) * math.exp(-((y - tie[0]) / tie[2]) ** 2)
            for j in range(n):
                w = waves * (.45 + .55 * t) * math.sin(j * math.pi * freq) * (k ** .5); p = (tie[3] if tie is not None and len(tie) > 3 else mid) * (1 - k) + P[j] * k + N[j] * w; V.append((p[0], y, p[1]))
        for i in range(rows):
            for j in range(n - 1): a = i * n + j; F.append((a, a + 1, a + n + 1, a + n))
        s.add(V, F, m, True)
        if back: s.add([tuple(v) for v in V], [f[::-1] for f in F], m, True)
        return s
    def save(s, pivot=(0, 0, 0)):
        if want and s.name not in want: s.bm.free(); return
        bm = s.bm
        # Closed shapes always face outward. Flat sheets keep the side they were drawn on.
        seen, closed, turned = set(), [], 0
        for f in bm.faces:
            if f in seen: continue
            todo, isle, ok = [f], [], True; seen.add(f)
            while todo:
                q = todo.pop(); isle.append(q)
                for e in q.edges:
                    if len(e.link_faces) != 2: ok = False
                    for g in e.link_faces:
                        if g not in seen: seen.add(g); todo.append(g)
            if ok: closed += isle
        bm.normal_update(); before = [f.normal.copy() for f in closed]
        if closed: bmesh.ops.recalc_face_normals(bm, faces=closed)
        turned = sum(1 for f, n in zip(closed, before) if f.normal.dot(n) < 0)
        print('TURNED', s.name, turned, 'of', len(bm.faces), 'open', len(bm.faces) - len(closed))
        bm.normal_update(); L = s.uvl
        for f in bm.faces:
            if f in s.fixed: continue
            n = f.normal; ax = max(range(3), key=lambda i: abs(n[i]))
            for l in f.loops: c = l.vert.co; l[L].uv = (c[1], c[2]) if ax == 0 else (c[0], c[2]) if ax == 1 else (c[0], c[1])
        me = bpy.data.meshes.new(s.name); bm.to_mesh(me); tr = sum(len(f.verts) - 2 for f in bm.faces); bm.free()
        for m in s.mats: me.materials.append(bpy.data.materials.get(m) or bpy.data.materials.new(m))
        o = bpy.data.objects.new(s.name, me); bpy.context.collection.objects.link(o); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        bpy.ops.export_scene.fbx(filepath=f'{OUT}/{s.name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        print('KIT', s.name, tr, s.mats); bpy.data.objects.remove(o)

W, D, S_, G_, V_, I = 'wood', 'darkwood', 'marble', 'brass', 'velvet', 'iron'
def panel(k, c, w, h, m, z=.012, b=.03):
    """A raised frame around a slightly sunken field."""
    x, y, zz = c
    for sx in (-1, 1): k.box((x + sx * (w / 2 - b / 2), y, zz), (b, h, z * 2), m, .008)
    for sy in (-1, 1): k.box((x, y + sy * (h / 2 - b / 2), zz), (w, b, z * 2), m, .008)
    k.box((x, y, zz - z * .4), (w - b * 3.2, h - b * 3.2, z * 1.6), m, .012)

# ---- doors, frames, walls ----
k = Kit('DoorLeaf')   # one half; the hinge is at x = 0, the leaf runs to +x
k.box((.488, 1.385, 0), (.972, 2.75, .06), W, .006)
for s in (-1, 1):
    for y, h in ((.42, .62), (1.24, .8), (2.18, .9)): panel(k, (.488, y, s * .034), .74, h, W)
    k.lathe([(0, .036), (.008, .034), (.012, .014), (.04, .014), (.05, .03), (.075, .034), (.09, .02), (.094, 0)], G_, (.9, 1.08, s * .03), 12, rot(x=90 * s)); k.box((.9, 1.08, s * .034), (.055, .2, .008), G_, .003)
k.save()
def frame(name, w, h, mat, wide=.2, deep=.36, top=.3):
    k = Kit(name)
    for s in (-1, 1):
        k.box((s * (w / 2 + wide / 2 - .02), h / 2, 0), (wide, h, deep), mat, .015); k.box((s * (w / 2 + wide / 2 - .02), .13, 0), (wide + .05, .26, deep + .06), mat, .015)
        for z in (-1, 1): k.box((s * (w / 2 + wide / 2 - .02), h / 2 + .1, z * (deep / 2 + .008)), (wide * .45, h - .5, .02), mat, .008)
        k.box((s * (w / 2 + wide / 2 - .02), h - .03, 0), (wide + .06, .1, deep + .06), mat, .02)
    k.box((0, h + top / 2 - .02, 0), (w + wide * 2, top, deep), mat, .015); k.box((0, h + top - .02, 0), (w + wide * 2 + .16, .07, deep + .14), mat, .02); k.box((0, h + .01, 0), (w + wide * 2 + .05, .04, deep + .05), mat, .01)
    for z in (-1, 1): k.box((0, h + top * .5, z * (deep / 2 + .02)), (.2, top * .8, .05), mat, .015); k.lathe([(0, .07), (.02, .065), (.035, .03), (.04, 0)], G_, (0, h + top * .5, z * (deep / 2 + .04)), 10, rot(x=90 * z))
    k.save()
frame('DoorFrame', 2, 2.8, D); frame('ArchFrame', 4.5, 3.4, S_, .34, .44, .36); frame('ArchStone', 2.6, 3.4, 'stone', .3, .42, .3)
def column(name, H, r):
    k = Kit(name); k.box((0, .1, 0), (r * 2.5, .2, r * 2.5), S_, .02); f = lambda a, y: 1 - .045 * max(0, math.cos(a * 12))
    k.lathe([(.2, r * 1.2), (.26, r * 1.22), (.3, r * 1.05), (.33, r * 1.12), (.38, r * 1.0)], S_, n=24); n = 24
    k.lathe([(.38, r * .93), (.6, r * .92), (H * .5, r * .9), (H - .75, r * .8)], S_, n=48, wave=f, caps=False)
    k.lathe([(H - .75, r * .84), (H - .7, r * .9), (H - .66, r * .82), (H - .55, r * .86), (H - .3, r * 1.12), (H - .22, r * 1.18)], S_, n=24); k.box((0, H - .11, 0), (r * 2.6, .22, r * 2.6), S_, .025)
    for i in range(8):
        a = i * tau / 8; q = lambda R, y: (math.sin(a) * R, y, math.cos(a) * R); k.tube([q(r * .84, H - .64), q(r * .98, H - .48), q(r * 1.2, H - .36), q(r * 1.28, H - .43), q(r * 1.2, H - .47)], [.07, .075, .06, .04, .02], G_, 6)
    k.save()
column('ColumnTall', 10, .46); column('Column', 5.7, .4)
k = Kit('Baluster'); k.lathe([(0, .05), (.05, .05), (.07, .03), (.14, .028), (.22, .055), (.33, .06), (.45, .03), (.58, .022), (.68, .03), (.72, .045), (.78, .045), (.82, .03), (.9, .03)], D, n=10); k.save()
k = Kit('Newel'); k.box((0, .55, 0), (.2, 1.1, .2), D, .02); [panel(k, (0, .5, .1), .15, .7, D, .008, .02)]; k.box((0, 1.12, 0), (.27, .06, .27), D, .015); k.lathe([(1.15, .05), (1.18, .06), (1.24, .11), (1.33, .12), (1.4, .08), (1.44, .02), (1.47, 0)], G_, n=14); k.save()
def window(name, h):
    k = Kit(name); w = 1.5
    k.quad((0, h / 2, .03), w - .1, h - .05, 'moonglass'); [k.box((s * w / 2, h / 2, .07), (.12, h + .1, .16), D, .015) for s in (-1, 1)]; k.box((0, h, .07), (w + .24, .14, .2), D, .015); k.box((0, 0, .1), (w + .3, .1, .3), D, .02)
    for x in (-.25, .25): k.box((x, h / 2, .05), (.04, h, .06), D, .006)
    for i in range(1, 5): k.box((0, h * i / 5, .05), (w, .035, .06), D, .006)
    for s in (-1, 1):
        xs = np.linspace(s * 1.12, s * .28, 23); k.cloth([(x, .2) for x in xs], V_, .03 - .9, h + .28, .045, 9, True, (.35, .42, .55, np.array([s * 1.0, .2])), .5); k.lathe([(-.03, .19), (.03, .19)], G_, (s * .97, .35, .2), 12, wave=lambda a, y: 1 - .45 * abs(math.cos(a)))
    k.tube([(-1.3, h + .3, .2), (1.3, h + .3, .2)], .028, G_); [k.ball((s * 1.33, h + .3, .2), .055, G_, 6) for s in (-1, 1)]
    xs = np.linspace(-1.2, 1.2, 41); y1 = h + .32
    V, F = [], []
    for j, x in enumerate(xs):
        dip = .3 + .16 * abs(math.sin((x + 1.2) / 2.4 * math.pi * 3)); z = .27 + .025 * math.sin(j * 1.57); V += [(x, y1, z), (x, y1 - dip * .5, z + .02), (x, y1 - dip, z)]
    for j in range(40): a = j * 3; F += [(a, a + 1, a + 4, a + 3), (a + 1, a + 2, a + 5, a + 4)]
    k.add(V, F, V_, True); k.save()
window('WindowTall', 2.8); window('WindowShort', 2.0)
# ---- hiding, cases ----
k = Kit('Wardrobe'); w, h, d = 1.3, 2.4, .95
k.box((0, .08, 0), (w + .06, .16, d + .04), D, .015); k.box((0, 1.2, -d / 2 + .03), (w, 2.2, .05), D); [k.box((s * (w / 2 - .03), 1.2, 0), (.06, 2.2, d), D) for s in (-1, 1)]; k.box((0, 2.3, 0), (w + .06, .12, d + .06), D, .02); k.box((0, 2.41, 0), (w + .18, .09, d + .16), D, .03)
k.tube([(-.5, 2.44, d / 2 + .02), (-.25, 2.6, d / 2), (0, 2.66, d / 2), (.25, 2.6, d / 2), (.5, 2.44, d / 2 + .02)], [.02, .05, .07, .05, .02], D, 8); k.ball((0, 2.68, d / 2 + .02), .06, G_, 6)
for s in (-1, 1):
    x = s * .305
    for sx in (-1, 1): k.box((x + sx * .27, 1.2, d / 2 - .02), (.06, 2.06, .05), D, .008)
    for y in (.2, .92, 2.2): k.box((x, y, d / 2 - .02), (.6, .09, .05), D, .008)
    panel(k, (x, .56, d / 2 - .03), .48, .62, D); k.box((x, .56, d / 2 - .035), (.5, .66, .02), D, .002)
    for i in range(9): k.box((x, 1.06 + i * .13, d / 2 - .03), (.5, .07, .02), D, .004, rot(x=32))
    k.lathe([(0, .012), (.03, .012), (.045, .022), (.06, .014), (.064, 0)], G_, (s * .055, 1.0, d / 2), 8, rot(x=90))
k.save()
k = Kit('CaseBase'); k.box((0, -.42, 0), (.7, .78, .7), D, .015); k.box((0, -.02, 0), (.8, .05, .8), D, .015); k.box((0, -.8, 0), (.84, .1, .84), D, .015); k.box((0, .005, 0), (.7, .012, .7), V_, .002); [panel(k, (0, -.42, .355), .5, .55, D)]
for sx in (-1, 1):
    for sz in (-1, 1): k.box((sx * .36, .3, sz * .36), (.03, .6, .03), G_, .004)
k.save()
k = Kit('CaseLid'); k.box((0, 0, -.37), (.8, .035, .8), G_, .008); k.box((0, .01, -.37), (.66, .03, .66), 'glass', .002); k.box((0, -.06, -.765), (.13, .16, .05), G_, .01); k.lathe([(0, .02), (.02, .02), (.025, .008), (.026, 0)], I, (0, -.07, -.79), 8, rot(x=-90)); k.save()
k = Kit('Vitrine'); k.box((0, .05, 0), (1.44, .1, 1.5), D, .015); k.box((0, 2.34, 0), (1.44, .1, 1.5), D, .02); k.box((0, 2.43, 0), (1.2, .1, 1.26), D, .03)
for sx in (-1, 1):
    for sz in (-1, 1): k.box((sx * .67, 1.2, sz * .7), (.07, 2.25, .07), G_, .01)
k.box((0, 1.2, .72), (1.3, 2.2, .04), V_, .002); k.lathe([(0, .05), (.1, .055), (.16, .02), (.18, 0)], G_, (0, 2.48, 0), 10); k.box((.52, 1.15, -.7), (.09, .3, .05), G_, .008); k.quad((0, 2.34, -.755), .5, .07, 'paper', rot(y=180)); k.save()
k = Kit('Pedestal'); k.box((0, .06, 0), (.52, .12, .52), S_, .02); k.box((0, .46, 0), (.38, .72, .38), S_, .02); k.box((0, .85, 0), (.5, .09, .5), S_, .025); [panel(k, (0, .46, .19), .28, .56, S_, .008, .025)]; k.box((0, .9, 0), (.4, .012, .4), V_, .002); k.save()
# ---- mechanisms ----
k = Kit('CrankWheel'); k.tube([(math.sin(a) * .27, math.cos(a) * .27, 0) for a in np.linspace(0, tau, 21)[:-1]], .026, G_, 8, True); [k.tube([(0, 0, 0), (math.sin(i * tau / 5) * .26, math.cos(i * tau / 5) * .26, 0)], .017, G_, 6) for i in range(5)]; k.lathe([(-.05, .06), (.03, .06), (.05, .03), (.055, 0)], G_, (0, 0, 0), 12, rot(x=90)); k.lathe([(0, .02), (.03, .02), (.04, .03), (.12, .032), (.13, .02), (.132, 0)], D, (.27, 0, 0), 10, rot(x=90)); k.save()
k = Kit('CrankPlate'); k.box((0, 0, .02), (.46, .62, .05), I, .015); [k.ball((sx * .18, sy * .26, .045), .02, G_, 4) for sx in (-1, 1) for sy in (-1, 1)]; k.lathe([(0, .09), (.03, .08), (.1, .035)], G_, (0, 0, .03), 12, rot(x=90)); k.tube([(.0, .3, .05), (0, .6, .05), (.0, 1.6, .03)], .025, I, 6); k.save()
k = Kit('Key'); k.tube([(math.sin(a) * .05 - .1, 0, math.cos(a) * .05) for a in np.linspace(0, tau, 15)[:-1]], .011, G_, 6, True); k.tube([(-.05, 0, 0), (.17, 0, 0)], .011, G_, 6); k.box((.14, 0, .025), (.018, .014, .05), G_, .003); k.box((.105, 0, .02), (.018, .014, .04), G_, .003); k.box((-.2, 0, .06), (.11, .012, .16), 'red', .004, rot(y=30)); k.tube([(-.14, 0, .02), (-.17, .01, .03)], .004, I, 4); k.save()
k = Kit('JarGlass'); k.lathe([(-.16, .09), (-.155, .105), (-.12, .115), (.06, .115), (.1, .1), (.13, .078), (.155, .078)], 'glass', n=16); k.save()
k = Kit('JarBase'); k.lathe([(.15, .088), (.155, .092), (.19, .092), (.2, .085), (.2, 0)], G_, n=16); k.tube([(math.sin(a) * .082, .135, math.cos(a) * .082) for a in np.linspace(0, tau, 17)[:-1]], .007, 'red', 5, True); k.box((0, -.03, .117), (.11, .08, .004), 'paper', .001); k.lathe([(-.16, .1), (-.15, .108), (-.145, .1)], G_, n=16); k.save()
k = Kit('JarHeart'); [k.ball((math.sin(i * 2.4) * .04, -.1 + i * .03, math.cos(i * 2.4) * .04), .036 - i * .002, 'glow', 5) for i in range(6)]; k.ball((0, -.05, 0), .06, 'glow', 6); k.save()
k = Kit('CrawlDoor'); k.box((0, .5, .02), (1.06, 1.06, .06), D, .012); k.box((0, .47, .05), (.86, .9, .03), D, .01); panel(k, (0, .47, .066), .72, .76, D); k.ball((.34, .5, .1), .026, G_, 5); [k.box((-.42, y, .07), (.05, .1, .02), I, .004) for y in (.22, .74)]; k.quad((0, .95, .0535), .5, .045, 'paper'); k.save()
k = Kit('Chute'); k.box((0, .55, .02), (1.5, 1.25, .1), I, .02); k.box((0, .55, .08), (1.2, .95, .05), 'steel', .015); k.tube([(-.4, .82, .13), (-.4, .82, .17), (.4, .82, .17), (.4, .82, .13)], .018, G_, 6); [k.ball((sx * .68, .55 + sy * .54, .08), .025, I, 4) for sx in (-1, 1) for sy in (-1, 1)]; k.quad((0, 1.3, .03), .8, .12, 'paper'); k.save()
k = Kit('Mat'); k.box((0, .012, 0), (4, .02, 2.2), 'matgreen', .004); [k.box((0, .016, s * 1.02), (4, .02, .1), G_, .004) for s in (-1, 1)]; k.save()
k = Kit('Barricade')  # 2 m wide, 3.2 m tall
rng = np.random.default_rng(3)
for i in range(6): k.box((rng.uniform(-.06, .06), .35 + i * .48, .06 * (i % 2)), (2.35, .22, .05), 'oldwood', .008, rot(z=rng.uniform(-9, 9)))
k.box((-.3, 1.5, .11), (2.9, .2, .05), 'oldwood', .008, rot(z=52)); k.box((0, 1.62, .15), (.72, .36, .02), 'paper', .003, rot(z=-4)); [k.ball((sx * 1.0, .35 + i * .48, .09), .018, I, 4) for i in range(6) for sx in (-1, 1)]; k.save()
# ---- rooms ----
k = Kit('Bookshelf')  # 1.5 m long along z, two sided, 0.7 deep
for z in (-.72, .72): k.box((0, 1.3, z), (.68, 2.6, .06), D, .01)
k.box((0, 1.3, 0), (.04, 2.5, 1.42), D, .002); k.box((0, .07, 0), (.7, .14, 1.5), D, .012); k.box((0, 2.57, 0), (.76, .08, 1.56), D, .02); cols = ['book0', 'book1', 'book2', 'book3']
for r in range(5):
    y = .14 + r * .48
    if r: k.box((0, y, 0), (.66, .035, 1.4), D, .004)
    for s in (-1, 1):
        z = -.66
        while z < .6:
            w = rng.uniform(.035, .08); h = rng.uniform(.27, .38); lean = rng.uniform(-3, 3) if rng.random() < .8 else 12
            if rng.random() > .08: k.box((s * .2, y + .018 + h / 2, z + w / 2), (.2, h, w - .004), cols[rng.integers(4)], .004, rot(x=lean))
            z += w + (.02 if abs(lean) > 5 else 0)
k.save()
k = Kit('Counter')  # 1.5 m module, top on y = 1
k.box((0, .46, 0), (1.48, .84, 1.24), 'paintwood', .01); k.box((0, .04, 0), (1.4, .1, 1.16), D, .005); k.box((0, .96, 0), (1.5, .08, 1.4), 'chopwood', .015)
for s in (-1, 1):
    for x in (-.37, .37): panel(k, (x, .34, s * .625), .64, .5, 'paintwood'); panel(k, (x, .75, s * .625), .64, .2, 'paintwood', .01, .02); k.tube([(x - .06, .75, s * .645), (x - .06, .75, s * .675), (x + .06, .75, s * .675), (x + .06, .75, s * .645)], .008, G_, 5)
k.save()
k = Kit('Range')  # a great brick stove 3 x 1.6
k.box((0, .5, 0), (3, 1, 1.5), 'brick', .01); k.box((0, 1.03, .02), (3.1, .08, 1.6), I, .015); [k.box((s * 1.4, 1.9, -.2), (.2, 1.7, 1.1), 'brick', .01) for s in (-1, 1)]; k.box((0, 2.72, -.2), (3.2, .16, 1.3), S_, .03); k.box((0, 1.9, -.68), (2.6, 1.7, .12), 'brick', .005); k.box((0, 3.9, -.3), (2.2, 2.3, .9), 'plaster', .02, None, .55)
for x in (-.9, .1): k.box((x, .55, .76), (.8, .6, .06), I, .02); k.quad((x, .5, .795), .5, .22, 'ember'); k.tube([(x - .28, .78, .8), (x - .28, .78, .85), (x + .28, .78, .85), (x + .28, .78, .8)], .014, G_, 6)
for x in (-.9, 0, .9): k.lathe([(0, .2), (.02, .2), (.025, .17), (.026, 0)], I, (x, 1.07, .2), 16)
k.save()
k = Kit('Cauldron'); k.lathe([(.12, .12), (.16, .3), (.3, .46), (.5, .5), (.7, .44), (.78, .42), (.82, .47), (.86, .47), (.86, .4), (.78, .37), (.7, .37)], I, n=22, caps=False); k.lathe([(.7, .38), (.705, 0)], 'soup', n=22, caps=False); [k.tube([(math.sin(a) * .3, .22, math.cos(a) * .3), (math.sin(a) * .42, 0, math.cos(a) * .42)], [.05, .03], I, 6) for a in (0, tau / 3, 2 * tau / 3)]
[k.ball((math.sin(i * 2.1) * .22, .71, math.cos(i * 2.1) * .22), (.05, .025, .05), 'soup', 5) for i in range(6)]; [k.tube([(s * .47, .74, 0), (s * .56, .7, 0), (s * .5, .6, 0)], .02, I, 6) for s in (-1, 1)]; k.save()
k = Kit('Hedge')  # 1 m block, 2.3 m tall, .8 deep
k.box((0, 1.12, 0), (1.0, 2.2, .6), 'leafdark', .05); N = 560; Vv, Ff, Uu = [], [], []
for i in range(N):
    f = rng.integers(5); x, y = rng.uniform(-.52, .52), rng.uniform(.03, 2.28); z = .31 + rng.uniform(-.02, .09); p, n = ((x, y, z), (0, 0, 1)) if f < 2 else ((x, y, -z), (0, 0, -1)) if f < 4 else ((x, 2.22 + rng.uniform(0, .1), rng.uniform(-.34, .34)), (0, 1, 0))
    n = np.array(n) + rng.normal(size=3) * .55; n /= np.linalg.norm(n); u = np.cross(n, rng.normal(size=3)); u /= np.linalg.norm(u); w = np.cross(n, u); L = rng.uniform(.05, .085); b = len(Vv); p = np.array(p)
    Vv += [p - u * L, p + w * L * .55, p + u * L, p - w * L * .55]; Ff += [(b, b + 1, b + 2, b + 3)]; g = rng.uniform(0, .9); Uu += [(g, .1), (g + .05, .5), (g + .1, .9), (g + .05, .5)]
k.add(Vv, Ff, 'leaf', False, Uu); k.save()
k = Kit('MuseumCase'); k.box((0, .4, 0), (1.5, .8, 2.9), D, .015); k.box((0, .05, 0), (1.6, .1, 3), D, .015); k.box((0, .82, 0), (1.6, .05, 3), D, .015); k.box((0, .85, 0), (1.4, .02, 2.8), V_, .002); [panel(k, (s * .752, .43, 0), 0, 0, D) if 0 else k.box((s * .75, .43, z), (.03, .5, .8), D, .012) for s in (-1, 1) for z in (-.95, 0, .95)]
for sx in (-1, 1):
    for sz in (-1, 1): k.box((sx * .77, .98, sz * 1.47), (.03, .28, .03), G_, .004)
    k.box((sx * .77, 1.11, 0), (.03, .025, 2.95), G_, .004); k.box((0, 1.11, sx * 1.47), (1.55, .025, .03), G_, .004)
k.box((0, .98, 0), (1.52, .26, 2.92), 'glass', .002); k.save()
k = Kit('Piano'); pts = [(-.75, -.2), (-.75, -1.3), (-.45, -1.62), (.0, -1.5), (.25, -1.0), (.7, -.55), (.75, -.2)]; pts = pts + [(.75, .35), (-.75, .35)]
def slab(k, pts, y0, y1, m): n = len(pts); V = [(x, y0, z) for x, z in pts] + [(x, y1, z) for x, z in pts]; k.add(V, [tuple(range(n)), tuple(range(n, 2 * n))[::-1]] + [(i, i + n, (i + 1) % n + n, (i + 1) % n) for i in range(n)], m)
slab(k, pts, .68, 1.0, 'lacquer'); slab(k, [(x * 1.03, z * 1.02) for x, z in pts[:7]], 1.0, 1.03, 'lacquer'); k.box((0, .74, .5), (1.5, .06, .36), 'lacquer', .01); [k.box((s * .73, .8, .5), (.06, .18, .36), 'lacquer', .01) for s in (-1, 1)]; k.box((0, .785, .52), (1.36, .03, .26), 'ivory', .004)
for i in range(35):
    if i % 7 not in (2, 6): k.box((-.66 + i * .0385, .81, .46), (.02, .025, .15), I, .003)
for x, z in ((-.6, .25), (.6, .25), (-.35, -1.2)): k.lathe([(0, .05), (.05, .06), (.1, .04), (.3, .05), (.6, .08), (.68, .08)], 'lacquer', (x, 0, z), 10)
lid = [(x, z) for x, z in pts[:7]]; R = rot(z=-38); V = [np.array([x + .75, 0, z]) @ R.T + np.array([-.75, 1.04, 0]) for x, z in lid]; V += [v + np.array([-.02, .02, 0]) for v in V]; n = 7; k.add(V, [tuple(range(n)), tuple(range(n, 14))[::-1]] + [(i, i + n, (i + 1) % n + n, (i + 1) % n) for i in range(n)], 'lacquer'); k.box((0, 1.13, .1), (.7, .28, .02), 'lacquer', .005, rot(x=-15)); k.quad((.1, 1.15, .12), .3, .22, 'paper', rot(x=-15)); k.box((0, .46, 1.0), (.8, .08, .38), V_, .03); [k.box((sx * .33, .21, 1 + sz * .13), (.05, .42, .05), 'lacquer', .008) for sx in (-1, 1) for sz in (-1, 1)]; k.save()
k = Kit('Harp'); k.box((0, .08, 0), (.4, .16, .5), G_, .03); k.tube([(0, .15, .2), (0, 1.75, .28)], .035, G_, 10); k.tube([(0, 1.75, .28), (0, 1.88, .1), (0, 1.7, -.15), (0, 1.55, -.35), (0, 1.62, -.45)], [.045, .05, .04, .045, .02], G_, 10); k.tube([(0, .16, .1), (0, 1.55, -.38)], [.13, .05], D, 10); [k.tube([(0, .22 + i * .1, .08 - i * .034), (0, 1.8 - i * .02, .16 - i * .037)], .0025, 'ivory', 3) for i in range(13)]; k.save()
k = Kit('Telescope'); R = rot(x=-38); T = lambda *p: tuple(np.array(p) @ R.T + np.array([0, 1.5, 0])); prof = [(-1.3, .07), (-1.2, .09), (-1.15, .07), (-.6, .075), (-.58, .11), (.2, .12), (.22, .16), (1.5, .18), (1.52, .22), (1.62, .22), (1.63, .18), (1.4, .16)]; k.lathe(prof, G_, (0, 1.5, 0), 20, rot(x=90 - 38), caps=False); k.lathe([(1.45, .165), (1.46, 0)], 'moonglass', (0, 1.5, 0), 20, rot(x=90 - 38), caps=False)
[k.tube([(0, 1.25, 0), (math.sin(a) * .75, 0, math.cos(a) * .75)], [.05, .035], D, 8) for a in (.5, .5 + tau / 3, .5 + 2 * tau / 3)]; k.lathe([(1.15, .12), (1.3, .1), (1.42, .13)], G_, n=14); k.lathe([(0, .24), (.03, .24), (.03, .18), (0, .18)], G_, (.35, 1.4, 0), 18, rot(z=90)); k.save()
k = Kit('StarGlobe'); k.ball((0, 1.1, 0), .62, 'night', 14); [k.tube([(np.array([math.sin(a) * .72, 0, math.cos(a) * .72]) @ rot(x=t, z=t * .6).T + np.array([0, 1.1, 0])) for a in np.linspace(0, tau, 33)[:-1]], .022, G_, 6, True) for t in (0, 66)]; k.lathe([(0, .5), (.06, .5), (.1, .2), (.2, .1), (.35, .12), (.42, .05)], D, n=16)
for i in range(40): v = rng.normal(size=3); v /= np.linalg.norm(v); k.ball(tuple(v * .622 + np.array([0, 1.1, 0])), rng.uniform(.006, .016), 'glow', 3)
[k.tube([(math.sin(a) * .45, .06, math.cos(a) * .45), (math.sin(a) * .74, .6, math.cos(a) * .74), (math.sin(a) * .74, 1.08, math.cos(a) * .74)], .03, D, 8) for a in (.4, .4 + tau / 4, .4 + tau / 2, .4 + tau * .75)]; k.save()
k = Kit('MapTable'); k.box((0, .88, 0), (5, .1, 3), D, .02); k.box((0, .75, 0), (4.6, .18, 2.6), D, .01); k.quad((0, .934, 0), 4.2, 2.4, 'map', rot(x=-90)); [k.lathe([(0, .09), (.05, .11), (.12, .07), (.35, .12), (.55, .07), (.68, .12)], D, (sx * 2.1, 0, sz * 1.1), 12) for sx in (-1, 1) for sz in (-1, 1)]
for i in range(9): x, z = rng.uniform(-1.8, 1.8), rng.uniform(-1, 1); k.lathe([(0, .05), (.02, .05), (.04, .02), (.12, .018), (.15, .035), (.17, .0)], ['red', G_, 'ivory'][i % 3], (x, .935, z), 8)
k.save()
k = Kit('Coffin'); o = [(-.42, -1.35), (-.65, -.55), (-.4, 1.35), (.4, 1.35), (.65, -.55), (.42, -1.35)]; slab(k, [(x * 1.1, z * 1.03) for x, z in o], 0, .15, 'stone'); slab(k, o, .15, .8, 'stone'); slab(k, [(x * 1.08 + .12, z * 1.03) for x, z in o], .82, .96, 'stone'); k.box((.12, 1.0, -.2), (.1, .06, 1.5), 'stone', .02); k.box((.12, 1.0, -.55), (.6, .06, .1), 'stone', .02); k.save()
k = Kit('WineRack')  # 1.75 m along z
k.box((0, .06, 0), (.86, .12, 1.75), 'oldwood', .01); k.box((0, 2.35, 0), (.9, .08, 1.78), 'oldwood', .015); [k.box((0, 1.2, s * .85), (.84, 2.3, .05), 'oldwood', .008) for s in (-1, 1)]; k.box((0, 1.2, 0), (.03, 2.2, 1.7), 'oldwood', .002)
for r in range(8):
    y = .2 + r * .265; [k.box((s * .22, y - .055, 0), (.36, .025, 1.68), 'oldwood', .003) for s in (-1, 1)]
    for c in range(9):
        for s in (-1, 1):
            if rng.random() < .8: k.lathe([(0, .042), (.2, .042), (.25, .016), (.31, .015), (.312, .018), (.33, .018), (.331, 0)], ['bottle', 'bottle', 'bottle2'][rng.integers(3)], (s * .1, y + .002, -.74 + c * .185), 7, rot(z=-90 * s))
k.save()
k = Kit('DollHouse'); k.box((0, .5, 0), (1.5, 1.0, .9), 'plaster', .01); k.box((0, .03, 0), (1.6, .06, 1.1), D, .01); V = [(-.85, 1, -.55), (.85, 1, -.55), (.85, 1, .55), (-.85, 1, .55), (-.85, 1.55, 0), (.85, 1.55, 0)]; k.add(V, [(0, 1, 5, 4), (2, 3, 4, 5), (0, 4, 3), (1, 2, 5), (0, 3, 2, 1)], 'red'); k.box((.45, 1.5, .1), (.16, .4, .16), 'brick', .01)
for x in (-.5, 0, .5):
    for y in (.3, .74): (k.box((x, .22, .455), (.2, .42, .03), D, .005) if x == 0 and y == .3 else (k.box((x, y, .45), (.24, .28, .03), 'ivory', .004), k.quad((x, y, .47), .18, .22, 'ember')))
k.save()
k = Kit('Stall'); k.box((0, 1.2, 0), (.06, 2.2, 3.9), 'paintwood', .008); [k.box((0, y, 0), (.1, .08, 4), D, .012) for y in (.1, 2.32)]; [k.box((0, 1.2, z), (.11, 2.4, .11), D, .015) for z in (-1.95, 1.95)]; [panel(k, (0, 0, 0), 0, 0, D) if 0 else k.box((s * .035, 1.2, z), (.02, 1.6, 1.0), 'paintwood', .01) for s in (-1, 1) for z in (-1.25, 0, 1.25)]; k.save()
k = Kit('Basin'); k.lathe([(0, .16), (.05, .16), (.1, .07), (.6, .07), (.72, .12)], S_, n=14); k.lathe([(.7, .12), (.78, .3), (.88, .36), (.9, .36), (.9, .32), (.82, .24), (.77, .05), (.77, 0)], 'ivory', n=20, caps=False); k.tube([(0, .88, -.33), (0, 1.12, -.33), (0, 1.15, -.24), (0, 1.1, -.18)], .016, G_, 7); [k.lathe([(0, .025), (.04, .02), (.06, .035), (.07, 0)], G_, (s * .12, .89, -.32), 8) for s in (-1, 1)]; k.save()
k = Kit('CoatRack'); k.tube([(-1.45, 1.8, 0), (1.45, 1.8, 0)], .025, G_, 8); [k.lathe([(0, .16), (.03, .14), (.06, .04), (.9, .03), (1.78, .03), (1.9, .05), (1.95, 0)], D, (x, 0, 0), 10) for x in (-1.45, 1.45)]
for i in range(9):
    x = -1.2 + i * .3; k.tube([(x, 1.8, 0), (x, 1.72, 0)], .006, I, 4); m = [V_, 'coat0', 'coat1', 'coat2'][i % 4]; h = rng.uniform(.75, 1.2)
    k.lathe([(-h, .2), (-h * .5, .16), (-.18, .15), (-.06, .11), (0, .03)], m, (x, 1.72, 0), 14, rot(y=rng.uniform(-20, 20)), lambda a, y: (1 + .16 * math.sin(a * 7) * min(1, -y)) * (.55 + .65 * abs(math.cos(a))))
k.save()
k = Kit('Organ')  # the party's mechanical band
k.box((0, .6, 0), (3, 1.2, 1.1), D, .02); k.box((0, 1.23, 0), (3.2, .08, 1.3), D, .02); k.box((0, .06, 0), (3.2, .12, 1.4), D, .02); [panel(k, (x, .62, .56), .8, .9, D, .015, .05) for x in (-1, 0, 1)]
for i in range(15): x = -1.3 + i * .186; h = 1.1 + .9 * math.cos((i - 7) / 7 * 1.3); k.lathe([(0, .02), (.12, .06), (.16, .065), (h, .065), (h + .02, .06), (h, .05)], G_, (x, 1.27, -.1), 10); k.box((x, 1.5, -.03), (.05, .05, .02), I, .004)
for s in (-1, 1): k.lathe([(-.17, .3), (-.15, .31), (.15, .31), (.17, .3)], 'red', (s * 1.0, 1.62, .3), 20, rot(z=90)); [k.lathe([(-.02, .33), (.02, .33)], G_, (s * 1.0 + q * .17, 1.62, .3), 20, rot(z=90)) for q in (-1, 1)]
k.tube([(0, 1.5, .45), (.05, 1.55, .6), (.12, 1.66, .7)], [.03, .05, .06], G_, 10); k.lathe([(0, .06), (.15, .09), (.3, .18), (.38, .34), (.39, .33), (.3, .15)], G_, (.12, 1.62, .68), 20, rot(x=50), caps=False); k.save()
k = Kit('Throne'); k.box((0, .1, 0), (4.4, .2, 2.6), S_, .03); k.box((0, .3, -.15), (3.4, .2, 2.0), S_, .03); k.box((0, .42, .1), (1.5, .03, 2.2), V_, .005); k.box((0, .82, .05), (1.1, .16, 1.0), V_, .05); k.box((0, .66, .05), (1.24, .16, 1.1), G_, .03); k.box((0, 1.75, -.45), (1.0, 1.7, .12), V_, .05); [k.box((s * .6, 1.75, -.47), (.14, 2.6, .16), G_, .03) for s in (-1, 1)]; k.box((0, 2.7, -.47), (1.3, .2, .18), G_, .04)
for s in (-1, 1): k.box((s * .62, 1.12, .05), (.16, .12, 1.05), G_, .03); k.lathe([(0, .07), (.08, .09), (.2, .05), (.5, .06), (.62, .08)], G_, (s * .6, .42, .5), 10); k.ball((s * .62, 1.16, .56), .1, G_, 7); k.cone = None; k.tube([(s * .6, 3.0, -.47), (s * .8, 3.35, -.47), (s * .7, 3.75, -.45)], [.09, .06, .008], 'ivory', 8)
k.ball((0, 2.95, -.44), (.22, .26, .1), G_, 8); [k.ball((s * .08, 2.98, -.35), .04, 'red', 5) for s in (-1, 1)]; k.save()
k = Kit('Fireplace')  # 2.6 wide, against a wall at z = 0
[k.box((s * 1.05, .75, .25), (.4, 1.5, .5), S_, .025) for s in (-1, 1)]; k.box((0, 1.55, .27), (2.6, .28, .56), S_, .03); k.box((0, 1.73, .3), (2.9, .09, .7), S_, .03); k.box((0, .04, .4), (2.8, .08, 1.1), 'stone', .02); k.box((0, .75, .06), (1.75, 1.5, .1), 'brick', .005); [k.lathe([(.1, .07), (.2, .1), (.8, .06), (1.2, .08), (1.35, .11)], S_, (s * 1.05, 0, .55), 12) for s in (-1, 1)]; k.lathe([(-.03, .2), (0, .22), (.04, .1), (.05, 0)], G_, (0, 1.55, .55), 14, rot(x=90))
for i in range(5): k.tube([(-.4 + i * .05, .2 + (i % 2) * .1, .25 + i * .05), (.45 - i * .04, .2 + (i // 2) * .1, .3 + (i % 3) * .06)], .055, 'oldwood', 7)
[k.box((x, .3, .5), (.03, .34, .03), I, .005) for x in np.linspace(-.5, .5, 7)]; k.box((0, .15, .5), (1.1, .03, .04), I, .005); k.quad((0, .18, .3), .8, .18, 'ember', rot(x=-70)); k.save()
k = Kit('Candelabra'); k.lathe([(0, .2), (.03, .2), (.06, .1), (.1, .04), (.5, .03), (.8, .045), (.84, .025), (1.3, .025), (1.4, .05), (1.44, .02)], G_, n=12)
for i in range(5):
    a = i * tau / 4; R_ = 0 if i == 4 else .26; b = (math.sin(a) * R_, 1.55 if i == 4 else 1.45, math.cos(a) * R_); k.tube([(0, 1.36, 0), (b[0] * .6, 1.3, b[2] * .6) if i < 4 else (0, 1.42, 0), b], .013, G_, 6); k.lathe([(0, .02), (.02, .045), (.03, .045), (.03, .02)], G_, b, 10); k.lathe([(.02, .021), (.17, .019), (.175, .008)], 'wax', b, 8)
k.save()
k = Kit('Flame'); k.lathe([(0, .004), (.012, .013), (.03, .014), (.055, .006), (.075, .0)], 'flame', n=7); k.save()
k = Kit('Bell'); k.lathe([(0, .16), (.02, .165), (.05, .13), (.14, .095), (.2, .075), (.235, .03), (.24, 0)], 'bellmetal', (0, 1.02, 0), 20); k.ball((0, 1.02, 0), .035, I, 5); [k.box((s * .24, 1.0, 0), (.05, .75, .06), D, .01) for s in (-1, 1)]; k.box((0, 1.38, 0), (.56, .06, .08), D, .012); k.tube([(0, 1.36, 0), (0, 1.26, 0)], .014, I, 6); k.box((0, .33, 0), (.4, .6, .4), D, .015); k.box((0, .64, 0), (.6, .05, .5), D, .015); k.box((0, .03, 0), (.5, .06, .5), D, .015); k.save()
k = Kit('CameraTripod'); [k.tube([(0, 1.25, 0), (math.sin(a) * .5, 0, math.cos(a) * .5)], [.025, .018], W, 6) for a in (0.3, .3 + tau / 3, .3 + 2 * tau / 3)]; k.box((0, 1.45, -.12), (.42, .42, .16), W, .015); k.box((0, 1.45, .2), (.34, .34, .1), W, .015); k.box((0, 1.45, .06), (.3, .3, .2), 'coat0', .004); [k.box((0, 1.45, -.02 + i * .045), (.33, .33, .012), 'coat0', .003) for i in range(5)]; k.lathe([(0, .09), (.06, .08), (.12, .085), (.16, .1), (.16, .07), (.1, .06)], G_, (0, 1.45, .25), 16, rot(x=90), caps=False); k.lathe([(.08, .07), (.081, 0)], 'moonglass', (0, 1.45, .25), 16, rot(x=90), caps=False); xs = np.linspace(-.26, .26, 13); k.cloth([(x, -.24 - .05 * math.cos(x * 5)) for x in xs], 'coat0', .75, 1.72, .02, 6, True, None, .5); k.box((.42, 1.75, .1), (.3, .05, .1), G_, .01); k.tube([(.42, 1.72, .1), (.2, 1.4, .1)], .012, G_, 6); k.save()
k = Kit('GuestBook'); k.lathe([(0, .26), (.04, .26), (.08, .1), (.3, .05), (.7, .06), (.95, .09), (1.0, .05)], D, n=14); k.box((0, 1.06, .02), (.7, .04, .5), D, .012, rot(x=22)); [k.box((s * .155, 1.1, .02), (.3, .035, .4), 'paper', .012, (rot(x=22) @ rot(z=s * 5))) for s in (-1, 1)]; k.box((0, 1.075, .02), (.64, .02, .43), 'red', .006, rot(x=22)); k.tube([(.33, 1.1, -.05), (.4, 1.38, -.15)], [.004, .018], 'ivory', 5); k.save()
k = Kit('Board')  # a clue board, 1.1 x .8, on a wall
k.box((0, 0, .02), (1.2, .9, .04), D, .015); k.box((0, 0, .045), (1.06, .76, .02), 'paper', .004); [k.ball((sx * .48, sy * .33, .06), .018, 'red', 4) for sx in (-1, 1) for sy in (-1, 1)]; k.save()
k = Kit('Frame')  # 0.92 x 1.27 picture in a carved frame
W2, H2 = .92, 1.27; k.quad((0, 0, .03), W2, H2, 'picture')
for s in (-1, 1):
    for t, z, w in ((0, .035, .11), (.045, .055, .05), (-.04, .05, .03)): k.box((s * (W2 / 2 + .045 + t * .6), 0, z / 2), (w, H2 + .18 + t, z), G_, .012); k.box((0, s * (H2 / 2 + .045 + t * .6), z / 2), (W2 + .18 + t, w, z), G_, .012)
    for q in (-1, 1): k.ball((s * (W2 / 2 + .05), q * (H2 / 2 + .05), .05), (.09, .09, .035), G_, 6)
k.ball((0, H2 / 2 + .09, .05), (.16, .07, .035), G_, 7); k.box((0, -H2 / 2 - .03, .065), (.2, .05, .012), 'ivory', .003); k.save()
k = Kit('Van')
bd = [(-2.4, .45), (-2.4, 2.1), (-2.25, 2.25), (.9, 2.25), (1.5, 1.45), (2.35, 1.25), (2.45, 1.0), (2.45, .45)]; n = len(bd); [None]
def side(k, pts, z0, z1, m): n = len(pts); V = [(x, y, z0) for x, y in pts] + [(x, y, z1) for x, y in pts]; k.add(V, [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, (i + 1) % n + n, i + n) for i in range(n)], m)
side(k, bd, -.95, .95, 'vanblue'); side(k, [(-2.42, .85), (-2.42, 1.0), (2.47, 1.0), (2.47, .85)], -.97, .97, 'ivory'); k.box((1.23, 1.83, 0), (.05, .85, 1.6), 'moonglass', .01, rot(z=36.5))
for s in (-1, 1):
    k.box((.55, 1.75, s * .955), (.9, .6, .02), 'nightglass', .01); k.ball((2.42, .82, s * .68), (.07, .14, .14), 'glow', 7); k.box((-2.42, .85, s * .75), (.03, .25, .14), 'red', .01); k.box((-.95, 1.65, s * .96), (1.5, .62, .02), 'paper', .01)
    for x in (-1.5, 1.6): k.lathe([(-.12, .3), (-.11, .37), (.1, .38), (.12, .36), (.12, .2), (.09, .17), (.09, 0)], 'rubber', (x, .38, s * .86), 20, rot(x=90 * s)); k.lathe([(.1, .2), (.13, .15), (.14, 0)], 'steel', (x, .38, s * .86), 14, rot(x=90 * s))
k.box((2.5, .5, 0), (.12, .18, 1.95), 'steel', .03); k.box((-2.46, .5, 0), (.12, .16, 1.95), 'steel', .03); k.box((2.46, .82, 0), (.04, .24, .9), 'steel', .01); k.save()
# ---- quest objects ----
k = Kit('ItemEyeJar'); k.lathe([(0, .1), (.01, .11), (.2, .11), (.24, .08), (.26, .08)], 'glass', n=14); k.lathe([(.25, .09), (.29, .09), (.3, 0)], G_, n=14); [(k.ball((math.sin(i * 2.2) * .05, .05 + i * .032, math.cos(i * 2.2) * .05), .036, 'ivory', 6), k.ball((math.sin(i * 2.2) * .078, .055 + i * .032, math.cos(i * 2.2) * .078), .016, 'red', 4)) for i in range(5)]; k.save()
k = Kit('ItemMushroom'); [(k.lathe([(0, .03 * z), (.16 * z, .022 * z)], 'ivory', (x, 0, y), 8), k.lathe([(0, .11 * z), (.02 * z, .12 * z), (.07 * z, .08 * z), (.095 * z, .02), (.1 * z, 0)], 'red', (x, .14 * z, y), 12), [k.ball((x + math.sin(a) * .07 * z, .2 * z, y + math.cos(a) * .07 * z), .014 * z, 'ivory', 4) for a in (0, 2, 4)]) for x, y, z in ((0, 0, 1.3), (.13, .05, .8), (-.1, .08, .65))]; k.save()
k = Kit('ItemHam'); k.ball((0, .13, 0), (.13, .13, .2), 'meat', 9); k.tube([(0, .13, .15), (0, .15, .36)], [.03, .022], 'ivory', 7); [k.ball((s * .025, .155, .38), .03, 'ivory', 5) for s in (-1, 1)]; k.save()
k = Kit('ItemTeddy'); k.ball((0, .17, 0), (.12, .15, .1), 'plush', 8); k.ball((0, .37, .01), (.11, .1, .1), 'plush', 8); k.ball((0, .35, .1), (.045, .035, .035), 'ivory', 5); k.ball((0, .365, .135), .013, I, 4); [(k.ball((s * .085, .46, 0), .038, 'plush', 5), k.ball((s * .04, .4, .095), .013, I, 4), k.ball((s * .14, .2, .04), (.04, .09, .04), 'plush', 5, rot(z=s * 40)), k.ball((s * .07, .05, .1), (.045, .05, .09), 'plush', 5)) for s in (-1, 1)]; k.box((0, .28, .09), (.1, .035, .02), 'red', .006); k.save()
k = Kit('ItemCrown'); k.lathe([(0, .13), (.02, .135), (.07, .13), (.07, .12), (0, .12)], G_, n=20, caps=False); [k.tube([(math.sin(a) * .128, .06, math.cos(a) * .128), (math.sin(a) * .15, .17, math.cos(a) * .15)], [.03, .006], G_, 5) for a in np.linspace(0, tau, 9)[:-1]]; [k.ball((math.sin(a) * .152, .18, math.cos(a) * .152), .014, 'red', 4) for a in np.linspace(0, tau, 9)[:-1]]; [k.ball((math.sin(a) * .134, .04, math.cos(a) * .134), .012, 'glow', 4) for a in np.linspace(.4, tau + .4, 7)[:-1]]; k.save()
k = Kit('ItemPainting'); k.box((0, .33, 0), (.52, .66, .03), G_, .012); k.quad((0, .33, .017), .42, .56, 'picture'); k.save()
k = Kit('ItemStar'); [k.tube([(0, .2, 0), tuple(np.array([math.sin(a) * .19, math.cos(a) * .19, 0]) + np.array([0, .2, 0]))], [.06, .004], 'glow', 5) for a in np.linspace(0, tau, 6)[:-1]]; k.ball((0, .2, 0), .065, 'glow', 6); k.lathe([(0, .08), (.02, .08), (.03, .015), (.1, .012)], G_, n=10); k.save()
k = Kit('ItemSkull'); k.ball((0, .16, 0), (.1, .11, .12), 'ivory', 9); k.box((0, .06, .05), (.1, .07, .1), 'ivory', .02); [k.ball((s * .04, .15, .1), (.028, .03, .03), I, 5) for s in (-1, 1)]; k.ball((0, .105, .115), (.012, .018, .01), I, 4); [k.box((-.035 + i * .014, .055, .102), (.011, .03, .008), 'ivory', .003) for i in range(6)]; k.save()
k = Kit('ItemScroll'); k.lathe([(-.2, .03), (.2, .03)], 'paper', (0, .05, 0), 12, rot(z=90)); [k.lathe([(0, .015), (.05, .022), (.06, 0)], D, (s * .2, .05, 0), 8, rot(z=-90 * s)) for s in (-1, 1)]; k.box((0, .05, 0), (.03, .066, .066), 'red', .01); k.save()
k = Kit('MusicBox'); k.box((0, .1, 0), (.44, .2, .32), D, .015); k.box((0, .3, -.17), (.44, .28, .03), D, .01, rot(x=-12)); k.quad((0, .3, -.148), .36, .2, V_, rot(x=-12)); k.lathe([(0, .07), (.03, .07), (.035, .02), (.12, .012), (.15, .03), (.2, .035), (.23, .012), (.25, .03), (.285, .02), (.29, 0)], 'ivory', (0, .2, .02), 10); k.lathe([(.12, .012), (.13, .07), (.135, .07), (.14, .02)], 'red', (0, .2, .02), 12); k.tube([(.22, .1, 0), (.3, .1, 0), (.3, .18, 0)], .01, G_, 5); k.save()
k = Kit('Banquet')  # 11 m long, cloth to the floor
xs = np.linspace(-5.5, 5.5, 111); ring = [(x, .9) for x in xs] + [(5.5, z) for z in np.linspace(.8, -.8, 17)] + [(x, -.9) for x in xs[::-1]] + [(-5.5, z) for z in np.linspace(-.8, .8, 17)] + [(-5.5, .9)]
k.cloth(ring, 'tablecloth', .16, .95, .028, 5, True, None, .5); k.quad((0, .951, 0), 11, 1.8, 'tablecloth', rot(x=-90), ((0, 0), (11, 0), (11, 1.8), (0, 1.8))); k.box((0, .957, 0), (11.02, .008, .55), V_, .002); [k.lathe([(0, .08), (.06, .09), (.12, .05), (.9, .06)], D, (x, 0, z), 8) for x in (-5, 0, 5) for z in (-.6, .6)]; k.save()
k = Kit('Toilet'); k.lathe([(0, .17), (.05, .17), (.12, .11), (.25, .14), (.38, .21), (.42, .22), (.42, .15), (.3, .1), (.28, 0)], 'ivory', (0, 0, .1), 18, None, lambda a, y: 1 + .22 * max(0, math.cos(a)), False); k.tube([(math.sin(a) * .19, .44, .12 + math.cos(a) * .23) for a in np.linspace(0, tau, 25)[:-1]], .025, D, 6, True); k.box((0, 1.75, -.2), (.5, .32, .2), D, .015); k.tube([(0, 1.6, -.2), (0, .4, -.2)], .022, G_, 8); k.tube([(.2, 1.6, -.12), (.2, 1.1, -.1)], .005, G_, 4); k.lathe([(0, .012), (.03, .022), (.09, .018), (.1, 0)], 'ivory', (.2, 1.02, -.1), 8); k.box((0, .68, -.13), (.4, .46, .025), D, .01, rot(x=-6)); k.save()
k = Kit('ZipSide'); k.box((0, 0, 0), (.022, 1, .012), 'rubber', .002); [k.box((.0, -.485 + i * .0334, -.008), (.02, .017, .012), G_, .002) for i in range(30)]; k.save()
k = Kit('ZipGap'); V = [(0, -.5, 0)]; F = []; n = 12
for i in range(1, n): y = -.5 + i / n; w = .5 * math.sin(math.pi * i / n) ** .6; V += [(-w, y, 0), (0, y, .06), (w, y, 0)]
V.append((0, .5, 0)); F += [(0, 2, 1), (0, 3, 2)]
for i in range(n - 2): a = 1 + i * 3; F += [(a, a + 1, a + 4, a + 3), (a + 1, a + 2, a + 5, a + 4)]
a = 1 + (n - 2) * 3; F += [(a, a + 1, a + 3), (a + 1, a + 2, a + 3)]; k.add(V, F, 'shirt', True); k.save()
k = Kit('ZipPull'); k.box((0, 0, -.012), (.05, .05, .022), G_, .006); k.box((0, -.055, -.022), (.022, .08, .008), G_, .003); k.save()
k = Kit('Rack'); k.box((0, 0, .02), (1.6, .08, .03), D, .006); [k.tube([(-.7 + i * .2, -.03, .04), (-.7 + i * .2, -.08, .06), (-.7 + i * .2, -.1, .04)], .006, I, 4) for i in range(8)]; [k.lathe([(0, .09 + .02 * (i % 3)), (.05, .1 + .02 * (i % 3)), (.055, 0)], ['copper', I][i % 2], (-.7 + i * .2, -.34 - .02 * (i % 3), .06), 14, rot(x=90)) for i in range(8)]; [k.box((-.7 + i * .2, -.17, .06), (.018, .18, .01), ['copper', I][i % 2], .003) for i in range(8)]; k.save()
print('DONE')
