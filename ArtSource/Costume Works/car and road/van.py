# The crew's van: takes the Sketchfab model apart, simplifies it, gives it new surfaces and saves it for Unity. Front is -Y, up is +Z.
import bpy, bmesh, math, sys, numpy as np
from mathutils import Vector, Matrix
R = "work/"; I = R + 'van/img/'; OUT = R + 'van/out/'; FAST = 'fast' in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=R + 'skf/van.glb'); sc = bpy.context.scene
S = 1.06; LIFT = .025
src = [o for o in bpy.data.objects if o.type == 'MESH']
def tris(o): return sum(len(p.vertices) - 2 for p in o.data.polygons)
def only(*o):
    bpy.ops.object.select_all(action='DESELECT')
    for x in o: x.select_set(True)
    bpy.context.view_layer.objects.active = o[0]
for o in src:
    m = o.matrix_world.copy(); o['kind'] = o.parent.name; o.parent = None; o.data.transform(Matrix.Scale(S, 4) @ Matrix.Translation((0, 0, LIFT)) @ m); o.matrix_world = Matrix()
for o in list(bpy.data.objects):
    if o.type != 'MESH': bpy.data.objects.remove(o)
def dec(o, r):
    if r >= 1: return
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-5); bm.to_mesh(o.data); bm.free()
    m = o.modifiers.new('d', 'DECIMATE'); m.ratio = r; only(o); bpy.ops.object.modifier_apply(modifier='d')
def where(k, a, b, mat):
    a = [x / S for x in a]; b = [x / S for x in b]; a[2] -= LIFT; b[2] -= LIFT; ax = min(abs(a[0]), abs(b[0])) if a[0] * b[0] > 0 else 0; side = 'L' if a[0] > 0 else 'R'
    if ax > .81 and a[1] > -1.78 and b[1] < -.85 and a[2] > .5 and b[2] < 1.83: return 'Door front ' + side
    if a[1] > 1.93 and a[2] > .69 and max(abs(a[0]), abs(b[0])) < .69 and (a[0] * b[0] > 0 or b[0] - a[0] < .2) and b[2] < 1.83: return 'Door rear ' + ('L' if a[0] + b[0] > 0 else 'R')
    if a[0] > .28 and b[0] < .71 and a[1] > -1.69 and b[1] < -1.45 and a[2] > 1.08 and b[2] < 1.46: return 'Wheel steer'
    return 'Body'
parts = {}   # part -> list of (object)
def split(o):
    mat = o.data.materials[0].name; bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-5); bm.verts.ensure_lookup_table(); mark = {}
    for v in bm.verts:
        if v in mark: continue
        st = [v]; c = []; mark[v] = None
        while st:
            q = st.pop(); c.append(q)
            for e in q.link_edges:
                w = e.other_vert(q)
                if w not in mark: mark[w] = None; st.append(w)
        a = [min(q.co[i] for q in c) for i in range(3)]; b = [max(q.co[i] for q in c) for i in range(3)]; w = where(o['kind'], a, b, mat); lens = ''
        if mat == 'Light': w = w if w != 'Body' else 'Body'; y0 = a[1] / S; lens = 'head' if b[1] / S < -2.04 and .7 < b[2] / S and (b[0] - a[0]) / S > .13 and a[2] / S > .85 else 'tail' if a[1] / S > 2.05 and a[2] / S - LIFT > .75 and (b[2] - a[2]) / S > .2 else ''
        for q in c: mark[q] = w + '|' + lens
    for key in sorted(set(mark.values())):
        b2 = bm.copy(); b2.verts.ensure_lookup_table(); kill = [b2.verts[i] for i, v in enumerate(bm.verts) if mark[v] != key]; bmesh.ops.delete(b2, geom=kill, context='VERTS'); me = bpy.data.meshes.new('m'); b2.to_mesh(me); b2.free()
        for m in o.data.materials: me.materials.append(m)
        n = bpy.data.objects.new(key, me); sc.collection.objects.link(n); n['kind'] = o['kind']; n['mat'] = mat; w, lens = key.split('|'); n['lens'] = lens; parts.setdefault(w, []).append(n)
    bm.free()
