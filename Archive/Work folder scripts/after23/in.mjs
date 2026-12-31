import fs from 'fs';const b=fs.readFileSync(process.argv[2]);const f=new Float32Array(b.buffer,b.byteOffset,b.length/4);const n=f.length/4;
let at=[];for(let i=0;i<n;i++){const [x,y,z]=[f[4*i],f[4*i+1],f[4*i+2]];if(Math.abs(x)<2.2&&z>3.4&&z<6.3&&y<4.6)at.push([i,x,y,z,f[4*i+3]])}
console.log(n,at.length);for(const a of at.slice(0,6))console.log(a.map(v=>v.toFixed(2)).join(' '));
// walk back over the parents of the first place inside
let i=at.find(a=>a[2]<0.5)?.[0];for(let k=0;k<30&&i>=0;k++){console.log(i,f[4*i].toFixed(2),f[4*i+1].toFixed(2),f[4*i+2].toFixed(2));const p=f[4*i+3];if(p===i||p<0||p>=n)break;i=p}
