// papers lie on the wall and on the desk, not in the same place as them
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a)=>{let t=fs.readFileSync(R+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Furnish.Notes.cs',[['var p = V(x, y, z) - q * Vector3.forward * 0.004f;','var p = V(x, y, z) + q * Vector3.forward * 0.0035f;']]);
ed('Editor/Furnish.cs',[['Small("office_notepads", -14.9f, y + 0.795f, -5.5f, 100, 0.6f);','Small("office_notepads", -14.9f, y + 0.797f, -5.5f, 100, 0.6f);']]);
ed('Editor/Furnish.Show.cs',[['Small("office_notepads", 10.1f, 0.95f, 19.9f, 4, 0.7f);','Small("office_notepads", 10.1f, 0.952f, 19.9f, 4, 0.7f);']]);
