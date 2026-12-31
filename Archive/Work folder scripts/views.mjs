// writes the picture lists: rooms.txt (corner views of each room) and road.txt / abs.txt (outside)
import fs from 'fs';
const R={Hall:[-12,-9,12,9,0],Break:[-22,-9,-12,-1,0],Clock:[-22,-1,-12,3,0],Wash:[-22,3,-12,9,0],Store:[-12,9,2,23,0],Fitting:[2,9,12,19,0],Dye:[12,-3,26,13,0],Boiler:[12,-17,26,-3,0],Pattern:[2,-21,12,-9,0],Dock:[-20,-21,2,-9,0],Office:[-22,-9,-12,0,4],Records:[-22,0,-12,9,4],Entry:[-22,-21,-20,-9,0]};
const o=[];const yaw=(ax,az,bx,bz)=>(Math.atan2(bx-ax,bz-az)*180/Math.PI+360)%360;
for(const[n,[x0,z0,x1,z1,y]]of Object.entries(R)){const i=n=='Entry'?0.55:0.9,cx=(x0+x1)/2,cz=(z0+z1)/2;
 [[x0+i,z0+i],[x1-i,z0+i],[x1-i,z1-i],[x0+i,z1-i]].forEach(([x,z],k)=>o.push([n+'_c'+k,x,y+1.75,z,8,yaw(x,z,cx,cz).toFixed(1)]));
 const big=(x1-x0)>13||(z1-z0)>13; if(big)for(const a of[0,90,180,270])o.push([n+'_m'+a,cx,y+1.75,cz,2,a]);
 else if(n!='Entry')for(const a of[0,90,180,270]){const dx=Math.sin(a*Math.PI/180),dz=Math.cos(a*Math.PI/180);o.push([n+'_w'+a,(cx-dx*((x1-x0)/2-0.6)).toFixed(2),y+1.7,(cz-dz*((z1-z0)/2-0.6)).toFixed(2),4,a]);}}
o.push(['Hall_up1',-10.9,5.7,5,10,110],['Hall_up2',10.9,5.7,8,10,235],['Hall_up3',-10.9,5.7,-1.8,5,20]);
fs.writeFileSync('rooms.txt',o.map(q=>q.join(',')).join(';'));
// outside: name,s,side,up,pitch,yaw,(car s)
const r=[['start_front',14.6,1.55,1.75,0,0,14],['start_back',12,1.55,1.75,0,180,14],['rev_back',-46,0,1.75,2,180,-44],['rev_backL',-46,0,1.75,2,140,-44],['rev_backR',-46,0,1.75,2,220,-44],['rev_mirror',-30,1.5,1.75,2,180,-28]];
for(const s of[700,730,760,790,820,850,875]){r.push(['d'+s+'_f',s+1,1.0,1.75,0,0,s],['d'+s+'_L',s+1,1.0,1.75,0,-75,s],['d'+s+'_R',s+1,1.0,1.75,0,75,s]);}
r.push(['d875_b',870,0,1.75,0,180,876],['forestL',300,1,1.75,0,-80,300],['forestR',300,1,1.75,0,80,300]);
fs.writeFileSync('road.txt',r.map(q=>q.join(',')).join(';'));
const a=[['foot_back',-9,1.7,-50,0,180,900],['foot_L',-9,1.7,-50,0,-100,900],['foot_R',-9,1.7,-50,0,100,900],['foot_edgeL',-17,1.7,-51,0,200,900],['foot_edgeR',-1,1.7,-51,0,160,900],['gate_out',-9,1.7,-31,0,180,905],['yard_L',-9,1.7,-34,0,-50,905],['yard_R',-9,1.7,-34,0,50,905],['yard_cL',-22,1.7,-23,0,135,905],['yard_cR',4,1.7,-23,0,225,905],['yard_up',-9,1.7,-34.5,-12,0,905]];
fs.writeFileSync('abs.txt',a.map(q=>q.join(',')).join(';'));console.log(o.length,r.length,a.length);
