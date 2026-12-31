import sys; H="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/out50/gate/"
exec(open(H+'kit.py').read())
A=sys.argv[sys.argv.index('--')+1:]; WHICH=A[0]; OPEN=float(A[1]); SHOTS=A[2].split(','); W,HH=[int(v) for v in A[3].split('x')]; SAMP=int(A[4])
random.seed(4)
surf('brick','factory_brick',2.2,'8E2A32',.55,.03,.45); surf('old brick','worn_brick_wall',2.4,None,1,.03,.4); surf('stone','concrete_slab_wall',2.5,'8d8578',.6,.01,.55); surf('road','asphalt_02',3,'50525a',.6,0,.3); surf('slab','concrete_floor_worn_001',2.4,'77756e',.5,.01,.4); surf('gravel','gravel_floor',2,'6d6252',.6,.02,.3)
surf('wood','old_planks_02',1.6,None,1,.006,.35); surf('cream','wood_peeling_paint_weathered',1.8,'cdbb93',.6,.008,.4); surf('redwood','wood_peeling_paint_weathered',1.8,'9c2028',.85,.008,.35,1.1); surf('tealwood','wood_peeling_paint_weathered',1.8,'1F5560',.85,.008,.35,1.1)
rusty('iron','24282a',.42); rusty('black iron','15181a',.36); rusty('red iron','a3202b',.4); rusty('dark red','5c1219',.38); rusty('gold','c98a2c',.36); rusty('teal iron','2b6b74',.4); rusty('blue iron','3c5f86',.38); rusty('bone','d9c9a4',.36); rusty('steel','8a8c88',.4); rusty('white paint','c9c2b0',.4)
plain('bulb','FFC27A',.4,55); plain('dead bulb','3b372f',.3); plain('night','060a10',.12); plain('lit','FFB058',.5,4.5); plain('dim2','d9b478',.6,.35); plain('dim','8a5a26',.5,.9); plain('paper','c9b88e'); plain('blackpaint','0c0d0f',.7); plain('leaf','2a3a1e',.9); plain('leaf2','3b4a22',.9)
# ---------- what is there already ----------
def world():
    box('road',(0,-20,-.1),(6.9,60,.2),bev=0); box('gravel',(-14,-20,-.14),(22,60,.2),bev=0); box('gravel',(14,-20,-.14),(22,60,.2),bev=0); box('slab',(0,8,-.12),(60,16,.2),bev=0)
    for s in(-1,1):
        for i in range(15): 
            z=0 if i>1 else -.05; box('slab',(s*4.75,-3.1-i*1.5,.0+z),(2.3,1.46,.2),(random.uniform(-.5,.5),random.uniform(-.7,.7),0)); box('stone',(s*3.5,-3.1-i*1.5,.02+z),(.18,1.47,.24))
    for i in range(12): box('white paint',(0,-3-i*3,.004),(.11,1.5,.006),bev=0)
    # yard wall
    for s in(-1,1):
        box('brick',(s*18.4,.15,2.1),(30,.3,4.2),bev=0); box('stone',(s*18.4,.0,4.27),(30,.6,.14)); box('stone',(s*18.4,-.05,.22),(30,.5,.44))
        for x in(6.9,10.4,13.9,17.4,20.9,24.4): box('brick',(s*x,-.08,2.1),(.6,.34,4.2),bev=0); box('stone',(s*x,-.08,4.38),(.76,.6,.12))
    # factory
    y=14.9; box('brick',(3.5,y+4,5.35),(38,8,10.7),bev=0); box('stone',(3.5,y,10.75),(38.4,.7,.26)); box('stone',(3.5,y,7.0),(38.3,.3,.2))
    for i in range(11): box('brick',(-15+i*3.75,y-.1,5.3),(.5,.4,10.6),bev=0)
    for i in range(10):
        x=-15+(i+.5)*3.75
        for z,h in((5.45,2.2),)+(((8.8,2.3),) if i<2 or i>6 else ()):
            box('night',(x,y-.03,z),(2.5,.1,h),bev=0); 
            for k in range(6): box('iron',(x-1.25+k*.5,y-.1,z),(.05,.06,h),bev=0)
            for k in range(5): box('iron',(x,y-.1,z-h/2+k*h/4),(2.5,.06,.05),bev=0)
            box('stone',(x,y-.1,z-h/2-.08),(2.8,.3,.14))
    box('blackpaint',(.95,y-.3,8.85),(15.5,.12,2.8)); face(picture(SG+'Front_Name_color.png'),(.95,y-.38,8.85),15.2,2.5)
    box('white paint',(0,y-.1,1.7),(3.5,.1,3.4)); box('iron',(0,y-.12,3.5),(3.9,.2,.2))
    for i in range(6):
        x=-15+i*6.25; mesh('saw',[(x,y,10.7),(x+6.25,y,10.7),(x,y,13),(x,y+9,10.7),(x+6.25,y+9,10.7),(x,y+9,13)],[(0,1,2),(1,4,5,2),(0,2,5,3)],'brick')
    box('old brick',(17.7,-22,4),(12,40,8),bev=0); box('stone',(17.7,-22,8.1),(12.4,40.2,.2)); [box('night',(11.68,-6-i*4,4.4),(.1,2.4,3),bev=0) for i in range(8)]; box('old brick',(-22,-24,3.6),(12,34,7.2),bev=0); lathe('old brick',(29.5,24,0),[(0,1.7),(24,1.2),(24.2,1.45),(25,1.45)],(0,0,0),20)
    for s in(-1,1):
        for q in(-1,1): tube('iron',[(1+s*2.9,19.6+q*2.7,10),(1+s*1.9,19.6+q*1.9,14)],.1,smooth=False)
        light('SPOT',(1+s*5.2,11.4,11),2600,'FFB36B',(1,18,20),.2,80)
    lathe('iron',(1,19.6,13.9),[(0,0),(0,3),(.3,3),(.3,2.2),(.6,2.2),(.6,0)]); m=load('Merry_mid',(1,19.6,17.2),24,5.6); return m
