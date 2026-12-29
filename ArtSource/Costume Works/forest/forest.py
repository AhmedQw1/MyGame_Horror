# The rest of the forest: tall pines with bare trunks, dead ones, old trees without leaves, young firs, and what lies and grows below them.
# blender -b --factory-startup -P forest.py -- <folder with Fir_color.png and FirBark_color.jpg> <out folder>
import bpy, bmesh, math, random, sys, numpy as np
from mathutils import Vector, Matrix, Quaternion
IN, OUT = [a.rstrip('/') + '/' for a in sys.argv[sys.argv.index('--') + 1:][:2]]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
sc.render.engine = 'CYCLES'; sc.cycles.samples = 12; sc.cycles.use_denoising = False; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'; sc.cycles.transparent_max_bounces = 40; sc.world = bpy.data.worlds.new('w')
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'; cam.data.clip_end = 200
def px(im): a = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(im.size[1], im.size[0], 4)
def save(a, path): im = bpy.data.images.new('x', a.shape[1], a.shape[0], alpha=True); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(a.astype(np.float32).ravel()); im.filepath_raw = path; im.file_format = 'PNG'; im.save(); bpy.data.images.remove(im)
def bleed(a):
    c = a.copy(); solid = (c[..., 3:4] > .3).astype(np.float32); out = np.where(solid > 0, c[..., :3], 0); have = solid.copy(); step = 1
    for _ in range(9):
        s = sum(np.roll(out * have, d, ax) for d in (-step, step) for ax in (0, 1)); n = sum(np.roll(have, d, ax) for d in (-step, step) for ax in (0, 1)); fill = (have == 0) & (n > 0); out = np.where(fill, s / np.maximum(n, 1e-5), out); have = np.maximum(have, (n > 0).astype(np.float32)); step = min(step * 2, 64)
    c[..., :3] = np.where(have > 0, out, (.10, .08, .06)); return c
def glow(name, tex=None, alpha=False, color=(1, 1, 1)):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new; e = N('ShaderNodeEmission'); o = N('ShaderNodeOutputMaterial'); e.inputs[0].default_value = (*color, 1)
    if tex: t = N('ShaderNodeTexImage'); t.image = tex; L(t.outputs[0], e.inputs[0])
    if tex and alpha: tr = N('ShaderNodeBsdfTransparent'); mx = N('ShaderNodeMixShader'); L(t.outputs[1], mx.inputs[0]); L(tr.outputs[0], mx.inputs[1]); L(e.outputs[0], mx.inputs[2]); L(mx.outputs[0], o.inputs[0])
    else: L(e.outputs[0], o.inputs[0])
    return m
def shot(path, w, h, size, at, turn): sc.render.resolution_x, sc.render.resolution_y = w, h; cam.data.sensor_fit = 'VERTICAL'; cam.data.ortho_scale = size; cam.location = at; cam.rotation_euler = turn; sc.render.filepath = path; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(path, check_existing=False); a = px(im); bpy.data.images.remove(im); return a
def link(name, bm, mats, normals=None):
    me = bpy.data.meshes.new(name); bm.verts.index_update(); ns = [normals.get(v, Vector((0, 0, 1))) for v in bm.verts] if normals is not None else None; bm.to_mesh(me); bm.free(); [me.materials.append(m) for m in mats]
    for p in me.polygons: p.use_smooth = True
    if ns: me.normals_split_custom_set_from_vertices(ns)
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); return o
# ---------- a picture with four tiles: two bare twigs, a bramble cane, a small tree with its last leaves
rnd = random.Random(8); cols = [glow('b%d' % i, None, False, c) for i, c in enumerate([(.115, .088, .062), (.075, .058, .044), (.17, .135, .10), (.060, .082, .030), (.090, .105, .038), (.13, .085, .030), (.155, .062, .026), (.10, .036, .030)])]
def rod(bm, a, c, r0, r1, mat, z=0):
    d = (c - a); d = d.normalized() if d.length > 1e-6 else Vector((0, 1, 0)); s = Vector((d.y, -d.x, 0)); f = bm.faces.new([bm.verts.new(p + Vector((0, 0, z))) for p in (a - s * r0, a + s * r0, c + s * r1, c - s * r1)]); f.material_index = mat
