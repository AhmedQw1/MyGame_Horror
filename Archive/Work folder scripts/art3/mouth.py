# mouth.py -- <fbx> <out folder>: how deep is the mouth? Rays through the mouth opening, seen from the front. Prints a table of depths and draws a picture.
import bpy, sys, math, mathutils, numpy as np
A = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=A[0]); o = [o for o in bpy.data.objects if o.type == 'MESH'][0]; bpy.context.view_layer.update()
M = o.matrix_world; P = [M @ v.co for v in o.data.vertices]; lo = [min(p[k] for p in P) for k in range(3)]; hi = [max(p[k] for p in P) for k in range(3)]; print('MADE box', [round(x, 3) for x in lo], [round(x, 3) for x in hi])
deps = bpy.context.evaluated_depsgraph_get(); inv = M.inverted()
def hit(a, d):
    a2 = inv @ mathutils.Vector(a); d2 = (inv.to_3x3() @ mathutils.Vector(d)).normalized(); ok, p, n, i = o.ray_cast(a2, d2); return (M @ p, (M.to_3x3() @ n).normalized()) if ok else (None, None)
# Blender: x right, z up, front is -y
for y in np.arange(.06, -.40, -.03):
    row = []
    for x in np.arange(-.24, .241, .04):
        p, n = hit((x, -2, y), (0, 1, 0)); row.append('  --  ' if p is None else f'{-p[1]:6.3f}')
    print('MADE', f'{y:6.2f}', ' '.join(row))