def trees():
    for (x,y,k,s) in((-24,16,0,1.1),(-19,22,1,1.2),(-28,9,2,1),(-31,20,0,1.2),(-22,28,2,1.3),(26,30,1,1.1),(20,34,0,1.3),(33,26,2,1.2),(-36,12,1,1.1)):
        try: load(f'Fir{k}_1',(x,y,-.4),random.uniform(0,360),s)
        except Exception as e: print('tree',e)
def posters():
    for n,x,z,w,r in(('Poster_Family',-11.2,1.85,.8,2),('Poster_Sunday',8.6,1.75,.85,-2),('Note_Schedule',9.5,1.9,.5,4)):
        i=img(SG+n+'_color.png'); h=w*i.size[1]/i.size[0]; face(picture(SG+n+'_color.png'),(x,-.02,z),w,h,(0,r,0))
def weeds():
    for i in range(130):
        s=random.choice((-1,1)); x=s*random.uniform(3.9,14); y=random.uniform(-1.0,-.35) if random.random()<.75 else random.uniform(-7,-1); n=random.randint(5,10); v=[];f=[]
        for k in range(n):
            a=random.uniform(0,2*pi);h=random.uniform(.12,.5);l=random.uniform(.05,.25);w=.012;b=len(v);v+=[(-w*sin(a),w*cos(a),0),(w*sin(a),-w*cos(a),0),(l*cos(a),l*sin(a),h)];f.append((b,b+1,b+2))
        o=mesh('weed',v,f,random.choice(('leaf','leaf2')));o.location=(x,y,0)
def ivy(x0,x1,z1,y=-.03,n=420):
    v=[];f=[]
    for i in range(n):
        x=random.uniform(x0,x1);z=random.uniform(0,1)**1.4*z1*(.6+.4*sin(x*3.1)); a=random.uniform(0,pi); s=random.uniform(.04,.09); q=random.uniform(.01,.07); b=len(v); v+=[(x-s*cos(a),y-q,z-s*sin(a)),(x+s*sin(a),y-q-.03,z-s*cos(a)),(x+s*cos(a),y-q,z+s*sin(a)),(x-s*sin(a),y-q+.02,z+s*cos(a))]; f.append((b,b+1,b+2,b+3))
    mesh('ivy',v,f,'leaf')
# ---------- the same rooms, dressed by every design ----------
def hut(x=4.95,y=-1.25,body='brick',trim='gold',roof=True,w=2.3,d=2.0):
    """guard hut: window to the street, chair, key board, visitor book"""
    h=2.75; z0=.12
    box('stone',(x,y,z0/2),(w+.3,d+.3,z0)); fy=y-d/2; t=.16
    box(body,(x,y+d/2-t/2,h/2),(w,t,h),bev=0); box(body,(x+w/2-t/2,y,h/2),(t,d,h),bev=0)
    for (a,b) in((0,1.0),(2.15,h)): box(body,(x,fy+t/2,(a+b)/2),(w,t,b-a),bev=0); box(body,(x-w/2+t/2,y,(a+b)/2),(t,d,b-a),bev=0)
    for q in(x-w/2+t/2,x+w/2-t/2): box(body,(q,fy+t/2,1.6),(t+.1,t,1.2),bev=0)
    box(body,(x-w/2+t/2,y+d/2-.3,1.6),(t,.5,1.2),bev=0)
    for q in(-.62,0,.62): box('cream',(x+q,fy+.05,1.58),(.05,.06,1.16))
    for q in(1.02,2.13): box('cream',(x,fy+.03,q),(w-.1,.1,.07))
    box('cream',(x-w/2+.05,y,1.02),(.1,d-.2,.07)); box('stone',(x,fy-.08,.98),(w+.05,.3,.07))
    # inside
    box('wood',(x,fy+.42,.92),(w-.4,.45,.05)); box('paper',(x-.3,fy+.38,.97),(.44,.3,.04),(0,0,8)); box('blackpaint',(x-.3,fy+.38,.95),(.48,.34,.03),(0,0,8))
    box('wood',(x+.35,y+d/2-.2,1.72),(.95,.04,.62)); 
    for i in range(6):
        for k in range(3): 
            if random.random()<.72: tube('gold',[(x-.02+i*.15,y+d/2-.25,1.94-k*.2),(x-.02+i*.15,y+d/2-.25,1.84-k*.2)],.012,smooth=False)
    box('wood',(x-.25,y+.15,.55),(.46,.44,.05)); box('wood',(x-.25,y+.36,.95),(.46,.05,.75)); 
    light('POINT',(x,y+.1,2.35),38,'FFB36B',None,.06); bulb((x,y+.1,2.42),True,.1)
    return x,fy,h
def pole(x=3.72,y=-2.62):
    box('iron',(x,y,.5),(.32,.34,1.0)); 
    for i in range(14): tube('red iron' if i%2 else 'white paint',[(x-.05-i*.045,y-.2,.95+i*.33),(x-.05-(i+1)*.045,y-.2,.95+(i+1)*.33)],.042,smooth=False)
