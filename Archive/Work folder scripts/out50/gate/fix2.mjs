import fs from 'fs'; const F={}; const g=f=>F[f]??=fs.readFileSync(f,'utf8'); const r=(f,a,b)=>{const t=g(f); if(!t.includes(a)){console.log('MISSING',f,a.slice(0,50));return} F[f]=t.replace(a,()=>b)};
// darker rust for the worn set
fs.writeFileSync('kit_old.py',fs.readFileSync('kit.py','utf8').replace("L(t.outputs[0],d.inputs[7]); L(d.outputs[2],b.inputs['Base Color'])","rk=N('ShaderNodeMix'); rk.data_type='RGBA'; rk.blend_type='MULTIPLY'; rk.inputs[0].default_value=1; L(t.outputs[0],rk.inputs[6]); rk.inputs[7].default_value=(.42,.30,.24,1); L(rk.outputs[2],d.inputs[7]); L(d.outputs[2],b.inputs['Base Color'])"));
for(const f of ['tunnel.py','old_gates.py']) r(f,"H+'kit.py'","H+'kit_old.py'");
const save="im.filepath_raw=H+'NAME.png'; im.file_format='PNG'; im.save(); im=bpy.data.images.load(H+'NAME.png');";
r('tunnel.py',"im.colorspace_settings.name='Linear Rec.709'; im.update()",save.replaceAll('NAME','mural')); r('old_gates.py',"im.colorspace_settings.name='Linear Rec.709'; im.update();",save.replaceAll('NAME','ghost'));
r('old.py',"s=(2.6,2.6,.13)","s=(1.5,1.5,.16)");
r('tunnel.py',"age('brick',.8,.5,1.6)","age('brick',.45,.5,1.6)"); r('tunnel.py',"age('soot brick',.8,.45,1.6)","age('soot brick',.45,.45,1.6)"); r('old_gates.py',"age('brick',.8,.45,1.2)","age('brick',.45,.45,1.2)");
let t=g('tunnel.py'); const i=t.indexOf("    for s in(-1,1):   # carved cloth"), j=t.indexOf("    # iron letters, two are gone"), k=t.indexOf("    vines((3.2,-.02,5.2)");
F['tunnel.py']=t.slice(0,i)+`    for i,ch in enumerate('HOLLOW'):
        if i!=4: text(ch,'letters',(-6.0+i*.66,-.10,7.55+(-.3 if i==3 else R_.uniform(-.02,.02))),.92,'rock',(90,(24 if i==3 else R_.uniform(-2,2)),0),.045)
    for i,ch in enumerate('&SONS'): text(ch,'letters',(3.0+i*.72,-.10,7.55+R_.uniform(-.02,.02)),.92,'rock',(90,R_.uniform(-2,2),0),.045)
    for z in(7.05,8.05): [box('iron',(s*4.45,-.05,z),(4.1,.06,.06)) for s in(-1,1)]
    sign((-9.2,-7.4,1.5),(-4,-5,16),3.0,.8); [box('wood',(-9.2+q,-7.2,.9),(.12,.12,2.2),(3,2,0)) for q in(-1.1,1.1)]
`+t.slice(k);
r('tunnel.py',"night(.011,1.7,.36,.75,(-10,14,10),SAMP)","night(.0055,2.2,.40,.85,(13,13,8),SAMP)"); r('tunnel.py',"2100 if s=='car' else 1100","3000 if s=='car' else 1700"); r('tunnel.py',"r=R_.uniform(.4,1.3)","r=R_.uniform(.25,.7)");
r('old_gates.py',"        relief('carved',(x,-.70,4.05),.44,'hollow',1 if s<0 else -1,.62,n=190,chip=.045,seed=14+s); \n",""); 
r('old_gates.py',"box('brick',(x,-.1,3.2),(1.1,1.1,5.2),bev=.015)","box('brick',(x,-.1,3.2),(1.1,1.1,5.2),bev=.015); box('brick',(x,-.62,3.2),(.7,.12,4.4),bev=.01)");
let o=g('old_gates.py'); const a=o.indexOf("    # the arch: two old rails"), b=o.indexOf("    leaves_(plate_door); hut_old()"); let s=o.slice(a,b).replaceAll('5.35','6.05').replaceAll('6.35','7.05').replaceAll('5.95,.72','6.65,.72').replaceAll('6.95','7.7').replaceAll('6.47','7.17').replaceAll('6.7,.85','7.4,.85').replace(',-.4,6.9)',',-.4,7.6)').replace('-1.6,5.9)','-1.6,6.4)').replace('-.2,6.9)','-.2,7.7)').replace(",.74,'closed'",",.66,'closed'").replace("(.78*cos","(.70*cos").replace("+1.0*sin(t)) for t in [2*pi*k/40","+.92*sin(t)) for t in [2*pi*k/40");
s=s.replace("    big_letters('HOLLOW'","    plate('sheet',[[(-2.75+5.5*u,6.1+.85*(1-(2*u-1)**2)) for u in [i/20 for i in range(21)]]+[(-2.75+5.5*u,7.0+.85*(1-(2*u-1)**2)) for u in [i/20 for i in range(20,-1,-1)]]],(0,-.02,0),.03)\n    [tube('iron',[(q*2.75,-.1,5.9),(q*2.75,-.1,7.1)],.06,smooth=False) for q in(-1,1)]\n    big_letters('HOLLOW'").replace("arc=0); [None]","arc=0)").replace("'HOLLOW',-2.45,-.72,6.65","'HOLLOW',-2.45,-.85,6.95").replace("'& SONS',.80,2.45,6.65","'& SONS',.85,2.45,6.95");
F['old_gates.py']=o.slice(0,a)+s+o.slice(b); r('old_gates.py',"night(.0085,1.6,.36,.7,(-9,16,8),SAMP)","night(.0045,1.9,.38,.85,(13,13,8),SAMP)");
for(const f in F) fs.writeFileSync(f,F[f]);
let d=fs.readFileSync('gate_defs.py','utf8'); fs.writeFileSync('gate_defs.py',d.replace(',1500,',',600,').replace("11.4,11),1500","11.4,11),700"));
