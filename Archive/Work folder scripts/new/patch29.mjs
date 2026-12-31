import fs from 'fs';
const P=(f,...rs)=>{ f='st2/Assets/MonsterSuit/Editor/'+f; let t=fs.readFileSync(f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+': '+t.split(a).length+' '+a.slice(0,80); t=t.replace(a,()=>b); } fs.writeFileSync(f,t); };
P('Grounds.cs',['0.455f, 0.11f, 0.13f, 0.07f, 8);','0.455f, 0.11f, 0.13f, 0.07f, low);'],['kind == 5 ? 0.22f : 0.1f, 8);','kind == 5 ? 0.22f : 0.1f, low);'],['s > 1.5f ? 16 : 12);','s > 1.5f ? 24 : 18);'],['topTurn, topSize, 26);','topTurn, topSize, 34);']);