def leaf(bm, at, ang, size, mats, z, thin=.34):
    d = Vector((-math.sin(ang), math.cos(ang), 0)); s = Vector((d.y, -d.x, 0)); k = rnd.choice(mats)
    for side, m in ((1, k), (-1, k if rnd.random() < .5 else rnd.choice(mats))): f = bm.faces.new([bm.verts.new(at + d * size * t + s * side * size * w + Vector((0, 0, z))) for t, w in ((0, 0), (.22, thin * .8), (.5, thin), (.8, thin * .55), (1, 0))]); f.material_index = m
def fork(bm, a, ang, L_, r, depth, leaves=None):
    n = max(3, int(L_ / .11)); p = a; 
    for i in range(n):
        ang += rnd.uniform(-.17, .17); q = p + Vector((-math.sin(ang), math.cos(ang), 0)) * L_ / n; q.x = max(-.52, min(.52, q.x)); q.y = min(2.14, q.y); t = (i + 1) / n; rod(bm, p, q, r * (1 - .75 * (i / n)), r * (1 - .75 * t), rnd.choice((0, 0, 1, 2)) if depth else 0, .01 * depth)
        if depth < 3 and t > (.16 if depth == 0 else .1) and rnd.random() < (.95, .8, .5)[depth]: s = rnd.choice((-1, 1)); fork(bm, q, ang + s * rnd.uniform(.42, .85), L_ * (1 - t * .7) * rnd.uniform(.32, .55), r * (1 - .75 * t) * .6, depth + 1, leaves)
        if leaves and depth and rnd.random() < leaves[1]: leaf(bm, q, ang + rnd.uniform(-1.3, 1.3), rnd.uniform(.06, .105), leaves[0], .05 + rnd.random() * .05)
        p = q
def bramble(bm):
    p = Vector((0, 0, 0)); ang = 0
    for i in range(34):
        ang += rnd.uniform(-.09, .09) - p.x * .35; q = p + Vector((-math.sin(ang), math.cos(ang), 0)) * .063; rod(bm, p, q, .017 - i * .0003, .017 - (i + 1) * .0003, 7 if rnd.random() < .7 else 0, .02)
        for s in (-1, 1):
            if rnd.random() < .5: rod(bm, q, q + Vector((s * .026, -.008, 0)), .005, .001, 7, .03)
            if rnd.random() < .62:
                b = ang - s * rnd.uniform(.8, 1.3); e = q + Vector((-math.sin(b), math.cos(b), 0)) * rnd.uniform(.08, .17); rod(bm, q, e, .006, .004, 7, .03); size = rnd.uniform(.13, .20); pal = (3, 3, 4, 5) if rnd.random() < .7 else (5, 6, 7)
                for a in (-.95, 0, .95): leaf(bm, e, b + a, size * (1 if a == 0 else .8), pal, .04 + rnd.random() * .04, .33)
        p = q
tiles = []
for k in range(4):
    bm = bmesh.new()
    if k == 0: fork(bm, Vector((0, 0, 0)), 0, 2.1, .024, 0)
    elif k == 1: fork(bm, Vector((0, 0, 0)), .1, 2.05, .021, 0); fork(bm, Vector((0, .2, 0)), -.5, 1.1, .015, 1)
    elif k == 2: bramble(bm)
    else: fork(bm, Vector((0, 0, 0)), 0, 2.08, .02, 0, ((5, 6, 5, 4), .42))
    o = link('tile', bm, cols); tiles.append(shot(OUT + '_t%d.png' % k, 512, 1024, 2.2, (0, 1.08, 5), (0, 0, 0))); bpy.data.objects.remove(o)
