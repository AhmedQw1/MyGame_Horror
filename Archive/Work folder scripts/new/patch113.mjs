import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',R=S+'st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(R+'Shell.cs',[['        static readonly (string room, bool roof, float x0, float x1, float z0, float z1)[] holes','        internal static readonly (string room, bool roof, float x0, float x1, float z0, float z1)[] holes']]);
ed(R+'Check.cs',[['            Head("can be walked through");',`            Head("nothing solid overhead"); foreach (var r in Map.rooms) if (!r.open && r.name != "Throat")
            {
                int bare = 0; Vector3 where = default; for (float x = r.x0 + 0.4f; x < r.x1; x += 0.8f) for (float z = r.z0 + 0.4f; z < r.z1; z += 0.8f) { if (Shell.holes.Any(q => q.room == r.name && q.roof && x > q.x0 - 0.05f && x < q.x1 + 0.05f && z > q.z0 - 0.05f && z < q.z1 + 0.05f)) continue; if (Physics.Raycast(new Vector3(x, r.y + r.h - 0.02f, z), Vector3.up, 0.9f, 1 | 1 << 2, QueryTriggerInteraction.Ignore)) continue; bare++; where = new Vector3(x, r.y + r.h, z); }
                if (bare > 0) Add("ROOF", bare, r.name + " " + bare + " spots, one at " + where.ToString("0.00"));
            }
            Head("can be walked through");`]]);
