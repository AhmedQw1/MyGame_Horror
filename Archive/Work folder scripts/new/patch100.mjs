import fs from 'fs';
const f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Scripts/Arrival.cs';let t=fs.readFileSync(f,'utf8');
const a='if (door.Locked.Value) { if (Read.Value &&';if(t.split(a).length!==2)throw 'x';
t=t.replace(a,`// The path through the forest leads in too, and there is no way back over the bank. Without this, somebody who took it alone and without a suit stood in the factory for good.
                if (door.Locked.Value && inn == need && need > 0) { Geared.Value = 15; Read.Value = true; Active.Value = false; Done.Value = true; Go(Trip.Done); return; }
                `+a);fs.writeFileSync(f,t);
