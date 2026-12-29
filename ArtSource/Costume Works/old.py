# Heads that lay in the rain for sixty winters, and the delivery truck that never left the yard.
# blender -b --factory-startup -P old.py -- <Art/Props folder> <out folder>
import bpy, bmesh, math, random, sys, numpy as np
from mathutils import Vector, Matrix, noise
IN, OUT = [a.rstrip('/') + '/' for a in sys.argv[sys.argv.index('--') + 1:][:2]]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
def out(o): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=OUT + o.name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
# ---------- the picture of all heads, faded, dirty, with moss
im = bpy.data.images.load(IN + 'Mascots_color.jpg'); im.scale(2048, 1024); a = np.empty(2048 * 1024 * 4, np.float32); im.pixels.foreach_get(a); a = a.reshape(1024, 2048, 4); rng = np.random.default_rng(5)
def cloud(n, oct=5):
    t = np.zeros((1024, 2048), np.float32); amp = 1.; tot = 0
    for o in range(oct):
        g = rng.random((n // 2 + 2, n + 2)).astype(np.float32); y = np.linspace(0, n / 2, 1024, endpoint=False); x = np.linspace(0, n, 2048, endpoint=False); yi, xi = y.astype(int), x.astype(int); fy, fx = (y - yi)[:, None], (x - xi)[None]; fy, fx = fy * fy * (3 - 2 * fy), fx * fx * (3 - 2 * fx)
        t += amp * ((g[yi][:, xi] * (1 - fx) + g[yi][:, xi + 1] * fx) * (1 - fy) + (g[yi + 1][:, xi] * (1 - fx) + g[yi + 1][:, xi + 1] * fx) * fy); tot += amp; amp *= .55; n *= 2
    return t / tot
c = a[..., :3]; l = (c @ np.array([.3, .6, .1], np.float32))[..., None]; big, mid, fine = [cloud(n)[..., None] for n in (14, 30, 90)]; step = lambda x, a, b: np.clip((x - a) / (b - a), 0, 1) ** 2 * (3 - 2 * np.clip((x - a) / (b - a), 0, 1))
c = l + (c - l) * (.50 - .25 * step(big, .45, .6)); c = c * (.50 + .42 * mid) * np.array([1., .95, .86]); c = c * (1 - .62 * step(mid * .6 + fine * .4, .52, .64)); moss = step(big * .55 + fine * .45, .535, .61) * .75; c = c * (1 - moss) + (l * .45 + .10) * np.array([.52, .62, .24]) * moss; mold = step(fine, .62, .70) * .7; c = c * (1 - mold) + .06 * mold
a[..., :3] = c; a[..., 3] = 1; n = bpy.data.images.new('MascotsOld_color', 2048, 1024); n.pixels.foreach_set(a.astype(np.float32).ravel()); n.filepath_raw = OUT + 'MascotsOld_color.jpg'; n.file_format = 'JPEG'; sc.render.image_settings.quality = 88; n.save()
old = bpy.data.materials.new('MascotsOld')
for k in range(8):
    for kind, name in (('', '_old'), ('_mid', '_oldmid')):
        bpy.ops.import_scene.fbx(filepath=IN + 'Mascot_%d%s.fbx' % (k, kind)); o = bpy.context.selected_objects[0]; bpy.context.view_layer.objects.active = o; bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); me = o.data; r = random.Random(70 + k)
        co = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', co); co = co.reshape(-1, 3); mid_ = (co.min(0) + co.max(0)) / 2; size = (co.max(0) - co.min(0)).max(); p = (co - mid_) / size
        # Pressed flat from above by the ones that lay on it, bent to one side, with a few deep dents.
        flat = r.uniform(.62, .84); lean = r.uniform(-.22, .22); p[:, 2] = np.where(p[:, 2] > 0, p[:, 2] * flat, p[:, 2] * (flat + .1)); p[:, 0] = p[:, 0] * (1 + (1 - flat) * .35) + lean * p[:, 2]; p[:, 1] *= 1 + (1 - flat) * .25
        for d in range(4): v = np.array([r.uniform(-1, 1), r.uniform(-.7, .9), r.uniform(-.2, 1)]); v /= np.linalg.norm(v); h = p @ v; far = np.quantile(h, r.uniform(.72, .86)); p -= np.outer(np.maximum(0, h - far) * r.uniform(.55, 1.15), v)
        q = p + np.array([[noise.noise(Vector(x) * 5 + Vector((k * 7, 3, d * 5))) for d in range(3)] for x in p], np.float32) * .035
        me.vertices.foreach_set('co', (q * size + mid_).astype(np.float32).ravel()); me.update(); 
        try: bpy.ops.mesh.customdata_custom_splitnormals_clear()
        except Exception as e: print(e)
        for f in me.polygons: f.use_smooth = True
        for i in range(len(me.materials)): me.materials[i] = old
        o.name = 'Mascot_%d%s' % (k, name); out(o); print(o.name, len(me.polygons), 'flat %.2f' % flat); bpy.data.objects.remove(o)
# ---------- the truck. It looks to -Y here, that is forward in the game.
mats = {}; bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); order = []
def mat(n):
    if n not in mats: mats[n] = len(order); order.append(n)
    return mats[n]
