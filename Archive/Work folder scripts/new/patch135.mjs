// the pieces that close open wall ends stay inside the wall wherever a room lies behind it
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Grounds.cs',[
 ['foreach (var (lo, hi) in open) if (hi - lo > 0.2f) { Face(Mat(w.look), P(end - away * 0.004f, (lo + hi) / 2, -w.way * 0.3f), Vector3.Cross((w.alongX ? Vector3.right : Vector3.forward) * away, Vector3.up) * 0.6f,',
  'foreach (var (lo, hi) in open) if (hi - lo > 0.2f)\n                {\n                    // Where a room begins behind this wall the piece ends inside the wall. Otherwise a strip of bricks stood in the corner of the room.\n                    bool room = Map.rooms.Any(r => !r.open && lo < r.y + r.h - 0.02f && hi > r.y + 0.02f && new[] { -0.15f, 0.15f }.Any(k => new[] { 0.35f, 0.6f }.Any(q => { var p = P(end + k, lo, -w.way * q); return p.x > r.x0 && p.x < r.x1 && p.z > r.z0 && p.z < r.z1; }))); float deep = room ? 0.3f : 0.6f; if (room) inside++;\n                    Face(Mat(w.look), P(end - away * 0.004f, (lo + hi) / 2, -w.way * deep / 2), Vector3.Cross((w.alongX ? Vector3.right : Vector3.forward) * away, Vector3.up) * deep,'],
 ['int led = 0, thick = 0;','int led = 0, thick = 0, inside = 0;'],
 ['" open ends closed");','" open ends closed, " + inside + " of them short because of a room");'],
]);
