import bpy, sys, glob, os
d = sys.argv[sys.argv.index('--') + 1]
for f in sorted(glob.glob(d + '/Mascot_*.fbx')):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f); print('TRIS', os.path.basename(f), sum(len(p.vertices) - 2 for o in bpy.context.scene.objects if o.type == 'MESH' for p in o.data.polygons), [m.name for o in bpy.context.scene.objects if o.type == 'MESH' for m in o.data.materials])
