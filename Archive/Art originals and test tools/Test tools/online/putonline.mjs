// node putonline.mjs [go]: puts the online co-op game at the usual place. The game from before is renamed and kept.
import fs from 'fs'; const B='C:/Users/build/My project/Builds', S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/game', D=B+'/Monster Suit', O=B+'/Backup game before online co-op 2026-12-23', T=B+'/Monster Suit new', go=process.argv[2]==='go';
const walk=(d,b=d,o=[])=>{ for (const e of fs.readdirSync(d,{withFileTypes:true})) { if (e.name.includes('DontShipIt')) continue; const p=d+'/'+e.name; if (e.isDirectory()) walk(p,b,o); else o.push(p.slice(b.length+1)); } return o; };
const a=walk(D), n=walk(S); console.log('there now', a.length, 'files; new', n.length, 'files; only in the old one:', a.filter(x=>!n.includes(x)).slice(0,20).join(', ')||'nothing');
if (fs.existsSync(O)||fs.existsSync(T)) { console.log('a backup or a half copy is there already, stopping'); process.exit(1); } if (!go) process.exit(0);
fs.cpSync(S,T,{recursive:true,filter:s=>!s.includes('DontShipIt')}); if (n.some(x=>!fs.existsSync(T+'/'+x)||fs.statSync(T+'/'+x).size!==fs.statSync(S+'/'+x).size)) { console.log('the copy is not complete, stopping'); process.exit(1); }
fs.renameSync(D,O); fs.renameSync(T,D); console.log('done', walk(D).length, 'files');
