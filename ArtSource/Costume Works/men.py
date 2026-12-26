# Turns the two women's display figures of the factory into men: men.py -- <folder with the old FBX files> <folder for the new ones>
# The surface, the picture and the poses stay. Only the shape changes, along a few measured heights.
import bpy, sys, os, math
import numpy as np
from mathutils import Vector, Matrix
A = os.path.dirname(os.path.abspath(__file__)); IN, OUT = sys.argv[sys.argv.index('--') + 1:][:2]
def smooth(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def curve(z, *k): k = np.array(k); return np.interp(z, k[:, 0], k[:, 1])
def soft(z, *k): return sum(curve(z + d, *k) for d in (-.03, -.015, 0, .015, .03)) / 5
def load(name):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{IN}/{name}.fbx'); o = next(x for x in bpy.data.objects if x.type == 'MESH'); bpy.context.view_layer.objects.active = o; o.select_set(True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); bpy.ops.mesh.customdata_custom_splitnormals_clear()
    for p in o.data.polygons: p.use_smooth = True
    return o, np.array([v.co[:] for v in o.data.vertices])
def put(o, P): o.data.vertices.foreach_set('co', P.astype(np.float32).ravel()); o.data.update()
def relax(o, P, w, turns):
    E = np.array([e.vertices[:] for e in o.data.edges]); n = np.bincount(E.ravel(), minlength=len(P))[:, None]
    for _ in range(turns):
        s = np.zeros_like(P); np.add.at(s, E[:, 0], P[E[:, 1]]); np.add.at(s, E[:, 1], P[E[:, 0]]); P = P + (s / np.maximum(n, 1) - P) * (w[:, None] * .5)
    return P
def export(o, name):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=f'{OUT}/{name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
def chest(x, y, z, front, half, zs, yc, groove):
    """The front of a man's chest: nearly flat, two shallow plates, a line in the middle."""
    u = np.clip(np.abs(x) / half, 0, .995); f = yc - (yc - front) * (1 - u ** 2.8) ** (1 / 2.8) + groove * np.exp(-(x / .02) ** 2) * smooth(zs[0] + .1, zs[0] + .2, z) * (1 - smooth(zs[1] - .05, zs[1], z))
    w = smooth(zs[0], zs[0] + .06, z) * (1 - smooth(zs[1] - .03, zs[1] + .02, z)) * (1 - smooth(yc - .035, yc + .01, y)); return y + (f + .1 * (y - f) - y) * w, w

# ---------- the display figure ----------
o, V = load('Mannequin_stand'); o.name = 'Base'; L = eval(open(A + '/mannequin_joints.txt').read()); XC, WIDE = -.007, .068
B = {}
for n, (h, t, p) in L.items():
    for s, q in ((('.l', 1), ('.r', -1)) if n[0] == '*' else (('', 1),)): B[n.strip('*') + s] = (np.array(h) * (q, 1, 1), np.array(t) * (q, 1, 1), (p.strip('*') + s) if p and p[0] == '*' else p)
RAD = dict(pelvis=.13, spine=.11, chest=.13, head=.085, upper=.04, lower=.034, hand=.04, thigh=.07, shin=.045, foot=.045); N = list(B); D = np.empty((len(V), len(N)))
for i, n in enumerate(N):
    h, t, _ = B[n]; d = t - h; u = np.clip(((V - h) @ d) / (d @ d), 0, 1); D[:, i] = np.linalg.norm(V - (h + u[:, None] * d), axis=1) / RAD[n.split('.')[0]]
    if n[-2:] in ('.l', '.r'): D[:, i] += 9 * ((V[:, 0] * (1 if n.endswith('.l') else -1)) < -.004)
W = np.exp(-(D - D.min(1, keepdims=True)) * 9); W[W < .04] = 0; W /= W.sum(1, keepdims=True)
x, y, z = V.T; R = np.zeros_like(V)
sx = soft(z, (0, 1.0), (.85, .97), (.95, .95), (1.04, 1.06), (1.12, 1.22), (1.2, 1.42), (1.28, 1.48), (1.36, 1.46), (1.44, 1.42), (1.49, 1.34), (1.55, 1.34), (1.62, 1.1)); sy = soft(z, (0, 1), (.95, 1), (1.12, 1.1), (1.25, 1.22), (1.4, 1.2), (1.49, 1.12), (1.55, 1.25), (1.62, 1.04))
bx = XC + (x - XC) * sx; mid = .012; by = mid + (y - mid) * sy; by = np.where((by > mid) & (z > .8) & (z < 1.12), mid + (by - mid) * (1 - .3 * smooth(.8, .92, z) * (1 - smooth(1.0, 1.12, z))), by)
half = soft(z, (.95, .15), (1.05, .152), (1.2, .172), (1.3, .195), (1.38, .212), (1.46, .22)); front = soft(z, (.98, -.088), (1.08, -.1), (1.18, -.108), (1.28, -.112), (1.36, -.114), (1.42, -.108), (1.47, -.088), (1.52, -.05))
cy, cw = chest(bx - XC, by, z, front, half, (1.0, 1.47), .0, .006)
for i, n in enumerate(N):
    k, q = n.split('.')[0], -1 if n.endswith('.r') else 1; h, t, _ = B[n]
    if k in ('pelvis', 'spine', 'chest'): T = np.stack([bx, cy, z], 1)
    elif k == 'head': f = smooth(1.52, 1.6, z); T = np.stack([XC + (x - XC) * (1.28 + (1.1 - 1.28) * f + .05 * np.exp(-((z - 1.63) / .035) ** 2)), mid + (y - mid) * (1.22 + (1.05 - 1.22) * f), 1.5 + (z - 1.5) * 1.03], 1)
    else:
        d = (t - h) / np.linalg.norm(t - h); a = V - h; along = (a @ d)[:, None] * d; g = dict(upper=1.42, lower=1.34, hand=1.18, thigh=1.1, shin=1.2, foot=1.16)[k]; T = h + along + (a - along) * g; T[:, 0] += q * (WIDE if k in ('upper', 'lower', 'hand') else .008)
        if k == 'foot':
            # Off the tiptoes, onto the whole sole.
            g = math.radians(29); T = np.stack([h[0] + (x - h[0]) * 1.16, y - h[1], z - h[2]], 1); T = np.stack([T[:, 0] + q * .008, h[1] + T[:, 1] * math.cos(g) + T[:, 2] * math.sin(g), h[2] - T[:, 1] * math.sin(g) + T[:, 2] * math.cos(g)], 1)
    R += W[:, i:i + 1] * T
R = relax(o, R, cw * .9, 14); R = relax(o, R, np.clip(1 - np.abs(W.max(1) - .55) / .45, 0, 1) * .35 * ((z > 1.34) & (z < 1.52)), 4)
for n, q in (('foot.l', 1), ('foot.r', -1)):
    # The underside of each foot becomes level, the top follows.
    m = (W[:, N.index(n)] > .55) & (R[:, 1] < .1); bins = np.linspace(R[m, 1].min(), R[m, 1].max(), 12); low = np.array([R[m & (np.abs(R[:, 1] - b) < .014), 2].min() for b in bins]); ground = np.percentile(low, 30); near = (np.sign(R[:, 0] - XC) == q) & (R[:, 1] < .11) & (R[:, 2] < .22); lift = np.interp(R[:, 1], bins, low) - ground; R[:, 2] -= near * lift * np.clip((.2 - R[:, 2]) / .12, 0, 1)
sole = np.percentile(R[(W[:, N.index('foot.l')] + W[:, N.index('foot.r')] > .9) & (y < .1)][:, 2], 2); print('sole', sole, 'lowest', R[:, 2].min()); R[:, 2] = np.maximum(R[:, 2], sole) - sole; put(o, R)
ad = bpy.data.armatures.new('R'); rig = bpy.data.objects.new('R', ad); bpy.context.collection.objects.link(rig); bpy.context.view_layer.objects.active = rig; bpy.ops.object.mode_set(mode='EDIT')
for n, (h, t, p) in B.items():
    e = ad.edit_bones.new(n); s = np.array((((-1 if n.endswith('.r') else 1) * (WIDE if n.split('.')[0] in ('upper', 'lower', 'hand') else .008) if '.' in n else 0), 0, 0)); e.head, e.tail = Vector(h + s), Vector(t + s)
for n, (h, t, p) in B.items():
    if p: ad.edit_bones[n].parent = ad.edit_bones[p]
bpy.ops.object.mode_set(mode='OBJECT'); o.vertex_groups.clear()
for i, n in enumerate(N):
    g = o.vertex_groups.new(name=n)
    for k in np.nonzero(W[:, i])[0]: g.add([int(k)], float(W[k, i]), 'REPLACE')
o.modifiers.new('Armature', 'ARMATURE').object = rig; src = open(A + '/more.py').read(); a = src.index("    Z = {'stand'"); Z = eval(src[a + 8:src.index('    objs = []', a)]); done = []
for name, turn in Z.items():
    for p in rig.pose.bones: p.matrix_basis = Matrix()
    bpy.context.view_layer.update()
    for b, (roll, pitch, yaw) in turn.items():
        p = rig.pose.bones[b]; h = p.head.copy(); p.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(yaw), 4, 'Z') @ Matrix.Rotation(math.radians(pitch), 4, 'X') @ Matrix.Rotation(math.radians(roll), 4, 'Y') @ Matrix.Translation(-h) @ p.matrix; bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); q = bpy.data.objects.new('Mannequin_' + name, me); bpy.context.collection.objects.link(q); me.transform(Matrix.Translation((0, 0, -min(v.co.z for v in me.vertices)))); export(q, q.name); done.append(name)
