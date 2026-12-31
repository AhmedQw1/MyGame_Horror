// the chimney is closed inside, sand in the joints of the pavement, a little more light from the side of the sky
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Outside.cs',[
[`h - 0.7f, r * 0.7f, h, r * 0.7f, h, r * 0.5f), 18);`,`h - 0.7f, r * 0.7f, h, r * 0.7f, h, r * 0.5f, h - 1.4f, r * 0.5f, h - 1.4f, 0), 18); /* closed further down, or the moon shines through it and throws a ring on the street */`],
[`                    // What people walk on: only the end of the street`,`                    // Sand in the joints. Without it every slab lay in a black frame.
                    for (float z = part; z < end - 0.05f; z += 0.85f) { float a = Top(z), b = Top(z + 0.85f); Beam("joint sand", V(x + q * 0.96f, (a + b) / 2 - 0.061f, z + 0.425f), V(1.72f, 0.06f, 0.856f), Quaternion.Euler(-Mathf.Atan2(b - a, 0.85f) * Mathf.Rad2Deg, 0, 0), 0); }
                    // What people walk on: only the end of the street`],
[`low = R(0, 1) < 0.1f ? R(0.006f, 0.022f) : 0;`,`low = R(0, 1) < 0.1f ? R(0.005f, 0.016f) : 0;`]]);
ed('Editor/Art.cs',[[`{ "wall slab", T("concrete_slab_wall", 3.6f, "5f5e5a") },`,`{ "wall slab", T("concrete_slab_wall", 3.6f, "5f5e5a") }, { "joint sand", T("gravel_floor", 0.8f, "4c463c") },`]]);
ed('Scripts/OpenAir.cs',[[`beside = new Color(0.116f, 0.155f, 0.232f)`,`beside = new Color(0.150f, 0.198f, 0.290f)`]]);
