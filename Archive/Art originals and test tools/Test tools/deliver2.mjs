// node deliver2.mjs [go]: brings the arrival by car into the real project. Without "go" it only says what it would do. Keeps a full copy of the version before.
import fs from 'fs'; import path from 'path';
const P='C:/Users/build/My project', S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad', A=P+'/Assets/MonsterSuit', N=S+'/proj/Assets/MonsterSuit', K=P+'/Builds/Backup before arrival by car 2026-12-23', go=process.argv[2]==='go';
if (fs.existsSync(K)) { console.log('backup is there already, stopping'); process.exit(1); }
const walk=(d,b=d,o=[])=>{ for (const e of fs.readdirSync(d,{withFileTypes:true})) { const p=d+'/'+e.name; if (e.isDirectory()) walk(p,b,o); else o.push(p.slice(b.length+1)); } return o; };
const last=fs.statSync(A+'/Settings/Look Ultra.asset').mtimeMs+90000; const hand=walk(P+'/Assets').filter(f=>fs.statSync(P+'/Assets/'+f).mtimeMs>last);
if (hand.length) { console.log('changed since the last delivery, look first:\n'+hand.slice(0,20).join('\n')); process.exit(1); } console.log('nothing was changed by hand since the last delivery');
const skip=/^(Editor\/(Check|Levels|HandLook|Where|Lands|Near|RoadLook)\.cs|Art\/Decals\/Headlight_(cookie|beam|wide)\.png)/;
const mine=walk(N).filter(f=>!skip.test(f)), theirs=new Set(walk(A)); const fresh=[], changed=[];
for (const f of mine) { if (!theirs.has(f)) { fresh.push(f); continue; } const a=fs.statSync(N+'/'+f), b=fs.statSync(A+'/'+f); if (a.size!==b.size || !fs.readFileSync(N+'/'+f).equals(fs.readFileSync(A+'/'+f))) changed.push(f); }
const have=new Set(mine); console.log('new', fresh.length, 'changed', changed.length, 'only in the real project:', [...theirs].filter(f=>!have.has(f)).slice(0,20));
if (!go) { console.log(fresh.filter(f=>!f.endsWith('.meta')).slice(0,90).join('\n')); process.exit(0); }
fs.cpSync(A,K+'/MonsterSuit',{recursive:true}); if (walk(K+'/MonsterSuit').length!==theirs.size) { console.log('the backup is not complete, stopping'); process.exit(1); } console.log('backup', theirs.size, 'files');
for (const f of [...fresh,...changed]) { fs.mkdirSync(path.dirname(A+'/'+f),{recursive:true}); fs.copyFileSync(N+'/'+f,A+'/'+f); } console.log('brought over');
const Z=P+'/ArtSource/Costume Works/car and road'; fs.mkdirSync(Z,{recursive:true}); for (const f of ['van/van.py','van/round.py','snd/car.py','snd/mixcar.py','road/signs.mjs','road/tree.py','road/plants.py','road/alpha.py','road/alpha.mjs']) if (!fs.existsSync(Z+'/'+path.basename(f))) fs.copyFileSync(S+'/'+f,Z+'/'+path.basename(f)); console.log(fs.readdirSync(Z).join(' '));
