# Fir trees: a photographed twig becomes a branch picture, branch pictures become three trees with two simpler versions each, plus a flat one for far away.
import bpy, bmesh, math, random, numpy as np
from mathutils import Vector, Matrix, Quaternion
R = "work/road/"; OUT = R + 'out/'
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; rnd = random.Random(4)
sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.use_denoising = False; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'; sc.cycles.transparent_max_bounces = 40; sc.world = bpy.data.worlds.new('w')
def px(im): a = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(im.size[1], im.size[0], 4)
def save(a, path, jpg=False):
    im = bpy.data.images.new('x', a.shape[1], a.shape[0], alpha=not jpg); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(a.astype(np.float32).ravel()); im.filepath_raw = path; im.file_format = 'JPEG' if jpg else 'PNG'; im.save(); bpy.data.images.remove(im)
def matte(name, tex, alpha=None, tint=(1, 1, 1)):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new; t = N('ShaderNodeTexImage'); t.image = tex; e = N('ShaderNodeEmission'); mx = N('ShaderNodeMix'); mx.data_type = 'RGBA'; mx.blend_type = 'MULTIPLY'; mx.inputs[0].default_value = 1; mx.inputs[7].default_value = (*tint, 1); L(t.outputs[0], mx.inputs[6]); L(mx.outputs[2], e.inputs[0]); tr = N('ShaderNodeBsdfTransparent'); ms = N('ShaderNodeMixShader'); L(tr.outputs[0], ms.inputs[1]); L(e.outputs[0], ms.inputs[2]); o = N('ShaderNodeOutputMaterial'); L(ms.outputs[0], o.inputs[0])
    if alpha == 'own': L(t.outputs[1], ms.inputs[0])
    elif alpha: a = N('ShaderNodeTexImage'); a.image = alpha; a.image.colorspace_settings.name = 'Non-Color'; L(a.outputs[0], ms.inputs[0])
    else: ms.inputs[0].default_value = 1
    return m
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'
diff, alp = bpy.data.images.load(R + 'tree/twig_diff.png'), bpy.data.images.load(R + 'tree/twig_alpha.png'); bark = bpy.data.images.load(R + 'tree/bark_diff.png')
# twig pieces in the picture: left, right, bottom, top, and where the stem starts
twigs = [(.305, .65, .215, .605, .48), (.63, .965, .16, .56, .785), (.655, .94, .625, .965, .81), (.185, .435, .68, .965, .305)]
shades = [matte('tw%d' % i, diff, alp, (k, k * 1.0, k * .95)) for i, k in enumerate((.62, .85, 1.1))]; stem = matte('stem', bark, None, (.8, .7, .6))
def mesh(name, build, mats):
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); build(bm, uv); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); [me.materials.append(m) for m in mats]; o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); return o
def branch(dead):
    def b(bm, uv):
        def rod(a, c, r0, r1):
            d = (c - a).normalized(); s = d.cross(Vector((0, 0, 1))).normalized(); q = [bm.verts.new(p) for p in (a - s * r0, a + s * r0, c + s * r1, c - s * r1)]; f = bm.faces.new(q); f.material_index = 3
            for l, u in zip(f.loops, ((.4, 0), (.5, 0), (.5, .4), (.4, .4))): l[uv].uv = u
        def twig(at, ang, size, z):
            l, r, d, t, c = rnd.choice(twigs); h = size; w = size * (r - l) / (t - d); m = Matrix.Translation((at.x, at.y, z)) @ Matrix.Rotation(ang, 4, 'Z') @ Matrix.Rotation(rnd.uniform(-.45, .45), 4, 'Y') @ Matrix.Rotation(rnd.uniform(-.25, .25), 4, 'X'); x0 = -w * (c - l) / (r - l); q = [bm.verts.new(m @ Vector(p)) for p in ((x0, 0, 0), (x0 + w, 0, 0), (x0 + w, h, 0), (x0, h, 0))]; f = bm.faces.new(q); f.material_index = 0 if z < 0 else rnd.choice((1, 1, 2))
            for k, u in zip(f.loops, ((l, d), (r, d), (r, t), (l, t))): k[uv].uv = u
        P = lambda t: Vector((math.sin(t * 2.3) * .03, t * 2.0, 0))
        for i in range(12): rod(P(i / 12), P((i + 1) / 12), .02 * (1 - i / 13), .02 * (1 - (i + 1) / 13))
        n = 15
        for i in range(n):
            t = .07 + .9 * i / n
            for s in (-1, 1):
                if dead and rnd.random() < .55: continue
                L_ = .5 * (1 - t) ** .75 * rnd.uniform(.75, 1.15) + .07; a = s * rnd.uniform(.72, .95); base = P(t); d = Vector((-math.sin(a), math.cos(a), 0)); rod(base, base + d * L_, .007, .003); k = max(2, int(L_ / .075))
                for j in range(k):
                    if dead and rnd.random() < .6: continue
                    q = base + d * L_ * (j + .35) / k; side = 1 if j % 2 else -1; size = rnd.uniform(.17, .25) * (1 - .3 * j / k); twig(q, a + side * rnd.uniform(.35, .8), size, rnd.uniform(-.05, .05))
                if not dead or rnd.random() < .5: twig(base + d * L_ * .86, a, .24, .03)
        if not dead: twig(P(.95), 0, .26, .05); twig(P(.85), .4, .24, .04); twig(P(.85), -.4, .24, .04)
    return b
