import bpy, sys, glob, os
d = sys.argv[sys.argv.index('--') + 1]
for n in ['Fir0','Fir1','Fir2','Fir3','Fir4','Pine0','Pine1','Dead0','Dead1','Broad0','Broad1','Young0']:
    r = []
    for l in range(3):
        bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{d}/{n}_{l}.fbx'); o = [q for q in bpy.context.scene.objects if q.type == 'MESH'][0]; me = o.data; t = {}
        for p in me.polygons: k = me.materials[p.material_index].name if me.materials else '-'; t[k] = t.get(k, 0) + len(p.vertices) - 2
        r.append(' '.join(f'{k}:{v}' for k, v in t.items()))
    print('TRIS', n, ' | '.join(r))
