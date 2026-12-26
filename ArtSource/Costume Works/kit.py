# Cloth over foam: what sculpt2.py can do, plus seams with real thread, cut-out mouths with teeth in them,
# glass eyes, and photographed fabric baked into the pictures. Units: a head is one meter wide, eyes look along +z.
import sys, os
A3 = os.path.dirname(os.path.abspath(__file__)); exec(open(A3 + '/sculpt2.py').read())

def unit(v): v = np.asarray(v, np.float32); return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-9)

class Soft(Sculpt):
    """Solid parts, then what is cut out of them, then what sits inside the cuts (teeth, tongue)."""
    def __init__(s, name): super().__init__(name); s.late = []; s.seams = []; s.fine = []; s.cloth = {}
    def after(s, make):
        n = len(s.parts); make(s); s.late += s.parts[n:]; del s.parts[n:]; return s
    @staticmethod
    def _add(d, parts, P):
        for p in parts:
            e = p.fn(P).astype(np.float32); k = max(p.k, 1e-4); h = np.maximum(k - np.abs(d - e), 0) / k; d = np.minimum(d, e) - h * h * k * 0.25
        return d
    def solid(s, P): return s._add(np.full(P.shape[:-1], 9.0, np.float32), [p for p in s.parts if not p.sub], P)
    def field(s, P, only=None):
        d = s.solid(P)
        for p in s.parts:
            if not p.sub: continue
            e = -p.fn(P).astype(np.float32); k = max(p.k, 1e-4); h = np.maximum(k - np.abs(d - e), 0) / k; d = np.maximum(d, e) + h * h * k * 0.25
        return s._add(d, s.late, P)
    def all(s): return [p for p in s.parts if not p.sub] + s.late
    def core(s, voxel, bump=None):
        keep = s.parts; box = s.all(); lo = np.min([p.box[0] for p in box], 0) - 0.05; hi = np.max([p.box[1] for p in box], 0) + 0.05; n = np.ceil((hi - lo) / voxel).astype(int); arr = np.empty(tuple(n), np.float32); ax = [lo[i] + np.arange(n[i], dtype=np.float32) * voxel for i in range(3)]
        for x0 in range(0, n[0], 24):
            X = np.stack(np.meshgrid(ax[0][x0:x0 + 24], ax[1], ax[2], indexing='ij'), -1); arr[x0:x0 + 24] = s.field(X)
        g = vdb.FloatGrid(1.0); g.copyFromArray(np.clip(arr, -voxel * 3, voxel * 3).astype(np.float32)); V, Q = g.convertToQuads(0.0); return V.astype(np.float32) * voxel + lo, Q[:, ::-1]
    def colors(s, V, sharp=0.006):
        ps = s.all(); D = np.stack([p.fn(V) for p in ps], 1); w = np.exp(-np.clip((D - D.min(1, keepdims=True)) / sharp, 0, 40)); w /= w.sum(1, keepdims=True); return w @ np.stack([np.asarray(p.color, np.float32) for p in ps]), w @ np.array([s.cloth.get(p.bone, 1.0) for p in ps], np.float32)
    # ---- the skin ----
    def cast(s, o, d, far=1.3, solid=False):
        """Where a ray from outside meets the skin."""
        o = np.asarray(o, np.float32); d = unit(d); o, d = np.broadcast_arrays(o, d); t = np.zeros(o.shape[:-1], np.float32); f = s.solid if solid else s.field
        for _ in range(70): t = t + np.clip(f(o + d * (far - t)[..., None]), -.02, .15) * .8
        return o + d * (far - t)[..., None]
    def normal(s, P, e=.006):
        P = np.asarray(P, np.float32); return unit(np.stack([s.solid(P + k) - s.solid(P - k) for k in np.eye(3, dtype=np.float32) * e], -1))
    def seam(s, pts, thread='c9bfa8', gap=.034, wide=.017, r=.0042, slant=.25, stitch=True):
        """A seam through points on the skin, with stitches across it."""
        P = np.asarray(pts, np.float32); L = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]); n = max(2, int(L[-1] / .005)); u = np.linspace(0, L[-1], n); P = np.stack([np.interp(u, L, P[:, i]) for i in range(3)], 1).astype(np.float32); s.seams.append(P)
        if not stitch: return s
        rng = np.random.default_rng(len(s.seams)); k = max(1, int(gap / .005)); at = np.arange(k, n - 2, k); N = s.normal(P[at]); T = unit(P[at + 1] - P[at - 1]); X = np.cross(N, T)
        for i in range(len(at)):
            w = wide * rng.uniform(.8, 1.25); a = P[at[i]] - X[i] * w - T[i] * w * slant; b = P[at[i]] + X[i] * w + T[i] * w * slant; s.thread(a + N[i] * .001, b + N[i] * .001, N[i], r, srgb(thread) * rng.uniform(.75, 1.1))
        return s
    def thread(s, a, b, up, r, color):
        """One stitch: a short bow of thread. Only in the pictures, never in the model."""
        V, F = [], []; m = 7; n = 6; d = unit(b - a); side = np.cross(d, up)
        for i in range(m):
            t = i / (m - 1); c = a + (b - a) * t + up * (math.sin(math.pi * t) * r * 1.6 - r * .4); q = r * (.55 if i in (0, m - 1) else 1)
            for j in range(n): an = 2 * math.pi * j / n; V.append(c + (side * math.cos(an) + up * math.sin(an)) * q)
        for i in range(m - 1):
            for j in range(n): F.append((i * n + j, i * n + (j + 1) % n, (i + 1) * n + (j + 1) % n, (i + 1) * n + j))
        F += [tuple(range(n))[::-1], tuple((m - 1) * n + j for j in range(n))]; s.fine.append((np.array(V, np.float32), F, np.tile(np.asarray(color, np.float32), (len(V), 1)), .25, .05)); return s
    def eye2(s, c, r, look=(0, 0, 1), iris='4a2c14', white='d8d0bb', pupil=.42, slit=False, veins=True, low=7, dead=False):
        """A glass eye. The model gets a coarse ball, the pictures get a fine one."""
        look = unit(look); iw, ii = srgb(white), srgb(iris); up = unit(np.cross(look, np.cross((0, 1, 0), look))); right = np.cross(up, look)
        def ball(n, paint):
            V, F = [], []
            for i in range(n + 1):
                for j in range(n * 2): a, b = math.pi * i / n * .62, math.pi * j / n; V.append(look * math.cos(a) + (right * math.sin(b) + up * math.cos(b)) * math.sin(a))
            for i in range(n):
                for j in range(n * 2): a, b = i * n * 2 + j, i * n * 2 + (j + 1) % (n * 2); F.append((a, a + n * 2, b + n * 2, b))
            V = np.array(V, np.float32); C = np.tile(iw, (len(V), 1)).astype(np.float32)
            if paint:
                d = np.degrees(np.arccos(np.clip(V @ look, -1, 1))); P = 58 * pupil; x, y = V @ right, V @ up; an = np.arctan2(x, y); C *= (1 - .25 * np.clip((d - 40) / 40, 0, 1))[:, None]
                if veins: v = (d > P * 1.9) & (np.abs(np.sin(an * 7 + np.sin(d * .25) * .8)) < .09); C[v] = C[v] * .55 + srgb('8e2f2a') * .45
                m = d < P * 1.8; C[m] = ii * (.55 + .6 * np.abs(np.sin(an[m] * 23)))[:, None] * (1.25 - .5 * (d[m] / (P * 1.8)))[:, None]; C[(d < P * 1.9) & (d > P * 1.7)] = ii * .25
                C[(np.abs(x) < .1) & (np.abs(y) < .46) & m if slit else d < P] = .012
                if not dead: g = (x + .16) ** 2 + (y - .2) ** 2 < .0062; C[g] = .95
            return V * r + np.asarray(c, np.float32), F, C
        V, F, C = ball(low, False); s.extras.append((V, F, C, 'eye', ball(56, True))); return s

