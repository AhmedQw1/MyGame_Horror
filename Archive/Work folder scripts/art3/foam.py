# Soap foam on a floor: one low cushion with islands around it, and a tile of real bubbles. blender -b --factory-startup -P foam.py -- <out> <preview png>
import bpy, sys, os, math, numpy as np
exec(open(os.path.dirname(os.path.abspath(__file__)) + '/sculpt2.py').read())
OUT5, PNG = sys.argv[sys.argv.index('--') + 1:]; bpy.ops.wm.read_factory_settings(use_empty=True); rng = np.random.default_rng(5); T = 1024
# ---- the bubbles: round caps of every size, packed, and the tile fits to itself ----
H = np.zeros((T, T), np.float32); R = np.sort(np.concatenate([rng.uniform(.030, .052, 34), rng.uniform(.014, .03, 420), rng.uniform(.006, .014, 5200)]))[::-1]; P = []
for r in R:
    for _ in range(24):
        p = rng.uniform(0, 1, 2)
        if len(P) == 0: break
        Q = np.array(P); d = np.abs(Q[:, :2] - p); d = np.minimum(d, 1 - d); d = np.hypot(d[:, 0], d[:, 1])
        if np.all(d > (Q[:, 2] + r) * .82): break
    else: continue
    P.append((p[0], p[1], r)); n = int(r * T) + 2; cx, cy = p * T; ix = np.arange(int(cx) - n, int(cx) + n + 1); iy = np.arange(int(cy) - n, int(cy) + n + 1); X, Y = np.meshgrid(ix, iy); h = np.sqrt(np.maximum(r * r - ((X + .5 - cx) ** 2 + (Y + .5 - cy) ** 2) / T / T, 0)); a, b = Y % T, X % T; H[a, b] = np.maximum(H[a, b], h * .8 + r * .1 * (h > 0))
print('MADE bubbles', len(P), 'empty', float((H <= 0).mean()))
def blur(a, k):
    F = np.fft.rfft2(a); fy, fx = np.fft.fftfreq(T)[:, None], np.fft.rfftfreq(T)[None]; return np.fft.irfft2(F * np.exp(-2 * (math.pi * k) ** 2 * (fx * fx + fy * fy)), s=(T, T)).astype(np.float32)
