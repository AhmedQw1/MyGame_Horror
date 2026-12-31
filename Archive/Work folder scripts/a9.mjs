import fs from 'fs';let p,f;const open=n=>{f='proj/Assets/MonsterSuit/'+n;p=fs.readFileSync(f,'utf8')},save=()=>fs.writeFileSync(f,p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
open('Scripts/PlayerAvatar.cs');
r('                if (d > best || (to','                if (d > Range) continue;\n                // A door or a job wins over a friend\'s zipper when both are close.\n                if (it is PlayerAvatar friend && !friend.Caught.Value) d += 1.1f;\n                if (d >= best || (to');
r('            float best = Range;\n            foreach (var it in Everything)','            float best = Range + 1.2f;\n            foreach (var it in Everything)');save();
open('Scripts/GameDirector.cs');r('new Color(0.03f, 0.036f, 0.055f)','new Color(0.05f, 0.06f, 0.09f)');r('ambient *= 0.45f','ambient *= 0.7f');save();
