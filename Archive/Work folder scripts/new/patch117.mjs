import fs from 'fs';
const p='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Scripts/AutoTest.cs';
let t=fs.readFileSync(p,'utf8');const a='if (pick != null) Do(pick); else Go(at, 1.2f, false);';if(t.split(a).length!==2)throw 1;
t=t.replace(a,()=>'if (pick == null && me.Big == null && me.Pocket >= 4 && Map.Far(at, me.transform.position) < 2f && o is LostOrder or SewOrder) { c.drop = Time.frameCount % 40 == 0; if (c.drop) Log("puts down " + me.Spare.name + ", pockets are full"); return; } '+a);
t=t.replace('&& o is LostOrder or SewOrder)','&& (o is LostOrder || o is SewOrder))');fs.writeFileSync(p,t);
