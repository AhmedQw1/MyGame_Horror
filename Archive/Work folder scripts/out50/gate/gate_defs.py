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
    box('blackpaint',(15.2,y-.3,8.85),(13.2,.12,2.4)); face(picture(SG+'Front_Name_color.png'),(15.2,y-.38,8.85),12.9,2.1)
    box('white paint',(0,y-.1,1.7),(3.5,.1,3.4)); box('iron',(0,y-.12,3.5),(3.9,.2,.2))
    for i in range(6):
        x=-15+i*6.25; mesh('saw',[(x,y,10.7),(x+6.25,y,10.7),(x,y,13),(x,y+9,10.7),(x+6.25,y+9,10.7),(x,y+9,13)],[(0,1,2),(1,4,5,2),(0,2,5,3)],'brick')
    box('old brick',(17.7,-22,4),(12,40,8),bev=0); box('stone',(17.7,-22,8.1),(12.4,40.2,.2)); [box('night',(11.68,-6-i*4,4.4),(.1,2.4,3),bev=0) for i in range(8)]; box('old brick',(-22,-24,3.6),(12,34,7.2),bev=0); lathe('old brick',(29.5,24,0),[(0,1.7),(24,1.2),(24.2,1.45),(25,1.45)],(0,0,0),20)
    for s in(-1,1):
        for q in(-1,1): tube('iron',[(1+s*2.9,19.6+q*2.7,10),(1+s*1.9,19.6+q*1.9,14)],.1,smooth=False)
        light('SPOT',(1+s*5.2,11.4,11),330,'FFB36B',(1,18,20),.2,80)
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
