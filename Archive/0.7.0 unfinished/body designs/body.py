# Builds Mr. Hush in his rest pose on his old skeleton. Three designs: A foreman, B long coat, C coat hanger.
import bpy,bmesh,math
from math import sin,cos,pi,radians
from mathutils import Matrix,Vector,noise
S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/'
ART=S+'proj/Assets/MonsterSuit/Art/Characters'
def lerp(a,b,t): return a+(b-a)*t
def smooth(a,b,x): t=max(0,min(1,(x-a)/(b-a))); return t*t*(3-2*t)
def curve(keys,x):
    if x<=keys[0][0]: return keys[0][1:]
    for a,b in zip(keys,keys[1:]):
        if x<=b[0]: t=(x-a[0])/(b[0]-a[0]); t=t*t*(3-2*t)*.5+t*.5; return tuple(lerp(p,q,t) for p,q in zip(a[1:],b[1:]))
    return keys[-1][1:]
def mesh(name,verts,faces,mat):
    me=bpy.data.meshes.new(name); me.from_pydata(verts,[],faces); me.materials.append(mat); me.shade_smooth(); o=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(o); return o
def loft(name,keys,a0,a1,rows,axis,mat,cols=44,wr=.006,joints=(),caps=(False,False),power=2.2,shape=None,seed=0,sign=1):
    """keys: (along, c1, c2, r1, r2). axis Z: rings in XY; axis X: rings in YZ; axis Y: rings in XZ."""
    vs=[];fs=[]
    for i in range(rows):
        a=lerp(a0,a1,i/(rows-1)); c1,c2,r1,r2=curve(keys,a)
        for k in range(cols):
            t=2*pi*k/cols; ct,st=cos(t),sin(t); p=power; u=math.copysign(abs(ct)**(2/p),ct); v=math.copysign(abs(st)**(2/p),st)
            f=0
            for j,w in joints: d=(a-j)/w; f+=math.exp(-d*d)
            n=noise.noise(Vector((ct*1.6+seed,st*1.6,a*5)))+.5*noise.noise(Vector((ct*3+seed,st*3,a*16)))
            fold=sin(a*95+3*sin(t+seed)+2*n)*f*.6
            e=wr*(n*(1+1.2*f)+fold)
            x=c1+u*(r1+e); y=c2+v*(r2+e)
            q=(x,y,a) if axis=='Z' else (a*sign,x,y) if axis=='X' else (x,a,y)
            if shape: q=shape(q,t,a)
            vs.append(q)
    for i in range(rows-1):
        for k in range(cols):
            a,b,c,d=i*cols+k,i*cols+(k+1)%cols,(i+1)*cols+(k+1)%cols,(i+1)*cols+k; fs.append((a,b,c,d) if (axis!='X')==(sign>0) else (d,c,b,a))
    for e,on in enumerate(caps):
        if on: r=range(cols); base=0 if e==0 else (rows-1)*cols; fs.append([base+k for k in (reversed(r) if e==0 else r)])
    o=mesh(name,vs,fs,mat); bm=bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(o.data); bm.free(); return o
def tube(name,pts,r,mat,cols=8,flat=1.0):
    vs=[];fs=[];pts=[Vector(p) for p in pts]
    for i,p in enumerate(pts):
        d=(pts[min(i+1,len(pts)-1)]-pts[max(i-1,0)]).normalized(); s=d.cross(Vector((0,-1,0.01))).normalized(); u=s.cross(d)
        for k in range(cols): t=2*pi*k/cols; vs.append(p+s*cos(t)*r+u*sin(t)*r*flat)
    for i in range(len(pts)-1):
        for k in range(cols): fs.append((i*cols+k,i*cols+(k+1)%cols,(i+1)*cols+(k+1)%cols,(i+1)*cols+k))
    fs.append(list(reversed(range(cols)))); fs.append([(len(pts)-1)*cols+k for k in range(cols)]); return mesh(name,vs,fs,mat)

