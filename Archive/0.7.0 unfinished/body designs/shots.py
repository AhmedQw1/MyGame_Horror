import sys; H=__file__.replace('\\','/').rsplit('/',1)[0]; sys.path.insert(0,H); from body import *
which=sys.argv[sys.argv.index('--')+1]; only=sys.argv[sys.argv.index('--')+2:] 
rig,old,parts,M,d=build(which)
# weights: nearest point of the old body, but each piece only from the bones that can move it
from mathutils.kdtree import KDTree
bones=[g.name for g in old.vertex_groups]; src=[v for v in old.data.vertices]
def tree(ok):
    pts=[]
    for v in src:
        gs=[(bones[g.group],g.weight) for g in v.groups]
        if gs and ok(max(gs,key=lambda g:g[1])[0]): pts.append((v.co.copy(),gs))
    t=KDTree(len(pts)); [t.insert(p[0],i) for i,p in enumerate(pts)]; t.balance(); return t,pts
arm=lambda s:(lambda b:b.endswith(s) and any(k in b for k in('arm','hand','clav','index','middle','ring','pinky','thumb')))
core=lambda b:b.startswith('spine') or b=='pelvis' or b.startswith('neck')
T={'arm_l':tree(arm('_l')),'arm_r':tree(arm('_r')),'core':tree(core),'legs_l':tree(lambda b:b in('thigh_l','calf_l','foot_l','ball_l','pelvis')),'legs_r':tree(lambda b:b in('thigh_r','calf_r','foot_r','ball_r','pelvis')),'all':tree(lambda b:True)}
fing={}
for o in parts:
    n=o.name.split('.')[0]; o.vertex_groups.clear(); G={}
    def put(i,b,w):
        if b not in G: G[b]=o.vertex_groups.new(name=b)
        G[b].add([i],w,'ADD')
    for v in o.data.vertices:
        p=v.co; s='_l' if p.x>0 else '_r'
        if n in('Head','Mouth','Tooth','Stitch','Seam','Eye'): put(v.index,'head',1); continue
        if n in('Neck','Cord'):
            t=smooth(2.33,2.43,p.z); u=smooth(2.16,2.24,p.z); put(v.index,'head',t); put(v.index,'neck_01',(1-t)*u); put(v.index,'spine_03',(1-t)*(1-u)); continue
        if n in('Collar','Hook') or n=='Tape' and p.z>2.14: put(v.index,'spine_03',1); continue
        if n=='Hand':
            q=p.copy(); x=abs(q.x)-.12; k=x-1.33; q.x=(1.33+k/1.45 if k>0 else x)*(1 if p.x>0 else -1); 
        else: q=p
        side=n in('Sleeve','Cuff','Wrist','Hand') or n in('Patch','Mend') and abs(p.x)>.45
        if side and n!='Hand':
            x=abs(p.x); e=smooth(.575,.695,x); w=smooth(1.08,1.16,x); c=smooth(.30,.20,x); put(v.index,'clavicle'+s,c*.6); put(v.index,'spine_03',c*.4); put(v.index,'upperarm'+s,(1-c)*(1-e)); put(v.index,'lowerarm'+s,(1-c)*e*(1-w)); put(v.index,'hand'+s,(1-c)*e*w); continue
        if n in('Trouser','Sock','Shoe'):
            z=p.z; kn=smooth(.70,.83,z); hp=smooth(1.24,1.44,z)*.7
            if n=='Shoe': bl=smooth(-.15,-.24,p.y); put(v.index,'foot'+s,1-bl); put(v.index,'ball'+s,bl); continue
            an=smooth(.20,.11,z); put(v.index,'pelvis',hp); put(v.index,'thigh'+s,(1-hp)*kn); put(v.index,'calf'+s,(1-hp)*(1-kn)*(1-an)); put(v.index,'foot'+s,(1-hp)*(1-kn)*an); continue
        if n in('Jacket','Button','Patch','Mend','Tape'):
            z=p.z; S_=[('pelvis',1.46),('spine_01',1.66),('spine_02',1.86),('spine_03',2.04)]; leg=smooth(1.34,.8,z)*.8*(1 if which=='B' else .6); r=1-leg
            if leg>0: a=smooth(-.10,.10,p.x); put(v.index,'thigh_l',leg*a); put(v.index,'thigh_r',leg*(1-a))
            for i,(b,c) in enumerate(S_):
                lo=S_[i-1][1] if i else -9; hi=S_[i+1][1] if i<3 else 99; w=(z-lo)/(c-lo) if lo<z<=c and i else 1 if (i==0 and z<=c) or (i==3 and z>c) else (hi-z)/(hi-c) if c<z<hi else 0
                if w>0: 
                    cl=smooth(.12,.24,abs(p.x))*smooth(2.0,2.1,z)*.5 if b=='spine_03' else 0; put(v.index,b,w*r*(1-cl)); cl and put(v.index,'clavicle'+s,w*r*cl)
            continue
        t,pts=T['arm'+s] if n=='Hand' else T['all']; sm={}
        for c,i,dist in t.find_n(q,4):
            for b,w in pts[i][1]: sm[b]=sm.get(b,0)+w/(dist+.002)
        tot=sum(sm.values()); [put(v.index,b,w/tot) for b,w in sm.items() if w/tot>.01]
    m=o.modifiers.new('a','ARMATURE'); m.object=rig
