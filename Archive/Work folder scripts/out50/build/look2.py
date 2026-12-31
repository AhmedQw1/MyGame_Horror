import bpy,sys,math,os
from mathutils import Vector
P,out,arm=sys.argv[sys.argv.index('--')+1:][:3]; bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
def load(n,loc=(0,0,0),rot=0):
    bpy.ops.import_scene.fbx(filepath=f'{P}/{n}.fbx'); o=bpy.context.selected_objects[0]; o.location=Vector(loc); 
    if rot: o.rotation_mode='XYZ'; o.rotation_euler=(o.rotation_euler.x,o.rotation_euler.y,o.rotation_euler.z); o.rotation_euler.rotate_axis('Y',rot)
    k=n.replace('_mid','').replace('_far',''); m=o.data.materials[0]; m.use_nodes=True; nt=m.node_tree; bs=next(q for q in nt.nodes if q.type=='BSDF_PRINCIPLED')
    t=nt.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(f'{P}/{k}_color.jpg'); nt.links.new(t.outputs[0],bs.inputs['Base Color']); t2=nt.nodes.new('ShaderNodeTexImage'); t2.image=bpy.data.images.load(f'{P}/{k}_normal.jpg'); t2.image.colorspace_settings.name='Non-Color'; nm=nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(t2.outputs[0],nm.inputs['Color']); nt.links.new(nm.outputs[0],bs.inputs['Normal']); bs.inputs['Roughness'].default_value=.75; return o
load('Merry_giant'); load('Merry_giant_arm',(.262,.01,1.075))
sc.world=bpy.data.worlds.new('w'); sc.world.color=(.25,.3,.4)
for r,e,c in (((.9,0,.6),3,(1,.85,.65)),((1.1,0,3.6),1.2,(.6,.75,1))): l=bpy.data.objects.new('l',bpy.data.lights.new('l','SUN')); l.data.energy=e; l.data.color=c; l.rotation_euler=r; sc.collection.objects.link(l)
c=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(c); sc.camera=c; c.data.lens=60
sc.render.engine='CYCLES'; sc.cycles.samples=24; sc.cycles.use_denoising=True; sc.render.resolution_x=620; sc.render.resolution_y=900; sc.view_settings.view_transform='Standard'
for i,(loc,at) in enumerate((((.35,-2.4,1.0),(0,0,1.2)),)): c.location=loc; c.rotation_euler=(Vector(at)-c.location).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'{out}_{i}.png'; bpy.ops.render.render(write_still=True)
