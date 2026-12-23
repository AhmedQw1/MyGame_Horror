# Puts Mr. Hush, the players and the mannequin on the shared skeleton names, in T-pose, and saves them for Unity.
import bpy, sys, os, math, json
import numpy as np
from mathutils import Vector, Matrix, Quaternion
A = os.path.dirname(os.path.abspath(__file__)); OUT = A + '/out/Characters'; os.makedirs(OUT, exist_ok=True)
want = sys.argv[sys.argv.index('--') + 1:]
MIX = {'Hips': 'pelvis', 'Spine': 'spine_01', 'Spine1': 'spine_02', 'Spine2': 'spine_03', 'Neck': 'neck_01', 'Head': 'head'}
for S, s in (('Left', 'l'), ('Right', 'r')):
    MIX.update({S + 'Shoulder': 'clavicle_' + s, S + 'Arm': 'upperarm_' + s, S + 'ForeArm': 'lowerarm_' + s, S + 'Hand': 'hand_' + s, S + 'UpLeg': 'thigh_' + s, S + 'Leg': 'calf_' + s, S + 'Foot': 'foot_' + s, S + 'ToeBase': 'ball_' + s})
    for f, g in (('Thumb', 'thumb'), ('Index', 'index'), ('Middle', 'middle'), ('Ring', 'ring'), ('Pinky', 'pinky')):
        for i in (1, 2, 3): MIX[f'{S}Hand{f}{i}'] = f'{g}_0{i}_{s}'

def load(path):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=path)
    for o in list(bpy.data.objects):
        if o.name.split('.')[0] in ('Cube', 'Light', 'Camera', 'Icosphere'): bpy.data.objects.remove(o)
    arm = next((o for o in bpy.data.objects if o.type == 'ARMATURE'), None); ms = [o for o in bpy.data.objects if o.type == 'MESH']
    return arm, ms
def only(*o):
    bpy.ops.object.select_all(action='DESELECT')
    for x in o: x.select_set(True)
    bpy.context.view_layer.objects.active = o[0]
def flat(arm, ms):
    """Everything on one level with no scale, so the numbers are meters."""
    only(arm, *ms); bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    for x in list(bpy.data.objects):
        if x.type == 'EMPTY': bpy.data.objects.remove(x)
    only(arm, *ms); bpy.ops.object.make_single_user(object=True, obdata=True); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if len(ms) > 1: only(*ms); bpy.ops.object.join()
    m = [o for o in bpy.data.objects if o.type == 'MESH'][0]; return m
def rename(arm, mesh):
    keep = {}
    for b in arm.data.bones:
        n = b.name.split(':')[-1].rsplit('_', 1)[0] if 'mixamo' in b.name.lower() else b.name.rsplit('_', 1)[0] if b.name.rsplit('_', 1)[-1].isdigit() else b.name
        if n in MIX: keep[b.name] = MIX[n]
    return keep
def bake_pose(arm, mesh):
    """The current pose becomes the rest pose."""
    only(mesh)
    for m in list(mesh.modifiers):
        if m.type == 'ARMATURE': bpy.ops.object.modifier_apply(modifier=m.name)
        else: mesh.modifiers.remove(m)
    only(arm); bpy.ops.object.mode_set(mode='POSE'); bpy.ops.pose.armature_apply(selected=False); bpy.ops.object.mode_set(mode='OBJECT')
    m = mesh.modifiers.new('Armature', 'ARMATURE'); m.object = arm; mesh.parent = arm
def aim(arm, bone, child, d):
    """Turns a bone so that it points at a direction in the world."""
    bpy.context.view_layer.update(); p = arm.pose.bones[bone]; a = (arm.matrix_world @ arm.pose.bones[child].head) - (arm.matrix_world @ p.head); q = a.rotation_difference(Vector(d)); M = arm.matrix_world.inverted() @ (Matrix.Translation(arm.matrix_world @ p.head) @ q.to_matrix().to_4x4() @ Matrix.Translation(-(arm.matrix_world @ p.head))) @ arm.matrix_world @ p.matrix; p.matrix = M; bpy.context.view_layer.update()
