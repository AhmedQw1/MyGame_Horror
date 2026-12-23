# Lays models out in a grid and takes one picture, to catch broken ones.
import bpy,sys,os,math,glob
from mathutils import Vector
A=os.path.dirname(os.path.abspath(__file__)); a=sys.argv[sys.argv.index('--')+1:]; src,out,cols=a[0],a[1],int(a[2]); names=a[3:]
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
C=dict(wood='7a4a28',darkwood='4a2c1a',oldwood='6e5a42',marble='c8c0b0',brass='b08a3c',velvet='7a1826',iron='2a2a2e',glass='9fc0c8',moonglass='7f98c8',glow='ffd070',red='a02a24',paper='d8c8a0',steel='8a8d90',stone='77746c',leaf='4f7a34',leafdark='22381a',brick='7a4034',ivory='e0d8c4',plaster='b8a890',paintwood='4f6a5c',chopwood='a07a4a',ember='ff6a20',soup='6a8a2a',lacquer='121012',night='1a2450',map='b89a68',picture='6a5a40',vanblue='4a7090')
fs=[f for f in sorted(glob.glob(src+'/*.fbx')) if not names or os.path.basename(f)[:-4] in names]; i=0
for f in fs:
    bpy.ops.object.select_all(action='DESELECT'); bpy.ops.import_scene.fbx(filepath=f); obs=[o for o in bpy.context.selected_objects if o.type=='MESH']; bpy.context.view_layer.update()
    P=[o.matrix_world@Vector(c) for o in obs for c in o.bound_box]; lo=Vector([min(p[k] for p in P) for k in range(3)]); hi=Vector([max(p[k] for p in P) for k in range(3)]); s=.8/max(hi-lo); m=(lo+hi)/2; x,y=i%cols,i//cols; i+=1
    e=bpy.data.objects.new('e',None); sc.collection.objects.link(e)
    for o in obs: o.parent=e
    e.scale=(s,)*3; e.rotation_euler=(math.radians(18),0,math.radians(28)); e.location=Vector((x,0,-y))-e.rotation_euler.to_matrix()@(m*s)
    t=bpy.data.curves.new('t','FONT'); t.body=os.path.basename(f)[:-4]; t.size=.075; t.align_x='CENTER'; to=bpy.data.objects.new('t',t); to.location=(x,-.7,-y-.5); to.rotation_euler=(math.pi/2,0,0); sc.collection.objects.link(to)
for m in bpy.data.materials:
    m.use_nodes=True; p=next((n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'),None); n=m.name.split('.')[0]; tex=f'{A}/out/Props/{n}_color.jpg'
    if not p: continue
    p.inputs['Roughness'].default_value=.7
    if os.path.exists(tex) or os.path.exists(tex[:-3]+'png'):
        t=m.node_tree.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(tex if os.path.exists(tex) else tex[:-3]+'png'); m.node_tree.links.new(t.outputs[0],p.inputs['Base Color'])
    else: h=C.get(n,'806a80'); p.inputs['Base Color'].default_value=(*[(int(h[k:k+2],16)/255)**2.2 for k in (0,2,4)],1)
rows=-(-i//cols); w=sc.world=bpy.data.worlds.new('w'); w.use_nodes=True; w.node_tree.nodes[0].inputs[0].default_value=(.32,.33,.37,1)
l=bpy.data.lights.new('l','SUN'); l.energy=3; lo=bpy.data.objects.new('l',l); lo.rotation_euler=(.8,-.5,0); sc.collection.objects.link(lo)
c=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(c); sc.camera=c; c.data.type='ORTHO'; c.data.ortho_scale=max(cols,rows)+.1; c.location=((cols-1)/2,-9,-(rows-1)/2); c.rotation_euler=(math.pi/2,0,0)
sc.render.engine='CYCLES'; sc.cycles.samples=16; sc.cycles.use_denoising=True; k=1800/max(cols,rows); sc.render.resolution_x=int(cols*k); sc.render.resolution_y=int(rows*k); sc.render.filepath=out; bpy.ops.render.render(write_still=True)
