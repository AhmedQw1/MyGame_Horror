import sys; H="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/out50/gate/"
exec(open(H+'kit_old.py').read()); exec(open(H+'old.py').read())
A=sys.argv[sys.argv.index('--')+1:]; WHICH=A[0]; SHOTS=A[1].split(','); W,HH=[int(v) for v in A[2].split('x')]; SAMP=int(A[3]); random.seed(11)
common_mats()
surf('stone','concrete_slab_wall',2.5,'6f6a5e',.7,.012,.5); age('stone',.75,.5,1.4); surf('carved','concrete_wall_008',2.0,'77705f',.75,.012,.45); age('carved',.85,.45,.2,s=(2.2,2.2,.10))
surf('brick','worn_brick_wall',2.4,'5a3a30',.55,.03,.5); age('brick',.45,.5,1.6); surf('soot brick','factory_brick',2.2,'4a2c28',.7,.03,.6); age('soot brick',.45,.45,1.6)
surf('road','asphalt_02',3,'41434a',.7,.01,.4); surf('mud','forrest_ground_03',3,'4a4032',.4,.05,.3); surf('leafy','forest_leaves_03',2.4,'5b4a34',.45,.05,.2); age('leafy',.0,.5,0); surf('wood','old_planks_02',1.6,'5a4a38',.5,.006,.5); surf('planks','wood_peeling_paint_weathered',1.8,'8a7a58',.6,.008,.5); age('planks',.6,.2,0)
rusty('iron','20211f',.62); rusty('black iron','15181a',.6); rusty('rail','2a2624',.75); rusty('old red','4a1517',.55); rusty('white paint','8f897a',.55); rusty('gold','6f5326',.55); rusty('mask','5a5347',.60); rusty('letters','9a917c',.40); rusty('lettersx','8d8470',.5)
R_=random.Random(5)
hx=4.9; st=2.1; rd=3.0; WH=7.6; TOP=8.9
def arch(g=0,n=28): return [(-hx-g,-.3),(-hx-g,st)]+[(-(hx+g)*cos(pi*i/n),st+(rd+g)*sin(pi*i/n)) for i in range(1,n)]+[(hx+g,st),(hx+g,-.3)]
def bankh(x,y):
    ax=abs(x); s=max(0,min(1,(y+6.5)/9.5)); s=s*s*(3-2*s); f=max(0,min(1,(58-ax)/18)); wob=.55*sin(x*.43+y*.3)+.35*sin(x*1.1-y*.7)+.18*sin(x*2.3+y*1.9); base=.25*max(0,ax-5)*.12
    return base+8.3*s*f+wob*min(1,max(0,ax-8.2))*.8*(1 if s<.98 else .3)
def bank():
    for q in(-1,1):
        nx,ny=90,60; V=[];F=[]; N=fbm(ny+1,nx+1,9,6,.6,4 if q<0 else 5)
        for j in range(ny+1):
            for i in range(nx+1):
                x=q*(7.75+50*(i/nx)**1.5); y=-24+44*j/ny; edge=min(1,i/2); V.append((x,y,bankh(x,y)*(1 if y>-6.5 else 1)+(N[j,i]-.5)*1.1*edge if y>-7 else .1*max(0,abs(x)-5)*.5+(N[j,i]-.5)*.7*edge))
        for j in range(ny):
            for i in range(nx): a=j*(nx+1)+i; F.append((a,a+1,a+nx+2,a+nx+1) if q>0 else (a,a+nx+1,a+nx+2,a+1))
        mesh('bank',V,F,'leafy',True)
    box('road',(0,-20,-.1),(6.9,64,.2),bev=0); box('mud',(0,-20,-.16),(16.4,64,.24),bev=0); box('road',(0,40,-.1),(6.9,70,.2),bev=0); box('mud',(0,50,-.2),(120,76,.2),bev=0)
    for i in range(10): 
        if i not in(2,5,6): box('white paint',(0,-4-i*3,.002),(.1,1.4,.006),bev=0)
    # mud pushed over the edges of the road, and leaves
    for i in range(46):
        s=R_.choice((-1,1)); y=R_.uniform(-26,-1); r=R_.uniform(.25,.7); o=mesh('mud',[(r*(1+.25*sin(3*a+i))*cos(a),r*1.9*(1+.2*cos(4*a+i))*sin(a),0) for a in [2*pi*k/20 for k in range(20)]],[tuple(range(20))],'mud'); o.location=(s*(3.5+R_.uniform(-.25,.5)),y,.006+i*.0002)
    leaves_on(-7.4,7.4,-24,2,.01,2600); leaves_on(8,24,-9,1,lambda x,y:bankh(x,y)+.05,1500,3); leaves_on(-24,-8,-9,1,lambda x,y:bankh(x,y)+.05,1500,4)
    # rails on top
    for d in(4.8,6.2): box('rail',(0,d,8.75),(90,.07,.14),bev=0)
    for i in range(70): box('wood',(-42+i*1.2,5.5,8.62),(.24,2.3,.14),(0,0,R_.uniform(-3,3)),bev=0)
