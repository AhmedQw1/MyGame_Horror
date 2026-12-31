import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('st2/Assets/MonsterSuit/Editor/Art.cs',[
 ['return r == null ? 1u : r.open ? Map.Layer(room) | Map.Outdoors : Map.Layer(room); }','return r == null ? Map.Outdoors : r.open ? Map.Layer(room) | Map.Outdoors : Map.Layer(room); }'],
 ['Layers(q.a) | Layers(q.b) : Map.Layer(r != null ? r.index : 0) };','Layers(q.a) | Layers(q.b) : Layers(r != null ? r.index : 0) };'],
]);
sub('st2/Assets/MonsterSuit/Editor/Factory.cs',[['var moon = new Vector3(0.334f, 0.454f, 0.826f).normalized;','var moon = new Vector3(0.498f, 0.454f, 0.739f).normalized;']]);