for o in src:
    k = o['kind']; mat = o.data.materials[0].name
    if k.startswith(('Wheel old', 'Number', 'LOGO', 'Wheel mudguard')): continue
    r = {'Frame_8': .2, 'Loop_15': .45, 'Wiper_26': .3, 'Mirror_16': .5, 'Roof_19': .5, 'Windows_25': .4 if mat == 'Interior_5' else 1, 'Bump_3': .6}.get(k, 1)
    if k == 'Interior_10' and mat == 'Blackback': r = .6
    if k == 'Door hand_5': r = .6
    dec(o, r); split(o)
for o in src: bpy.data.objects.remove(o)

# ---- wheels: a round profile with the tread worked into the surface
def lathe(name, prof, seg, mat, x0):
    bm = bmesh.new(); rings = []
    for (x, r) in prof: rings.append([bm.verts.new((x, math.cos(2 * math.pi * i / seg) * r, math.sin(2 * math.pi * i / seg) * r)) for i in range(seg)])
    for a, b in zip(rings, rings[1:]):
        for i in range(seg): bm.faces.new((a[i], a[(i + 1) % seg], b[(i + 1) % seg], b[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(bpy.data.materials.get(mat) or bpy.data.materials.new(mat)); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o['mat'] = mat; o['kind'] = 'wheel'; o['lens'] = ''; return o
tr, rr, w = .372 * S, .238 * S, .11 * S
tyre = lathe('tyre', [(-w * .8, rr), (-w * .98, rr + .03), (-w, tr * .84), (-w * .88, tr * .955), (-w * .62, tr), (0, tr * 1.004), (w * .62, tr), (w * .88, tr * .955), (w, tr * .84), (w * .98, rr + .03), (w * .8, rr)], 36, 'TyreX', 0)
rim = lathe('rim', [(w * .8, rr), (w * .9, rr * 1.01), (w * .8, rr * .93), (w * .3, rr * .88), (w * .2, rr * .72), (w * .55, rr * .5), (w * .62, rr * .34), (w * .95, rr * .3), (w * 1.02, rr * .2), (w * 1.02, 0.004)], 28, 'RimX', 0); back = lathe('rimback', [(-w * .8, rr), (-w * .5, rr * .9), (w * .1, rr * .7), (w * .1, .004)], 20, 'RimX', 0)
nuts = []
for i in range(5):
    a = i * 2 * math.pi / 5; bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=.012, depth=.022, rotation=(0, math.pi / 2, 0), location=(w * .62, math.cos(a) * rr * .42, math.sin(a) * rr * .42)); n = bpy.context.object; n.data.transform(n.matrix_world); n.matrix_world = Matrix(); n.data.materials.append(bpy.data.materials['Chrome']); n['mat'] = 'Chrome'; n['kind'] = 'wheel'; n['lens'] = ''; nuts.append(n)
parts['Wheel road'] = [tyre, rim, back] + nuts

def box(at, size, mat, part, turn=None):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0)); o = bpy.context.object; o.data.transform(Matrix.Translation(at) @ (turn or Matrix()) @ Matrix.Diagonal((*size, 1))); o.data.materials.append(bpy.data.materials.get(mat) or bpy.data.materials.new(mat)); o['mat'] = mat; o['kind'] = 'extra'; o['lens'] = ''; parts[part].append(o); return o
box((0, -2.305, .72), (.46, .012, .115), 'PlateX', 'Body'); box((-.35, 2.268, .955), (.46, .012, .115), 'PlateX', 'Door rear R')

