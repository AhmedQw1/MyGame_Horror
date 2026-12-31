import fs from 'fs';const F='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/README.md';let t=fs.readFileSync(F,'utf8');const rep=(a,b)=>{if(t.split(a).length!=2)throw a;t=t.replace(a,()=>b)};
rep('| In the factory | 111 | 95 | 70 | 19 |','| In the factory | 110 | 93 | 69 | 15 |');
rep('overwrites everything that was moved by hand.','overwrites everything that was moved by hand. **Monster Suit > Check the Costume Works** lists what floats, overlaps, blocks a way or has the wrong size.');
fs.writeFileSync(F,t);
