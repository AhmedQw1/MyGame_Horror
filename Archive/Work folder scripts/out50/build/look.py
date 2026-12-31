import bpy,sys,math
from mathutils import Vector
a=sys.argv[sys.argv.index('--')+1:]; bpy.ops.wm.read_factory_settings(use_empty=True)
P='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Art/Props/'
bpy.ops.import_scene.fbx(filepath=P+a[0]+'.fbx'); sc=bpy.context.scene
for o in sc.objects:
    if o.type!='MESH': continue
    bb=[o.matrix_world@Vector(c) for c in o.bound_box]; print(o.name,len(o.data.polygons),[round(min(v[i] for v in bb),3) for i in range(3)],[round(max(v[i] for v in bb),3) for i in range(3)],[m.name for m in o.data.materials])
    for m in o.data.materials:
        m.use_nodes=True; nt=m.node_tree; t=nt.nodes.new('ShaderNodeTexImage'); import os
        f=next((P+m.name+e for e in('_color.jpg','_color.png') if os.path.exists(P+m.name+e)),None)
        if f: t.image=bpy.data.images.load(f); nt.links.new(t.outputs[0],next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED').inputs['Base Color'])
sc.world=bpy.data.worlds.new('w'); sc.world.color=(.5,.5,.5); l=bpy.data.objects.new('l',bpy.data.lights.new('l','SUN')); l.data.energy=3; l.rotation_euler=(.9,0,.5); sc.collection.objects.link(l)
c=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(c); sc.camera=c; k=float(a[2]) if len(a)>2 else 2; c.location=(k*.5,-k,k*.2); c.rotation_euler=(Vector((0,0,float(a[3]) if len(a)>3 else 0))-c.location).to_track_quat('-Z','Y').to_euler()
sc.render.engine='CYCLES'; sc.cycles.samples=16; sc.cycles.use_denoising=True; sc.render.resolution_x=700; sc.render.resolution_y=700; sc.view_settings.view_transform='Standard'; sc.render.filepath=a[1]; bpy.ops.render.render(write_still=True)