# ---- surfaces
sc.render.engine = 'CYCLES'; sc.cycles.samples = 4; sc.cycles.device = 'CPU'; sc.render.bake.margin = 6
pic = {k: bpy.data.images.load(I + k + '.png') for k in ('crew', 'plate')}
IN = lambda o: o['mat'] in ('Interior_1', 'Interior_1.001', 'Interior_3', 'Interior_6') or o['kind'] in ('Interior_10', 'Floor_7', 'Interior.002_12')
#        colour, roughness, metal, dirt, rust, bump scale
LOOK = {'Paint_body': (None, .5, 0, 1, 1, 1), 'Paint_body.001': (None, .5, 0, 1, 1, 1), 'Pain_bump': (None, .55, 0, 1.2, 1.2, 1), 'Light': (None, .4, 0, .7, 0, .3), 'Plastic': ((.02, .02, .02), .75, 0, 1, 0, 1), 'Tire': ((.02, .02, .02), .9, 0, 1, 0, 1), 'TyreX': ((.018, .018, .018), .88, 0, 1.5, 0, 1), 'RimX': ((.19, .27, .29), .55, .1, 1.3, 1, 1),
        'Chrome': ((.42, .42, .4), .38, .85, .8, .8, .5), 'Blackback': ((.026, .025, .025), .8, 0, 1, 0, 1), 'Blackback.001': ((.026, .025, .025), .8, 0, 1, 0, 1), 'Interior_1': ((.2, .255, .235), .55, 0, 1, .55, 1), 'Interior_1.001': ((.2, .255, .235), .55, 0, 1, .5, 1), 'Interior_2': ((.22, .22, .21), .4, .4, .7, .3, .5), 'Interior_3': ((.15, .058, .026), .56, 0, .9, 0, 2.2), 'Interior_5': ((.018, .017, .018), .7, 0, .7, 0, 1), 'Interior_6': ((.02, .02, .02), .7, 0, 1, .4, 1), 'Paint_body_2': ((.12, .12, .115), .6, .2, 1, .8, 1), 'Mirror': ((.5, .52, .53), .12, 1, .3, 0, 0), 'PlateX': ('plate', .5, 0, 1, .3, .3)}