W, H = 1.12, 2.2; tiles = []
for k, dead in enumerate((False, False, False, True)):
    o = mesh('b%d' % k, branch(dead), shades + [stem]); cam.location = (0, H / 2 - .02, 5); cam.rotation_euler = (0, 0, 0); cam.data.ortho_scale = H; sc.render.resolution_x, sc.render.resolution_y = 512, 1024; sc.render.filepath = R + 'out/_b%d.png' % k; bpy.ops.render.render(write_still=True); bpy.data.objects.remove(o); tiles.append(px(bpy.data.images.load(R + 'out/_b%d.png' % k)))
atlas = np.concatenate(tiles, 1); print('atlas', atlas.shape)
def bleed(a, avg=None):
    c = a.copy(); w = a[..., 3:4]; solid = (w > .3).astype(np.float32); acc = c[..., :3] * solid; ws = solid.copy(); out = np.where(solid > 0, c[..., :3], 0); have = solid.copy(); step = 1
    for _ in range(9):
        s = sum(np.roll(out * have, d, ax) for d in (-step, step) for ax in (0, 1)); n = sum(np.roll(have, d, ax) for d in (-step, step) for ax in (0, 1)); fill = (have == 0) & (n > 0); out = np.where(fill, s / np.maximum(n, 1e-5), out); have = np.maximum(have, (n > 0).astype(np.float32)); step = min(step * 2, 64)
    c[..., :3] = np.where(have > 0, out, (.03, .04, .02)); return c
atlas = bleed(atlas); save(atlas, OUT + 'Fir_color.png')
fm = bpy.data.materials.new('Fir'); bm_ = bpy.data.materials.new('FirBark')
def tree(seed, height, spread, start, density, dead=0.):
    r = random.Random(seed); br = []; z = start; lean = Vector((r.uniform(-.02, .02), r.uniform(-.02, .02), 0))
    while z < height - .35:
        t = (z - start) / (height - start); n = max(3, int(round((5.4 - 1.4 * t) * density))); ph = r.uniform(0, 6.3)
        for i in range(n):
            L_ = spread * ((1 - t) ** .8 * .95 + .1) * r.uniform(.72, 1.12) * (min(1, .55 + t * 5)); isdead = r.random() < dead or (t < .07 and r.random() < .6); br.append((z + r.uniform(-.18, .18), ph + i * 2 * math.pi / n + r.uniform(-.25, .25), L_, r.uniform(-.42, -.16) + t * .75, 3 if isdead else r.randrange(3), r.uniform(-.25, .25)))
        z += .62 * (1 - .45 * t) / density ** .5
    return dict(h=height, br=br, lean=lean, r=height * .0078 + .02)
