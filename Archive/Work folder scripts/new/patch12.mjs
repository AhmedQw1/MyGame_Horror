import fs from 'fs';
const f='st2/Assets/MonsterSuit/Scripts/AutoTest.cs'; let t=fs.readFileSync(f,'utf8'); const R=(a,b)=>{ if(t.split(a).length!==2) throw a.slice(0,80); t=t.replace(a,()=>b); };
R('if (it == null) return; if (use != it) { use = it; useSince = Time.time; } var flat','if (it == null) return; if (use != it) { use = it; useSince = Time.time; standFor = Vector3.positiveInfinity; } if (!(Vector3.Distance(standFor, it.Point) < 0.6f)) { standFor = it.Point; standAt = Beside(it.Point); } var flat');
R('if (!close) { Go(it.Point, 0.4f, false);','if (!close) { Go(standAt, 0.3f, false);');
R('        /// <summary>Hold the key, and let go for a moment after every use, like a person.</summary>',`        Vector3 standFor, standAt;
        /// <summary>One place to stand next to a thing. Without it he can not decide between two ways round a rack that are equally long.</summary>
        Vector3 Beside(Vector3 p)
        {
            var best = p; float far = float.MaxValue; for (int i = 0; i < 12; i++) { var at = Map.Ground(p + Quaternion.Euler(0, i * 30 + 7, 0) * Vector3.forward * 0.8f); if (!NavMesh.SamplePosition(at, out var hit, 0.3f, NavMesh.AllAreas)) continue; var eye = hit.position + Vector3.up * 1.6f; if (Mathf.Abs(hit.position.y - Map.Ground(p).y) > 0.5f || Physics.Raycast(eye, p - eye, Vector3.Distance(eye, p) - 0.25f, 1, QueryTriggerInteraction.Ignore)) continue; float d = Map.Far(me.transform.position, hit.position) + i * 0.01f; if (d < far) { far = d; best = hit.position; } } return best;
        }
        /// <summary>Hold the key, and let go for a moment after every use, like a person.</summary>`);
// every long frame, with the time, so the line before it in the log tells the cause
const u=t.match(/static Interactable JobOf\(WorkOrder o, int id\)/); if(!u) throw 'u';
fs.writeFileSync(f,t);
