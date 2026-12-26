# Two coats on hangers. The origin is the middle of the rail they hang on, the shoulders lie along x, the front looks to +z. Game axes: x right, y up, z forward.
import bpy, bmesh, math, sys, random
from mathutils import Vector, noise
OUT = sys.argv[sys.argv.index('--') + 1]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
colors = {'skin': (.10, .13, .19), 'cloth black': (.02, .02, .025), 'wood': (.2, .11, .06), 'iron': (.09, .09, .1), 'bone': (.42, .36, .26)}; mats = {}
for k, c in colors.items():
    m = bpy.data.materials.new(k); m.use_nodes = True; b = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); b.inputs['Base Color'].default_value = (*c, 1); b.inputs['Roughness'].default_value = .85; mats[k] = m
def smooth(t): t = max(0, min(1, t)); return t * t * (3 - 2 * t)
def curve(keys, x):
    for (a, va), (b, vb) in zip(keys, keys[1:]):
        if x <= b: return va + (vb - va) * smooth((x - a) / (b - a))
    return keys[-1][1]
class Mesh:
    def __init__(s, name): s.name = name; s.bm = bmesh.new(); s.uv = s.bm.loops.layers.uv.new('UVMap'); s.looks = []
    def slot(s, k):
        if k not in s.looks: s.looks.append(k)
        return s.looks.index(k)
    # rows of points with a uv each; close = the rows are rings
    def net(s, rows, look, close=False, both=False, flip=False):
        vs = [[s.bm.verts.new((-p[0], -p[2], p[1])) for p, _ in r] for r in rows]; n = len(rows[0]); new = []
        for i in range(len(rows) - 1):
            for j in range(n if close else n - 1):
                k = (j + 1) % n; q = [(i, j), (i, k), (i + 1, k), (i + 1, j)]
                if flip: q.reverse()
                f = s.bm.faces.new([vs[a][b] for a, b in q]); f.material_index = s.slot(look); f.smooth = True; new.append(f)
                for l, (a, b) in zip(f.loops, q):
                    u = rows[a][b][1]; step = rows[a][n - 1][1][0] + (rows[a][n - 1][1][0] - rows[a][n - 2][1][0]) if close and b == 0 and k == 0 else u[0]; l[s.uv].uv = (step, u[1])
        return vs, new
    def fan(s, ring, look, at, flip=False):
        c = s.bm.verts.new((-at[0], -at[2], at[1])); n = len(ring)
        for j in range(n):
            q = [c, ring[j], ring[(j + 1) % n]]
            if flip: q.reverse()
            f = s.bm.faces.new(q); f.material_index = s.slot(look); f.smooth = False
            for l in f.loops: l[s.uv].uv = (l.vert.co.x, l.vert.co.z)
    def tube(s, pts, radius, look, sides=7):
        rows = []; up = Vector((0, 0, 1))
        for i, p in enumerate(pts):
            d = (Vector(pts[min(i + 1, len(pts) - 1)]) - Vector(pts[max(i - 1, 0)])).normalized(); a = d.cross(up).normalized(); b = d.cross(a); rows.append([(Vector(p) + (a * math.cos(t) + b * math.sin(t)) * radius, (t * radius, i * .02)) for t in [j * math.tau / sides for j in range(sides)]])
        s.net(rows, look, True)
    def disc(s, at, r, thick, look, sides=7):
        rows = [[(Vector(at) + Vector((math.cos(t) * q * r, math.sin(t) * q * r, z)), (0, 0)) for t in [j * math.tau / sides for j in range(sides)]] for q, z in ((1, 0), (1, thick * .6), (.75, thick))]; v, _ = s.net(rows, look, True, flip=False); s.fan(v[2], look, (at[0], at[1], at[2] + thick))
    def save(s):
        bm = s.bm; bm.normal_update(); me = bpy.data.meshes.new(s.name); bm.to_mesh(me); bm.free()
        for k in s.looks: me.materials.append(mats[k])
        o = bpy.data.objects.new(s.name, me); sc.collection.objects.link(o); print('MADE', s.name, sum(len(p.vertices) - 2 for p in me.polygons), 'tris', [round(d, 3) for d in o.dimensions]); return o