def grow(name, T, lod):
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); nr = {}; h = T['h']; at = lambda z: Vector((T['lean'].x * z + math.sin(z * .35) * .05, T['lean'].y * z + math.cos(z * .3) * .05, z)); sides = (9, 5)[lod]; zs = ((-.4, 0, .25, 1.2, 3, h * .35, h * .55, h * .75, h * .98), (-.4, .2, h * .4, h * .98))[lod]; rings = []
    for i, z in enumerate(zs):
        rr = T['r'] * ((1 - max(0, z) / h) ** .85 + .02) * (1.45 if z < .1 else 1.15 if z < .3 else 1); ring = [bm.verts.new(at(z) + Vector((math.cos(2 * math.pi * k / sides) * rr, math.sin(2 * math.pi * k / sides) * rr, 0))) for k in range(sides)]; rings.append(ring)
        for k, v in enumerate(ring): nr[v] = Vector((math.cos(2 * math.pi * k / sides), math.sin(2 * math.pi * k / sides), .1)).normalized()
    for i in range(len(rings) - 1):
        for k in range(sides):
            f = bm.faces.new((rings[i][k], rings[i][(k + 1) % sides], rings[i + 1][(k + 1) % sides], rings[i + 1][k])); f.material_index = 1
            for l, u in zip(f.loops, ((k / sides, zs[i] / 2.2), ((k + 1) / sides, zs[i] / 2.2), ((k + 1) / sides, zs[i + 1] / 2.2), (k / sides, zs[i + 1] / 2.2))): l[uv].uv = u
    br = T['br'] if lod == 0 else [b for i, b in enumerate(T['br']) if i % 2 == 0]; seg = 2 if lod == 0 else 1
    for (z, a, L_, up, tile, roll) in br:
        w = L_ * .62 * (1 if lod == 0 else 1.4); L2 = L_ * (1 if lod == 0 else 1.06); d = Vector((math.cos(a), math.sin(a), 0)); s = Vector((-math.sin(a), math.cos(a), 0)); base = at(z); rows = []
        for i in range(seg + 1):
            t = i / seg; p = base + d * L2 * t * .97 + Vector((0, 0, L2 * (up * t - (.32 if seg > 1 else .2) * t * t + .16 * t ** 4))); k = w * (1 if seg == 1 else (.85, 1, .9)[i]); fold = -k * .32; row = [bm.verts.new(p - s * k + Vector((0, 0, fold + roll * k))), bm.verts.new(p), bm.verts.new(p + s * k + Vector((0, 0, fold - roll * k)))]; rows.append(row)
            for q, v in enumerate(row): o = (v.co - Vector((base.x, base.y, z - L_ * .5))); nr[v] = (o.normalized() * .8 + Vector((0, 0, .45))).normalized()
        u0 = tile * .25; 
        for i in range(seg):
            for q in range(2):
                f = bm.faces.new((rows[i][q], rows[i][q + 1], rows[i + 1][q + 1], rows[i + 1][q])); f.material_index = 0; kx = lambda c, i_: u0 + .25 * (.5 + (c - 1) * .5 * (1 if seg == 1 else (.85, 1, .9)[i_]) * .99)
                for l, u in zip(f.loops, ((kx(q, i), i / seg), (kx(q + 1, i), i / seg), (kx(q + 1, i + 1), (i + 1) / seg), (kx(q, i + 1), (i + 1) / seg))): l[uv].uv = (u[0], .004 + u[1] * .985)
    bm.verts.index_update(); ns = [nr[v] for v in bm.verts]; me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(fm); me.materials.append(bm_)
    for p in me.polygons: p.use_smooth = True
    me.normals_split_custom_set_from_vertices(ns); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); print(name, sum(len(p.vertices) - 2 for p in me.polygons)); return o
