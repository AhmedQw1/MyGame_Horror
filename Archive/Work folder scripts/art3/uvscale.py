# uvscale.py -- <fbx...>: how many units of the model one whole sheet covers, across and up
import bpy, sys, os, numpy as np
for f in sys.argv[sys.argv.index('--') + 1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f)
    for o in [o for o in bpy.data.objects if o.type == 'MESH'][:1]:
        me = o.data; me.calc_loop_triangles(); uv = np.empty(len(me.loops) * 2, np.float32); me.uv_layers.active.data.foreach_get('uv', uv); uv = uv.reshape(-1, 2); t = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('loops', t); v = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('vertices', v); co = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', co); co = co.reshape(-1, 3) * np.array(o.matrix_world.to_scale())
        A = uv[t].reshape(-1, 3, 2); P = co[v].reshape(-1, 3, 3); d1 = A[:, 1] - A[:, 0]; d2 = A[:, 2] - A[:, 0]; det = d1[:, 0] * d2[:, 1] - d1[:, 1] * d2[:, 0]; ok = np.abs(det) > 1e-9; e1 = P[:, 1] - P[:, 0]; e2 = P[:, 2] - P[:, 0]
        du = (e1[ok] * d2[ok, 1:2] - e2[ok] * d1[ok, 1:2]) / det[ok, None]; dv = (e2[ok] * d1[ok, 0:1] - e1[ok] * d2[ok, 0:1]) / det[ok, None]; w = np.abs(det[ok]); size = co.max(0) - co.min(0)
        print('MADE', os.path.basename(f), 'size', np.round(size, 2), 'one sheet covers across %.2f up %.2f units' % ((np.linalg.norm(du, axis=1) * w).sum() / w.sum(), (np.linalg.norm(dv, axis=1) * w).sum() / w.sum()))
