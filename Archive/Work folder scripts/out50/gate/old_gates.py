import sys; H="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/out50/gate/"
exec(open(H+'kit_old.py').read()); exec(open(H+'old.py').read())
A=sys.argv[sys.argv.index('--')+1:]; WHICH=A[0]; OPEN=float(A[1]); SHOTS=A[2].split(','); W,HH=[int(v) for v in A[3].split('x')]; SAMP=int(A[4]); random.seed(4)
common_mats(); R_=random.Random(8)
surf('brick','factory_brick',2.2,'5c2a28',.65,.03,.6); age('brick',.45,.45,1.2); surf('old brick','worn_brick_wall',2.4,'5a4038',.4,.03,.5); age('old brick',.6,.4,1.2); surf('stone','concrete_slab_wall',2.5,'6f6a5e',.7,.012,.55); age('stone',.75,.45,.8); surf('carved','concrete_wall_008',2.0,'77705f',.75,.012,.45); age('carved',.85,.4,.2,s=(2.4,2.4,.10))
surf('road','asphalt_02',3,'44464d',.65,.01,.4); surf('slab','concrete_floor_worn_001',2.4,'5f5c55',.5,.01,.5); age('slab',0,.45,.3); surf('gravel','forrest_ground_03',3,'4a4032',.4,.04,.35)
surf('wood','old_planks_02',1.6,'5f5040',.5,.006,.5); surf('cream','wood_peeling_paint_weathered',1.8,'8d8264',.6,.008,.5); surf('redwood','wood_peeling_paint_weathered',1.8,'4f1c1c',.8,.008,.45); surf('tealwood','wood_peeling_paint_weathered',1.8,'23413f',.8,.008,.45); age('cream',.6,.2,0)
rusty('iron','1f2120',.6); rusty('black iron','15181a',.58); rusty('red iron','4a1a1a',.6); rusty('dark red','3d1416',.55); rusty('gold','6b5228',.58); rusty('teal iron','28403f',.58); rusty('blue iron','39434a',.58); rusty('bone','8a806a',.5); rusty('steel','5c5e5a',.6); rusty('white paint','8f897a',.52); rusty('mask','5a5347',.60); rusty('letters','9a917c',.40); rusty('lettersx','8f866f',.5); rusty('sheet','2b2623',.66); plain('lit','FFB058',.5,1.6)
exec(open(H+'gate_defs.py').read())
def big_letters(s,x0,x1,z,size,y,mat='letters',gone=(),hang=(),arc=0):
    n=len(s); 
    for i,ch in enumerate(s):
        if ch==' ' or i in gone: continue
        u=i/(n-1); x=x0+(x1-x0)*u; zz=z+arc*(1-(2*u-1)**2); t=math.degrees(math.atan(-4*arc*(2*u-1)/(x1-x0)*1.0)); h=i in hang; text(ch,mat,(x+(.05 if h else 0),y,zz-(.24 if h else 0)),size,'rock',(90,-t*-1+(24 if h else R_.uniform(-1.5,1.5)),0),.05)
