// the sheet over the figure on the float, bushes, light inside the furnace
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Grounds.cs',[[`Put("Sheet_1", c + V(0, 0.86f, 0.2f), 20, 1.7f); Block("Sheet", c + V(0, 2.2f, 0), V(2.6f, 3, 2.6f));`,`Put("Sheet_3", c + V(0, 0.852f, 0), 96); Block("Sheet", c + V(0, 2.2f, 0), V(1.7f, 3, 1.9f));`]]);
ed('Editor/Check.cs',[[`{ "Sheet_2", (1.22f, 1.76f) }`,`{ "Sheet_2", (1.22f, 1.76f) }, { "Sheet_3", (2.6f, 3.4f) }`],[`("^SIZE Sheet_1 .*47.40", "a large cloth over a parade float"), `,``]]);
ed('Editor/ArtImport.cs',[[`if (Name.StartsWith("Fir_") || Name.StartsWith("FirFar_"))`,`if (Name.StartsWith("Fir_") || Name.StartsWith("FirFar_") || Name.StartsWith("Bush_"))`]]);
ed('Editor/Furnish.cs',[[`6, 8, 180, false, 0, Vector3.zero, Vector3.zero, "lamp on", false);
`,`6, 8, 180, false, 0, Vector3.zero, Vector3.zero, "lamp on", false);
            // From the side one looks into the fire hole at a wall of soot. This makes it glow.
            Shell.Make("Embers", new Vector3(22.5f, 1.0f, -10.6f), Vector3.left, Lamp.Kind.Always, new Color(1f, 0.36f, 0.08f), 1.3f, 1.5f, 180, false, 0, Vector3.zero, Vector3.zero, "lamp on", false);
`]]);
