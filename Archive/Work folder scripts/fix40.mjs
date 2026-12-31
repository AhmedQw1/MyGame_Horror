import fs from 'fs'; let F='art2/person_gear.py',s=fs.readFileSync(F,'utf8');
const r=(a,b)=>{if(s.split(a).length!==2) console.log('!!',a); s=s.replace(a,b)};
r('abs(m.x) < .27','abs(m.x) < .3'); r('for h, t in ((-.032, .001), (-.03, .0055), (0, .007), (.03, .0055), (.032, .001)):\n        for i in range(n): a = i / n * math.tau; ee','for h, t in ((-.036, .001), (-.033, .011), (0, .0165), (.034, .0175), (.037, .002)):\n        for i in range(n): a = i / n * math.tau; ee');
fs.writeFileSync(F,s);
