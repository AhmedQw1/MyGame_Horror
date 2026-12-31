import fs from 'fs';const b=fs.readFileSync(process.argv[2]);const f=new Float32Array(b.buffer,b.byteOffset,b.length/4);const c={};
const [x0,x1,z0,z1,s]=process.argv.slice(3).map(Number);
for(let i=0;i<f.length;i+=4){const [x,y,z]=[f[i],f[i+1],f[i+2]];if(x<x0||x>x1||z<z0||z>z1)continue;const k=Math.floor((x-x0)/s)+','+Math.floor((z-z0)/s);(c[k]??=[]).push(y)}
for(let j=Math.floor((z1-z0)/s);j>=0;j--){let l=(z0+j*s).toFixed(1).padStart(6)+' ';for(let i=0;i<=(x1-x0)/s;i++){const a=c[i+','+j];l+=!a?' .':(Math.max(...a)>1?(Math.min(...a)<1?' +':' ^'):' o')}console.log(l)}