kinds = [tree(3, 17.5, 3.0, 1.9, 1.45), tree(9, 14.5, 2.7, 1.1, 1.5), tree(21, 19.5, 2.7, 4.2, 1.15, .22), tree(33, 6.2, 1.7, .3, 1.5)]
objs = [[grow('Fir%d_%d' % (i, l), T, l) for l in (0, 1)] for i, T in enumerate(kinds)]
# ---- the flat ones: each tree photographed from two sides into one picture
fi = bpy.data.images.load(OUT + 'Fir_color.png'); sm = matte('show', fi, 'own'); sb = matte('showbark', bark, None, (.9, .85, .8)); strip = []; CW, CH = 256, 1024; dim = []
def dress(o, a, b): o.data.materials[0] = a; o.data.materials[1] = b
for i, T in enumerate(kinds):
    o = objs[i][0]; dress(o, sm, sb)
    for q in objs: 
        for z in q: z.hide_render = z != o
    size = T['h'] + .3; wide = size / 4 if T['h'] > 10 else size / 2; wide = max(wide, max(abs(v.co.x) for v in o.data.vertices) * 2.05); dim.append((wide, size))
    cam.data.ortho_scale = max(size, wide); cam.location = (0, -30, size / 2 - .1); cam.rotation_euler = (math.pi / 2, 0, 0); sc.render.resolution_x = CW * 2; sc.render.resolution_y = CH; cam.data.sensor_fit = 'VERTICAL'; cam.data.ortho_scale = size; sc.render.pixel_aspect_x = 1; sc.render.resolution_x = int(round(CH * wide / size)); sc.render.filepath = R + 'out/_f%d.png' % i; bpy.ops.render.render(write_still=True); a = px(bpy.data.images.load(sc.render.filepath)); idx = (np.arange(512) * a.shape[1] // 512); strip.append(a[:, idx]); dress(o, fm, bm_)
far = bleed(np.concatenate(strip, 1)); save(far, OUT + 'FirFar_color.png'); ff = bpy.data.materials.new('FirFar'); flats = []
for i, (wide, size) in enumerate(dim):
    bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); ns = []
    for a in (0, math.pi / 2):
        d = Vector((math.cos(a), math.sin(a), 0)); q = [bm.verts.new(d * x * wide / 2 + Vector((0, 0, z - .1 - size * 0))) for x, z in ((-1, 0), (1, 0), (1, size), (-1, size))]; ns += [(d * x * .7 + Vector((0, 0, .7))).normalized() for x in (-1, 1, 1, -1)]; f = bm.faces.new(q)
        for l, u in zip(f.loops, ((0, 0), (1, 0), (1, 1), (0, 1))): l[uv].uv = ((i + u[0]) / 4, u[1])
    me = bpy.data.meshes.new('Fir%d_2' % i); bm.to_mesh(me); bm.free(); me.materials.append(ff); [setattr(p, 'use_smooth', True) for p in me.polygons]; me.normals_split_custom_set_from_vertices(ns); o = bpy.data.objects.new('Fir%d_2' % i, me); sc.collection.objects.link(o); flats.append(o)
for i in range(4):
    for o in objs[i] + [flats[i]]:
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=OUT + o.name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
for f, t in (('bark_diff', 'FirBark_color'), ('bark_nor_gl', 'FirBark_normal')): im = bpy.data.images.load(R + 'tree/%s.png' % f, check_existing=False); im.scale(1024, 1024); save(px(im), OUT + t + '.jpg', True)
# ---- a look
dress_all = [dress(o, sm, sb) for q in objs for o in q]; sf = matte('showfar', bpy.data.images.load(OUT + 'FirFar_color.png'), 'own'); x = 0
for q, fl in zip(objs, flats):
    fl.data.materials[0] = sf
    for o in q + [fl]: o.hide_render = False; o.location.x = x; x += 6.2
cam.location = (x / 2 - 3, -60, 9.5); cam.data.sensor_fit = 'HORIZONTAL'; cam.data.ortho_scale = x + 1; sc.render.resolution_x, sc.render.resolution_y = 1800, 520; sc.render.film_transparent = False; sc.world.use_nodes = True; next(n for n in sc.world.node_tree.nodes if n.type == 'BACKGROUND').inputs[0].default_value = (.35, .4, .5, 1); sc.render.filepath = R + 'out/_look.png'; bpy.ops.render.render(write_still=True); print('DONE')
