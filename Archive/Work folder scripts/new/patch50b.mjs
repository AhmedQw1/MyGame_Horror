import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Editor/Shell.Show.cs',[
 ['while (Slide.At(end, out _).z < Slide.Mouth + 0.12f) end += 0.05f;','while (Slide.At(end, out _).z < Slide.Mouth - 0.5f) end += 0.05f;'],
 ['ring.Add(Slide.At(end, out _) + Vector3.up * (Slide.Radius - 0.06f)); Gut("redpaint", ring, Slide.Radius, 18);','ring.Add(V(0, -2.04f, 37.95f)); ring.Add(V(0, -2.04f, 38.24f)); Gut("redpaint", ring, Slide.Radius, 18); // the last two rings fill the round hole in the wall, or there is a gap above the pipe'],
 ['float r = radius * (i % 2 == 0 ? 1f : 0.955f);','float r = radius * (i % 2 == 0 || i >= path.Count - 2 ? 1f : 0.955f);'],
]);