def tri_slab(c, w, h, d, R=None):
    c, H = np.array(c, np.float32), np.array((w, h, d), np.float32)

def grin(S, y0, bend, half, high, depth=.075, x0=0., tilt=0., col=(.022, .008, .01), zmin=.05, k=.012):
    """Cuts a wide mouth that follows the face. Returns the mouth as seen from the front."""
    def flat(P): x = P[..., 0] - x0; y = P[..., 1]; c = y0 + bend * x * x + tilt * x; h = high * np.sqrt(np.clip(1 - (x / half) ** 2, 0, 1)); return np.maximum(np.abs(y - c) - h, np.abs(x) - half)
    def cut(P): return np.maximum(np.maximum(flat(P), -S.solid(P) - depth), zmin - P[..., 2])
    S.shape(cut, (-half, y0 - high, 0), (half, y0 + bend * half * half + high, .8), col, 'mouth', k, True); S.mouth = flat; S.mouthcol = np.array(col, np.float32); S.lips = (y0, bend, half, high, x0, tilt); return S
def teeth(S, n, up=True, low=True, long=.8, wide=1., col='cfc3a2', deep=.03, sharp=False, skip=(), seed=1, first=.93):
    """A row of teeth along the lips of the last mouth."""
    y0, bend, half, high, x0, tilt = S.lips; rng = np.random.default_rng(seed); w = half * 2 * first / n
    def one(q):
        for i in range(n):
            x = (i - (n - 1) / 2) * w; c = y0 + bend * x * x + tilt * x; h = high * math.sqrt(max(0, 1 - (x / half) ** 2))
            if h < .012 or i in skip: continue
            for on, sgn in ((up, 1), (low, -1)):
                if not on: continue
                # Each row stands just behind its own lip, or the upper one would vanish in the dark.
                front = lambda dx: float(S.cast(np.array([[x + x0 + dx, c + sgn * h * .8, 0]], np.float32), np.array([[0, 0, 1]], np.float32), solid=True)[0, 2]); z = front(0) + (.006 if up and low and sgn > 0 else -.004); yaw = -math.degrees(math.atan2(front(.02) - front(0), .02))
                L = h * long * rng.uniform(.75, 1.12) * (1 if low and up else 1.35); co = srgb(col) * rng.uniform(.72, 1.05); r = w * .47 * wide * rng.uniform(.85, 1.05)
                if sharp: q.cap((x + x0, c + sgn * (h + .008), z - deep), (x + x0 + rng.uniform(-.004, .004), c + sgn * (h - L * 1.25), z - deep + .008), r, .004, co, 'tooth', .004)
                else: q.box((x + x0, c + sgn * (h + .012 - L * .5), z - deep), (r, L * .5 + .012, .016), .011, co, 'tooth', .004, rot(0, yaw, rng.uniform(-5, 5)))
    S.cloth['tooth'] = 0.; return S.after(one)