targets = {}
def surface(key):
    col, rough, metal, dirt, rust, bmp = LOOK[key]; old = bpy.data.materials.get(key); imgs = {}
    if old and old.node_tree:
        for n in old.node_tree.nodes:
            if n.type == 'TEX_IMAGE' and n.image:
                nm = n.image.name.lower(); imgs.setdefault('n' if 'normal' in nm else 'c' if 'basecolor' in nm else 'x', n.image)
    m = bpy.data.materials.new('b ' + key); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new
    def M(op, a, b=None, clamp=False):
        n = N('ShaderNodeMath'); n.operation = op; n.use_clamp = clamp
        for i, x in enumerate((a, b)):
            if x is None: continue
            if isinstance(x, (int, float)): n.inputs[i].default_value = x
            else: L(x, n.inputs[i])
        return n.outputs[0]
    def mix(f, a, b, mode='MIX'):
        n = N('ShaderNodeMix'); n.data_type = 'RGBA'; n.blend_type = mode
        for i, x in ((0, f), (6, a), (7, b)):
            if isinstance(x, bpy.types.NodeSocket): L(x, n.inputs[i])
            else: n.inputs[i].default_value = x if i == 0 else (*x[:3], 1)
        return n.outputs[2]
    def ramp(x, a, b): n = N('ShaderNodeMapRange'); n.interpolation_type = 'SMOOTHSTEP'; L(x, n.inputs[0]); n.inputs[1].default_value = a; n.inputs[2].default_value = b; return n.outputs[0]
    geo = N('ShaderNodeNewGeometry'); xyz = N('ShaderNodeSeparateXYZ'); L(geo.outputs['Position'], xyz.inputs[0]); X, Y, Z = xyz.outputs
    def ns(scale, detail=5, seed=0.): n = N('ShaderNodeTexNoise'); n.noise_dimensions = '4D'; n.inputs['W'].default_value = seed; n.inputs['Scale'].default_value = scale; n.inputs['Detail'].default_value = detail; L(geo.outputs['Position'], n.inputs['Vector']); return n.outputs[0]
    uv = N('ShaderNodeUVMap'); uv.uv_map = 'UVMap'; height = M('MULTIPLY', ns(170, 4), .3 * bmp); r = rough; nmap = None; metalv = metal
    if col is None:
        t = N('ShaderNodeTexImage'); t.image = imgs['c']; L(uv.outputs[0], t.inputs[0]); c = t.outputs[0]
        if 'n' in imgs: q = N('ShaderNodeTexImage'); q.image = imgs['n']; q.image.colorspace_settings.name = 'Non-Color'; L(uv.outputs[0], q.inputs[0]); nmap = N('ShaderNodeNormalMap'); nmap.uv_map = 'UVMap'; L(q.outputs[0], nmap.inputs[1])
        if key != 'Light': c = mix(1, c, (.72, .74, .74), 'MULTIPLY')
    elif col == 'plate':
        cc = N('ShaderNodeCombineXYZ'); f = M('MULTIPLY', M('GREATER_THAN', Y, 0), 1); cx = M('SUBTRACT', X, M('MULTIPLY', f, -.35)); L(M('ADD', M('MULTIPLY', M('DIVIDE', cx, .46), M('SUBTRACT', 1, M('MULTIPLY', f, 2))), .5), cc.inputs[0]); L(M('DIVIDE', M('SUBTRACT', Z, M('ADD', .6625, M('MULTIPLY', f, .235))), .115), cc.inputs[1]); t = N('ShaderNodeTexImage'); t.image = pic['plate']; L(cc.outputs[0], t.inputs[0]); c = t.outputs[0]
    else: c = mix(ramp(ns(24, 6), .3, .7), [x * .8 for x in col], [x * 1.2 for x in col])
    if key in ('Paint_body', 'Paint_body.001'):
        # the name of the crew on both sides, painted by hand and half worn off
        lo, hi, zl, zh = -.36, 1.5, .985, .985 + 1.86 / 5; s = M('GREATER_THAN', X, 0); u = M('DIVIDE', M('SUBTRACT', Y, lo), hi - lo); u = M('ADD', M('MULTIPLY', s, u), M('MULTIPLY', M('SUBTRACT', 1, s), M('SUBTRACT', 1, u))); cc = N('ShaderNodeCombineXYZ'); L(u, cc.inputs[0]); L(M('DIVIDE', M('SUBTRACT', Z, zl), zh - zl), cc.inputs[1]); t = N('ShaderNodeTexImage'); t.extension = 'CLIP'; t.image = pic['crew']; L(cc.outputs[0], t.inputs[0]); bw = N('ShaderNodeRGBToBW'); L(t.outputs[0], bw.inputs[0])
        a = M('MULTIPLY', M('MULTIPLY', bw.outputs[0], M('GREATER_THAN', M('ABSOLUTE', X), .85)), ramp(ns(38, 7, 5), .36, .5)); c = mix(M('MULTIPLY', a, .92), c, (.045, .04, .035))
    if key == 'TyreX':
        ang = M('ARCTAN2', Z, Y); rad = M('SQRT', M('ADD', M('MULTIPLY', Y, Y), M('MULTIPLY', Z, Z))); band = ramp(rad, tr * .95, tr * .975); side = M('ABSOLUTE', X); row = M('GREATER_THAN', side, w * .33); wv = M('SINE', M('ADD', M('MULTIPLY', ang, 34), M('MULTIPLY', row, 3.1))); lug = ramp(wv, -.35, -.1); gap = M('SUBTRACT', 1, M('MULTIPLY', M('LESS_THAN', M('ABSOLUTE', M('SUBTRACT', side, w * .33)), .006), 1)); tread = M('MULTIPLY', lug, gap); height = M('ADD', height, M('MULTIPLY', M('MULTIPLY', band, tread), 7)); c = mix(M('MULTIPLY', band, M('SUBTRACT', 1, tread)), c, (.05, .038, .026))
    if key == 'Interior_3':
        # old leather: fine creases, piped seams along the seat, lighter where people sat
        v = N('ShaderNodeTexVoronoi'); v.feature = 'DISTANCE_TO_EDGE'; v.inputs['Scale'].default_value = 95; L(geo.outputs['Position'], v.inputs['Vector']); height = M('ADD', height, M('MULTIPLY', ramp(v.outputs[0], 0, .16), .8)); st = M('ABSOLUTE', M('SINE', M('MULTIPLY', X, 41))); seam = ramp(st, .0, .22); height = M('ADD', height, M('MULTIPLY', seam, 5)); c = mix(M('SUBTRACT', 1, seam), c, (.03, .012, .008)); c = mix(M('MULTIPLY', ramp(ns(7, 4, 2), .5, .7), .5), c, (.26, .13, .07))
    if key.startswith('Interior_1'):
        pan = M('MULTIPLY', ramp(ns(3, 3, 8), .4, .7), .25); c = mix(pan, c, (.12, .15, .13))
    if key not in ('Mirror', 'PlateX', 'Light'):
        edge = ramp(geo.outputs['Pointiness'], .52, .57); c = mix(M('MULTIPLY', edge, M('MULTIPLY', ramp(ns(55), .4, .6), .6)), c, (.3, .29, .27) if key.startswith('Interior_1') else (.2, .15, .11) if key == 'Interior_3' else (.16, .13, .11))
    if rust:
        low = M('MULTIPLY', ramp(M('SUBTRACT', .85, Z), 0, .45), .13) if key.startswith(('Paint', 'Pain')) else .0
        q = M('ADD', M('ADD', ns(7, 9, 11), low), M('MULTIPLY', ramp(geo.outputs['Pointiness'], .51, .6), .1)); k = ramp(q, .655 - .02 * rust, .69); hue = mix(ramp(ns(60, 5, 4), .35, .65), (.06, .022, .01), (.2, .075, .026)); c = mix(M('MULTIPLY', k, min(1, rust)), c, hue); r = M('ADD', M('MULTIPLY', k, .35), r, True); height = M('ADD', height, M('MULTIPLY', M('MULTIPLY', k, ns(140, 4)), 1.6)); metalv = M('MULTIPLY', M('SUBTRACT', 1, k), metal)
    if dirt:
        base = M('MULTIPLY', ramp(ns(5, 8, 1.3), .45, .75), .5)
        if key.startswith(('Paint', 'Pain', 'Chrome', 'RimX', 'Light', 'Plate')): base = M('ADD', base, M('MULTIPLY', ramp(M('ADD', M('SUBTRACT', .95, Z), M('MULTIPLY', M('SUBTRACT', ns(6, 7, 6), .5), .9)), 0, .5), .75))
        if key in ('Blackback', 'Interior_1'): base = M('ADD', base, M('MULTIPLY', ramp(M('SUBTRACT', .82, Z), 0, .25), .5))
        d = M('MULTIPLY', M('MULTIPLY', base, ramp(ns(34, 7, 3.1), .2, .62)), dirt * .8, True); c = mix(d, c, (.062, .046, .031)); r = M('ADD', M('MULTIPLY', d, .3), r, True)
        hole = ramp(M('SUBTRACT', 1, geo.outputs['Pointiness']), .505, .57); c = mix(M('MULTIPLY', hole, .5), c, (.012, .01, .008))
    bump = N('ShaderNodeBump'); bump.inputs['Strength'].default_value = .5; bump.inputs['Distance'].default_value = .002; L(height, bump.inputs['Height'])
    if nmap: L(nmap.outputs[0], bump.inputs['Normal'])
    em = N('ShaderNodeEmission'); L(c, em.inputs[0]); em2 = N('ShaderNodeEmission'); cr = N('ShaderNodeCombineColor')
    for i, x in ((0, r), (1, metalv)):
        if isinstance(x, (int, float)): cr.inputs[i].default_value = x
        else: L(x, cr.inputs[i])
    L(cr.outputs[0], em2.inputs[0]); bs = N('ShaderNodeBsdfPrincipled'); L(bump.outputs[0], bs.inputs['Normal']); out = N('ShaderNodeOutputMaterial'); L(em.outputs[0], out.inputs[0]); im = N('ShaderNodeTexImage'); nt.nodes.active = im; targets[key] = (nt, em, em2, bs, out, im); return m

