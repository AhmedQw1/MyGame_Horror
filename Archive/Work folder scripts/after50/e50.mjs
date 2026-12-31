import fs from 'fs'
let f='st2/Assets/MonsterSuit/Editor/Outside.Graves.cs',t=fs.readFileSync(f,'utf8'); if(!t.includes('V(0.7f, 0.32f, 3.3f)')) throw 1; t=t.replace('V(0.7f, 0.32f, 3.3f)','V(0.7f, 0.32f, 3.7f)'); fs.writeFileSync(f,t)
f='st2/Assets/MonsterSuit/Editor/Check.cs'; t=fs.readFileSync(f,'utf8'); if(!t.includes('rust sheet')) throw 2; t=t.replace(/rust sheet/g,'rust( sheet)?'); fs.writeFileSync(f,t); console.log(t.match(/rust\( sheet\)\?/g).length)
