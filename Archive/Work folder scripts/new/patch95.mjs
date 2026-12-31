import fs from 'fs';
const f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Scripts/AutoTest.Roam.cs';let t=fs.readFileSync(f,'utf8');
const a='            // Nobody and nothing that moves may stand in the way.';if(t.split(a).length!==2)throw 'x';
t=t.replace(a,'            // The street has its floor and its borders only while the outside is switched on, which it always is for somebody standing there.\n            if (Arrival.Instance != null) Arrival.Instance.enabled = false; OpenAir.Show(true); yield return null; yield return null;\n'+a);fs.writeFileSync(f,t);
