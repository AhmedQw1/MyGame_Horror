import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
// real theater seats: one iron standard between two seats
ed('Editor/Furnish.Show.cs',[[`                using (Track("seat")) { foreach (var s in new[] { -1, 1 }) { Beam("bench", p + V(s * 0.4f, 0.32f, -0.02f), V(0.05f, 0.64f, 0.46f)); Beam("bench", p + V(s * 0.4f, 0.66f, 0f), V(0.08f, 0.045f, 0.5f)); } Beam("cloth red", p + V(0, 0.42f, 0.05f), V(0.72f, 0.13f, 0.48f)); Beam("cloth red", p + V(0, 0.78f, -0.2f), V(0.72f, 0.66f, 0.11f), Quaternion.Euler(-9, 0, 0)); Beam("bench", p + V(0, 0.76f, -0.27f), V(0.76f, 0.72f, 0.03f), Quaternion.Euler(-9, 0, 0)); }
            }`,`                Put("Seat", p, 0, 1, true, At.Origin);
            }
            foreach (var z in Seats().Select(p => p.z).Distinct()) foreach (var s in new[] { -1, 1 }) for (int i = 0; i <= 6; i++) Put("Seat_side", V(s * (1.45f + (i - 0.5f) * 0.86f), 0, z), 0, 1, true, At.Origin);`]]);
// a post of the bent guard rail stood in the air at the slope
ed('Editor/Outside.cs',[[`Beam("rust", foot + Vector3.up * 0.27f, new Vector3(0.09f, 0.92f, 0.12f), turn);`,`Beam("rust", foot + Vector3.up * (0.27f - 0.15f * bent), new Vector3(0.09f, 0.92f + 0.4f * bent, 0.12f), turn);`]]);