def plate_door(g,X,laugh,solid=2.0,top0=3.7,top1=4.35):
    """an iron door: riveted plates below, bars like needles above, thread curls between them, a mask in the middle"""
    L=2.46; top=lambda a:top0+(top1-top0)*(a/L)**1.5
    for a in(.04,L): tube('iron',[(X(a),0,.08),(X(a),0,top(a))],.055,g,False)
    box('sheet',(X(L/2),0,(solid+.12)/2+.04),(L-.05,.035,solid-.1),par=g,bev=0)
    for z in(.16,1.05,solid,solid+.0): box('iron',(X(L/2),-.02,z),(L,.09,.12),par=g)
    for a in(.12,L/2,L-.12): box('iron',(X(a),-.02,solid/2+.05),(.11,.075,solid),par=g)
    for z in(.16,1.05,solid):
        for i in range(12): ball('iron',(X(.1+i*.206),-.07,z),(.05,.035,.05),g)
    for i in range(1,12):
        a=L*i/12
        if (i==9 and laugh) or (i==4 and not laugh): continue
        z=top(a)+.16; b=(.05*(1 if i%2 else -1) if i in(3,8) else 0); tube('iron',[(X(a),0,solid),(X(a+b),-.02,(solid+z)/2),(X(a),0,z)],.017,g,True,res=2); lathe('steel',(X(a),0,z-.05),[(0,.03),(.34,0)],par=g,seg=8); tube('steel',[(X(a)+.03*cos(t),0,z+.03+.055*sin(t)) for t in [k*pi/5 for k in range(10)]],.007,g,True,True,1)
    tube('iron',[(X(L*i/12),0,top(L*i/12)-.06) for i in range(13)],.045,g)
    for a,z,q in((.42,2.75,1),(2.0,3.0,-1),(.5,3.45,-1),(1.95,2.4,1)): tube('dark red',[(X(a)+q*.23*cos(t)*(1-t/15),-.03,z+.26*sin(t)*(1-t/15)) for t in [k*.45 for k in range(30)]],.014,g,True,res=1)
    c=X(L/2); relief('mask',(c,-.10,2.72),.50,'hollow',1 if laugh else -1,.6,n=170,chip=.022,seed=3 if laugh else 12,par=g,flat=.9,rot=(0,(0 if laugh else 5),0))
    for a,z,r in((.45,.6,.15),(2.0,.6,.15)): 
        lathe('gold',(X(a),-.045,z),[(0,r),(.03,r*.97),(.035,r*.75),(.02,r*.7),(.02,0)],(90,0,0),24,g); [ball('blackpaint',(X(a)+q*r*.25,-.068,z+w*r*.25),(.035,.02,.035),g) for q in(-1,1) for w in(-1,1)]
def leaves_(fn):
    for s in(-1,1): g=group((s*2.5,.2,0),-s*OPEN); g.rotation_euler=(0,math.radians(-.8 if s>0 else .5),math.radians(-s*OPEN)); fn(g,lambda x:-s*x,s<0)
def side_things(hutx=4.95):
    x=-8.65; welcome(x,2.6,tilt=-7); posters()
def boards(x,z,w,h,y,n=3,seed=1):
    R=random.Random(seed)
    for i in range(n): box('wood',(x+R.uniform(-.05,.05),y-.03*(i%2),z-h/2+h*(i+.5)/n),(w+R.uniform(.1,.35),.03,.17),(0,R.uniform(-9,9),0))
def shutter(x,z,w,h,y,down=.6): 
    for k in range(int(h*down/.09)): box('sheet',(x,y,z+h/2-.045-k*.09),(w,.03,.085),(12,0,0),bev=0)
def tick(x,y=-.02,z=1.62,w=1.15,h=.95):
    box('night',(x,y,z),(w,.12,h),bev=0); [box('iron',(x+s*(w/2+.06),y-.08,z),(.13,.2,h+.1)) for s in(-1,1)]; box('iron',(x,y-.08,z+h/2+.06),(w+.3,.22,.14)); box('stone',(x,y-.2,z-h/2-.05),(w+.36,.42,.09),(0,1.2,0)); shutter(x,z,w,h,y-.09,.55); box('redwood',(x,y-.1,z+h/2+.36),(w+.34,.06,.4),(0,-1.5,0)); text('TICKETS','cream',(x,y-.14,z+h/2+.37),.26,'rock',(90,-1.5,0),ext=.003,bev=0,w=w*.85)
    for k in range(6): tube('iron',[(x-w/2+.1+k*(w-.2)/5,y-.14,z-h/2),(x-w/2+.1+k*(w-.2)/5,y-.14,z+h/2)],.011,smooth=False)