def ticket(x,z=1.62,w=1.15,h=.95,y=-.02,frame='gold',sign='TICKETS',poster=True):
    """the window for the Sunday show, in the wall"""
    box('night',(x,y,z),(w,.12,h),bev=0); box('dim',(x,y-.03,z+.1),(w-.1,.08,h-.3),bev=0)
    for k in range(7): tube('gold',[(x-w/2+.08+k*(w-.16)/6,y-.12,z-h/2+.22),(x-w/2+.08+k*(w-.16)/6,y-.12,z+h/2)],.011,smooth=False)
    for s in(-1,1): box(frame,(x+s*(w/2+.06),y-.08,z),(.13,.2,h+.1))
    box(frame,(x,y-.08,z+h/2+.06),(w+.3,.22,.14)); box('stone',(x,y-.2,z-h/2-.05),(w+.36,.42,.09)); lathe('night',(x,y-.18,z-h/2),[(0,.16),(.015,.18),(.012,0)])
    box('dark red',(x,y-.1,z+h/2+.37),(w+.34,.09,.44)); text(sign,'gold',(x,y-.16,z+h/2+.38),.3,'rock',ext=.015,w=w+.02)
    if poster: face(picture(SG+'Poster_Sunday_color.png'),(x+w/2+.62,y-.17,z-.02),.72,1.02,(0,2,0))
def welcome(x,z,y=-.12,w=1.9,tilt=-4):
    box('tealwood',(x,y,z),(w,.07,.72),(0,tilt,0)); g=group((x,y-.04,z)); g.rotation_euler=(0,math.radians(tilt),0); text('WELCOME','bone',(0,-.01,.1),.4,'rock',ext=.006,par=g,w=w*.82); text('PLEASE SMILE AT THE GUARD','bone',(0,-.01,-.2),.13,'sans',ext=.004,par=g,w=w*.82)
def smile(par,r,kind='Merry',c=(0,0,0),eye=True):
    """the smiling face of the house, a painted iron relief"""
    x,y,z=c
    for s in(-1,1): ball('gold',(x+s*r*.72,y+.06,z+r*.78),(r*.72,r*.3,r*.72),par); ball('dark red',(x+s*r*.72,y-.04,z+r*.78),(r*.4,r*.24,r*.4),par)
    ball('gold',(x,y,z),(r*2.1,r*.8,r*2),par)
    for s in(-1,1): ball('bone',(x+s*r*.37,y-r*.34,z+r*.32),(r*.46,r*.2,r*.54),par); ball('blackpaint',(x+s*r*.34,y-r*.44,z+r*.28),(r*.17,r*.1,r*.2),par); tube('dark red',[(x+s*r*.14,y-r*.38,z+r*.62),(x+s*r*.4,y-r*.36,z+r*.78),(x+s*r*.66,y-r*.24,z+r*.66)],r*.05,par)
    ball('red iron',(x,y-r*.48,z+.02*r),(r*.36,)*3,par)
    top=[(math.radians(200+140*i/16)) for i in range(17)]; up=[(r*.74*cos(a),-r*.05+r*.30*sin(a)*1.0) for a in top]; lo=[(r*.78*cos(a),-r*.05+r*.80*sin(a)) for a in reversed(top)]
    plate('blackpaint',[up+lo],(x,y-r*.36,z-.12*r),.05,(97,0,0),par,0); 
    for i in range(1,16): 
        a=top[i]; box('bone',(x+r*.74*cos(a),y-r*.41,z-.17*r+r*.36*sin(a)),(r*.085,.05,r*.15),par=par,bev=.004)
def arch_pts(w,z0,rise,n=32,a0=0,a1=180): return [(w*cos(math.radians(a0+(a1-a0)*i/n)),z0+rise*sin(math.radians(a0+(a1-a0)*i/n))) for i in range(n+1)]
def band(mat,wo,ro,wi,ri,z0,c,thick,par=None): plate(mat,[arch_pts(wo,z0,ro)+arch_pts(wi,z0,ri)[::-1]],c,thick,(90,0,0),par,.01)
def leaves(draw):
    """two leaves on hinges at x=+-2.5, they open into the yard"""
    for s in(-1,1): g=group((s*2.5,.2,0),-s*OPEN); draw(s,g,lambda x:-s*x)   # X(0)=hinge, X(2.48)=middle
