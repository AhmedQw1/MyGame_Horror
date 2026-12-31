# deepmouth.py -- <Merry.fbx> : which faces of the mouth are left behind the lips? prints them by depth, in units of the hall (x, y, z)
import bpy, sys, math, numpy as np, mathutils
A = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=A[0]); o = [o for o in bpy.data.objects if o.type == 'MESH'][0]; bpy.context.view_layer.update(); M = o.matrix_world; N = M.to_3x3()
Q = []
for f in o.data.polygons:
    c = M @ f.center; n = (N @ f.normal).normalized(); Q.append((c.x, c.z, -c.y, n.x, n.z, -n.y, f.area))
Q = np.array(Q); print('MADE faces', len(Q), 'x', Q[:, 0].min(), Q[:, 0].max(), 'up', Q[:, 1].min(), Q[:, 1].max(), 'front', Q[:, 2].min(), Q[:, 2].max())
np.save(A[1], Q)
