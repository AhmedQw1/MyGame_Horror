import {ed} from './ed.mjs'
import fs from 'fs'
const R='st2/Assets/MonsterSuit/Editor/';
for (const f of ['Outside.Roadside.cs','Outside.Industry.cs']) { let t=fs.readFileSync(R+f,'utf8'), n=0; t=t.replace(/(Weeds\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*0\.0[56]f)\)/g,(m,a)=>{n++;return a+', true)'}); fs.writeFileSync(R+f,t); console.log(f,n); }
{ let f='Outside.Tunnel.cs',t=fs.readFileSync(R+f,'utf8'),n=0; t=t.replace(/(Weeds\(OnF(?:[^()]|\((?:[^()]|\([^()]*\))*\))*0\.(?:12|08)f)\)/g,(m,a)=>{n++;return a+', true)'}); fs.writeFileSync(R+f,t); console.log(f,n); }
ed('Editor/Outside.Old.cs',[
['float wide = 0.25f, float size = 1f, float sink = 0.04f)','float wide = 0.25f, float size = 1f, float sink = 0.04f, bool follow = false)'],
['+ side * O(-wide, wide); string k','+ side * O(-wide, wide); if (follow) p.y = Under(p); string k'],
])
ed('Editor/Outside.Industry.cs',[
['Weeds(at + V(-r * 0.7f, h * 0.35f, 0.2f), at + V(r * 0.6f, h * 0.3f, -0.4f), 5, seed + 7500, 0.6f, 1.2f, 0.12f);','worn = new System.Random(seed + 7500); for (int i = 0; i < 6; i++) { float a = O(0, 6.28f), d = O(0.1f, 0.72f), k = 0.84f; Put(new[] { "Sward1", "Weed0", "Sward2", "Herb0" }[i % 4], at + V(Mathf.Cos(a) * d * r * k, h * k * Mathf.Sqrt(1 - d * d) - 0.1f, Mathf.Sin(a) * d * r * 0.9f * k), Quaternion.Euler(0, O(0, 360), 0), Vector3.one * O(0.6f, 1f), false); }'],
['i * 0.145f, -108.2f)','i * 0.131f, -108.2f)'],['i * 0.145f, -175.2f)','i * 0.131f + Under(V(2.9f, 0, -175.2f)) - 0.012f, -175.2f)'],['Crate_(V(1.5f, 0, -176.8f), 47)','Crate_(V(1.5f, Under(V(1.5f, 0, -176.8f)) - 0.02f, -176.8f), 47)'],['V(-20.6f, i * 0.145f, -191.4f)','V(-20.6f, i * 0.131f + Under(V(-20.6f, 0, -191.4f)) - 0.012f, -191.4f)'],
['(2.7f, -189.6f, "barrel_03") }) Put(n, V(x, 0, z), z * 33)','(2.7f, -189.6f, "barrel_03") }) Put(n, V(x, Under(V(x, 0, z)), z), z * 33)'],
['V(-20.55f, 6.9f, -49.4f)','V(-20.572f, 6.9f, -49.4f)'],['Bricks(V(3.6f, 0.02f, -190.8f)','Bricks(V(3.6f, Under(V(3.6f, 0, -190.8f)) + 0.01f, -191.3f)'],
['V(z < -150 ? 4.4f : 2.4f, y0','V(z < -150 ? 4.47f : 2.4f, y0'],
])
ed('Editor/Outside.Yard.cs',[['i * 0.142f, -22.2f','i * 0.131f, -22.2f'],['Block("Pallets", V(0.9f, 0.44f, -22.2f), V(1.15f, 0.88f, 1.05f))','Block("Pallets", V(0.9f, 0.4f, -22.2f), V(1.15f, 0.8f, 1.05f))']])
ed('Editor/Outside.cs',[['S("propane_tank", 1.2f, -115f, 0)','S("propane_tank", 1.1f, -124.6f, 0)']])
ed('Editor/Outside.Graves.cs',[
['Block("Beams", G(-46.2f, 34f, 0.25f), V(1.1f, 0.5f, 3.6f))','Block("Beams", G(-46.2f, 33.95f, 0.2f), V(0.8f, 0.4f, 3.9f))'],
['0.035f + 0.04f * Mathf.Abs(Mathf.Sin(i * 1.7f))','0.008f + 0.035f * Mathf.Abs(Mathf.Sin(i * 1.7f))'],
['Weeds(p + V(-1.3f, -1.1f, -1.2f), p + V(1.2f, -1.1f, 1.2f), 22, 931, 0.9f, 2.0f)','Weeds(p + V(-1.3f, -1.18f, -1.2f), p + V(1.2f, -1.18f, 1.2f), 22, 931, 0.9f, 2.0f, 0.05f)'],
['16, 932, 0.3f, 1.8f)','16, 932, 0.3f, 1.8f, 0.09f)'],
])
ed('Editor/Grounds.cs',[['Line(0, 0.03f, 0.03f, 0.03f), 7, 0); if (lamp','Line(-0.03f, 0.03f, 0.03f, 0.03f), 7, 0); if (lamp']])
let c=fs.readFileSync(R+'Check.cs','utf8'); c=c.replaceAll('(Tuft|Grass|Weed|Herb|Fern)','(Tuft|Grass|Sward|Weed|Herb|Fern)').replace('            ("^WALL .*Time clock body", "let into the wall"),','            ("^SOLID (Sward|Weed|Herb|Fern)\\\\d", "one walks through grass and weeds"), ("^LOST Road world/Sights/Moths", "their wings are made when the game begins"), ("^STAND .* on Empty balloon", "empty cloth, a foot sinks in"), ("^STAND .* in Floats, on Floor of the grounds, old balloon above", "the edge of the empty balloon, one steps on it"), ("^STAND .* in (Scrap|Floats), on Floor of the grounds, ((fern|shrub|grass)_\\\\w+|rope|rust sheet|wood old|cloth \\\\w+|bone) above, most 0\\\\.[012]\\\\d m", "plants and flat scrap on the ground, one walks over them"),\n            ("^WALL .*Time clock body", "let into the wall"),'); fs.writeFileSync(R+'Check.cs',c);
