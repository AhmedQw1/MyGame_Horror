import bpy,sys
D=sys.argv[sys.argv.index('--')+1]
for n in ['Person','SuitGrin','Hush']:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=D+'/Characters/'+n+'.fbx')
    for o in bpy.data.objects:
        if o.type=='ARMATURE': print(n,'ARM',o.name,o.scale[:],o.rotation_euler[:],[b.name for b in o.data.bones][:30])
        elif o.type=='MESH':
            c=[o.matrix_world@v.co for v in o.data.vertices]; print(n,'MESH',o.name,len(c),[round(min(q[i] for q in c),2) for i in range(3)],[round(max(q[i] for q in c),2) for i in range(3)],[m.name for m in o.data.materials])
