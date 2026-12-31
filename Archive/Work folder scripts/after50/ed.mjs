import fs from 'fs'; const R='st2/Assets/MonsterSuit/';
export const ed=(f,l)=>{ f=R+f; let s=fs.readFileSync(f,'utf8'); for(const [a,b,all] of l){ const n=s.split(a).length-1; if(n<1||n>1&&!all) throw new Error(f+': '+a.slice(0,70)+' x'+n); s=s.split(a).join(b) } fs.writeFileSync(f,s) }