atlas = bleed(np.concatenate(tiles, 1)); save(atlas, OUT + 'Twigs_color.png')
# ---------- trees
fm, tm, bk = [bpy.data.materials.new(n) for n in ('Fir', 'Twigs', 'FirBark')]
class Tree:
    def __init__(s, name, leafmat): s.name, s.mats, s.bm, s.nr = name, [leafmat, bk], bmesh.new(), {}; s.uv = s.bm.loops.layers.uv.new('UVMap')
    def tube(s, pts, rad, sides, twist=0):
        rings = []; v0 = 0
        for i, p in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized(); x = d.cross(Vector((.13, .97, .2))).normalized(); y = d.cross(x); ring = []
            for k in range(sides + 1): a = 2 * math.pi * k / sides + twist; o = x * math.cos(a) + y * math.sin(a); v = s.bm.verts.new(p + o * rad[i]); s.nr[v] = (o + Vector((0, 0, .1))).normalized(); ring.append(v)
            v1 = v0 + ((p - pts[i - 1]).length / 2.2 if i else 0)
            if rings:
                for k in range(sides):
                    f = s.bm.faces.new((rings[-1][k], ring[k], ring[k + 1], rings[-1][k + 1])); f.material_index = 1
                    for l, u in zip(f.loops, ((k / sides, v0), (k / sides, v1), ((k + 1) / sides, v1), ((k + 1) / sides, v0))): l[s.uv].uv = u
            rings.append(ring); v0 = v1
    def card(s, base, d, L_, w, tile, up, sag, seg, fold, roll, mid):
        side = d.cross(Vector((0, 0, 1))); side = -side.normalized() if side.length > .05 else Vector((1, 0, 0)); rows = []; taper = (.85, 1, .9) if seg == 2 else (1, 1)
        for i in range(seg + 1):
            t = i / seg; p = base + d * L_ * t * .97 + Vector((0, 0, L_ * (up * t - sag * t * t))); k = w * taper[i]; row = [s.bm.verts.new(p - side * k + Vector((0, 0, -k * fold + roll * k))), s.bm.verts.new(p), s.bm.verts.new(p + side * k + Vector((0, 0, -k * fold - roll * k)))]; rows.append(row)
            for v in row: s.nr[v] = ((v.co - mid).normalized() * .8 + Vector((0, 0, .45))).normalized()
        for i in range(seg):
            for q in range(2):
                f = s.bm.faces.new((rows[i][q], rows[i][q + 1], rows[i + 1][q + 1], rows[i + 1][q])); f.material_index = 0; kx = lambda c, r: tile * .25 + .25 * (.5 + (c - 1) * .5 * taper[r] * .99)
                for l, u in zip(f.loops, ((kx(q, i), i / seg), (kx(q + 1, i), i / seg), (kx(q + 1, i + 1), (i + 1) / seg), (kx(q, i + 1), (i + 1) / seg))): l[s.uv].uv = (u[0], .004 + u[1] * .985)
    def done(s): n = sum(len(f.verts) - 2 for f in s.bm.faces); o = link(s.name, s.bm, s.mats, s.nr); print(s.name, n); return o
