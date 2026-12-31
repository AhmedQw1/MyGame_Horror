# Five portraits and six pictures of the old films, from the game's own figures.
import bpy, sys, math, os, numpy as np
from mathutils import Vector, Matrix, Quaternion
A=sys.argv[sys.argv.index('--')+1:]; ART,OUT=A[0],A[1]; ONLY=A[2:] 
def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True); s=bpy.context.scene
    e=[i for i in ['BLENDER_EEVEE','BLENDER_EEVEE_NEXT']]
    for i in e:
        try: s.render.engine=i; break
        except TypeError: pass
    s.eevee.taa_render_samples=24; s.view_settings.view_transform='Standard'; w=bpy.data.worlds.new('w'); s.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.02,.02,.02,1); return s
def mat(name,color=None,tex=None,rough=.8):
    m=bpy.data.materials.new(name); m.use_nodes=True; b=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'); b.inputs['Roughness'].default_value=rough
    if tex: t=m.node_tree.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(tex); m.node_tree.links.new(t.outputs[0],b.inputs['Base Color'])
    elif color: b.inputs['Base Color'].default_value=(*color,1)
    return m
def bring(folder,name,at=(0,0,0),yaw=0,scale=1):
    old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f'{ART}/{folder}/{name}.fbx'); new=[o for o in bpy.data.objects if o not in old]
    base=bpy.data.objects.new(name+'_base',None); bpy.context.scene.collection.objects.link(base); base.location=at; base.rotation_euler=(0,0,math.radians(yaw)); base.scale=(scale,)*3
    for o in new:
        if o.parent is None: o.parent=base
        if o.type=='MESH':
            for i,m in enumerate(o.data.materials):
                n=m.name.split('.')[0] if m else name; p=None
                for d in ('Characters','Props'):
                    for x in ('jpg','png'):
                        q=f'{ART}/{d}/{n}_color.{x}'
                        if os.path.exists(q): p=p or q
                solid={'HushMouth':(.02,.005,.005),'HushApron':(.12,.09,.07),'HushTape':(.6,.55,.35),'HushThread':(.02,.02,.02),'chrome':(.6,.6,.6),'PersonTag':(.7,.6,.4)}.get(n,(.4,.36,.3)); o.data.materials[i]=mat(n+'_',solid,p)
    arm=next((o for o in new if o.type=='ARMATURE'),None); mesh=[o for o in new if o.type=='MESH']
    if folder=='Props':
        bpy.context.view_layer.update(); c=[o.matrix_world@v.co for o in mesh for v in o.data.vertices]; base.location+=Vector(at)-Vector(((min(q.x for q in c)+max(q.x for q in c))/2,(min(q.y for q in c)+max(q.y for q in c))/2,min(q.z for q in c)))
    return base,arm,mesh
def turn(arm,bone,axis,deg):
    """Turns a bone around an axis of the room, around its own joint."""
    bpy.context.view_layer.update(); p=arm.pose.bones[bone]; w=arm.matrix_world@p.matrix; o=w.to_translation(); r=Matrix.Rotation(math.radians(deg),4,Vector(axis)); p.matrix=arm.matrix_world.inverted()@(Matrix.Translation(o)@r@Matrix.Translation(-o)@w); bpy.context.view_layer.update()
def down(arm,l=72,r=72,bend=12):
    turn(arm,'upperarm_l',(0,1,0),l); turn(arm,'upperarm_r',(0,1,0),-r); turn(arm,'lowerarm_l',(1,0,0),-bend); turn(arm,'lowerarm_r',(1,0,0),-bend)
def cut(mesh,bones,keep):
    """Takes the head off a body, or keeps only the head."""
    for o in mesh:
        ids=[g.index for g in o.vertex_groups if g.name in bones]; import bmesh; b=bmesh.new(); b.from_mesh(o.data); l=b.verts.layers.deform.active; kill=[v for v in b.verts if (sum(v[l].get(i,0) for i in ids)>.5)!=keep]; bmesh.ops.delete(b,geom=kill,context='VERTS'); b.to_mesh(o.data); b.free()
