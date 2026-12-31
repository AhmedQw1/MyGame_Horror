# Shipping containers: one body, four paints on one sheet. blender -b --factory-startup -P container.py -- <out> <preview png>
import bpy, bmesh, sys, os, math, numpy as np
exec(open(os.path.dirname(os.path.abspath(__file__)) + '/sculpt2.py').read())
OUT4, PNG = sys.argv[sys.argv.index('--') + 1:]; bpy.ops.wm.read_factory_settings(use_empty=True)
W, H, L = 2.44, 2.59, 6.06
# Where each side lies on a sheet of one by one: x0, y0, width, height.
REG = {'side': (.004, .004, .992, .424), 'door': (.004, .436, .4, .424), 'back': (.412, .436, .4, .424), 'top': (.004, .868, .992, .128)}

class Mesh:
    def __init__(s): s.F = []
    def quad(s, a, b, c, d): s.F.append([np.array(p, float) for p in (a, b, c, d)])
    def box(s, c, h, skip=()):
        c, h = np.array(c, float), np.array(h, float) / 2
        for ax in range(3):
            for sg in (-1, 1):
                if (ax, sg) in skip: continue
                u, v = [(1, 2), (2, 0), (0, 1)][ax]; n = np.zeros(3); n[ax] = sg; U = np.zeros(3); U[u] = 1; V = np.zeros(3); V[v] = sg; o = c + n * h; s.quad(o - U * h - V * h, o + U * h - V * h, o + U * h + V * h, o - U * h + V * h)
    def tube(s, a, b, r, n=6):
        a, b = np.array(a, float), np.array(b, float); d = (b - a) / np.linalg.norm(b - a); u = np.cross(d, (0, 0, 1) if abs(d[2]) < .9 else (0, 1, 0)); u /= np.linalg.norm(u); w = np.cross(d, u); k = [(math.cos(2 * math.pi * i / n), math.sin(2 * math.pi * i / n)) for i in range(n + 1)]
        for i in range(n): p, q = u * k[i][0] * r + w * k[i][1] * r, u * k[i + 1][0] * r + w * k[i + 1][1] * r; s.quad(a + p, a + q, b + q, b + p)