def near(V, lines):
    """How far every point is from the nearest seam."""
    if not lines: return np.full(len(V), 9., np.float32)
    L = np.concatenate(lines); best = np.empty(len(V), np.float32)
    for i in range(0, len(V), 3000): q = V[i:i + 3000, None] - L[None]; best[i:i + 3000] = np.sqrt(np.einsum('ijk,ijk->ij', q, q).min(1))
    return best

def fabric(path):
    """A photographed cloth as a picture with a mean brightness of one."""
    im = bpy.data.images.load(path, check_existing=True); a = np.empty(len(im.pixels), np.float32); im.pixels.foreach_get(a); a = a.reshape(-1, 4)[::17, :3]; lin = np.where(a < .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4); return im, float((lin @ (.2126, .7152, .0722)).mean())

def bake2(S, out, cloth, tris=4400, mid=1900, far=700, voxel=.0075, size=1024, paint=None, lump=.012, shine=.08, repeat=.42, rough=.8, dirt=.55, ext=.03, seed=1, groove=.009):
    """The model with its pictures: color, normal and mask, plus a coarse twin for far away."""
    t0 = time.time(); bpy.ops.wm.read_factory_settings(use_empty=True); im, mean = fabric(cloth); V, Q = S.core(voxel); C, W = S.colors(V); high = make('high', V, Q, C); fix_normals(high)
    N = np.empty(len(V) * 3, np.float32); high.data.vertex_normals.foreach_get('vector', N); N = G(N.reshape(-1, 3)); inside = np.zeros(len(V), bool)
    if hasattr(S, 'mouth'): inside = (S.mouth(V) < .004) & (S.solid(V) < -.012) & (V[:, 2] > 0) & (W > .5); C[inside] = S.mouthcol; W[inside] = 0
    sm = np.full(len(V), shine, np.float32); sm[W < .5] = .3; sm[inside] = .35
    d = near(V, S.seams); soft = W * ~inside; push = soft * (fbm(V, 3.2, 3, seed) * lump + noise(V, 11, seed + 3) * lump * .3 - groove * np.exp(-(d / .0065) ** 2) + groove * .8 * np.exp(-((d - .03) / .017) ** 2)); V2 = V + N * push[:, None]
    C = C * (1 + soft * (fbm(V, 6, 3, seed + 5) * .2))[:, None]; C *= (1 - soft * .55 * np.exp(-(d / .007) ** 2))[:, None]
    if paint is not None: C, W, sm = paint(V, N, C, W, sm)
    co = np.empty(len(V) * 3, np.float32); co[:] = B(V2).ravel(); high.data.vertices.foreach_set('co', co); high.data.update()
    def attr(o, name, a): q = np.ones((len(a), 4), np.float32); q[:, :3] = a if a.ndim == 2 else a[:, None]; at = o.data.color_attributes.get(name) or o.data.color_attributes.new(name, 'FLOAT_COLOR', 'POINT'); at.data.foreach_set('color', q.ravel())
    attr(high, 'C', np.clip(C, 0, 1) ** 2.2); attr(high, 'W', W); attr(high, 'S', sm)
    for p in high.data.polygons: p.use_smooth = True
    low = high.copy(); low.data = high.data.copy(); bpy.context.collection.objects.link(low); low.name = 'low'; only(low); ex = sum(sum(len(f) - 2 for f in e[1]) for e in S.extras); m = low.modifiers.new('d', 'DECIMATE'); m.ratio = max(400, tris - ex) / (len(Q) * 2); bpy.ops.object.modifier_apply(modifier='d'); H, L = [high], [low]
    def piece(V, F, C, w, s): o = make('x', V, F, C); fix_normals(o); attr(o, 'W', np.full(len(V), w, np.float32)); attr(o, 'S', np.full(len(V), s, np.float32)); [setattr(p, 'use_smooth', True) for p in o.data.polygons]; return o
    for V1, F1, C1, b, fine in S.extras: glass = b == 'eye'; f = fine or (V1, F1, C1); H.append(piece(f[0], f[1], f[2], 0 if glass else S.cloth.get(b, 1.), .72 if glass else .2)); L.append(piece(V1, F1, C1, 0, 0))
    for V1, F1, C1, w, s in S.fine: H.append(piece(V1, F1, C1, w, s))
    def join(lst, nm): only(*lst); bpy.context.view_layer.objects.active = lst[0]; (bpy.ops.object.join() if len(lst) > 1 else None); o = bpy.context.view_layer.objects.active; o.name = o.data.name = nm; return o
    high, low = join(H, 'high'), join(L, S.name); only(low); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(70)); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=.006); bpy.ops.object.mode_set(mode='OBJECT')
    mh = bpy.data.materials.new('h'); mh.use_nodes = True; nt = mh.node_tree; nt.nodes.clear(); new, link = nt.nodes.new, nt.links.new
    def at(n): a = new('ShaderNodeAttribute'); a.attribute_name = n; return a
    aC, aW, aS = at('C'), at('W'), at('S'); tc = new('ShaderNodeTexCoord'); mp = new('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (1 / repeat,) * 3; ti = new('ShaderNodeTexImage'); ti.image = im; ti.projection = 'BOX'; ti.projection_blend = .3; link(tc.outputs['Object'], mp.inputs[0]); link(mp.outputs[0], ti.inputs[0])
    bw = new('ShaderNodeRGBToBW'); link(ti.outputs[0], bw.inputs[0]); mu = new('ShaderNodeMath'); mu.operation = 'MULTIPLY'; mu.inputs[1].default_value = 1 / mean; link(bw.outputs[0], mu.inputs[0]); mx = new('ShaderNodeMix'); mx.data_type = 'FLOAT'; mx.inputs[2].default_value = 1; link(aW.outputs['Fac'], mx.inputs[0]); link(mu.outputs[0], mx.inputs[3])
    vm = new('ShaderNodeVectorMath'); vm.operation = 'SCALE'; link(aC.outputs['Color'], vm.inputs[0]); link(mx.outputs[0], vm.inputs['Scale']); em = new('ShaderNodeEmission'); link(vm.outputs[0], em.inputs[0]); es = new('ShaderNodeEmission'); link(aS.outputs['Color'], es.inputs[0]); bu = new('ShaderNodeBump'); bu.inputs['Distance'].default_value = .012; link(bw.outputs[0], bu.inputs['Height']); st = new('ShaderNodeMath'); st.operation = 'MULTIPLY'; st.inputs[1].default_value = rough; link(aW.outputs['Fac'], st.inputs[0]); link(st.outputs[0], bu.inputs['Strength'])
    bs = new('ShaderNodeBsdfDiffuse'); link(bu.outputs[0], bs.inputs['Normal']); om = new('ShaderNodeOutputMaterial'); high.data.materials.clear(); high.data.materials.append(mh)
    ml = bpy.data.materials.new(S.name); ml.use_nodes = True; nl = ml.node_tree; node = nl.nodes.new('ShaderNodeTexImage'); nl.nodes.active = node; low.data.materials.clear(); low.data.materials.append(ml); img = {}
    for k in 'cnas': img[k] = bpy.data.images.new(k, size, size, alpha=True, float_buffer=k == 'n'); img[k].colorspace_settings.name = 'sRGB' if k == 'c' else 'Non-Color'
    bpy.context.scene.world = bpy.data.worlds.new('w'); link(em.outputs[0], om.inputs[0]); bake('EMIT', low, high, img['c'], ext, node); link(es.outputs[0], om.inputs[0]); bake('EMIT', low, high, img['s'], ext, node); link(bs.outputs[0], om.inputs[0]); bake('NORMAL', low, high, img['n'], ext, node); bake('AO', low, high, img['a'], ext, node)
    def px(i): a = np.empty(size * size * 4, np.float32); i.pixels.foreach_get(a); return a.reshape(size, size, 4)
    c, n, a, s = px(img['c']), px(img['n']), np.clip(px(img['a'])[..., :1] * 1.12, 0, 1), px(img['s'])[..., :1]; c[..., :3] *= (1 - dirt) + dirt * a ** 1.4; np.savez_compressed(f'{out}/{S.name}.npz', c=(np.clip(c[..., :3], 0, 1) * 255).astype(np.uint8), n=(np.clip(n[..., :3], 0, 1) * 255).astype(np.uint8), a=(a * 255).astype(np.uint8), s=(np.clip(s, 0, 1) * 255).astype(np.uint8))
    bpy.data.objects.remove(high); cnt = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons); sizes = [cnt(low)]
    for end, many in (('_mid', mid), ('_far', far)):
        only(low); bpy.ops.object.duplicate(); tw = bpy.context.view_layer.objects.active; tw.name = tw.data.name = S.name + end; m = tw.modifiers.new('d', 'DECIMATE'); m.ratio = min(1, many / cnt(tw)); m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d'); only(tw); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(180)); sizes.append(cnt(tw))
    bpy.ops.wm.save_as_mainfile(filepath=f'{out}/{S.name}.blend'); print('MADE', S.name, 'tris', sizes, 'in', round(time.time() - t0), 's', 'high', len(V))
