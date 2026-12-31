import bpy,sys,math
a=sys.argv[sys.argv.index('--')+1:]; out=a[0]; files=a[1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
x=0
for f in files:
    b=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f); new=[o for o in bpy.data.objects if o not in b]
    bpy.context.view_layer.update()
    from mathutils import Vector
    pts=[o.matrix_world@Vector(c) for o in new if o.type=='MESH' for c in o.bound_box]
    lo=[min(p[i] for p in pts) for i in range(3)]; hi=[max(p[i] for p in pts) for i in range(3)]
    print('SIZE',f.split('/')[-1],[round(hi[i]-lo[i],2) for i in range(3)],[ (o.name,o.type,len(o.data.polygons) if o.type=='MESH' else 0,[m.name for m in o.data.materials] if o.type=='MESH' else '') for o in new])
    for o in new:
        if o.parent is None: o.location.x+=x-(lo[0]+hi[0])/2; o.location.z-=lo[2]
    x+=1.1
n=len(files); sc=bpy.context.scene; cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); sc.collection.objects.link(co); sc.camera=co
cam.type='ORTHO'; cam.ortho_scale=max(1.1*n,2.0*1.0); co.location=((n-1)*0.55,-10,0.95); co.rotation_euler=(math.pi/2,0,0)
sc.render.engine='BLENDER_WORKBENCH'; sc.display.shading.light='STUDIO'; sc.display.shading.show_cavity=True; sc.render.resolution_x=int(1.1*n*300); sc.render.resolution_y=600; sc.render.filepath=out; bpy.ops.render.render(write_still=True)
