import fs from 'fs'; const D='st2/Assets/MonsterSuit/'; const E=(f,...rs)=>{ let t=fs.readFileSync(D+f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+' '+t.split(a).length+' '+a.slice(0,90); t=t.replace(a,()=>b); } fs.writeFileSync(D+f,t); };
E('Editor/ArtImport.cs',
 ['t.maxTextureSize = data ? 1024 : big ? 2048 : 1024;','bool sheet = Name.StartsWith("Mascots_"); // eight heads share it\n            t.maxTextureSize = sheet ? data ? 2048 : 4096 : data ? 1024 : big ? 2048 : 1024;'],
 ['else if (Name.EndsWith("_mask") && !assetPath.Contains("/Decals/"))','else if (Name.EndsWith("_mask") && !assetPath.Contains("/Decals/") && !Name.StartsWith("Mascots_"))'],
 ['public override uint GetVersion() => 12;','public override uint GetVersion() => 13;']);
E('Editor/Grounds.cs',
 [`            kind = ((kind % 8) + 8) % 8; string fur = furs[kind];`,`            // Sculpted heads, see ArtSource/Costume Works/heads.py. How fine says how close people get to it.
            kind = ((kind % 8) + 8) % 8; Put("Mascot_" + kind + (fine >= 14 ? "" : fine >= 9 ? "_mid" : "_far"), at, q, Vector3.one * s, true, At.Origin);
        }
        /// <summary>The first draft of the heads, made of balls.</summary>
        static void OldMascot(int kind, Vector3 at, Quaternion q, float s, int fine)
        {
            kind = ((kind % 8) + 8) % 8; string fur = furs[kind];`]);
