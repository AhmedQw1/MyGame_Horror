import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('Furnish.cs','P("drill_press_01", 11.3f, -19.6f, 270, 0.9f); Small("bench_vice_01", 11.3f, 0.9f, -18.9f, 270);','P("drill_press_01", 11.3f, -20.05f, 270, 0.9f); Small("bench_vice_01", 11.3f, 0.9f, -18.66f, 270);');
rep('Works.cs','(11.35f, 0.9f, -20f), (-19.9f, 0f, 8.3f)','(11.2f, 0.9f, -19.02f), (-19.9f, 0f, 8.3f)');
rep('Works.cs','(11.35f, 0.9f, -19.4f)','(11.3f, 0.9f, -19.46f)');
rep('Check.cs','{ n++; Try(t.name, t.position + Vector3.up * 0.06f, Interactable.Range, null); }',`{
                n++; var at = t.position + Vector3.up * 0.06f; int was = bad; Try(t.name, at, Interactable.Range, null); if (bad != was) continue;
                // An item needs room to lie there, and has to be seen from the nearest place to stand.
                foreach (var h in Physics.OverlapSphere(t.position + Vector3.up * 0.17f, 0.11f, 1, QueryTriggerInteraction.Ignore)) { Found("REACH", "no room for an item: " + t.name + " at " + N(at) + ", in " + h.name); break; }
                if (UnityEngine.AI.NavMesh.SamplePosition(Map.Ground(at), out var near, 2f, -1)) { var eye = near.position + Vector3.up * 1.6f; foreach (var h in Physics.RaycastAll(eye, (at - eye).normalized, Vector3.Distance(eye, at) - 0.12f, 1, QueryTriggerInteraction.Ignore)) if (Vector3.Distance(h.point, at) > 0.3f) { Found("REACH", "hidden from the nearest place to stand: " + t.name + " at " + N(at) + ", behind " + h.collider.name); break; } }
            }`);
