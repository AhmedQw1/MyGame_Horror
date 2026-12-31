import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('Art.cs','bool solid = p.Key.Item1.renderQueue < 2900, wall = p.Key.Item3 == 2;','bool solid = p.Key.Item1.renderQueue < 2900, wall = p.Key.Item3 == 2;\n                // The shade of a lamp hangs two fingers from its own light and is millions of times brighter than the room. In the bake a few rays that hit it made single points of light glow. The curtains closed off the corners behind them.\n                bool bounces = !new[] { "hanging_industrial_lamp", "desk_lamp", "industrial_wall_lamp", "cloth red" }.Any(n => p.Key.Item1.name.StartsWith(n));');
rep('Art.cs','(light && solid ? StaticEditorFlags','(light && solid && bounces ? StaticEditorFlags');
rep('Furnish.cs','new Color(1f, 0.85f, 0.62f), 1.6f, 4f','new Color(1f, 0.85f, 0.62f), 0.8f, 4f');
rep('Furnish.cs','Tubes(-21f, 2.96f, -18.6f, true, 4.4f','Tubes(-21f, 2.96f, -18.6f, true, 3.1f');rep('Furnish.cs','Tubes(-21f, 2.96f, -12.4f, true, 3.4f','Tubes(-21f, 2.96f, -12.4f, true, 2.6f');
rep('Art.cs','C("8d9492", 0.94f, 1f)','C("c4cbc8", 0.94f, 1f)');
