// sound: the belt runs audibly, the curtain rustles, quiet steps and dials are heard
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a)=>{let t=fs.readFileSync(R+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Scripts/Curtain.cs',[
 ['float now = 1f; Color? shown;','float now = 1f, rustle; Color? shown;'],
 ['if (now != was || first) { first = false;','if (now != was && !first && Time.time > rustle) { rustle = Time.time + 0.55f; foreach (var h in halves) Sfx.At("cloth", h.position + Vector3.up * 1.5f, was == 0f || was == 1f ? 1f : 0.6f, 0.55f, 32f); }\n            if (now != was || first) { first = false;']]);
ed('Scripts/Conveyor.cs',[
 ['float run; Vector3 dir;','float run; AudioSource hum; Vector3 dir;'],
 ['var g = GameDirector.Instance; if (g == null || !g.IsSpawned || !g.Power.Value) return; float t = (float)','var g = GameDirector.Instance; bool runs = g != null && g.IsSpawned && g.Power.Value; if (hum == null && runs) { hum = Sfx.Endless(gameObject, "rail", 0f, 15f); hum.transform.position = (a + b) / 2; } if (hum != null) Sfx.Fade(hum, runs ? 0.5f : 0f, 0.8f); if (!runs) return; float t = (float)']]);
ed('Editor/Sounds.cs',[['\nclick|E|.7|8|','\nclick|E|1|8|'],['\nstep_wood|E|.42|14|','\nstep_wood|E|.55|14|'],['\nstep_soft|E|.34|9|','\nstep_soft|E|.45|9|'],['\nstep_grass|E|.34|10|','\nstep_grass|E|.42|11|'],['\nstep_dirt|E|.36|10|','\nstep_dirt|E|.5|11|'],['\ndial|E|.6|9|','\ndial|E|1|12|']]);