# ---------- looks ----------
def look(name,col,rough=.8,bump=0,scale=60,col2=None,metal=0,dirt=False):
    m=bpy.data.materials.new(name); m.use_nodes=True; nt=m.node_tree; nt.nodes.clear(); N=nt.nodes.new; L=nt.links.new; out=N('ShaderNodeOutputMaterial'); b=N('ShaderNodeBsdfPrincipled'); L(b.outputs[0],out.inputs[0]); b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=metal; b.inputs['Base Color'].default_value=(*col,1)
    g=N('ShaderNodeTexCoord'); 
    if col2:
        n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=7; n.inputs['Detail'].default_value=9; n.inputs['Roughness'].default_value=.68; L(g.outputs['Object'],n.inputs['Vector']); r=N('ShaderNodeValToRGB'); r.color_ramp.elements[0].position=.38; r.color_ramp.elements[1].position=.66; r.color_ramp.elements[0].color=(*col,1); r.color_ramp.elements[1].color=(*col2,1); L(n.outputs[0],r.inputs[0]); L(r.outputs[0],b.inputs['Base Color'])
    if dirt:
        c=N('ShaderNodeVertexColor'); c.layer_name='dirt'; mx=N('ShaderNodeMix'); mx.data_type='RGBA'; mx.blend_type='MULTIPLY'; mx.inputs[0].default_value=1; dr=N('ShaderNodeValToRGB'); dr.color_ramp.elements[0].color=(1,1,1,1); dr.color_ramp.elements[1].color=(.035,.018,.012,1); dr.color_ramp.elements[1].position=.95; L(c.outputs[0],dr.inputs[0]); src=b.inputs['Base Color'].links[0].from_socket; col_=[i for i in mx.inputs if i.type=='RGBA']; L(src,col_[0]); L(dr.outputs[0],col_[1]); L([o for o in mx.outputs if o.type=='RGBA'][0],b.inputs['Base Color'])
    if bump:
        n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=scale; n.inputs['Detail'].default_value=6; L(g.outputs['Object'],n.inputs['Vector']); h=n.outputs[0]
        bp=N('ShaderNodeBump'); bp.inputs['Strength'].default_value=bump; bp.inputs['Distance'].default_value=.01; L(h,bp.inputs['Height']); L(bp.outputs[0],b.inputs['Normal'])
    return m
def looks():
    return dict(cloth=look('Cloth',(.012,.012,.014),.9,.5,240,(.034,.032,.031)),patch=look('Patch',(.05,.038,.028),.95,.6,200,(.028,.022,.018)),skin=look('Skin',(.36,.30,.235),.78,.55,55,(.17,.12,.085),dirt=True),hand=look('Hand',(.3,.225,.165),.7,.4,60,(.11,.07,.05)),leather=look('Leather',(.045,.022,.011),.55,.5,35,(.014,.008,.006)),thread=look('Thread',(.012,.008,.007),.7),tape=look('Tape',(.86,.55,.03),.5,0,0),mark=look('Mark',(.02,.015,.01),.6),mouth=look('Mouth',(.05,.002,.002),.35,.4,40,(.012,.001,.001)),teeth=look('Teeth',(.34,.26,.15),.4,.2,50,(.13,.08,.04)),eye=look('Eye',(.006,.005,.005),.08),shoe=look('Shoe',(.012,.01,.009),.35,.3,40,(.03,.022,.017)),button=look('Button',(.03,.026,.022),.3),wire=look('Wire',(.30,.29,.27),.35,.2,60,(.12,.07,.04),metal=.9),shirt=look('Shirt',(.2,.17,.13),.95,.4,150,(.09,.07,.05)))