def face(vs, m, uvs=None, smooth=False):
    try: f = bm.faces.new(vs)
    except ValueError: return
    f.material_index = mat(m); f.smooth = smooth; f.normal_update(); nx, ny, nz = [abs(x) for x in f.normal]
    for i, lo in enumerate(f.loops): p = lo.vert.co; lo[uv].uv = uvs[i] if uvs else (p.y, p.z) if nx >= ny and nx >= nz else (p.x, p.z) if ny >= nz else (p.x, p.y)
V = lambda *a: bm.verts.new(Vector(a))
def loft(rows, m, smooth=True, caps=True):
    rs = [[V(*p) for p in row] for row in rows]
    for a, b in zip(rs, rs[1:]):
        for i in range(len(a)): j = (i + 1) % len(a); face([a[i], b[i], b[j], a[j]], m, None, smooth)
    if caps:
        for row, flip in ((rows[0], False), (rows[-1], True)): vs = [V(*p) for p in row]; face(vs[::-1] if flip else vs, m)
def box(c, s, m, turn=None):
    x, y, z = [q / 2 for q in s]; t = turn or Matrix(); P = [Vector(c) + t @ Vector((a * x, b * y, d * z)) for a in (-1, 1) for b in (-1, 1) for d in (-1, 1)]
    for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): face([V(*P[i]) for i in q], m)
def ring(w, b, t, y, n=26, k=5.5):
    r = []
    for i in range(n): a = 2 * math.pi * (i + .5) / n - math.pi / 2; x, z = math.cos(a), math.sin(a); e = 2 / k; r.append((math.copysign(abs(x) ** e, x) * w, y, (b + t) / 2 + math.copysign(abs(z) ** e, z) * (t - b) / 2))
    return r
def lathe(c, axis, prof, m, n=22, squash=None):
    ax = Vector(axis).normalized(); x = ax.cross(Vector((.1, .2, 1))).normalized(); y = ax.cross(x); rows = []
    for h, r in prof:
        row = []
        for i in range(n):
            a = 2 * math.pi * i / n; p = Vector(c) + ax * h + (x * math.cos(a) + y * math.sin(a)) * max(r, .001)
            if squash and p.z < squash: p = p + ax * math.copysign(min(.05, (squash - p.z) * .6), h or 1); p.z = squash - (squash - p.z) * .06
            row.append(p)
        rows.append(row)
    loft(rows, m, True, False)
