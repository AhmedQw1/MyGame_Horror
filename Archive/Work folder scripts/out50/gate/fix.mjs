import fs from 'fs'; let t=fs.readFileSync('gates.py','utf8'); const r=(a,b)=>{ if(!t.includes(a)) {console.log('MISSING',a.slice(0,60));return} t=t.replace(a,()=>b)};
r("load('Merry_mid',(1,19.6,18.4),0,9.0)","load('Merry_mid',(1,19.6,17.2),24,5.6)");
r("box('brick',(s*9.4,.15,2.1),(12,.3,4.2),bev=0); box('stone',(s*9.4,.0,4.27),(12,.6,.14)); box('stone',(s*9.4,-.05,.22),(12,.5,.44))","box('brick',(s*18.4,.15,2.1),(30,.3,4.2),bev=0); box('stone',(s*18.4,.0,4.27),(30,.6,.14)); box('stone',(s*18.4,-.05,.22),(30,.5,.44))");
r("for x in(6.9,10.4,13.9)","for x in(6.9,10.4,13.9,17.4,20.9,24.4)");
r("lathe('old brick',(29.5,24,0)","box('old brick',(17.7,-22,4),(12,40,8),bev=0); box('stone',(17.7,-22,8.1),(12.4,40.2,.2)); [box('night',(11.68,-6-i*4,4.4),(.1,2.4,3),bev=0) for i in range(8)]; box('old brick',(-22,-24,3.6),(12,34,7.2),bev=0); lathe('old brick',(29.5,24,0)");
r("(38,22,0,1.2),(34,30,2,1.1)","(20,34,0,1.3),(33,26,2,1.2)");
// crying mask
r("eye(-1),eye(1),mo+mi]","eye(-1),eye(1),mo+mi if laugh else [(r*.42*cos(q),-r*.78+r*.34*sin(q)) for q in [pi*i/14 for i in range(15)]]+[(r*.3*cos(q),-r*.78+r*.12*sin(q)) for q in [pi*(14-i)/14 for i in range(15)]]]");
r("[(cx+r*.24*cos(a),r*.3+(r*.13 if (sin(a)>0)==(laugh) else r*.03)*sin(a)*k+ (0 if laugh else r*.02)+ s*0) for a","[(cx+r*.24*cos(a),r*.3+(r*.13 if sin(a)>0 else r*.03)*sin(a)*k-(0 if laugh else s*r*.12*cos(a))) for a");
r("box('cream',(0,-1.25,5.4),(4.4,.04,.44),bev=0); text('SUNDAY  3 O CLOCK   THE SH W','dark red',(0,-1.28,5.4)","box('dim2',(0,-1.27,5.4),(4.4,.04,.44),bev=0); text('SUNDAY  3 O CLOCK   THE SH W','blackpaint',(0,-1.3,5.4)");
r("plain('dim',","plain('dim2','d9b478',.6,.35); plain('dim',");
r("ticket(-3.55,1.75,.98,.95,-1.06)","ticket(-3.55,1.75,.98,.95,-1.06,poster=False); face(picture(SG+'Poster_Sunday_color.png'),(-5.5,-.02,1.75),.78,1.1,(0,-3,0))");
r("sign='TICKETS',arch=False)","sign='TICKETS',poster=True)"); r("    face(picture(SG+'Poster_Sunday_color.png'),(x+w/2+.62","    if poster: face(picture(SG+'Poster_Sunday_color.png'),(x+w/2+.62");
t=t.replaceAll('welcome(-7.95,','welcome(-8.65,').replaceAll('goose(-7.95,','goose(-8.65,'); r("welcome(-7.0,2.7); goose(-7,3.45","welcome(-8.65,2.7); goose(-8.65,3.45"); r("('Poster_Family',-9.0,","('Poster_Family',-11.2,");
r("needle((3.35,-.1,5.5),(-1.35,-.1,9.05),.085,.42); needle((-3.35,-.25,5.5),(1.35,-.25,9.05),.085,.42)","needle((3.3,-.1,5.3),(-2.35,-.1,9.7),.15,.75); needle((-3.3,-.3,5.3),(2.35,-.3,9.7),.15,.75)");
t=t.replace(/th=\[.*?\]; tube\('red iron',th,\.04\)/,"th=[(-3.12,-.75,5.6),(-3.85,-.6,7.3),(-3.0,-.4,8.9),(-2.0,-.1,9.42),(-1.0,-.05,9.0),(0,-.15,8.85),(1.0,-.3,9.0),(2.0,-.3,9.42),(3.0,-.5,8.9),(3.85,-.6,7.3),(3.12,-.75,5.6)]; tube('red iron',th,.05)");
r("default_value=.013","default_value=.0065"); r(".95,'8FAEFF'","1.5,'8FAEFF'"); r("exposure=.55","exposure=.75");
r("energy=1500 if s in('car','door') else 500","energy=1100 if s in('car','door') else 420");
r("'door':((0,-6.6,1.7),(0,0,2.6),60)","'door':((1.0,-9.5,1.8),(0,0,3.9),62)");
fs.writeFileSync('gates.py',t)