# ---------- the head ----------
HC=Vector((0,.028,2.515))
def head(M,d):
    """A long, dried up face of sewn cloth and skin. The mouth is a real slit; the second shape opens it."""
    hx,hy,hz=d.get('head',(.088,.112,.168)); rows,cols=86,96; mr=52; half=.86*d.get('mouth',.9)
    def surf(i,k,part):
        th=pi*(i+.0)/(rows-1); ph=2*pi*k/cols # ph 0 = front
        x=sin(th)*sin(ph); y=-sin(th)*cos(ph); z=cos(th); front=max(0,-y); 
        w=hx*(1-.30*smooth(-.15,-.95,z)+.05*smooth(.1,.7,z)); p=Vector((x*w,y*hy*(1-.12*smooth(0,-1,z)),z*hz))
        ax=abs(x); fz=front**1.5
        def g(cx,cz,sx,sz): return math.exp(-((ax-cx)/sx)**2-((z-cz)/sz)**2)
        depth=0
        depth-=.040*g(.40,.09,.20,.15)*fz      # deep small eyes
        depth+=.009*g(.40,.30,.30,.085)*fz      # brow
        depth+=.010*math.exp(-(x/.13)**2)*smooth(.24,-.12,z)*smooth(-.27,-.14,z)*fz # what is left of a nose
        depth-=.022*g(.62,-.30,.2,.26)*fz       # hollow cheeks
        depth+=.010*g(.66,-.04,.2,.09)*fz       # cheek bones
        depth-=.008*math.exp(-((z+.44)/.035)**2)*smooth(.75,.45,ax)*fz # the seam pulls in
        depth-=.004*math.exp(-((ax-.8)/.2)**2-((z-.42)/.22)**2)
        n=noise.noise(p*28+Vector((d.get('seed',0),0,0)))*.0035+noise.noise(p*70)*.0012
        # skin that hangs in vertical folds
        n+=.0022*sin(x*46+4*noise.noise(p*14))*smooth(.0,-.5,z)*fz
        nr=Vector((x/hx,y/hy,z/hz)).normalized(); p+=nr*(depth+n); p.z-=.034*min(1,ax/.62)**2*math.exp(-((z+.44)/.30)**2)*(front>0)*min(1,front*3)
        # one row of points exactly on the seam
        dirt=max(0,min(1,1.0*g(.40,.08,.17,.13)*fz+.75*g(.62,-.32,.17,.22)*fz+.9*math.exp(-((z+.44)/.05)**2)*smooth(.72,.5,ax)*fz+.55*smooth(-.55,-.95,z)+.35*(.5+noise.noise(p*22)))); shade[i,k]=dirt
        return p,x,z,front
    shade={}; mz=-.44; rowz=min(range(rows),key=lambda i:abs(cos(pi*i/(rows-1))-mz))
    vs=[];op=[];idx={}
    def opened(p,x,z,front,low):
        ax=abs(x)/ .60; e=max(0,1-ax*ax)**.5 if front>.2 else 0; q=p.copy(); dz=z-mz
        if low: f=math.exp(-(dz/.42)**2); q.z-=.082*e*f+.028*smooth(.3,-.5,dz)*0; q.y+=.012*e*f
        else: f=math.exp(-(dz/.30)**2); q.z+=.050*e*f; q.y-=.004*e*f
        q.x*=1-.10*e*(math.exp(-(dz/.4)**2)); return q
    for i in range(rows):
        for k in range(cols):
            p,x,z,front=surf(i,k,0); slit=i==rowz and front>.2 and abs(x)<.60*d.get('mouth',.9)+.02
            idx[i,k,0]=len(vs); vs.append(p); op.append(opened(p,x,z,front,i>rowz and True))
            if slit: idx[i,k,1]=len(vs); vs.append(p+Vector((0,0,-.0006))); op.append(opened(p,x,z,front,True))
            if slit: op[idx[i,k,0]]=opened(p,x,z,front,False)
    fs=[]
    for i in range(rows-1):
        for k in range(cols):
            k2=(k+1)%cols; a=idx.get((i,k,1),idx[i,k,0]) if i==rowz else idx[i,k,0]; b=idx.get((i,k2,1),idx[i,k2,0]) if i==rowz else idx[i,k2,0]; fs.append((b,a,idx[i+1,k,0],idx[i+1,k2,0]))
    o=mesh('Head',[v+HC for v in vs],fs,M['skin']); o.shape_key_add(name='Basis'); s=o.shape_key_add(name='Scream')
    for v,q in zip(s.points,op): v.co=q+HC
    ca=o.data.color_attributes.new('dirt','FLOAT_COLOR','POINT')
    for (i,k,_),v in idx.items(): t=shade[i,k]; ca.data[v].color=(t,t,t,1)
    parts=[o]
    def on(x,z,out=0.0):
        th=math.acos(z); sx=max(-.999,min(.999,x/sin(th))); k=(math.asin(sx)/(2*pi)*cols)%cols; i=th/pi*(rows-1); i0=int(i);k0=int(k);fi=i-i0;fk=k-k0
        def P(a,b): return vs[idx[a,b%cols,0]]
        def Q(a,b): return op[idx[a,b%cols,0]]
        def mix(F): return F(i0,k0)*(1-fi)*(1-fk)+F(i0+1,k0)*fi*(1-fk)+F(i0,k0+1)*(1-fi)*fk+F(i0+1,k0+1)*fi*fk
        p=mix(P); n=Vector((p.x/hx**2,p.y/hy**2,p.z/hz**2)).normalized(); return p+n*out+HC,mix(Q)+n*out+HC
    # a mouth behind the slit: it starts at the lips, so it is as open as they are
    ks=sorted([k if k<cols/2 else k-cols for (i,k,f) in idx if f==1]); up=[idx[rowz,k%cols,0] for k in ks]; lo=[idx[rowz,k%cols,1] for k in ks]; rim=up+lo[::-1]; n=len(rim); cv=[];co=[]
    for j in range(8):
        t=j/7; f=1-t**2.2*.72; bc=Vector((0,-.045+.068*t,hz*mz)); bo=Vector((0,-.045+.068*t,hz*mz-.018))
        for v in rim: a=vs[v];b=op[v]; cv.append(HC+Vector((a.x*f,lerp(a.y,bc.y,min(1,t*1.1)),bc.z+(a.z-bc.z)*f))); co.append(HC+Vector((b.x*f*1.0,lerp(b.y,bo.y,min(1,t*1.1)),bo.z+(b.z-bo.z)*f)))
    cf=[(j*n+(k+1)%n,j*n+k,(j+1)*n+k,(j+1)*n+(k+1)%n) for j in range(7) for k in range(n)]+[[7*n+k for k in range(n)]]
    c=mesh('Mouth',cv,cf,M['mouth']); c.shape_key_add(name='Basis'); s_=c.shape_key_add(name='Scream'); parts.append(c)
    for v,q in zip(s_.points,co): v.co=q
    # long thin teeth, many of them, hidden while the seam is shut
    for up in (0,1):
        for i in range(11):
            x=(i-5)/5; px=x*.036; y=-.088+.03*x*x; z=hz*mz; ln=.017+.008*noise.noise(Vector((i*1.7,up*5,2))); a=HC+Vector((px,y,z)); 
            q=[a+Vector((0,.012,0)),a+Vector((0,.006,-ln*.5 if up==0 else ln*.5)),a+Vector((0,0,0))]
            t=tube('Tooth',[a+Vector((0,.012,.012*(1 if up==0 else -1))),a+Vector((0,.012,.004*(1 if up==0 else -1))),a+Vector((0,.012,0))],.0034,M['teeth'],6,.7); t.shape_key_add(name='Basis'); s=t.shape_key_add(name='Scream'); e=(1-(x*.9)**2)**.5; edge=(.050*e if up==0 else -.080*e)
            for j,v in enumerate(s.points):
                r=j//6; base=edge+(.004 if up==0 else -.004); zz=[base+.006*(1 if up==0 else -1),base-(ln*.5 if up==0 else -ln*.5),base-(ln if up==0 else -ln)][min(r,2)]; f=[1.1,.8,.25][min(r,2)]; ce=a+Vector((0,.012,0)); off=(v.co-ce); v.co=Vector((ce.x+off.x*f,ce.y+(off.y)*f-.004*r,ce.z+zz))
            parts.append(t)
    # stitches over the seam; they tear when it opens
    def stitch(x,z,dx,dz,r=.0019,tear=0,mat='thread'):
        pts=[];ops=[]
        for j in range(9):
            u=j/8*2-1; a,b=on(x+dx*u,z+dz*u,.0005+.0042*(1-u*u)); pts.append(a); ops.append(b)
        for half in ((range(0,5),range(4,9)) if tear else (range(9),)):
            half=list(half); q=[ops[j].copy() for j in half]
            if tear: # hangs from the hole it still goes through
                top=half[-1]==8; root=ops[8] if top else ops[0]; n=len(half)
                for m,j in enumerate(half):
                    far=(n-1-m if top else m)/(n-1); q[m]=root+Vector((.006*far*sin(x*40),-.006*far-.003,(-.026 if top else -.020)*far))
            t=tube('Stitch',[pts[j] for j in half],r,M[mat],6); t.shape_key_add(name='Basis'); s=t.shape_key_add(name='Scream')
            for m,j in enumerate(half):
                for k in range(6): s.points[m*6+k].co=t.data.vertices[m*6+k].co+(q[m]-pts[j])
            parts.append(t)
    for i in range(9): x=(i-4)/4*.56; stitch(x,mz,.016*(-1)**i,.075,.0021,0 if i in (2,7) else 1)
    seams=d.get('seams',[((.0,.93),(-.12,.45),9),((.62,.62),(.70,-.62),13),((-.70,.05),(-.36,-.80),9)])
    for (x0,z0),(x1,z1),n in seams:
        line=[];lo=[]
        for i in range(24):
            t=i/23; a,b=on(lerp(x0,x1,t)+.02*sin(t*7),lerp(z0,z1,t),-.0005); line.append(a);lo.append(b)
        t_=tube('Seam',line,.0013,M['thread'],5); t_.shape_key_add(name='Basis'); s=t_.shape_key_add(name='Scream')
        for j in range(24):
            for k in range(5): s.points[j*5+k].co=t_.data.vertices[j*5+k].co+(lo[j]-line[j])
        parts.append(t_)
        ddx,ddz=x1-x0,z1-z0; l=math.hypot(ddx,ddz)
        for i in range(n): t=(i+.5)/n; stitch(lerp(x0,x1,t)+.02*sin(t*7),lerp(z0,z1,t),ddz/l*.055,-ddx/l*.05+.012*(-1)**i,.0015)
    for s in (-1,1):
        p,_=on(s*.40,.09,0); e=mesh('Eye',[p+Vector((0,.0075,0))+Vector((cos(b)*sin(a),-cos(a),sin(b)*sin(a)))*.0115 for a in [pi*i/9 for i in range(10)] for b in [2*pi*k/14 for k in range(14)]],[(i*14+k,i*14+(k+1)%14,(i+1)*14+(k+1)%14,(i+1)*14+k) for i in range(9) for k in range(14)],M['eye']); parts.append(e)
    return parts

