import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,90));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const P='proj/Assets/MonsterSuit/Editor/';
rep(P+'Works.cs',[['at + new Vector3(-0.72f, 1.35f, 0.15f)','at + new Vector3(0.72f, 1.35f, 0.15f)']]);
rep(P+'Art.cs',[['T("rusty_painted_metal", 1.6f, "626b62", 0.5f)','T("metal_plate", 1.4f, "5c665e", 0.5f)']]);
rep('draft/AutoTest.cs',[
['IEnumerator Report()\r\n        {\r\n            float next = 0;'.replace(/\r/g,''),'IEnumerator Report()\n        {\n            float next = 0, still = Time.time; Vector3 spot = default; string job = "";'],
['if (Time.time > next) { next = Time.time + 15f;','if (Vector3.Distance(spot, me.transform.position) > 0.6f || job != doing + g.Order?.Step || !g.hush.Away && doing != g.Order?.title || me.State.Value != Fate.Free) { spot = me.transform.position; still = Time.time; job = doing + g.Order?.Step; } if (Time.time - still > 45f && PlayerAvatar.Players.Count == 1) { Log("STALL at " + spot.ToString("0.00") + " doing " + doing + ", using " + (use != null ? use.name + " " + use.Point.ToString("0.0") : "nothing") + ", in front " + (me.Target != null ? me.Target.name : "nothing") + ", step " + job); Picture("stall"); yield return new WaitForSecondsRealtime(1.5f); Application.Quit(); yield break; }\n                if (Time.time > next) { next = Time.time + 15f;'],
]);
