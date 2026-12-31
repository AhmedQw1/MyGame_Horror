# shelf.py -- <png> <folder> names...: photographs models with their own pictures, each in its own box
import bpy, sys, os, math
from mathutils import Vector
A = sys.argv[sys.argv.index('--') + 1:]; png, root, names = A[0], A[1], A[2:]
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
n = len(names); cols = min(5, n); rows = math.ceil(n / cols)
def mat(name):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; b = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED'); p = None
    for e in ('.jpg', '.png'):
        f = os.path.join(root, name + '_color' + e)
        if os.path.exists(f): p = f
    if p: t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(p); nt.links.new(t.outputs[0], b.inputs['Base Color']); nt.links.new(t.outputs[1], b.inputs['Alpha'])
    else: b.inputs['Base Color'].default_value = (.6, .75, .8, 1)
    b.inputs['Roughness'].default_value = .7; return m
for i, nme in enumerate(names):
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.join(root, nme + '.fbx')); new = [o for o in bpy.data.objects if o not in before]; ms = [o for o in new if o.type == 'MESH']
    lo = Vector((9e9,) * 3); hi = -lo
    for o in ms:
        for v in o.data.vertices: p = o.matrix_world @ v.co; lo = Vector(map(min, lo, p)); hi = Vector(map(max, hi, p))
        for s in o.material_slots:
            if s.material: k = s.material.name.split('.')[0]; s.material = mat(k)
    c = (lo + hi) / 2; f = 1.55 / max((hi - lo).length * .75, 1e-6); base = Vector(((i % cols) * 2.0, 0, -(i // cols) * 2.0))
    hold = bpy.data.objects.new('h', None); sc.collection.objects.link(hold)
    for o in new:
        if o.parent is None: w = o.matrix_world.copy(); o.parent = hold; o.matrix_world = w
    hold.scale = (f,) * 3; hold.rotation_euler = (0, 0, math.radians(28)); from mathutils import Matrix
    hold.location = base - (Matrix.Rotation(math.radians(28), 3, 'Z') @ (c * f))
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = max(cols * 2.0, rows * 2.0 * cols / cols); mid = Vector(((cols - 1), 0, -(rows - 1))); cam.location = mid + Vector((0, -30, 9)); cam.rotation_euler = (mid - cam.location).to_track_quat('-Z', 'Y').to_euler()
for r, e, s in (((50, 0, 30), 2.6, .3), ((70, 0, -60), 1.0, 1)): l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'SUN')); l.data.energy = e; l.data.angle = s; l.rotation_euler = [math.radians(a) for a in r]; sc.collection.objects.link(l)
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; next(x for x in w.node_tree.nodes if x.type == 'BACKGROUND').inputs[0].default_value = (.35, .37, .4, 1)
sc.render.engine = 'CYCLES'; sc.cycles.samples = 12; sc.cycles.use_denoising = True; sc.render.resolution_x = 1500; sc.render.resolution_y = int(1500 * rows / cols); sc.render.image_settings.file_format = 'PNG'; sc.view_settings.view_transform = 'Standard'; sc.render.filepath = png; bpy.ops.render.render(write_still=True); print('MADE picture')