def plants():
    for i in range(26):
        s=R_.choice((-1,1)); x=s*R_.uniform(8.4,26); y=R_.uniform(-6.5,1.5); put(R_.choice(('RockA0','RockA1','RockA2','RockB0','RockB1','RockB2')),(x,y,bankh(x,y)-.35*1),R_.uniform(0,360),R_.uniform(.7,1.9),(R_.uniform(-20,20),R_.uniform(-20,20)))
    for i in range(150):
        s=R_.choice((-1,1)); x=s*(7.9+18*R_.random()**1.4); y=R_.uniform(-12,2.5); n=R_.choice(('Fern0','Fern1','Fern0','Shrub0','Shrub1','Herb0','Tuft0','Tuft0','Grass0')); k={'F':1.1,'S':.8,'H':2.2,'T':1.3,'G':1.8}[n[0]]; put(n,(x,y,(bankh(x,y) if y>-7 else .1*(abs(x)-5)*.5)-.06),R_.uniform(0,360),k*R_.uniform(.7,1.3))
    for i in range(110):
        s=R_.choice((-1,1)); x=s*R_.uniform(3.7,7.3); y=R_.uniform(-24,-.7); put(R_.choice(('Grass0','Grass2','Tuft0','Weed0')),(x,y,-.04),R_.uniform(0,360),R_.uniform(.9,1.7))
    for (x,y,n,s) in((-13,4,'Fir0_0',.95),(-18.5,1,'Fir2_0',1.05),(-25,6,'Fir1_0',1),(-10.8,9,'Fir2_1',.8),(14.5,5,'Fir2_0',1),(20,2,'Fir0_1',1.05),(27,7,'Fir1_1',1),(11.5,10,'Fir0_0',.8),(-32,2,'Fir0_1',1.1),(34,1,'Fir2_0',1.1),(-14,-14,'Fir0_0',1),(-19,-19,'Fir2_1',1),(13,-15,'Fir1_0',1),(18,-20,'Fir0_1',1),(-11.5,-25,'Fir2_0',1.1),(24,-10,'Fir0_0',1),(-25,-9,'Fir1_1',1.05),(-3,20,'Fir2_1',.0)):
        if s: put(n,(x,y,(bankh(x,y) if y>-7 else .2)-.3),R_.uniform(0,360),s)
    put('dead_tree_trunk_02',(-10.6,-4.2,bankh(-10.6,-4.2)+.1),24,1.5,(0,14)); put('tree_stump_01',(10.6,-7.6,.3),40,1.1)
    # roots hang over the walls, dead branches
    for i in range(34):
        s=R_.choice((-1,1)); y=-R_.uniform(.3,5.4); z=wingtop(y); x=s*(WH+.02); L=R_.uniform(.5,1.9); p=[(x+s*.5,y,z+.12),(x+s*.05,y+R_.uniform(-.1,.1),z+.1)]+[(x-s*(.30+R_.uniform(0,.09)),y+R_.uniform(-.18,.18)*k,z-L*k/3) for k in(.5,1,2,3)]; tube('stem',p,R_.uniform(.012,.035),None,True,res=1)
