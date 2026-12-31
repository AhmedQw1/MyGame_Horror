# turn.py -- <png> <fbx or blend> [name] [color hex] : one model from four sides under two lamps, plain cloth
import bpy, sys, math
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index('--') + 1:]; png, f = A[0], A[1]; hexa = A[2] if len(A) > 2 else 'b9b2a2'
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; bpy.ops.import_scene.fbx(filepath=f); ms = [o for o in bpy.data.objects if o.type == 'MESH']; P = [o.matrix_world @ v.co for o in ms for v in o.data.vertices]; lo = [min(p[i] for p in P) for i in range(3)]; hi = [max(p[i] for p in P) for i in range(3)]; print('MADE box', [round(x, 2) for x in lo], [round(x, 2) for x in hi], sum(len(o.data.polygons) for o in ms))
m = bpy.data.materials.new('m'); m.use_nodes = True; b = next(x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'); b.inputs['Base Color'].default_value = tuple((int(hexa[i:i + 2], 16) / 255) ** 2.2 for i in (0, 2, 4)) + (1,); b.inputs['Roughness'].default_value = .9
w = max(hi[0] - lo[0], hi[1] - lo[1]) * 1.12; h = hi[2] - lo[2]; n = 4
for o in ms:
    o.data.materials.clear(); o.data.materials.append(m)
    for k in range(n): q = o.copy(); sc.collection.objects.link(q); q.matrix_world = Matrix.Translation((k * w, 0, 0)) @ Matrix.Rotation(k * math.pi / 2, 4, 'Z') @ Matrix.Translation((-(lo[0] + hi[0]) / 2, -(lo[1] + hi[1]) / 2, -lo[2])) @ o.matrix_world
    bpy.data.objects.remove(o)
bpy.ops.mesh.primitive_plane_add(size=60); fl = bpy.context.object; fm = bpy.data.materials.new('f'); fm.use_nodes = True; next(x for x in fm.node_tree.nodes if x.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value = (.12, .1, .09, 1); fl.data.materials.append(fm)
def sun(e, r, c): l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'SUN')); l.data.energy = e; l.data.color = c; l.data.angle = .05; l.rotation_euler = [math.radians(x) for x in r]; sc.collection.objects.link(l)
sun(3.2, (50, 0, 40), (1, .9, .78)); sun(.7, (60, 0, -70), (.6, .75, 1)); sc.world = bpy.data.worlds.new('w'); sc.world.color = (.09, .1, .13)
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = n * w; cam.location = ((n - 1) * w / 2, -30, h / 2 + 5); cam.rotation_euler = (math.radians(80.5), 0, 0); sc.render.resolution_x = 1600; sc.render.resolution_y = int(1600 * (h * 1.12) / (n * w)); sc.render.engine = 'CYCLES'; sc.cycles.samples = 16; sc.cycles.use_denoising = True; sc.render.filepath = png; bpy.ops.render.render(write_still=True); print('MADE picture')