def coat(name, kind, seed):
    m = Mesh(name); r = random.Random(seed); L = 1.0; T = -.12; M = 32; long = kind == 0
    wide = [(0, .066), (.03, .115), (.055, .175), (.085, .208), (.14, .214), (.42, .200 if long else .186), (.55, .208), (1, .262 if long else .285)]; deep = [(0, .050), (.03, .056), (.085, .062), (.2, .080), (.42, .078 if long else .070), (.6, .088), (1, .112 if long else .128)]
    rowsy = [0, .03, .055, .085, .13, .21, .32, .43, .56, .72, .88, 1.0]
    def skin(t, a, out=0.0):
        # a = 0 is the right side, a quarter turn further is the front
        w, d = curve(wide, t), curve(deep, t); c, q = math.cos(a), math.sin(a); x = w * math.copysign(abs(c) ** .78, c); z = d * math.copysign(abs(q) ** .86, q); grow = smooth((t - .16) / .84); belt = 0 if long else math.exp(-((t - .43) / .045) ** 2)
        fold = (math.sin(a * 7 + seed + 1.6 * noise.noise((a * .8, t * 1.3, seed)) + t * 1.2) * .019 + math.sin(a * 4 + seed * 2.1 + t) * .013) * grow; fold += .006 * noise.noise((x * 9, t * 7, z * 9 + seed)) * smooth(t / .1); fold += belt * .006 * math.sin(a * 13 + seed)
        front = max(0, q) ** 3 * math.exp(-(x / .07) ** 2); fold *= 1 - .75 * front; n = Vector((c / max(w, .01), 0, q / max(d, .01))).normalized(); shoulder = -.052 * smooth((abs(x) - .05) / .16) * (1 - smooth((t - .05) / .2)) * 0
        return Vector((x, T - t * L + shoulder + (.010 * math.sin(a * 5 + seed) * smooth((t - .9) / .1)), z)) + n * (fold + out)
    angles = [j * math.tau / M for j in range(M)]; body = []
    for t in rowsy: g = .19; body.append([(skin(t, a), (a * g, -t * L)) for a in angles])
    v, _ = m.net(body, 'skin', True, flip=True)
    # the inside at the hem, dark lining
    hem = [[(skin(1.0, a), (a * .19, 0)) for a in angles], [(skin(.93, a, -.012), (a * .19, .08)) for a in angles]]; v2, _ = m.net(hem, 'cloth black', True, flip=True); m.fan(v2[1], 'cloth black', (0, T - .93, 0), True); neck = [[(skin(0, a), (a * .1, 0)) for a in angles], [(skin(.03, a, -.02), (a * .1, .03)) for a in angles]]; v3, _ = m.net(neck, 'cloth black', True); m.fan(v3[1], 'cloth black', (0, T - .03, 0))
    # sleeves
    for s in (-1, 1):
        lean = r.uniform(-.02, .03); path = [(.145, -.060, 0), (.193, -.082, 0), (.229, -.132, .002), (.250, -.24, .006), (.263, -.36, .014 + lean * .3), (.271, -.47, .030 + lean * .6), (.270, -.58, .050 + lean), (.266, -.685, .066 + lean), (.265, -.70, .067 + lean)]; rad = [.036, .050, .058, .059, .057, .055, .053, .054, .056]; rows = []; K = 11
        fine = [];
        for i in range(len(path) - 1):
            for k in range(2): f = k / 2; fine.append(([path[i][q] * (1 - f) + path[i + 1][q] * f for q in range(3)], rad[i] * (1 - f) + rad[i + 1] * f))
        fine.append((list(path[-1]), rad[-1])); far = 0
        for i, (p, q) in enumerate(fine):
            a, b = Vector(fine[max(i - 1, 0)][0]), Vector(fine[min(i + 1, len(fine) - 1)][0]); d = (b - a).normalized(); side = Vector((0, 0, 1)); e = d.cross(side).normalized(); g = e.cross(d).normalized(); far += (Vector(p) - Vector(fine[max(i - 1, 0)][0])).length; elbow = math.exp(-((far - .40) / .10) ** 2); row = []
            for j in range(K): t = j * math.tau / K; k = q * (1 + (.10 * elbow + .035) * math.sin(far * 62 + 1.4 * math.sin(t + seed) + s) + .05 * math.sin(3 * t + seed + far * 5)); w = Vector(p) + e * math.cos(t) * k * .80 + g * math.sin(t) * k * 1.06; row.append(((w.x * s, w.y + T, w.z), (t * .055, -far)))
            rows.append(row)
        v4, _ = m.net(rows, 'skin', True, flip=s > 0); end = rows[-1]; c = Vector(path[-1]); inner = [((p[0] - (p[0] - c.x * s) * .30, p[1] + .05, p[2] - (p[2] - c.z) * .30 - .003), u) for p, u in end]; v5, _ = m.net([end, inner], 'cloth black', True, flip=s > 0); m.fan(v5[1], 'cloth black', (c.x * s, c.y + T + .05, c.z), s < 0)
    # the edge of the front, one side over the other
    def strip(x0, x1, t0, t1, out, look, n=11):
        def ang(x, t): w = curve(wide, t); return math.acos(max(-1, min(1, math.copysign(abs(x / w) ** (1 / .78), x))))
        rows = []
        for i in range(n): t = t0 + (t1 - t0) * i / (n - 1); a0, a1 = (x0(t) if callable(x0) else x0), (x1(t) if callable(x1) else x1); rows.append([(skin(t, ang(a0, t), .0), (a0, -t)), (skin(t, ang(a0, t), out), (a0 + .004, -t)), (skin(t, ang((a0 + a1) / 2, t), out), ((a0 + a1) / 2, -t)), (skin(t, ang(a1, t), out), (a1 - .004, -t)), (skin(t, ang(a1, t), .0), (a1, -t))])
        m.net(rows, look, flip=True)
        return ang
    if long:
        ang = strip(-.062, lambda t: .062, .24, .985, .007, 'skin', 13)
        for t in (.32, .42, .52):
            for x in (-.045, .045): p = skin(t, ang(x, t), .009); m.disc(p, .0125, .006, 'bone')
        # lapels
        for s in (-1, 1): strip(lambda t, s=s: (.012 + .0 * t) * s if s > 0 else -(.030 + .085 * smooth((t - .02) / .09) * (1 - smooth((t - .10) / .15))), lambda t, s=s: (.030 + .085 * smooth((t - .02) / .09) * (1 - smooth((t - .10) / .15))) if s > 0 else -.012, .030, .245, .013, 'skin', 9)
        for s in (-1, 1): x = .125 * s; strip(x - .055, x + .055, .56, .60, .012, 'skin', 3)
    else:
        ang = strip(-.022, .022, .03, .985, .007, 'skin', 13)
        for t in (.12, .22, .32, .52, .62): p = skin(t, ang(0, t), .009); m.disc(p, .0115, .006, 'bone')
        belt = [[(skin(t, a, o), (a * .19, -t)) for a in angles] for t, o in ((.405, .002), (.407, .013), (.453, .013), (.455, .002))]; m.net(belt, 'skin', True, flip=True); p = skin(.43, ang(.0, .43), .016); m.net([[((p.x + x * .024, p.y + y * .021, p.z), (x, y)) for x in (-1, 1)] for y in (1, -1)], 'bone')
        for s in (-1, 1): x = .13 * s; strip(x - .050, x + .050, .57, .60, .012, 'skin', 3)
    # the collar, turned over
    ring = []
    for t, o, y in ((.004, .0, .0), (-.004, .004, .032), (.0, .013, .035), (.02, .022, .012), (.045, .024, -.008), (.047, .015, -.008)): ring.append([(skin(max(0, t), a, o) + Vector((0, y - (.030 * max(0, math.sin(a)) ** 2), 0)), (a * .1, y)) for a in angles])
    m.net(ring, 'skin', True, flip=False)
    # hanger: a little wood in the collar and the hook around the rail
    m.tube([(-.09, T - .012, 0), (0, T + .012, 0), (.09, T - .012, 0)], .010, 'wood', 7); hook = [(0, T + .01, 0), (0, -.045, 0), (.004, -.030, 0)] + [(.0235 * math.cos(a), .0235 * math.sin(a), 0) for a in [math.radians(q) for q in (-50, -10, 30, 70, 110, 150, 185, 215)]]; m.tube([(0, y, x) for x, y, _ in hook], .0032, 'iron', 6)
    return m.save()
objs = [coat('Coat_long', 0, 3), coat('Coat_belt', 1, 8)]
for o in objs:
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=OUT + '/' + o.name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False, add_leaf_bones=False)
objs[1].location.x = -.8; q = objs[0].copy(); sc.collection.objects.link(q); q.location.x = -1.6; q.rotation_euler.z = math.radians(180); q = objs[1].copy(); sc.collection.objects.link(q); q.location.x = -2.25; q.rotation_euler.z = math.radians(75)
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.location = (-.75, -2.9, -.1); cam.rotation_euler = (Vector((-1.1, 0, -.58)) - cam.location).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = 36
for loc, p in (((1.5, -2.2, 1.5), 130), ((-4, -1.0, 1.0), 60)): l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'AREA')); l.data.energy = p; l.data.size = .8; l.location = loc; l.rotation_euler = (Vector((-1, 0, -.6)) - l.location).to_track_quat('-Z', 'Y').to_euler(); sc.collection.objects.link(l)
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.06, .065, .08, 1)
sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.use_denoising = False; sc.render.resolution_x, sc.render.resolution_y = 1100, 640; sc.render.filepath = OUT + '/coat.png'; bpy.ops.render.render(write_still=True)