def g1():
    for s in(-1,1):
        x=s*3.14; box('stone',(x,-.1,.42),(1.38,1.38,.84),bev=.04); box('brick',(x,-.1,3.2),(1.1,1.1,5.2),bev=.015); box('brick',(x,-.62,3.2),(.7,.12,4.4),bev=.01); [box('stone',(x,-.1,z),(1.18,1.18,.13),(0,R_.uniform(-.6,.6),0),bev=.025) for z in(1.75,4.85)]
        for k in range(8): box('brick',(x+R_.choice((-1,1))*.5,-.1+R_.choice((-1,1))*.5,R_.uniform(1.2,5.4)),(.16,.16,.08),(0,0,R_.uniform(-20,20)),bev=.01)
        box('stone',(x,-.1,5.85),(1.45,1.45,.24),(0,s*.8,0),bev=.04); box('stone',(x+(.05 if s>0 else 0),-.1,6.07),(1.2,1.2,.22),(0,(3 if s>0 else 0),6 if s>0 else 0),bev=.04)
        if s<0: lathe('stone',(x,-.1,6.17),[(0,.28),(.1,.32),(.2,.2),(.3,.34),(.55,.42),(.8,.34),(.98,.1),(1.0,0)],seg=24)
        else: lathe('stone',(x+.1,-.1,6.15),[(0,.28),(.1,.32),(.2,.2),(.26,.22),(.28,0)],(6,4,0),seg=24)
        tube('iron',[(x-s*.55,-.1,1.2),(x-s*.75,.1,1.2)],.05); tube('iron',[(x-s*.55,-.1,3.3),(x-s*.75,.1,3.3)],.05)
    # the arch: two old rails, a lattice, the name in single letters
    ar=lambda u,z0,r:( -2.75+5.5*u,-.1,z0+r*(1-(2*u-1)**2)); 
    for z0 in(6.05,7.05): tube('iron',[ar(i/24,z0,.85) for i in range(25)],.055)
    for i in range(24): a,b=ar(i/24,6.05,.85),ar((i+1)/24,7.05,.85); c,d=ar(i/24,7.05,.85),ar((i+1)/24,6.05,.85); tube('iron',[a,b],.012,None,False,res=1); tube('iron',[c,d],.012,None,False,res=1)
    plate('sheet',[[(-2.75+5.5*u,6.1+.85*(1-(2*u-1)**2)) for u in [i/20 for i in range(21)]]+[(-2.75+5.5*u,7.0+.85*(1-(2*u-1)**2)) for u in [i/20 for i in range(20,-1,-1)]]],(0,-.02,0),.03)
    [tube('iron',[(q*2.75,-.1,5.9),(q*2.75,-.1,7.1)],.06,smooth=False) for q in(-1,1)]
    big_letters('HOLLOW',-2.45,-.85,6.95,.72,-.24,hang=(3,),arc=0)
    big_letters('& SONS',.85,2.45,6.95,.72,-.24,gone=(4,))
    relief('mask',(0,-.34,7.7),.66,'closed',1,.66,n=240,chip=.02,seed=21,flat=.9); tube('iron',[(.70*cos(t),-.12,7.7+.92*sin(t)) for t in [2*pi*k/40 for k in range(40)]],.05,None,True,True)
    for i in range(15):
        u=(i+.5)/15; p=ar(u,7.17,.85); 
        if abs(p[0])<.9: continue
        lathe('black iron',(p[0],p[1],p[2]-.04),[(0,.05),(.05,.045)],seg=10); 
        if i not in(4,9): bulb((p[0],p[1],p[2]+.05),i==12,.09)
    light('POINT',(ar(12.5/15,7.4,.85)[0],-.4,7.6),14,'FFB36B',None,.06); light('SPOT',(-1.6,-1.6,6.4),45,'FFB36B',(0,-.2,7.7),.08,46)
    leaves_(plate_door); hut_old(); tick(-5.35); welcome(-8.65,2.6,tilt=-7); goose(-3.14,3.05,-.66,.75,True,26); goose(3.14,3.05,-.66,.75,False); goose(-8.65,3.4,on=False); goose(8.3,3.3,power=16)
    vines((3.5,-.68,.8),(1,0,0),(0,0,1),(0,-1,0),.7,4.8,16,3); vines((3.7,0,3.2),(1,0,0),(0,0,1),(0,-1,0),6,1.3,16,5); vines((-4.6,-.02,0),(1,0,0),(0,0,1),(0,-1,0),1.0,4.2,14,6)
def hut_old(x=5.15,y=-1.25,w=2.3,d=2.0):
    global light; keep=light
    def soft(kind,c,power,*a,**k): return keep(kind,c,power*.42,*a,**k)
    light=soft; hut(x,y,'brick','iron'); light=keep; fy=y-d/2
    for k in range(7): box('sheet',(x-1.32+k*.44,y,2.98-.02*(k%2)),(.46,2.7,.03),(7,R_.uniform(-1.5,1.5),0),bev=0)
    box('wood',(x,fy-.33,2.72),(2.7,.09,.13),(0,1.5,0)); text('GUARD','cream',(x,fy-.012,2.42),.24,'rock',ext=.003,bev=0,w=1.0); box('wood',(x+.6,fy-.03,1.55),(1.15,.03,.18),(0,31,0)); box('wood',(x+.55,fy-.06,1.75),(1.1,.03,.17),(0,-22,0))
