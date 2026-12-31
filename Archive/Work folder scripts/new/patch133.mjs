// the pieces that keep the moon out of the walls now reach from the ground to the roof; behind the building the ground lies higher and they ended below it
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Grounds.cs',[
 ['if (y0 < 0.2f && !holes.Any(g => Mathf.Abs(g.at - c) < g.w / 2)) Beam(look, P(c, y0 + 0.35f, -0.2f), Size(w, 1.5f, 0.05f), null, 3, room);',
  'if (!holes.Any(g => Mathf.Abs(g.at - c) < g.w / 2)) { float foot = y0 < 1.2f ? y0 - 0.4f : y0, head = y1 - 0.06f; Beam(look, P(c, (foot + head) / 2, -0.2f), Size(w, head - foot, 0.05f), null, 3, room); }'],
 ['a bright line along its foot. This piece only','a bright line along its foot and up its corners. This piece only'],
]);
