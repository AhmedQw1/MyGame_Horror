import fs from 'fs'; const t=fs.readFileSync('gates.py','utf8'); const a=t.indexOf('# ---------- what is there already'), b=t.indexOf('# ---------- A: the stage'), c=t.indexOf('world(); trees();');
const defs=t.slice(a,b).replace("light('SPOT',(1+s*5.2,11.4,11),2600","light('SPOT',(1+s*5.2,11.4,11),1500").replace("'PLEASE SMILE AT THE GUARD'","'PLEASE SMILE AT THE GUARD'");
fs.writeFileSync('gate_defs.py',defs);
