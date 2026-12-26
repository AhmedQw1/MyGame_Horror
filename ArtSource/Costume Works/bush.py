# bush.py -- <folder with shrub_0N_color.png> <out folder>: full bushes from photographed leaves. Twigs are laid out of single leaves and photographed into four picture cards, the cards stand around a middle.
import bpy, bmesh, math, random, sys, numpy as np
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index('--') + 1:]; SRC, OUT = A[0] + '/', A[1] + '/'
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; rnd = random.Random(11)
sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.use_denoising = False; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'; sc.cycles.transparent_max_bounces = 60; sc.world = bpy.data.worlds.new('w')
def px(im): a = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(im.size[1], im.size[0], 4)
def save(a, path, jpg=False):
    im = bpy.data.images.new('x', a.shape[1], a.shape[0], alpha=not jpg); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(a.astype(np.float32).ravel()); im.filepath_raw = path; im.file_format = 'JPEG' if jpg else 'PNG'; im.save(); bpy.data.images.remove(im)
def flat(name, img, k, raw=False):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new; e = N('ShaderNodeEmission'); o = N('ShaderNodeOutputMaterial')
    if img is None: e.inputs[0].default_value = (*k, 1); L(e.outputs[0], o.inputs[0]); return m
    t = N('ShaderNodeTexImage'); t.image = img; mx = N('ShaderNodeMix'); mx.data_type = 'RGBA'; mx.blend_type = 'MULTIPLY'; mx.inputs[0].default_value = 1; mx.inputs[7].default_value = (*k, 1); L(t.outputs[0], mx.inputs[6]); L(mx.outputs[2], e.inputs[0])
    tr = N('ShaderNodeBsdfTransparent'); ms = N('ShaderNodeMixShader'); L(t.outputs[1], ms.inputs[0]); L(tr.outputs[0], ms.inputs[1]); L(e.outputs[0], ms.inputs[2]); L(ms.outputs[0], o.inputs[0]); return m
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'
pic = {n: bpy.data.images.load(SRC + 'shrub_0%d_color.png' % n) for n in (1, 2, 3)}
# Where the leaves lie in the pictures: middle of the stalk, tip, half width (all 0..1, y up).
leaves = {
    1: [((.142, .715), (.103, .915), .068), ((.590, .640), (.573, .985), .125), ((.825, .655), (.786, .870), .070), ((.365, .205), (.336, .585), .137), ((.815, .235), (.858, .600), .110)],
    2: [((.265, .155), (.237, .695), .068), ((.572, .155), (.565, .675), .050), ((.775, .185), (.688, .585), .046), ((.923, .185), (.832, .600), .046), ((.780, .595), (.763, .960), .034)],
    3: [((.166, .715), (.140, .955), .108), ((.420, .660), (.380, .875), .098), ((.185, .360), (.165, .685), .142), ((.625, .080), (.590, .390), .138), ((.535, .430), (.520, .615), .066)]}
def tile(kind, seed, full):
    r = random.Random(seed); bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); shades = (.55, .8, 1.05)
    def rod(a, c, r0, r1, z):
        d = (c - a).normalized(); s = Vector((-d.y, d.x, 0)); q = [bm.verts.new((*p.xy, z)) for p in (a - s * r0, a + s * r0, c + s * r1, c - s * r1)]; bm.faces.new(q).material_index = 3
    def leaf(at, ang, size, z, dark):
        b, t, hw = r.choice(leaves[kind]); b = Vector(b); t = Vector(t); ax = t - b; ln = ax.length; ax /= ln; sd = Vector((ax.y, -ax.x)); lo = b - ax * ln * .03; hi = t + ax * ln * .03
        squash = r.uniform(.62, 1.0); w = size * hw / ln * squash; D = Vector((-math.sin(ang), math.cos(ang), 0)); X = Vector((D.y, -D.x, 0)); tilt = r.uniform(.8, 1.0); P = [at - X * w, at + X * w, at + X * w + D * size * tilt, at - X * w + D * size * tilt]; q = [bm.verts.new((p.x, p.y, z + r.uniform(0, .004))) for p in P]; f = bm.faces.new(q); f.material_index = dark
        for l, u in zip(f.loops, (lo - sd * hw, lo + sd * hw, hi + sd * hw, hi - sd * hw)): l[uv].uv = u
    def stem(base, ang, length, thick, z, n, leafsize, sub):
        p = base.copy(); a = ang; seg = 9; pts = [p.copy()]; bend = r.uniform(-.22, .22)
        for i in range(seg): a += bend / seg + r.uniform(-.05, .05); p = p + Vector((-math.sin(a), math.cos(a), 0)) * length / seg; pts.append(p.copy())
        for i in range(seg): rod(pts[i], pts[i + 1], thick * (1 - .8 * i / seg), thick * (1 - .8 * (i + 1) / seg), z - .001)
        for i in range(n):
            t = .10 + .9 * (i + r.uniform(0, .5)) / n; k = min(seg - 1, int(t * seg)); q = pts[k].lerp(pts[k + 1], t * seg - k); s = 1 if i % 2 else -1; leaf(q, a + s * (r.uniform(.5, 1.05) * (1 - .55 * t)), leafsize * r.uniform(.72, 1.15) * (1 - .35 * t), z + r.uniform(-.02, .03), 0 if z < -.02 else r.choice((1, 1, 2)))
        leaf(pts[-1], a, leafsize * .8, z + .03, 2)
        if sub:
            m = r.choice((4, 5)) if full else 3
            for i in range(m): t = .22 + .55 * i / m; k = int(t * seg); s = 1 if i % 2 else -1; stem(pts[k], a + s * r.uniform(.45, .8), length * r.uniform(.34, .47) * (1 - .3 * t), thick * .5, z + r.uniform(-.05, .02), int(n * .55), leafsize * .92, False)
    n = {1: 11, 2: 17, 3: 10}[kind]; size = {1: .20, 2: .27, 3: .19}[kind]; stem(Vector((0, 0, 0)), 0, .92, .009, 0, n if full else int(n * .6), size, True)
    me = bpy.data.meshes.new('t'); bm.to_mesh(me); bm.free(); tint = {1: (.80, .86, .66), 2: (.92, .98, .84), 3: (.82, .84, .62)}[kind]
    for k in shades: me.materials.append(flat('l', pic[kind], tuple(c * k for c in tint)))
    me.materials.append(flat('s', None, (.052, .034, .022))); o = bpy.data.objects.new('t', me); sc.collection.objects.link(o); cam.location = (0, .56, 5); cam.rotation_euler = (0, 0, 0); cam.data.ortho_scale = 1.16; sc.render.resolution_x, sc.render.resolution_y = 512, 1024; sc.render.filepath = OUT + '_t.png'; bpy.ops.render.render(write_still=True); a = px(bpy.data.images.load(OUT + '_t.png', check_existing=False)); bpy.data.objects.remove(o); return a