# ---- join per part and look
def flat(name): return bpy.data.materials.get(name) or bpy.data.materials.new(name)
groups = {'Van': [], 'VanIn': []}; finals = {}
for part, objs in parts.items():
    sets = {}
    for o in objs:
        if not len(o.data.polygons): bpy.data.objects.remove(o); continue
        mat = o['mat']; key = 'VanGlass' if mat == 'Windows' else 'VanGauge' if mat == 'Interior_4' else {'head': 'VanHead', 'tail': 'VanTail'}.get(o['lens']) or ('VanIn' if IN(o) or part == 'Wheel steer' else 'Van'); o['final'] = key
        for p in o.data.polygons: p.use_smooth = True
        o.data.materials.clear(); o.data.materials.append(flat(key) if key in ('VanGlass', 'VanGauge', 'VanHead', 'VanTail') else bpy.data.materials.get('b ' + mat) or surface(mat))
        if not o.data.uv_layers: o.data.uv_layers.new(name='UVMap')
        o.data.uv_layers[0].name = 'UVMap'
        for u in [u.name for u in o.data.uv_layers][1:]: o.data.uv_layers.remove(o.data.uv_layers[u])
        sets.setdefault(key, []).append(o)
    for key, os_ in sets.items():
        only(*os_); 
        if len(os_) > 1: bpy.ops.object.join()
        o = bpy.context.view_layer.objects.active; o.name = part + '#' + key; m = o.modifiers.new('n', 'WEIGHTED_NORMAL') if False else None; finals[(part, key)] = o
        if key in groups: groups[key].append(o)