def box(at,size,color,rot=(0,0,0),rough=.9): bpy.ops.mesh.primitive_cube_add(size=1,location=at,rotation=rot); o=bpy.context.object; o.scale=size; o.data.materials.append(mat('box',color,None,rough)); return o
def drape(y,x0,x1,z1,color,folds=.32,z0=0):
    n=int((x1-x0)/.03); v=[];f=[]
    for i in range(n+1):
        x=x0+(x1-x0)*i/n; d=math.sin(x/folds*2*math.pi)*.09+math.sin(x*2.1)*.04
        v+=[(x,y+d,z0),(x,y+d,z1)]
    for i in range(n): f.append((2*i,2*i+2,2*i+3,2*i+1))
    m=bpy.data.meshes.new('drape'); m.from_pydata(v,[],f); [setattr(p,'use_smooth',True) for p in m.polygons]; o=bpy.data.objects.new('drape',m); bpy.context.scene.collection.objects.link(o); m.materials.append(mat('cloth',color)); return o
def lamp(at,aim,power,size=.6,angle=60):
    l=bpy.data.lights.new('l','SPOT'); l.energy=power; l.spot_size=math.radians(angle); l.spot_blend=.6; l.shadow_soft_size=size; o=bpy.data.objects.new('l',l); bpy.context.scene.collection.objects.link(o); o.location=at; o.rotation_euler=(Vector(aim)-Vector(at)).to_track_quat('-Z','Y').to_euler()
