// Names that differ only by big and small letters share one file on Windows: looks against props, signs and characters, and every key the map code asks for.
import fs from 'fs'; import path from 'path';
const P='proj/Assets/MonsterSuit/', src='st2/Assets/MonsterSuit/Editor/'; const art=fs.readFileSync(src+'Art.cs','utf8');
const keys=new Map(); const add=(k,w)=>{const l=k.toLowerCase(); if(!keys.has(l))keys.set(l,new Map()); keys.get(l).set(k,(keys.get(l).get(k)||new Set()).add(w))};
for(const m of art.matchAll(/\{ "([^"]+)", (?:new Look|T\(|C\(|G\()/g)) add(m[1],'look');
for(const d of ['Props','Signs','Characters','Decals','Film']) for(const f of fs.readdirSync(P+'Art/'+d)){ if(f.endsWith('.meta'))continue; const n=f.match(/^(.*)_color\.(jpg|png)$/); if(n) add(n[1],d); }
for(const f of fs.readdirSync(P+'Materials')) if(f.endsWith('.mat')) add(f.slice(0,-4),'material file');
let bad=0; for(const [l,v] of keys) if(v.size>1){ bad++; console.log([...v].map(([k,w])=>k+' ('+[...w].join(', ')+')').join('  <->  ')); } console.log(bad+' names that differ only by letter size, of '+keys.size);