# ---------- clothes ----------
SP=[(1.2,0),(1.46,0),(1.6,.018),(1.76,.038),(1.96,.064),(2.16,.089),(2.36,.07),(2.5,.055)]
def cy(z): return curve(SP,z)[0]
def suit(M,d):
    parts=[]; sh=d.get('shoulder',.235); hem=d.get('hem',1.16); drop=d.get('flare',.0)
    K=[(hem,0,cy(hem),.195+drop,.150+drop*.8),(1.40,0,cy(1.4),.172,.130),(1.62,0,cy(1.62),.138,.102),(1.82,0,cy(1.82),.158,.112),(1.98,0,cy(1.98),lerp(.185,sh,.35),.115),(2.085,0,cy(2.085),sh,.098),(2.145,0,cy(2.145),sh*d.get('square',.86),.085),(2.185,0,cy(2.18),.10,.078),(2.215,0,cy(2.2),.072,.068)]
    if hem<.9: K.insert(1,(.9,0,cy(.9),.19+drop*.55,.145+drop*.45))
    def open_front(q,t,a):
        # the skirt of the jacket opens below the last button
        f=smooth(1.42,hem,a); w=math.exp(-((t-1.5*pi)/.16)**2); return (q[0]+(.03*f*w*(1 if t>1.5*pi else -1)),q[1]+.012*w*f,q[2])
    parts.append(loft('Jacket',K,hem,2.215,int((2.215-hem)*90),'Z',M['cloth'],72,.006,((1.6,.09),(1.38,.05)),shape=open_front))
    ch=d.get('collar',.055); n=.066
    parts.append(loft('Collar',[(2.19,0,cy(2.19),.080,.076),(2.19+ch,0,cy(2.22)-.004,n+.004+d.get('collar_out',0),n+.006+d.get('collar_out',0))],2.19,2.19+ch,8,'Z',M['cloth'],40,.002))
    parts.append(loft('Neck',[(2.15,0,cy(2.18),.055,.058),(2.28,0,.074,.045,.049),(2.35,0,.070,.043,.044),(2.385,0,.074,.036,.034)],2.15,2.385,24,'Z',M['skin'],36,.0045,shape=lambda q,t,a:(q[0],q[1]+.006*abs(cos(t*4))*0,q[2])))
    cords=[]
    for s in (-1,1): parts.append(tube('Cord',[(s*.032,.040,2.372),(s*.026,.026,2.32),(s*.014,.08-.055,2.24)],.0075,M['skin'],8))
    for s in (-1,1):
        top=.058+d.get('sleeve',0); e0=d.get('cuff',1.035)
        A=[(.15,.089,2.085,.070,.060),(.25,.091,2.108,.072,.066),(.36,.091,2.136,.066,.066),(.635,.091,2.143,.052,.054),(.72,.091,2.143,.055,.057),(e0,.093,2.140,.048+d.get('sleeve',0),.051+d.get('sleeve',0))]
        if d.get('hanger'): A[0]=(.15,.089,2.10,.06,.05); A[1]=(.28,.091,2.128,.064,.052); A[2]=(.36,.091,2.138,.064,.060)
        parts.append(loft('Sleeve',A,.15,e0,96,'X',M['cloth'],40,.006,((.64,.10),(.30,.05)),sign=s,seed=s*3))
        parts.append(loft('Cuff',[(e0-.05,.093,2.140,.036,.039),(e0+.022,.094,2.139,.039,.043)],e0-.05,e0+.022,8,'X',M['shirt'],32,.003,sign=s,seed=s))
        parts.append(loft('Wrist',[(e0-.05,.093,2.140,.028,.033),(1.12,.095,2.136,.025,.032),(1.20,.094,2.133,.024,.031),(1.27,.094,2.133,.022,.030)],e0-.05,1.27,20,'X',M['hand'],24,.003,sign=s))
        L=[(1.44,s*.070,.004,.070,.085),(1.3,s*.092,.004,.080,.095),(1.12,s*.122,.004,.080,.092),(.90,s*.138,-.004,.070,.078),(.765,s*.14,-.007,.066,.074),(.5,s*.143,.002,.060,.070),(.235,s*.147,.010,.062,.074)]; L=[(z,a,b,c,e) for z,a,b,c,e in reversed(L)]
        parts.append(loft('Trouser',L,.235,1.44,84,'Z',M['cloth'],40,.007,((.765,.10),(.27,.07),(1.28,.06)),seed=s*7))
        parts.append(loft('Sock',[(.10,s*.147,.012,.037,.044),(.30,s*.147,.011,.036,.04)],.10,.30,8,'Z',M['shirt'],24,.003))
        parts.append(loft('Shoe',[(-.36,s*.186,.030,.012,.012),(-.33,s*.184,.040,.040,.030),(-.24,s*.176,.048,.056,.040),(-.12,s*.163,.062,.050,.054),(-.02,s*.153,.080,.047,.072),(.06,s*.148,.078,.046,.070),(.10,s*.146,.066,.034,.054),(.112,s*.146,.06,.01,.02)],-.36,.112,34,'Y',M['shoe'],32,.002,caps=(True,True),power=2.4,shape=lambda q,t,a:(q[0],q[1],max(.008,q[2]))))
    for s in(-1,1):
        parts.append(loft('Shoe',[(-.362,s*.186,.012,.02,.012),(-.33,s*.184,.012,.046,.012),(-.24,s*.176,.012,.062,.012),(-.12,s*.163,.013,.054,.012),(-.02,s*.153,.018,.050,.017),(.09,s*.147,.018,.050,.017),(.122,s*.146,.018,.03,.016)],-.362,.122,24,'Y',M['shoe'],28,0,caps=(True,True),power=3.5))
        for i in range(4): y=-.05-.032*i; parts.append(tube('Shoe',[(s*(.158+.02*i/3)+u*.028,y+.008*u*(-1)**i,.147-.028*i-.012*u*u) for u in(-1,-.5,0,.5,1)],.0035,M['shirt'],6))
    if d.get('hook'):
        c0=cy(2.18)+.075; pts=[(0,c0,2.10),(0,c0+.012,2.24),(0,c0+.020,2.44),(0,c0+.022,2.60)]+[(-.058+.058*cos(t),c0+.022,2.60+.058*sin(t)+.03*(t/pi)*0) for t in [pi*1.22*i/14 for i in range(1,15)]]; parts.append(tube('Hook',pts,.0062,M['wire'],10))
        for s in(-1,1): parts.append(tube('Hook',[(0,c0,2.13),(s*.10,c0+.008,2.165),(s*.20,c0+.002,2.155),(s*.262,.115,2.150),(s*.285,.10,2.14)],.0062,M['wire'],10))
    # buttons to the neck, never the same distance twice, and one that is missing
    bt=d.get('buttons',7)
    dg=None; 
    for i in range(bt):
        z=lerp(1.50,2.16,i/(bt-1))
        if i==2: continue
        r=curve(K,z)[3]; p=Vector((.012,r and cy(z)-r-.006,z)); b=tube('Button',[p,p+Vector((0,-.004,0)),p+Vector((0,-.007,0))],.0125,M['button'],14); parts.append(b)
    def patch(zc,t0,w,h,mat='patch'):
        vs=[];n=8;pts=[]
        for i in range(n):
            for k in range(n):
                z=zc+(i/(n-1)-.5)*h*(1+.12*sin(k)); t=t0+(k/(n-1)-.5)*w; _,c,r1,r2=curve(K,z); vs.append(Vector((cos(t)*(r1+.0085),c+sin(t)*(r2+.0085),z)))
        parts.append(mesh('Patch',vs,[(i*n+k,i*n+k+1,(i+1)*n+k+1,(i+1)*n+k) for i in range(n-1) for k in range(n-1)],M[mat]))
        for i in range(n):
            for side in range(4):
                a=[(i,0),(i,n-1),(0,i),(n-1,i)][side]; p=vs[a[0]*n+a[1]]; q=vs[[(i,1),(i,n-2),(1,i),(n-2,i)][side][0]*n+[(i,1),(i,n-2),(1,i),(n-2,i)][side][1]]; o=(p-Vector((0,cy(zc),p.z))).normalized()*.002; parts.append(tube('Mend',[p*1.35-q*.35+o,p.lerp(q,.6)+o],.0016,M['shirt'],5))
    patch(1.93,-.62*pi+.0,.62,.12); patch(1.72,.42*pi,.8,.15); patch(1.36,.78*pi,.7,.13); 
    def sleevepatch(s,xc,zoff):
        n=8;vs=[Vector((s*(xc+(i/(n-1)-.5)*.13),.091+cos(t)*.0635,2.143+sin(t)*.0655)) for i in range(n) for t in [zoff+(k/(n-1)-.5)*1.7 for k in range(n)]]; parts.append(mesh('Patch',vs,[(i*n+k,i*n+k+1,(i+1)*n+k+1,(i+1)*n+k) for i in range(n-1) for k in range(n-1)],M['patch']))
        for i in range(n):
            for a,b in ((i*n,i*n+1),(i*n+n-1,i*n+n-2)): p,q=vs[a],vs[b]; parts.append(tube('Mend',[p*1.3-q*.3,p.lerp(q,.6)+Vector((0,0,0))],.0016,M['shirt'],5))
    sleevepatch(1,.655,.15*pi); sleevepatch(-1,.62,-.2*pi)
    return parts,K

