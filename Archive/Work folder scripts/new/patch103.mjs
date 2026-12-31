import fs from 'fs';
const E='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Scripts/AutoTest.Roam.cs',[
 ['if (RoamFree(cell, RoamLow) && RoamLand(cell, RoamLow, out var feet, out bool s)','if (!RoamWall(g, cell) && RoamFree(cell, RoamLow) && RoamLand(cell, RoamLow, out var feet, out bool s)'],
 ['        static bool RoamFree(','        /// <summary>Whether something thin stands between where a jump ended and the place on the grid next to it. Without this the walk rounded itself through the shell of Merry\'s head.</summary>\n        static bool RoamWall(Vector3 a, Vector3 b) { b.y = a.y; foreach (float up in new[] { 0.3f, 0.6f, 0.9f }) { var h = Vector3.up * up; if (Physics.Linecast(a + h, b + h, ~0, QueryTriggerInteraction.Ignore) || Physics.Linecast(b + h, a + h, ~0, QueryTriggerInteraction.Ignore)) return true; } return false; }\n        static bool RoamFree(']]);