def g2():
    for s in(-1,1):
        x=s*3.6; box('stone',(x,-.25,.4),(2.3,2.0,.8),bev=.04); box('brick',(x,-.25,3.5),(2.0,1.7,6.4),bev=.015)
        for q in(-.9,.9):
            for k in range(14): box('stone',(x+q,-1.0,.95+k*.42),(.38 if k%2 else .26,.32,.40),(0,0,R_.uniform(-1,1)),bev=.02)
        box('stone',(x,-.25,6.75),(2.35,2.05,.22),(0,s*.7,0),bev=.04); box('brick',(x,-.25,7.05),(1.95,1.65,.42),bev=.01)
        for k in range(5): 
            if not(s>0 and k in(3,4)): box('stone',(x-.8+k*.4,-1.02,7.36),(.36,.32,.2),(0,R_.uniform(-3,3),R_.uniform(-3,3)),bev=.03)
        box('night',(x,-1.09,5.35),(.72,.04,1.15),bev=0); box('stone',(x,-1.14,4.72),(1.0,.22,.13),(0,1,0)); box('stone',(x,-1.12,6.0),(1.0,.18,.16)); box('cream',(x,-1.12,5.35),(.05,.05,1.15)); box('cream',(x,-1.12,5.35),(.72,.05,.05)); 
        if s>0: boards(x,5.35,.8,1.1,-1.17,3,4)
    box('brick',(0,-.2,5.75),(5.4,1.3,2.0),bev=0); box('stone',(0,-.2,6.83),(5.4,1.5,.2),(0,.5,0),bev=.03)
    for i in range(12): 
        if i not in(8,9): box('stone',(-2.55+i*.464,-.9,7.0),(.42,.34,.2),(0,R_.uniform(-3,3),R_.uniform(-3,3)),bev=.03)
    n=13
    for i in range(n): a=pi*(.16+.68*(i+.5)/n); r=3.55; c=(-r*cos(a),-.92,1.32+r*sin(a)); box('stone',c,(.62,.42,.54),(0,-math.degrees(math.pi/2-a)+0 if False else math.degrees(a)-90+90-0,0),bev=.03) if False else None
    plate('stone',[[(-2.7,4.85)]+[(p[0],p[1]) for p in arch_pts(2.62,4.05,.62,20)[::-1]]+[(2.7,4.85)]],(0,-.88,0),.3,(90,0,0),None,.02)
    # the name, painted on the bricks a long time ago
    oldpaint(); big_letters('HOLLOW',-2.42,-1.12,5.95,.46,-.86,'oldpaint'); big_letters('& SONS',1.12,2.42,5.95,.46,-.86,'oldpaint')
    relief('carved',(0,-1.0,5.95),.88,'closed',1,.66,n=320,chip=.035,seed=31); 
    leaves_(plate_door)
    # what was the board of the theater
    x=-3.6; tick(x,-1.09,1.75,1.0,.95); box('night',(3.6,-1.09,1.8),(1.0,.04,1.15),bev=0); box('dim',(3.6,-1.10,1.8),(.92,.02,1.05),bev=0); [box('cream',(3.6+q,-1.13,1.8),(.06,.07,1.2)) for q in(-.52,0,.52)]; [box('cream',(3.6,-1.13,q),(1.1,.07,.07)) for q in(1.22,2.38)]; box('stone',(3.6,-1.2,1.14),(1.3,.4,.1),(0,-1,0)); boards(3.75,2.0,.75,.3,-1.19,1,7); text('GUARD','cream',(3.6,-1.112,2.72),.27,'rock',ext=.003,bev=0,w=.95)
    light('POINT',(3.6,-1.5,1.7),4,'FFB36B',None,.1); goose(-3.6,3.55,-1.1,.8,True,30); goose(3.6,3.55,-1.1,.8,False); welcome(-8.65,2.6,tilt=-7); goose(-8.65,3.4,on=False); goose(8.3,3.3,power=16); light('SPOT',(-1.3,-2.6,4.9),26,'FFB36B',(0,-1.0,6.0),.08,44); lathe('black iron',(-1.3,-1.6,5.05),[(0,.05),(.16,.12)],(-20,0,0),14); tube('iron',[(-1.3,-.85,5.0),(-1.3,-1.6,5.0)],.02)
    vines((2.6,-1.11,.8),(1,0,0),(0,0,1),(0,-1,0),2.0,6.6,30,3,.085); vines((-4.65,-1.11,3.8),(1,0,0),(0,0,1),(0,-1,0),1.0,3.4,10,5); vines((1.7,-.87,5.6),(1,0,0),(0,0,1),(0,-1,0),1.6,2.2,10,9)
