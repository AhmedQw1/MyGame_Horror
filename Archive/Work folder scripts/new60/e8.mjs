import fs from 'fs'
const d='st2/Assets/MonsterSuit/Scripts/'; let t=fs.readFileSync(d+'FactoryMap.cs','utf8'); const i=t.indexOf('    /// <summary>The factory map on the wall'); 
fs.writeFileSync(d+'WallMap.cs','using UnityEngine;\nusing UnityEngine.UIElements;\n\nnamespace MonsterSuit\n{\n'+t.slice(i)); fs.writeFileSync(d+'FactoryMap.cs',t.slice(0,i).trimEnd()+'\n}\n')
const w='st2/Assets/MonsterSuit/Editor/Works.cs'; t=fs.readFileSync(w,'utf8'); if(!t.includes('new Vector3(-21.86f, 2.02f, -2.55f)')) throw 1; fs.writeFileSync(w,t.replace('new Vector3(-21.86f, 2.02f, -2.55f)','new Vector3(-21.82f, 2.02f, -2.55f)'))
