import fs from 'fs';
const f='st2/Assets/MonsterSuit/Scripts/AutoTest.cs'; let t=fs.readFileSync(f,'utf8'); const R=(a,b)=>{ if(t.split(a).length!==2) throw a.slice(0,70); t=t.replace(a,()=>b); };
R('var best = p; float far = float.MaxValue; for (int i = 0; i < 12; i++) { var at = Map.Ground(p + Quaternion.Euler(0, i * 30 + 7, 0) * Vector3.forward * 0.8f);','var best = p; float far = float.MaxValue; foreach (float r in new[] { 0.8f, 1.15f, 1.5f }) { if (far < float.MaxValue) break; for (int i = 0; i < 16; i++) { var at = Map.Ground(p + Quaternion.Euler(0, i * 22.5f + 7, 0) * Vector3.forward * r);');
R('if (d < far) { far = d; best = hit.position; } } return best;','if (d < far) { far = d; best = hit.position; } } } return best;');
R('bool close = flat.magnitude < 1.35f && up < 2.4f;','bool close = (flat.magnitude < 1.35f || Vector3.Distance(me.transform.position, standAt) < 0.35f) && up < 2.4f;');
fs.writeFileSync(f,t);
