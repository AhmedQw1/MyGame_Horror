import fs from 'fs';
const C=x=>Math.min(1,Math.max(0,x)),sm=(a,b,x)=>{x=C((x-a)/(b-a));return x*x*(3-2*x)};
const wild=s=>1-sm(560,715,s),H=s=>wild(s)*(0.52*Math.sin(s*0.0209+0.7)+0.12*Math.sin(s*0.0537+2)),R=s=>(1-sm(600,770,s))*(2.1*Math.sin(s*0.0299+1.2)+0.55*Math.sin(s*0.0757));
const n=1201,at=[],yaw=[];let x=-9,z=-36;for(let i=n-1;i>=0;i--){const s=-300+i;yaw[i]=H(s);at[i]=[x,R(s),z];const m=H(s-.5);x-=Math.sin(m);z-=Math.cos(m)}
export const At=(s,side=0)=>{const i=Math.round(s+300),[a,b,c]=at[i],y=yaw[i];return[a+Math.cos(y)*side,b,c-Math.sin(y)*side,y*180/Math.PI]};
// spot on the road (s, side, eye height above road), looking at (s2, side2, height2)
const L=[];const look=(name,s,a,h,s2,b,h2)=>{const p=At(s,a),q=At(s2,b);w(name,[p[0],p[1]+h,p[2]],[q[0],q[1]+h2,q[2]])};
const w=(name,p,q)=>{const d=[q[0]-p[0],q[1]-p[1],q[2]-p[2]];const pit=-Math.atan2(d[1],Math.hypot(d[0],d[2]))*180/Math.PI,y=Math.atan2(d[0],d[2])*180/Math.PI;L.push([name,...p,pit,y].map((v,i)=>i?v.toFixed(2):v).join(','))};
w('dummy',[-9,2,-60],[-9,2,-36]);
look('gas1_car',222,1.55,1.9,248,8,2.5);look('gas2_front',246,-3,1.7,246,14,2.4);look('gas3_merry',231,3,1.7,236,6.6,2.8);look('gas4_shop',241,8,1.65,247,17,1.6);look('gas5_back',262,6,1.7,244,13,2);
look('bill1',108,1.55,1.9,122,8.4,3.4);look('float1',352,1.55,1.9,374,-10.5,4.5);look('float2',374,-2,1.7,374,-10.5,4.5);look('dark1',420,1.55,1.9,450,0,2);look('dark2',540,1.55,1.9,570,0,2);
look('tun1_car',630,1.55,1.9,668,0,5);look('tun2_near',655,1.55,1.9,668,0,5);look('tun3_side',652,-4,1.7,664,-22,3);look('tun4_in',668,0,1.7,682,1,2.5);look('tun5_back',700,0,1.9,680,3,4);
look('ind1',705,1.55,1.9,760,0,5);look('ind2',750,1.55,1.9,800,-6,4);look('ind3',790,1.55,1.9,830,6,4);look('ind4_left',790,1.55,1.9,800,-14,4);look('ind5_right',790,1.55,1.9,800,16,4);
w('mural',[-7.45,1.9,-76],[2.6,5,-62]);w('front_far',[-7.45,1.9,-100],[-8,9,-30]);
w('gate1_car',[-7.45,1.9,-62],[-9,4,-36]);w('gate2_near',[-9,1.7,-47],[-9,3,-36]);w('gate3_left',[-13,1.7,-43],[-20,2,-37]);w('gate4_right',[-6,1.7,-43],[2,2,-37]);w('gate5_inside',[-9,1.7,-26],[-9,2.5,-37]);w('bus1',[-10.5,1.7,-46],[-16.7,1.3,-46.2]);
w('yard1',[-9,1.7,-33],[-16,4,-21]);w('yard2',[-9,1.7,-33],[0,4,-21]);w('yard3',[-22,1.7,-34],[4,2,-24]);w('yard4',[4,1.7,-34],[-20,3,-24]);
w('scrap1',[-6,1.7,6].map((v,i)=>[-14,1.7,40][i]),[-40,1.5,30]);w('scrap2',[-48,1.7,8],[-28,2,40]);w('scrap3',[-28,1.7,55],[-32,2,20]);w('floats1',[27,1.7,6],[42,2,35]);w('floats2',[50,1.7,56],[32,2,20]);w('floats3',[38,1.7,30],[52,3,40]);w('sky1',[38,1.7,20],[200,25,90]);
fs.writeFileSync('out50/spots.txt',L.join(';'));console.log(L.length);
