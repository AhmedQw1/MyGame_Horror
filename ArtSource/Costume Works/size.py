import bpy, sys, os
from mathutils import Vector
A = sys.argv[sys.argv.index('--') + 1:]; root = A[0]
for n in A[1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    try: bpy.ops.import_scene.fbx(filepath=os.path.join(root, n + '.fbx'))
    except Exception as e: print('SIZE', n, 'failed'); continue
    lo = Vector((9e9,) * 3); hi = -lo; t = 0
    for o in bpy.data.objects:
        if o.type != 'MESH': continue
        o.data.calc_loop_triangles(); t += len(o.data.loop_triangles)
        for c in o.data.vertices:
            p = o.matrix_world @ c.co; lo = Vector(map(min, lo, p)); hi = Vector(map(max, hi, p))
    s = hi - lo; print('SIZE %s  wide %.2f high %.2f deep %.2f  low %.2f  tris %d parts %d' % (n, s.x, s.z, s.y, lo.z, t, len([o for o in bpy.data.objects if o.type == 'MESH'])))