def bleed(a):
    c = a.copy(); w = a[..., 3:4]; solid = (w > .3).astype(np.float32); out = np.where(solid > 0, c[..., :3], 0); have = solid.copy(); step = 1
    for _ in range(9):
        s = sum(np.roll(out * have, d, ax) for d in (-step, step) for ax in (0, 1)); n = sum(np.roll(have, d, ax) for d in (-step, step) for ax in (0, 1)); fill = (have == 0) & (n > 0); out = np.where(fill, s / np.maximum(n, 1e-5), out); have = np.maximum(have, (n > 0).astype(np.float32)); step = min(step * 2, 64)
    c[..., :3] = np.where(have > 0, out, (.03, .04, .02)); return c
kinds = [(2, 3, True), (2, 8, True), (1, 5, True), (3, 6, False)]; tiles = [tile(*k) for k in kinds]; atlas = bleed(np.concatenate(tiles, 1)); save(atlas, OUT + 'Bush_color.png'); print('MADE cards', atlas.shape, 'covered', [round(float((t[..., 3] > .5).mean()), 2) for t in tiles], flush=True)
mat = bpy.data.materials.new('Bush')
def bush(name, seed, which, width, height, cards):
    r = random.Random(seed); bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); nr = {}; mid = Vector((0, 0, height * .38))
    for i in range(cards):
        ring = i / cards; el = math.radians(18 + 66 * ring ** .8 + r.uniform(-7, 7)); az = i * 2.39996 + r.uniform(-.25, .25); d = Vector((math.cos(az), math.sin(az), 0)); s = Vector((-math.sin(az), math.cos(az), 0)); reach = math.hypot(width * .5 * math.cos(el), height * math.sin(el)) * r.uniform(.82, 1.08); w = reach * .27 * r.uniform(.9, 1.15) + .05; base = d * r.uniform(0, .07) * width + s * r.uniform(-.05, .05) * width; rows = []; roll = r.uniform(-.5, .5); tl = r.choice(which); fl = r.random() < .5
        for j in range(3):
            t = j / 2; h = reach * (math.sin(el) * t - .20 * t * t * math.cos(el)); p = base + d * reach * math.cos(el) * t * (1 + .10 * t) + Vector((0, 0, max(h, .015) - .03 * (j == 0))); k = w * (.75, 1.0, .92)[j]; up = (Vector((0, 0, 1)) * math.cos(el) - d * math.sin(el)); fold = -.28 * k; row = []
            for q in (-1, 0, 1): v = p + s * k * q + up * (fold * abs(q) + roll * k * q * .6); v.z = max(v.z, -.02); row.append(bm.verts.new(v))
            rows.append(row)
            for v in row: o = v.co - mid; nr[v] = (o.normalized() * .85 + Vector((0, 0, .35))).normalized()
        for j in range(2):
            for q in range(2):
                f = bm.faces.new((rows[j][q], rows[j][q + 1], rows[j + 1][q + 1], rows[j + 1][q])); W = (.75, 1.0, .92)
                for l, (a, b) in zip(f.loops, ((q, j), (q + 1, j), (q + 1, j + 1), (q, j + 1))): c = (a - 1) * (-1 if fl else 1); l[uv].uv = (.25 * (tl + .5 + c * .49 * W[b]), .012 + b / 2 * .976)
    bm.verts.index_update(); ns = [nr[v] for v in bm.verts]; me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(mat)
    for p in me.polygons: p.use_smooth = True
    me.normals_split_custom_set_from_vertices(ns); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); v = [q.co for q in me.vertices]; print('MADE', name, sum(len(p.vertices) - 2 for p in me.polygons), 'tris', [round(max(q[i] for q in v) - min(q[i] for q in v), 2) for i in range(3)], flush=True); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=OUT + name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False, add_leaf_bones=False)
bush('Shrub0', 1, (0, 1), 1.9, 1.15, 44); bush('Shrub1', 2, (0, 1, 1), 1.6, 1.5, 46); bush('Shrub2', 3, (2, 2, 3), 1.45, 1.05, 40)