def conifer(name, seed, h, start, spread, dens, dead, lod, bend=.05, top=.98, r0=None, upness=0., stubs=0, tuft=1.):
    r = random.Random(seed); T = Tree(name, fm); lean = Vector((r.uniform(-.03, .03), r.uniform(-.03, .03), 0)); ph = r.uniform(0, 6); at = lambda z: Vector((lean.x * z + math.sin(z * .3 + ph) * bend, lean.y * z + math.cos(z * .26 + ph) * bend, z)); R0 = r0 or h * .0085 + .02
    zs = [-.4, 0, .3, 1.2, 3] + [h * k for k in (.3, .45, .6, .75, .88, top)] if lod == 0 else [-.4, .25, h * .4, h * .7, h * top]; zs = sorted(set(z for z in zs if z <= h * top)); T.tube([at(z) for z in zs], [R0 * ((1 - max(0, z) / h) ** .8 + .03) * (1.5 if z < .1 else 1.15 if z < .4 else 1) for z in zs], (9, 5)[lod])
    if top < .9:  # it broke off here: splinters
        for i in range(5 if lod == 0 else 2): a = i * 1.3; p = at(h * top); rr = R0 * ((1 - top) ** .8 + .03); q = Vector((math.cos(a), math.sin(a), 0)) * rr * .6; T.tube([p + q - Vector((0, 0, .2)), p + q * 1.1 + Vector((0, 0, r.uniform(.25, .9)))], [rr * .45, .008], 4)
    n = 0
    for i in range(stubs):  # what is left of the lower branches
        z = r.uniform(1.6, start + .5); a = r.uniform(0, 6.3); L_ = r.uniform(.35, 1.3); keep = lod == 0 or i % 2 == 0; k3 = r.random()
        if not keep: continue
        d = Vector((math.cos(a), math.sin(a), 0)); b = at(z)
        if k3 < .55: T.card(b, d, L_ * 1.3, L_ * .5, 3, r.uniform(-.25, .1), .1, 1, .2, 0, b - Vector((0, 0, 1)))
        elif lod == 0: T.tube([b, b + d * L_ * .6 + Vector((0, 0, r.uniform(-.1, .1)))], [.022, .008], 4)
    z = start
    while z < h * min(top, 1) - .3:
        t = (z - start) / max(.1, h - start); m = max(2, int(round((5.2 - 1.6 * t) * dens))); p0 = r.uniform(0, 6.3)
        for i in range(m):
            L_ = spread * ((math.sin(min(1, .25 + t * 1.1) * math.pi) * .55 + .5) if upness else ((1 - t) ** .8 * .95 + .1)) * r.uniform(.6, 1.15); isdead = r.random() < dead; tile = 3 if isdead else r.randrange(3); zz = z + r.uniform(-.2, .2); a = p0 + i * 2 * math.pi / m + r.uniform(-.35, .35); up = (r.uniform(-.38, -.12) + t * .75) if not upness else r.uniform(-.05, .3) * upness + t * .5; roll = r.uniform(-.25, .25); n += 1
            if lod and n % 2: continue
            d = Vector((math.cos(a), math.sin(a), 0)); base = at(zz); T.card(base, d, L_ * (1 if lod == 0 else 1.06), L_ * .62 * tuft * (1 if lod == 0 else 1.4), tile, up, .3 if lod == 0 else .18, 2 - lod, .32, roll, Vector((base.x, base.y, zz - L_ * .5)))
        z += .62 * (1 - .4 * t) / dens ** .5 * (1.25 if upness else 1)
    return T.done()
