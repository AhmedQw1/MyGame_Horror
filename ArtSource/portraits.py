# Oil portraits of the party, painted from the finished models.
import bpy,sys,os,math,numpy as np
from mathutils import Vector
A=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,A); from sculpt import fbm,noise,srgb
O=A+'/out/Characters'; T=A+'/out/Kit'; os.makedirs(T,exist_ok=True)
sets=[('Aunt',1.42,.95,'3a2f22'),('Drape',1.55,1.0,'24302a'),('Knuckles',1.85,1.25,'2c2432'),('Moss',.85,.8,'30281c'),('Hush',2.12,.75,'1c1a1c'),('Talker',1.65,.9,'3a241c')]
for i,(n,y,h,bg) in enumerate(sets):
    bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
    def load(n,at=(0,0,0)):
        bpy.ops.import_scene.fbx(filepath=f'{O}/{n}.fbx'); new=list(bpy.context.selected_objects)
        m=bpy.data.materials.new(n); m.use_nodes=True; p=next(x for x in m.node_tree.nodes if x.type=='BSDF_PRINCIPLED'); t=m.node_tree.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(f'{O}/{n}_color.jpg'); m.node_tree.links.new(t.outputs[0],p.inputs['Base Color']); p.inputs['Roughness'].default_value=.8
        for o in new:
            if o.type=='MESH': o.data.materials.clear(); o.data.materials.append(m)
            if o.parent is None: o.location=Vector(o.location)+Vector(at)
    load(n)
    if n=='Hush':
        for q in ('HushFaceLeft','HushFaceRight','HushSkull'): load(q,(0,0,2.24))
    c=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(c); sc.camera=c; c.data.type='ORTHO'; c.data.ortho_scale=h*1.3; c.location=(.9*h,-5,y+.05); c.rotation_euler=(Vector((0,0,y))-c.location).to_track_quat('-Z','Y').to_euler()
    for p,e,s,col in (((-2,-2.4,y+1.6),190,.8,(1,.75,.45)),((2.5,-1,y),14,2,(.5,.6,.9)),((1,2,y+1.5),60,1,(1,.6,.4))):
        l=bpy.data.lights.new('l','AREA'); l.energy=e*h*h; l.size=s; l.color=col; k=bpy.data.objects.new('l',l); k.location=p; k.rotation_euler=(Vector((0,0,y))-Vector(p)).to_track_quat('-Z','Y').to_euler(); sc.collection.objects.link(k)
    sc.world=bpy.data.worlds.new('w'); sc.render.engine='CYCLES'; sc.cycles.samples=32; sc.cycles.use_denoising=True; sc.render.film_transparent=True; sc.render.resolution_x,sc.render.resolution_y=512,704; sc.render.filepath=A+'/tmp.png'; sc.render.image_settings.color_mode='RGBA'; bpy.ops.render.render(write_still=True)
    im=bpy.data.images.load(A+'/tmp.png',check_existing=False); w,hh=im.size; a=np.empty(w*hh*4,np.float32); im.pixels.foreach_get(a); a=a.reshape(hh,w,4)
    Y,X=np.mgrid[0:hh,0:w].astype(np.float32); P=np.stack([X/w,Y/hh*1.375,np.zeros_like(X)],-1)
    # brush strokes: sample the picture a little off, in streaks
    ang=noise(P,5,3)*3; dx=(np.cos(ang)*noise(P,46,1)*7).astype(int); dy=(np.sin(ang)*noise(P,46,2)*7).astype(int); a=a[np.clip(Y.astype(int)+dy,0,hh-1),np.clip(X.astype(int)+dx,0,w-1)]
    q=np.round(a[...,:3]*14)/14; a[...,:3]=a[...,:3]*.5+q*.5; r=np.hypot(X/w-.42,Y/hh-.55); B=srgb(bg)[None,None]*(1.5-1.5*r)[...,None]*(1+.35*fbm(P,9,3,5))[...,None]; al=a[...,3:4]; out=B*(1-al)+a[...,:3]*al
    out*=(1+.06*noise(P*np.array([1,.15,1]),160,6))[...,None]; ck=np.abs(noise(P,26,8)+.4*noise(P,90,9))<.012; out[ck]*=.65; out=out*np.array([1.0,.93,.74])*1.05; out*=np.clip(1.25-r*1.0,.3,1)[...,None]
    f=np.ones((hh,w,4),np.float32); f[...,:3]=np.clip(out,0,1); o=bpy.data.images.new('o',w,hh); o.colorspace_settings.name='Non-Color'; o.pixels.foreach_set(f.ravel()); o.filepath_raw=f'{T}/portrait_{i}.jpg'; o.file_format='JPEG'; o.save()
