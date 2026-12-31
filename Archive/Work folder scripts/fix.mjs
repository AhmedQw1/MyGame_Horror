import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',M=S+'proj/Assets/MonsterSuit/Scripts/';
let c;for(const l of fs.readFileSync('C:/Users/build/.claude/projects/C--Windows-System32/4623d77b-0b24-4f88-ae1d-dec13fc4b8b0.jsonl','utf8').split('\n')){if(!l.includes('GameDirector.cs')||!l.includes('ServerSkipTo'))continue;for(const b of JSON.parse(l).message?.content||[])if(b.type==='tool_use'&&b.name==='Write'&&b.input.file_path?.endsWith('GameDirector.cs'))c=b.input.content}
if(!c)throw 'not found';
fs.writeFileSync(M+'GameDirector.cs',c.replace("        protected override void OnNetworkPostSpawn() { }\n\n",""));
let s=fs.readFileSync(S+'small.mjs','utf8');
const i=s.indexOf("ed('Scripts/GameHud.cs'"),a=s.indexOf("const ed="),b=s.indexOf("ed('Scripts/Interactable.cs'");
s="import fs from 'fs';\n"+s.slice(s.indexOf("const M="),s.indexOf("const H="))+s.slice(a,b)+s.slice(i).replace('["\\"   |   Jars out','["/4   |   Jars out').replace('`"   |   Jars out','`/4   |   Jars out');
fs.writeFileSync(S+'hud.mjs',s);
