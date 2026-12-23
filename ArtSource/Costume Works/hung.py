# Still versions of the suits: hanging limp from a hook, and heads on their own.
import bpy, bmesh, sys, os, math
from mathutils import Vector, Matrix
A = os.path.dirname(os.path.abspath(__file__)); sys.argv = sys.argv[:sys.argv.index('--') + 1] + ['none']; exec(open(A + '/people.py').read().split('def cloth(')[0]); pics = []
def out(o, name):
    o.name = o.data.name = name; only(o); bpy.ops.export_scene.fbx(filepath=f'{OUT}/{name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False); print('MADE', name, sum(len(p.vertices) - 2 for p in o.data.polygons), [round(x, 2) for x in o.dimensions], [m.name for m in o.data.materials])
for n in ('SuitGrin', 'SuitRabbit', 'SuitGoat'):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{OUT}/{n}.fbx'); rig = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); low = next(o for o in bpy.data.objects if o.type == 'MESH')
    def turn(b, rx, ry, rz):
        p = rig.pose.bones[b]; W = rig.matrix_world; h = W @ p.head; M = Matrix.Translation(h) @ Matrix.Rotation(math.radians(rz), 4, 'Z') @ Matrix.Rotation(math.radians(ry), 4, 'Y') @ Matrix.Rotation(math.radians(rx), 4, 'X') @ Matrix.Translation(-h); p.matrix = W.inverted() @ M @ W @ p.matrix; bpy.context.view_layer.update()
    # Left is +x. Arms fall down, the head drops onto the chest, the feet point at the floor.
    for s, q in (('l', 1), ('r', -1)): turn('clavicle_' + s, 0, 14 * q, 0); turn('upperarm_' + s, 0, 58 * q, 0); turn('lowerarm_' + s, -9, 6 * q, 0); turn('hand_' + s, -8, 6 * q, 0); turn('thigh_' + s, 3, 2 * q, 0); turn('calf_' + s, 5, 0, 0); turn('foot_' + s, 42, 0, 0)
    turn('spine_02', 6, 0, 0); turn('neck_01', 14, 0, 0); turn('head', 20, 0, 7)
    me = bpy.data.meshes.new_from_object(low.evaluated_get(bpy.context.evaluated_depsgraph_get())); me.transform(low.matrix_world); hung = bpy.data.objects.new('h', me); bpy.context.collection.objects.link(hung); decimate(hung, 5200); out(hung, n + '_Hung')
    # The head, cut off at the neck, with a dark inside.
    hd = low.copy(); hd.data = low.data.copy(); bpy.context.collection.objects.link(hd); hd.modifiers.clear(); hd.parent = None; hd.data.transform(low.matrix_world); hd.matrix_world = Matrix(); cut = 1.565; gi = {g.name: g.index for g in low.vertex_groups}
    bm = bmesh.new(); bm.from_mesh(hd.data); bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, cut), plane_no=(0, 0, 1), clear_inner=True); far = [v for v in bm.verts if abs(v.co.x) > .5 or v.co.z < cut - .001]; bmesh.ops.delete(bm, geom=far, context='VERTS'); bmesh.ops.contextual_create(bm, geom=[e for e in bm.edges if e.is_boundary]); bm.to_mesh(hd.data); hd.vertex_groups.clear(); out(hd, n + '_Head')
    for o in (hung, hd): 
        for m in o.data.materials:
            m.use_nodes = True; t = m.node_tree.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(f'{OUT}/{n}_color.jpg', check_existing=True); b = next(x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'); m.node_tree.links.new(t.outputs[0], b.inputs['Base Color'])
    low.hide_render = True; hd.location.x = 1.1; only(hung, hd); bpy.ops.object.join(); picture(hung, A + f'/out/ph_{n}.png'); pics.append(n)
