import fs from 'fs'; let T=fs.readFileSync('tunnel.py','utf8'), G=fs.readFileSync('old_gates.py','utf8'), D=fs.readFileSync('gate_defs.py','utf8');
const rep=(s,a,b,n)=>{ if(!s.includes(a)) console.log('MISSING',n||'',a.slice(0,70)); return s.replace(a,()=>b)}; const cut=(s,a,b,n)=>{const i=s.indexOf(a), j=s.indexOf(b,i+1); if(i<0||j<0){console.log('NOCUT',a.slice(0,50));return s} return s.slice(0,i)+n+s.slice(j)};
const load="exec(open(H+'old.py').read())"; const more=load+"; exec(open(H+'plain.py').read())";
// ---- the tunnel
T=rep(T,load,more); T=rep(T,"R_=random.Random(5)","surf('dirt','forrest_ground_03',2,'5c4f3c',.6,.04,.2)\nR_=random.Random(5)");
T=rep(T,"text('OPEN WIDE','old red',(0,-.03,.17),.62,'rock',ext=.003,par=g,bev=0,w=w*.62); text('LIGHTS ON.  ARMS IN.  NO REFUNDS.','blackpaint',(0,-.03,-.32),.2,'sans',ext=.003,par=g,bev=0,w=w*.7)","text('PRIVATE ROAD','old red',(0,-.03,.12),.5,'rock',ext=.003,par=g,bev=0,w=w*.72); text('LIGHTS ON.  ONE CAR AT A TIME.','blackpaint',(0,-.03,-h*.29),.2,'sans',ext=.003,par=g,bev=0,w=w*.7)");
T=cut(T,"    # the face lies over the arch","    vines((3.2,-.02,5.2)",`    # a plain keystone, the name in iron letters: some gone, some hang
    box('stone',(0,-.22,5.62),(.95,.75,1.25),(0,1.5,0),bev=.05); box('stone',(0,-.24,6.32),(1.2,.8,.16),(0,1.5,0),bev=.03)
    for i,ch in enumerate('HOLLOW & SONS'):
        if ch==' ' or i in(4,10): 
            if ch!=' ': [box('iron',(-5.1+10.2*i/12+q,-.03,7.65+R_.uniform(-.25,.25)),(.05,.08,.05)) for q in(-.18,.2)]
            continue
        hang=i==2; text(ch,'letters',(-5.1+10.2*i/12+(.1 if hang else 0),-.10,7.65+(-.36 if hang else R_.uniform(-.02,.02))),1.02,'rock',(90,(31 if hang else R_.uniform(-2,2)),0),.05)
    for z in(7.12,8.2): box('iron',(0,-.05,z),(11.0,.07,.08))
    holes(4.4,6.2,46,-.012,.75,.55,3); holes(-5.6,3.6,34,-.012,.35,.9,4); holes(-3.0,8.6,26,-.012,.8,.2,6); holes(2.2,8.5,20,-.012,.6,.2,8)
    rubble(-6.1,-1.0,30,.75,.45,0,2,'soot brick'); rubble(5.9,-1.0,22,.6,.4,0,5,'soot brick'); box('stone',(4.75,-1.5,.22),(.72,.5,.5),(14,20,30),bev=.04); box('stone',(-4.9,-2.1,.18),(1.0,.9,.27),(6,8,50),bev=.035)
    sign((-9.2,-7.4,1.5),(-4,-5,16),3.0,.8); [box('wood',(-9.2+q,-7.2,.9),(.12,.12,2.2),(3,2,0)) for q in(-1.1,1.1)]
`);
T=T.replace("vines((1.1,-.75,8.2),(1,0,0),(0,0,1),(0,-1,0),1.6,1.9,12,9)","vines((1.1,-.05,7.0),(1,0,0),(0,0,1),(0,-1,0),1.9,1.9,12,9)");
// plaster: no eyes, no mouth, only the washed out name
T=cut(T,"    # shadow of a cheek and a brow","    C[:]=C*fade[...,None]",`    nm=name_mask(h,w,'all'); lay(stamp(nm,X,Z,-6.9,6.9,6.05,8.05),(.17,.075,.06),.86)
    lay(S_(np.abs(Z-1.15)-1.15,.03),(.17,.10,.075),.55)      # the dark band along the foot, as on old halls
    lay(S_(np.abs(Z-2.34)-.03,.015),(.10,.07,.055),.7)
`);
T=rep(T,"(X>0)" ,"(X>0)","skip"); 
T=rep(T,"-.10*np.exp(-((AX-3.15)/1.7)**2-((Z-7.0)/1.1)**2)","-.05*np.exp(-((AX-3.15)/2.6)**2-((Z-7.1)/.9)**2)+.13*np.exp(-((X-5.6)/1.3)**2-((Z-4.6)/1.3)**2)");
T=cut(T,"    # what is left of the lamps and of the teeth","    vines((-7.6,-.1,0),(1,0,0),(0,0,1),(0,-1,0),1.7,8.5",`    goose(-6.4,5.6,-.06,.8,True,55); goose(6.4,5.6,-.06,.8,False)
    # the bar that warns high cars hangs on one chain and a half
    g=group((0,-.62,4.42)); g.rotation_euler=(0,math.radians(5),0); box('white paint',(0,0,0),(6.6,.09,.26),par=g); [box('old red',(-2.9+k*1.16,-.05,0),(.42,.012,.262),(0,28,0),par=g,bev=0) for k in range(6)]; 
    for x,z in((-2.7,4.65),(2.7,4.18)): chain((x,-.62,z+.1),(x*.98,-.1,st+rd*math.sqrt(1-(x/hx)**2)+.35))
    # timber that holds the roof
    for y in(1.4,4.6,8.0):
        for s in(-1,1): box('wood',(s*4.15,y,1.95),(.24,.24,4.0),(0,s*1.5,0)); tube('wood',[(s*4.1,y,3.1),(s*3.0,y,4.02)],.08,None,False)
        box('wood',(0,y,4.05),(8.6,.26,.26),(0,.8 if y<2 else -.6,0))
    rubble(5.9,-1.0,34,.8,.5,0,5); rubble(-6.3,-.9,18,.55,.4,0,8); sign((-9.2,-7.4,1.5),(-4,-5,16),3.0,.8); [box('wood',(-9.2+q,-7.2,.9),(.12,.12,2.2),(3,2,0)) for q in(-1.1,1.1)]
`);
// iron: no mask, no fairground booth
T=cut(T,"    relief('mask',(0,-.42,5.40)","    for i,ch in enumerate('HOLLOW & SONS'):\n        if ch==' ' or i==10","");
T=T.replace(/ relief\('mask',\(L\*\.62[^;\n]*\)(?=\n)/,"").replace(/; relief\('mask',\(L\*\.62[^\n]*/,""); T=T.replace(/^\s*relief\('mask',\(L\*\.62[^\n]*\n/m,"");
T=rep(T," text('TICKETS','old red',(x,yy-.72,.85),.3,'rock',ext=.003,bev=0,w=1.05)"," holes(3.9,6.6,40,-.012,.9,.5,3); holes(-4.9,7.7,24,-.012,.5,.4,4); rubble(4.6,-.8,24,.6,.4,0,5,'soot brick'); rubble(-6.6,-1.4,18,.5,.4,0,8,'soot brick')");
T=rep(T,"bank(); {'1'","dusty(['brick','soot brick','stone','iron','black iron','letters','old red','wood','planks','rail','mural'],.8,1.6); dusty(['road'],.55,3)\nbank(); {'1'");
T=T.replace("shoot('T'+WHICH","shoot('t'+WHICH"); fs.writeFileSync('tunnel3.py',T);
// ---- the factory gate
G=rep(G,load,more); G=rep(G,"exec(open(H+'gate_defs.py').read())","surf('dirt','forrest_ground_03',2,'5c4f3c',.6,.04,.2)\nexec(open(H+'gate_defs3.py').read())\nfor n_ in('water',): pass");
G=rep(G,"def leaves_(fn):",`def emblem(c,r,g=None,y=0):
    """a riveted iron plate with a needle and its thread: the sign of the house, nothing else"""
    x,z=c; lathe('iron',(x,y,z),[(0,r),(.03,r),(.045,r*.9),(.03,r*.86),(.03,0)],(90,0,0),30,g); tube('steel',[(x-r*.55,y-.06,z-r*.55),(x+r*.45,y-.06,z+r*.45)],r*.035,g,False); tube('steel',[(x+r*.5+r*.09*cos(t),y-.06,z+r*.5+r*.09*sin(t)) for t in [k*pi/5 for k in range(10)]],r*.02,g,True,True,1)
    tube('dark red',[(x+r*.5-r*.95*t+r*.22*sin(t*9),y-.065,z+r*.5-r*.2*t-r*.35*sin(t*5)) for t in [k/24 for k in range(25)]],r*.022,g,True,res=1); [ball('iron',(x+r*.93*cos(k*pi/6),y-.04,z+r*.93*sin(k*pi/6)),(r*.09,r*.06,r*.09),g) for k in range(12)]
def leaves_(fn):`);
G=G.replace(/relief\('mask',\(c,-\.10,2\.72\)[^\n]*/,"emblem((c,2.72),.36,g,-.02)");
G=G.replace(/relief\('mask',\(0,-\.34,7\.7\)[^\n]*/,"emblem((0,7.45),.52,None,-.16)");
G=G.replace(/relief\('carved',\(0,-1\.0,5\.95\)[^\n]*/,"box('stone',(0,-1.02,5.45),(.72,.55,1.15),(0,1,0),bev=.05); holes(1.6,6.3,30,-.865,.5,.25,4); holes(-3.9,4.4,26,-1.112,.4,.5,5); holes(3.3,6.1,30,-1.112,.4,.4,6); rubble(1.95,-1.6,20,.4,.3,0,3)");
G=G.replace("big_letters('HOLLOW',-2.42,-1.12,5.95,.46,-.86,'oldpaint'); big_letters('& SONS',1.12,2.42,5.95,.46,-.86,'oldpaint')","big_letters('HOLLOW & SONS',-2.35,2.35,6.28,.52,-.86,'oldpaint')");
G=G.replace(/    for i in range\(15\):\n        u=\(i\+\.5\)\/15[\s\S]*?bulb\([^\n]*\n/,""); G=G.replace(/    light\('POINT',\(ar\(12\.5[^\n]*\n/,"    holes(3.3,3.0,16,-.69,.2,.7,4); holes(-3.2,4.1,14,-.69,.2,.4,5); rubble(-3.9,-1.0,16,.4,.3,0,3)\n");
// doors: the name in paint, half gone
G=cut(G,"    al=np.maximum(al,S_(((X/1.95)**2","    keep=np.clip((.63-n1)",`    nm=name_mask(h,w,True); ink(stamp(nm,X,Z,-2.25,2.25,2.55,3.45,.03,.535),(.44,.40,.31)); ink(stamp(nm,X,Z,-2.05,2.05,1.55,2.40,.555,.97),(.44,.40,.31)); ink(S_(np.abs(Z-.62)-.42,.02),(.20,.045,.04),.75)
`);
G=G.replace(/    for i in range\(9\): \n        lathe\('black iron',\(-2\.2[\s\S]*?light\('POINT',\(\.55,-\.32,5\.35\)[^\n]*\n/,"    goose(0,5.62,-.2,.7,True,26); holes(3.2,2.6,18,-.665,.2,.7,4); holes(-3.2,4.0,14,-.665,.2,.4,5); rubble(3.9,-1.9,14,.35,.3,0,3) if False else None\n");
G=rep(G,"world(); trees_();","dusty(['brick','old brick','stone','iron','black iron','letters','dark red','sheet','wood','redwood','tealwood','cream','doors','steel'],.8,1.5); dusty(['road','slab'],.5,3)\nworld(); trees_();");
G=G.replace("shoot('G'+WHICH","shoot('g'+WHICH"); fs.writeFileSync('old_gates3.py',G);
D=D.replace("('Poster_Family',-11.2,1.85,.8,2),","").replace("('Poster_Sunday',8.6,1.75,.85,-2),","").replace("PLEASE SMILE AT THE GUARD","VISITORS REPORT TO THE GUARD").replace("11.4,11),330","11.4,11),200"); fs.writeFileSync('gate_defs3.py',D);
for(const [n,s] of [['tunnel3',T],['old_gates3',G]]) console.log(n,(s.match(/relief\('/g)||[]).length,'faces left', (s.match(/bulb\(/g)||[]).length,'bulbs');
T=T.replace("    nm=name_mask(h,w,'all'); lay(","    ra=np.where(Z>st,np.sqrt((X/hx)**2+(np.clip(Z-st,0,None)/rd)**2),AX/hx)\n    nm=name_mask(h,w,'all'); lay("); for(const k of ['T','G']){}
T=T.replace("rusty('letters','9a917c',.40)","rusty('letters','8a8069',.53)"); G=G.replace("rusty('letters','9a917c',.40)","rusty('letters','8a8069',.53)"); D=D.replace("in(('Note_Schedule',9.5,1.9,.5,4)):","in(('Note_Schedule',9.5,1.9,.5,4),):");
fs.writeFileSync('tunnel3.py',T); fs.writeFileSync('old_gates3.py',G); fs.writeFileSync('gate_defs3.py',D);
T=T.replace("surf('wood','old_planks_02',1.6,'5a4a38',.5","surf('wood','old_planks_02',1.6,'3f3428',.85"); T=T.replace("'wood','planks','rail','mural'],.8,1.6)","'planks','rail','mural'],.8,1.6); dusty(['wood'],.35,1.2)");
G=G.replace("'letters','dark red','sheet',","'letters',").replace("'doors','steel'],.8,1.5)","'steel'],.8,1.5); dusty(['sheet','dark red','doors'],.32,1.1,'6f624e')");
G=G.replace("hang=(),gone=(1,))","hang=(5,),gone=(1,2,4))").replace("6.28,.80,-.1,gone=())","6.28,.80,-.1,gone=(3,5))").replaceAll(",(.44,.40,.31))",",(.62,.57,.45))").replace("keep=np.clip((.63-n1)*9,0,1)","keep=np.clip((.66-n1)*9,0,1)");
fs.writeFileSync('tunnel3.py',T); fs.writeFileSync('old_gates3.py',G);