old.hide_render=True; old.hide_viewport=True
R=rig.pose.bones
def turn(b,axis,deg):
    bpy.context.view_layer.update(); p=R[b]; M_=p.matrix.copy(); h=M_.translation.copy(); p.matrix=Matrix.Translation(h)@Matrix.Rotation(radians(deg),4,axis)@Matrix.Translation(-h)@M_
def rest():
    for b in R: b.matrix_basis=Matrix()
def stand(bend=1,tilt=0,up=0,arms=0):
    rest(); turn('spine_01','X',9*bend); turn('spine_02','X',10*bend); turn('spine_03','X',12*bend); turn('neck_01','X',16*bend); turn('head','X',-(30 if which!='C' else 16)*bend+up); turn('head','Y',tilt)
    for s,g in(('_l',1),('_r',-1)):
        turn('clavicle'+s,'Y',(10 if which!='C' else -5)*g); turn('upperarm'+s,'Y',(74 if which!='C' else 80)*g); turn('upperarm'+s,'X',-14-arms*(g<0)*25); turn('lowerarm'+s,'X',-16-arms*(g<0)*65); turn('hand'+s,'X',-4)
        for i,f in enumerate(('index','middle','ring','pinky')):
            for j in(1,2,3): turn('%s_0%d%s'%(f,j,s),'X',-(5+3*i)); turn('%s_0%d%s'%(f,j,s),'Y',(5+i*2)*g*-0.2)
        turn('thigh'+s,'X',-5); turn('calf'+s,'X',7); turn('foot'+s,'X',-2)
sc=bpy.context.scene; sc.render.engine='CYCLES'; sc.cycles.use_denoising=True; sc.view_settings.view_transform='AgX' 
try:
    p=bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type='OPTIX'; p.get_devices(); [setattr(x,'use',True) for x in p.devices]; sc.cycles.device='GPU'
except Exception as e: print('no gpu',e)
W=bpy.data.worlds.new('w'); sc.world=W; W.use_nodes=True; bg=W.node_tree.nodes['Background']
cam=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',cam); sc.collection.objects.link(co); sc.camera=co; stuff=[]
def lamp(kind,at,to,e,size=1,col=(1,1,1)):
    l=bpy.data.lights.new('l',kind); l.energy=e; l.color=col
    if kind=='AREA': l.size=size
    elif kind=='SPOT': l.spot_size=radians(size); l.shadow_soft_size=.08; l.spot_blend=.6
    o=bpy.data.objects.new('l',l); sc.collection.objects.link(o); o.location=at; o.rotation_euler=(Vector(to)-Vector(at)).to_track_quat('-Z','Y').to_euler(); stuff.append(o)
def box(a,b,m):
    x0,y0,z0=a;x1,y1,z1=b; o=mesh('Wall',[(x0,y0,z0),(x1,y0,z0),(x1,y1,z0),(x0,y1,z0),(x0,y0,z1),(x1,y0,z1),(x1,y1,z1),(x0,y1,z1)],[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],m); o.data.shade_flat(); stuff.append(o)
