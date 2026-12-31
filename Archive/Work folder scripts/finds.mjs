// turns the worst finds of a check into viewpoints for the test camera: node finds.mjs <check file> <per kind>
import fs from 'fs'; const [,, f, n='8']=process.argv; const seen={}; const out=[];
for(const l of fs.readFileSync(f,'utf8').split(/\r?\n/)){ const m=l.match(/^(\w+) (.*) px (\d+) places \d+ at ([-\d.,]+) from ([-\d.]+),([-\d.]+),([-\d.]+) turn ([-\d.]+),([-\d.]+)/); if(!m) continue; const k=m[1]; seen[k]=(seen[k]||0)+1; if(seen[k]>+n) continue; out.push(`${k}${String(seen[k]).padStart(2,'0')},${m[5]},${m[6]},${m[7]},${m[8]},${m[9]}`); }
console.log(out.join(';'));
