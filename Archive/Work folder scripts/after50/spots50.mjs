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

const all=L.filter(l=>/^(gas|tun|bus)/.test(l)); L.length=0;
// gas station: x right of the road middle, z along the road from 246
const g=(n,x,h,z,x2,h2,z2)=>look(n,246+z,x,h,246+z2,x2,h2);
g('m_far',1.55,1.9,-46,7,3.5,-8); g('m_mid',1.55,1.9,-26,7,3.6,-10); g('m_merry',4.4,1.7,-18.5,7,3.9,-10); g('m_back',12.4,1.7,-16.4,7,3.4,-10.4); g('m_feet',5.6,1.6,-13.6,7.4,1.2,-10);
g('m_pumps',5.4,1.7,-3.8,9.6,1.4,0); g('m_pump',7.6,1.6,-1.1,9.4,1.4,-1.1); g('m_shop',10.6,1.7,-2.6,15.9,1.5,1.2); g('m_window',14.0,1.7,2.2,17.6,1.4,3.2); g('m_door',13.4,1.65,-0.8,15.8,1.4,-0.6); g('m_inside',14.9,1.6,1.7,18.5,1.4,4.4); g('m_ice',12.6,1.6,-1.6,15.4,.8,-2.0); g('m_phone',11.2,1.7,7.0,14.2,1.4,9.2); g('m_price',1.55,1.9,-3,6.1,4,10.6); g('m_canopy',6.0,1.7,6.8,9.6,3.7,0);
// tunnel, s along the road
look('t_far',622,1.55,1.9,668,0,4.6);look('t_mid',642,1.55,1.9,668,0,4.6);look('t_leaf',662,0,1.7,667,-5.4,1.8);look('t_fallen',661.5,1,1.7,665.6,5.8,1.6);look('t_box',654.5,-2,1.7,660,-6.4,1.3);look('t_sign',656,1.5,1.7,660.7,5.3,1.3);look('t_letters',661.5,0,1.7,668,0,6.6);look('t_wallr',658,2,1.8,667,8,3.4);look('t_wall_l',658,-2,1.8,667,-8,3.4);look('t_out',699,-1.5,1.9,680,0,4);
const gate=`g_far,-7.45,1.90,-78.00,-3.5,-3.0;g_street,-7.45,1.90,-56.00,-9,-4;g_mid,-9.00,1.70,-50.00,-9,0;g_left,-11.5,1.70,-41.50,-3,-22;g_right,-7.0,1.70,-41.00,-3,22;g_guard,-5.4,1.72,-38.6,1,0;g_guard2,-5.4,1.75,-37.75,24,0;g_drive,-8.4,1.72,-36.3,3,92;g_ticket,-12.6,1.65,-39.6,-2,0;g_up,-9.0,1.7,-40.5,-32,0;g_welcome,-16.8,1.7,-41.5,-3,-12;g_notice,-2.6,1.6,-39.0,0,0;g_yard,-9.00,1.70,-25.00,-5,180;g_yardr,-7.5,1.7,-30.5,-2,150;g_yardl,-10.5,1.7,-30.5,-2,-150;bus2,-13.2,1.6,-49.0,2,-40;bus3,-15.2,1.6,-46.4,4,-90`.split(';');
const d='dummy,-9.00,2.00,-60.00,0.00,0.00';
fs.writeFileSync('after50/look_gate.txt',[d,...gate,...all.filter(l=>l.startsWith('bus'))].join(';'));fs.writeFileSync('after50/look_road.txt',[d,...L].join(';'));console.log(gate.length,L.length)
