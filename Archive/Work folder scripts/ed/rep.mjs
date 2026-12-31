import fs from 'fs';
export const dir='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
export function edit(file,pairs){let p=dir+file,s=fs.readFileSync(p,'utf8');const crlf=s.includes('\r\n');if(crlf)s=s.replace(/\r\n/g,'\n');let bad=0;for(const [a,b,all] of pairs){const n=s.split(a).length-1;if(n===0||(n>1&&!all)){console.log(file,'MISS',n,JSON.stringify(a.slice(0,110)));bad++;continue}s=s.split(a).join(b)}if(crlf)s=s.replace(/\n/g,'\r\n');fs.writeFileSync(p,s);console.log(file,pairs.length-bad+'/'+pairs.length)}
