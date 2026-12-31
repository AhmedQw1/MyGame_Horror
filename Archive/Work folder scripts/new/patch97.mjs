import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/';
// The shader waits here until no Unity of mine has the project open.
let f=S+'proj/Assets/MonsterSuit/Shaders/Road.shader',t=fs.readFileSync(f,'utf8');const r=(a,b)=>{if(t.split(a).length!==2)throw 'x '+a;t=t.replace(a,b)};
r('lerp(lerp(smooth_, 0.34, damp), 0.93, pool)','lerp(lerp(smooth_, 0.2, damp), 0.93, pool)');
r('max(pool * 0.97, damp * 0.6)','max(pool * 0.97, damp * 0.25)');
r('s.specular = 0.04 * (1 - 0.82 * rim);','s.specular = 0.04 * (1 - 0.82 * rim) * (1 - 0.6 * damp * (1 - pool) * (1 - road)); /* damp gravel is dark, it does not shine against the moon */');
fs.writeFileSync(S+'after21/Road.shader',t);
f=S+'st2/Assets/MonsterSuit/Editor/Furnish.Show.cs';t=fs.readFileSync(f,'utf8');
// The far rack held nothing at all: two forgotten coats and the empty hangers of the others.
const a='foreach (var s in new[] { -1.35f, 1.35f }) Solid("Rack"';if(t.split(a).length!==2)throw 'rack';
t=t.replace(a,'if (z > 21) { foreach (int k in x < 5 ? new[] { 1, 6 } : new[] { 2, 7 }) Coat(cloths[(k * 3 + (int)z) % 5], V(x - 1.1f + k * 0.27f, 1.8f, z), 90 + D(-16, 16), D(0.85f, 1.05f), k == 6); foreach (int k in new[] { 0, 3, 4, 5 }) { var h = V(x - 1.02f + k * 0.29f + D(-0.05f, 0.05f), 1.8f, z); var q = Quaternion.Euler(0, 90 + D(-24, 24), 0); Tube("steel", new[] { h + V(0, 0.022f, 0), h + q * V(0.024f, 0.004f, 0), h + V(0, -0.05f, 0) }, 0.0025f, 5, 0.02f, 0); Tube("board", new[] { h + q * V(-0.2f, -0.13f, 0), h + V(0, -0.055f, 0), h + q * V(0.2f, -0.13f, 0) }, 0.008f, 6, 0.04f); } } '+a);
fs.writeFileSync(f,t);
