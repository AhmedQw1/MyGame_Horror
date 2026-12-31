// the deck of the stage lift is seen from both floors, and the hole under the bear is where it is now
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a)=>{let t=fs.readFileSync(R+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Scripts/Sight.cs',[
 ['class Thing { public Renderer r; public uint where; public bool hidden; }','class Thing { public Renderer r; public uint where, also; public bool hidden; }'],
 ['if (!mine.Contains(r) && !r.transform.IsChildOf(transform)) things.Add(new Thing { r = r, where = Where(r) });','if (!mine.Contains(r) && !r.transform.IsChildOf(transform)) { uint also = lift != null && r.transform.IsChildOf(lift.deck) ? deck : 0u; things.Add(new Thing { r = r, also = also, where = Where(r) | also }); }'],
 ['var air = OpenAir.Find();\n','var air = OpenAir.Find();\n            uint deck = 1u << Map.Get("Stage").index | 1u << Map.Get("Machines").index; // the deck of the lift is the ceiling of one room and the floor of the other\n'],
 ['if (look) { t.where = Where(t.r);','if (look) { t.where = Where(t.r) | t.also;']]);
ed('Editor/Works.Sight.cs',[['new Vector3(0, 0, 5f), Vector3.right * 0.95f, Vector3.forward * 1.2f, 0)','new Vector3(0, 0, 4.85f), Vector3.right * 1f, Vector3.forward * 1.35f, 0)']]);
