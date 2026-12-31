# Pictures of finished models with their own pictures on them: blender -b -P look.py -- <out png> <far 0|1> <blend files...>
import bpy, sys, math, os, numpy as np
from mathutils import Vector, Matrix
png, far, *files = sys.argv[sys.argv.index('--') + 1:]; far = int(far); bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; n = len(files); x = 0
for i, f in enumerate(files):
    name = os.path.basename(f)[:-6] + (('', '_mid', '_far')[far])
    with bpy.data.libraries.load(f) as (a, b): b.objects = [name]
    o = b.objects[0]; z = np.load(f[:-6] + '.npz'); m = bpy.data.materials.new('m' + str(i)); m.use_nodes = True; t = m.node_tree; p = next(q for q in t.nodes if q.type == 'BSDF_PRINCIPLED')
    def tex(k, raw):
        q = z[k]; s = q.shape[0]; im = bpy.data.images.new(k + str(i), s, s, alpha=True); im.colorspace_settings.name = 'Non-Color' if raw else 'sRGB'; r = np.ones((s, s, 4), np.float32); r[..., :3] = q / 255.; im.pixels.foreach_set(r.ravel()); im.pack(); nd = t.nodes.new('ShaderNodeTexImage'); nd.image = im; return nd
    t.links.new(tex('c', False).outputs[0], p.inputs['Base Color']); nm = t.nodes.new('ShaderNodeNormalMap'); t.links.new(tex('n', True).outputs[0], nm.inputs['Color']); t.links.new(nm.outputs[0], p.inputs['Normal']); sm = tex('s', True); inv = t.nodes.new('ShaderNodeInvert'); t.links.new(sm.outputs[0], inv.inputs['Color']); t.links.new(inv.outputs[0], p.inputs['Roughness']); o.data.materials.clear(); o.data.materials.append(m)
    for k, turn in enumerate((-18, 62) if len(files) > 1 else (0, 50)):
        q = o.copy(); sc.collection.objects.link(q); q.matrix_world = Matrix.Translation(((i % 4) * 1.35, 0, -(i // 4) * 3.3 - k * 1.62)) @ Matrix.Rotation(math.radians(turn), 4, 'Z')
rows = (n + 3) // 4; cols = min(n, 4)
def light(p, e, s, c, at): l = bpy.data.lights.new('l', 'AREA'); l.energy = e; l.size = s; l.color = c; k = bpy.data.objects.new('l', l); k.location = p; k.rotation_euler = (Vector(at) - Vector(p)).to_track_quat('-Z', 'Y').to_euler(); sc.collection.objects.link(k)
mid = ((cols - 1) * .675, 0, -(rows - 1) * 1.65 - .81); light((mid[0] - 4, -7, mid[2] + 5), 900, 2, (1, .82, .62), mid); light((mid[0] + 6, -4, mid[2] + 1), 350, 3, (.55, .7, 1), mid)
sc.world = bpy.data.worlds.new('w'); sc.world.color = (.03, .035, .05); cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'; w, h = cols * 1.38, rows * 3.3; cam.data.ortho_scale = max(w, h); cam.location = (mid[0], -9, mid[2] + .22); cam.rotation_euler = (math.radians(90), 0, 0)
R = 1500 / max(w, h); sc.render.resolution_x, sc.render.resolution_y = int(w * R), int(h * R); sc.render.engine = 'CYCLES'; sc.cycles.samples = 20; sc.cycles.use_denoising = True; sc.render.filepath = png; bpy.ops.render.render(write_still=True)
