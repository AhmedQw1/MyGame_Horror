# Iron letters for the arch over the tunnel, one meter tall, cut from plate. blender -b --factory-startup -P letters.py -- <out>
import bpy, sys, math, os
out = sys.argv[sys.argv.index('--') + 1]; os.makedirs(out, exist_ok=True); font = bpy.data.fonts.load('C:/Windows/Fonts/ROCKB.TTF')
for name, ch in (('H', 'H'), ('O', 'O'), ('L', 'L'), ('W', 'W'), ('S', 'S'), ('N', 'N'), ('And', '&')):
    bpy.ops.object.select_all(action='DESELECT'); cu = bpy.data.curves.new(name, 'FONT'); cu.body = ch; cu.font = font; cu.size = 1.42; cu.resolution_u = 4; cu.extrude = .032; cu.bevel_depth = .007; cu.bevel_resolution = 0; cu.align_x = 'CENTER'
    o = bpy.data.objects.new('Letter_' + name, cu); bpy.context.collection.objects.link(o); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.convert(target='MESH'); o = bpy.context.view_layer.objects.active; me = o.data
    zs = [v.co.y for v in me.vertices]; xs = [v.co.x for v in me.vertices]; k = 1 / (max(zs) - min(zs)); cy = (max(zs) + min(zs)) / 2; cx = (max(xs) + min(xs)) / 2
    for v in me.vertices: v.co = ((v.co.x - cx) * k, -v.co.z, (v.co.y - cy) * k)
    me.flip_normals() if me.polygons[0].normal.y * 0 else None
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.remove_doubles(threshold=.0005); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT')
    uv = me.uv_layers.active or me.uv_layers.new(name='uv')
    for p in me.polygons:
        n = p.normal; a = max(range(3), key=lambda i: abs(n[i]))
        for li in p.loop_indices: c = me.vertices[me.loops[li].vertex_index].co; uv.data[li].uv = (c.x, c.z) if a == 1 else (c.y, c.z) if a == 0 else (c.x, c.y)
    m = bpy.data.materials.get('iron') or bpy.data.materials.new('iron'); me.materials.clear(); me.materials.append(m); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(35)); print('OUT', o.name, sum(len(p.vertices) - 2 for p in me.polygons), 'wide %.3f' % (o.dimensions.x))
    bpy.ops.export_scene.fbx(filepath=f'{out}/Letter_{name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