def g3():
    # the face was painted across both doors; most of it is gone
    w,h=1500,1260; X=np.linspace(-2.5,2.5,w)[None,:].repeat(h,0); Z=np.linspace(0,4.2,h)[:,None].repeat(w,1); n1=fbm(h,w,6,8,.6,51); n2=fbm(h,w,22,6,.6,52); S_=lambda d,q=.02:1/(1+np.exp(np.clip(d/q,-50,50))); AX=np.abs(X); C=np.ones((h,w,3))*np.array([.52,.48,.38]); al=np.zeros((h,w))
    def ink(m,c,k=1): 
        nonlocal al
        m=np.clip(m,0,1)*k; C[:]=C*(1-m[...,None])+np.array(c)*m[...,None]; al=np.maximum(al,m)
    al=np.maximum(al,S_(((X/1.95)**2+((Z-2.25)/1.85)**2-1),.05)*.9)
    ink(np.exp(-((AX-1.25)/.35)**2-((Z-1.75)/.4)**2),(.30,.13,.10),.5)
    lid=2.62-.34*np.sqrt(np.clip(1-((AX-.85)/.52)**2,0,1)); ink(S_(np.abs(Z-lid)-.035,.012)*(np.abs(AX-.85)<.52),(.04,.035,.035)); ink(S_(np.abs(Z-(3.10+.22*np.cos((AX-.75)*2.2)))-.04*np.clip(1.4-np.abs(AX-.85)/.6,0,1),.012)*(np.abs(AX-.85)<.68),(.05,.04,.04))
    for k in range(5): bx=.45+k*.2; ink(S_(np.abs(AX-bx-.25*(2.40-Z)*(k-2)*.5)-.014,.008)*(Z<2.62-.34*math.sqrt(max(0,1-((bx-.85)/.52)**2)))*(Z>2.62-.34*math.sqrt(max(0,1-((bx-.85)/.52)**2))-.17),(.04,.035,.035))
    yc=1.02+.42*(AX/1.3)**2; th=.13*np.clip(1-(AX/1.38)**2,0,1)**.6; ink(S_(np.abs(Z-yc)-th,.015)*(AX<1.38),(.24,.045,.04)); ink(S_(np.abs(Z-yc)-.018,.01)*(AX<1.42),(.04,.02,.02)); ink(S_(np.abs(X-.10*np.sin((Z-1.6)*2.2)-.06)-.014,.01)*(Z>1.62)*(Z<2.45),(.10,.08,.07),.7)
    keep=np.clip((.63-n1)*9,0,1)*np.clip((n2-.20)*6,0,1); run=np.clip((np.repeat(fbm(8,w,24,4,.5,55)[3:4],h,0)-.52)*5,0,1); C*=(.62+.6*n2)[...,None]*(1-.55*run)[...,None]; al=al*keep*.92
    im=bpy.data.images.new('doors',w,h,alpha=True); im.pixels.foreach_set(np.concatenate([np.clip(C,0,1),al[...,None]],2).astype(np.float32).ravel()); im.filepath_raw=H+'doors.png'; im.file_format='PNG'; im.save(); im=bpy.data.images.load(H+'doors.png'); m,nt,b=shader('doors'); mats['doors']=m; t=nt.nodes.new('ShaderNodeTexImage'); t.image=im; nt.links.new(t.outputs[0],b.inputs['Base Color']); nt.links.new(t.outputs[1],b.inputs['Alpha']); b.inputs['Roughness'].default_value=.9
    for s in(-1,1):
        x=s*3.14; box('stone',(x,-.1,.42),(1.38,1.38,.84),bev=.04); box('brick',(x,-.1,3.3),(1.1,1.1,5.6),bev=.015); [box('brick',(x,-.1,z),(1.2,1.2,.16),bev=.01) for z in(4.9,5.12,5.34)]; box('stone',(x,-.1,6.2),(1.45,1.45,.24),(0,s*.8,0),bev=.04)
        for k in range(3): box('iron',(s*2.62,-.1,.7+k*1.5),(.2,.16,.2)) 
        if s>0: box('stone',(x,-.1,6.45),(1.0,1.0,.3),(4,3,9),bev=.05)
        goose(x,3.35,-.66,.75,s<0,28)
    # an old rail across, the name stands on it
    box('iron',(0,-.1,5.55),(5.4,.34,.05)); box('iron',(0,-.1,5.85),(5.4,.34,.05)); box('iron',(0,-.1,5.7),(5.4,.05,.3)); [box('iron',(-2.4+k*.8,-.1,5.7),(.05,.3,.28)) for k in range(7)]
    big_letters('HOLLOW',-2.35,-.35,6.28,.80,-.1,hang=(),gone=(1,)); big_letters('& SONS',.35,2.35,6.28,.80,-.1,gone=()); [tube('iron',[(-2.4+k*.4,.05,5.85),(-2.4+k*.4,.05,6.6)],.014,smooth=False) for k in range(13)]; tube('iron',[(-2.45,.05,6.45),(2.45,.05,6.45)],.018,smooth=False)
    text('O','iron',(-3.95,-.86,.40),.80,'rock',(74,14,12),.05)
    for i in range(9): 
        lathe('black iron',(-2.2+i*.55,-.16,5.52),[(0,.05),(-.05,.045)],seg=10)
        if i in(1,2,5,8): bulb((-2.2+i*.55,-.16,5.42),i==5,.085)
    light('POINT',(.55,-.32,5.35),9,'FFB36B',None,.06)
    def door(g,X_,left):
        L=2.46; s=-1 if left else 1; z1=4.25
        for k in range(4): box('sheet',(X_(.31+k*.615),.004*(k%2),2.16),(.61,.03,4.1),(0,0,0),par=g,bev=.004)
        for z in(.2,1.5,2.95,4.15): box('iron',(X_(L/2),.05,z),(L,.07,.14),par=g); [ball('iron',(X_(.08+i*.192),-.025,z),(.036,.024,.036),g) for i in range(13)]
        x0,x1=X_(0),X_(L); u=lambda x:(x+s*2.5+2.5)/5; mesh('paint',[(x0,-.032,.05),(x1,-.032,.05),(x1,-.032,4.2),(x0,-.032,4.2)],[(0,1,2,3) if x1>x0 else (3,2,1,0)],'doors',par=g,uv=[(u(x0),.05/4.2),(u(x1),.05/4.2),(u(x1),1),(u(x0),1)])
        for i in range(12): a=.1+i*.205; tube('steel',[(X_(a),0,4.2),(X_(a+(.07 if i in(4,9) else 0)),0,4.62)],.014,g,False); lathe('steel',(X_(a+(.07 if i in(4,9) else 0)),0,4.6),[(0,.024),(.26,0)],par=g,seg=8)
        tube('iron',[(X_(L-.16),-.09,2.0),(X_(L-.10),-.14,1.85),(X_(L-.13),-.10,1.62)],.018,g)
    leaves_(door); tube('iron',[(-.1,-.03,2.0),(-.05,-.10,1.6),(.02,-.09,1.25),(.0,-.06,.9)],.022)
    hut_old(); tick(-5.35); welcome(-8.65,2.6,tilt=-7); goose(-8.65,3.4,on=False); goose(8.3,3.3,power=16)
    vines((3.45,-.68,.8),(1,0,0),(0,0,1),(0,-1,0),.7,5.2,18,3); vines((3.7,0,3.2),(1,0,0),(0,0,1),(0,-1,0),6,1.3,16,5); vines((-4.6,-.02,0),(1,0,0),(0,0,1),(0,-1,0),1.0,4.2,14,6)
