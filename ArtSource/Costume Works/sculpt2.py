# A small sculpting kit: smooth blends of simple shapes, detail baked to textures, bones and weights by part.
# Everything is written in game axes (x right, y up, z forward, meters) and turned into Blender axes here.
import bpy, bmesh, math, os, json, time
import numpy as np
import openvdb as vdb
from mathutils import Vector, Matrix

def B(p):
    p = np.asarray(p, np.float32)
    return np.stack([-p[..., 0], -p[..., 2], p[..., 1]], -1)
def G(p):
    p = np.asarray(p, np.float32)
    return np.stack([-p[..., 0], p[..., 2], -p[..., 1]], -1)

def rot(x=0, y=0, z=0):
    x, y, z = map(math.radians, (x, y, z))
    X = np.array([[1, 0, 0], [0, math.cos(x), -math.sin(x)], [0, math.sin(x), math.cos(x)]])
    Y = np.array([[math.cos(y), 0, math.sin(y)], [0, 1, 0], [-math.sin(y), 0, math.cos(y)]])
    Z = np.array([[math.cos(z), -math.sin(z), 0], [math.sin(z), math.cos(z), 0], [0, 0, 1]])
    return (Y @ X @ Z).astype(np.float32)

def srgb(h):
    return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)], np.float32)

def noise(P, f, seed=0):
    """Smooth value noise from -1 to 1."""
    q = P * f + 100.37 + seed * 17.13
    i = np.floor(q).astype(np.int64); t = (q - i).astype(np.float32); t = t * t * (3 - 2 * t)
    def h(a, b, c):
        n = (a * 374761393 + b * 668265263 + c * 2147483647 + seed * 974711) & 0xffffffff
        n = ((n ^ (n >> 13)) * 1274126177) & 0xffffffff
        return ((n ^ (n >> 16)) & 0xffff).astype(np.float32) / 32767.5 - 1
    x, y, z = i[..., 0], i[..., 1], i[..., 2]
    u, v, w = t[..., 0], t[..., 1], t[..., 2]
    L = lambda a, b, k: a + (b - a) * k
    return L(L(L(h(x, y, z), h(x + 1, y, z), u), L(h(x, y + 1, z), h(x + 1, y + 1, z), u), v),
             L(L(h(x, y, z + 1), h(x + 1, y, z + 1), u), L(h(x, y + 1, z + 1), h(x + 1, y + 1, z + 1), u), v), w)
def fbm(P, f, n=3, seed=0):
    return sum(noise(P, f * 2 ** k, seed + k) * 0.5 ** k for k in range(n)) / 1.75

class Part:
    def __init__(s, fn, color, bone, k, box, sub=False): s.fn, s.color, s.bone, s.k, s.box, s.sub = fn, color, bone, k, box, sub

