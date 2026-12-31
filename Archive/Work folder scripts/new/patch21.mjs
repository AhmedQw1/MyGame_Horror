import fs from 'fs';
const P=(f,...rs)=>{ let t=fs.readFileSync(f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+': '+a.slice(0,80); t=t.replace(a,()=>b); } fs.writeFileSync(f,t); };
P('st2/Assets/MonsterSuit/Scripts/AutoTest.Crew.cs',['{ g.hush.ServerCome(p.transform.position, 3f); g.hush.ServerHunt(p); } break;','g.hush.ServerHunt(p); break;']);