# dials: every round face gets its own place in the dial picture
g = finals.get(('Body', 'VanGauge'))
if g:
    bm = bmesh.new(); bm.from_mesh(g.data); lay = bm.loops.layers.uv.active; seen = set()
    for f in bm.faces:
        if f in seen: continue
        st = [f]; c = []; seen.add(f)
        while st:
            q = st.pop(); c.append(q)
            for e in q.edges:
                for z in e.link_faces:
                    if z not in seen: seen.add(z); st.append(z)
        vs = {v for q in c for v in q.verts}; x0, x1 = min(v.co.x for v in vs), max(v.co.x for v in vs); z0, z1 = min(v.co.z for v in vs), max(v.co.z for v in vs); cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
        big = x1 - x0 > .1; at = (0, 0, .5, 1) if big else ((.5 if cx > 0 else .75), (.5 if cz > 1.23 * S else 0), .25, .5)
        for q in c:
            for l in q.loops: l[lay].uv = (at[0] + at[2] * (x1 - l.vert.co.x) / (x1 - x0), at[1] + at[3] * (l.vert.co.z - z0) / (z1 - z0))
    bm.to_mesh(g.data); bm.free()
def save(a, path, jpg=True):
    h, w_ = a.shape[:2]; im = bpy.data.images.new('x', w_, h, alpha=not jpg); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(a.astype(np.float32).ravel()); im.filepath_raw = path; im.file_format = 'JPEG' if jpg else 'PNG'; im.save(); bpy.data.images.remove(im)