rnd = random.Random(3); paint, dark = 'truck paint', 'black'
# nose, cab and box
loft([ring(.60, .52, 1.02, -2.36, k=3.4), ring(.74, .46, 1.18, -2.24, k=4), ring(.79, .44, 1.27, -1.75), ring(.86, .44, 1.33, -1.42)], paint)
loft([ring(.92, .42, 1.34, -1.44), ring(.95, .42, 1.36, -1.40), ring(.97, .42, 2.10, -1.06), ring(.97, .42, 2.20, -.94), ring(.97, .42, 2.24, -.30), ring(.97, .42, 2.24, -.12)], paint)
loft([ring(1.02, .46, 2.40, -.16, k=9), ring(1.04, .44, 2.46, -.10, k=9), ring(1.04, .44, 2.46, 2.30, k=9), ring(1.02, .46, 2.43, 2.36, k=9)], paint)
# glass: two panes in front, one on each side. One is gone.
A, B = Vector((0, -1.40, 1.40)), Vector((0, -1.09, 2.06)); up = (B - A); nrm = Vector((0, -up.z, up.y)).normalized()
def pane(corners, m, n): vs = [V(*(Vector(p) + n * .012)) for p in corners]; face(vs, m); ed = [Vector(p) + n * .016 for p in corners]; [box((p + q) / 2, (.03, .03, (p - q).length + .02), dark, (q - p).to_track_quat('Z', 'Y').to_matrix().to_4x4()) for p, q in zip(ed, ed[1:] + ed[:1])]
for s in (-1, 1): q = [A + up * .06 + Vector((s * .05, 0, 0)), A + up * .06 + Vector((s * .80, 0, 0)), A + up * .93 + Vector((s * .74, 0, 0)), A + up * .93 + Vector((s * .05, 0, 0))]; pane(q if s > 0 else q[::-1], 'night glass' if s > 0 else dark, nrm)
for s in (-1, 1): q = [(s * .972, -1.02, 1.42), (s * .972, -.36, 1.42), (s * .972, -.36, 2.0), (s * .972, -.92, 2.0)]; pane(q if s > 0 else q[::-1], 'night glass', Vector((s, 0, 0)))
for s in (-1, 1):  # doors, hinges, handles, running boards, mirrors
    for y0, y1, z0, z1 in ((-1.12, -1.10, .56, 1.36), (-.27, -.25, .56, 2.06), (-1.12, -.25, .55, .57)): box((s * .972, (y0 + y1) / 2, (z0 + z1) / 2), (.012, y1 - y0, z1 - z0), dark)
    box((s * .985, -.36, 1.22), (.03, .13, .025), 'iron'); box((s * 1.0, -.62, .40), (.26, 1.1, .05), 'rust')
    if s > 0: box((s * 1.08, -1.02, 1.62), (.03, .03, .30), 'iron'); box((s * 1.15, -1.03, 1.74), (.13, .02, .2), 'iron')
    # the picture on the box in a frame of tin
    q = [(s * 1.044, .10, 1.02), (s * 1.044, 2.16, 1.02), (s * 1.044, 2.16, 2.12), (s * 1.044, .10, 2.12)]; u = [(0, 0), (1, 0), (1, 1), (0, 1)]; vs = [V(*p) for p in (q if s > 0 else q[::-1])]; face(vs, 'Truck_Side', u if s > 0 else [(1 - a, b) for a, b in u[::-1]])
    for c, d in (((s * 1.05, 1.13, 1.0), (.022, 2.12, .04)), ((s * 1.05, 1.13, 2.14), (.022, 2.12, .04)), ((s * 1.05, .08, 1.57), (.022, .04, 1.16)), ((s * 1.05, 2.18, 1.57), (.022, .04, 1.16))): box(c, d, 'rust')
    for y, h in ((-1.72, .56), (1.42, .50)):  # fenders and dead tires
        rows = []
        for i in range(9): t = i / 8 * math.pi; w = .56 + .05 * math.sin(t); rows.append([(s * (.76 + x * .0 + .30 * math.sin(b * math.pi)), y - math.cos(t) * (w - .06 * abs(b - .5)), .32 + math.sin(t) * (h + .04 - .12 * (1 - math.sin(b * math.pi)))) for x, b in ((0, 0), (0, .2), (0, .4), (0, .55), (0, .7))])
        rs = [[V(*p) for p in r_] for r_ in rows]
        for a_, b_ in zip(rs, rs[1:]):
            for i in range(4): f = [a_[i], a_[i + 1], b_[i + 1], b_[i]]; face(f if s > 0 else f[::-1], paint, None, True); 
        lathe((s * .90, y, .30), (s, 0, 0), [(-.10, .2), (-.11, .33), (-.06, .37), (.06, .37), (.11, .33), (.10, .2)], 'rubber', 24, .045); lathe((s * .95, y, .30), (s, 0, 0), [(.04, .21), (.0, .18), (.02, .08), (.05, .06), (.055, .0)], 'rust', 16)