def broad(name, seed, h, lod, crook=.22, tilt=0.):
    r = random.Random(seed); T = Tree(name, tm); tips = []
    def limb(p, d, L_, rad, depth):
        k = (6, 4, 3)[depth] if lod == 0 else (4, 2, 1)[depth]; pts, rs = [p], [rad]; ds = [d]
        for i in range(k): d = (d + Vector((r.uniform(-1, 1), r.uniform(-1, 1), r.uniform(-.55, .9))) * crook * (1, 1.25, 1.4)[depth] + Vector((0, 0, .05))).normalized(); p = p + d * L_ / k; pts.append(p); ds.append(d); rs.append(max(.012, rad * (1 - .72 * (i + 1) / k)))
        if depth == 0: pts.insert(0, pts[0] - Vector((0, 0, .5))); rs.insert(0, rad * 1.6); rs[1] = rad * 1.35; ds.insert(0, ds[0])
        T.tube(pts, rs, (9, 6, 4)[depth] if lod == 0 else (6, 4, 3)[depth]); n = len(pts) - 1
        if depth < 2:
            for i in range((8, 5)[depth]):
                f = r.uniform(.38 if depth == 0 else .3, 1); j = min(n - 1, int(f * n)); q = pts[j].lerp(pts[j + 1], f * n - j); a = r.uniform(0, 6.3); o = Vector((math.cos(a), math.sin(a), r.uniform(.05, .75))).normalized(); limb(q, (ds[j] * .45 + o).normalized(), L_ * (.62 if depth == 0 else .55) * r.uniform(.65, 1.1) * (1.2 - f * .5), max(.016, rs[j] * .58), depth + 1)
        if depth: tips.append((pts[-1], d, depth)); tips.append((pts[len(pts) // 2], (d + Vector((r.uniform(-.8, .8), r.uniform(-.8, .8), .2))).normalized(), depth))
    limb(Vector((0, 0, 0)), Vector((tilt, tilt * .4, 1)).normalized(), h * .72, h * .021 + .03, 0)
    for i, (p, d, depth) in enumerate(tips):
        for c in range(2 if lod == 0 else 1):
            if lod and i % 3 == 2: continue
            L_ = r.uniform(1.1, 1.9) * (1.15 if lod else 1); e = (d + Vector((r.uniform(-.5, .5), r.uniform(-.5, .5), r.uniform(-.2, .3)))).normalized(); flat = Vector((e.x, e.y, 0)); up = e.z; flat = flat if flat.length > .2 else Vector((.4, .2, 0)); T.card(p, flat, L_, L_ * .29, r.choice((0, 1)), up, .06, 1, r.uniform(-.2, .5), r.uniform(-.9, .9), Vector((0, 0, h * .5)))
    return T.done()
L0 = {'Pine0': lambda l: conifer('Pine0_%d' % l, 5, 23, 12.5, 2.5, 1.05, .10, l, .14, .985, .235, 1., 22, 1.15), 'Pine1': lambda l: conifer('Pine1_%d' % l, 15, 19.5, 9.2, 2.3, 1.0, .16, l, .22, .985, .20, 1., 18, 1.15), 'Dead0': lambda l: conifer('Dead0_%d' % l, 25, 16, 3.2, 1.9, .55, 1., l, .1, .80, .18, 0, 10), 'Dead1': lambda l: conifer('Dead1_%d' % l, 35, 12, 2.0, 1.2, .3, 1., l, .08, .48, .22, 0, 6), 'Broad0': lambda l: broad('Broad0_%d' % l, 6, 13.5, l), 'Broad1': lambda l: broad('Broad1_%d' % l, 19, 11, l, .3, .16), 'Young0': lambda l: conifer('Young0_%d' % l, 45, 2.7, .12, .95, 1.5, .04, l, .02, .97, .035), 'Fir4': lambda l: conifer('Fir4_%d' % l, 55, 16, 2.4, 2.5, 1.2, .3, l, .16, .985, .15)}
trees = {k: [f(0), f(1)] for k, f in L0.items()}
def show(a, b, c): 
    return {'Fir': a, 'Twigs': b, 'FirBark': c}
firp = bpy.data.images.load(IN + 'Fir_color.png'); looks = show(glow('sf', firp, True), glow('st', bpy.data.images.load(OUT + 'Twigs_color.png'), True), glow('sb', bpy.data.images.load(IN + 'FirBark_color.jpg')))
def dress(o, on):
    for i, m in enumerate(list(o.data.materials)):
        for n, s in looks.items():
            if on and m.name == n: o.data.materials[i] = s
            if not on and m == s: o.data.materials[i] = bpy.data.materials[n]
# ---------- far away: a picture of each from the side, eight in one file
CW, CH = 256, 1024; strip, dims, names = [], [], list(trees); all_ = [o for q in trees.values() for o in q]
for n in names:
    o = trees[n][0]; dress(o, True)
    for q in all_: q.hide_render = q != o
    top = max(v.co.z for v in o.data.vertices); size = top + .3; wide = max(size / 4, max(abs(v.co.x) for v in o.data.vertices) * 2.05); dims.append((wide, size)); a = shot(OUT + '_f.png', max(16, int(round(CH * wide / size))), CH, size, (0, -60, size / 2 - .1), (math.pi / 2, 0, 0)); xs = (np.arange(CW) + .5) / CW * a.shape[1]; k = max(1, a.shape[1] // CW); pre = a.copy(); pre[..., :3] *= pre[..., 3:4]; idx = np.linspace(0, a.shape[1], CW + 1).astype(int); small = np.stack([pre[:, idx[i]:max(idx[i] + 1, idx[i + 1])].mean(1) for i in range(CW)], 1); small[..., :3] /= np.maximum(small[..., 3:4], 1e-4); small[..., 3] = np.clip(small[..., 3] * 1.55, 0, 1); small[:, :2, 3] = 0; small[:, -2:, 3] = 0; strip.append(small); dress(o, False)
save(bleed(np.concatenate(strip, 1)), OUT + 'FirFarB_color.png'); fb = bpy.data.materials.new('FirFarB'); flats = {}
for i, n in enumerate(names):
    wide, size = dims[i]; bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); nr = {}
    for a in (0, math.pi / 2):
        d = Vector((math.cos(a), math.sin(a), 0)); q = []
        for x, z in ((-1, 0), (1, 0), (1, size), (-1, size)): v = bm.verts.new(d * x * wide / 2 + Vector((0, 0, z - .1))); nr[v] = (d * x * .7 + Vector((0, 0, .7))).normalized(); q.append(v)
        f = bm.faces.new(q)
        for l, u in zip(f.loops, ((0, 0), (1, 0), (1, 1), (0, 1))): l[uv].uv = ((i + u[0]) / len(names), u[1])
    flats[n] = link(n + '_2', bm, [fb], nr)
# ---------- on the ground
small = []
def floor(name, seed, leafmat, build): T = Tree(name, leafmat); build(T, random.Random(seed)); small.append(T.done())
def canes(T, r, n, size):  # thin canes in arches, small leaves, all normals mostly up so that the moon does not light one half only
    for i in range(n): a = i * 2.39996 + r.uniform(-.3, .3); d = Vector((math.cos(a), math.sin(a), 0)); L_ = r.uniform(.5, 1.) * size; T.card(d * r.uniform(0, .3) * size, d, L_, L_ * .2, 2, r.uniform(1.2, 1.9), r.uniform(1.25, 1.9), 2, r.uniform(.1, .5), r.uniform(-.7, .7), Vector((0, 0, -2.)))
floor('Bramble0', 3, tm, lambda T, r: canes(T, r, 18, 1.05)); floor('Bramble1', 4, tm, lambda T, r: canes(T, r, 13, .85))
def sapling(T, r):
    for i in range(3): a = r.uniform(0, 3.1); T.card(Vector((0, 0, 0)), Vector((math.cos(a), math.sin(a), 0)) * .12, 2.3, .55, 3, 1., .0, 1, 0, 0, Vector((0, 0, .2)))
def stand(T, r, tile, h, n):  # upright cards that cross
    for i in range(n):
        a = i * math.pi / n + r.uniform(-.2, .2); d = Vector((math.cos(a), math.sin(a), 0)); w = h * .25; q = [T.bm.verts.new(d * x * w + Vector((r.uniform(-.05, .05), 0, z))) for x, z in ((-1, -.05), (1, -.05), (1, h), (-1, h))]; f = T.bm.faces.new(q); f.material_index = 0
        for v, l, u in zip(q, f.loops, ((0, 0), (1, 0), (1, 1), (0, 1))): l[T.uv].uv = ((tile + .005 + u[0] * .99) * .25, .004 + u[1] * .985); T.nr[v] = (Vector((v.co.x, v.co.y, 0)) * .6 + Vector((0, 0, .8))).normalized()
floor('Sapling0', 5, tm, lambda T, r: stand(T, r, 3, 3.1, 3)); floor('Sapling1', 6, tm, lambda T, r: stand(T, r, 1, 2.4, 3))
def stick(T, r, L_, rad, leafy):
    p = Vector((-L_ / 2, 0, rad * .8)); pts = [p]; d = Vector((1, 0, 0))
    for i in range(5): d = (d + Vector((0, r.uniform(-.28, .28), 0))).normalized(); p = p + d * L_ / 5; p.z = rad * r.uniform(.5, 1.2); pts.append(p.copy())
    T.tube(pts, [rad * (1 - .15 * i) for i in range(6)], 6)
    for i in range(leafy): q = pts[1 + i % 5]; a = r.uniform(.4, 1.1) * r.choice((-1, 1)); e = Vector((math.cos(a), math.sin(a), 0)); s = r.uniform(.6, 1.1); T.card(q, e, s, s * .27, r.choice((0, 1)), r.uniform(.05, .3), .15, 1, .1, r.uniform(-.2, .2), Vector((0, 0, -1)))
floor('Stick0', 7, tm, lambda T, r: stick(T, r, 2.6, .05, 6)); floor('Stick1', 8, tm, lambda T, r: stick(T, r, 1.5, .035, 3)); floor('Stick2', 9, tm, lambda T, r: stick(T, r, 3.6, .085, 5))
def roots(T, r):
    for i in range(7):
        a = i * 2 * math.pi / 7 + r.uniform(-.3, .3); L_ = r.uniform(.7, 1.5); d = Vector((math.cos(a), math.sin(a), 0)); s = Vector((-d.y, d.x, 0)) * r.uniform(-.35, .35); T.tube([d * .08 + Vector((0, 0, .52)), d * .24 + Vector((0, 0, .2)), d * L_ * .5 + s * .3 + Vector((0, 0, .07)), d * L_ + s + Vector((0, 0, -.06))], [.10, .085, .055, .02], 6)
floor('Roots0', 10, tm, roots)
def shrooms(T, r, n, spread, size):  # the bark picture tinted by its own material would be too dark, so caps use a pale corner of the twig picture
    for i in range(n):
        a, q = r.uniform(0, 6.3), spread * math.sqrt(r.random()); c = Vector((math.cos(a) * q, math.sin(a) * q, 0)); s = size * r.uniform(.5, 1.2); h = s * r.uniform(1., 1.7); tilt = Vector((r.uniform(-.2, .2), r.uniform(-.2, .2), 1)).normalized(); top = c + tilt * h
        def lathe(prof, sides):
            rings = []
            for rad, z, nz in prof:
                ring = []
                for k in range(sides): b = 2 * math.pi * k / sides; o = Vector((math.cos(b), math.sin(b), 0)); v = T.bm.verts.new(c + tilt * z + o * rad); T.nr[v] = (o * (1 - abs(nz)) + Vector((0, 0, nz))).normalized(); ring.append(v)
                rings.append(ring)
            for j in range(len(rings) - 1):
                for k in range(sides): f = T.bm.faces.new((rings[j][k], rings[j][(k + 1) % sides], rings[j + 1][(k + 1) % sides], rings[j + 1][k])); f.material_index = 0
        lathe([(s * .16, -.03, 0), (s * .11, h * .9, 0)], 5); lathe([(s * .12, h * .8, -.8), (s * .62, h * .78, -.2), (s * .56, h * .95, .5), (s * .3, h * 1.13, .85), (0.001, h * 1.2, 1)], 7)
sm_ = bpy.data.materials.new('Shroom')
floor('Shroom0', 11, sm_, lambda T, r: shrooms(T, r, 9, .32, .085)); floor('Shroom1', 12, sm_, lambda T, r: shrooms(T, r, 5, .16, .12))
everything = [o for n in names for o in trees[n] + [flats[n]]] + small
for o in everything:
    o.hide_render = False; bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=OUT + o.name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
# ---------- a look
looks['FirFarB'] = glow('sx', bpy.data.images.load(OUT + 'FirFarB_color.png'), True); looks['Shroom'] = glow('sg', None, False, (.35, .24, .14)); x = 0
for o in everything[:len(names) * 3]: dress(o, True); o.location.x = x; x += 5.6
for o in small: o.hide_render = True
sc.render.film_transparent = False; sc.world.use_nodes = True; next(n for n in sc.world.node_tree.nodes if n.type == 'BACKGROUND').inputs[0].default_value = (.30, .34, .42, 1); shot(OUT + '_look.png', 2000, 390, 26, (x / 2 - 2.8, -60, 11.5), (math.pi / 2, 0, 0))
for o in everything: o.hide_render = True
x = 0
for o in small: dress(o, True); o.hide_render = False; o.location.x = x; x += 2.9
shot(OUT + '_small.png', 2000, 330, x * .165, (x / 2 - 1.4, -30, 13), (math.radians(68), 0, 0)); print('done')