def body(fine):
    m = Mesh(); y0, y1 = .15, H - .12; pitch = .28 if fine else .5775; deep = .036
    def wave(length): n = round(length / pitch); p = length / n; pts = []; [pts.extend([(i * p, 0), (i * p + p * .3, 0), (i * p + p * .5, deep), (i * p + p * .8, deep)]) for i in range(n)]; pts.append((length, 0)); return pts
    for sg in (-1, 1):
        w = wave(L - .24)
        for (a, da), (b, db) in zip(w, w[1:]): z0, z1 = -L / 2 + .12 + a, -L / 2 + .12 + b; x0, x1 = sg * (W / 2 - .02 - da), sg * (W / 2 - .02 - db); q = [(x0, y0, z0), (x0, y1, z0), (x1, y1, z1), (x1, y0, z1)]; m.quad(*(q[::-1] if sg < 0 else q))
        for z in (-1, 1): m.box((sg * (W / 2 - .06), H / 2, z * (L / 2 - .06)), (.12, H - .02, .12))
        m.box((sg * (W / 2 - .045), .09, 0), (.09, .16, L - .2)); m.box((sg * (W / 2 - .035), H - .07, 0), (.07, .1, L - .2))
        if fine:
            for z in (-1, 1):
                for y in (.06, H - .06): m.box((sg * (W / 2 - .085), y, z * (L / 2 - .09)), (.18, .122, .19))
            for z in (-.75, .75): m.box((sg * (W / 2 - .02), .09, z), (.05, .11, .36))
    w = wave(W - .24)
    for (a, da), (b, db) in zip(w, w[1:]): x0, x1 = -W / 2 + .12 + a, -W / 2 + .12 + b; z0, z1 = -(L / 2 - .03 - da), -(L / 2 - .03 - db); m.quad((x0, y0, z0), (x0, y1, z0), (x1, y1, z1), (x1, y0, z1))
    for z in (-1, 1): m.box((0, .09, z * (L / 2 - .045)), (W - .2, .16, .09)); m.box((0, H - .07, z * (L / 2 - .045)), (W - .2, .12, .09))
    m.quad((-W / 2 + .02, H - .035, -L / 2 + .02), (-W / 2 + .02, H - .035, L / 2 - .02), (W / 2 - .02, H - .035, L / 2 - .02), (W / 2 - .02, H - .035, -L / 2 + .02)); m.quad((-W / 2 + .02, .03, -L / 2 + .02), (W / 2 - .02, .03, -L / 2 + .02), (W / 2 - .02, .03, L / 2 - .02), (-W / 2 + .02, .03, L / 2 - .02))
    zf = L / 2 - .05
    # The rubber seal between the doors. Without it there was a slit, nine centimeters wide, and behind it nothing.
    m.box((0, (y0 + y1) / 2, zf - .045), (.16, y1 - y0 + .06, .02))
    for sg in (-1, 1):
        cx = sg * (W / 4 - .03); w = W / 2 - .15; m.quad(*[(cx + a * w / 2, b, zf - .035) for a, b in ((-1, y0 + .02), (1, y0 + .02), (1, y1 + .02), (-1, y1 + .02))])
        if fine:
            for a in (-1, 1): m.box((cx + a * (w / 2 - .035), H / 2, zf - .01), (.07, y1 - y0 - .06, .05), ((2, -1),))
            for y in np.linspace(y0 + .07, y1 - .07, 5): m.box((cx, y, zf - .014), (w - .14, .075, .042), ((2, -1),))
            for r in (.27, .8):
                x = sg * (r * (W / 2) * .93 + .02); m.tube((x, .06, zf + .035), (x, H - .06, zf + .035), .019)
                for y in (.12, .62, 1.5, 2.1, H - .12): m.box((x, y, zf + .025), (.09, .07, .05), ((2, -1),))
                m.box((x - sg * .0, 1.02, zf + .055), (.05, .06, .05)); m.box((x + (-sg if r > .5 else sg) * .17, 1.02, zf + .062), (.38, .042, .016))
            for y in (.35, .95, 1.6, 2.25): m.box((sg * (W / 2 - .105), y, zf + .02), (.1, .11, .045), ((2, -1),))
        else:
            for r in (.27, .8): x = sg * (r * (W / 2) * .93 + .02); m.box((x, H / 2, zf + .02), (.045, H - .1, .04), ((2, -1), (1, 1), (1, -1)))
    return m

def build(name, fine, tile, mat):
    m = body(fine); V = np.array([p for f in m.F for p in f]); uv = []
    tx, ty = tile
    for f in m.F:
        n = np.cross(f[1] - f[0], f[2] - f[0]); ax = int(np.argmax(np.abs(n) * (1, 1, 1))); r, fx = ('side', lambda p: (.5 - p[2] / L if n[0] < 0 else p[2] / L + .5, p[1] / H)) if ax == 0 else (('door', lambda p: (.5 - p[0] / W, p[1] / H)) if n[2] > 0 else ('back', lambda p: (.5 + p[0] / W, p[1] / H))) if ax == 2 else ('top', lambda p: (p[2] / L + .5, p[0] / W + .5))
        x0, y0, w, h = REG[r]
        for p in f: a, b = fx(p); uv.append(((x0 + a * w + tx) / 2, (y0 + b * h + ty) / 2))
        uv[-4:] = uv[-4:][::-1]
    me = bpy.data.meshes.new(name); me.from_pydata(B(V).tolist(), [], [(i + 3, i + 2, i + 1, i) for i in range(0, len(V), 4)]); u = me.uv_layers.new(name='UVMap'); u.data.foreach_set('uv', np.array(uv, np.float32).ravel()); o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0004); bmesh.ops.recalc_face_normals(bm, faces=bm.faces) if False else None; bm.to_mesh(me); bm.free(); me.materials.append(mat); return o

