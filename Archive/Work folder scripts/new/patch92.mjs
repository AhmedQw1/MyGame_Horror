import fs from 'fs';
const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/'; const E=R+'st2/Assets/MonsterSuit/Editor/';
function ed(f,p){let t=fs.readFileSync(f,'utf8');for(const [a,b,all] of p){const n=t.split(a).length-1;if(!n||(n>1&&!all)){console.log(f.slice(-20),'FOUND',n,a.slice(0,80));continue}t=t.split(a).join(b)}fs.writeFileSync(f,t);console.log(f.slice(-20),'ok')}
ed(E+'Art.cs',[['T("rebar_reinforced_concrete", 3.6f, "55524d")','T("concrete_slab_wall", 4.2f, "55524d", 0.5f, 0.3f)'],['{ "insulator", C("5a3a26", 0.5f) }','{ "insulator", C("5a3a26", 0.5f) }, { "stall", T("green_metal_rust", 1.9f, "8f9c8c", 0.5f, 0.4f) }']]);
ed(E+'Shell.cs',[['{ "Boiler", S("floor worn", "wall concrete", 0,','{ "Boiler", S("floor worn", "wall green brick", 1.5f,'],['{ "Machines", S("floor worn", "wall concrete", 0,','{ "Machines", S("floor worn", "wall old brick", 1.2f,']]);
ed(E+'Furnish.cs',[['Beam("whitepaint", new Vector3(-21.1f, 1.1f, z)','Beam("stall", new Vector3(-21.1f, 1.1f, z)'],['Beam("whitepaint", new Vector3(-20.36f, 1.1f, z + 0.2f)','Beam("stall", new Vector3(-20.36f, 1.1f, z + 0.2f)'],['Hang(-17.4f, -4.6f, y + 3.2f, 1.36f, 9, true, 0.4f)','Hang(-15.9f, -5.2f, y + 3.2f, 1.36f, 9, true, 0.4f)']]);
ed(E+'Furnish.Show.cs',[['Hang(0.2f, 25.4f, y + 3f','Hang(0.2f, 26.7f, y + 3f']]);
ed(R+'proj/Assets/MonsterSuit/Shaders/Road.shader',[['(1 - smoothstep(0.35, 0.55, drift));','(1 - smoothstep(0.35, 0.55, drift)) * (1 - smoothstep(2.86, 2.98, edge)); /* a puddle ends before the asphalt does: half asphalt, half gravel shone as a white line */']]);
