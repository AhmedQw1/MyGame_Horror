import bpy, sys, os
A = sys.argv[sys.argv.index('--') + 1:]; root = A[0]
for n in A[1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=os.path.join(root, n + '.fbx'))
    for o in bpy.data.objects:
        if o.type != 'MESH': continue
        me = o.data; uv = me.uv_layers.active.data if me.uv_layers else None; me.calc_loop_triangles(); by = {}
        for t in me.loop_triangles:
            a, b, c = [o.matrix_world @ me.vertices[v].co for v in t.vertices]; area = (b - a).cross(c - a).length / 2
            if uv: p, q, r = [uv[l].uv for l in t.loops]; ua = abs((q - p).cross(r - p)) / 2
            else: ua = 0
            k = me.materials[t.material_index].name if me.materials else '-'; e = by.setdefault(k, [0, 0, 0]); e[0] += area; e[1] += ua; e[2] += 1
        for k, e in by.items(): print('MADE %s %s mat %s area %.2f uv %.3f  m per uv %.2f  tris %d' % (n, o.name, k, e[0], e[1], (e[0] / e[1]) ** .5 if e[1] else 0, e[2]))
