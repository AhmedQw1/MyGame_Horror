import fs from 'fs';import {execFileSync as x} from 'child_process';
let h=fs.readFileSync('page/index.html','utf8');const W=process.cwd().replace(/\\/g,'/');const B='C:/Program Files/Blender Foundation/Blender 5.3/blender.exe';
h=h.replace("'New: rain falls inside the tunnel.',","");
const pairs=[...h.matchAll(/^\['[^']+',\['(\w+)','(\w+)'\]/gm)].map(m=>[m[1],m[2]]);const go=(o,n,l)=>x(B,['-b','--factory-startup','-P','gate/sheet.py','--',`${W}/page/b/${o}.jpg`,String(n),...l.map(k=>`${W}/page/b/${k}.jpg`)]);
pairs.forEach((p,i)=>go('w'+i,2,p));go('drive',3,Array.from({length:26},(_,i)=>`R${1015+i*35}f`));
h=h.replace(/\$\{w\[1\]\.map\(p=>.*?\)\.join\(''\)\}/,'<img loading="lazy" src="b/w${i}.jpg" alt="${w[0]}, before">').replace('W.map(w=>','W.map((w,i)=>').replace("grid-template-columns:repeat(2,minmax(0,1fr));gap:8px;align-content:start}","align-content:start}").replace('<div class="strip" id="strip"></div>','<img loading="lazy" src="b/drive.jpg" alt="26 pictures of the drive, in order">').replace(/document\.getElementById\('strip'\).*\n/,'').replace(/^const s=n.*\n/m,'').replace(/^\.strip.*\n/m,'');
fs.writeFileSync('page/index.html',h);console.log(pairs.length)