def tpose(arm):
    for p in arm.pose.bones: p.matrix_basis = Matrix()
    if arm.animation_data: arm.animation_data_clear()
    for s, q in (('l', 1), ('r', -1)):
        aim(arm, 'clavicle_' + s, 'upperarm_' + s, (q, 0, .06)); aim(arm, 'upperarm_' + s, 'lowerarm_' + s, (q, 0, 0)); aim(arm, 'lowerarm_' + s, 'hand_' + s, (q, 0, 0)); aim(arm, 'hand_' + s, ('middle_01_' if 'middle_01_' + s in arm.pose.bones else 'index_01_') + s, (q, 0, 0))
        aim(arm, 'thigh_' + s, 'calf_' + s, (q * .02, -.02, -1)); aim(arm, 'calf_' + s, 'foot_' + s, (q * .01, .03, -1))
def strip(arm, mesh, keep):
    """Drops helper bones and gives what they moved to the nearest real bone."""
    b2 = {b.name: b for b in arm.data.bones}; gi = {g.index: g.name for g in mesh.vertex_groups}; to = {}
    for n, b in b2.items():
        k = b
        while k and k.name not in keep: k = k.parent
        to[n] = keep[k.name] if k else 'pelvis'
    rows = []
    for v in mesh.data.vertices:
        w = {}
        for g in v.groups:
            if g.weight > .001: n = to.get(gi[g.group], 'pelvis'); w[n] = w.get(n, 0) + g.weight
        rows.append(w)
    for g in list(mesh.vertex_groups): mesh.vertex_groups.remove(g)
    gs = {n: mesh.vertex_groups.new(name=n) for n in set(keep.values())}
    for i, w in enumerate(rows):
        s = sum(w.values()) or 1; top = sorted(w.items(), key=lambda q: -q[1])[:4]; s = sum(q[1] for q in top) or 1
        for n, x in top: gs[n].add([i], x / s, 'REPLACE')
        if not top: gs['pelvis'].add([i], 1, 'REPLACE')
    only(arm); bpy.ops.object.mode_set(mode='EDIT'); E = arm.data.edit_bones
    for e in E: e.use_connect = False
    for e in list(E):
        if e.name in keep:
            p = e.parent
            while p and p.name not in keep: p = p.parent
            e.parent = p
    for e in list(E):
        if e.name not in keep: E.remove(e)
    for e in list(E): e.name = 'tmp_' + keep[e.name]
    for e in list(E): e.name = e.name[4:]
    r = E.new('root'); r.head = (0, 0, 0); r.tail = (0, -.1, 0); E['pelvis'].parent = r
    bpy.ops.object.mode_set(mode='OBJECT')
def decimate(o, tris):
    n = sum(len(p.vertices) - 2 for p in o.data.polygons)
    if n > tris: only(o); m = o.modifiers.new('d', 'DECIMATE'); m.ratio = tris / n; o.modifiers.move(len(o.modifiers) - 1, 0); bpy.ops.object.modifier_apply(modifier='d')
