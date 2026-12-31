import fs from 'fs'; const once=(f,a,b)=>{ const s=fs.readFileSync(f,'utf8'); if (s.split(a).length!==2) throw f; fs.writeFileSync(f,s.replace(a,()=>b)); };
once('monster-suit-unity.md','git remote AhmedQw1/MyGame_Horror, no commits yet; ahmed has not asked for a commit or push)','on GitHub since 2026-12-23, see [[monster-suit-github]])');
fs.appendFileSync('MEMORY.md',(fs.readFileSync('MEMORY.md','utf8').endsWith('\n')?'':'\n')+'- [Monster Suit on GitHub](monster-suit-github.md) — public repo MyGame_Horror, how to upload updates, LFS limits, licence choice, user name in FBX files\n');