def wingtop(y): return 6.4 if y>-2.2 else 4.5 if y>-4.4 else 2.7
def shell(front,wing,inside='brick'):
    """the old portal: wall with its hole, the walls beside the road, the way through"""
    n=len(arch()); out=[(-WH,-.3),(-WH,TOP),(WH,TOP),(WH,-.3)]; plate(front,[out+[(p[0],p[1]) for p in arch()[::-1]]],(0,.3,0),.6,(90,0,0),None,0)
    a=arch(); V=[];F=[]
    for k in range(7): V+=[(p[0],.05+k*2,p[1]) for p in a]
    for k in range(6):
        for i in range(n-1): q=k*n+i; F.append((q,q+1,q+n+1,q+n))
    mesh('barrel',V,F,inside,False)
    for s in(-1,1):
        for (y0,y1) in((-2.2,0),(-4.4,-2.2),(-6.6,-4.4)):
            t=wingtop((y0+y1)/2); box(wing,(s*(WH+.05),(y0+y1)/2,t/2-.2),(.55,2.2,t+.4),(0,s*R_.uniform(0,1.2),0),bev=.02); 
            for k in range(3): box('stone',(s*(WH+.05)+R_.uniform(-.03,.03),y0+.37+k*.73,t+.07),(.72,.70,.16),(R_.uniform(-2.5,2.5),R_.uniform(-2.5,2.5),R_.uniform(-2,2)),bev=.03)
def coping(z=TOP,skip=()):
    for i in range(15):
        if i in skip: continue
        box('stone',(-7.5+i*1.071,.25,z+.13),(1.05,.95,.27),(R_.uniform(-1.4,1.4),R_.uniform(-1.2,1.2),R_.uniform(-1.5,1.5)),bev=.035)
def voussoirs(mat='stone',g=.62,skip=(),y=-.06):
    n=23
    for i in range(n):
        if i in skip: continue
        a=pi*(i+.5)/n; r1=(hx+g/2,rd+g/2); c=(-r1[0]*cos(a),y+R_.uniform(-.03,.03),st+r1[1]*sin(a)); t=math.degrees(math.atan2(sin(a)*r1[1]/rd*1.0,-cos(a)*r1[0]/hx)); L=pi*sum(r1)/2/n*.96; box(mat,c,(g*R_.uniform(.94,1.05),.5,L),(0,-t,0),bev=.03)
    for s in(-1,1):
        for k in range(4): box(mat,(s*(hx+g/2),y,.05+k*.53),(g*(1.12 if k%2 else .92),.5,.51),(0,0,R_.uniform(-1,1)),bev=.03)
def sign(c,rot,w=4.6,h=1.15,mat=None):
    g=group(c); g.rotation_euler=[math.radians(q) for q in rot]
    for k in range(4): box('planks',(R_.uniform(-.05,.05),0,-h/2+h*(k+.5)/4),(w-R_.uniform(0,.22),.05,h/4-.012),(0,R_.uniform(-.5,.5),0),par=g)
    for s in(-1,1): box('wood',(s*w*.36,.05,0),(.12,.06,h+.05),par=g)
    text('OPEN WIDE','old red',(0,-.03,.17),.62,'rock',ext=.003,par=g,bev=0,w=w*.62); text('LIGHTS ON.  ARMS IN.  NO REFUNDS.','blackpaint',(0,-.03,-.32),.2,'sans',ext=.003,par=g,bev=0,w=w*.7); return g
