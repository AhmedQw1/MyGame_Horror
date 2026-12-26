# A theater seat and the iron standard that stands between two seats. Written in game axes: x right, y up, z towards the stage. Materials carry the names of the looks in the game.
import bpy, bmesh, math, sys
from mathutils import Vector
OUT = sys.argv[sys.argv.index('--') + 1]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
colors = {'cloth red': (.22, .02, .03), 'wood': (.16, .09, .05), 'iron': (.05, .05, .055), 'brass': (.35, .24, .08)}
mats = {}
for k, c in colors.items():
    m = bpy.data.materials.new(k); m.use_nodes = True; b = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); b.inputs['Base Color'].default_value = (*c, 1); b.inputs['Roughness'].default_value = .7; mats[k] = m
class Kit:
    def __init__(s, name): s.name = name; s.bm = bmesh.new(); s.uv = s.bm.loops.layers.uv.new('UVMap'); s.looks = []
    def slot(s, look):
        if look not in s.looks: s.looks.append(look)
        return s.looks.index(look)
    def quads(s, verts, faces, look, smooth=True):
        vs = [s.bm.verts.new((-v[0], -v[2], v[1])) for v in verts]; out = []
        for f in faces:
            q = [vs[i] for i in f]
            if len(set(q)) < 3: continue
            g = s.bm.faces.new(q); g.material_index = s.slot(look); g.smooth = smooth; out.append(g)
        bmesh.ops.recalc_face_normals(s.bm, faces=out); return vs, out
    # a box with round edges: cuts are extra lines across a side, shape moves every point afterwards
    def soft(s, at, half, r, look, cuts=(0, 0, 0), shape=None, tilt=0, skip=()):
        lines = []
        for h, c in zip(half, cuts):
            q = h - r
            if r == 0: lines.append([-h, h])
            elif isinstance(c, list): lines.append([-h, -q] + [v for v in c if abs(v) < q - .004] + [q, h])
            else: lines.append([-h] + [-q + 2 * q * i / (c + 1) for i in range(c + 2)] + [h])
        pts, idx, faces = [], {}, []
        def point(p):
            key = tuple(round(v, 6) for v in p)
            if key in idx: return idx[key]
            inner = [max(-(h - r), min(h - r, v)) for v, h in zip(p, half)]; d = Vector([v - i for v, i in zip(p, inner)]); d = d.normalized() * r if d.length > 1e-9 and r > 0 else d; w = Vector(inner) + d
            if shape: w = Vector(shape(w.x, w.y, w.z))
            if tilt: a = math.radians(tilt); w = Vector((w.x, w.y * math.cos(a) - w.z * math.sin(a), w.y * math.sin(a) + w.z * math.cos(a)))
            idx[key] = len(pts); pts.append(w + Vector(at)); return idx[key]
        for ax in range(3):
            u, v = [i for i in range(3) if i != ax]
            for sd in (-1, 1):
                if (ax, sd) in skip: continue
                for i in range(len(lines[u]) - 1):
                    for j in range(len(lines[v]) - 1):
                        q = []
                        for a, b in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)): p = [0, 0, 0]; p[ax] = sd * half[ax]; p[u] = lines[u][a]; p[v] = lines[v][b]; q.append(point(p))
                        faces.append(q)
        return s.quads(pts, faces, look)
    # a flat outline in the y z plane with thickness along x and a soft edge
    def plate(s, x, thick, outline, look, rim=.006):
        n = len(outline); c = Vector((sum(p[0] for p in outline) / n, sum(p[1] for p in outline) / n)); pts = []
        def ring(xx, inset):
            for i, p in enumerate(outline):
                a, b = Vector(outline[i - 1]), Vector(outline[(i + 1) % n]); t = (b - a).normalized(); q = Vector(p) + Vector((t.y, -t.x)) * inset * sign; pts.append((xx, q.x, q.y))
        area = sum(outline[i - 1][0] * outline[i][1] - outline[i][0] * outline[i - 1][1] for i in range(n)); sign = -1 if area > 0 else 1
        ring(x - thick / 2, rim); ring(x - thick / 2 + rim, 0); ring(x + thick / 2 - rim, 0); ring(x + thick / 2, rim); faces = [[k * n + i, k * n + (i + 1) % n, (k + 1) * n + (i + 1) % n, (k + 1) * n + i] for k in range(3) for i in range(n)]
        vs, _ = s.quads(pts, faces, look)
        for k in (0, 3): f = s.bm.faces.new([vs[k * n + i] for i in range(n)]); f.material_index = s.slot(look); f.smooth = False
        s.bm.normal_update()
    def save(s):
        bm = s.bm; bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4]); bm.normal_update()
        for f in bm.faces:
            n = f.normal; ax = max(range(3), key=lambda i: abs(n[i]))
            for l in f.loops: c = l.vert.co; l[s.uv].uv = (c.y, c.z) if ax == 0 else (c.x, c.z) if ax == 1 else (c.x, c.y)
        me = bpy.data.meshes.new(s.name); bm.to_mesh(me); bm.free()
        for k in s.looks: me.materials.append(mats[k])
        o = bpy.data.objects.new(s.name, me); sc.collection.objects.link(o); print('MADE', s.name, sum(len(p.vertices) - 2 for p in me.polygons), 'tris', [round(d, 3) for d in o.dimensions]); return o
