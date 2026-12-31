# worn things: carved faces, ivy, rock, plants. Used by tunnel.py and old_gates.py
import numpy as np
NP=np.random.default_rng(7)
def fbm(h,w,cells=4,octs=6,gain=.55,seed=0):
    r=np.random.default_rng(seed); o=np.zeros((h,w)); a=1; t=0
    for k in range(octs):
        ch=max(2,int(cells*h/max(h,w)*2**k)+2); cw=max(2,int(cells*w/max(h,w)*2**k)+2); g=r.random((ch,cw)); y=np.linspace(0,ch-1.001,h); x=np.linspace(0,cw-1.001,w); yi=y.astype(int); xi=x.astype(int); fy=(y-yi)[:,None]; fx=(x-xi)[None,:]; fy=fy*fy*(3-2*fy); fx=fx*fx*(3-2*fx)
        o+=a*((g[yi][:,xi]*(1-fx)+g[yi][:,xi+1]*fx)*(1-fy)+(g[yi+1][:,xi]*(1-fx)+g[yi+1][:,xi+1]*fx)*fy); t+=a; a*=gain
    return o/t
def carve(x,y,eyes='closed',mood=1,wide=.62):
    """height of an old theater mask over its plate, all in half widths"""
    G=lambda q:np.exp(-q); ax=np.abs(x)
    e=1-(x/(.98-.2*np.clip(-y,0,2)**1.6))**2-(y/1.28)**2; h=.62*np.sqrt(np.clip(e,0,1))
    h+=.13*G(((ax-.36)/.3)**2+((y-.47-.05*np.cos(ax*5))/.09)**2)                      # brows
    h-=.24*G((((ax-.39)/.24)**2+((y-.2)/.17)**2)**1.4)                                  # sockets
    if eyes=='closed':
        d=1-((ax-.39)/.2)**2-((y-.2)/.12)**2; h+=.17*np.sqrt(np.clip(d,0,1)); lid=.13+.10*((ax-.39)/.2)**2-.03; h-=.055*G(((y-lid)/.014)**2)*(np.abs(ax-.39)<.21); h-=.03*G(((y-.33)/.014)**2+((ax-.39)/.18)**4)
    else: h-=.45*G((((ax-.39)/.17)**2+((y-.2+.14*mood*(ax-.39))/(.085))**2)**3)
    r=np.clip((.42-y)/.62,0,1)*(y>-.24); h+=r*.30*G((x/(.075+.07*r))**2)+.10*G(((ax-.13)/.07)**2+((y+.17)/.07)**2); h-=.10*G(((ax-.075)/.04)**2+((y+.245)/.03)**2)
    h+=.10*G(((ax-.55)/.2)**2+((y+.17)/.2)**2)
    yc=-.60+mood*.62*(ax**2)*.95; win=1/(1+np.exp((ax-wide)/.02)); op=.035+.05*(1-(ax/wide)**2).clip(0,1)
    h+=win*(.09*G(((y-yc-op-.045)/.05)**2)+.11*G(((y-yc+op+.05)/.06)**2)); h-=win*.20*G(((y-yc)/op)**4)
    h-=.05*G(((ax-(.27+.42*np.clip(-(y+.02),0,1)**.8))/.03)**2)*(y<0)*(y>-.62); h+=.09*G((x/.2)**2+((y+1.0)/.14)**2)
    return h,e
def relief(mat,c,half,eyes='closed',mood=1,wide=.62,n=260,chip=.05,seed=3,rot=(0,0,0),par=None,flat=1.0,plate_edge=True):
    m=int(n*1.32); xs=np.linspace(-1.02,1.02,n); ys=np.linspace(-1.34,1.34,m); X,Y=np.meshgrid(xs,ys); h,e=carve(X,Y,eyes,mood,wide)
    N=fbm(m,n,7,7,.6,seed); h=h*flat+chip*(N-.5)*2; bite=fbm(m,n,5,4,.5,seed+9); h-=chip*3.0*np.clip(bite-.63,0,1)/.1*.35
    keep=e>-.02; idx=-np.ones((m,n),int); idx[keep]=np.arange(keep.sum()); V=np.stack([X[keep]*half,-h[keep]*half,Y[keep]*half],1); a,b,c_,d=idx[:-1,:-1],idx[:-1,1:],idx[1:,1:],idx[1:,:-1]; ok=(a>=0)&(b>=0)&(c_>=0)&(d>=0); F=np.stack([a[ok],b[ok],c_[ok],d[ok]],1)
    o=mesh('relief',V.tolist(),[tuple(f) for f in F.tolist()],mat,True,par); s=o.modifiers.new('s','SOLIDIFY'); s.thickness=.12*half; s.offset=-1; o.location=c; o.rotation_euler=[math.radians(q) for q in rot]; return o