SIZE = 512 if FAST else 2048
hot = {'VanIn': ('b Interior_2', 'b Interior_5'), 'Van': ()}
for key, objs in groups.items():
    for o in objs:
        o.data.uv_layers.new(name='Atlas'); o.data.uv_layers.active = o.data.uv_layers['Atlas']; o.data.uv_layers['Atlas'].active_render = True
    only(*objs); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=.0015, area_weight=.3); bpy.ops.object.mode_set(mode='OBJECT')
    # what nobody sees up close gets less of the picture, the dashboard and the steering wheel get more
    for o in objs:
        at = o.data.uv_layers['Atlas']; names = [s.material.name for s in o.material_slots]
        for p in o.data.polygons:
            c = p.center; n = names[p.material_index]; k = 1.
            if key == 'Van': k = .45 if (c.z < .62 and not o.name.startswith('Wheel') and abs(c.x) < .8) else 1.
            else: k = 1.8 if c.y < -1.45 and c.z > .95 else .7 if c.y > 1.0 or c.z > 1.93 else 1.
            if o.name.startswith('Wheel steer'): k = 1.8
            if k != 1:
                for l in p.loop_indices: at.data[l].uv = at.data[l].uv * k
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(margin=.0015, rotate=True); bpy.ops.object.mode_set(mode='OBJECT')
    def bake(kind, size, how):
        im = bpy.data.images.new('bake ' + kind, size, size); im.colorspace_settings.name = 'sRGB' if kind == 'color' else 'Non-Color'; sc.cycles.samples = 48 if how == 'AO' else 4
        for nt, em, em2, bs, out, t in targets.values(): t.image = im; nt.links.new({'color': em, 'rough': em2}.get(kind, bs).outputs[0], out.inputs[0])
        only(*objs); bpy.ops.object.bake(type=how, margin=6); a = np.empty(size * size * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(size, size, 4)
    # the glass must not put the cabin in the dark, and the wheel is baked away from the ground
    for (p, k), o in finals.items(): o.hide_render = k == 'VanGlass' or (p == 'Wheel road') != False and key != 'Van'
    if ('Wheel road', 'Van') in finals: finals[('Wheel road', 'Van')].location = (9, 0, 0)
    sc.world = sc.world or bpy.data.worlds.new('w'); col = bake('color', SIZE, 'EMIT'); nrm = bake('normal', SIZE, 'NORMAL'); rgh = bake('rough', SIZE // 2, 'EMIT'); ao = bake('ao', SIZE // 2, 'AO')
    if ('Wheel road', 'Van') in finals: finals[('Wheel road', 'Van')].location = (0, 0, 0)
    big = np.repeat(np.repeat(ao, 2, 0), 2, 1)[..., :1]; col[..., :3] *= .5 + .5 * np.clip(big * 1.25, 0, 1); col[..., 3] = 1; nrm[..., 3] = 1; save(col, OUT + key + '_color.jpg'); save(nrm, OUT + key + '_normal.jpg'); q = np.zeros_like(rgh); q[..., 0] = rgh[..., 1]; q[..., 1] = np.clip(ao[..., 0] * 1.15, 0, 1); q[..., 3] = 1 - rgh[..., 0]; save(q, OUT + key + '_mask.png', False)
    fm = flat(key)
    for o in objs:
        o.data.uv_layers.remove(o.data.uv_layers['UVMap']); o.data.uv_layers['Atlas'].name = 'UVMap'; o.data.materials.clear(); o.data.materials.append(fm)
        for p in o.data.polygons: p.material_index = 0
    print('BAKED', key)

# ---- one object per moving part, with its turning point
def pivot(part):
    if part == 'Door front L': return Vector((.9 * S, -1.76 * S, 1.2 * S))
    if part == 'Door front R': return Vector((-.9 * S, -1.76 * S, 1.2 * S))
    if part == 'Door rear L': return Vector((.68 * S, 2.06 * S, 1.2 * S))
    if part == 'Door rear R': return Vector((-.68 * S, 2.06 * S, 1.2 * S))
    return Vector((0, 0, 0))
ex = []
for part in parts:
    os_ = [o for (p, k), o in finals.items() if p == part]; only(*os_)
    if len(os_) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; o.name = o.data.name = part; c = pivot(part)
    if part == 'Wheel steer':
        v = np.array([x.co for x in o.data.vertices]); c = Vector(v.mean(0)); 
        rimv = v[np.linalg.norm(v - np.array(c), axis=1) > .13]; c = Vector((rimv.min(0) + rimv.max(0)) / 2); u, s, vt = np.linalg.svd(rimv - rimv.mean(0)); n = Vector(vt[2]); n = n if n.y > 0 else -n; print('STEER centre', [round(x, 3) for x in c], 'axis', [round(x, 3) for x in n], 'radius', round(float(np.linalg.norm(rimv - rimv.mean(0), axis=1).max()), 3))
        # straightened, so that Unity can turn it around its own forward line
        q = n.rotation_difference(Vector((0, 1, 0))); o.data.transform(Matrix.Translation(-c)); o.data.transform(q.to_matrix().to_4x4()); o.location = c; o['tilt'] = 1
    elif c.length: o.data.transform(Matrix.Translation(-c)); o.location = c
    m = o.modifiers.new('e', 'EDGE_SPLIT'); m.split_angle = math.radians(42); only(o); bpy.ops.object.modifier_apply(modifier='e'); ex.append(o); bb = [Vector(b) for b in o.bound_box]
    print('PART', part, tris(o), [m.name for m in o.data.materials], 'at', [round(x, 3) for x in o.location], 'box', [round(min(b[i] for b in bb), 2) for i in range(3)], [round(max(b[i] for b in bb), 2) for i in range(3)])
only(*ex); bpy.ops.export_scene.fbx(filepath=OUT + 'Van.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', use_tspace=False, path_mode='STRIP', bake_anim=False)
import shutil; shutil.copy(I + 'gauge.png', OUT + 'VanGauge_color.png'); bpy.ops.wm.save_as_mainfile(filepath=R + 'van/van.blend')

# ---- look at it with the finished pictures
def show(k, c=None, em=None, alpha=None):
    m = flat(k); m.use_nodes = True; nt = m.node_tree; p = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED')
    if c: p.inputs['Base Color'].default_value = (*c, 1); p.inputs['Roughness'].default_value = .2
    if em: p.inputs['Emission Color'].default_value = (*em, 1); p.inputs['Emission Strength'].default_value = 1
    if alpha: p.inputs['Alpha'].default_value = alpha
    if c: return
    for f, s, cs in (('_color.jpg' if k != 'VanGauge' else '_color.png', 'Base Color', 'sRGB'),) + ((('_normal.jpg', 'Normal', 'Non-Color'), ('_mask.png', 'M', 'Non-Color')) if k != 'VanGauge' else ()):
        t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(OUT + k + f, check_existing=False); t.image.colorspace_settings.name = cs
        if s == 'Normal': n = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(t.outputs[0], n.inputs[1]); nt.links.new(n.outputs[0], p.inputs[s])
        elif s == 'M': i = nt.nodes.new('ShaderNodeInvert'); nt.links.new(t.outputs[1], i.inputs[1]); nt.links.new(i.outputs[0], p.inputs['Roughness'])
        else: nt.links.new(t.outputs[0], p.inputs[s])
for k in ('Van', 'VanIn', 'VanGauge'): show(k)
show('VanGlass', (.05, .06, .06), None, .15); show('VanHead', (.9, .85, .7), (.9, .8, .6)); show('VanTail', (.4, .02, .01), (.2, .01, .0))
road = finals = None; wr = bpy.data.objects['Wheel road']
for x, y in ((.745, -1.127), (.745, 1.17), (-.745, -1.127), (-.745, 1.17)):
    o = bpy.data.objects.new('w', wr.data); sc.collection.objects.link(o); o.location = (x, y * S, .398); o.rotation_euler = (0, 0, 0 if x > 0 else math.pi)
wr.hide_render = True
bpy.data.objects['Door rear L'].rotation_euler.z = math.radians(80); bpy.data.objects['Door front L'].rotation_euler.z = math.radians(-50)
wd = sc.world; wd.use_nodes = True; bgn = next(n for n in wd.node_tree.nodes if n.type == 'BACKGROUND'); bgn.inputs[0].default_value = (.55, .6, .66, 1); bgn.inputs[1].default_value = .9
sun = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SUN')); sun.data.energy = 2; sun.rotation_euler = (.7, .2, .6); sc.collection.objects.link(sun); cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.clip_start = .03; sc.render.resolution_x, sc.render.resolution_y = 900, 560; sc.cycles.samples = 12 if FAST else 20; sc.cycles.use_denoising = False
for n, at, to, lens in (('p1', (3.6, -4.4, 1.7), (0, 0, .95), 38), ('p2', (-4.2, 4.0, 1.9), (0, .1, .95), 38), ('p3', (.5, -.98, 1.62), (.25, -2.2, 1.3), 18), ('p4', (.3, .75, 1.62), (.05, -2, 1.3), 20), ('p5', (0, -1.0, 1.7), (0, 2.2, 1.1), 18), ('p6', (5.5, .3, 1.2), (0, .3, 1.0), 45)):
    cam.location = at; cam.rotation_euler = (Vector(to) - Vector(at)).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = lens; sc.render.filepath = R + 'shots/van/' + n + '.png'; bpy.ops.render.render(write_still=True)
print('DONE')
