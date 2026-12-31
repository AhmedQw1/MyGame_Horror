import bpy,sys
bpy.ops.wm.read_factory_settings(use_empty=True)
A=sys.argv[sys.argv.index('--')+1]
bpy.ops.import_scene.fbx(filepath=A+'/Hush.fbx')
for o in bpy.data.objects:
    print('OBJ',o.name,o.type,tuple(round(x,3) for x in o.dimensions),[round(x,3) for x in o.scale],[round(x,2) for x in o.rotation_euler],o.parent and o.parent.name)
    if o.type=='MESH':
        me=o.data; print('  verts',len(me.vertices),'faces',len(me.polygons),'mats',[m and m.name for m in me.materials],'keys',me.shape_keys and [k.name for k in me.shape_keys.key_blocks],'groups',len(o.vertex_groups),'uv',[u.name for u in me.uv_layers])
        import collections; print('  per mat',collections.Counter(p.material_index for p in me.polygons))
    if o.type=='ARMATURE':
        for b in o.data.bones: 
            h=o.matrix_world@b.head_local; t=o.matrix_world@b.tail_local; print('  B',b.name,b.parent and b.parent.name,tuple(round(x,3) for x in h),tuple(round(x,3) for x in t))
print('ACT',[a.name for a in bpy.data.actions])
