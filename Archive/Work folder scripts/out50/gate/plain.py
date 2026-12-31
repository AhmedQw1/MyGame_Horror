# dust, holes and rubble for the entrances without faces
def dusty(names,k=.75,low=1.5,c='8a7a60'):
    """old dust: lies on everything that looks up, is thick low down and thin in patches everywhere"""
    for name in names:
        m=mats.get(name)
        if not m: continue
        nt=m.node_tree; N=nt.nodes.new; L=nt.links.new; b=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED')
        if not b.inputs['Base Color'].links: continue
        src=b.inputs['Base Color'].links[0].from_socket; g=N('ShaderNodeNewGeometry'); z=N('ShaderNodeSeparateXYZ'); L(g.outputs['Normal'],z.inputs[0]); p=N('ShaderNodeSeparateXYZ'); L(g.outputs['Position'],p.inputs[0])
        up=N('ShaderNodeMapRange'); up.inputs[1].default_value=.25; up.inputs[2].default_value=.95; L(z.outputs[2],up.inputs[0]); lo=N('ShaderNodeMapRange'); lo.inputs[1].default_value=low; lo.inputs[2].default_value=0; lo.inputs[4].default_value=.75; L(p.outputs[2],lo.inputs[0])
        n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=1.1; n.inputs['Detail'].default_value=10; n.inputs['Roughness'].default_value=.68; L(g.outputs['Position'],n.inputs['Vector']); r=N('ShaderNodeMapRange'); r.inputs[1].default_value=.40; r.inputs[2].default_value=.66; L(n.outputs[0],r.inputs[0])
        a=N('ShaderNodeMath'); a.operation='ADD'; L(up.outputs[0],a.inputs[0]); L(lo.outputs[0],a.inputs[1]); a2=N('ShaderNodeMath'); a2.operation='ADD'; a2.inputs[1].default_value=.38; L(a.outputs[0],a2.inputs[0]); mu=N('ShaderNodeMath'); mu.operation='MULTIPLY'; L(a2.outputs[0],mu.inputs[0]); L(r.outputs[0],mu.inputs[1]); q=N('ShaderNodeMath'); q.operation='MULTIPLY'; q.use_clamp=True; q.inputs[1].default_value=k; L(mu.outputs[0],q.inputs[0])
        x=N('ShaderNodeMix'); x.data_type='RGBA'; x.clamp_factor=True; L(q.outputs[0],x.inputs[0]); L(src,x.inputs[6]); x.inputs[7].default_value=lin(c); L(x.outputs[2],b.inputs['Base Color'])
def holes(cx,cz,n,y,sx=.7,sz=.5,seed=1):
    """bricks that have fallen out"""
    R=random.Random(seed); done=set()
    for i in range(n*3):
        if len(done)>=n: break
        r=round(R.gauss(cz,sz)/.078); k=round(R.gauss(cx,sx)/.235); 
        if (r,k) in done: continue
        done.add((r,k)); box('night',(k*.235+(.117 if r%2 else 0),y,r*.078),(.215,.02,.066),bev=0)
def rubble(cx,cy,n=26,sx=.7,sy=.35,z0=0,seed=1,brick='brick'):
    R=random.Random(seed); m=20; V=[];F=[]
    for j in range(6):
        for i in range(m): a=2*pi*i/m; r=j/5; w=1+.22*sin(3*a+seed)+.12*sin(7*a); V.append((sx*2.0*r*w*cos(a),sy*2.0*r*w*sin(a),.34*sx*(1-r*r)*(1+.2*sin(5*a+j))-.01))
    for j in range(5):
        for i in range(m): F.append((j*m+i,j*m+(i+1)%m,(j+1)*m+(i+1)%m,(j+1)*m+i))
    o=mesh('heap',V,F,'dirt',True); o.location=(cx,cy,z0)
    for i in range(n):
        x,y=R.gauss(0,sx*.75),R.gauss(0,sy*.8); h=max(0,.30*sx*(1-(x/(2*sx))**2-(y/(2*sy))**2)); box(brick if R.random()<.8 else 'stone',(cx+x,cy+y,z0+h+.03),(.22,.105,.07) if R.random()<.85 else (.3,.25,.2),(R.uniform(-35,35),R.uniform(-35,35),R.uniform(0,180)),bev=.006)
def name_mask(h,w,top=True):
    """the lettering of the house, as a mask"""
    o=img(SG+'Front_Name_color.png'); a=np.empty(o.size[0]*o.size[1]*4,np.float32); o.pixels.foreach_get(a); a=a.reshape(o.size[1],o.size[0],4)[...,:3].mean(2); H0,W0=a.shape; y0,y1=(int(H0*.44),int(H0*.88)) if top is True else (int(H0*.12),int(H0*.34)) if top=='low' else (int(H0*.10),int(H0*.90)); a=a[y0:y1]
    return a
def stamp(a,X,Z,x0,x1,z0,z1,u0=0,u1=1):
    """that mask, laid over a wall"""
    u=(X-x0)/(x1-x0); v=(Z-z0)/(z1-z0); ok=(u>0)&(u<1)&(v>0)&(v<1); yi=np.clip((v*(a.shape[0]-1)),0,a.shape[0]-1).astype(int); xi=np.clip(((u0+u*(u1-u0))*(a.shape[1]-1)),0,a.shape[1]-1).astype(int); return np.clip((a[yi,xi]-.42)*6,0,1)*ok