def chain(a,b,r=.018): tube('iron',[a,((a[0]+b[0])/2,(a[1]+b[1])/2,(a[2]+b[2])/2-.03),b],r)
# ---------- 1: the stone sleeper ----------
def t1():
    shell('soot brick','brick'); voussoirs('stone',.7,skip=(17,)); coping(skip=(6,7,8,12)); 
    for s in(-1,1): 
        box('stone',(s*6.9,-.12,4.4),(1.0,.5,9.0),bev=.03); box('stone',(s*6.9,-.2,.45),(1.25,.75,1.1),(0,0,1),bev=.04); box('stone',(s*6.9,-.18,8.5),(1.3,.75,.45),bev=.04)
    # the face lies over the arch like a sleeper on a pillow, wider than the road
    box('carved',(0,.35,9.0),(4.6,.8,1.3),bev=.05); relief('carved',(0,-.12,7.75),2.28,'closed',1,.64,n=420,chip=.028,seed=5)
    for i,ch in enumerate('HOLLOW'):
        if i!=4: text(ch,'letters',(-6.0+i*.66,-.10,7.55+(-.3 if i==3 else R_.uniform(-.02,.02))),.92,'rock',(90,(24 if i==3 else R_.uniform(-2,2)),0),.045)
    for i,ch in enumerate('&SONS'): text(ch,'letters',(3.0+i*.72,-.10,7.55+R_.uniform(-.02,.02)),.92,'rock',(90,R_.uniform(-2,2),0),.045)
    for z in(7.05,8.05): [box('iron',(s*4.45,-.05,z),(4.1,.06,.06)) for s in(-1,1)]
    sign((-9.2,-7.4,1.5),(-4,-5,16),3.0,.8); [box('wood',(-9.2+q,-7.2,.9),(.12,.12,2.2),(3,2,0)) for q in(-1.1,1.1)]
    vines((3.2,-.02,5.2),(1,0,0),(0,0,1),(0,-1,0),3.9,3.6,16,3); vines((5.7,-.4,0),(1,0,0),(0,0,1),(0,-1,0),1.9,8.8,26,4,.085); vines((-7.6,-.4,3.4),(1,0,0),(0,0,1),(0,-1,0),1.6,5.4,14,5); vines((1.1,-.75,8.2),(1,0,0),(0,0,1),(0,-1,0),1.6,1.9,12,9)
    goose(-6.9,6.4,-.36,.8,True,55); goose(6.9,6.4,-.36,.8,False)
