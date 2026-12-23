# Real draped cloth: a sheet over a standing figure (three shapes) and wet cloth hanging from a line (three shapes).
import bpy, sys, os, math, random
from mathutils import Vector
A = os.path.dirname(os.path.abspath(__file__)); OUT = A + '/out/Props'
report = {}

def clear(): bpy.ops.wm.read_factory_settings(use_empty=True)
def grid(name, n, w, d, z):
    bpy.ops.mesh.primitive_grid_add(x_subdivisions=n, y_subdivisions=n, size=1, location=(0, 0, z)); o = bpy.context.object; o.name = name; o.scale = (w, d, 1); bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); return o

def meters(o, w, d):
    for l in o.data.uv_layers.active.data: l.uv = (l.uv[0] * w, l.uv[1] * d)

def finish(o, name, tris, thickness=0.0):
    bpy.context.view_layer.objects.active = o; bpy.ops.object.select_all(action='DESELECT'); o.select_set(True)
    for m in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=m.name)
    s = o.modifiers.new('smooth', 'SMOOTH'); s.iterations = 3; s.factor = 0.5; bpy.ops.object.modifier_apply(modifier='smooth')
    n = sum(len(p.vertices) - 2 for p in o.data.polygons)
    if n > tris: m = o.modifiers.new('dec', 'DECIMATE'); m.ratio = tris / n; bpy.ops.object.modifier_apply(modifier='dec')
    bpy.ops.object.shade_smooth(); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('Sheet'))
    bpy.ops.export_scene.fbx(filepath=f'{OUT}/{name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, add_leaf_bones=False)
    v = [o.matrix_world @ q.co for q in o.data.vertices]; report[name] = {'min': [round(min(q[i] for q in v), 3) for i in range(3)], 'max': [round(max(q[i] for q in v), 3) for i in range(3)], 'tris': sum(len(p.vertices) - 2 for p in o.data.polygons)}

def over(name, pose, seed, w, frames=70):
    clear(); bpy.ops.import_scene.fbx(filepath=f'{A}/out/Characters/Mannequin_{pose}.fbx'); body = [o for o in bpy.data.objects if o.type == 'MESH']; pts = [o.matrix_world @ v.co for o in body for v in o.data.vertices]
    low = min(p.z for p in pts); high = max(p.z for p in pts); cx = (min(p.x for p in pts) + max(p.x for p in pts)) / 2; cy = (min(p.y for p in pts) + max(p.y for p in pts)) / 2
    for o in body:
        o.location.x -= cx; o.location.y -= cy; o.location.z -= low; m = o.modifiers.new('hit', 'COLLISION'); o.collision.thickness_outer = 0.025; o.collision.cloth_friction = 12
    bpy.ops.mesh.primitive_plane_add(size=8, location=(0, 0, 0)); f = bpy.context.object; f.modifiers.new('hit', 'COLLISION'); f.collision.thickness_outer = 0.01; f.collision.cloth_friction = 25
    random.seed(seed); c = grid(name, 84, w, w * 1.05, high - low + 0.12); meters(c, w, w)
    c.rotation_euler = (0, 0, random.uniform(0, 1.5)); c.location.x = random.uniform(-0.12, 0.12); c.location.y = random.uniform(-0.12, 0.12)
    bpy.ops.object.modifier_add(type='CLOTH'); k = c.modifiers[-1]; s = k.settings; s.quality = 7; s.mass = 0.35; s.tension_stiffness = 22; s.compression_stiffness = 22; s.shear_stiffness = 8; s.bending_stiffness = 0.35; s.air_damping = 1.4; k.collision_settings.distance_min = 0.012; k.collision_settings.collision_quality = 4; k.collision_settings.use_self_collision = True; k.collision_settings.self_distance_min = 0.008; k.point_cache.frame_end = frames
    sc = bpy.context.scene; sc.frame_end = frames
    for i in range(1, frames + 1): sc.frame_set(i)
    finish(c, name, 5200)

def line(name, seed, w, h, frames=60):
    clear(); random.seed(seed); n = 56; bpy.ops.mesh.primitive_grid_add(x_subdivisions=n, y_subdivisions=n, size=1, location=(0, 0, 0)); c = bpy.context.object; c.name = name
    meters(c, w, h); pins = c.vertex_groups.new(name='pin'); clips = sorted(random.uniform(0.1, 0.9) for _ in range(2)); clips = [0.0] + clips + [1.0]
    for v in c.data.vertices:
        u, t = v.co.x + 0.5, 0.5 - v.co.y; fold = 0.05 * math.sin(u * 19 + seed) + 0.03 * math.sin(u * 41 + seed * 2); v.co = Vector(((u - 0.5) * w * 0.86, fold * (0.4 + t), -t * h))
        if t < 0.02 and min(abs(u - q) for q in clips) < 0.03: pins.add([v.index], 1.0, 'REPLACE')
    bpy.ops.object.modifier_add(type='CLOTH'); k = c.modifiers[-1]; s = k.settings; s.quality = 7; s.mass = 0.5; s.tension_stiffness = 25; s.compression_stiffness = 25; s.shear_stiffness = 10; s.bending_stiffness = 0.6; s.vertex_group_mass = 'pin'; k.collision_settings.use_self_collision = True; k.collision_settings.self_distance_min = 0.008; k.point_cache.frame_end = frames
    bpy.ops.object.effector_add(type='TURBULENCE', location=(0, 0.6, -1)); bpy.context.object.field.strength = 6; bpy.context.view_layer.objects.active = c; sc = bpy.context.scene; sc.frame_end = frames
    for i in range(1, frames + 1): sc.frame_set(i)
    finish(c, name, 2200)

over('Sheet_0', 'stand', 3, 2.9); over('Sheet_1', 'reach', 7, 3.1); over('Sheet_2', 'bow', 11, 2.8)
line('Wet_0', 1, 1.2, 1.7); line('Wet_1', 5, 1.5, 1.3); line('Wet_2', 9, 0.95, 2.0)
import json; p = A + '/out/props.json'; d = json.load(open(p));
for k, v in report.items(): d[k] = {**v, 'mats': ['Sheet']}
json.dump(d, open(p, 'w')); print('CLOTH', json.dumps(report))
