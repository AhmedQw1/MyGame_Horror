import fs from 'fs';
const P=(f,...rs)=>{ let t=fs.readFileSync(f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+': '+a.slice(0,80); t=t.replace(a,()=>b); } fs.writeFileSync(f,t); };
P('st2/Assets/MonsterSuit/Scripts/Wardrobe.cs',['return; Put(m, inside[Random.Range(0, inside.Length)]); }','return; var free = inside.Where(q => masks.All(o => o == m || o.Gone.Value || Vector3.Distance(o.transform.position, q.position) > 0.9f)).ToArray(); if (free.Length == 0) free = inside; Put(m, free[Random.Range(0, free.Length)]); }']);