def hands(M,old,long=1.45):
    """His old hands, thinner, with fingers half as long again."""
    parts=[]
    for s in (-1,1):
        bm=bmesh.new(); bm.from_mesh(old.data); bmesh.ops.delete(bm,geom=[v for v in bm.verts if v.co.x*s<1.13],context='VERTS'); bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.material_index!=0],context='FACES')
        for v in bm.verts:
            x=v.co.x*s; k=x-1.33; f=1.33+k*long if k>0 else x; thumb=v.co.y<.045 and x<1.37
            if thumb: k=x-1.24; f=1.24+k*1.35 if k>0 else x; v.co.y=.045+(v.co.y-.045)*1.35
            v.co.x=s*(f+.12*smooth(1.13,1.2,x)*1); v.co.z=2.125+(v.co.z-2.125)*(1.0 if k<=0 else 1.15); 
        for v in bm.verts: k=smooth(1.24,1.34,abs(v.co.x)); q=lerp(.70,.80,k); v.co.y=.094+(v.co.y-.094)*q; v.co.z=2.133+(v.co.z-2.133)*q
        me=bpy.data.meshes.new('Hand'); bm.to_mesh(me); bm.free(); me.materials.clear(); me.materials.append(M['hand']); me.shade_smooth(); o=bpy.data.objects.new('Hand',me); bpy.context.scene.collection.objects.link(o); parts.append(o)
    return parts
