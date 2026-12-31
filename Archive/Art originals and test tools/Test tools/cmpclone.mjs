// node cmpclone.mjs <clone> <project>: every file Git tracks must be the same in both. Text files may differ in line endings only.
import fs from 'fs'; import {execFileSync} from 'child_process'; const [C,P]=process.argv.slice(2);
const files=execFileSync('git',['-C',C,'ls-files','-z'],{maxBuffer:1e8}).toString().split('\0').filter(Boolean); let same=0, eol=0, bad=[], ptr=[];
for (const f of files) { const a=fs.readFileSync(C+'/'+f); if (a.length<300&&a.toString('latin1').startsWith('version https://git-lfs')) ptr.push(f); if (!fs.existsSync(P+'/'+f)) { bad.push('missing '+f); continue; } const b=fs.readFileSync(P+'/'+f); if (a.equals(b)) same++; else if (!a.includes(0)&&!b.includes(0)&&a.toString('latin1').replace(/\r\n/g,'\n')===b.toString('latin1').replace(/\r\n/g,'\n')) eol++; else bad.push(f); }
console.log(files.length,'files, identical',same,', only line endings',eol,', placeholders',ptr.length,', DIFFERENT',bad.length,bad.slice(0,10));
