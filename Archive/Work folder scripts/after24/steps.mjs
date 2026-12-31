import fs from 'fs';const [f,layer,x0,x1,z0,z1,st]=process.argv.slice(2);const b=fs.readFileSync(f);const W=448,D=416,X=-54,Z=-37,C=.25,K='SWMoTGgd';const s=+(st||1);
for(let z=+z1-C/2;z>+z0;z-=C*s){let l=z.toFixed(1).padStart(6)+' ';for(let x=+x0+C/2;x<+x1;x+=C*s){const i=(+layer*D+Math.floor((z-Z)/C))*W+Math.floor((x-X)/C);l+=K[b[i]&15]}console.log(l)}