print('DONE figure', done)

# ---------- the tailor's bust on its stand ----------
o, V = load('dressform'); lo, hi = V.min(0), V.max(0); c = np.array([(lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, lo[2]]); x, y, z = (V - c).T; f = smooth(.72, .8, z)
# How wide and deep it is now, height by height, and how wide and deep a man's is.
def reach(v, pick): return np.array([v[(np.abs(z - h) < .02) & pick].max() if ((np.abs(z - h) < .02) & pick).any() else np.nan for h in H])
H = np.arange(.79, 1.44, .01); every = np.ones(len(z), bool); fill = lambda a: np.interp(H, H[~np.isnan(a)], a[~np.isnan(a)]); w0, f0, b0 = fill(reach(np.abs(x), every)), fill(reach(-y, every)), fill(reach(y, every))
w1 = soft(H, (.8, .15), (.92, .153), (1.04, .148), (1.12, .148), (1.2, .16), (1.28, .18), (1.35, .197), (1.4, .2), (1.46, .19)); f1 = soft(H, (.8, .118), (.95, .114), (1.1, .108), (1.2, .112), (1.3, .118), (1.38, .108), (1.44, .085)); b1 = soft(H, (.8, .112), (.95, .108), (1.1, .096), (1.2, .1), (1.3, .112), (1.4, .11), (1.46, .1))
s = lambda a, b, top: np.where(z > 1.43, top, np.interp(z, H, a / b)); e = smooth(1.38, 1.46, z); sx = 1 + (s(w1, w0, 1) * (1 - e) + 1.14 * e - 1) * f; sf = 1 + (s(f1, f0, 1) * (1 - e) + 1.08 * e - 1) * f; sb = 1 + (s(b1, b0, 1) * (1 - e) + 1.08 * e - 1) * f
bx, by = x * sx, np.where(y < 0, y * sf, y * sb); cy, cw = chest(bx, by, z, -np.interp(z, H, f1), np.interp(z, H, w1) * 1.02, (1.1, 1.43), .0, .003)
R = relax(o, np.stack([bx, cy, z], 1), np.maximum(cw * .8, .6 * f * (z < 1.4) * (np.abs(x) > .05)), 6) + c; put(o, R); export(o, 'dressform'); print('DONE bust', np.ptp(R, axis=0).round(3))
