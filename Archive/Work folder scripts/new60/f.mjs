import fs from 'fs'; let f='new60/pick.mjs', t=fs.readFileSync(f,'utf8')
t=t.replace("for(let k=0;k<a.length;k+=4)for(let q=0;q<3;q++)a[k+q]=255*Math.pow(Math.min(1,Math.max(0,(a[k+q]-lo)*mul/255)),.86);","const sat=j.W>300?1:mul>1.7?.28:.75;for(let k=0;k<a.length;k+=4){const v=[0,1,2].map(q=>255*Math.pow(Math.min(1,Math.max(0,(a[k+q]-lo)*mul/255)),.86)),u=v[0]*.3+v[1]*.59+v[2]*.11;for(let q=0;q<3;q++)a[k+q]=u*[1.06,1,.88][q]*(1-sat)+v[q]*sat;}")
fs.writeFileSync(f,t); t=fs.readFileSync('nightsh.sh','utf8').replace('-mslevel 1','-mslevel ${LEVEL:-1}'); fs.writeFileSync('new60/night.sh',t)
