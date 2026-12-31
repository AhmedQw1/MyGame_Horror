import fs from 'fs';
const P=(f,...rs)=>{ let t=fs.readFileSync(f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+': '+a.slice(0,80); t=t.replace(a,()=>b); } fs.writeFileSync(f,t); };
P('st2/Assets/MonsterSuit/Editor/Grounds.cs',['(0.58f, 10, 1.45f), (0.32f, 5, 1.6f) })','(0.58f, 10, 1.45f), (0.32f, 5, 1.6f), (0.89f, 18, 1.2f), (0.69f, 13, 1.25f), (0.45f, 8, 1.15f) })']);
P('st2/Assets/MonsterSuit/Editor/Furnish.Show.cs',['Solid("Belt", V(17.3f, 0.68f, 13.72f), V(8.1f, 1.36f, 0.9f));','Solid("Belt", V(17.3f, 0.68f, 13.72f), V(8.1f, 1.36f, 0.9f)); Tubes(19.75f, 2.95f, 14.3f, false, 3.4f, false, 0.06f, Lamp.Kind.Main, 5.5f);']);
