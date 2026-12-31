import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Scripts/AutoTest.Roam.cs',[['var way = w.gone.GroupBy(q => Vector3Int.RoundToInt(q.at / 3f)).ToList(); Say("GONE " + way.Count + " places where you leave the map"); foreach (var q in way.OrderByDescending','var exits = w.gone.GroupBy(q => Vector3Int.RoundToInt(q.at / 3f)).ToList(); Say("GONE " + exits.Count + " places where you leave the map"); foreach (var q in exits.OrderByDescending']]);
sub('Editor/Floors.cs',[
 ['var spot = new Vector3[n];','var spot = new Vector3[n]; var under = new string[n];'],
 ['if (float.IsNaN(top) || y > top) top = y; } stand[i] = top;','if (float.IsNaN(top) || y > top) { top = y; under[i] = hits[k].collider.name; } } stand[i] = top;'],
 // Only where people can walk: not behind the fences, and not on top of furniture, which has a plain box around it.
 ['if (!float.IsNaN(stand[i]) && !float.IsNaN(low) && Mathf.Abs(low - stand[i]) > 0.05f && float.IsNaN(high)) { if (!wrong.TryGetValue(name, out var w)) wrong[name] = w = new List<(float, Vector3)>();',
  'if (!float.IsNaN(stand[i]) && !float.IsNaN(low) && Mathf.Abs(low - stand[i]) > 0.05f && float.IsNaN(high) && (r != null && !r.open || p.x > -46.6f && p.x < 53.6f && p.z > 3f && p.z < 59f || p.z < 2f && p.x > -40.6f && p.x < -25.2f)) { string key = name + ", on " + under[i]; if (!wrong.TryGetValue(key, out var w)) wrong[key] = w = new List<(float, Vector3)>();'],
 ['string path = Art.Root + "/Resources/Maps/" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " floor.bytes";','string path = Art.Root + "/Resources/Maps/" + Path.GetFileNameWithoutExtension(Factory.ScenePath) + " floor.bytes";'],
]);
sub('Editor/Check.cs',[['Floating(); Resting();','Head("is made of a look nobody has described"); foreach (var k in Art.unknown) Found("LOOK", k + " is one flat color"); Floating(); Resting();']]);
