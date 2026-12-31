import fs from 'fs';
const f='st2/Assets/MonsterSuit/Editor/Check.cs'; let t=fs.readFileSync(f,'utf8'); const a='("^FLOAT .* lost float", "it hangs in the trees, that is the joke"),'; if(t.split(a).length!==2) throw 'check'; t=t.replace(a,()=>a+' ("^CUT .*Works/Blinking head/Lid", "eyelids lie on their head"),'); fs.writeFileSync(f,t);