def age(name,streak=.6,moss=.35,low=1.2,mc='39452a',sc='0d0e0c',s=(1.5,1.5,.16)):
    """water runs down it, moss grows where it is wet"""
    m=mats[name]; nt=m.node_tree; N=nt.nodes.new; L=nt.links.new; b=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED'); src=b.inputs['Base Color'].links[0].from_socket; g=N('ShaderNodeNewGeometry')
    def noise(sc_,a,b_,seed):
        mp=N('ShaderNodeMapping'); mp.inputs['Scale'].default_value=sc_; mp.inputs['Location'].default_value=(seed,)*3; L(g.outputs['Position'],mp.inputs[0]); n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=1; n.inputs['Detail'].default_value=9; n.inputs['Roughness'].default_value=.62; L(mp.outputs[0],n.inputs['Vector']); r=N('ShaderNodeMapRange'); r.inputs[1].default_value=a; r.inputs[2].default_value=b_; L(n.outputs[0],r.inputs[0]); return r.outputs[0]
    def mix(fac,k,colr,src):
        q=N('ShaderNodeMath'); q.operation='MULTIPLY'; q.inputs[1].default_value=k; q.use_clamp=True; L(fac,q.inputs[0]); x=N('ShaderNodeMix'); x.data_type='RGBA'; L(q.outputs[0],x.inputs[0]); L(src,x.inputs[6]); x.inputs[7].default_value=lin(colr); return x.outputs[2]
    if streak: src=mix(noise(s,.45,.68,3),streak,sc,src)
    if moss:
        z=N('ShaderNodeSeparateXYZ'); L(g.outputs['Normal'],z.inputs[0]); up=N('ShaderNodeMapRange'); up.inputs[1].default_value=.1; up.inputs[2].default_value=.9; L(z.outputs[2],up.inputs[0])
        p=N('ShaderNodeSeparateXYZ'); L(g.outputs['Position'],p.inputs[0]); lo=N('ShaderNodeMapRange'); lo.inputs[1].default_value=low; lo.inputs[2].default_value=0; lo.inputs[4].default_value=.8; L(p.outputs[2],lo.inputs[0]); ad=N('ShaderNodeMath'); ad.operation='ADD'; L(up.outputs[0],ad.inputs[0]); L(lo.outputs[0],ad.inputs[1]); ad2=N('ShaderNodeMath'); ad2.operation='ADD'; ad2.inputs[1].default_value=.22; L(ad.outputs[0],ad2.inputs[0])
        mu=N('ShaderNodeMath'); mu.operation='MULTIPLY'; L(ad2.outputs[0],mu.inputs[0]); L(noise((1.7,)*3,.46,.62,8),mu.inputs[1]); src=mix(mu.outputs[0],moss*2,mc,src)
    L(src,b.inputs['Base Color'])
MAP={'Fir':'Fir_color.png','FirBark':'FirBark_color.jpg','Bush':'Bush_color.png'}; LIB={}
def model(name):
    """load once, then only copies"""
    if name in LIB: return LIB[name]
    before=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=PR+name+'.fbx'); new=[o for o in bpy.data.objects if o not in before]; out=[]
    bpy.context.view_layer.update()
    for o in new:
        if o.type!='MESH': continue
        me=o.data; me.transform(o.matrix_world); 
        for i,m in enumerate(list(me.materials)):
            k=m.name.split('.')[0]; f=MAP.get(k) or next((k+e for e in('_color.png','_color.jpg','_0_color.jpg') if os.path.exists(PR+k+e)),None)
            if f: me.materials[i]=picture(PR+f,a=f.endswith('png')); 
        out.append(me)
    for o in new: bpy.data.objects.remove(o)
    LIB[name]=out; return out
def put(name,c,yaw=0,s=1,tilt=(0,0)):
    for me in model(name):
        o=bpy.data.objects.new(name,me); col.objects.link(o); o.location=c; o.rotation_euler=(math.radians(tilt[0]),math.radians(tilt[1]),math.radians(yaw)); o.scale=(s,)*3 if not isinstance(s,tuple) else s
def vines(p0,right,up,out,w,h,n,seed=1,leaf=.075,dens=26,mats_=('ivy1','ivy2','ivy3')):
    """ivy: stems that climb and wander, with leaves on them. p0 lower left corner, the three directions of the wall"""
    R=random.Random(seed); p0,right,up,out=map(Ve,(p0,right,up,out)); v=[[],[],[]]; f=[[],[],[]]
    for k in range(n):
        x=R.uniform(0,w); z=0; a=R.uniform(-.4,.4); top=h*R.uniform(.35,1); pts=[]
        while z<top and 0<=x<=w: pts.append((x,z)); a+=R.uniform(-.5,.5); a=max(-1.1,min(1.1,a)); x+=.09*sin(a); z+=.09*max(.15,cos(a))
        if len(pts)<3: continue
        tube('stem',[p0+right*q[0]+up*q[1]+out*.015 for q in pts[::2]],.008,None,False,res=0)
        for (px,pz) in pts:
            for j in range(R.randint(1,3) if pz<top*.8 else 1):
                i=R.randrange(3); s=leaf*R.uniform(.6,1.3); c=p0+right*(px+R.uniform(-.11,.11))+up*(pz+R.uniform(-.1,.1))+out*R.uniform(.02,.1); t=R.uniform(-.7,.7); d=(up*-cos(t)+right*sin(t)+out*R.uniform(.05,.6)).normalized(); q=(right*cos(t)+up*sin(t)+out*R.uniform(-.3,.3)).normalized(); b=len(v[i])
                for (l,m) in((-.2,0),(.1,.62),(.45,.42),(1.05,0),(.45,-.42),(.1,-.62)): v[i].append(c+d*l*s+q*m*s)
                f[i].append(tuple(range(b,b+6)))
    for i in range(3):
        if v[i]: mesh('ivy',v[i],f[i],mats_[i])
