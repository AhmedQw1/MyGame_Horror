import fs from 'fs';const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/';const f=S+'proj/Assets/MonsterSuit/Editor/Check.cs';
let t=fs.readFileSync(f,'utf8');const out=[];
for(const l of fs.readFileSync(S+'check1.txt','utf8').split(/\r?\n/)){const m=l.match(/^size (\S+) (.*)/);if(!m||/^(Fir|dead_tree|tree_|metal_trash|office_notepads)/.test(m[1]))continue;const h=[...m[2].matchAll(/\([\d.]+, ([\d.]+),/g)].map(x=>+x[1]);out.push(`{ "${m[1]}", (${(Math.min(...h)*0.82).toFixed(2)}f, ${(Math.max(...h)*1.18).toFixed(2)}f) }`);}
let rows='';for(let i=0;i<out.length;i+=5)rows+='            '+out.slice(i,i+5).join(', ')+',\n';
const a=/(real = new Dictionary<string, \(float, float\)>\r?\n        \{\r?\n)/;if(!a.test(t))throw 1;t=t.replace(a,(m)=>m+rows);fs.writeFileSync(f,t);console.log(out.length);
