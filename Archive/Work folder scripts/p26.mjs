import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');const crlf=t.includes('\r\n');if(crlf)t=t.replace(/\r\n/g,'\n');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);t=t.replace(a,()=>b);fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t);};
rep('Outside.cs','            Debug.Log("[MonsterSuit] far forest: "',`            // Where the straight street ends, for whoever looks back along it: the road bends away and the forest closes behind the bend.
            foreach (var side in new[] { 0f, -52f, 52f }) for (float d = 205; d < 268; d += 3)
            {
                var p = V(-9 + side, 0, -36 - d); bool free = true; for (float x = -32; x <= 32; x += 8) if (Off(p + Vector3.right * x, out _, out _) < 11) free = false; if (!free) continue;
                p.y = High(p, out _, out _); using (Track("backdrop trees")) Face(m, p + Vector3.up * 6.6f, Vector3.left * 64, Vector3.up * 16, p, 0, true); count++; Debug.Log("[MonsterSuit] end of the street closed at " + p); break;
            }
            Debug.Log("[MonsterSuit] far forest: "`);
rep('Setup.cs','            var ex = Add<ExposureVolume>();','            // Reads the bounced light a little in front of a wall, never behind it: no bright patches from the room next door.\n            var bounce = Add<ProbeVolumesOptions>(); bounce.normalBias.Override(0.3f); bounce.viewBias.Override(0.3f);\n            var ex = Add<ExposureVolume>();');
