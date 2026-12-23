# One picture card per prop, all on two sheets, front view from Unity +Z side.
import bpy, os, sys, json, math
import numpy as np
from mathutils import Vector
A = os.path.dirname(os.path.abspath(__file__)); names = sorted(json.load(open(A + '/out/props.json')).keys()); C = 200; COL = 12
sheets = []
for part in range(2):
    ns = names[part * 72:(part + 1) * 72]; rows = -(-len(ns) // COL); S = np.zeros((rows * C, COL * C, 4), np.float32); S[..., 3] = 1
    for k, n in enumerate(ns):
        bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{A}/out/Props/{n}.fbx'); sc = bpy.context.scene
        P = [o.matrix_world @ Vector(c) for o in bpy.data.objects if o.type == 'MESH' for c in o.bound_box]; lo = Vector([min(p[i] for p in P) for i in range(3)]); hi = Vector([max(p[i] for p in P) for i in range(3)]); c = (lo + hi) / 2; r = (hi - lo).length / 2
        for m in bpy.data.materials:
            m.use_nodes = True; f = f'{A}/out/Props/{m.name.split(".")[0]}_color'; f = f + '.jpg' if os.path.exists(f + '.jpg') else f + '.png'; b = next((x for x in m.node_tree.nodes if x.type == 'BSDF_PRINCIPLED'), None)
            if os.path.exists(f) and b: t = m.node_tree.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(f, check_existing=True); m.node_tree.links.new(t.outputs[0], b.inputs['Base Color'])
        w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.5, .5, .5, 1); l = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SUN')); l.data.energy = 2.5; l.rotation_euler = (.8, .3, .5); sc.collection.objects.link(l)
        cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; sc.render.engine = 'BLENDER_WORKBENCH'; sc.display.shading.light = 'STUDIO'; sc.display.shading.color_type = 'TEXTURE'; sc.render.resolution_x = sc.render.resolution_y = C
        d = Vector((.45, -1, .35)).normalized(); cam.data.type = 'ORTHO'; cam.data.ortho_scale = r * 2.05; cam.location = c + d * r * 4; cam.data.clip_end = 500; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); sc.render.filepath = A + '/out/card.png'; bpy.ops.render.render(write_still=True)
        im = bpy.data.images.load(A + '/out/card.png'); a = np.empty(C * C * 4, np.float32); im.pixels.foreach_get(a); a = a.reshape(C, C, 4); a[..., 3] = 1; y, x = divmod(k, COL); S[(rows - 1 - y) * C:(rows - y) * C, x * C:(x + 1) * C] = a
    o = bpy.data.images.new('o', S.shape[1], S.shape[0]); o.pixels.foreach_set(S.ravel()); o.filepath_raw = f'{A}/out/cards{part}.png'; o.file_format = 'PNG'; o.save(); print('SHEET', part, [f'{i // COL + 1}.{i % COL + 1} {n}' for i, n in enumerate(ns)])