def clear():
    for o in stuff: bpy.data.objects.remove(o)
    stuff.clear(); 
def scream(v):
    for o in parts:
        if o.data.shape_keys and 'Scream' in o.data.shape_keys.key_blocks: o.data.shape_keys.key_blocks['Scream'].value=v
def shot(name,at,to,lens,w,h,sm=28):
    if only and name not in only: return
    sc.render.resolution_x=w; sc.render.resolution_y=h; sc.cycles.samples=sm; cam.lens=lens; co.location=at; co.rotation_euler=(Vector(to)-Vector(at)).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=H+'/'+which+'_'+name+'.png'; bpy.ops.render.render(write_still=True)
def world(c,s): bg.inputs[0].default_value=(*c,1); bg.inputs[1].default_value=s
scream(0); stand(); world((.2,.23,.27),.55); lamp('AREA',(-2.2,-3,3.4),(0,0,1.5),300,1.2,(1,.93,.82)); lamp('AREA',(2.6,1.6,3),(0,0,1.6),160,1,(.65,.8,1))
shot('front',(-.9,-6.2,1.6),(0,-.15,1.24),64,720,1200); shot('side',(6,-1.6,1.6),(0,-.2,1.24),64,720,1200)
hd=R['head'].matrix.translation.copy()+Vector((0,-.05,.13)); hd=rig.matrix_world@hd
shot('face',hd+Vector((-.16,-1.05,-.05)),hd+Vector((0,0,-.02)),70,900,900,36)
scream(1); clear(); world((.05,.06,.08),.4); lamp('SPOT',hd+Vector((.1,-1.3,-.35)),hd,60,60,(1,.93,.8)); shot('open',hd+Vector((.05,-.72,-.03)),hd+Vector((0,0,-.02)),56,900,900,36); scream(0)
# only the outline
clear(); world((1,1,1),1); 
blk=bpy.data.materials.new('blk'); blk.use_nodes=True; blk.node_tree.nodes.clear(); n=blk.node_tree.nodes; e=n.new('ShaderNodeEmission'); e.inputs[0].default_value=(0,0,0,1); ou=n.new('ShaderNodeOutputMaterial'); blk.node_tree.links.new(e.outputs[0],ou.inputs[0]); sc.view_layers[0].material_override=blk; sc.view_settings.view_transform='Standard'
stand(1,0,0,.0); shot('outline',(-2.4,-5.8,1.5),(0,-.15,1.24),64,720,1200,16); sc.view_layers[0].material_override=None; sc.view_settings.view_transform='AgX'
# at the end of a dark corridor, bending under a door
wall=look('Wall',(.10,.11,.09),.8,.4,20,(.05,.05,.04)); fl=look('Floor',(.05,.045,.04),.35,.3,14,(.03,.025,.02)); fr=look('Frame',(.05,.035,.025),.6)
world((.02,.025,.03),.25); dw=.56; dh=2.30
box((-3,.25,0),(-dw,.42,3.2),wall); box((dw,.25,0),(3,.42,3.2),wall); box((-dw,.25,dh),(dw,.42,3.2),wall); box((-3,-9,-.1),(3,6,0),fl); box((-1.5,-9,0),(-1.4,.25,3.2),wall); box((1.4,-9,0),(1.5,.25,3.2),wall); box((-1.6,-9,3.2),(1.6,6,3.3),wall); box((-3,5,0),(3,5.1,3.2),wall)
for s in(-1,1): box((s*dw-.05,.2,0),(s*dw+.05,.46,dh+.05),fr)
box((-dw-.05,.2,dh),(dw+.05,.46,dh+.1),fr)
lamp('AREA',(.5,3.6,2.9),(0,1.5,0),420,.6,(1,.72,.42)); lamp('SPOT',(.35,-5.6,1.5),(0,0,1.3),260,30,(1,.95,.85))
stand(1.75,16,-10); rig.location.y=.30; shot('door',(-.35,-4.6,1.5),(0,0,1.32),42,900,1200,40)
