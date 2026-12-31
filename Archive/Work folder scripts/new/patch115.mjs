import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',R=S+'st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(R+'Editor/Furnish.Show.cs',[['Solid("Seats", V(s * 3.6f, 0.5f, z - 0.04f), V(5.1f, 1f, 0.55f));','{ Solid("Seats", V(s * 3.6f, 0.255f, z + 0.08f), V(5.1f, 0.51f, 0.31f)); Solid("Seats", V(s * 3.6f, 0.575f, z - 0.195f), V(5.1f, 1.15f, 0.24f)); } // the cushions and the backs, so that things lie on a cushion']]);
ed(R+'Editor/Works.Quests.cs',[['(3.17f, 0.48f, 35.15f)','(1.47f, 0.51f, 35.36f)']]);
