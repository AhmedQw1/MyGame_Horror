# lipcut.py -- <Merry.fbx> <z...>: the outline of the mouth where a plane of the hall at z cuts it: angle, width, height
import bpy, bmesh, sys, math, mathutils
A = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=A[0]); o = [o for o in bpy.data.objects if o.type == 'MESH'][0]; bpy.context.view_layer.update(); M = o.matrix_world
for z in map(float, A[1:]):
    bm = bmesh.new(); bm.from_mesh(o.data); inv = M.inverted(); p = inv @ mathutils.Vector((0, (z - 5) / 5, 0)); n = (inv.to_3x3() @ mathutils.Vector((0, 1, 0))).normalized()
    r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=p, plane_no=n, dist=1e-6); pts = []
    for v in [g for g in r['geom_cut'] if isinstance(g, bmesh.types.BMVert)]:
        c = M @ v.co; X, Y = -c.x * 5, 2 + c.z * 5; e = math.hypot(X / .985, (Y - 1.25) / .735)
        if e < 1.12: pts.append((round(math.degrees(math.atan2(Y - 1.25, X))) % 360, round(X, 2), round(Y, 2), round(e, 2)))
    pts.sort(); print('MADE z', z, len(pts), 'x', min(p[1] for p in pts) if pts else None, max(p[1] for p in pts) if pts else None, 'y', min(p[2] for p in pts) if pts else None, max(p[2] for p in pts) if pts else None, ' '.join(f'{a}:{e}' for a, X, Y, e in pts[::max(1, len(pts) // 36)])); bm.free()