# ---- letters, drawn once for each paint ----
FONT = bpy.data.fonts.load('C:/Windows/Fonts/impact.ttf'); PLAIN = bpy.data.fonts.load('C:/Windows/Fonts/arialbd.ttf')
def letters(w, h, lines):
    """lines: text, x, y (0 to 1), height, font, how wide at most."""
    sc = bpy.data.scenes.new('t'); bpy.context.window.scene = sc if bpy.context.window else sc; cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); cam.data.type = 'ORTHO'; cam.data.ortho_scale = 1; cam.location = (.5, h / w / 2, 5); sc.collection.objects.link(cam); sc.camera = cam; em = bpy.data.materials.new('e'); em.use_nodes = True; nt = em.node_tree; nt.nodes.clear(); e = nt.nodes.new('ShaderNodeEmission'); o = nt.nodes.new('ShaderNodeOutputMaterial'); nt.links.new(e.outputs[0], o.inputs[0])
    for text, x, y, size, font, wide in lines:
        c = bpy.data.curves.new('t', 'FONT'); c.body = text; c.font = font; c.size = 1; c.align_y = 'CENTER'; q = bpy.data.objects.new('t', c); c.materials.append(em); sc.collection.objects.link(q); bpy.context.view_layer.update(); sc.view_layers[0].update(); d = q.dimensions; k = min(size * h / w / max(d.y, .01), wide / max(d.x, .01)); q.scale = (k, k, k); q.location = (x, y * h / w, 0)
    sc.world = bpy.data.worlds.new('w'); sc.world.color = (0, 0, 0); sc.render.engine = 'CYCLES'; sc.cycles.samples = 8; sc.view_settings.view_transform = 'Standard'; sc.render.resolution_x, sc.render.resolution_y = w, h; path = OUT4 + '/_letters.png'; sc.render.filepath = path; bpy.ops.render.render(write_still=True, scene=sc.name); im = bpy.data.images.load(path, check_existing=False); a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); os.remove(path); bpy.context.window.scene = main; return a.reshape(h, w, 4)[..., 0]