class Sculpt:
    def __init__(s, name): s.name, s.parts, s.extras, s.bones, s.tufts = name, [], [], {}, []
    # ---- shapes ----
    def ell(s, c, r, color, bone, k=0.05, R=None, sub=False):
        c, r = np.array(c, np.float32), np.array(r, np.float32)
        def f(P):
            q = P - c
            if R is not None: q = q @ R
            a = np.linalg.norm(q / r, axis=-1); b = np.linalg.norm(q / (r * r), axis=-1)
            return a * (a - 1) / np.maximum(b, 1e-6)
        m = r.max(); s.parts.append(Part(f, color, bone, k, (c - m, c + m), sub)); return s
    def cap(s, a, b, ra, rb, color, bone, k=0.05, sub=False, flat=None):
        a, b = np.array(a, np.float32), np.array(b, np.float32); ab = b - a; L = max(1e-6, float(ab @ ab))
        fl = None if flat is None else np.array(flat, np.float32)
        def f(P):
            t = np.clip(((P - a) @ ab) / L, 0, 1)[..., None]
            q = P - (a + ab * t)
            if fl is not None: q = q / fl
            return np.linalg.norm(q, axis=-1) - (ra + (rb - ra) * t[..., 0])
        m = max(ra, rb) * (1 if flat is None else max(flat)); s.parts.append(Part(f, color, bone, k, (np.minimum(a, b) - m, np.maximum(a, b) + m), sub)); return s
    def path(s, pts, rs, color, bone, k=0.03):
        for i in range(len(pts) - 1): s.cap(pts[i], pts[i + 1], rs[i], rs[i + 1], color, bone if isinstance(bone, str) else bone[i], k)
        return s
    def box(s, c, h, rnd, color, bone, k=0.03, R=None, sub=False):
        c, h = np.array(c, np.float32), np.array(h, np.float32)
        def f(P):
            q = P - c
            if R is not None: q = q @ R
            q = np.abs(q) - (h - rnd)
            return np.linalg.norm(np.maximum(q, 0), axis=-1) + np.minimum(q.max(-1), 0) - rnd
        m = np.linalg.norm(h); s.parts.append(Part(f, color, bone, k, (c - m, c + m), sub)); return s
    def shape(s, fn, lo, hi, color, bone, k=0.03, sub=False):
        s.parts.append(Part(fn, color, bone, k, (np.array(lo, np.float32), np.array(hi, np.float32)), sub)); return s
    def bone(s, name, at, to, parent=None): s.bones[name] = (at, to, parent); return s
    # ---- separate hard pieces: vertices, faces, colour (one, or one per vertex), bone ----
    def mesh(s, V, F, color, bone):
        V = np.asarray(V, np.float32); c = np.asarray(color, np.float32)
        s.extras.append((V, F, np.tile(c, (len(V), 1)) if c.ndim == 1 else c, bone, None)); return s
    def ball(s, c, r, color, bone, n=12, R=None, paint=None):
        V, F = [], []
        for i in range(n + 1):
            for j in range(n * 2):
                a, b = math.pi * i / n, math.pi * j / n
                V.append((math.sin(a) * math.sin(b), math.cos(a), math.sin(a) * math.cos(b)))
        for i in range(n):
            for j in range(n * 2):
                a, b = i * n * 2 + j, i * n * 2 + (j + 1) % (n * 2)
                F.append((a, a + n * 2, b + n * 2, b))
        V = np.array(V, np.float32); col = np.tile(np.asarray(color, np.float32), (len(V), 1))
        if paint is not None: col = paint(V, col)
        Q = V * np.asarray(r, np.float32)
        if R is not None: Q = Q @ R.T
        return s.mesh(Q + np.array(c, np.float32), F, col, bone)
    def eye(s, c, r, bone, look=(0, 0, 1), iris='4a2c14', white='e2dccb', pupil=0.42, n=22):
        look = np.array(look, np.float32); look /= np.linalg.norm(look)
        iw, ii = srgb(white), srgb(iris)
        def paint(V, col):
            d = np.degrees(np.arccos(np.clip(V @ look, -1, 1))); P = 58 * pupil
            col[:] = iw; col[d < P * 1.75] = ii; col[d < P * 1.15] = 0.012
            up = V @ np.array([-0.35, 0.45, 0], np.float32) + V @ look * 0.8
            col[(d < P * 1.5) & (up > 0.93)] = 0.9
            veins = (d > P * 2.0) & (np.abs(np.sin(np.arctan2(V[:, 0], V[:, 1]) * 9)) < 0.12)
            col[veins] = col[veins] * 0.6 + srgb('9a3b34') * 0.4
            return col
        s.ball(c, r, iw, bone, max(48, n), None, paint); fine = s.extras.pop(); s.ball(c, r, iw, bone, min(n, 12)); e = s.extras.pop(); s.extras.append(e[:4] + (fine,)); return s
    def cone(s, a, b, r, color, bone, n=8, bend=(0, 0, 0), rings=5, tip=0.0, colortip=None):
        a, b, bend = (np.array(x, np.float32) for x in (a, b, bend)); d = (b - a) / np.linalg.norm(b - a)
        u = np.cross(d, [0.3, 0.2, 1] if abs(d[1]) > 0.9 else [0, 1, 0]); u /= np.linalg.norm(u); w = np.cross(d, u)
        V, F, C = [], [], []
        c0 = np.array(color, np.float32); c1 = c0 if colortip is None else np.array(colortip, np.float32)
        for i in range(rings + 1):
            t = i / rings; p = a + (b - a) * t + bend * (t * t); q = r * (1 - t) + tip * t
            for j in range(n):
                an = 2 * math.pi * j / n; V.append(p + (u * math.cos(an) + w * math.sin(an)) * q); C.append(c0 + (c1 - c0) * t)
        for i in range(rings):
            for j in range(n): k = (j + 1) % n; F.append((i * n + j, i * n + k, (i + 1) * n + k, (i + 1) * n + j))
        F.append(tuple(range(n))[::-1]); F.append(tuple(rings * n + j for j in range(n)))
        return s.mesh(V, F, np.array(C), bone)
    def slab(s, c, h, color, bone, R=None, bevel=0.2):
        """A box with cut corners."""
        h = np.array(h, np.float32); b = min(h) * bevel; V = []
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1):
                    k = np.array([sx, sy, sz], np.float32)
                    for ax in range(3): o = np.full(3, b, np.float32); o[ax] = 0; V.append(k * (h - o))
        me = bpy.data.meshes.new('t'); bm = bmesh.new()
        for v in V: bm.verts.new(v)
        bmesh.ops.convex_hull(bm, input=bm.verts); bm.verts.index_update()
        V = np.array([v.co[:] for v in bm.verts], np.float32); F = [tuple(v.index for v in f.verts) for f in bm.faces]; bm.free(); bpy.data.meshes.remove(me)
        if R is not None: V = V @ R.T
        return s.mesh(V + np.array(c, np.float32), F, color, bone)
    def lathe(s, prof, color, bone, at=(0, 0, 0), n=20, R=None, squash=(1, 1, 1), wave=None):
        V, F = [], []
        for y, r in prof:
            for j in range(n):
                a = 2 * math.pi * j / n; q = r * (1 if wave is None else wave(a, y)); V.append((math.sin(a) * q, y, math.cos(a) * q))
        for i in range(len(prof) - 1):
            for j in range(n): k = (j + 1) % n; F.append((i * n + j, i * n + k, (i + 1) * n + k, (i + 1) * n + j))
        F.append(tuple(range(n))[::-1]); F.append(tuple((len(prof) - 1) * n + j for j in range(n)))
        V = np.array(V, np.float32) * np.array(squash, np.float32)
        if R is not None: V = V @ R.T
        return s.mesh(V + np.array(at, np.float32), F, color, bone)

    # ---- evaluate ----
    def field(s, P, only=None):
        d = np.full(P.shape[:-1], 9.0, np.float32)
        for p in s.parts:
            if p.sub: continue
            e = p.fn(P).astype(np.float32); k = max(p.k, 1e-4)
            h = np.maximum(k - np.abs(d - e), 0) / k; d = np.minimum(d, e) - h * h * k * 0.25
        for p in s.parts:
            if not p.sub: continue
            e = -p.fn(P).astype(np.float32); k = max(p.k, 1e-4)
            h = np.maximum(k - np.abs(d - e), 0) / k; d = np.maximum(d, e) + h * h * k * 0.25
        return d
    def core(s, voxel, bump=None):
        lo = np.min([p.box[0] for p in s.parts if not p.sub], 0) - 0.05; hi = np.max([p.box[1] for p in s.parts if not p.sub], 0) + 0.05
        n = np.ceil((hi - lo) / voxel).astype(int); arr = np.empty(tuple(n), np.float32)
        ax = [lo[i] + np.arange(n[i], dtype=np.float32) * voxel for i in range(3)]
        for x0 in range(0, n[0], 24):
            X = np.stack(np.meshgrid(ax[0][x0:x0 + 24], ax[1], ax[2], indexing='ij'), -1); d = s.field(X)
            if bump is not None:
                near = np.abs(d) < 0.06; d[near] += bump(X[near])
            arr[x0:x0 + 24] = d
        g = vdb.FloatGrid(1.0); g.copyFromArray(np.clip(arr, -voxel * 3, voxel * 3).astype(np.float32)); V, Q = g.convertToQuads(0.0)
        return V.astype(np.float32) * voxel + lo, Q[:, ::-1]
    def colors(s, V, sharp=0.012):
        D = np.stack([p.fn(V) for p in s.parts if not p.sub], 1); w = np.exp(-np.clip((D - D.min(1, keepdims=True)) / sharp, 0, 40)); w /= w.sum(1, keepdims=True)
        return w @ np.stack([np.asarray(p.color, np.float32) for p in s.parts if not p.sub])
    def weights(s, V, soft=0.035):
        ps = [p for p in s.parts if not p.sub]; names = list(s.bones); W = np.zeros((len(V), len(names)), np.float32)
        D = np.stack([p.fn(V) for p in ps], 1); w = np.exp(-np.clip((D - D.min(1, keepdims=True)) / soft, 0, 40))
        for i, p in enumerate(ps): W[:, names.index(p.bone)] += w[:, i]
        return W / W.sum(1, keepdims=True)