# ---------- A: the stage ----------
def gate_a():
    for s in(-1,1):
        x=s*3.12; box('stone',(x,-.1,.35),(1.35,1.35,.7)); box('stone',(x,-.1,.78),(1.22,1.22,.16)); box('brick',(x,-.1,2.95),(1.0,1.0,4.3),bev=0); 
        for q in(-.36,-.12,.12,.36): tube('dark red',[(x+q,-.62,.9),(x+q,-.62,4.7)],.075,smooth=False)
        box('gold',(x,-.6,4.78),(1.05,.2,.14)); box('gold',(x,-.6,.92),(1.05,.2,.12)); box('stone',(x,-.1,5.1),(1.3,1.3,.2)); box('stone',(x,-.1,5.26),(1.46,1.46,.14)); 
        for q in(-1,1): tube('gold',[(x+q*.5,-.7,4.86),(x+q*.62,-.74,5.0),(x+q*.5,-.76,5.08),(x+q*.4,-.75,4.99)],.04)
        lathe('gold',(x,-.1,5.33),[(0,.3),(.1,.34),(.2,.14),(.42,.12),(.5,.24)]); on=s<0; ball('lit' if on else 'dead bulb',(x,-.1,6.08),(.56,.56,.56)); 
        if on: light('POINT',(x,-.75,6.1),45,'FFB36B',None,.25)
    # proscenium: three steps of the frame, bulbs between them
    band('dark red',3.55,2.35,2.62,1.45,5.2,(0,-.1,0),.7); band('gold',3.62,2.42,3.42,2.24,5.2,(0,-.3,0),.6); band('gold',2.76,1.6,2.58,1.42,5.2,(0,-.3,0),.6)
    arc_text('HOLLOW   & SONS','bone',(0,-.5,5.2),3.09,.6,128,'wide',.03,ry=1.93)
    for i in range(29):
        a=math.radians(4+172*i/28); on=random.random()<.62; p=(3.52*cos(a),-.66,5.2+2.33*sin(a)); lathe('black iron',(p[0],p[1]+.06,p[2]),[(0,.06),(.05,.045)],(90,0,0),10); bulb(p,on,.12)
    for a in(30,75,115,155): light('POINT',(3.4*cos(math.radians(a)),-1.1,5.2+2.3*sin(math.radians(a))),13,'FFB36B',None,.1)
    # the face looks over the top, two scrolls and curtains of iron beside it
    g=group((0,-.45,7.72)); smile(g,.74); light('SPOT',(0,-2.6,6.0),170,'FFB36B',(0,-.4,7.8),.08,50)
    for s in(-1,1): tube('gold',[(s*.85,-.35,7.55),(s*1.5,-.35,7.7),(s*2.1,-.35,7.25),(s*2.35,-.35,7.0),(s*2.05,-.35,6.95)],.07); 
    # valance: painted sheet iron, hanging like the cloth of a theater
    v=[];f=[];n=96
    for i in range(n+1):
        x=-2.6+5.2*i/n; u=abs((x+2.6)%1.3-.65)/.65; drop=.42+.42*(1-u*u); y=-.12+.055*sin(x*24)
        zt=5.2+1.42*math.sqrt(max(0,1-(x/2.6)**2)); v+=[(x,y,zt),(x,y*1.3-.03,5.35-drop)]
        if i<n: f.append((2*i,2*i+2,2*i+3,2*i+1))
    o=mesh('valance',v,f,'red iron',True); s_=o.modifiers.new('s','SOLIDIFY'); s_.thickness=.02
    for k in range(5): tube('gold',[(-2.6+1.3*(k-.0)+1.3*i/12 if k<4 else 2.6,-.2,5.33-(.42+.42*(1-(abs(i/6-1))**2))) for i in range(13)],.03) if k<4 else None
    for k in range(5): lathe('gold',(-2.6+1.3*k*.998,-.2,4.93),[(0,.02),(-.05,.07),(-.1,.03),(-.14,.07),(-.36,.09),(-.37,0)])
    # leaves: two iron curtains with a laughing and a crying mask
    def leaf(s,g,X):
        v=[];f=[];n=70;rows=16
        for j in range(rows+1):
            t=j/rows; z=.14+4.05*t; pull=1-.44*math.exp(-((t-.36)/.17)**2)
            for i in range(n+1): u=i/n; v.append((X(.04+2.42*u*pull),.06*sin(u*46)*(.5+.5*pull)-.02,z))
        for j in range(rows):
            for i in range(n): a=j*(n+1)+i; f.append((a,a+1,a+n+2,a+n+1))
        o=mesh('curtain',v,f,'red iron',True,g); q=o.modifiers.new('s','SOLIDIFY'); q.thickness=.015
        for a in(.03,2.46): tube('iron',[(X(a),0,.08),(X(a),0,4.25)],.045,g,False)
        for z in(.12,4.2): box('iron',(X(1.24),0,z),(2.46,.07,.09),par=g)
        for a in(1.62,1.84,2.06,2.28): tube('iron',[(X(a),.02,.12),(X(a),.02,4.2)],.02,g,False)
        tube('gold',[(X(.02),-.12,1.72),(X(.7),-.2,1.5),(X(1.42),-.12,1.66)],.05,g); lathe('gold',(X(.12),-.14,1.66),[(0,.03),(-.08,.09),(-.13,.04),(-.45,.1),(-.46,0)],par=g)
        mask(g,(X(1.36),-.2,2.95),.62,s<0)
    leaves(leaf); hut(roof=True); x=4.95
    v=box('dark red',(x,-1.25,2.95),(2.7,2.4,.4)); 
    for i in range(10): box('redwood' if i%2 else 'cream',(x-1.21+i*.27,-2.75,2.62),(.27,.95,.05),(28,0,0)); 
    text('STAGE DOOR','gold',(x,-2.48,3.0),.27,'wide',ext=.02,w=2.1); 
    for i in range(7): bulb((x-1.2+i*.4,-2.5,3.22),i in(0,2,3,6),.07)
    ticket(-5.35); 
    for i in range(8): box('redwood' if i%2 else 'cream',(-5.35-.84+i*.24,-.5,3.05),(.24,.95,.04),(32,0,0))
    welcome(-8.65,2.75); goose(-8.65,3.5,power=70); goose(8.3,3.3,power=50)
def mask(g,c,r,laugh,mat=None):
    x,y,z=c; m=mat or('gold' if laugh else 'blue iron')
    out=[]
    for i in range(40): 
        a=2*pi*i/40; w=r*(1-.22*max(0,-sin(a))**1.5); out.append((w*cos(a),r*1.18*sin(a)))
    k=1 if laugh else -1
    def eye(s): 
        cx=s*r*.4; return [(cx+r*.24*cos(a),r*.3+(r*.13 if sin(a)>0 else r*.03)*sin(a)*k-(0 if laugh else s*r*.12*cos(a))) for a in [2*pi*i/18 for i in range(18)]]
    mo=[(r*.62*cos(math.radians(a)),-r*.28*k+(r*.62)*sin(math.radians(a))*1.0*k - (0 if laugh else r*.52)) for a in range(200,341,10)]; mi=[(r*.5*cos(math.radians(a)),-r*.26*k+(r*.2)*sin(math.radians(a))*k-(0 if laugh else r*.52)) for a in range(340,199,-10)]
    o=plate(m,[out,eye(-1),eye(1),mo+mi if laugh else [(r*.42*cos(q),-r*.78+r*.34*sin(q)) for q in [pi*i/14 for i in range(15)]]+[(r*.3*cos(q),-r*.78+r*.12*sin(q)) for q in [pi*(14-i)/14 for i in range(15)]]],(x,y,z),.05,(90,0,0),g,.012); plate('black iron',[[(px*.96,py*.96) for px,py in out]],(x,y+.06,z),.02,(90,0,0),g,0)
    ball(m,(x,y-.05,z-.0*r),(r*.24,r*.3,r*.42),g)
    for s in(-1,1): tube(m,[(x+s*r*.16,y-.05,z+r*(.5 if laugh else .66)),(x+s*r*.42,y-.05,z+r*(.66 if laugh else .58)),(x+s*r*.7,y-.04,z+r*(.52 if laugh else .4))],r*.05,g)
    if not laugh: ball('bone',(x+r*.42,y-.05,z-.1*r),(r*.1,r*.08,r*.24),g)