# ---------- 2: the painted face ----------
def t2():
    shell('brick','brick'); w,h=2048,1200; X=np.linspace(-WH,WH,w)[None,:].repeat(h,0); Z=np.linspace(0,TOP,h)[:,None].repeat(w,1)
    n1=fbm(h,w,6,8,.58,21); n2=fbm(h,w,16,7,.6,22); n3=fbm(h,w,3,4,.5,23); st_=fbm(h,w,40,3,.5,24); drip=np.repeat(fbm(8,w,26,4,.5,25)[3:4],h,0)
    C=np.ones((h,w,3))*np.array([.50,.45,.34]); 
    def lay(mask,colr,k=1): 
        global_=np.clip(mask,0,1)*k; C[:]=C*(1-global_[...,None])+np.array(colr)*global_[...,None]
    fade=np.clip((n2-.24)*4.6,0,1)*np.clip(1.35-(n1-.4)*1.3,0,1); S_=lambda d,q=.03:1/(1+np.exp(np.clip(d/q,-50,50)))
    AX=np.abs(X)
    # shadow of a cheek and a brow, only just there
    lay(np.exp(-((AX-5.9)/1.0)**2-((Z-3.3)/1.7)**2),(.42,.20,.15),.42)
    for s in(-1,1):
        x=(X-s*3.15)*s; z=Z-6.95; up=.80*np.sqrt(np.clip(1-(x/1.55)**2,0,1))+.06; lo=-.36*np.sqrt(np.clip(1-(x/1.55)**2,0,1))-.0; inside=S_(np.maximum(z-up,lo-z))*(np.abs(x)<1.55)
        lay(inside,(.60,.57,.47),.9*1); ir=np.sqrt((x+.12)**2+(z-.16)**2); lay(inside*S_(ir-.56),(.10,.17,.19),1); lay(inside*S_(np.abs(ir-.54)-.035),(.03,.05,.06),1); lay(inside*S_(ir-.27),(.02,.02,.025),1); lay(inside*S_(np.sqrt((x-.02)**2+(z-.36)**2)-.07),(.62,.6,.5),1)
        lay(S_(np.abs(z-up)-.075,.02)*(np.abs(x)<1.62),(.05,.04,.045),1); lay(S_(np.abs(z-lo)-.03,.015)*(np.abs(x)<1.5),(.10,.06,.055),.9); lay(S_(np.abs(z-up-.34-.1*np.sin(x*1.2))-.03,.02)*(np.abs(x)<1.35),(.12,.08,.07),.7)
        b=1.42+.22*np.cos((x+.2)*1.25)+.0*x; lay(S_(np.abs(z-b)-.13*np.clip(1.25-np.abs(x)/1.6,0,1),.03)*(np.abs(x)<1.75),(.07,.055,.055),.95)
        for k in range(5): 
            bx=1.35-.55*k; lay(S_(np.abs(x-bx-.18*(z-up))-.022,.012)*(z>up)*(z<up+.30),(.05,.04,.045),.9)
    # his lips run around the hole
    ra=np.where(Z>st,np.sqrt((X/hx)**2+(np.clip(Z-st,0,None)/rd)**2),AX/hx); d=(ra-1)*4.0
    lay(S_(np.abs(d-.42)-.40,.04),(.30,.055,.05),.95); lay(S_(np.abs(d-.44)-.05,.05),(.17,.03,.03),.7); lay(S_(np.abs(d-.86)-.03,.02),(.09,.035,.03),.9)
    lay(S_(np.abs(Z-(1.9+.42*(AX-5.7)+.5*(AX-5.7)**2))-.035,.02)*(AX>5.75)*(AX<7.1),(.09,.035,.03),.8)
    C[:]=C*fade[...,None]+np.array([.36,.33,.27])*(1-fade[...,None]); C*=(.55+.75*n2)[...,None]; run=np.clip((drip-.55)*5,0,1)*np.clip(.35+Z/TOP*.8,0,1); C*=(1-.62*run)[...,None]; C*=(1-.5*np.clip(1.4-Z,0,1))[...,None]
    crack=np.abs(fbm(h,w,5,6,.55,31)-.5); C*=(1-.75*np.exp(-(crack/.0035)**2))[...,None]
    hole=n1*.72+n2*.28+.10*np.clip(1.6-Z,0,1.6)/1.6+.10*np.clip(AX-6.6,0,1)+.07*np.clip(Z-8.2,0,1)-.10*np.exp(-((AX-3.15)/1.7)**2-((Z-7.0)/1.1)**2); alpha=(hole<.565)*(ra>1.0); edge=np.clip((hole-.53)/.035,0,1); C=C*(1-edge[...,None]*.35)+np.array([.5,.47,.4])*edge[...,None]*.35
    im=bpy.data.images.new('mural',w,h,alpha=True); im.pixels.foreach_set(np.concatenate([np.clip(C,0,1)**(1/1.0),alpha[...,None].astype(float)],2).astype(np.float32).ravel()); im.filepath_raw=H+'mural.png'; im.file_format='PNG'; im.save(); im=bpy.data.images.load(H+'mural.png');
    m,nt,b=shader('mural'); mats['mural']=m; t=nt.nodes.new('ShaderNodeTexImage'); t.image=im; nt.links.new(t.outputs[0],b.inputs['Base Color']); nt.links.new(t.outputs[1],b.inputs['Alpha']); b.inputs['Roughness'].default_value=.9; bu=nt.nodes.new('ShaderNodeBump'); bu.inputs['Distance'].default_value=.02; nt.links.new(t.outputs[0],bu.inputs['Height']); nt.links.new(bu.outputs[0],b.inputs['Normal'])
    for y in(-.035,-.045,-.055): face('mural',(0,y,TOP/2),2*WH,TOP)
    voussoirs('stone',.30,y=.02); coping(skip=(3,4,11)); 
    # what is left of the lamps and of the teeth
    for i in range(27):
        a=pi*(i+.5)/27; r=(hx+.86,rd+.86); p=(-r[0]*cos(a),-.12,st+r[1]*sin(a)); lathe('black iron',(p[0],-.03,p[2]),[(0,.06),(.05,.045)],(90,0,0),10)
        if i in(3,11,12,20): bulb(p,i in(3,20),.10)
        elif i%4: bulb(p,False,.10)
    for x in(-4.6,3.9): light('POINT',(x,-.5,4.2),11,'FFB36B',None,.08)
    g=sign((.3,-.42,8.35),(4,-6,0),2.9,.8); chain((-.8,-.05,9.0),(-.85,-.4,8.8)); chain((1.3,-.05,9.1),(1.45,-.4,8.55))
    for k,(x,dz,r) in enumerate(((-2.4,0,4),(-1.5,.1,-6),(1.2,0,3),(2.3,-.12,14))): z=st+rd*math.sqrt(1-(x/hx)**2); box('planks',(x,.0,z-.30+dz),(.52,.07,.66),(0,r,0))
    vines((-7.6,-.1,0),(1,0,0),(0,0,1),(0,-1,0),1.7,8.5,24,3,.085); vines((5.9,-.1,5.2),(1,0,0),(0,0,1),(0,-1,0),1.7,3.7,14,6)