def make(name, V, F, C=None):
    me = bpy.data.meshes.new(name); me.from_pydata(B(V).tolist(), [], [tuple(int(i) for i in f)[::1] for f in F]); me.update()
    if C is not None:
        a = me.color_attributes.new('C', 'FLOAT_COLOR', 'POINT'); q = np.ones((len(V), 4), np.float32); q[:, :3] = np.clip(C, 0, 1) ** 2.2; a.data.foreach_set('color', q.ravel())
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o); return o

def fix_normals(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free()

def only(o, *more):
    bpy.ops.object.select_all(action='DESELECT')
    for x in (o,) + more: x.select_set(True)
    bpy.context.view_layer.objects.active = o

def bake(kind, low, high, img, ext, node):
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 24 if kind == 'AO' else 1; sc.render.bake.margin = 8
    node.image = img; only(high); low.select_set(True); bpy.context.view_layer.objects.active = low
    bpy.ops.object.bake(type=kind, use_selected_to_active=True, cage_extrusion=ext, max_ray_distance=ext * 2.5, margin=8)

def finish(s, out, tris=5000, voxel=0.008, bump=None, paint=None, size=1024, tuft=None, detail='cloth', soft=0.035, ext=0.03, dirt=0.25, sharp=0.012, preview=True, fur=None):
    t0 = time.time()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    pieces_h, pieces_l = [], []
    if s.parts:
        V, Q = s.core(voxel, bump); C = s.colors(V, sharp)
        high = make('high', V, Q, C); fix_normals(high)
        for p in high.data.polygons: p.use_smooth = True
        if paint is not None:
            N = np.empty(len(V) * 3, np.float32); high.data.vertex_normals.foreach_get('vector', N); N = G(N.reshape(-1, 3))
            C = paint(V, N, C); q = np.ones((len(V), 4), np.float32); q[:, :3] = np.clip(C, 0, 1) ** 2.2; high.data.color_attributes['C'].data.foreach_set('color', q.ravel())
        if fur is not None:
            N = np.empty(len(V) * 3, np.float32); high.data.vertex_normals.foreach_get("vector", N); N = G(N.reshape(-1, 3)); q = np.ones((len(V), 4), np.float32); q[:, :3] = np.clip(fur(V, N), 0, 1)[:, None]; high.data.color_attributes.new("F", "FLOAT_COLOR", "POINT").data.foreach_set("color", q.ravel())
        low = high.copy(); low.data = high.data.copy(); bpy.context.collection.objects.link(low); low.name = 'low'; only(low)
        n = len(Q) * 2; ex = sum(sum(len(f) - 2 for f in e[1]) for e in s.extras)
        m = low.modifiers.new('d', 'DECIMATE'); m.ratio = max(600, tris - ex) / n; bpy.ops.object.modifier_apply(modifier='d')
        LV = np.empty(len(low.data.vertices) * 3, np.float32); low.data.vertices.foreach_get('co', LV); LV = G(LV.reshape(-1, 3))
        if s.bones:
            W = s.weights(LV, soft)
            for i, b in enumerate(s.bones):
                g = low.vertex_groups.new(name=b)
                for v in np.nonzero(W[:, i] > 0.02)[0]: g.add([int(v)], float(W[v, i]), 'REPLACE')
        pieces_h.append(high); pieces_l.append(low)
    for V, F, C, b, fine in s.extras:
        V0, F0, C0 = V, F, C
        for lst in (pieces_h, pieces_l):
            if fine is not None: V, F, C = (fine if lst is pieces_h else (V0, F0, C0))[:3] if lst is pieces_h else (V0, F0, C0)
            o = make('x', V, F, C); fix_normals(o)
            for p in o.data.polygons: p.use_smooth = True
            if s.bones: o.vertex_groups.new(name=b).add(list(range(len(V))), 1, 'REPLACE')
            lst.append(o)
    def join(lst, nm):
        only(*lst); bpy.context.view_layer.objects.active = lst[0]
        if len(lst) > 1: bpy.ops.object.join()
        o = bpy.context.view_layer.objects.active; o.name = o.data.name = nm; return o
    high, low = join(pieces_h, 'high'), join(pieces_l, s.name)
    only(low); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(55)) if hasattr(bpy.ops.object, 'shade_smooth_by_angle') else None
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(62), island_margin=0.004); bpy.ops.object.mode_set(mode='OBJECT')
    # materials for baking
    mh = bpy.data.materials.new('h'); mh.use_nodes = True; nt = mh.node_tree; nt.nodes.clear()
    at = nt.nodes.new('ShaderNodeAttribute'); at.attribute_name = 'C'; em = nt.nodes.new('ShaderNodeEmission'); om = nt.nodes.new('ShaderNodeOutputMaterial')
    nt.links.new(at.outputs['Color'], em.inputs['Color']); nt.links.new(em.outputs[0], om.inputs[0]); high.data.materials.clear(); high.data.materials.append(mh)
    ml = bpy.data.materials.new(s.name); ml.use_nodes = True; nl = ml.node_tree; node = nl.nodes.new('ShaderNodeTexImage'); nl.nodes.active = node; low.data.materials.clear(); low.data.materials.append(ml)
    ic = bpy.data.images.new('c', size, size, alpha=True); inn = bpy.data.images.new('n', size, size); inn.colorspace_settings.name = 'Non-Color'; ia = bpy.data.images.new('a', size, size); ia.colorspace_settings.name = 'Non-Color'
    bpy.context.scene.world = bpy.data.worlds.new('w')
    bake('EMIT', low, high, ic, ext, node); bake('NORMAL', low, high, inn, ext, node); bake('AO', low, high, ia, ext, node)
    if fur is not None:
        at.attribute_name = "F"; ifr = bpy.data.images.new("f", size, size); ifr.colorspace_settings.name = "Non-Color"; bake("EMIT", low, high, ifr, ext, node)
    def px(i): a = np.empty(size * size * 4, np.float32); i.pixels.foreach_get(a); return a.reshape(size, size, 4)
    c, a = px(ic), px(ia); ao = np.clip(a[..., :1] * 1.15, 0, 1)
    c[..., :3] *= (1 - dirt) + dirt * ao ** 1.6 if dirt < 1 else ao; c[..., 3] = 1
    os.makedirs(out, exist_ok=True)
    def save(arr, path, fmt):
        im = bpy.data.images.new('s', arr.shape[1], arr.shape[0], alpha=fmt == 'PNG'); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(arr.astype(np.float32).ravel()); im.filepath_raw = path; im.file_format = fmt; im.save()
    save(c, f'{out}/{s.name}_color.jpg', 'JPEG'); save(px(inn), f'{out}/{s.name}_normal.jpg', 'JPEG')
    if fur is not None: save(px(ifr), f"{out}/{s.name}_fur.jpg", "JPEG")
    # tufts of fur are thin spikes that borrow the colour under their root
    if tuft:
        add_tufts(s, low, **tuft)
    for p in (low,):
        fix = p.data; fix.update()
    if s.bones:
        ad = bpy.data.armatures.new('Rig'); rig = bpy.data.objects.new(s.name + '_Rig', ad); bpy.context.collection.objects.link(rig); only(rig); bpy.ops.object.mode_set(mode='EDIT')
        for b, (p, q, par) in s.bones.items():
            e = ad.edit_bones.new(b); e.head = Vector(B(p).tolist()); e.tail = Vector(B(q).tolist()); e.parent = ad.edit_bones[par] if par else None
        bpy.ops.object.mode_set(mode='OBJECT'); low.parent = rig; m = low.modifiers.new('Armature', 'ARMATURE'); m.object = rig
        only(rig, low)
    else: only(low)
    # one small rough look for previews
    img = bpy.data.images.load(f'{out}/{s.name}_color.jpg'); nim = bpy.data.images.load(f'{out}/{s.name}_normal.jpg'); nim.colorspace_settings.name = 'Non-Color'; nl.nodes.clear()
    t = nl.nodes.new('ShaderNodeTexImage'); t.image = img; tn = nl.nodes.new('ShaderNodeTexImage'); tn.image = nim; nm = nl.nodes.new('ShaderNodeNormalMap'); p = nl.nodes.new('ShaderNodeBsdfPrincipled'); o = nl.nodes.new('ShaderNodeOutputMaterial'); p.inputs['Roughness'].default_value = 0.85
    nl.links.new(t.outputs[0], p.inputs['Base Color']); nl.links.new(tn.outputs[0], nm.inputs['Color']); nl.links.new(nm.outputs[0], p.inputs['Normal']); nl.links.new(p.outputs[0], o.inputs[0])
    bpy.data.objects.remove(high)
    bpy.ops.export_scene.fbx(filepath=f'{out}/{s.name}.fbx', use_selection=True, object_types={'MESH', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', add_leaf_bones=False, use_armature_deform_only=False, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False, bake_space_transform=not s.bones)
    n = sum(len(p.vertices) - 2 for p in low.data.polygons)
    print('MADE', s.name, 'tris', n, 'in', round(time.time() - t0), 's')
    if preview: render(low, f'{out}/../preview_{s.name}.png')
    return low

def add_tufts(s, low, count=800, length=0.07, width=0.016, where=None, droop=0.6, seed=1, minz=None):
    rng = np.random.default_rng(seed); me = low.data; me.calc_loop_triangles()
    uv = me.uv_layers.active.data; T = [t for t in me.loop_triangles]; A = np.array([t.area for t in T])
    pts = np.array([np.mean([G(np.array(me.vertices[v].co)) for v in t.vertices], 0) for t in T])
    keep = np.ones(len(T)) if where is None else where(pts).astype(float); A = A * keep; pick = rng.choice(len(T), count, p=A / A.sum())
    VG = {g.index: g.name for g in low.vertex_groups}; V, F, U, W = [], [], [], []
    for i in pick:
        t = T[i]; r = np.sqrt(rng.random()); q = rng.random(); w = np.array([1 - r, r * (1 - q), r * q])
        P = sum(np.array(me.vertices[v].co) * k for v, k in zip(t.vertices, w)); N = np.array(t.normal); u = sum(np.array(uv[l].uv) * k for l, k in zip(t.loops, w))
        side = np.cross(N, rng.normal(size=3)); side /= np.linalg.norm(side); L = length * (0.6 + 0.8 * rng.random()); wd = width * (0.7 + 0.6 * rng.random())
        d = N * (1 - droop * 0.5) + np.array([0, 0, -droop]) + rng.normal(size=3) * 0.18; d /= np.linalg.norm(d); c = np.cross(side, d); b = len(V)
        V += [P + side * wd - N * 0.006, P - side * wd * 0.6 + c * wd * 0.8 - N * 0.006, P - side * wd * 0.6 - c * wd * 0.8 - N * 0.006, P + d * L + np.array([0, 0, -droop * L * 0.35])]
        F += [(b, b + 1, b + 3), (b + 1, b + 2, b + 3), (b + 2, b, b + 3)]; U += [u, u, u, u + 0.004]; W.append(me.vertices[t.vertices[0]].groups)
    ms = bpy.data.meshes.new('t'); ms.from_pydata([v.tolist() for v in V], [], F); ul = ms.uv_layers.new(name=me.uv_layers.active.name)
    for l in ms.loops: ul.data[l.index].uv = U[l.vertex_index]
    o = bpy.data.objects.new('t', ms); bpy.context.collection.objects.link(o); ms.materials.append(low.data.materials[0])
    for g in low.vertex_groups: o.vertex_groups.new(name=g.name)
    for i, gs in enumerate(W):
        for g in gs: o.vertex_groups[VG[g.group]].add([i * 4, i * 4 + 1, i * 4 + 2, i * 4 + 3], g.weight, 'REPLACE')
    for p in ms.polygons: p.use_smooth = True
    only(low, o); bpy.ops.object.join()

def render(o, path, res=(1200, 700)):
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.use_denoising = True; sc.render.resolution_x, sc.render.resolution_y = res
    vs = np.array([v.co[:] for v in o.data.vertices]); lo, hi = vs.min(0), vs.max(0); c = (lo + hi) / 2; h = max(hi[2] - lo[2], (hi[0] - lo[0]) * 0.9, (hi[1] - lo[1]) * 0.9)
    objs = [o]
    for i, a in enumerate((35, 165)):
        q = o.copy(); q.data = o.data.copy(); q.modifiers.clear(); q.parent = None; bpy.context.collection.objects.link(q); q.matrix_world = Matrix.Translation(((i + 1) * h * 0.95, 0, 0)) @ Matrix.Rotation(math.radians(a), 4, 'Z'); objs.append(q)
    if o.parent: o.parent.hide_render = True
    def light(p, e, s, col):
        l = bpy.data.lights.new('l', 'AREA'); l.energy = e; l.size = s; l.color = col; k = bpy.data.objects.new('l', l); k.location = p; k.rotation_euler = (Vector((h, 0, c[2])) - Vector(p)).to_track_quat('-Z', 'Y').to_euler(); bpy.context.collection.objects.link(k)
    light((-2 * h, -3 * h, 3 * h), 260 * h * h, h, (1, .8, .6)); light((4 * h, -2 * h, 1.5 * h), 90 * h * h, h * 2, (.6, .75, 1)); light((h, 3 * h, 3 * h), 200 * h * h, h, (.8, .85, 1))
    w = sc.world; w.use_nodes = True
    for n in w.node_tree.nodes:
        if n.type == 'BACKGROUND': n.inputs[0].default_value = (.05, .05, .06, 1)
    cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); bpy.context.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = h * 3.1 if h * 3.1 * res[1] / res[0] > h * 1.08 else h * 1.1 * res[0] / res[1]
    cam.location = (h * 0.95, -6 * h, c[2] + 0.5 * h); cam.rotation_euler = (Vector((h * 0.95, 0, c[2])) - cam.location).to_track_quat('-Z', 'Y').to_euler()
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
