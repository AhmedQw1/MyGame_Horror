import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('Furnish.cs','P("korean_fire_extinguisher_01", -21.62f, -17.4f, 90);','P("korean_fire_extinguisher_01", -21.62f, -18.9f, 90);');
rep('Furnish.cs','Head(2, 4.35f, 0, 12.3f, 150);','Head(2, 4.95f, 0, 11.4f, 150);');
rep('Check.cs','            log.AppendLine(n + " things to use");',`            // The whole way a night takes: from the gate and the staff corridor into every room.
            foreach (var (name, at) in Map.rooms.Select(r => (r.name, r.Center)).Concat(new[] { ("the gate", new Vector3(-9, 0, -33)), ("the yard", new Vector3(-14, 0, -26)), ("the staff corridor, south end", new Vector3(-21, 0, -20)), ("the staff corridor, north end", new Vector3(-21, 0, -10)) }))
            {
                n++; var from = Map.Ground(at); if (UnityEngine.AI.NavMesh.SamplePosition(from, out var g, 2.5f, -1)) { UnityEngine.AI.NavMesh.CalculatePath(g.position, home, -1, path); if (path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete) continue; } Found("REACH", "no way from " + name + " to the hall");
            }
            log.AppendLine(n + " things to use");`);