def oldpaint():
    m,nt,b=shader('oldpaint'); mats['oldpaint']=m; N=nt.nodes.new; L=nt.links.new; q=N('ShaderNodeNewGeometry'); n=N('ShaderNodeTexNoise'); n.inputs['Scale'].default_value=5; n.inputs['Detail'].default_value=10; n.inputs['Roughness'].default_value=.7; L(q.outputs['Position'],n.inputs['Vector']); r=N('ShaderNodeMapRange'); r.inputs[1].default_value=.60; r.inputs[2].default_value=.46; L(n.outputs[0],r.inputs[0]); L(r.outputs[0],b.inputs['Alpha']); b.inputs['Base Color'].default_value=lin('8f8670'); b.inputs['Roughness'].default_value=.95
def im_name(x,y,z,w,h):
    import tempfile; ww,hh=1536,320; n1=fbm(hh,ww,10,7,.6,41); n2=fbm(hh,ww,30,4,.5,42)
    o=img(SG+'Front_Name_color.png'); a=np.empty(o.size[0]*o.size[1]*4,np.float32); o.pixels.foreach_get(a); a=a.reshape(o.size[1],o.size[0],4)[...,:3].mean(2); yi=(np.linspace(0,a.shape[0]-1,hh)).astype(int); xi=(np.linspace(0,a.shape[1]-1,ww)).astype(int); a=a[yi][:,xi]; ink=np.clip((a-.32)*4,0,1); al=np.clip((ink*.95+.0)*np.clip((.66-n1)*5,0,1)*np.clip((n2-.22)*4,0,1),0,1)*.85; C=np.ones((hh,ww,3))*np.array([.50,.45,.36]); im=bpy.data.images.new('ghost',ww,hh,alpha=True); im.pixels.foreach_set(np.concatenate([C,al[...,None]],2).astype(np.float32).ravel()); im.filepath_raw=H+'ghost.png'; im.file_format='PNG'; im.save(); im=bpy.data.images.load(H+'ghost.png'); m,nt,b=shader('ghost'); mats['ghost']=m; t=nt.nodes.new('ShaderNodeTexImage'); t.image=im; nt.links.new(t.outputs[0],b.inputs['Base Color']); nt.links.new(t.outputs[1],b.inputs['Alpha']); b.inputs['Roughness'].default_value=.95; face('ghost',(x,y,z),w,h)
