// finds everything in a scene that has lost its mesh or its material
import fs from 'fs'; import readline from 'readline';
const f=process.argv[2]; const rl=readline.createInterface({input:fs.createReadStream(f),crlfDelay:Infinity}); const go=new Map(), tr=new Map(); const parts=[]; let c=null; const ref=s=>(s.match(/fileID: (-?\d+)/)||[])[1];
for await(const l of rl){ const m=l.match(/^--- !u!(\d+) &(-?\d+)/); if(m){ c={type:+m[1],id:m[2],mats:0,lost:0}; if([33,23,64,137].includes(c.type)) parts.push(c); continue; } if(!c) continue; const t=l.trim();
 if(c.type===1){ if(t.startsWith('m_Name:')) go.set(c.id,{name:t.slice(8)}); if(t.startsWith('m_IsActive:')) (go.get(c.id)||{}).active=t.slice(12); }
 else if(c.type===4||c.type===224){ if(t.startsWith('m_GameObject:')) c.go=ref(t); if(t.startsWith('m_Father:')){ tr.set(c.id,{go:c.go,father:ref(t)}); } }
 else if(t.startsWith('m_GameObject:')) c.go=ref(t); else if(t.startsWith('m_Mesh:')) c.mesh=ref(t); else if(c.type===23||c.type===137){ if(t.startsWith('m_Materials:')) c.in=1; else if(c.in&&t.startsWith('- {fileID')){ c.mats++; if(ref(t)==='0') c.lost++; } else c.in=0; } }
const of=new Map(); for(const [id,t] of tr) of.set(t.go,id); const path=g=>{ let p=[], id=of.get(g); while(id&&id!=='0'){ const t=tr.get(id); if(!t) break; p.unshift(go.get(t.go)?.name); id=t.father } return p.join('/') };
let n=0; const groups=new Map(); for(const p of parts){ if((p.type===33||p.type===64)&&p.mesh==='0'||p.lost){ n++; const q=path(p.go); const leaf=q.split('/').pop(); if(process.argv[3]==='pieces'&&!/ [0-3]$/.test(leaf)) { n--; continue } const k=process.argv[3]==='pieces'?q:q.replace(/\/[^/]*$/,''); groups.set(k,(groups.get(k)||0)+1) } }
console.log('lost',n,'of',parts.length); for(const [k,v] of groups) console.log(v,k)