# ---------- B: needle and thread ----------
def button(par,c,r,mat,holes=4,ring=None):
    x,y,z=c; h=[[ (px*r+q*cos(a)*1.0,py*r+q*sin(a)) for a in [2*pi*i/14 for i in range(14)]] for px,py in ((-.2,.2),(.2,.2),(-.2,-.2),(.2,-.2))[:holes] for q in [r*.1]]
    plate(mat,[oval(0,0,2*r,2*r,40)]+h,(x,y,z),.06,(90,0,0),par,.012); tube(ring or mat,[(x+r*.93*cos(a),y-.03,z+r*.93*sin(a)) for a in [2*pi*i/28 for i in range(28)]],r*.075,par,True,True)
def spool(c,r,h,thread='red iron',par=None):
    x,y,z=c; lathe('wood',c,[(0,0),(0,r),(h*.08,r),(h*.16,r*.62),(h*.84,r*.62),(h*.92,r),(h,r),(h,0)],par=par)
    n=int(h*.66/.055); lathe(thread,(x,y,z+h*.17),[p for i in range(n) for p in((i*.055,r*.8+.0),(i*.055+.0275,r*.8+.035))],seg=26,par=par)
def needle(a,b,r,eye,par=None):
    a,b=Ve(a),Ve(b); d=(b-a); L=d.length; g=group(a); g.rotation_euler=d.to_track_quat('Z','Y').to_euler(); 
    e=eye; lathe('steel',(0,0,0),[(0,0),(L*.25,r*.75),(L*.72,r),(L-e*2.2,r)],par=g,seg=16); 
    pts=lambda k:[(k*0,0,L-e*2.3)]+[(k*r*2.2*sin(pi*t/8)**.8,0,L-e*2.2+e*2.2*t/8) for t in range(1,8)]+[(0,0,L)]
    for k in(-1,1): tube('steel',pts(k),r*.8,g)
