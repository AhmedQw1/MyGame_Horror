# The newspaper mannequin in several poses, and the first-person arms.
import bpy, sys, os, math
import numpy as np
from mathutils import Vector, Matrix
A = os.path.dirname(os.path.abspath(__file__)); sys.argv = sys.argv[:sys.argv.index('--') + 1] + ['none'] + sys.argv[sys.argv.index('--') + 1:]
exec(open(A + '/people.py').read().split('def cloth(')[0]); job = sys.argv[sys.argv.index('--') + 2:]
def mannequin():
    arm, ms = load(A + '/../skf/mannequin.glb'); only(*ms); bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM'); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); bpy.ops.object.join(); high = bpy.context.view_layer.objects.active
    for o in list(bpy.data.objects):
        if o != high: bpy.data.objects.remove(o)
    P = np.empty(len(high.data.vertices) * 3, np.float32); high.data.vertices.foreach_get('co', P); P = P.reshape(-1, 3); print('high', len(P), P.min(0), P.max(0))
    # Where the limbs are, from slices.
    for z in (.05, .3, .5, .7, .85, .95, 1.05, 1.15, 1.25, 1.35, 1.42, 1.48, 1.55, 1.65):
        s = P[np.abs(P[:, 2] - z) < .012]; print(z, 'x', round(float(s[:, 0].min()), 3), round(float(s[:, 0].max()), 3), 'y', round(float(s[:, 1].min()), 3), round(float(s[:, 1].max()), 3), 'far arm y', round(float(s[s[:, 0] > s[:, 0].max() - .04][:, 1].mean()), 3))
    # Weld the scan's cut edges, then thin it out. The first layout of the picture stays.
    only(high); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.remove_doubles(threshold=.00005); bpy.ops.object.mode_set(mode='OBJECT')
    low = high.copy(); low.data = high.data.copy(); bpy.context.collection.objects.link(low); decimate(low, 11000); src = next(n.image for n in high.material_slots[0].material.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image); low.data.materials.clear()
    for p in low.data.polygons: p.use_smooth = True
    m = bpy.data.materials.new('Mannequin'); m.use_nodes = True; low.data.materials.append(m); node = m.node_tree.nodes.new('ShaderNodeTexImage'); m.node_tree.nodes.active = node
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 1; sc.render.bake.margin = 8; sc.render.bake.use_pass_direct = sc.render.bake.use_pass_indirect = False
    for s in high.material_slots:
        nt = s.material.node_tree; b = next((x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED'), None); o = next(x for x in nt.nodes if x.type == 'OUTPUT_MATERIAL')
        if b:
            print('high material', s.material.name, 'metal', b.inputs['Metallic'].default_value, b.inputs['Metallic'].is_linked, 'color linked', b.inputs['Base Color'].is_linked)
            b.inputs['Emission Strength'].default_value = 1
            for l in list(b.inputs['Emission Color'].links): nt.links.remove(l)
            if b.inputs['Base Color'].is_linked: nt.links.new(b.inputs['Base Color'].links[0].from_socket, b.inputs['Emission Color'])
            else: b.inputs['Emission Color'].default_value = b.inputs['Base Color'].default_value
    for kind, nm in (('NORMAL', 'normal'),):
        im = bpy.data.images.new(nm, 2048, 2048); im.colorspace_settings.name = 'sRGB' if nm == 'color' else 'Non-Color'; node.image = im; only(high, low); bpy.context.view_layer.objects.active = low
        bpy.ops.object.bake(type=kind, use_selected_to_active=True, cage_extrusion=.02, max_ray_distance=.05, margin=8); save(px(im, 2048), f'{OUT}/Mannequin_{nm}.jpg')
    q = px(src, 2048); q[..., 3] = 1; save(q, f'{OUT}/Mannequin_color.jpg'); node.image = bpy.data.images.load(f'{OUT}/Mannequin_color.jpg'); node.image.pack(); m.node_tree.links.new(node.outputs[0], next(x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED').inputs['Base Color'])
    bpy.data.objects.remove(high); low.name = 'Mannequin'; bpy.ops.wm.save_as_mainfile(filepath=A + '/out/mannequin.blend')
def poses():
    bpy.ops.wm.open_mainfile(filepath=A + '/out/mannequin.blend'); low = bpy.data.objects['Mannequin']; low.data.transform(Matrix.Rotation(math.pi, 4, 'Z')); low.data.update()
    ad = bpy.data.armatures.new('R'); rig = bpy.data.objects.new('R', ad); bpy.context.collection.objects.link(rig); only(rig); bpy.ops.object.mode_set(mode='EDIT')
    L = eval(open(A + '/mannequin_joints.txt').read()); par = {}
    for n, (h, t, p) in L.items():
        for s, q in ((('.l', 1), ('.r', -1)) if n[0] == '*' else (('', 1),)):
            e = ad.edit_bones.new(n.strip('*') + s); hh, tt = (L[n][3], L[n][4]) if q < 0 and len(L[n]) > 3 else (h, t); e.head = Vector((hh[0] * (q if len(L[n]) < 4 else 1), hh[1], hh[2])); e.tail = Vector((tt[0] * (q if len(L[n]) < 4 else 1), tt[1], tt[2])); par[e.name] = (p.strip('*') + s) if p and p[0] == '*' else p
    for c, p in par.items():
        if p: ad.edit_bones[c].parent = ad.edit_bones[p]
    bpy.ops.object.mode_set(mode='OBJECT'); V = np.empty(len(low.data.vertices) * 3, np.float32); low.data.vertices.foreach_get('co', V); V = V.reshape(-1, 3); low.vertex_groups.clear()
    RAD = dict(pelvis=.13, spine=.11, chest=.13, head=.085, upper=.04, lower=.034, hand=.04, thigh=.07, shin=.045, foot=.045); N = [b.name for b in ad.bones]; D = np.empty((len(V), len(N)), np.float32)
    for i, b in enumerate(ad.bones):
        h, t = np.array(b.head_local), np.array(b.tail_local); d = t - h; u = np.clip(((V - h) @ d) / (d @ d), 0, 1); D[:, i] = np.linalg.norm(V - (h + u[:, None] * d), axis=1) / RAD[b.name.split('.')[0]]
        if b.name[-2:] in ('.l', '.r'): D[:, i] += 9 * ((V[:, 0] * (1 if b.name.endswith('.l') else -1)) < -.004)
    W = np.exp(-(D - D.min(1, keepdims=True)) * 9); W[W < .04] = 0; W /= W.sum(1, keepdims=True)
    for i, n in enumerate(N):
        g = low.vertex_groups.new(name=n)
        for k in np.nonzero(W[:, i])[0]: g.add([int(k)], float(W[k, i]), 'REPLACE')
    md = low.modifiers.new('Armature', 'ARMATURE'); md.object = rig
    un = sum(1 for v in low.data.vertices if not v.groups); print('no weight', un)
    Z = {'stand': {}, 'reach': {'upper.l': (0, -80, 10), 'upper.r': (0, -86, -12), 'lower.l': (0, -12, 0), 'head': (0, 0, 14), 'thigh.l': (0, -10, 0), 'thigh.r': (0, 12, 0)},
         'twist': {'chest': (0, 0, 24), 'head': (0, 8, 48), 'upper.r': (0, -24, 0), 'lower.r': (0, -92, 0), 'lower.l': (0, -18, 0)}, 'bow': {'spine': (0, 30, 0), 'chest': (0, 24, 0), 'head': (0, -40, 0), 'upper.l': (0, -26, 0), 'upper.r': (0, -20, 0), 'thigh.l': (0, 4, 0)},
         'cover': {'upper.l': (0, -62, -24), 'lower.l': (0, -128, 0), 'upper.r': (0, -58, 22), 'lower.r': (0, -132, 0), 'head': (0, 16, 0)}, 'step': {'thigh.l': (0, -34, 0), 'shin.l': (0, 24, 0), 'thigh.r': (0, 24, 0), 'shin.r': (0, 12, 0), 'upper.r': (0, -96, 0), 'upper.l': (0, 20, 0), 'spine': (0, 10, 0), 'head': (0, -6, -22)},
         'grab': {'upper.l': (0, -104, 34), 'upper.r': (0, -98, -30), 'lower.l': (0, -34, 0), 'lower.r': (0, -40, 0), 'spine': (0, 16, 0), 'head': (22, -4, 0), 'thigh.l': (0, -22, 0), 'shin.l': (0, 14, 0), 'thigh.r': (0, 16, 0)}}
    objs = []
    for k, (name, R) in enumerate(Z.items()):
        for p in rig.pose.bones: p.matrix_basis = Matrix()
        bpy.context.view_layer.update()
        for b, (roll, pitch, yaw) in R.items():
            p = rig.pose.bones[b]; h = p.head.copy(); M = Matrix.Translation(h) @ Matrix.Rotation(math.radians(yaw), 4, 'Z') @ Matrix.Rotation(math.radians(pitch), 4, 'X') @ Matrix.Rotation(math.radians(roll), 4, 'Y') @ Matrix.Translation(-h); p.matrix = M @ p.matrix; bpy.context.view_layer.update()
        dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(low.evaluated_get(dg)); o = bpy.data.objects.new('Mannequin_' + name, me); bpy.context.collection.objects.link(o); lo = min(v.co.z for v in me.vertices); me.transform(Matrix.Translation((0, 0, -lo))); objs.append(o); only(o)
        bpy.ops.export_scene.fbx(filepath=f'{OUT}/{o.name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False); o.location.x = k * 1.1
    low.hide_render = True; only(*objs[1:], objs[0]); bpy.ops.object.join(); picture(bpy.context.view_layer.objects.active, A + '/out/preview_Mannequin.png')
def arms():
    arm, ms = load(A + '/../skf/arms2.glb'); mesh = flat(arm, ms); only(arm); bpy.ops.object.mode_set(mode='EDIT')
    for e in list(arm.data.edit_bones):
        if '_end' in e.name: arm.data.edit_bones.remove(e)
        else: e.name = e.name.rsplit('_', 1)[0].replace('.', '_') if e.name != '_rootJoint' else 'root'
    bpy.ops.object.mode_set(mode='OBJECT')
    for g in list(mesh.vertex_groups):
        n = g.name.rsplit('_', 1)[0].replace('.', '_'); 
        if n not in mesh.vertex_groups: g.name = n
    K = 1.75; h = arm.data.bones['upper_arm_L'].head_local.copy()
    def put(p): q = 1 if p.x > 0 else -1; return Vector((q * (.17 + (abs(p.x) - h.x) * K), (p.y - h.y) * K, 1.42 + (p.z - h.z) * K))
    for v in mesh.data.vertices: v.co = put(v.co)
    only(arm); bpy.ops.object.mode_set(mode='EDIT')
    for e in arm.data.edit_bones:
        e.use_connect = False
    for e in arm.data.edit_bones:
        if e.name != 'root': a, b = put(e.head), put(e.tail); e.head = a; e.tail = b
        else: e.head = (0, 0, 0); e.tail = (0, 0, .1)
    bpy.ops.object.mode_set(mode='OBJECT'); mesh.data.update()
    for n in ('upper_arm_L', 'forearm_L', 'hand_L', 'f_middle_03_L', 'thumb_03_L', 'hand_R'): print(n, [round(x, 3) for x in arm.data.bones[n].head_local])
    # The left arm comes without weights. It is a mirror of the right one, so it gets the same ones.
    from mathutils.kdtree import KDTree
    nm = {g.index: g.name for g in mesh.vertex_groups}; real = lambda v: any(g.weight > 0 and nm[g.group] in arm.data.bones for g in v.groups); print(sorted(n for n in nm.values() if n not in arm.data.bones)[:8]); done = [v for v in mesh.data.vertices if real(v)]; bare = [v for v in mesh.data.vertices if not real(v)]; print('bare', len(bare), 'groups', len(nm)); kd = KDTree(len(done)); [kd.insert(v.co, v.index) for v in done]; kd.balance(); far = 0
    for v in bare:
        co, i, d = kd.find(Vector((-v.co.x, v.co.y, v.co.z))); far = max(far, d)
        for g in mesh.data.vertices[i].groups:
            n = nm[g.group]; n = n[:-2] + ('_L' if n.endswith('_R') else '_R'); (mesh.vertex_groups.get(n) or mesh.vertex_groups.new(name=n)).add([v.index], g.weight, 'REPLACE')
    print('mirrored, farthest', round(far, 4))
    textures(mesh, 'Arms', 2048); export('Arms', arm, mesh); picture(mesh, A + '/out/preview_Arms.png')
for j in job: globals()[j]()