def apron(M,old):
    bm=bmesh.new(); bm.from_mesh(old.data); keep={i for i,m in enumerate(old.data.materials) if m.name.startswith('HushApron')}; bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.material_index not in keep],context='FACES')
    bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS')
    for v in bm.verts: t=smooth(1.98,2.2,v.co.z); v.co.x*=lerp(1,.93,smooth(1.5,2,v.co.z))*lerp(1,.78,t); v.co.y=lerp(v.co.y,.09+(v.co.y-.09)*.86,t)
    me=bpy.data.meshes.new('Apron'); bm.to_mesh(me); bm.free(); me.materials.clear(); me.materials.append(M['leather']); me.shade_smooth(); o=bpy.data.objects.new('Apron',me); bpy.context.scene.collection.objects.link(o); return o
def tape(M,K,off=.034,long=(1.52,1.30)):
    """The one bright thing: a tape measure around his neck."""
    parts=[]; path=[]
    def at(x,z,o): _,c,r1,r2=curve(K,z); y=c-max(0,(1-(x/(r1))**2))**.5*r2 if abs(x)<r1 else c; return Vector((x,y-o,z))
    left=[at(-lerp(.075,.092,i/18),lerp(2.15,long[0],i/18),off if i else .02) for i in range(19)]; right=[at(lerp(.075,.10,i/18),lerp(2.15,long[1],i/18),off if i else .02) for i in range(19)]
    back=[Vector((cos(t)*.092,.092+sin(t)*.088,2.20+.012*sin(t))) for t in [pi*i/12 for i in range(13)]]
    path=list(reversed(right))+back+left; w=.0115; vs=[];n=len(path)
    for i,p in enumerate(path):
        d=(path[min(i+1,n-1)]-path[max(i-1,0)]).normalized(); c=Vector((0,.09,p.z)); o=Vector((p.x*.35,p.y-c.y,0)).normalized() if not(19<=i<=31) else Vector((p.x,p.y-.092,.35*.09)).normalized(); s=d.cross(o).normalized(); 
        vs+=[p-s*w+o*.0012,p+s*w+o*.0012,p+s*w-o*.0012,p-s*w-o*.0012]
    fs=[]
    for i in range(n-1):
        for k in range(4): fs.append((i*4+k,i*4+(k+1)%4,i*4+4+(k+1)%4,i*4+4+k))
    t=mesh('Tape',vs,fs,M['tape']); t.data.shade_flat(); bm=bmesh.new(); bm.from_mesh(t.data); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(t.data); bm.free(); parts.append(t)
    return parts