def gate_b():
    for s in(-1,1):
        x=s*3.12; box('stone',(x,-.1,.3),(1.2,1.2,.6)); box('brick',(x,-.1,2.6),(.96,.96,4.2),bev=0)
        for z in(1.6,3.1): box('stone',(x,-.1,z),(1.02,1.02,.12))
        box('stone',(x,-.1,4.8),(1.24,1.24,.2)); spool((x,-.1,4.9),.62,1.35)
        # tape measure down the pillar
        box('gold',(x,-.6,2.75),(.3,.03,3.6),bev=0); 
        for i in range(13): box('blackpaint',(x-.08,-.62,1.1+i*.27),(.13 if i%2==0 else .08,.01,.016),bev=0)
        for i in range(6): text(str(i+1 if s<0 else 6-i),'blackpaint',(x+.07,-.62,1.24+i*.54),.17,'sans',ext=.002)
        button(None,(x,-.66,4.35),.27,'bone')
        goose(x,3.75,-.62,.62,True,70 if s<0 else 45)
    # two needles cross over the road, one thread runs through both
    needle((3.3,-.1,5.3),(-2.35,-.1,9.7),.15,.75); needle((-3.3,-.3,5.3),(2.35,-.3,9.7),.15,.75)
    th=[(-3.12,-.75,5.6),(-3.85,-.6,7.3),(-3.0,-.4,8.9),(-2.0,-.1,9.42),(-1.0,-.05,9.0),(0,-.15,8.85),(1.0,-.3,9.0),(2.0,-.3,9.42),(3.0,-.5,8.9),(3.85,-.6,7.3),(3.12,-.75,5.6)]; tube('red iron',th,.05)
    # the label, sewn on: an oval sign with the name, bulbs around it
    plate('dark red',[oval(0,0,5.3,1.75,56)],(0,-.42,5.92),.12,(90,0,0),None,.02); tube('gold',[(p[0],-.5,5.92+p[1]) for p in oval(0,0,5.3,1.75,48)],.055,None,True,True)
    for i in range(56): 
        a=2*pi*i/56; 
        if i%2==0: p=[(2.45*cos(a+d),-.51,5.92+.7*sin(a+d)) for d in(-.03,.03)]; tube('bone',p,.018,None,False)
    text('HOLLOW & SONS','bone',(0,-.52,6.05),.66,'wide',ext=.035,w=4.1); text('COSTUME WORKS','gold',(0,-.52,5.52),.3,'sans',ext=.02,w=2.3,sp=1.2)
    for i in range(30): 
        a=2*pi*i/30; bulb((2.76*cos(a),-.52,5.92+.98*sin(a)),random.random()<.6,.11)
    for x in(-2.2,-.8,.8,2.2): light('POINT',(x,-1.15,6.75 if abs(x)<1 else 6.3),14,'FFB36B',None,.1)
    # his face is a button: two holes for eyes and a sewn smile
    r=.86; c=(0,-.42,7.72); plate('gold',[oval(0,0,2*r,2*r,44),oval(-.3,.2,.3,.36),oval(.3,.2,.3,.36)],c,.14,(90,0,0),None,.03); tube('gold',[(r*.94*cos(a),-.5,7.72+r*.94*sin(a)) for a in [2*pi*i/36 for i in range(36)]],.075,None,True,True); plate('blackpaint',[oval(0,0,1.5,1.5)],(0,-.3,7.72),.02,(90,0,0))
    q=[(.6*cos(math.radians(a)),-.52,7.74+.55*sin(math.radians(a))) for a in range(200,341,10)]; tube('dark red',q,.03)
    for i,p in enumerate(q): 
        if i%2==0: a=math.radians(200+i*10); tube('dark red',[(p[0]-.09*cos(a),-.535,p[2]-.09*sin(a)),(p[0]+.09*cos(a),-.535,p[2]+.09*sin(a))],.022,None,False)
    light('SPOT',(0,-3,6.6),190,'FFB36B',(0,-.4,7.75),.08,46)
    # leaves: pins with ball heads, buttons, and one pair of scissors that closes in the middle
    def leaf(s,g,X):
        for a in(.03,2.46): tube('iron',[(X(a),0,.08),(X(a),0,3.7 if a<1 else 3.05)],.045,g,False)
        top=lambda a:3.75-.75*(a/2.46)**1.6
        for i in range(1,14):
            a=.03+2.43*i/14; z=top(a)+(.32 if i%2 else .12); tube('steel' if i%2 else 'iron',[(X(a),0,.12),(X(a),0,z)],.017,g,False); ball(('red iron','bone','teal iron','gold')[i%4],(X(a),0,z+.05),(.13,.13,.13),g)
        for z in(.14,1.05): box('iron',(X(1.24),0,z),(2.46,.06,.09),par=g)
        tube('iron',[(X(2.46*i/10),0,top(2.46*i/10)-.12) for i in range(11)],.04,g)
        box('gold',(X(1.24),-.04,.6),(2.4,.03,.34),par=g,bev=0)
        for i in range(25): box('blackpaint',(X(.1+i*.095),-.06,.7 if i%5 else .66),(.012,.01,.1 if i%5 else .2),par=g,bev=0)
        for a,z,r_,m in((.62,1.75,.3,'bone'),(.55,2.75,.24,'red iron'),(1.2,2.3,.2,'teal iron'),(1.15,1.5,.17,'gold')): button(g,(X(a),-.05,z),r_,m)
        # half of the scissors
        plate('steel',[[(X(2.44),3.35),(X(2.3),2.1),(X(2.2),1.78),(X(2.44),1.7)] if s<0 else [(X(2.44),1.7),(X(2.2),1.78),(X(2.3),2.1),(X(2.44),3.35)]],(0,-.09,0),.035,(90,0,0),g,.006); tube('red iron',[(X(1.98)+.27*cos(a),-.09,1.32+.36*sin(a)) for a in [2*pi*i/20 for i in range(20)]],.055,g,True,True); tube('red iron',[(X(2.3),-.09,1.86),(X(2.2),-.09,1.68),(X(2.1),-.09,1.6)],.055,g)
    leaves(leaf); x,fy,h=hut(body='brick'); y=-1.25
    lathe('steel',(x,y,2.75),[(0,1.62),(.12,1.66),(.2,1.55),(1.2,1.25),(1.62,.95),(1.86,.5),(1.92,0)],seg=36)   # a thimble for a roof
    for k in range(5):
        for i in range(26): a=2*pi*(i+.5*(k%2))/26; rr=1.52-.066*k*1.0; ball('blackpaint',(x+(rr-.0)*cos(a),y+(rr-.0)*sin(a),3.12+k*.2),(.09,.09,.09))
    text('GUARD','bone',(x,fy-.07,2.42),.26,'rock',ext=.015,w=1.2); ticket(-5.35,frame='teal iron',sign='SUNDAY SHOW'); button(None,(-6.35,-.12,3.1),.24,'red iron'); button(None,(-4.35,-.12,3.1),.24,'gold'); welcome(-8.65,2.7); goose(-8.65,3.45,power=70); goose(8.3,3.3,power=50)
