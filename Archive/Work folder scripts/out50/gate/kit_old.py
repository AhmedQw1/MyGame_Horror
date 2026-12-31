import bpy, sys, math, random, os
from mathutils import Vector as Ve, Matrix, Euler
P="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/"
SF=P+"Art/Surfaces/"; SG=P+"Art/Signs/"; PR=P+"Art/Props/"
pi=math.pi; sin=math.sin; cos=math.cos
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene; col=sc.collection; mats={}; imgs={}
def lin(h): 
    c=[int(h[i:i+2],16)/255 for i in (0,2,4)]; return tuple(x/12.92 if x<=.04045 else ((x+.055)/1.055)**2.4 for x in c)+(1,)
def img(path,data=False):
    k=(path,data)
    if k not in imgs:
        i=bpy.data.images.load(path); 
        if data: i.colorspace_settings.name='Non-Color'
        imgs[k]=i
    return imgs[k]
def shader(name):
    m=bpy.data.materials.new(name); m.use_nodes=True; nt=m.node_tree; b=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED'); return m,nt,b
def surf(name,tex,size,tint=None,amount=1.0,bump=.02,dirt=.35,gain=1.0,rough=None):
    """photographed surface, laid on in world space, with grime low down and in patches"""
    m,nt,b=shader(name); N=nt.nodes.new; L=nt.links.new
    g=N('ShaderNodeNewGeometry'); mp=N('ShaderNodeMapping'); mp.inputs['Scale'].default_value=(1/size,)*3; L(g.outputs['Position'],mp.inputs[0])
    def T(suf,data):
        t=N('ShaderNodeTexImage'); t.image=img(SF+tex+suf,data); t.projection='BOX'; t.projection_blend=.15; L(mp.outputs[0],t.inputs[0]); return t
    c=T('_color.jpg',False); out=c.outputs[0]
    if tint:
        bw=N('ShaderNodeRGBToBW'); L(out,bw.inputs[0]); mul=N('ShaderNodeMix'); mul.data_type='RGBA'; mul.blend_type='MULTIPLY'; mul.inputs[0].default_value=1
        ma=N('ShaderNodeMath'); ma.operation='MULTIPLY'; ma.inputs[1].default_value=2.6*gain; L(bw.outputs[0],ma.inputs[0]); L(ma.outputs[0],mul.inputs[6]); mul.inputs[7].default_value=lin(tint)
        mx=N('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs[0].default_value=amount; L(out,mx.inputs[6]); L(mul.outputs[2],mx.inputs[7]); out=mx.outputs[2]
    if dirt:
        n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=.9; n.inputs['Detail'].default_value=8; ms=N('ShaderNodeMapping'); ms.inputs['Scale'].default_value=(1.6,1.6,.35); L(g.outputs['Position'],ms.inputs[0]); L(ms.outputs[0],n.inputs['Vector'])
        r=N('ShaderNodeMapRange'); r.inputs[1].default_value=.42; r.inputs[2].default_value=.72; r.inputs[3].default_value=0; r.inputs[4].default_value=dirt*1.6; L(n.outputs[0],r.inputs[0])
        d=N('ShaderNodeMix'); d.data_type='RGBA'; d.clamp_factor=True; L(r.outputs[0],d.inputs[0]); L(out,d.inputs[6]); d.inputs[7].default_value=(.012,.013,.012,1); out=d.outputs[2]
    L(out,b.inputs['Base Color'])
    if rough is None:
        a=T('_arm.jpg',True); se=N('ShaderNodeSeparateColor'); L(a.outputs[0],se.inputs[0]); L(se.outputs[1],b.inputs['Roughness'])
    else: b.inputs['Roughness'].default_value=rough
    if bump and os.path.exists(SF+tex+'_height.jpg'):
        h=T('_height.jpg',True); bu=N('ShaderNodeBump'); bu.inputs['Distance'].default_value=bump; bu.inputs['Strength'].default_value=1; L(h.outputs[0],bu.inputs['Height']); L(bu.outputs[0],b.inputs['Normal'])
    mats[name]=m; return m
def rusty(name,paint,rust=.45,rough=.75,scale=1.0):
    """old paint over rusty iron, chipped"""
    m,nt,b=shader(name); N=nt.nodes.new; L=nt.links.new; g=N('ShaderNodeNewGeometry')
    t=N('ShaderNodeTexImage'); t.image=img(SF+'rusty_metal_02_color.jpg'); t.projection='BOX'; t.projection_blend=.2; L(g.outputs['Position'],t.inputs[0])
    n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=3.2*scale; n.inputs['Detail'].default_value=12; n.inputs['Roughness'].default_value=.72; ms=N('ShaderNodeMapping'); ms.inputs['Scale'].default_value=(1.5,1.5,.6); L(g.outputs['Position'],ms.inputs[0]); L(ms.outputs[0],n.inputs['Vector'])
    r=N('ShaderNodeMapRange'); r.inputs[1].default_value=1-rust-.03; r.inputs[2].default_value=1-rust+.02; L(n.outputs[0],r.inputs[0])
    n2=N('ShaderNodeTexNoise'); n2.inputs['Scale'].default_value=1.3; n2.inputs['Detail'].default_value=6; L(g.outputs['Position'],n2.inputs['Vector'])
    sh=N('ShaderNodeMix'); sh.data_type='RGBA'; L(n2.outputs[0],sh.inputs[0]); c=lin(paint); sh.inputs[6].default_value=tuple(x*.35 for x in c[:3])+(1,); sh.inputs[7].default_value=tuple(min(1,x*1.35) for x in c[:3])+(1,)
    d=N('ShaderNodeMix'); d.data_type='RGBA'; L(r.outputs[0],d.inputs[0]); L(sh.outputs[2],d.inputs[6]); rk=N('ShaderNodeMix'); rk.data_type='RGBA'; rk.blend_type='MULTIPLY'; rk.inputs[0].default_value=1; L(t.outputs[0],rk.inputs[6]); rk.inputs[7].default_value=(.20,.155,.135,1); L(rk.outputs[2],d.inputs[7]); L(d.outputs[2],b.inputs['Base Color']); b.inputs['Roughness'].default_value=rough
    bu=N('ShaderNodeBump'); bu.invert=True; bu.inputs['Distance'].default_value=.004; L(r.outputs[0],bu.inputs['Height']); L(bu.outputs[0],b.inputs['Normal']); mats[name]=m; return m
def plain(name,h,rough=.8,em=0):
    m,nt,b=shader(name); b.inputs['Base Color'].default_value=lin(h); b.inputs['Roughness'].default_value=rough
    if em: b.inputs['Emission Color'].default_value=lin(h); b.inputs['Emission Strength'].default_value=em
    mats[name]=m; return m
def picture(path,em=0,a=False,dim=1):
    k='pic'+path+str(em)
    if k in mats: return mats[k]
    m,nt,b=shader(k); t=nt.nodes.new('ShaderNodeTexImage'); t.image=img(path); nt.links.new(t.outputs[0],b.inputs['Base Color']); b.inputs['Roughness'].default_value=.85
    if a: nt.links.new(t.outputs[1],b.inputs['Alpha'])
    if em: nt.links.new(t.outputs[0],b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value=em
    mats[k]=m; return m
def M(x): return mats[x] if isinstance(x,str) else x
def add(o,mat,par=None):
    col.objects.link(o)
    if mat is not None: o.data.materials.append(M(mat))
    if par: o.parent=par
    return o
def mesh(name,v,f,mat,smooth=False,par=None,uv=None):
    me=bpy.data.meshes.new(name); me.from_pydata([tuple(x) for x in v],[],f); 
    if uv:
        l=me.uv_layers.new(); 
        for p in me.polygons:
            for li in p.loop_indices: l.data[li].uv=uv[me.loops[li].vertex_index]
    if smooth: 
        for p in me.polygons: p.use_smooth=True
    me.update(); return add(bpy.data.objects.new(name,me),mat,par)
def box(mat,c,s,rot=(0,0,0),par=None,bev=.008):
    x,y,z=[a/2 for a in s]; v=[(i*x,j*y,k*z) for i in(-1,1) for j in(-1,1) for k in(-1,1)]; f=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
    o=mesh('box',v,f,mat,par=par); o.location=c; o.rotation_euler=[math.radians(a) for a in rot]
    if bev and min(s)>.03: b=o.modifiers.new('b','BEVEL'); b.width=min(bev,min(s)*.2); b.segments=1
    return o
def face(mat,c,w,h,rot=(0,0,0),par=None):
    o=mesh('face',[(-w/2,0,-h/2),(w/2,0,-h/2),(w/2,0,h/2),(-w/2,0,h/2)],[(0,1,2,3)],mat,par=par,uv=[(0,0),(1,0),(1,1),(0,1)]); o.location=c; o.rotation_euler=[math.radians(a) for a in rot]; return o
def lathe(mat,c,prof,rot=(0,0,0),seg=28,par=None,smooth=True):
    v=[];f=[];n=len(prof)
    for i in range(seg):
        a=2*pi*i/seg
        for h,r in prof: v.append((r*cos(a),r*sin(a),h))
    for i in range(seg):
        for k in range(n-1): a=i*n+k;b=((i+1)%seg)*n+k; f.append((a,b,b+1,a+1))
    o=mesh('lathe',v,f,mat,smooth,par); o.location=c; o.rotation_euler=[math.radians(a) for a in rot]
    if smooth: 
        m=o.modifiers.new('e','EDGE_SPLIT'); m.split_angle=math.radians(38)
    return o
def ball(mat,c,s,par=None,rot=(0,0,0)):
    p=[(-cos(i*pi/14),sin(i*pi/14)) for i in range(15)]; o=lathe(mat,c,p,rot,28,par,True); o.scale=[a/2 for a in s]; return o
def tube(mat,pts,r,par=None,smooth=True,cyc=False,res=3):
    cu=bpy.data.curves.new('t','CURVE'); cu.dimensions='3D'; cu.bevel_depth=r; cu.bevel_resolution=res; cu.resolution_u=6
    if smooth and len(pts)>2:
        s=cu.splines.new('BEZIER'); s.bezier_points.add(len(pts)-1)
        for b,p in zip(s.bezier_points,pts): b.co=p; b.handle_left_type=b.handle_right_type='AUTO'
    else:
        s=cu.splines.new('POLY'); s.points.add(len(pts)-1)
        for b,p in zip(s.points,pts): b.co=(*p,1)
    s.use_cyclic_u=cyc; cu.use_fill_caps=not cyc; return add(bpy.data.objects.new('t',cu),mat,par)
def plate(mat,loops,c,thick=.04,rot=(90,0,0),par=None,bev=.006,smooth=()):
    """a sheet cut out of iron: first loop outside, the others are holes. x right, y up"""
    cu=bpy.data.curves.new('p','CURVE'); cu.dimensions='2D'; cu.fill_mode='BOTH'; cu.extrude=thick/2; cu.bevel_depth=bev; cu.bevel_resolution=1; cu.resolution_u=8
    for l in loops:
        s=cu.splines.new('POLY'); s.points.add(len(l)-1)
        for b,p in zip(s.points,l): b.co=(p[0],p[1],0,1)
        s.use_cyclic_u=True
    o=add(bpy.data.objects.new('p',cu),mat,par); o.location=c; o.rotation_euler=[math.radians(a) for a in rot]; return o
def oval(x,y,w,h,n=28,a0=0,a1=360,rot=0):
    r=math.radians(rot); l=[]
    for i in range(n+(a1-a0<360)):
        a=math.radians(a0+(a1-a0)*i/n); px,py=w/2*cos(a),h/2*sin(a); l.append((x+px*cos(r)-py*sin(r),y+px*sin(r)+py*cos(r)))
    return l
FT={}
def text(s,mat,c,size,font='rock',rot=(90,0,0),ext=.02,par=None,bev=.003,sp=1,w=None):
    p={'rock':'C:/Windows/Fonts/ROCKB.TTF','wide':'C:/Windows/Fonts/ROCKEB.TTF','play':'C:/Windows/Fonts/PLAYBILL.TTF','sans':P+'Resources/Fonts/BarlowCondensed-Bold.ttf','type':P+'Resources/Fonts/CourierPrime-Bold.ttf','geo':'C:/Windows/Fonts/georgiab.ttf'}[font]
    if not os.path.exists(p): p='C:/Windows/Fonts/georgiab.ttf'
    if p not in FT: FT[p]=bpy.data.fonts.load(p)
    cu=bpy.data.curves.new('x','FONT'); cu.body=s; cu.font=FT[p]; cu.size=size; cu.align_x='CENTER'; cu.align_y='CENTER'; cu.extrude=ext; cu.bevel_depth=bev; cu.space_character=sp
    o=add(bpy.data.objects.new('x',cu),mat,par); o.location=c; o.rotation_euler=[math.radians(a) for a in rot]
    if w:
        bpy.context.view_layer.update(); k=o.dimensions.x; 
        if k: o.scale=(w/k,1,1)
    return o
def arc_text(s,mat,c,r,size,span,font='rock',ext=.02,par=None,ry=None):
    n=len(s); ry=ry or r
    for i,ch in enumerate(s):
        if ch==' ': continue
        a=math.radians(90+span/2-span*i/(n-1)); x=c[0]+r*cos(a); z=c[2]+ry*sin(a); tilt=math.degrees(math.atan2(cos(a)/r,sin(a)/ry)); text(ch,mat,(x,c[1],z),size,font,(90,tilt,0),ext,par)
def group(c=(0,0,0),yaw=0):
    o=bpy.data.objects.new('g',None); col.objects.link(o); o.location=c; o.rotation_euler=(0,0,math.radians(yaw)); return o
def light(kind,c,power,color='FFB36B',to=None,size=.12,angle=100,blend=.6,par=None):
    l=bpy.data.lights.new('l',kind); l.energy=power; l.color=lin(color)[:3]
    if kind=='SPOT': l.spot_size=math.radians(angle); l.spot_blend=blend
    if kind!='SUN': l.shadow_soft_size=size
    o=bpy.data.objects.new('l',l); col.objects.link(o); o.location=c
    if to: o.rotation_euler=(Ve(to)-Ve(c)).to_track_quat('-Z','Y').to_euler()
    if par: o.parent=par
    return o
def bulb(c,on=True,s=.085,par=None):
    ball('bulb' if on else 'dead bulb',c,(s,s,s*1.15),par)
def goose(x,z,y=0,reach=.75,on=True,power=60,par=None):
    d=lambda a,b:(x,y-a,z+b)
    lathe('iron',(x,y,z),[(0,.08),(.03,.08),(.05,.03)],(90,0,0),14,par); tube('iron',[d(0,0),d(.14,.02),d(.26,.34),d(reach*.86,.42),d(reach,.12)],.018,par)
    lathe('black iron',d(reach,.13),[(0,.02),(-.05,.05),(-.09,.13),(-.16,.21),(-.165,.2),(-.1,.12),(-.06,.02)],(0,0,0),24,par)
    if on: bulb(d(reach,-.02),True,.1,par); light('SPOT',d(reach,-.06),power,'FFB36B',(x,y-reach*.75,z-3),.05,150,.8,par)
    else: bulb(d(reach,-.02),False,.1,par)
def load(name,c,yaw=0,scale=1.0,par=None):
    before=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=PR+name+'.fbx'); new=[o for o in bpy.data.objects if o not in before]; e=group(c,yaw); e.scale=(scale,)*3
    for o in new:
        if o.parent is None: o.parent=e
        if o.type=='MESH':
            o.data.materials.clear(); b=name.split('_mid')[0].split('_far')[0]; 
            for ext in('_color.jpg','_0_color.jpg','_color.png'):
                if os.path.exists(PR+b+ext): o.data.materials.append(picture(PR+b+ext,a=ext.endswith('png'))); break
    return e
