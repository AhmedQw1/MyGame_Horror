import bpy,sys,math
a=sys.argv[sys.argv.index('--')+1:]; out,deg=a[0],float(a[1]); files=a[2:]; bpy.ops.wm.read_factory_settings(use_empty=True); from mathutils import Vector,Matrix
x=0
for f in files:
    b=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f); o=[o for o in bpy.data.objects if o not in b and o.type=='MESH'][0]; bpy.context.view_layer.update(); p=[o.matrix_world@Vector(c) for c in o.bound_box]; m=Vector(((min(q.x for q in p)+max(q.x for q in p))/2,(min(q.y for q in p)+max(q.y for q in p))/2,min(q.z for q in p)))
    o.matrix_world=Matrix.Translation((x,0,0))@Matrix.Rotation(math.radians(deg),4,'Z')@Matrix.Translation(-m)@o.matrix_world; x+=1.15
n=len(files); sc=bpy.context.scene; cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); sc.collection.objects.link(co); sc.camera=co; cam.type='ORTHO'; cam.ortho_scale=1.15*n; co.location=((n-1)*0.575,-10,0.92); co.rotation_euler=(math.pi/2,0,0)
sc.render.engine='BLENDER_WORKBENCH'; sc.display.shading.light='STUDIO'; sc.display.shading.show_cavity=True; sc.render.resolution_x=int(1.15*n*260); sc.render.resolution_y=520; sc.render.filepath=out; bpy.ops.render.render(write_still=True)