def shoot(s,name,at,aim,lens,w,h,tone,noise=.05,vig=.75,scratch=0,blur=0,roll=0):
    c=bpy.data.cameras.new('c'); c.lens=lens; o=bpy.data.objects.new('c',c); s.collection.objects.link(o); o.location=at; q=(Vector(aim)-Vector(at)).to_track_quat('-Z','Y'); o.rotation_euler=(q@Quaternion((0,0,1),math.radians(roll))).to_euler(); s.camera=o; s.render.resolution_x=w; s.render.resolution_y=h; s.render.filepath=f'{OUT}/raw_{name}.png'; s.render.image_settings.file_format='PNG'; bpy.ops.render.render(write_still=True)
    im=bpy.data.images.load(s.render.filepath); p=np.empty(w*h*4,dtype=np.float32); im.pixels.foreach_get(p); p=p.reshape(h,w,4); g=p[...,0]*.25+p[...,1]*.6+p[...,2]*.15; lo,hi=np.percentile(g,1),np.percentile(g,99.3); g=np.clip((g-lo)/(hi-lo+1e-4),0,1)**.92
    r=np.random.default_rng(sum(map(ord,name)))
    for _ in range(blur): g=(np.roll(g,1,0)+np.roll(g,-1,0)+np.roll(g,1,1)+np.roll(g,-1,1)+g*2)/6
    y,x=np.mgrid[0:h,0:w]; d=((x/w-.5)**2+(y/h-.5)**2)/.5; g=g*(1-vig*d**.9)+r.normal(0,noise,(h,w))*(.5+g*.5)
    for _ in range(scratch): a=int(r.integers(0,w)); b=int(r.integers(0,h)); l=int(r.integers(h//5,h)); g[b:b+l,a:a+1]+=r.uniform(.1,.35)
    for _ in range(scratch*3): a=int(r.integers(3,w-3)); b=int(r.integers(3,h-3)); g[b-1:b+int(r.integers(1,3)),a-1:a+int(r.integers(1,3))]=r.choice([.02,.85])
    g=np.clip(g*.94+.045,0,1)[...,None]; col=np.clip(np.array(tone[0])*(1-g)+np.array(tone[1])*g,0,1); out=np.concatenate([col,np.ones((h,w,1))],2).astype(np.float32); n=bpy.data.images.new('o',w,h); n.pixels.foreach_set(out.ravel()); n.filepath_raw=f'{OUT}/{name}_color.png' if name.startswith('Portrait') else f'{OUT}/{name}.png'; n.file_format='PNG'; n.save(); os.remove(s.render.filepath); print('DONE',name,round(float(lo),3),round(float(hi),3))
SEPIA=((.07,.045,.03),(.86,.76,.58)); GRAY=((.02,.02,.02),(1,.98,.94))
def studio(): box((0,1.6,1.5),(8,.05,6),(.28,.26,.23)); box((0,0,-.03),(8,6,.06),(.2,.18,.16)); lamp((-1.6,-2.6,3.0),(0,0,1.4),420); lamp((2.4,-2.2,1.9),(0,0,1.3),110); lamp((1.4,1.2,3.2),(0,0,1.6),160)
def portrait(year):
    s=reset(); studio(); at,aim,lens=(0,-3.4,1.62),(0,0,1.45),62
    if year in (1931,1938):
        b,a,m=bring('Characters','Person'); down(a,66,70,10)
        if year==1931: turn(a,'head',(0,1,0),4); turn(a,'lowerarm_l',(1,0,0),-62); turn(a,'lowerarm_l',(0,0,1),-20); h,_,_=bring('Props','SuitGrin_Head',(.5,-.12,.86),8,.62)
        else:
            cut(m,('head','neck_01'),True); b.location=(0,-.02,-.05); b2,a2,m2=bring('Characters','SuitGrin'); cut(m2,('head',),False); down(a2,66,66,8); at,aim=(0,-3.5,1.66),(0,0,1.5)
    else:
        b,a,m=bring('Characters','SuitGrin'); down(a,68,68,6)
        if year==1946: turn(a,'head',(0,1,0),-7); turn(a,'upperarm_r',(0,1,0),0); aim=(0,0,1.62); at=(0,-3.5,1.7)
        if year==1953: turn(a,'head',(0,1,0),11); turn(a,'spine_02',(1,0,0),6); at,aim=(0,-2.9,1.66),(0,-.05,1.66)
        if year==1961: turn(a,'spine_02',(1,0,0),14); turn(a,'head',(1,0,0),-4); turn(a,'head',(0,1,0),17); at,aim,lens=(.06,-1.75,1.62),(0,-.2,1.72),50
    shoot(s,f'Portrait_{year}',at,aim,lens,460,540,SEPIA,.035,.55 if year<1950 else .9,3)
def stage(light=900): drape(1.4,-5,5,5,(.3,.05,.06)); box((0,0,-.05),(12,6,.1),(.22,.14,.08)); lamp((0,-5,4.4),(0,0,1.2),light,.2,34); lamp((-3,-2,4),(0,1,1),130)
def film(i):
    s=reset(); W,H=640,480; k=dict(noise=.07,vig=.95,scratch=7,blur=1)
    if i==0:
        for r in range(4):
            for c in range(-4,5):
                n=['SuitGrin_Head','SuitRabbit_Head','SuitGoat_Head'][(c*5+r*2)%3]; bring('Props',n,(c*.95+(r%2)*.4,r*1.25,.75+r*.42),(c*7+r*13)%17-8); box((c*.95+(r%2)*.4,r*1.25+.3,.55+r*.42),(.8,.12,1.0),(.25,.05,.05))
        lamp((0,-6,1.8),(0,1,1),500,.2,70); shoot(s,'Frame_0',(-.4,-5.2,1.75),(0,1.2,1.35),42,W,H,GRAY,**k)
    if i==1: stage(1300); b,a,m=bring('Characters','Hush'); down(a,76,76,4); shoot(s,'Frame_1',(0,-8.6,1.5),(0,0,1.5),46,W,H,GRAY,**k)
    if i==2: stage(500); b,a,m=bring('Characters','Hush'); down(a,76,76,4); turn(a,'head',(0,1,0),9); lamp((-.6,-1.7,1.3),(0,0,2.4),70,.05,60); shoot(s,'Frame_2',(.05,-1.35,2.28),(0,-.05,2.36),46,W,H,GRAY,**k)
    if i==3: stage(1200); b,a,m=bring('Characters','SuitRabbit'); down(a,70,-52,0); turn(a,'lowerarm_r',(0,1,0),34); turn(a,'head',(0,1,0),-9); shoot(s,'Frame_3',(0,-5.0,1.4),(0,0,1.35),46,W,H,GRAY,**k)
    if i==4: stage(900); b,a,m=bring('Characters','Hush'); down(a,76,40,0); turn(a,'upperarm_r',(1,0,0),-62); turn(a,'lowerarm_r',(1,0,0),-88); turn(a,'lowerarm_r',(0,0,1),38); shoot(s,'Frame_4',(0,-3.5,2.05),(0,0,2.05),50,W,H,GRAY,**k)
    if i==5:
        stage(1500); 
        for n,x in (('SuitGrin',-1.45),('SuitRabbit',0),('SuitGoat',1.45)): b,a,m=bring('Characters',n,(x,-.6,0)); down(a,72,72,6); turn(a,'spine_01',(1,0,0),34); turn(a,'head',(1,0,0),16)
        b,a,m=bring('Characters','Hush',(.7,.65,0)); down(a,78,78,0); turn(a,'head',(0,1,0),-7); shoot(s,'Frame_5',(0,-7.2,1.6),(0,0,1.35),44,W,H,GRAY,**k)
for y in (1931,1938,1946,1953,1961):
    if not ONLY or str(y) in ONLY: portrait(y)
for i in range(6):
    if not ONLY or str(i) in ONLY: film(i)
