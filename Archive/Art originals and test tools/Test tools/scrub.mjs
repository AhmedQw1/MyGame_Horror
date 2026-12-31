// node scrub.mjs <folder> [go]: replaces the Windows user name inside the FBX files by a word of the same length. Nothing else in the file moves.
import fs from 'fs'; const go=process.argv[3]==='go'; let n=0, hits=0; const from=Buffer.from('\\Users\\build\\','latin1'), to=Buffer.from('\\Users\\build\\','latin1');
for (const e of fs.readdirSync(process.argv[2],{recursive:true})) { if (!e.toLowerCase().endsWith('.fbx')) continue; const f=process.argv[2]+'/'+e, b=fs.readFileSync(f); let i=0, k=0; while ((i=b.indexOf(from,i))>=0) { to.copy(b,i); k++; i+=from.length; } if (!k) continue; if (b.includes('build')) console.log('still there', e); n++; hits+=k; if (go) fs.writeFileSync(f,b); }
console.log(n,'files',hits,'places',go?'changed':'would change');