# ---------- C: two faces ----------
def gate_c():
    for s in(-1,1):
        x=s*3.55; box('stone',(x,-.25,.35),(2.2,1.9,.7)); box('brick',(x,-.25,3.6),(1.95,1.65,6.6),bev=0)
        for q in(-.86,.86): box('stone',(x+q,-1.0,3.4),(.3,.28,5.6))
        box('stone',(x,-.25,6.3),(2.25,1.95,.2)); box('stone',(x,-.25,7.05),(2.2,1.9,.22)); lathe('teal iron',(x,-.25,7.15),[(0,1.12),(.2,1.0),(1.1,.42),(1.35,.14),(1.9,.03),(1.95,0)],seg=4,smooth=False,rot=(0,0,45)); ball('gold',(x,-.25,9.1),(.24,.24,.24))
        box('dim' if s>0 else 'night',(x,-1.08,5.2),(.62,.04,1.0),bev=0); box('stone',(x,-1.12,4.65),(.9,.2,.12)); box('cream',(x,-1.11,5.2),(.05,.05,1.0)); box('cream',(x,-1.11,5.2),(.62,.05,.05))
    # the bridge room over the road, with the board of the theater on it
    box('brick',(0,-.2,5.65),(5.2,1.3,1.9),bev=0); box('stone',(0,-.2,6.66),(5.4,1.5,.18)); mesh('roof',[(-2.7,-1.1,6.75),(2.7,-1.1,6.75),(2.7,.7,6.75),(-2.7,.7,6.75),(-2.7,-.2,7.6),(2.7,-.2,7.6)],[(0,1,5,4),(2,3,4,5),(0,4,3),(1,2,5)],'teal iron')
    plate('stone',[[(-2.62,4.75)]+[(p[0],p[1]) for p in arch_pts(2.55,4.1,.55,20)[::-1]]+[(2.62,4.75)]],(0,-.85,0),.25,(90,0,0),None,.01)
    box('gold',(0,-1.05,5.72),(5.05,.36,1.52)); box('blackpaint',(0,-1.22,5.72),(4.8,.06,1.28)); text('HOLLOW & SONS','bone',(0,-1.27,5.96),.62,'wide',ext=.05,w=4.3); 
    box('dim2',(0,-1.27,5.4),(4.4,.04,.44),bev=0); text('SUNDAY  3 O CLOCK   THE SH W','blackpaint',(0,-1.3,5.4),.3,'sans',ext=.008,w=4.1)
    for i in range(23):
        for z in(4.92,6.52): bulb((-2.5+i*5/22,-1.26,z),random.random()<.58,.1)
    for i in range(1,6):
        for q in(-1,1): bulb((q*2.52,-1.26,4.92+i*.27),random.random()<.6,.1)
    for x in(-1.9,-.6,.6,1.9): light('POINT',(x,-1.9,5.0),20,'FFB36B',None,.12)
    g=group((0,-.95,7.45)); smile(g,.6); light('SPOT',(0,-3.2,6.8),130,'FFB36B',(0,-.9,7.5),.08,40)
    # one face on two leaves: the left half laughs, the right half cries. It splits when the gate opens
    def leaf(s,g,X):
        laugh=s<0; m='gold' if laugh else 'blue iron'; R=1.72; cz=2.3
        for a in(.03,2.46): tube('black iron',[(X(a),0,.08),(X(a),0,4.15)],.05,g,False)
        for z in(.12,4.12): box('black iron',(X(1.24),0,z),(2.46,.08,.1),par=g)
        box('dark red',(X(1.24),.04,2.12),(2.4,.03,3.95),par=g,bev=0)
        for i in range(1,8): tube('black iron',[(X(.03+2.43*i/8),0,.12),(X(.03+2.43*i/8),0,4.1)],.018,g,False)
        for z in(.4,3.85): 
            for i in range(9): ball('black iron',(X(.18+i*.27),-.03,z),(.07,.05,.07),g)
        sx=lambda x:X(2.47-x)
        out=[(sx(0),cz+R*1.02)]+[(sx(R*1.12*sin(a)*(1-.16*max(0,-cos(a)))),cz+R*1.02*cos(a)) for a in [pi*i/26 for i in range(1,26)]]+[(sx(0),cz-R*1.02)]
        ex,ez=.72,cz+.5; ee=[(sx(ex+.4*cos(a)),ez+((.27 if sin(a)>0 else .02) if laugh else (.06 if sin(a)>0 else .24))*sin(a)-(0 if laugh else .1*cos(a))) for a in [2*pi*i/24 for i in range(24)]]
        if laugh: mo=[(sx(1.18*sin(a)),cz-.42-.72*cos(a)) for a in [pi/2*i/12 for i in range(13)]]+[(sx(1.0*sin(a)),cz-.45-.18*cos(a)) for a in [pi/2*(12-i)/12 for i in range(13)]]
        else: mo=[(sx(1.0*sin(a)),cz-1.3+.62*cos(a)) for a in [pi/2*i/12 for i in range(13)]]+[(sx(.8*sin(a)),cz-1.28+.2*cos(a)) for a in [pi/2*(12-i)/12 for i in range(13)]]
        mo=[(p[0]+(sx(.03)-sx(0) if abs(p[0]-sx(0))<.001 else 0),p[1]) for p in mo]
        plate(m,[out,ee,mo],(0,-.12,0),.06,(90,0,0),g,.014); plate('blackpaint',[[(p[0],(p[1]-cz)*.97+cz) for p in out]],(0,-.05,0),.02,(90,0,0),g,0)
        tube('gold' if laugh else 'steel',[(p[0],-.17,p[1]) for p in out],.05,g)
        ball('bone',(sx(ex-.05),-.1,ez-(0 if laugh else .06)),(.24,.1,.24),g); ball('blackpaint',(sx(ex-.08),-.16,ez-(0 if laugh else .06)),(.11,.05,.12),g)
        b=[(sx(.3),-.18,cz+(.92 if laugh else 1.12)),(sx(.75),-.18,cz+(1.14 if laugh else 1.0)),(sx(1.2),-.17,cz+(.95 if laugh else .72))]; tube('dark red' if laugh else 'black iron',b,.055,g)
        v=[];f=[]; k=14
        for i in range(k+1): 
            for j in range(9): a=pi*i/k; t=pi/2*j/8; v.append((sx(.26*sin(a)*cos(t)*1.0),-.12-.34*sin(a)*sin(t),cz+.05+.36*cos(a)))
        for i in range(k):
            for j in range(8): a=i*9+j; f.append((a,a+1,a+10,a+9))
        mesh('nose',v,f,'red iron',True,g)
        if laugh: 
            for i in range(6): a=pi/2*(i+.5)/6.6; box('bone',(sx(1.02*sin(a)),-.14,cz-.55-.2*cos(a)),(.15,.05,.2),par=g)
            lathe('red iron',(sx(1.3),-.15,cz-.35),[(0,.22),(.03,.2),(.05,0)],(90,0,0),22,g)
        else:
            for dz,r in((-.42,.1),(-.85,.13),(-1.2,.08)): ball('bone',(sx(ex+.18),-.17,ez+dz),(r*1.3,.07,r*2),g)
        tube('gold',[(sx(.12),-.2,1.6),(sx(.12),-.32,1.7),(sx(.12),-.32,2.0),(sx(.12),-.2,2.1)],.025,g) if False else None
    leaves(leaf)
    for s in(-1,1): light('SPOT',(s*3.0,-4.0,.35),260,'FFB36B',(s*.9,0,2.6),.1,62); lathe('black iron',(s*3.0,-4.0,.1),[(0,.16),(.2,.18),(.24,.12)])
    # ticket window in the left tower, guard room behind the right one
    x=-3.55; ticket(-3.55,1.75,.98,.95,-1.06,poster=False); face(picture(SG+'Poster_Sunday_color.png'),(-5.5,-.02,1.75),.78,1.1,(0,-3,0)); 
    for i in range(6): box('redwood' if i%2 else 'cream',(-3.55-.6+i*.24,-1.5,3.12),(.24,.85,.04),(30,0,0))
    x=3.55; box('night',(x,-1.08,1.75),(1.0,.04,1.15),bev=0); box('dim',(x,-1.09,1.85),(.94,.03,.9),bev=0); box('wood',(x+.2,-1.11,1.95),(.5,.02,.36),bev=0); box('cream',(x,-1.12,1.75),(.05,.06,1.15)); 
    for s in(-1,1): box('cream',(x+s*.54,-1.1,1.75),(.1,.1,1.25))
    box('stone',(x,-1.2,1.13),(1.3,.4,.09)); box('dark red',(x,-1.14,2.62),(1.3,.1,.36)); text('GUARD','gold',(x,-1.2,2.62),.28,'rock',ext=.015,w=.95); goose(x,3.05,-1.08,.6,True,45); goose(-3.55,3.65,-1.08,.7,True,40)
    welcome(-8.65,2.7); goose(-8.65,3.45,power=60); goose(8.3,3.3,power=40); box('iron',(5.35,-1.5,.5),(.32,.34,1))
