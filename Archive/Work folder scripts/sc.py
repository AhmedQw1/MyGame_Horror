import bpy,sys,os
for f in sys.argv[sys.argv.index('--')+1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f)
    for o in bpy.data.objects:
        if o.type=='MESH':
            m=o.data; m.calc_loop_triangles(); sm=sum(p.use_smooth for p in m.polygons); print('MESH',os.path.basename(f),o.name,len(m.loop_triangles),'tris',len(m.vertices),'verts smooth',sm,'/',len(m.polygons),'custom',m.has_custom_normals, [x.name for x in m.materials])
