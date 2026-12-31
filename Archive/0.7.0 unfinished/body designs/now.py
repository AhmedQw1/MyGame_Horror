import bpy,sys,math
from mathutils import Matrix,Vector,Quaternion
bpy.ops.wm.read_factory_settings(use_empty=True)
A='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Art/Characters'
bpy.ops.import_scene.fbx(filepath=A+'/Hush.fbx')
rig=bpy.data.objects['Hush_Rig']; me=bpy.data.objects['Hush']
def turn(b,axis,deg):
    p=rig.pose.bones[b]; bpy.context.view_layer.update(); M=p.matrix.copy(); h=M.translation.copy()
    p.matrix=Matrix.Translation(h)@Matrix.Rotation(math.radians(deg),4,axis)@Matrix.Translation(-h)@M; bpy.context.view_layer.update()
turn('upperarm_l','Y',72); turn('upperarm_r','Y',-72)
for m in me.data.materials:
    m.use_nodes=True; nt=m.node_tree; nt.nodes.clear(); out=nt.nodes.new('ShaderNodeOutputMaterial'); b=nt.nodes.new('ShaderNodeBsdfPrincipled'); nt.links.new(b.outputs[0],out.inputs[0]); b.inputs['Roughness'].default_value=.6
    n=m.name.split('.')[0]
    if n=='Hush':
        t=nt.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(A+'/Hush_color.jpg'); nt.links.new(t.outputs[0],b.inputs['Base Color'])
    else: b.inputs['Base Color'].default_value={'HushApron':(.05,.03,.02,1),'HushTape':(.6,.45,.05,1),'HushMouth':(.1,.01,.01,1),'HushThread':(.02,.02,.02,1)}.get(n,(.6,.6,.6,1))
sc=bpy.context.scene; sc.render.engine='CYCLES'; sc.cycles.samples=24; sc.cycles.use_denoising=True; sc.render.resolution_x=420; sc.render.resolution_y=760
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.25,.27,.3,1); w.node_tree.nodes['Background'].inputs[1].default_value=.6
l=bpy.data.lights.new('k','AREA'); l.energy=250; l.size=2; lo=bpy.data.objects.new('k',l); sc.collection.objects.link(lo); lo.location=(-2,-3,3.6); lo.rotation_euler=(Vector((0,0,1.5))-lo.location).to_track_quat('-Z','Y').to_euler()
c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); sc.collection.objects.link(co); sc.camera=co
def shot(name,at,to,lens):
    c.lens=lens; co.location=at; co.rotation_euler=(Vector(to)-Vector(at)).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=__file__.replace('now.py',name); bpy.ops.render.render(write_still=True)
shot('now_front.png',(0,-6,1.5),(0,0,1.32),62)
shot('now_side.png',(5.6,-2,1.5),(0,0,1.32),62)
shot('now_face.png',(0.1,-1.3,2.45),(0,0,2.45),60)