world(); trees(); posters(); weeds(); {'A':gate_a,'B':gate_b,'C':gate_c}[WHICH](); pole(3.72 if WHICH!='C' else 5.35,-2.62 if WHICH!='C' else -1.5); ivy(-14,-9.6,4.2); ivy(10.2,14,3.8); ivy(6.2,7.2,2.6,n=160)
# puddles
for x,y,w,h in((1.6,-6.2,2.6,1.0),(-1.3,-9.5,1.9,.8),(-4.9,-5,1.4,.6),(.2,-3.4,1.3,.5)):
    o=mesh('puddle',[(w/2*(1+.18*sin(3*a+x))*cos(a),h/2*(1+.2*cos(5*a))*sin(a)*1.6,0) for a in [2*pi*i/40 for i in range(40)]],[tuple(range(40))],'water' if 'water' in mats else plain('water','0b0f14',.03)); o.location=(x,y,.012 if abs(x)<3.3 else .11)
# ---------- night ----------
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; bg=next(n for n in w.node_tree.nodes if n.type=='BACKGROUND'); bg.inputs[0].default_value=(.085,.115,.26,1); bg.inputs[1].default_value=.42
light('SUN',(0,0,30),1.5,'8FAEFF',(-9,16,8)); sc.objects[-1].data.angle=.02
# car lights
car=[light('SPOT',(s*.65+1.55,-17,.85),1500,'FFE2B0',(s*1.2+.6,0,1.5),.1,58,.7) for s in(-1,1)]
vol=bpy.data.materials.new('fog'); vol.use_nodes=True; nt=vol.node_tree; out=next(n for n in nt.nodes if n.type=='OUTPUT_MATERIAL'); [nt.nodes.remove(n) for n in list(nt.nodes) if n.type=='BSDF_PRINCIPLED']; sca=nt.nodes.new('ShaderNodeVolumeScatter'); sca.inputs['Density'].default_value=.0065; sca.inputs['Color'].default_value=(.62,.72,1,1); nt.links.new(sca.outputs[0],out.inputs['Volume']); fg=box(vol,(0,10,15),(110,80,31),bev=0)
sc.render.engine='CYCLES'; sc.cycles.samples=SAMP; sc.cycles.use_denoising=True; sc.cycles.max_bounces=5; sc.cycles.volume_bounces=0; sc.cycles.transparent_max_bounces=6; sc.cycles.sample_clamp_indirect=3; sc.cycles.use_adaptive_sampling=True; sc.cycles.adaptive_threshold=.04
try:
    pr=bpy.context.preferences.addons['cycles'].preferences; pr.compute_device_type='CUDA'; pr.get_devices(); [setattr(d,'use',d.type=='CUDA') for d in pr.devices]; sc.cycles.device='GPU'
except Exception as e: print('gpu',e)
sc.render.resolution_x=W; sc.render.resolution_y=HH; sc.view_settings.view_transform='AgX'; sc.view_settings.look='AgX - Medium High Contrast'; sc.view_settings.exposure=.62
cams={'car':((1.55,-15.5,1.9),(0,0,4.2),58),'left':((-6.6,-8.6,1.7),(.6,-.3,3.5),66),'right':((1.4,-7.4,1.7),(4.4,-1.0,2.1),52),'door':((1.0,-9.5,1.8),(0,0,3.9),62),'ticket':((-3.6,-5.6,1.7),(-6.1,0,2.0),56)}
for s in SHOTS:
    c,t,f=cams[s]; cd=bpy.data.cameras.new(s); cd.angle=math.radians(f*1.25); cd.clip_end=300; o=bpy.data.objects.new(s,cd); col.objects.link(o); o.location=c; o.rotation_euler=(Ve(t)-Ve(c)).to_track_quat('-Z','Y').to_euler(); sc.camera=o
    for l in car: l.data.energy=1100 if s in('car','door') else 420
    sc.render.image_settings.file_format='PNG'; sc.render.filepath=H+f'{WHICH}_{s}.png'; bpy.ops.render.render(write_still=True); print('DONE',WHICH,s,flush=True)
