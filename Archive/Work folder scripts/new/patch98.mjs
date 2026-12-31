import fs from 'fs';
const E='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
const ed=(n,l)=>{let t=fs.readFileSync(E+n,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw n+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(E+n,t)};
ed('Editor/Grounds.cs',[['            // The lane ends at both sides: in the west the bridge is gone, in the east it is under water.',
`            // Between the end of a fence and the barrier across the lane was a gap a person could walk through, out of the map.
            foreach (var (x0, x1) in new[] { (-47f, -48.5f), (54f, 55.4f) }) foreach (var z in new[] { 51f, 59.4f }) { Fence(V(x0, 0, z), V(x1, 0, z)); Block("Fence", V((x0 + x1) / 2, 1.5f, z), V(2.1f, 4, 0.3f)); }
            // The lane ends at both sides: in the west the bridge is gone, in the east it is under water.`]]);
ed('Editor/Furnish.Cellar.cs',[['Solid("Belt", V(-5f, y + 0.8f, 48.0f), V(2f, 1.6f, 0.2f));','Solid("Belt", V(-5f, y + 0.8f, 48.0f), V(2f, 1.6f, 0.2f)); Solid("Belt", V(-5.42f, y + 0.8f, 48.45f), V(1.1f, 1.6f, 0.8f)); /* nobody climbs out from behind the belt */']]);
ed('Scripts/AutoTest.Roam.cs',[['RoamThick - 0.03f, ~0, QueryTriggerInteraction.Ignore);','RoamThick - 0.015f, ~0, QueryTriggerInteraction.Ignore); /* a little wider than the sweeps: a sweep that starts while it touches a wall does not see that wall at all */']]);
