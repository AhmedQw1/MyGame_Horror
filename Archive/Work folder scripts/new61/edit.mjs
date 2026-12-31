import fs from 'fs';
const D='../proj/Assets/MonsterSuit/Scripts/';
export function edit(file,pairs){const p=D+file;let s=fs.readFileSync(p,'utf8');const crlf=s.includes('\r\n');s=s.replace(/\r\n/g,'\n');pairs.forEach(([a,b],i)=>{const n=s.split(a).length-1;if(n!==1)throw new Error(file+' edit '+i+' found '+n+' times: '+a.slice(0,80));s=s.replace(a,()=>b)});fs.writeFileSync(p,crlf?s.replace(/\n/g,'\r\n'):s);console.log(file,pairs.length)}
