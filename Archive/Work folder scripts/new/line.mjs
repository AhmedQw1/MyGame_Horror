// a stripe of old floor paint, chipped and worn: 11 cm wide, 3.2 m long
import fs from 'fs';import zlib from 'zlib';
const W=64,H=1024,out=process.argv[2];let seed=7;const g=new Map();const rnd=(x,y,s)=>{const k=x+','+y+','+s;if(!g.has(k)){seed=(seed*16807)%2147483647;let h=(x*374761393+y*668265263+s*2147483647)|0;h=Math.imul(h^(h>>>13),1274126177);g.set(k,((h^(h>>>16))>>>0)/4294967296)}return g.get(k)};
const n=(x,y,f,s)=>{x*=f;y*=f;const i=Math.floor(x),j=Math.floor(y),a=x-i,b=y-j,u=a*a*(3-2*a),v=b*b*(3-2*b);return (rnd(i,j,s)*(1-u)+rnd(i+1,j,s)*u)*(1-v)+(rnd(i,j+1,s)*(1-u)+rnd(i+1,j+1,s)*u)*v};
const px=Buffer.alloc((W*4+1)*H);const c=(x,a,b)=>Math.min(b,Math.max(a,x));
for(let y=0;y<H;y++)for(let x=0;x<W;x++){const m=y*3.2/H,w=x*0.11/W; // meters
 const big=n(w,m,1.7,1),mid=n(w,m,11,2),small=n(w,m,55,3),fine=n(w,m,180,4),grain=n(w,m,420,5);
 let keep=0.68-0.25*c((big-0.3)*2.2,0,1);const chip=mid*0.4+small*0.32+fine*0.28;let a=c((keep-chip)*15,0,1);
 const e=Math.min(x,W-1-x)/W*0.11,rim=c((e-0.004-small*0.006)*500,0,1);a*=rim;
 const d=0.72+0.25*mid+0.12*grain-0.22*c((big-0.35)*2,0,1),o=y*(W*4+1)+1+x*4;px[o]=c(196*d,0,255);px[o+1]=c(146*d,0,255);px[o+2]=c(52*d,0,255);px[o+3]=c(a*(0.82+0.16*grain)*255,0,255)}
const T=new Int32Array(256).map((_,i)=>{let k=i;for(let j=0;j<8;j++)k=k&1?0xedb88320^(k>>>1):k>>>1;return k});const crc=b=>{let r=-1;for(const v of b)r=T[(r^v)&255]^(r>>>8);return(r^-1)>>>0};
const ch=(t,d)=>{const b=Buffer.concat([Buffer.from(t),d]),l=Buffer.alloc(4),e=Buffer.alloc(4);l.writeUInt32BE(d.length);e.writeUInt32BE(crc(b));return Buffer.concat([l,b,e])};
const h=Buffer.alloc(13);h.writeUInt32BE(W,0);h.writeUInt32BE(H,4);h[8]=8;h[9]=6;
fs.writeFileSync(out,Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),ch('IHDR',h),ch('IDAT',zlib.deflateSync(px,{level:9})),ch('IEND',Buffer.alloc(0))]));console.log(fs.statSync(out).size);