main = bpy.context.scene; T = 1024; rng = np.random.default_rng(6)
def grid(w, h, f, seed, n=4): y, x = np.mgrid[0:h, 0:w].astype(np.float32); return fbm(np.stack([x / T, y / T, np.zeros_like(x)], -1), f, n, seed)
def paint(col, name, code, seed, age, ink):
    """One paint: color, smoothness and small dents."""
    c = np.ones((T, T, 3), np.float32) * srgb(col); s = np.full((T, T), .38, np.float32); hgt = np.zeros((T, T), np.float32); R, R2, deepr = srgb('5a2a14'), srgb('8a4a20'), srgb('2a130b'); px = lambda r: [int(round(v * T)) for v in (r[0], r[1], r[0] + r[2], r[1] + r[3])]
    big = grid(T, T, 3.2, seed); mid_ = grid(T, T, 14, seed + 1); fine = grid(T, T, 60, seed + 2, 3); c *= (1 + .16 * big + .08 * fine)[..., None]; c += (srgb('b9b2a4') * .5 - c) * np.clip(big * .5 + .12, 0, .4)[..., None]
    for r in ('side', 'door', 'back', 'top'):
        x0, y0, x1, y1 = px(REG[r]); h, w = y1 - y0, x1 - x0; v = np.linspace(0, 1, h)[:, None]; u = np.linspace(0, 1, w)[None]; t = c[y0:y1, x0:x1]; sm = s[y0:y1, x0:x1]; n1 = mid_[y0:y1, x0:x1]; n2 = fine[y0:y1, x0:x1]; n0 = big[y0:y1, x0:x1]
        if r == 'side' and name: k = letters(w, h, [(name, .07, .56, .3, FONT, .6), (code, .74, .82, .075, PLAIN, .22), ('22G1', .74, .72, .06, PLAIN, .2), ('HANDLE WITH CARE', .74, .2, .035, PLAIN, .2)]); k *= np.clip(1.15 - age * .5 - np.clip(n1 * 1.6 + n2 * .7 - .1 + age * .5, 0, 1), 0, 1); t += (srgb(ink) - t) * (k * .85)[..., None]
        if r == 'door' and code: k = letters(w, h, [(code, .54, .86, .05, PLAIN, .36), ('MAX. GROSS 30480 KG', .54, .72, .024, PLAIN, .34), ('TARE 2230 KG', .54, .675, .024, PLAIN, .24), ('NET 28250 KG', .54, .63, .024, PLAIN, .24)]); t += (srgb(ink) - t) * (k * .8)[..., None]
        # Rust: along the rims, in spots, and running down from both.
        rim = np.minimum(v, 1 - v) * (h / T) / .05 if r != 'top' else np.full((h, w), 1.); rust = np.clip(1.15 - rim - .3 + n1 * .9, 0, 1) * (.35 + age * .65); spots = np.clip((n0 * .7 + n1 * .8 - .62 + age * .42) * 4, 0, 1); col_ = grid(w, 1, 30, seed + 9, 3)[0] * 1.; run = np.clip(col_[None] * 1.7 - .35 + n2 * .1 + age * .2, 0, 1) * np.clip(v * 1.4 - .25 + n0 * .3, 0, 1); a = np.clip(np.maximum(rust, spots), 0, 1) + 0 * u; mixr = R + (R2 - R) * np.clip(.5 + n2 * 1.4, 0, 1)[..., None]
        t += (srgb('6a3418') - t) * (run * .55 * (.5 + age * .5))[..., None]; t += (mixr - t) * a[..., None]; t += (deepr - t) * np.clip((a - .75) * 2.4 + n2 * .5, 0, .8)[..., None]; low = np.clip(1 - v / .16, 0, 1) if r != 'top' else np.clip(n0 + .1, 0, 1); t += (srgb('2b241b') - t) * (low * (.55 + .4 * n1))[..., None].clip(0, 1); sm -= a * .28 + low * .15 + .06 * n2; hgt[y0:y1, x0:x1] += a * .0012 * n2 + .004 * np.clip(n0 - .2, 0, 1)
        # The scratches of forty years of cranes.
        for _ in range(26 if r == 'side' else 8): xa, ya, an, ln = rng.uniform(0, w), rng.uniform(0, h), rng.normal(0, .35), rng.uniform(20, 160); q = np.linspace(0, 1, int(ln)); xx, yy = (xa + np.cos(an) * ln * q).astype(int), (ya + np.sin(an) * ln * q).astype(int); ok = (xx >= 0) & (xx < w) & (yy >= 0) & (yy < h); t[yy[ok], xx[ok]] = t[yy[ok], xx[ok]] * .4 + srgb('a39a8c') * .3
    hgt += grid(T, T, 5, seed + 4, 2) * .012; gx, gy = (np.roll(hgt, -1, 1) - np.roll(hgt, 1, 1)) * T / 12., (np.roll(hgt, -1, 0) - np.roll(hgt, 1, 0)) * T / 12.; N = np.stack([-gx, -gy, np.ones_like(gx)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); return np.clip(c, 0, 1), np.clip(s, .04, .6), N * .5 + .5

kinds = [('red', '7e2a20', 'LAST PORT', 'LPLU 193110 4', 11, .45, 'c9bfa8'), ('blue', '274a63', 'TALL TALE SHIPPING', 'TTSU 460722 1', 23, .3, 'cfc7b2'), ('green', '33513c', 'OVERNIGHT', 'OVNU 196106 8', 37, .55, 'd0b25a'), ('rust', '6a5a4a', '', 'HSOU 310031 0', 51, 1.0, '9a8a72')]
sheet = {'c': np.zeros((T * 2, T * 2, 3), np.float32), 'n': np.zeros((T * 2, T * 2, 3), np.float32), 's': np.zeros((T * 2, T * 2), np.float32)}
mat = bpy.data.materials.new('Containers'); first = None
for i, (kind, col, name, code, seed, age, ink) in enumerate(kinds):
    tx, ty = i % 2, i // 2; c, s, n = paint(col, name, code, seed, age, ink); a, b = slice(ty * T, ty * T + T), slice(tx * T, tx * T + T); sheet['c'][a, b] = c; sheet['s'][a, b] = s; sheet['n'][a, b] = n
    for end, fine in (('', True), ('_far', False)): o = build('Container_' + kind + end, fine, (tx, ty), mat); first = first or o; print('tris', o.name, sum(len(p.vertices) - 2 for p in o.data.polygons))
# Shade from the shape itself, the same for all four.
def img(name, a, path, fmt): h, w = a.shape[:2]; im = bpy.data.images.new(name, w, h, alpha=a.ndim == 3 and a.shape[2] == 4); im.colorspace_settings.name = 'Non-Color'; q = np.ones((h, w, 4), np.float32); q[..., :a.shape[2]] = a; im.pixels.foreach_set(q.ravel()); im.filepath_raw = path; im.file_format = fmt; im.save(); return im
only_ = lambda o: [q.select_set(q == o) for q in bpy.context.view_layer.objects] and setattr(bpy.context.view_layer.objects, 'active', o)
bpy.ops.object.select_all(action='DESELECT'); first.select_set(True); bpy.context.view_layer.objects.active = first; [q.hide_set(q != first) or setattr(q, 'hide_render', q != first) for q in list(bpy.context.view_layer.objects)]
ao = bpy.data.images.new('ao', T * 2, T * 2); ao.colorspace_settings.name = 'Non-Color'; mat.use_nodes = True; nd = mat.node_tree.nodes.new('ShaderNodeTexImage'); nd.image = ao; mat.node_tree.nodes.active = nd; bpy.context.scene.render.engine = 'CYCLES'; bpy.context.scene.cycles.samples = 48; bpy.context.scene.world = bpy.data.worlds.new('w2'); bpy.context.scene.world.light_settings.distance = .5; bpy.ops.object.bake(type='AO', margin=6)
q = np.empty((T * 2) ** 2 * 4, np.float32); ao.pixels.foreach_get(q); one = q.reshape(T * 2, T * 2, 4)[:T, :T, 0]; one = np.where(one < .01, 1, one); A = np.tile(np.clip(one * 1.1, .15, 1), (2, 2)); lin = np.clip(sheet['c'] * (.55 + .45 * A[..., None]), 0, 1)
print('ao mean', one.mean())
bpy.context.scene.render.image_settings.quality = 92
C8 = img('c', lin, OUT4 + '/Containers_color.jpg', 'JPEG'); N8 = img('n', sheet['n'], OUT4 + '/Containers_normal.jpg', 'JPEG'); hf = lambda a: a.reshape(T, 2, T, 2).mean((1, 3)); M = np.stack([hf(A) * 0, hf(A), hf(A) * 0, hf(sheet['s'])], -1); img('m', M, OUT4 + '/Containers_mask.png', 'PNG')
[q.hide_set(False) or setattr(q, 'hide_render', False) for q in list(bpy.context.view_layer.objects)]
for o in list(bpy.context.collection.objects):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=f'{OUT4}/{o.name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
# A look at them.
p = next(q for q in mat.node_tree.nodes if q.type == 'BSDF_PRINCIPLED'); nd.image = bpy.data.images.load(OUT4 + '/Containers_color.jpg'); mat.node_tree.links.new(nd.outputs[0], p.inputs['Base Color']); p.inputs['Roughness'].default_value = .7
for i, o in enumerate(list(bpy.context.collection.objects)): o.location = ((i // 2) * 7.4, 0 if i % 2 == 0 else 6, 0 if i % 2 == 0 else 0); o.rotation_euler = (0, 0, math.radians(200 if i // 2 % 2 == 0 else 62))
sc = bpy.context.scene; l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'SUN')); l.data.energy = 3; l.rotation_euler = (math.radians(50), 0, math.radians(30)); sc.collection.objects.link(l); sc.world.color = (.25, .28, .34); cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.location = (11, -21, 6.5); cam.rotation_euler = (Vector((11, 2, 1)) - cam.location).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = 28; sc.render.resolution_x, sc.render.resolution_y = 1600, 760; sc.cycles.samples = 24; sc.cycles.use_denoising = True; sc.view_settings.view_transform = 'Standard'; sc.render.filepath = PNG; bpy.ops.render.render(write_still=True); print('MADE containers')
