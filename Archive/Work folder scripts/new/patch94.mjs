import fs from 'fs';
const f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Editor/Check.cs';let t=fs.readFileSync(f,'utf8');
const a='("^WALL .*Time clock body", "let into the wall"),';if(t.split(a).length!==2)throw 'x';
t=t.replace(a,a+' ("^STAND .* on (Bricks|Coal), .* most -?0\\\\.1\\\\d m", "loose pieces with gaps between them, a foot sinks in a little"),');fs.writeFileSync(f,t);