def leaves_on(x0,x1,y0,y1,z,n,seed=2):
    R=random.Random(seed); v=[];f=[]
    for i in range(n):
        x,y=R.uniform(x0,x1),R.uniform(y0,y1); zz=z(x,y) if callable(z) else z; a=R.uniform(0,6.3); s=R.uniform(.03,.07); b=len(v); v+=[(x+s*cos(a),y+s*sin(a),zz+.012),(x-s*.5*sin(a),y+s*.5*cos(a),zz+R.uniform(.012,.04)),(x-s*cos(a),y-s*sin(a),zz+.012),(x+s*.5*sin(a),y-s*.5*cos(a),zz+R.uniform(.012,.03))]; f.append((b,b+1,b+2,b+3))
    mesh('fallen leaves',v,f,'dead leaf')
def common_mats():
    plain('ivy1','2c3d22',.75); plain('ivy2','1f2f1d',.75); plain('ivy3','4b4f2a',.8); plain('stem','2a211a',.9); plain('dead leaf','5a3f22',.95); plain('bulb','FFC27A',.4,38); plain('dead bulb','3b372f',.3); plain('night','060a10',.12); plain('blackpaint','0c0d0f',.7); plain('dim','8a5a26',.5,.7); plain('paper','a89a78'); plain('leaf','2a3a1e',.9); plain('leaf2','3b4a22',.9)
def night(density=.010,moon=1.5,sky=.42,exposure=.6,moon_to=(-9,16,8),samples=60,box_=((0,20,20),(160,140,41))):
    w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; bg=next(n for n in w.node_tree.nodes if n.type=='BACKGROUND'); bg.inputs[0].default_value=(.075,.105,.21,1); bg.inputs[1].default_value=sky
    s=light('SUN',(0,0,30),moon,'8FAEFF',moon_to); s.data.angle=.02; s.rotation_euler=(Ve(moon_to)-Ve((0,0,30))).to_track_quat('-Z','Y').to_euler()
    vol=bpy.data.materials.new('fog'); vol.use_nodes=True; nt=vol.node_tree; out=next(n for n in nt.nodes if n.type=='OUTPUT_MATERIAL'); [nt.nodes.remove(n) for n in list(nt.nodes) if n.type=='BSDF_PRINCIPLED']; sca=nt.nodes.new('ShaderNodeVolumeScatter'); sca.inputs['Density'].default_value=density; sca.inputs['Color'].default_value=(.66,.74,.95,1); nt.links.new(sca.outputs[0],out.inputs['Volume']); box(vol,box_[0],box_[1],bev=0)
    sc.render.engine='CYCLES'; c=sc.cycles; c.samples=samples; c.use_denoising=True; c.max_bounces=5; c.volume_bounces=0; c.transparent_max_bounces=10; c.sample_clamp_indirect=3; c.use_adaptive_sampling=True; c.adaptive_threshold=.04
    try:
        pr=bpy.context.preferences.addons['cycles'].preferences; pr.compute_device_type='CUDA'; pr.get_devices(); [setattr(d,'use',d.type=='CUDA') for d in pr.devices]; c.device='GPU'
    except Exception as e: print('gpu',e)
    sc.view_settings.view_transform='AgX'; sc.view_settings.look='AgX - High Contrast'; sc.view_settings.exposure=exposure
def upright():
    """cut sheets are turned objects: photographs would be smeared over them. Make them plain meshes that stand upright"""
    bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); todo=[o for o in bpy.data.objects if o.type=='CURVE' and o.data.dimensions=='2D']
    for o in todo:
        me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); me.transform(o.rotation_euler.to_matrix().to_4x4()); n=bpy.data.objects.new('u',me); col.objects.link(n); n.location=o.location; n.parent=o.parent; bpy.data.objects.remove(o)
def shoot(name,cams,shots,W,HH,each=None):
    upright(); sc.render.resolution_x=W; sc.render.resolution_y=HH
    for s in shots:
        c,t,f=cams[s]; cd=bpy.data.cameras.new(s); cd.angle=math.radians(f*1.25); cd.clip_end=400; o=bpy.data.objects.new(s,cd); col.objects.link(o); o.location=c; o.rotation_euler=(Ve(t)-Ve(c)).to_track_quat('-Z','Y').to_euler(); sc.camera=o
        if each: each(s)
        sc.render.image_settings.file_format='PNG'; sc.render.filepath=H+f'{name}_{s}.png'; bpy.ops.render.render(write_still=True); print('DONE',name,s,flush=True)