seat = Kit('Seat')
# The cushion: domed, a little higher in front, with a welt around its edge.
def cushion(x, y, z):
    k = max(0, 1 - (x / .37) ** 2) * max(0, 1 - (z / .25) ** 2); return (x, y + (.032 * k if y > 0 else 0) + z * .06, z)
seat.soft((0, .425, .045), (.375, .062, .25), .035, 'cloth red', (3, 0, 2), cushion, 0, ((1, -1),))
seat.soft((0, .372, .035), (.35, .022, .225), .008, 'iron', (0, 0, 0), lambda x, y, z: (x, y + z * .06, z))
# The back: five upright rolls in a round frame, with a bent wooden shell behind.
def arch(x, y, z, r): return y + (.055 * (1 - (x / .39) ** 2) * max(0, min(1, (y + .1) / .35)))
W5 = .142; grooves = sorted(W5 * (i + d) for i in range(-3, 3) for d in (.36, .5, .64, 1.0))
def rolls(x, y, z):
    if z > 0: k = abs(((x + W5 / 2) / W5) % 1 - .5) * 2 if False else abs((x / W5 + .5) % 1 - .5) * 2; z += (.030 * math.sqrt(max(0, 1 - k ** 2.4)) - .012) * max(0, 1 - (y / .325) ** 6)
    return (x, arch(x, y, z, 0), z - .30 * x * x * .0)
seat.soft((0, .80, -.185), (.362, .315, .042), .03, 'cloth red', (grooves, 2, 0), rolls, -9, ((2, -1),))
seat.soft((0, .79, -.236), (.392, .352, .013), .010, 'wood', (3, 1, 0), lambda x, y, z: (x, arch(x, y, z, 0), z - .022 * (1 - (x / .39) ** 2)), -9)
seat.soft((0, .80, -.262), (.03, .02, .004), .003, 'brass', (0, 0, 0), None, -9)
o1 = seat.save()
side = Kit('Seat_side')
# Cast iron: a wide foot, a narrow waist, an arm that carries the wood.
def curve(a, b, c, n): return [tuple((1 - t) ** 2 * a[i] + 2 * t * (1 - t) * b[i] + t * t * c[i] for i in (0, 1)) for t in [k / n for k in range(n)]]
right = [(0, .215), (.025, .215)] + curve((.045, .19), (.06, .06), (.24, .055), 4) + curve((.24, .055), (.42, .06), (.50, .20), 4) + [(.56, .235), (.625, .24)]
left = [(.625, -.235), (.56, -.235)] + curve((.50, -.205), (.42, -.09), (.24, -.075), 4) + curve((.24, -.075), (.06, -.08), (.045, -.20), 4) + [(.025, -.225), (0, -.225)]
side.plate(0, .038, [(y, z) for y, z in right + left], 'iron')
side.soft((0, .335, -.005), (.026, .075, .035), .012, 'iron', (0, 0, 0))
def rest(x, y, z): return (x * (1 + .25 * max(0, z / .25)), y + .010 * max(0, 1 - (z / .27) ** 2), z)
side.soft((0, .644, .0), (.034, .017, .265), .014, 'wood', (0, 0, 2), rest)
for z in (-.15, .15): side.soft((0, .012, z), (.045, .012, .045), 0, 'iron', (0, 0, 0), None, 0, ((1, -1),))
o2 = side.save()
for o in (o1, o2):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=OUT + '/' + o.name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False, add_leaf_bones=False)
# a picture to look at
for i in range(3):
    if i: q = o1.copy(); sc.collection.objects.link(q); q.location.x = i * -.86
for i in range(4): q = o2.copy(); sc.collection.objects.link(q); q.location.x = .43 - i * .86
bpy.data.objects.remove(o2); cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.location = (1.35, -2.3, 1.75); cam.rotation_euler = (Vector((-.75, 0, .5)) - cam.location).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = 34
for loc, p in (((2, -2, 3), 160), ((-3, 1.5, 2.5), 90)): l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'AREA')); l.data.energy = p; l.data.size = 1.2; l.location = loc; l.rotation_euler = (Vector((-.6, 0, .4)) - l.location).to_track_quat('-Z', 'Y').to_euler(); sc.collection.objects.link(l)
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.03, .035, .05, 1)
sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.use_denoising = False; sc.render.resolution_x, sc.render.resolution_y = 900, 600; sc.render.filepath = OUT + '/seat.png'; bpy.ops.render.render(write_still=True)
cam.location = (.9, 2.4, 1.6); cam.rotation_euler = (Vector((-.75, 0, .6)) - cam.location).to_track_quat('-Z', 'Y').to_euler(); sc.render.filepath = OUT + '/seat_back.png'; bpy.ops.render.render(write_still=True)