def trees_():
    for (x,y,n,s) in((-24,16,'Fir0_0',1.1),(-19,22,'Fir1_1',1.2),(-28,9,'Fir2_0',1),(-31,20,'Fir0_1',1.2),(-22,28,'Fir2_1',1.3),(26,30,'Fir1_0',1.1),(20,34,'Fir0_0',1.3),(33,26,'Fir2_0',1.2),(-36,12,'Fir1_1',1.1),(-16,30,'Fir0_1',1.2),(-13.5,26,'Fir2_0',1)): put(n,(x,y,-.4),random.uniform(0,360),s)
world(); trees_(); {'1':g1,'2':g2,'3':g3}[WHICH](); posters()
for i in range(150):
    s=R_.choice((-1,1)); x=s*R_.uniform(3.8,14); y=R_.uniform(-1.0,-.4) if R_.random()<.7 else R_.uniform(-8,-1); 
    if 3.9<x<6.5 and y>-2.5: continue
    put(R_.choice(('Grass0','Grass2','Tuft0','Weed0','Fern1','Herb0')),(x,y,-.03),R_.uniform(0,360),R_.uniform(1.0,1.9))
leaves_on(-14,14,-9,-.2,.02,1700); leaves_on(-3.3,3.3,-15,3,.012,700)
vines((-14,-.02,0),(1,0,0),(0,0,1),(0,-1,0),3.4,4.4,40,11); vines((9.6,-.02,0),(1,0,0),(0,0,1),(0,-1,0),4.4,4.2,40,12)
for x,y,w,h in((1.6,-6.2,2.6,1.0),(-1.3,-9.5,1.9,.8),(.2,-3.4,1.3,.5)):
    o=mesh('puddle',[(w/2*(1+.18*sin(3*a+x))*cos(a),h/2*(1+.2*cos(5*a))*sin(a)*1.6,0) for a in [2*pi*i/40 for i in range(40)]],[tuple(range(40))],'water' if 'water' in mats else plain('water','0b0f14',.03)); o.location=(x,y,.012)
night(.0028,1.4,.26,1.0,(13,13,8),SAMP)
car=[light('SPOT',(s*.65+1.55,-17,.85),1000,'FFD79A',(s*1.4+.4,0,2.6),.1,58,.8) for s in(-1,1)]
def each(s):
    for l in car: l.data.energy=2600 if s in('car','door') else 1100
shoot('G'+WHICH,{'car':((1.55,-15.5,1.9),(0,0,4.2),58),'left':((-6.6,-8.6,1.7),(.6,-.3,3.5),66),'right':((1.4,-7.4,1.7),(4.4,-1.0,2.1),52),'door':((-1.2,-6.4,1.7),(.3,0,3.6),62)},SHOTS,W,HH,each)
