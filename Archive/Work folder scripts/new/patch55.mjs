import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Editor/Furnish.Show.cs',[
 ['(-11.88f, 33.95f, 0f), (-11.88f, 39.4f, 0.4f), (11.88f, 32.9f, 0f), (11.88f, 35.0f, 0f), (11.88f, 39.4f, 0f)','(-11.848f, 33.95f, 0f), (-11.848f, 39.4f, 0.4f), (11.848f, 32.9f, 0f), (11.848f, 35.0f, 0f), (11.848f, 39.4f, 0f)'],
 ['Sconce(s * 11.88f, 3.1f, 43.4f,','Sconce(s * 11.848f, 3.1f, 43.8f,'],['Sconce(s * 11.88f, 3.1f, 48.1f,','Sconce(s * 11.848f, 3.1f, 48.1f,'],
]);
sub('Editor/Furnish.Cellar.cs',[['V(x, t - 0.01f, z), V(x, top - 0.02f, z)); if (up[i] > 0.15f) Rope(0.011f, V(x, b + 0.01f, z), V(x, y + 0.02f, z)); Rope(0.011f, V(x + 0.02f, top - 0.02f, z - 0.3f), V(x + 0.02f, y + 0.02f, z - 0.3f));','V(x, t - 0.01f, z), V(x, top + 0.01f, z)); if (up[i] > 0.15f) Rope(0.011f, V(x, b + 0.01f, z), V(x, y - 0.01f, z)); Rope(0.011f, V(x + 0.02f, top + 0.01f, z - 0.3f), V(x + 0.02f, y - 0.01f, z - 0.3f));']]);
sub('Editor/Floors.cs',[
 ['string key = name + ", on " + under[i];','string key = name + ", on " + under[i] + ", " + a + (low > stand[i] ? " above" : " below");'],
 ['found("STAND", w.Value.Count + " spots in " + w.Key + ", most " + worst.Item1.ToString("0.00") + " m at " + worst.Item2.ToString("0.00")); }','found("STAND", w.Value.Count + " spots in " + w.Key + ", most " + worst.Item1.ToString("0.00") + " m at " + worst.Item2.ToString("0.00") + " x " + w.Value.Min(q => q.Item2.x).ToString("0.0") + ".." + w.Value.Max(q => q.Item2.x).ToString("0.0") + " z " + w.Value.Min(q => q.Item2.z).ToString("0.0") + ".." + w.Value.Max(q => q.Item2.z).ToString("0.0")); }'],
]);