# what holds the nose together
for i in range(7): box((0, -2.375 + .004 * i, .66 + i * .062), (.92 - i * .035, .03, .026), 'rust')
box((0, -2.50, .50), (1.75, .07, .14), 'rust', Matrix.Rotation(.10, 4, 'Y')); 
for s in (-1, 1): box((s * .4, -2.4, .5), (.06, .2, .06), 'rust'); lathe((s * .72, -2.12, .98), (0, -1, 0), [(-.2, .02), (-.08, .12), (.06, .14), (.08, .12), (.05, .10)], paint, 18); lathe((s * .72, -2.17, .98), (0, -1, 0), [(.0, .115), (.03, .08), (.045, .0)] if s > 0 else [(.0, .115), (-.02, .06), (-.03, .0)], 'glass dirty' if s > 0 else dark, 16)
# back doors, one of them does not close any more
for x in (-.005,): box((x, 2.366, 1.45), (.016, .012, 1.7), dark)
for s in (-1, 1): box((s * .92, 2.366, 1.45), (.012, .012, 1.7), dark); [box((s * .95, 2.375, z), (.10, .03, .09), 'iron') for z in (.8, 1.45, 2.1)]; lathe((s * .9, 2.37, .72), (0, 1, 0), [(0, .05), (.03, .045), (.035, 0)], 'hazard red' if s < 0 else dark, 12)
box((.10, 2.385, 1.4), (.03, .03, .5), 'iron'); box((0, 2.44, .46), (1.8, .06, .12), 'rust')
for y in (0, .75, 1.5, 2.1): box((0, y, 2.475), (1.9, .05, .03), 'rust')
bm.normal_update(); me = bpy.data.meshes.new('OldTruck'); bm.to_mesh(me); bm.free(); [me.materials.append(bpy.data.materials.new(n)) for n in order]; o = bpy.data.objects.new('OldTruck', me); sc.collection.objects.link(o); w = o.modifiers.new('w', 'WELD'); w.merge_threshold = .0004; bpy.context.view_layer.objects.active = o; o.select_set(True); bpy.ops.object.modifier_apply(modifier='w')
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.object.mode_set(mode='OBJECT'); print('truck', sum(len(p.vertices) - 2 for p in me.polygons), order); out(o)
# ---------- a look
cols = {'truck paint': (.16, .2, .17), 'black': (.01, .01, .01), 'rust': (.18, .08, .04), 'iron': (.1, .1, .1), 'rubber': (.03, .03, .03), 'night glass': (.03, .05, .09), 'Truck_Side': (.4, .36, .25), 'glass dirty': (.4, .4, .35), 'hazard red': (.4, .03, .02)}
for m in me.materials: m.use_nodes = True; next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED').inputs[0].default_value = (*cols.get(m.name.split('.')[0], (.5, 0, .5)), 1)
sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.world = bpy.data.worlds.new('w'); sc.world.use_nodes = True; next(n for n in sc.world.node_tree.nodes if n.type == 'BACKGROUND').inputs[0].default_value = (.5, .55, .65, 1); L = bpy.data.objects.new('l', bpy.data.lights.new('l', 'SUN')); L.data.energy = 3; L.rotation_euler = (.7, .3, .5); sc.collection.objects.link(L); cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; sc.view_settings.view_transform = 'Standard'
x = -4.2; tex = bpy.data.images.load(OUT + 'MascotsOld_color.jpg'); mo = bpy.data.materials.new('see'); mo.use_nodes = True; nt = mo.node_tree; t = nt.nodes.new('ShaderNodeTexImage'); t.image = tex; nt.links.new(t.outputs[0], next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED').inputs[0])
for k in range(8):
    bpy.ops.import_scene.fbx(filepath=OUT + 'Mascot_%d_oldmid.fbx' % k); h = bpy.context.selected_objects[0]; h.location = (4 + (k % 4) * 1.25, -1.5 - (k // 4) * 1.6, .6); h.scale = h.scale * .9
    for i in range(len(h.data.materials)): h.data.materials[i] = mo
cam.location = (-3.6, -8.6, 3.4); d = Vector((2.4, 0, .9)) - cam.location; cam.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = 34; sc.render.resolution_x, sc.render.resolution_y = 1600, 760; sc.render.filepath = OUT + '_look.png'; bpy.ops.render.render(write_still=True); print('done')
