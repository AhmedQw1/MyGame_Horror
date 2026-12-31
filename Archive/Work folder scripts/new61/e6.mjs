import fs from 'fs'; const f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/new61/sc.mjs'; let t=fs.readFileSync(f,'utf8');
const w=[0,90,180,270].map(a=>`put 0 24.8 1 27.1 0; still; wait 1.5; walk ${a}; wait 2.5; still; wait 1`).join('; ');
t=t.replace(/\n};\s*$/,()=>`\n  xstuck:S('can a person walk down from the place where the automatic player stood',[H(go(1)+'clockin; skip 1; safe; still; wait 1; ${w}; put 0 25.6 0.1 26.6 0; wait 1; walk 280; wait 3; still; wait 1; leave')]),\n};\n`); fs.writeFileSync(f,t);
