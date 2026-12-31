# deepmouth2.py -- <Merry.fbx> <out.fbx>: the mouth ends behind the lips, the throat of the hall takes over there (see Shell.Show.cs). Deletes what is left of the old, torn bottom.
# World = (-x*5, 2 + up*5, 5 - front*5) for a point of the model.
import bpy, bmesh, sys, math
A = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=A[0]); o = [o for o in bpy.data.objects if o.type == 'MESH'][0]; bpy.context.view_layer.update(); M = o.matrix_world; N = M.to_3x3().inverted().transposed()
bm = bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table(); gone = []; keep = 0; table = {}
for f in bm.faces:
    c = M @ f.calc_center_median(); n = (N @ f.normal).normalized(); X, Y, Z = -c.x * 5, 2 + c.z * 5, 5 + c.y * 5; nx, ny, nz = -n.x, n.z, n.y
    # the middle of the mouth there, and how far out this face is, measured with the throat as one
    e = math.hypot(X / .985, (Y - 1.25) / .735)
    if Z > 3.27 and e < 1.25 and Z < 4.6:
        inward = -(nx * X / .985 + ny * (Y - 1.25) / .735) / max(e, 1e-3)
        k = (round(Z, 1), round(e, 1)); table[k] = table.get(k, 0) + 1
        if inward > -.3 or e < 1.02: gone.append(f)
        else: keep += 1
print('MADE inside', len(gone), 'kept', keep); print('MADE', sorted(table.items()))
bmesh.ops.delete(bm, geom=gone, context='FACES'); bm.to_mesh(o.data); bm.free()
if len(A) > 1:
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    print('MADE matrix', [round(v, 3) for r in M for v in r], 'mats', [m.name for m in o.data.materials])
