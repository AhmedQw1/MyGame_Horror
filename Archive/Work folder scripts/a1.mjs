import fs from 'fs';const D='proj/Assets/MonsterSuit/Editor/';
let a=fs.readFileSync(D+'Art.cs','utf8');
const ra=(x,y)=>{if(!a.includes(x))throw 'art '+x;a=a.replace(x,()=>y)};
ra("var to = place * asset.transform.localToWorldMatrix.inverse.inverse * asset.transform.worldToLocalMatrix * f.transform.localToWorldMatrix;","var to = place * f.transform.localToWorldMatrix;");
ra(`string set = look != null ?`,`string set = key.StartsWith("portrait_") ? "Pictures/" + key : look != null ?`);
ra(`var color = Tex(set + "_color");`,`var color = Tex(key.StartsWith("portrait_") ? set : set + "_color");`);
fs.writeFileSync(D+'Art.cs',a);

let p=fs.readFileSync(D+'Palace.cs','utf8');
const cut=(from,to,by)=>{const i=p.indexOf(from),j=p.indexOf(to,i+1);if(i<0||j<0)throw 'pal '+from+' | '+to;p=p.slice(0,i)+by+p.slice(j)};
// --- everything visual moves to PalaceArt.cs ---
cut("            var floor = Mat(\"Floor\"","            // ---- ground floor ----","");
cut("            Furnish(prop, wood, leaf, stone);","        }\n","            Furnish();\n            Dress();\n            Gameplay(director);\n            SaveBatches();\n");
cut("        /// <summary>Carpets, windows, paintings","        static void StairFloor","");
cut("        static void FloorSlab(","        static void Gameplay(","");
// drop material arguments
p=p.replace(/, (floor|plain|red|blue|green|plum|stone)(?=[,)])/g,'');
p=p.replace(/static void StairFloor\(int s, float z0, Material m\)/,'static void StairFloor(int s, float z0)').replace(/FloorSlab\(([^;]*?), m\)/g,'FloorSlab($1)');
p=p.replace(/Box\("Rail", new Vector3\(s \* 33\.3f[^\n]*\n[^\n]*\n/,'Rail(new Vector3(s * 33.3f, 0, 10f), new Vector3(s * 33.3f, 0, 19f));\n            Rail(new Vector3(s * 33.3f, 0, 19f), new Vector3(s * 35.8f, 0, 19f));\n');
p=p.replace(/Box\("Rail", new Vector3\(s \* 14[^\n]*\n/,'Rail(new Vector3(s * 14, Up, -9.85f), new Vector3(s * 14, Up, 8f));\n');
p=p.replace(/Box\("Rail", new Vector3\(0, Up \+ 0\.55f, 8\)[^\n]*\n/,'Rail(new Vector3(-11.3f, Up, 8f), new Vector3(11.3f, Up, 8f));\n');
p=p.replace(/Box\("Roof"[^\n]*\n/,'floorY = Up + 4f + Slab; FloorSlab(-36.2f, 36.2f, -24.2f, 24.2f);\n');
p=p.replace('2.5f, wood, s);','2.5f, s);').replace('2.5f, stone, 0);','2.5f, 0);').replace('2.5f, 0);','2.5f, 0);');
fs.writeFileSync(D+'Palace.cs',p);