# ---------- 3: the iron way in ----------
def t3():
    shell('soot brick','brick'); voussoirs('stone',.55,skip=(5,18)); coping(skip=(2,9,10)); 
    for s in(-1,1): box('soot brick',(s*6.55,-.35,3.9),(1.2,1.0,8.2),bev=.03); box('stone',(s*6.55,-.35,8.1),(1.5,1.3,.3),(0,s*1.5,0),bev=.04); box('stone',(s*6.55,-.35,.4),(1.45,1.25,1.0),bev=.04)
    # fan of iron in the arch, a mask hangs in it
    y=-.22; f=lambda k,a:(-(hx-.1)*k*cos(a),y,st+(rd-.1)*k*sin(a)); a0=.62; ins=lambda a:max(.0,1)
    for k in(1.0,.80): tube('iron',[f(k,a0+(pi-2*a0)*i/30) for i in range(31)],.05)
    for i in range(21): a=a0+(pi-2*a0)*i/20; p=f(1,a); q=f(.80,a); tube('iron',[p,q],.02,None,False); e=f(.76,a); lathe('iron',e,[(0,.045),(-.16,0)],(0,0,0),8)
    for i in range(10): a=a0+(pi-2*a0)*(i+.5)/10; c=f(.90,a); tube('old red',[(c[0]+.14*cos(t)*(1-t/14),y-.03,c[2]+.14*sin(t)*(1-t/14)) for t in [k*.5 for k in range(24)]],.014,None,True,res=1)
    relief('mask',(0,-.42,5.40),1.02,'hollow',1,.66,n=240,chip=.02,seed=8,rot=(-4,5,0)); chain((-.5,-.3,6.5),(-.55,-.1,7.2)); chain((.45,-.3,6.6),(.5,-.1,7.2))
    for i,ch in enumerate('HOLLOW & SONS'):
        if ch==' ' or i==10: continue
        x=-3.5+7.0*i/12; hang=i==4; text(ch,'letters',(x+(.06 if hang else 0),-.12,7.75+(-.28 if hang else R_.uniform(-.02,.02))),.92,'rock',(90,(22 if hang else R_.uniform(-2,2)),0),.045)
    box('iron',(0,-.06,7.28),(8.0,.07,.07)); box('iron',(0,-.06,8.2),(8.0,.07,.07))
    # two leaves: one still stands open, the other fell off its hinge
    def leaf(g,L=4.3):
        top=lambda t:3.4+.75*sin(t*pi/2)
        for a in(0,L): tube('iron',[(a,0,.05),(a,0,top(a/L))],.05,g,False)
        for i in range(1,17):
            a=L*i/17; 
            if i in(6,13): continue
            z=top(a/L)+.22; tube('iron',[(a,0,.1),(a,0,z)],.018,g,False); lathe('iron',(a,0,z-.05),[(0,.035),(.3,0)],par=g,seg=8); tube('iron',[(a+.035*cos(t),0,z+.02+.05*sin(t)) for t in [k*pi/5 for k in range(10)]],.008,g,True,True,1)
        for z in(.15,1.2,2.9): box('iron',(L/2,0,z),(L,.05,.09),par=g)
        tube('iron',[(L*i/12,0,top(i/12)) for i in range(13)],.04,g); 
        for i in range(5):
            c=(.45+i*.85,2.05); tube('iron',[(c[0]+.30*cos(t)*(1-t/16),-.02,c[1]+.42*sin(t)*(1-t/16)) for t in [k*.5 for k in range(28)]],.016,g,True,res=1); lathe('letters' if i%2 else 'old red',(c[0],-.03,c[1]),[(0,.13),(.03,.12),(.035,0)],(90,0,0),18,g)
        relief('mask',(L*.62,-.07,1.98),.42,'hollow',-1 if g.location.x>0 else 1,.6,n=120,chip=.02,seed=6,par=g,flat=.8)
    g=group((-5.15,-.7,.0),-78); leaf(g); g.rotation_euler=(0,math.radians(2.5),math.radians(-78)); g=group((5.3,-.9,0)); leaf(g); g.rotation_euler=(math.radians(-13),math.radians(3),math.radians(-94)); g.location=(5.6,-.8,.0)
    # the little house for the tickets, empty for years
    x,yy=-6.0,-7.4; box('planks',(x,yy,.6),(1.5,1.4,1.2)); [box('planks',(x+a*.7,yy+b*.65,1.8),(.1,.1,1.4)) for a in(-1,1) for b in(-1,1)]; box('planks',(x,yy+.65,1.8),(1.5,.06,1.3)); box('wood',(x,yy-.05,2.62),(2.0,2.0,.09),(6,5,0)); box('wood',(x,yy-.8,1.24),(1.6,.4,.06),(4,0,0)); box('wood',(x+.1,yy-.7,1.85),(1.5,.03,.17),(0,24,0)); text('TICKETS','old red',(x,yy-.72,.85),.3,'rock',ext=.003,bev=0,w=1.05)
    sign((4.95,-6.4,1.25),(-14,9,-28),2.6,.75); goose(-6.55,6.9,-.86,.8,True,60); goose(6.55,6.9,-.86,.8,False)
    vines((5.95,-.86,0),(1,0,0),(0,0,1),(0,-1,0),1.3,8.0,20,3,.085); vines((-7.4,-.1,4.5),(1,0,0),(0,0,1),(0,-1,0),1.3,4.2,12,4); vines((-4.4,-.02,6.7),(1,0,0),(0,0,1),(0,-1,0),2.0,2.1,8,7)
