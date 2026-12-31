import fs from 'fs'; const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/', P=S+'proj/Assets/MonsterSuit/Scripts/';
function rep(f,pairs){let t=fs.readFileSync(f,'utf8');for(const [a,b] of pairs){const n=t.split(a).length-1;if(n!==1)throw new Error(f+': '+n+' times: '+a.slice(0,80));t=t.replace(a,()=>b)}fs.writeFileSync(f,t);console.log('ok',f.split('/').pop())}
rep(P+'HudView.cs',[['            float dt = Time.deltaTime; float moved = Vector3.Distance(me.transform.position, lastAt);','            if (lesson < 0) return; /* not begun yet, or over */ float dt = Time.deltaTime; float moved = Vector3.Distance(me.transform.position, lastAt);']]);
rep(P+'AutoTest.Crew.cs',[['case "gate": Way.Since.Value = g.Now - 60; break;','case "gate": Way.Since.Value = Math.Max(0.01, g.Now - 60); while (Way.Rise < 0.6f) yield return null; break;'],
 ['var s = Show.Me; return key switch','var s = Show.Me; if (g == null || s == null) return "nothing"; return key switch']]);
rep(S+'new61/sc.mjs',[
 ['mark go; until 40 state 1 gone; wait 5; expect phase Night; expect holding yes','mark go; until 40 state 1 gone; wait 2; expect phase Night; expect holding yes'],
 ["when:'go',after:9})","when:'go',after:28})"],
 ['until 2 hush Check; until 25 words','until 2 hush Check; safe; home; put 0 0 0.1 -12 0; until 40 words'],
 ['expect bent 0 yes; expect bent 1 yes; wait 4; expect show End_good; wait ending','expect bent 0 yes; expect bent 1 yes; until 8 show End_good; mark seen; wait ending'],
 ['mark bows; until 8 show End_good; leave','mark bows; until 8 show End_good; wait file seen; leave']]);
