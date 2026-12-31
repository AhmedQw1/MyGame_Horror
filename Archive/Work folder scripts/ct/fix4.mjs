import fs from 'fs'; let q=fs.readFileSync('scenarios.mjs','utf8'); let n=0; const r=(a,b)=>{if(!q.includes(a))throw 'x '+a;q=q.replace(a,b);n++};
r("F('ali','join; ready; talk; wait 1;","F('ali','join; mark in1; ready; talk; wait 1;"); r("F('bea','join; ready; wait night; still; wait file placed;","F('bea','wait file in1; join; ready; wait night; still; wait file placed;");
r("F('ali','join; ready; wait night; wait file go; dump; crash'","F('ali','join; mark in1; ready; wait night; wait file go; dump; crash'"); r("F('bea','join; ready; wait night; wait ending'),F('ali2'","F('bea','wait file in1; join; ready; wait night; wait ending'),F('ali2'");
r("F('ali','join; wait menu;","F('ali','join; mark in1; wait menu;"); r("F('bea','wait 3; join;","F('bea','wait file in1; wait 1; join;");
fs.writeFileSync('scenarios.mjs',q);console.log(n);
