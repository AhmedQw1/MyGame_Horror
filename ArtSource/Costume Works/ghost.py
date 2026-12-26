# ghost.py <mannequin.fbx> <mascot.blend or -> <out folder> : a dust sheet over a large figure with a costume head. One piece of cloth that reaches the floor all around.
import bpy, sys, math, random, time
from mathutils import Vector
a = sys.argv[sys.argv.index('--') + 1:]; fig, head, out = a[0], a[1], a[2]; t0 = time.time()
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=fig); body = [o for o in bpy.data.objects if o.type == 'MESH']
pts = [o.matrix_world @ v.co for o in body for v in o.data.vertices]; low = min(p.z for p in pts); high = max(p.z for p in pts); top = [p for p in pts if p.z > high - 0.2]; hx = sum(p.x for p in top) / len(top); hy = sum(p.y for p in top) / len(top)
for o in body: o.location.x -= hx; o.location.y -= hy; o.location.z -= low
high -= low; print('MADE figure high', round(high, 3), 'wide', [round(max(p[i] for p in pts) - min(p[i] for p in pts), 2) for i in range(3)], flush=True)
solid = list(body)
if head != '-':
    with bpy.data.libraries.load(head) as (src, dst): dst.objects = [n for n in src.objects]
    for o in dst.objects:
        if o is None or o.type != 'MESH': continue
        bpy.context.collection.objects.link(o); v = [q.co for q in o.data.vertices]; lo = [min(q[i] for q in v) for i in range(3)]; hi = [max(q[i] for q in v) for i in range(3)]; print('MADE head', o.name, len(v), [round(x, 2) for x in lo], [round(x, 2) for x in hi], flush=True)
        k = 0.52 / max(1e-6, hi[0] - lo[0]); o.scale = (k, k, k); o.rotation_euler = (0, 0, 0); o.location = (-(lo[0] + hi[0]) / 2 * k, -(lo[1] + hi[1]) / 2 * k, high - 0.30 - lo[2] * k)
        if len(v) > 9000: m = o.modifiers.new('less', 'DECIMATE'); m.ratio = 9000 / len(v)
        solid.append(o); high = max(high, o.location.z + hi[2] * k)
bpy.context.view_layer.update()
for o in solid: m = o.modifiers.new('hit', 'COLLISION'); o.collision.thickness_outer = 0.022; o.collision.cloth_friction = 14
bpy.ops.mesh.primitive_plane_add(size=9, location=(0, 0, 0)); f = bpy.context.object; f.modifiers.new('hit', 'COLLISION'); f.collision.thickness_outer = 0.012; f.collision.cloth_friction = 30
N, R = 150, high + 0.52; random.seed(5)
bpy.ops.mesh.primitive_grid_add(x_subdivisions=N, y_subdivisions=N, size=2, location=(0, 0, high + 0.10)); c = bpy.context.object; c.name = 'Sheet_3'
for v in c.data.vertices:
    x, y = v.co.x, v.co.y; e = max(abs(x), abs(y)); r = math.hypot(x, y)
    if r > 1e-6:
        g = (abs(x / r) ** 3 + abs(y / r) ** 3) ** (-1 / 3); w = e ** 2; k = (1 - w) * 1 + w * (g * e / r); v.co.x = x * k; v.co.y = y * k
    v.co.x *= R; v.co.y *= R
uv = c.data.uv_layers.active.data
for l in c.data.loops: p = c.data.vertices[l.vertex_index].co; uv[l.index].uv = (p.x, p.y)
c.location.x = 0.05; c.location.y = -0.04
m = c.modifiers.new('cloth', 'CLOTH'); s = m.settings; s.quality = 6; s.mass = 0.32; s.tension_stiffness = 18; s.compression_stiffness = 18; s.shear_stiffness = 6; s.bending_stiffness = 0.25; s.air_damping = 1.2; k = m.collision_settings; k.distance_min = 0.012; k.collision_quality = 3; k.use_self_collision = True; k.self_distance_min = 0.009; F = 95; m.point_cache.frame_end = F
sc = bpy.context.scene; sc.frame_end = F
for i in range(1, F + 1):
    sc.frame_set(i)
    if i % 19 == 0: print('MADE frame', i, round(time.time() - t0), 's', flush=True)
bpy.context.view_layer.objects.active = c; bpy.ops.object.select_all(action='DESELECT'); c.select_set(True); bpy.ops.object.modifier_apply(modifier='cloth')
bpy.ops.wm.save_as_mainfile(filepath=out + '/ghost_raw.blend', check_existing=False)
q = c.modifiers.new('smooth', 'SMOOTH'); q.iterations = 2; q.factor = 0.5; bpy.ops.object.modifier_apply(modifier='smooth')
n = sum(len(p.vertices) - 2 for p in c.data.polygons); q = c.modifiers.new('dec', 'DECIMATE'); q.ratio = 9000 / n; bpy.ops.object.modifier_apply(modifier='dec')
bpy.ops.object.shade_smooth(); c.data.materials.clear(); c.data.materials.append(bpy.data.materials.new('Sheet')); w = [c.matrix_world @ v.co for v in c.data.vertices]
print('MADE Sheet_3', len(c.data.polygons), 'tris', [round(min(p[i] for p in w), 2) for i in range(3)], [round(max(p[i] for p in w), 2) for i in range(3)], round(time.time() - t0), 's', flush=True)
bpy.ops.export_scene.fbx(filepath=out + '/Sheet_3.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, add_leaf_bones=False)