for x,y,w,h in((-14,62,16,7),(11,70,14,9),(-4,92,26,11),(20,58,9,5),(-22,80,12,13)): box('blackpaint',(x,y,h/2),(w,8,h),bev=0)
box('blackpaint',(-7,88,10),(1.6,1.6,20),bev=0); bulb((-4.2,40,5.2),True,.16); box('blackpaint',(-4.6,40,2.6),(.14,.14,5.4),bev=0); light('POINT',(-4.0,39.8,4.9),160,'FFB36B',None,.1)
bank(); {'1':t1,'2':t2,'3':t3}[WHICH](); plants()
light('POINT',(0,3,4.3),16,'FFB36B',None,.1) if False else None; light('AREA',(0,13,3),60,'7FA8FF',(0,0,2),3)
for x,y,w,h in((1.7,-5.5,2.2,.9),(-1.5,-9.5,1.6,.7),(.4,-13,1.8,.7)):
    o=mesh('puddle',[(w/2*(1+.18*sin(3*a+x))*cos(a),h/2*(1+.2*cos(5*a))*sin(a)*1.6,0) for a in [2*pi*i/40 for i in range(40)]],[tuple(range(40))],'water' if 'water' in mats else plain('water','0b0f14',.03)); o.location=(x,y,.008)
night(.0020,1.5,.24,1.0,(13,13,8),SAMP)
car=[light('SPOT',(s*.65+1.55,-22,.85),1500,'FFD79A',(s*1.9+.4,0,3.4),.1,50,.9) for s in(-1,1)]
def each(s):
    for l in car: l.data.energy=7200 if s=='car' else 6200
shoot('T'+WHICH,{'car':((1.55,-19,1.9),(0,0,4.7),60),'near':((-3.2,-9.5,1.7),(.3,0,5.2),68),'up':((.6,-7.0,1.7),(.2,0,6.8),56),'side':((-1.5,-9,1.7),(8.5,-1.5,3.2),58)},SHOTS,W,HH,each)
