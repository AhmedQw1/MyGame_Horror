# Splits the photographed plant and rock sets into single pieces that stand on their own zero point.
import bpy, bmesh, sys
from mathutils import Vector, Matrix
R = "work/road/out/"
SETS = {'grass_medium_01': ('Grass', .06, 4), 'grass_medium_02': ('Tuft', .05, 2), 'shrub_01': ('Herb', .05, 3), 'shrub_02': ('Shrub', .12, 3), 'shrub_03': ('Weed', .05, 3), 'shrub_04': ('Sprig', .03, 2), 'fern_02': ('Fern', .05, 2), 'rock_moss_set_01': ('RockA', .02, 5), 'rock_moss_set_02': ('RockB', .02, 4), 'dry_branches_medium_01': ('Twigs', .1, 1)}
for name, (short, gap, most) in SETS.items():
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=R + 'Props/' + name + '.fbx'); objs = [o for o in bpy.data.objects if o.type == 'MESH']
    for o in objs: m = o.matrix_world.copy(); o.parent = None; o.data.transform(m); o.matrix_world = Matrix()
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in objs]; bpy.context.view_layer.objects.active = objs[0]
    if len(objs) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; bm = bmesh.new(); bm.from_mesh(o.data); bm.verts.ensure_lookup_table(); left = set(bm.verts); boxes = []
    dup = {}
    for v in bm.verts: dup.setdefault(tuple(round(c, 4) for c in v.co), []).append(v)
    while left:
        s = [left.pop()]; c = []
        while s:
            q = s.pop(); c.append(q.index)
            for w in [e.other_vert(q) for e in q.link_edges] + dup[tuple(round(x, 4) for x in q.co)]:
                if w in left: left.discard(w); s.append(w)
        xs = [bm.verts[i].co.x for i in c]; ys = [bm.verts[i].co.y for i in c]; boxes.append([min(xs), max(xs), min(ys), max(ys), c])
    merged = True
    while merged:
        merged = False
        for i in range(len(boxes)):
            for j in range(i + 1, len(boxes)):
                a, b = boxes[i], boxes[j]
                if a[0] - gap < b[1] and b[0] - gap < a[1] and a[2] - gap < b[3] and b[2] - gap < a[3]: boxes[i] = [min(a[0], b[0]), max(a[1], b[1]), min(a[2], b[2]), max(a[3], b[3]), a[4] + b[4]]; del boxes[j]; merged = True; break
            if merged: break
    boxes.sort(key=lambda b: -len(b[4])); out = []
    for k, b in enumerate(boxes[:most]):
        keep = set(b[4]); n = bm.copy(); n.verts.ensure_lookup_table(); bmesh.ops.delete(n, geom=[v for v in n.verts if v.index not in keep], context='VERTS'); lo = min(v.co.z for v in n.verts); hi = max(v.co.z for v in n.verts); low = [v.co for v in n.verts if v.co.z < lo + (hi - lo) * .15]; c = Vector((sum(q.x for q in low) / len(low), sum(q.y for q in low) / len(low), lo)); bmesh.ops.translate(n, verts=n.verts, vec=-c); me = bpy.data.meshes.new(short + str(k)); n.to_mesh(me); n.free(); me.materials.append(bpy.data.materials[o.data.materials[0].name]); me.materials[0].name = name; p = bpy.data.objects.new(short + str(k), me); bpy.context.scene.collection.objects.link(p); [setattr(f, 'use_smooth', True) for f in me.polygons]
        bpy.ops.object.select_all(action='DESELECT'); p.select_set(True); bpy.context.view_layer.objects.active = p; bpy.ops.export_scene.fbx(filepath=R + p.name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False); out.append('%s %d tris %.2fx%.2fx%.2f' % (p.name, sum(len(f.vertices) - 2 for f in me.polygons), p.dimensions.x, p.dimensions.y, p.dimensions.z))
    print('SET', name, len(boxes), out)
