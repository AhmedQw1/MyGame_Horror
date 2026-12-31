import fs from 'fs'; const f='after50/page50.json', c=JSON.parse(fs.readFileSync(f,'utf8')); const g=c.sections[0];
if(!g.one.some(o=>o[0]=='drive')) g.one.push(['drive','at_866_p0','Coming up the street in the van'],['drive','at_886_p0','The headlights on the gate, with the doors open']);
const m=c.sections[2]; if(!m.one.some(o=>o[0]=='drive')) m.one.push(['drive','at_212_p0','Merry through the windscreen'],['r','m_phone','The phone booth']);
fs.writeFileSync(f,JSON.stringify(c,null,1));
