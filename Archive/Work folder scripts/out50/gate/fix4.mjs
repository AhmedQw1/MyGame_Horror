import fs from 'fs'; const F={}; const g=f=>F[f]??=fs.readFileSync(f,'utf8'); const r=(f,a,b)=>{const t=g(f); if(!t.includes(a)){console.log('MISSING',f,a.slice(0,60));return} F[f]=t.replace(a,()=>b)};
r('kit_old.py',"(.42,.30,.24,1)","(.20,.155,.135,1)");
for(const f of ['tunnel.py','old_gates.py']) r(f,"rusty('letters',",f[0]=='t'?"rusty('letters','9a917c',.40); rusty('lettersx',":"rusty('letters','9a917c',.40); rusty('lettersx',");
r('tunnel.py',"night(.0042,1.5,.26,1.0","night(.0020,1.5,.24,1.0"); r('tunnel.py',"9500 if s=='car' else 5200","7200 if s=='car' else 4200"); r('old_gates.py',"4200 if s in('car','door') else 1500","2600 if s in('car','door') else 1100"); r('old_gates.py',"night(.0038,1.4","night(.0028,1.4");
r('old_gates.py',"def im_name(",`def g3():
    # the face was painted across both doors; most of it is gone
    w,h=1500,1260; X=np.linspace(-2.5,2.5,w)[None,:].repeat(h,0); Z=np.linspace(0,4.2,h)[:,None].repeat(w,1); n1=fbm(h,w,6,8,.6,51); n2=fbm(h,w,22,6,.6,52); S_=lambda d,q=.02:1/(1+np.exp(np.clip(d/q,-50,50))); AX=np.abs(X); C=np.ones((h,w,3))*np.array([.40,.37,.29]); al=np.zeros((h,w))
    def ink(m,c,k=1): 
        nonlocal al
        m=np.clip(m,0,1)*k; C[:]=C*(1-m[...,None])+np.array(c)*m[...,None]; al=np.maximum(al,m)
    al=np.maximum(al,S_(((X/1.95)**2+((Z-2.25)/1.85)**2-1),.05)*.9)
    ink(np.exp(-((AX-1.25)/.35)**2-((Z-1.75)/.4)**2),(.30,.13,.10),.5)
    lid=2.62-.34*np.sqrt(np.clip(1-((AX-.85)/.52)**2,0,1)); ink(S_(np.abs(Z-lid)-.035,.012)*(np.abs(AX-.85)<.52),(.04,.035,.035)); ink(S_(np.abs(Z-(3.10+.22*np.cos((AX-.75)*2.2)))-.04*np.clip(1.4-np.abs(AX-.85)/.6,0,1),.012)*(np.abs(AX-.85)<.68),(.05,.04,.04))
    for k in range(5): bx=.45+k*.2; ink(S_(np.abs(AX-bx-.25*(2.40-Z)*(k-2)*.5)-.014,.008)*(Z<2.62-.34*math.sqrt(max(0,1-((bx-.85)/.52)**2)))*(Z>2.62-.34*math.sqrt(max(0,1-((bx-.85)/.52)**2))-.17),(.04,.035,.035))
    yc=1.02+.42*(AX/1.3)**2; th=.13*np.clip(1-(AX/1.38)**2,0,1)**.6; ink(S_(np.abs(Z-yc)-th,.015)*(AX<1.38),(.24,.045,.04)); ink(S_(np.abs(Z-yc)-.018,.01)*(AX<1.42),(.04,.02,.02)); ink(S_(np.abs(X-.10*np.sin((Z-1.6)*2.2)-.06)-.014,.01)*(Z>1.62)*(Z<2.45),(.10,.08,.07),.7)
    keep=np.clip((.60-n1)*9,0,1)*np.clip((n2-.20)*6,0,1); run=np.clip((np.repeat(fbm(8,w,24,4,.5,55)[3:4],h,0)-.52)*5,0,1); C*=(.62+.6*n2)[...,None]*(1-.55*run)[...,None]; al=al*keep*.92
    im=bpy.data.images.new('doors',w,h,alpha=True); im.pixels.foreach_set(np.concatenate([np.clip(C,0,1),al[...,None]],2).astype(np.float32).ravel()); im.filepath_raw=H+'doors.png'; im.file_format='PNG'; im.save(); im=bpy.data.images.load(H+'doors.png'); m,nt,b=shader('doors'); mats['doors']=m; t=nt.nodes.new('ShaderNodeTexImage'); t.image=im; nt.links.new(t.outputs[0],b.inputs['Base Color']); nt.links.new(t.outputs[1],b.inputs['Alpha']); b.inputs['Roughness'].default_value=.9
    for s in(-1,1):
        x=s*3.14; box('stone',(x,-.1,.42),(1.38,1.38,.84),bev=.04); box('brick',(x,-.1,3.3),(1.1,1.1,5.6),bev=.015); [box('brick',(x,-.1,z),(1.2,1.2,.16),bev=.01) for z in(4.9,5.12,5.34)]; box('stone',(x,-.1,6.2),(1.45,1.45,.24),(0,s*.8,0),bev=.04)
        for k in range(3): box('iron',(s*2.62,-.1,.7+k*1.5),(.2,.16,.2)) 
        if s>0: box('stone',(x,-.1,6.45),(1.0,1.0,.3),(4,3,9),bev=.05)
        goose(x,3.35,-.66,.75,s<0,28)
    # an old rail across, the name stands on it
    box('iron',(0,-.1,5.55),(5.4,.34,.05)); box('iron',(0,-.1,5.85),(5.4,.34,.05)); box('iron',(0,-.1,5.7),(5.4,.05,.3)); [box('iron',(-2.4+k*.8,-.1,5.7),(.05,.3,.28)) for k in range(7)]
    big_letters('HOLLOW',-2.35,-.35,6.28,.80,-.1,hang=(),gone=(1,)); big_letters('& SONS',.35,2.35,6.28,.80,-.1,gone=()); [tube('iron',[(-2.4+k*.4,.05,5.85),(-2.4+k*.4,.05,6.6)],.014,smooth=False) for k in range(13)]; tube('iron',[(-2.45,.05,6.45),(2.45,.05,6.45)],.018,smooth=False)
    text('O','letters',(-3.95,-1.35,.32),.80,'rock',(62,14,20),.05)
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
def im_name(`);
r('old_gates.py',"{'1':g1,'2':g2}","{'1':g1,'2':g2,'3':g3}");
for(const f in F) fs.writeFileSync(f,F[f]);
