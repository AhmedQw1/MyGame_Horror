import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Editor/Outside.cs',[
 ['Edges(); Town(); Gaps(); Front(); Signs();','Edges(); Town(); Gaps(); Front(); Fronts(); Signs();'],
 // A window can have somebody behind it.
 ['static void Window(Vector3 c, Vector3 outward, float w, float h, int state, Vector3 room, System.Random rnd)','static void Window(Vector3 c, Vector3 outward, float w, float h, int state, Vector3 room, System.Random rnd, string lit = null)'],
 ['float R() => (float)rnd.NextDouble(); Face(Mat("night glass"), c + outward * 0.012f, right * w, Vector3.up * h, room, 0); Beam("wall slab", c + Vector3.down','float R() => (float)rnd.NextDouble(); if (lit != null) state = 0; Face(Mat(lit ?? "night glass"), c + outward * 0.012f, right * w, Vector3.up * h, room, 0, lit != null); Beam("wall slab", c + Vector3.down'],
 ['foreach (var (y0, y1) in h > 8.5f ? new[] { (1.5f, 3.9f), (5.2f, h - 1.3f) } : new[] { (1.7f, h - 1.6f) })\n                {','int row = 0; foreach (var (y0, y1) in h > 8.5f ? new[] { (1.5f, 3.9f), (5.2f, h - 1.3f) } : new[] { (1.7f, h - 1.6f) })\n                {\n                    late.TryGetValue((seed, i, row++), out var lit);'],
 ['R() < 0.24f ? 2 : R() < 0.45f ? 1 : 0, room, rnd);\n                }','R() < 0.24f ? 2 : R() < 0.45f ? 1 : 0, room, rnd, lit);\n                }'],
]);
sub('Editor/Art.cs',[
 ['Color? glow = look != null ? look.glow : key == "VanGauge" ? new Color(0.9f, 0.75f, 0.5f) * 0.5f : null;','if (key.StartsWith("Lit_")) m.SetTexture("_EmissionMap", color); Color? glow = look != null ? look.glow : key == "VanGauge" ? new Color(0.9f, 0.75f, 0.5f) * 0.5f : key.StartsWith("Lit_") ? Color.white * 1.15f : null;'],
]);
