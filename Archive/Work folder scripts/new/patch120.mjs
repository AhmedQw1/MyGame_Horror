import fs from 'fs';
const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(R+'Works.Fun.cs',[['a.position = g + V(0, 0.935f, 0); a.rotation = Yaw(215); var w = Net<Cannon>(a);','a.position = g + V(0, 0.955f, 0); a.rotation = Yaw(215); var w = Net<Cannon>(a); foreach (var c in Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include)) if (c.name.Contains("Cannon") && !c.isTrigger && !c.transform.IsChildOf(a)) c.transform.SetParent(a, true); /* its block belongs to it, so that the lever can be used */']]);
ed(R+'Works.Quests.cs',[['(4.3f, 0.79f, 2.55f)','(3.4f, 0f, 2.5f)'],['(17.2f, 0.4f, 48.3f)','(16.5f, 0f, 48.2f)']]);
ed(R+'Works.cs',[['(-4.7f, 0.79f, 2.6f), (6.3f, 0.79f, -3.7f)','(-5.4f, 0f, 2.5f), (5.6f, 0f, -3.8f)']]);
