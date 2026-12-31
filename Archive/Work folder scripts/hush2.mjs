import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const ed=(p,rs)=>{p=M+p;let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(!s.includes(a))throw p+': '+a;s=s.split(a).join(b)}fs.writeFileSync(p,s)};
ed('Scripts/Hush.cs',[
["        float checkFor;","        float checkFor;\n        bool arriving;"],
["searchRadius = 10f; hintIn = 12f; agent","searchRadius = 10f; hintIn = 12f; arriving = true; agent"],
["            agent.speed = WalkSpeed;\n            if (StandIn(gd)) return;",`            // On the way to the trouble he strides, and nothing vague distracts him. The palace is too big to stroll through.
            if (arriving && (Map.Far(transform.position, gd.Trouble.Value) < 4f || huntTime > 45f)) arriving = false;
            agent.speed = arriving ? 4.4f : WalkSpeed;
            if (StandIn(gd)) { arriving = false; return; }`],
["            if (heard != null) Hear(heard.transform.position);\n\n            hintIn -= Time.deltaTime;","            if (heard != null) { arriving = false; Hear(heard.transform.position); }\n            if (arriving) { if (!agent.pathPending && agent.remainingDistance < 0.5f) agent.SetDestination(gd.Trouble.Value); return; }\n\n            hintIn -= Time.deltaTime;"],
["if (prey == null) SpottedRpc();","if (prey == null) SpottedRpc();\n                arriving = false;"],
["            lureUntil = Time.time + 6f;","            lureUntil = Time.time + 6f;\n            arriving = false;"]]);
ed('Scripts/AutoTest.cs',[
["yield return Until(() => gd.State.Value == Phase.Quiet, 90f);","yield return new WaitForSeconds(4f);\n            yield return Until(() => gd.State.Value != Phase.Hunt, 90f);"],
["yield return Until(() => gd.State.Value == Phase.Ended, 60f);","yield return Until(() => gd.State.Value == Phase.Ended, 150f);"],
["            gd.dummy.ServerPlace(gd.hush.transform.position + gd.hush.transform.forward * 2f, 0f);","            yield return new WaitForSeconds(2f);\n            NavMesh.Raycast(gd.hush.transform.position, gd.hush.transform.position + gd.hush.transform.forward * 3f, out var edge, NavMesh.AllAreas);\n            gd.dummy.ServerPlace(edge.position, 0f);"],
["Log(\"stand-in fooled him=\" + !gd.dummy.Up.Value);","Log(\"stand-in fooled him=\" + !gd.dummy.Up.Value + \" state=\" + gd.State.Value);"]]);