DESIGNS={
 'A':dict(),
 'B':dict(hem=.30,flare=.10,shoulder=.222,square=.72,collar=.115,collar_out=.018,apron=False,head=(.078,.108,.182),seed=5,cuff=1.0,buttons=9,seams=[((-.62,.62),(-.70,-.60),13),((.10,.95),(.30,.35),8)]),
 'C':dict(hem=1.10,shoulder=.262,square=.97,hanger=True,hook=True,collar=.045,head=(.090,.108,.160),seed=9,cuff=.985,sleeve=.012,seams=[((0,.95),(0,.30),8),((-.72,.36),(.72,.36),15)]),
}
def build(which):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=ART+'/Hush.fbx'); rig=bpy.data.objects['Hush_Rig']; old=bpy.data.objects['Hush']; d=DESIGNS[which]; M=looks()
    parts=head(M,d); s,K=suit(M,d); parts+=s; parts+=hands(M,old); 
    if d.get('apron',True): parts.append(apron(M,old))
    parts+=tape(M,K,.062 if d.get('apron',True) else .016)
    # one mesh, with the weights of the old body
    for o in parts:
        if o.data.shape_keys is None: o.shape_key_add(name='Basis'); o.shape_key_add(name='Scream')
        o['part']=1; at=o.data.attributes.new('part','INT','POINT'); n=abs(hash(o.name.split('.')[0]))%100000
    bpy.ops.object.select_all(action='DESELECT')
    names={}
    for o in parts: names.setdefault(o.name.split('.')[0],[]).append(o)
    for o in parts: o.select_set(True)
    return rig,old,parts,M,d
