import fs from 'fs'; let s=fs.readFileSync('crew.mjs','utf8'); const r=(a,b)=>{if(!s.includes(a))throw 'not found: '+a;s=s.replace(a,b)};
r("new Promise(done=>setTimeout(()=>{","new Promise(done=>{const go=()=>{");
r("p.on('exit',code=>{clearTimeout(stop);done(code)});\n  },(c.after||0)*1000)));","p.on('exit',code=>{clearTimeout(stop);done(code)});\n  }; if(c.when){const t=setInterval(()=>{if(fs.existsSync(dir+'/'+c.when)){clearInterval(t);setTimeout(go,(c.after||0)*1000)}else if(Date.now()-begun>(sc.limit||240)*1000){clearInterval(t);bad.push((c.id||i)+' was never started');done(1)}},250)}else setTimeout(go,(c.after||0)*1000)}));");
fs.writeFileSync('crew.mjs',s);
let q=fs.readFileSync('scenarios.mjs','utf8'); q=q.replace("F('ali2','wait file go; wait 5; return;","F('ali2','return;").replace("F('ali2','wait file go; wait 4; return;","F('ali2','return;").replace(/\{card:'ali',name:'Ali'\}/g,"{card:'ali',name:'Ali',when:'go',after:4}"); fs.writeFileSync('scenarios.mjs',q);
