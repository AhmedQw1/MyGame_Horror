import bpy,sys,math
from mathutils import Vector,Matrix
a=sys.argv[sys.argv.index('--')+1:]; out,art=a[0],a[1]; nrm=a[2]; files=a[3:]
bpy.ops.wm.read_factory_settings(use_empty=True); x=0
m=bpy.data.materials.new('M'); m.use_nodes=True; nt=m.node_tree; b=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED'); b.inputs['Roughness'].default_value=.85
c=nt.nodes.new('ShaderNodeTexImage'); c.image=bpy.data.images.load(art+'/Mannequin_color.jpg'); nt.links.new(c.outputs[0],b.inputs['Base Color'])
if nrm!='-':
    n=nt.nodes.new('ShaderNodeTexImage'); n.image=bpy.data.images.load(nrm); n.image.colorspace_settings.name='Non-Color'; k=nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(n.outputs[0],k.inputs['Color']); nt.links.new(k.outputs[0],b.inputs['Normal'])
for f in files:
    old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f); o=[q for q in bpy.data.objects if q not in old and q.type=='MESH'][0]; bpy.context.view_layer.update()
    if 'annequin' in f: o.data.materials.clear(); o.data.materials.append(m)
    w=o.matrix_world.copy(); me=o.data; p=[w@Vector(q) for q in o.bound_box]; mid=Vector(((min(q.x for q in p)+max(q.x for q in p))/2,(min(q.y for q in p)+max(q.y for q in p))/2,min(q.z for q in p)))
    for i,d in enumerate((40,90,130,-120)):
        d0=o if i==0 else bpy.data.objects.new('c',me)
        if i: bpy.context.collection.objects.link(d0)
        d0.matrix_world=Matrix.Translation((x,0,0))@Matrix.Rotation(math.radians(d),4,'Z')@Matrix.Translation(-mid)@w; x+=.92
n=4*len(files); sc=bpy.context.scene; cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); sc.collection.objects.link(co); sc.camera=co; cam.type='ORTHO'; cam.ortho_scale=.92*n; co.location=((n-1)*.46,-10,.95); co.rotation_euler=(math.pi/2,0,0)
l=bpy.data.lights.new('s','SUN'); l.energy=3.2; lo=bpy.data.objects.new('s',l); sc.collection.objects.link(lo); lo.rotation_euler=(math.radians(50),math.radians(-38),0); wd=bpy.data.worlds.new('w'); sc.world=wd; wd.use_nodes=True; wd.node_tree.nodes['Background'].inputs[0].default_value=(.12,.13,.16,1)
sc.render.engine='CYCLES'; sc.cycles.samples=10; sc.cycles.use_denoising=False; sc.view_settings.view_transform='Standard'; sc.render.resolution_x=int(.92*n*230); sc.render.resolution_y=470; sc.render.filepath=out; bpy.ops.render.render(write_still=True)
