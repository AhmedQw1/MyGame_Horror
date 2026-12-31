import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Floors.cs',[['new Regex("^(cloth|felt|','new Regex("^(carpet|cloth|felt|'],
['if (spot[i] == default) continue; var p = spot[i]; var r = room[i];','if (spot[i] == default) continue; var p = spot[i]; var r = room[i]; bool air = r != null && Mathf.Abs(p.y - (r.y < -1.5f ? -2.4f : r.y < 2.6f ? 1.2f : 4.6f)) > 1f; /* high up in a tall room, nobody walks there */'],
['q[(int)A]++;','if (!air) q[(int)A]++;']]);
ed(E+'Furnish.Show.cs',[
['Reel(V(-14.7f, y + h, z + o), 0.15f,','Reel(V(-14.685f, y + h, z + o), 0.115f,'],
['Reel(V(4.7f, y + h, 25.2f + o), 0.15f,','Reel(V(4.685f, y + h, 25.2f + o), 0.115f,'],
['Tin(V(4.675f + (tin % 3) * 0.005f,','Tin(V(4.67f + (tin % 3) * 0.004f,'],['* 0.006f), 0.14f, tin)','* 0.006f), 0.115f, tin)']]);