low = blur(rng.standard_normal((T, T)).astype(np.float32), 60); low /= np.abs(low).max(); H2 = blur(H, 1.1) + low * .02; gx, gy = (np.roll(H2, -1, 1) - np.roll(H2, 1, 1)) * T / 2, (np.roll(H2, -1, 0) - np.roll(H2, 1, 0)) * T / 2
N = np.stack([-gx * .34, -gy * .34, np.ones_like(gx)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); shade = np.clip(.5 + (H2 - blur(H2, 14)) * 16, 0, 1); hue = np.clip(blur(rng.standard_normal((T, T)).astype(np.float32), 26) * 30, -1, 1)[..., None]
C = np.array([.86, .885, .885], np.float32) * (.84 + .16 * shade)[..., None] * (1 + hue * np.array([.035, 0, -.03], np.float32)); C = C * (1 - .10 * np.clip(low, 0, 1)[..., None] * np.array([.4, .8, 1.4], np.float32))
def img(name, a, path, fmt):
    h, w = a.shape[:2]; im = bpy.data.images.new(name, w, h, alpha=a.shape[2] == 4); im.colorspace_settings.name = 'Non-Color'; q = np.ones((h, w, 4), np.float32); q[..., :a.shape[2]] = a; im.pixels.foreach_set(q.ravel()); im.filepath_raw = path; im.file_format = fmt; im.save(); return im
bpy.context.scene.render.image_settings.quality = 92; c8 = img('c', np.clip(C, 0, 1), OUT5 + '/Foam_floor_color.jpg', 'JPEG'); n8 = img('n', N * .5 + .5, OUT5 + '/Foam_floor_normal.jpg', 'JPEG'); M = np.stack([H * 0, .45 + .55 * shade, H * 0, H * 0 + .62 + .2 * shade], -1).reshape(T // 2, 2, T // 2, 2, 4).mean((1, 3)); img('m', M, OUT5 + '/Foam_floor_mask.png', 'PNG')
# ---- the cushion: 7.4 by 4.4 meters, never higher than a shoe ----
step = .085; xs, zs = np.arange(-3.75, 3.76, step), np.arange(-2.25, 2.26, step); X, Z = np.meshgrid(xs, zs); F = np.zeros_like(X)
def blob(x, z, s, k=1.): global F; F = F + k * np.exp(-((X - x) ** 2 + (Z - z) ** 2) / (2 * s * s))
for _ in range(46):
    a, r = rng.uniform(0, 2 * math.pi), math.sqrt(rng.uniform(0, 1)); blob(math.cos(a) * r * 2.75, math.sin(a) * r * 1.45, rng.uniform(.26, .5), rng.uniform(.5, .9))
for x, z, s in ((3.2, 1.5, .2), (-3.25, -1.35, .22), (3.3, -.9, .16), (-2.9, 1.65, .24), (.6, 1.95, .18), (-1.1, -1.95, .2), (2.2, -1.8, .15), (-3.35, .5, .14)): blob(x, z, s, .95)
wob = fbm(np.stack([X, Z, X * 0], -1).astype(np.float32), 2.2, 3, 4); edge = F - .42 + wob * .13; h = np.where(edge > 0, .115 * (1 - np.exp(-np.maximum(edge, 0) * 2.6)) + np.maximum(edge, 0).clip(0, .4) * .10 * np.abs(fbm(np.stack([X, Z, X * 0 + 3], -1).astype(np.float32), 3.2, 3, 9) * 1.7), np.maximum(edge * .16, -.03)); h = np.where((np.abs(X) > 3.68) | (np.abs(Z) > 2.18), np.minimum(h, -.02), h)
V = np.stack([X, h, Z], -1).reshape(-1, 3); n = len(xs); q = []
for j in range(len(zs) - 1):
    for i in range(n - 1):
        a = j * n + i; k = (a, a + n, a + n + 1, a + 1)
        if h.ravel()[list(k)].max() > 0: q.append(k)
me = bpy.data.meshes.new('Foam_floor'); me.from_pydata([(-x, -z, y) for x, y, z in V], [], [(a, d, c, b) for a, b, c, d in q]); o = bpy.data.objects.new('Foam_floor', me); bpy.context.collection.objects.link(o)
import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS'); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()
if sum(f.normal.z for f in bm.faces) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
bm.to_mesh(me); bm.free(); bpy.context.view_layer.objects.active = o; o.select_set(True); m = o.modifiers.new('d', 'DECIMATE'); m.ratio = min(1, 4200 / (len(q) * 2)); bpy.ops.object.modifier_apply(modifier='d')
for p in me.polygons: p.use_smooth = True
u = me.uv_layers.new(name='UVMap')
for l in me.loops: c = me.vertices[l.vertex_index].co; u.data[l.index].uv = (-c.x / .42, -c.y / .42)
mat = bpy.data.materials.new('Foam_floor'); me.materials.append(mat); print('MADE foam tris', sum(len(p.vertices) - 2 for p in me.polygons), 'covers', round(float((h > 0).mean()), 2), 'high', round(float(h.max()), 3))
bpy.ops.export_scene.fbx(filepath=OUT5 + '/Foam_floor.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', use_tspace=False, add_leaf_bones=False, bake_anim=False)
# ---- a look at it ----
mat.use_nodes = True; nt = mat.node_tree; p = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED'); a = nt.nodes.new('ShaderNodeTexImage'); a.image = c8; nt.links.new(a.outputs[0], p.inputs['Base Color']); b = nt.nodes.new('ShaderNodeTexImage'); b.image = n8; k = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(b.outputs[0], k.inputs[1]); nt.links.new(k.outputs[0], p.inputs['Normal']); p.inputs['Roughness'].default_value = .35
sc = bpy.context.scene; fl = bpy.data.meshes.new('f'); fl.from_pydata([(-6, -6, 0), (6, -6, 0), (6, 6, 0), (-6, 6, 0)], [], [(0, 1, 2, 3)]); fo = bpy.data.objects.new('f', fl); fm = bpy.data.materials.new('f'); fm.use_nodes = True; next(x for x in fm.node_tree.nodes if x.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value = (.12, .06, .04, 1); fl.materials.append(fm); sc.collection.objects.link(fo)
l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'SPOT')); l.data.energy = 700; l.data.spot_size = 2; l.location = (0, 1.5, 3.4); sc.collection.objects.link(l); sc.world = bpy.data.worlds.new('w'); sc.world.color = (.05, .07, .12); cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); cam.location = (2.6, -4.6, 1.65); sc.collection.objects.link(cam); sc.camera = cam
import mathutils; cam.rotation_euler = (mathutils.Vector((0, 0, .1)) - cam.location).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = 22; sc.render.engine = 'CYCLES'; sc.cycles.samples = 14; sc.cycles.use_denoising = True; sc.render.resolution_x, sc.render.resolution_y = 1000, 580; sc.render.filepath = PNG; sc.render.image_settings.file_format = 'PNG'; bpy.ops.render.render(write_still=True); print('MADE picture')
