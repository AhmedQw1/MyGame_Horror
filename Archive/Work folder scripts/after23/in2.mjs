import fs from 'fs';const b=fs.readFileSync(process.argv[2]);const f=new Float32Array(b.buffer,b.byteOffset,b.length/4);const n=f.length/4;
for(let i=0;i<15700;i++){const [x,y,z]=[f[4*i],f[4*i+1],f[4*i+2]];if(Math.abs(x)<4.4&&z>0&&z<9&&y>0.9)console.log(i,x.toFixed(2),y.toFixed(2),z.toFixed(2))}