def px(im, cap):
    if max(im.size) > cap: im.scale(cap, cap * im.size[1] // im.size[0])
    w, h = im.size; a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(h, w, 4)
def save(a, path, jpg=True):
    h, w = a.shape[:2]; im = bpy.data.images.new('x', w, h, alpha=not jpg); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(a.astype(np.float32).ravel()); im.filepath_raw = path; im.file_format = 'JPEG' if jpg else 'PNG'; im.save(); bpy.data.images.remove(im)
def textures(mesh, name, cap=2048, single=False):
    for i, s in enumerate(mesh.material_slots):
        m = s.material; key = name if single or len(mesh.material_slots) == 1 else f'{name}_{i}'; p = next((x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'), None)
        def up(sock):
            st = [sock]
            while st:
                k = st.pop()
                for l in k.links:
                    if l.from_node.type == 'TEX_IMAGE': return l.from_node.image
                    st += list(l.from_node.inputs)
        c, n, r = up(p.inputs['Base Color']), up(p.inputs['Normal']), up(p.inputs['Roughness'])
        print('  slot', i, m.name, 'color', c and tuple(c.size), 'normal', bool(n), 'rough', bool(r), 'flat', [round(x, 2) for x in p.inputs['Base Color'].default_value], 'alpha', p.inputs['Alpha'].is_linked)
        if c: a = px(c, cap); save(a, f'{OUT}/{key}_color' + ('.png' if p.inputs['Alpha'].is_linked and a[..., 3].min() < .5 else '.jpg'), not (p.inputs['Alpha'].is_linked and a[..., 3].min() < .5))
        if n: save(px(n, cap), f'{OUT}/{key}_normal.jpg')
        if r: a = px(r, cap // 2); q = np.zeros_like(a); q[..., 0] = a[..., 2]; q[..., 1] = 1; q[..., 3] = 1 - a[..., 1]; save(q, f'{OUT}/{key}_mask.png', False)
        m.name = key
def export(name, arm, mesh):
    mesh.name = mesh.data.name = name; arm.name = name + '_Rig'; only(arm, mesh)
    bpy.ops.export_scene.fbx(filepath=f'{OUT}/{name}.fbx', use_selection=True, object_types={'MESH', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', add_leaf_bones=False, use_armature_deform_only=False, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
    print('MADE', name, 'tris', sum(len(p.vertices) - 2 for p in mesh.data.polygons), 'size', [round(x, 2) for x in mesh.dimensions])
def picture(mesh, path):
    sc = bpy.context.scene; dg = bpy.context.evaluated_depsgraph_get(); e = mesh.evaluated_get(dg); P = [e.matrix_world @ Vector(c) for c in e.bound_box]; lo = Vector([min(p[i] for p in P) for i in range(3)]); hi = Vector([max(p[i] for p in P) for i in range(3)]); c = (lo + hi) / 2; r = (hi - lo).length / 2
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.2, .22, .25, 1); l = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SUN')); l.data.energy = 3; l.rotation_euler = (.9, .2, .6); sc.collection.objects.link(l)
    cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; sc.render.engine = 'BLENDER_EEVEE'; sc.render.resolution_x = sc.render.resolution_y = 700; Q = []
    for i, a in enumerate((15, 200)):
        d = Vector((math.sin(math.radians(a)), -math.cos(math.radians(a)), .1)).normalized(); cam.location = c + d * r * 2.6; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); sc.render.filepath = path + f'.{i}.png'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(sc.render.filepath); Q.append(px(im, 4096)); os.remove(sc.render.filepath)
    save(np.concatenate(Q, 1), path, False)

def cloth(name, rings, key, thick=.012):
    """Rings of points (from top to bottom) become a two-sided sheet of cloth."""
    V, F, U = [], [], []; n = len(rings[0])
    for i, r in enumerate(rings):
        for j, p in enumerate(r): V.append(p); U.append((j / (n - 1), 1 - i / (len(rings) - 1)))
    for i in range(len(rings) - 1):
        for j in range(n - 1): a = i * n + j; F.append((a, a + 1, a + n + 1, a + n))
    me = bpy.data.meshes.new(name); me.from_pydata(V, [], F); ul = me.uv_layers.new(name='UVMap')
    for l in me.loops: ul.data[l.index].uv = U[l.vertex_index]
    for p in me.polygons: p.use_smooth = True
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); me.materials.append(bpy.data.materials.new(key)); only(o); s = o.modifiers.new('s', 'SOLIDIFY'); s.thickness = thick; s.offset = 1; bpy.ops.object.modifier_apply(modifier='s'); return o
def nearest_weights(o, body):
    """The cloth follows the skin under it."""
    from mathutils.kdtree import KDTree
    k = KDTree(len(body.data.vertices)); [k.insert(v.co, v.index) for v in body.data.vertices]; k.balance(); names = {g.index: g.name for g in body.vertex_groups}
    for v in o.data.vertices:
        w = {}
        for co, i, d in k.find_n(v.co, 6):
            for g in body.data.vertices[i].groups: w[names[g.group]] = w.get(names[g.group], 0) + g.weight / (d + .02)
        yield v, w

def closeup(mesh):
    for n, c in (('HushMouth', (.02, .002, .003, 1)), ('chrome', (.4, .4, .4, 1)), ('HushThread', (.03, .02, .02, 1)), ('HushTape', (.4, .3, .05, 1))): m = bpy.data.materials[n]; m.use_nodes = True; next(q for q in m.node_tree.nodes if q.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value = c; m.use_backface_culling = True
    sc = bpy.context.scene; w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.25, .25, .27, 1); l = bpy.data.objects.new('s', bpy.data.lights.new('s', 'AREA')); l.data.energy = 12; l.data.size = .3; l.location = (.4, -1, 2.9); l.rotation_euler = (Vector((0, 0, 2.42)) - l.location).to_track_quat('-Z', 'Y').to_euler(); sc.collection.objects.link(l)
    cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 60; sc.render.engine = 'BLENDER_EEVEE'; sc.render.resolution_x = sc.render.resolution_y = 700; Q = []
    for a, k, far in ((0, 0, .75), (0, 1, .75), (35, 1, .75), (20, 0, 1.7), (160, 0, 1.7)):
        mesh.data.shape_keys.key_blocks['Scream'].value = k; c = Vector((0, -.05, 2.43)); d = Vector((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); cam.location = c + d * far; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); sc.render.filepath = A + '/out/x.png'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(sc.render.filepath); Q.append(px(im, 4096)); os.remove(sc.render.filepath)
    save(np.concatenate(Q, 1), A + '/out/preview_Mouth.png', False)
def mouth(mesh):
    """Cuts his stitched mouth open and adds what is behind it. It stays shut until the shape 'Scream' is turned up."""
    import bmesh; ZM, XM, HALF = 2.400, .008, .060; rng = np.random.default_rng(9)
    me = mesh.data; dark = len(me.materials); me.materials.append(bpy.data.materials.new('HushMouth')); me.materials.append(bpy.data.materials.new('chrome')); me.materials.append(bpy.data.materials.new('HushThread'))
    bm = bmesh.new(); bm.from_mesh(me); dl = bm.verts.layers.deform.verify(); hg = mesh.vertex_groups['head'].index; uv = bm.loops.layers.uv.active
    face = lambda f: f.material_index == 0 and f.calc_center_median().y < -.02 and abs(f.calc_center_median().x - XM) < .1 and abs(f.calc_center_median().z - ZM) < .06
    fs = [f for f in bm.faces if face(f)]; bmesh.ops.subdivide_edges(bm, edges=list({e for f in fs for e in f.edges}), cuts=1, use_grid_fill=True)
    for off in (XM - HALF, XM + HALF):
        fs = [f for f in bm.faces if face(f)]; bmesh.ops.bisect_plane(bm, geom=fs + list({e for f in fs for e in f.edges}) + list({v for f in fs for v in f.verts}), dist=.0004, plane_co=(off, 0, 0), plane_no=(1, 0, 0))
    fs = [f for f in bm.faces if face(f)]; bmesh.ops.bisect_plane(bm, geom=fs + list({e for f in fs for e in f.edges}) + list({v for f in fs for v in f.verts}), dist=.0004, plane_co=(0, 0, ZM), plane_no=(0, 0, 1))
    cut = [e for e in bm.edges if all(abs(v.co.z - ZM) < .0006 and v.co.y < -.02 and abs(v.co.x - XM) < HALF + .0006 for v in e.verts)]; print('  mouth edges', len(cut)); old = set(bm.edges)
    bmesh.ops.split_edges(bm, edges=cut); lips = [e for e in bm.edges if e.is_boundary and all(abs(v.co.z - ZM) < .0006 and v.co.y < -.02 and abs(v.co.x - XM) < HALF + .0006 for v in e.verts)]; print('  lip edges', len(lips))
    kind = {}  # vertex -> (upper or lower lip, how deep)
    for e in lips:
        up = e.link_faces[0].calc_center_median().z > ZM
        for v in e.verts:
            if abs(v.co.x - XM) < HALF - .002: kind[v] = (1 if up else -1, 0)
            else: kind.setdefault(v, (0, 0))
    ring = lips; done = dict(kind)
    for step, (back, shrink) in enumerate(((.010, .97), (.030, .85), (.035, .55))):
        r = bmesh.ops.extrude_edge_only(bm, edges=ring); nv = [g for g in r['geom'] if isinstance(g, bmesh.types.BMVert)]; ns = set(nv); ring = [e for e in {e for v in nv for e in v.link_edges} if e.is_boundary and all(v in ns for v in e.verts)]
        for f in [g for g in r['geom'] if isinstance(g, bmesh.types.BMFace)]: f.material_index = dark; f.smooth = True
        for v in nv:
            src = next((o for e in v.link_edges for o in [e.other_vert(v)] if o in done and o not in nv), None); done[v] = (done[src][0] if src else 0, step + 1); v.co.y += back; v.co.x = XM + (v.co.x - XM) * shrink
            v[dl].clear(); v[dl][hg] = 1.0
    back = [v for v in {v for e in ring for v in e.verts}]; mid = bm.verts.new(sum((v.co for v in back), Vector()) / len(back) + Vector((0, .004, 0))); done[mid] = (-1, 3); mid[dl][hg] = 1.0
    for e in ring: f = bm.faces.new((e.verts[0], e.verts[1], mid)); f.material_index = dark
    print('  throat edges', len(ring))
    for f in bm.faces:
        if any(e in ring for e in f.edges) and f.material_index == 0 and all(v in done for v in f.verts): f.material_index = dark
    # Pins instead of teeth.
    front = sorted([(v.co.x, v.co.y) for v, (k, d) in done.items() if d == 0]); fx = [p[0] for p in front]; fy = [p[1] for p in front]
    def skin_y(x): return float(np.interp(x, fx, fy))
    tooth = {}
    def spike(base, tip, r, mat, n=6):
        d = (tip - base).normalized(); a = d.orthogonal().normalized(); b = d.cross(a); vs = [bm.verts.new(base + (a * math.cos(q * 2 * math.pi / n) + b * math.sin(q * 2 * math.pi / n)) * r) for q in range(n)]; t = bm.verts.new(tip); fc = [bm.faces.new((vs[q], vs[(q + 1) % n], t)) for q in range(n)]
        for f in fc: f.material_index = mat; f.smooth = True
        return vs, t
    for up in (1, -1):
        for row, (cnt, dep) in enumerate(((15, .015), (11, .026))):
            for i in range(cnt):
                x = XM + (i / (cnt - 1) * 2 - 1) * (HALF - .007 - row * .008) + rng.uniform(-.0015, .0015); long = (.030 if row == 0 else .038) * (1 - .55 * ((x - XM) / HALF) ** 2) * rng.uniform(.65, 1.15); b = Vector((x, skin_y(x) + dep, ZM + up * .006)); t = b + Vector((rng.uniform(-.005, .005), rng.uniform(-.002, .008), -up * long)); vs, tv = spike(b, t, .0013, dark + 1)
                for v in vs + [tv]: tooth[v] = (up, x); v[dl][hg] = 1.0
    # Threads that are stretched across the open mouth.
    thread = {}
    for i, x in enumerate((-.043, -.026, -.006, .017, .034, .047)):
        x0 = XM + x; x1 = x0 + rng.uniform(-.012, .012); rows = []
        for k in range(7):
            t = k / 6; px_ = x0 + (x1 - x0) * t; c = Vector((px_, skin_y(px_) + .013 + .004 * math.sin(t * math.pi), ZM)); r = .0011; rows.append([bm.verts.new(c + Vector((math.cos(q * 2 * math.pi / 5) * r, math.sin(q * 2 * math.pi / 5) * r, 0))) for q in range(5)])
            for v in rows[-1]: thread[v] = t; v[dl][hg] = 1.0
        for k in range(6):
            for q in range(5): f = bm.faces.new((rows[k][q], rows[k][(q + 1) % 5], rows[k + 1][(q + 1) % 5], rows[k + 1][q])); f.material_index = dark + 2; f.smooth = True
    bm.verts.index_update(); D, U = .078, .014
    def low(x): return math.sqrt(max(0, 1 - ((x - XM) / HALF) ** 2))
    move = {}
    for v in bm.verts:
        c = v.co; m = None
        if v in thread: t = thread[v]; m = Vector((0, .004, U * low(c.x) * (1 - t) - D * low(c.x) * t))
        elif v in tooth: up, x = tooth[v]; m = Vector((0, 0, U * low(x))) if up > 0 else Vector((0, .008, -D * low(x)))
        elif v in done:
            k, d = done[v]; q = (1, 1, .9, .55)[d]; m = Vector((0, .008 * (k < 0), (U if k > 0 else -D if k < 0 else 0) * low(XM + (c.x - XM)) * q))
        else:
            if not any(g == hg or mesh.vertex_groups[g].name == 'neck_01' for g in v[dl].keys()): continue
            if c.y > .06 or abs(c.x) > .13: continue
            f = max(0, min(1, (.06 - c.y) / .11)); f = f * f * (3 - 2 * f)
            if c.z < ZM:
                t = min(1, (ZM - c.z) / .05); wide = max(0, 1 - (max(0, abs(c.x - XM) - .035) / .075) ** 2); g = low(c.x) * (1 - t) + wide * t; fade = max(0, min(1, (c.z - 2.21) / .11)); m = Vector((0, .008 * t, -D * g * f * fade))
            elif c.z < ZM + .07: t = 1 - (c.z - ZM) / .07; m = Vector((0, 0, U * low(c.x) * t * f))
        if m is not None and m.length > .0002: move[v.index] = m
    bmesh.ops.recalc_face_normals(bm, faces=[f for f in bm.faces if f.material_index >= dark]); bm.to_mesh(me); bm.free(); mesh.shape_key_add(name='Basis', from_mix=False); k = mesh.shape_key_add(name='Scream', from_mix=False); k.value = 0
    for i, m in move.items(): k.data[i].co = me.vertices[i].co + m
    print('  mouth moves', len(move), 'points')

def hush():
    arm, ms = load(A + '/../skf/hush.glb'); mesh = flat(arm, ms); keep = rename(arm, mesh)
    strip(arm, mesh, keep); 
    tpose(arm); bake_pose(arm, mesh)
    # Taller and wrong: long shins and forearms, a small head on a long neck.
    P = arm.pose.bones
    for s in 'lr':
        for b, k in (('thigh_', 1.10), ('calf_', 1.16), ('upperarm_', 1.10), ('lowerarm_', 1.28)): P[b + s].scale = (1, k, 1)
        P['hand_' + s].scale = (1.18, 1.18 / 1.0, 1.18)
    for b in arm.data.bones: b.inherit_scale = 'NONE'
    P['neck_01'].scale = (.92, 1.35, .92); P['spine_02'].scale = (.97, 1.08, .97)
    bpy.context.view_layer.update(); bake_pose(arm, mesh)
    only(arm, mesh); lo = min(v.co.z for v in mesh.data.vertices); c = arm.data.bones["pelvis"].head_local; arm.location = (-c.x, -c.y, -lo); mesh.parent = None; mesh.location = (-c.x, -c.y, -lo); only(arm, mesh); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); mesh.parent = arm
    B = {b.name: b.head_local.copy() for b in arm.data.bones}; print({k: [round(x, 2) for x in B[k]] for k in ('pelvis', 'spine_03', 'head', 'hand_l', 'calf_l', 'foot_l')})
    decimate(mesh, 26000); textures(mesh, 'Hush')
    # The foreman's leather apron, down to the shins, and a strap round the neck.
    from mathutils.bvhtree import BVHTree
    dg = bpy.context.evaluated_depsgraph_get(); bvh = BVHTree.FromObject(mesh, dg); rings = []; top = B['spine_03'].z + .06; hem = B['calf_l'].z * .62; N = 19; M = 26
    rng = np.random.default_rng(4); jag = rng.uniform(-.05, .05, N)
    for i in range(M):
        t = i / (M - 1); z = top + (hem - top) * t; r = []; chest = max(0, 1 - t * 4.2); half = math.radians(26 + 60 * min(1, (t / .3) ** 1.6)) if t < .3 else math.radians(86)
        for j in range(N):
            a = half * (j / (N - 1) * 2 - 1); d = Vector((math.sin(a), -math.cos(a), 0)); zz = z + (jag[j] if i == M - 1 else jag[j] * .3 if i == M - 2 else 0); o = Vector((0, B['pelvis'].y if z < B['pelvis'].z else B['spine_02'].y, zz)); far = o + d * 1.2; hit = bvh.ray_cast(far, -d, 1.2)
            R = (hit[0] - o).length if hit[0] else .1; base = .22 + .05 * t; fold = .012 * math.sin(j * 2.1 + i * .22) * (0 if t < .35 else (t - .35) * 2.6); r.append((o + d * (max(R + .018, base * (.95 if t > .42 else 0)) + fold), ))
        rings.append([tuple(q[0]) for q in r])
    # Smooth the sheet so that it hangs instead of shrink-wrapping.
    Q = np.array(rings, np.float32)
    for _ in range(3): K = Q.copy(); K[1:-1] = (Q[:-2] + Q[1:-1] * 2 + Q[2:]) / 4; K[:, 1:-1] = (K[:, :-2] + K[:, 1:-1] * 2 + K[:, 2:]) / 4; K[..., 1] = np.minimum(K[..., 1], Q[..., 1] + .004) if False else K[..., 1]; Q = K
    Q[..., 1] -= .012
    ap = cloth('apron', Q.tolist(), 'HushApron'); W = {}
    for v, w in nearest_weights(ap, mesh):
        z = v.co.z; hip = B['pelvis'].z
        if z < hip:
            k = min(1, (hip - z) / (hip - hem)); side = .5 + .5 * max(-1, min(1, v.co.x / .13)); W[v.index] = {'pelvis': 1 - .75 * k, 'thigh_l': .75 * k * side, 'thigh_r': .75 * k * (1 - side)}
        else: W[v.index] = {n: x for n, x in w.items() if n.startswith(('spine', 'pelvis'))} or {'spine_03': 1}
    gs = {}
    for i, w in W.items():
        s = sum(w.values())
        for n, x in w.items(): gs.setdefault(n, ap.vertex_groups.new(name=n) if n not in ap.vertex_groups else ap.vertex_groups[n]).add([i], x / s, 'REPLACE')
    # Neck strap and a measuring tape hanging over the shoulders.
    def strip_mesh(pts, wdt, key, bone):
        V, F, U = [], [], []; pts = [Vector(p) for p in pts]; L = 0
        for i, p in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized(); out = Vector((p.x, p.y - B['neck_01'].y, 0)); out = out.normalized() if out.length > .01 else Vector((0, -1, 0)); s = d.cross(out).normalized() * wdt / 2; L += (p - pts[i - 1]).length if i else 0; V += [p - s, p + s]; U += [(0, L * 4), (1, L * 4)]
        for i in range(len(pts) - 1): F.append((i * 2, i * 2 + 1, i * 2 + 3, i * 2 + 2))
        me = bpy.data.meshes.new('st'); me.from_pydata([tuple(v) for v in V], [], F); ul = me.uv_layers.new(name='UVMap')
        for l in me.loops: ul.data[l.index].uv = U[l.vertex_index]
        o = bpy.data.objects.new('st', me); bpy.context.scene.collection.objects.link(o); me.materials.append(bpy.data.materials.get(key) or bpy.data.materials.new(key)); only(o); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = .005; bpy.ops.object.modifier_apply(modifier='s'); o.vertex_groups.new(name=bone).add(list(range(len(o.data.vertices))), 1, 'REPLACE'); return o
    # Both lie on the skin: a smooth line through a few points, each pulled to the nearest place on the body.
    def lie(guide, n, lift):
        G = [Vector(p) for p in guide]; G = [G[0] * 2 - G[1]] + G + [G[-1] * 2 - G[-2]]; out = []
        for i in range(n):
            u = i / (n - 1) * (len(G) - 3); k = min(int(u), len(G) - 4); t = u - k; p0, p1, p2, p3 = G[k:k + 4]; out.append((p1 * 2 + (p2 - p0) * t + (p0 * 2 - p1 * 5 + p2 * 4 - p3) * t * t + (p1 * 3 - p0 - p2 * 3 + p3) * t ** 3) * .5)
        for _ in range(3):
            q = []
            for p in out: co, no, i, d = bvh.find_nearest(p); q.append(co + no * lift)
            out = [q[0]] + [(q[i - 1] + q[i] * 2 + q[i + 1]) / 4 for i in range(1, n - 1)] + [q[-1]]
        res = []
        for p in out: co, no, i, d = bvh.find_nearest(p); h = (p - co).dot(no); res.append(p + no * max(0, lift - h))
        return res
    def follow(o):
        W = {v.index: w for v, w in nearest_weights(o, mesh)}; o.vertex_groups.clear()
        for i, w in W.items():
            w = {n: x for n, x in w.items() if x > .02} or {'spine_03': 1}; t = sum(w.values())
            for n, x in w.items(): (o.vertex_groups.get(n) or o.vertex_groups.new(name=n)).add([i], x / t, 'REPLACE')
        return o
    nz = B['neck_01'].z; ny = B['neck_01'].y; extra = []; tl = Vector(Q[0][1].tolist()); tr = Vector(Q[0][-2].tolist())
    for e in (tl, tr):
        q = -1 if e.x < 0 else 1; extra.append(follow(strip_mesh(lie([e + Vector((0, 0, -.02)), (q * .1, ny - .13, nz - .09), (q * .085, ny - .02, nz + .01), (q * .05, ny + .06, nz + .03), (0, ny + .1, nz + .03)], 22, .008), .035, 'HushApron', 'spine_03')))
    extra.append(follow(strip_mesh(lie([(-.13, ny - .2, nz - .52), (-.125, ny - .2, nz - .28), (-.115, ny - .12, nz - .07), (-.085, ny, nz + .02), (0, ny + .1, nz + .05), (.085, ny, nz + .02), (.115, ny - .12, nz - .07), (.12, ny - .2, nz - .24), (.125, ny - .2, nz - .4)], 48, .017), .022, 'HushTape', 'spine_03')))
    only(mesh, ap, *extra); bpy.ops.object.join(); mesh.parent = arm; mouth(mesh)
    export('Hush', arm, mesh); closeup(mesh)

def worker():
    arm, ms = load(A + '/../skf/worker.glb'); print([b.name for b in arm.data.bones][:12]); mesh = flat(arm, ms); keep = rename(arm, mesh); print('bones', len(keep)); strip(arm, mesh, keep); tpose(arm); bake_pose(arm, mesh)
    lo = min(v.co.z for v in mesh.data.vertices); c = arm.data.bones["pelvis"].head_local; mesh.parent = None; arm.location = mesh.location = (-c.x, -c.y, -lo); only(arm, mesh); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); mesh.parent = arm
    decimate(mesh, 20000); textures(mesh, 'Person', 1024); export('Person', arm, mesh); picture(mesh, A + '/out/preview_Person.png')
for fn in (hush, worker):
    if not want or fn.__name__ in want: fn()
