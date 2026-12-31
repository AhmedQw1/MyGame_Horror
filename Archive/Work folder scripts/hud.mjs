import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const ed=(p,rs)=>{p=M+p;let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');for(const[a,b,all]of rs){if(!s.includes(a))throw p+': '+a;s=all?s.split(a).join(b):s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Scripts/GameHud.cs',[
["/4   |   Jars out \" + gd.Delivered.Value + \"/\" + gd.jars.Length, small);",`/4   |   Jars out " + gd.Delivered.Value + "/" + GameDirector.JarsNeeded + " needed" + (me.HasTreat.Value ? "   |   Cake in pocket" : ""), small);
            GUI.Label(new Rect(w / 2 - 100, 10, 200, 32), gd.ClockText, mid);
            GUI.Label(new Rect(w - 520, 14, 500, 24), Goal(gd, me), right);
            Moods(me, s, w);`],
["(me.Target.KeepHeld || me.Target.HoldTime(me) > 0 ?","(me.Target.HoldTime(me) >= Interactable.Blocked ? \"\" : me.Target.KeepHeld || me.Target.HoldTime(me) > 0 ?"],
["\"Bring the jar to the green mat at the front door\"","\"Bring the jar to a green mat: the front door or the greenhouse\""],
["            if (gd.Delivered.Value == gd.jars.Length) GUI.Label(new Rect(0, h * 0.2f, w, 60), \"All jars are out!\", big);","            if (me.Escaped.Value && gd.State.Value != Phase.Ended) GUI.Label(new Rect(0, h * 0.7f, w, 30), \"You are safe in the van. Waiting for your friends\", mid);\n            if (gd.State.Value == Phase.Unmasking && !me.Gone) GUI.Label(new Rect(0, h * 0.2f, w, 60), \"MIDNIGHT. GET OUT\", big);\n            if (gd.State.Value == Phase.Ended) Ending(gd, w, h);"],
["        static void Fill(",`        static string Goal(GameDirector gd, PlayerAvatar me)
        {
            if (gd.State.Value == Phase.Ended || me.Gone) return "";
            int more = GameDirector.JarsNeeded - gd.Delivered.Value;
            if (more > 0) return "Find glowing jars: " + more + " more" + (gd.key.Taken.Value ? "" : ", and the van key");
            if (!gd.key.Taken.Value) return "Get the van key from the cloakroom";
            return "Leave: front door, kitchen chute or greenhouse gate";
        }

        /// <summary>A small sign over worried guests. Talker reads them from farther away.</summary>
        void Moods(PlayerAvatar me, float s, float w)
        {
            if (me.Cam == null || me.Black > 0) return;
            foreach (var it in Interactable.Everything)
            {
                if (!(it is Guest g) || g.Feeling.Value == Mood.Calm) continue;
                var at = g.transform.position + Vector3.up * (g.kind == GuestKind.Moss ? 1.5f : 2.35f);
                var p = me.Cam.WorldToScreenPoint(at);
                if (p.z < 0.5f || p.z > (me.Role.Value == 2 ? 30f : 14f) || !Map.Clear(me.Cam.transform.position, at)) continue;
                string sign = g.Feeling.Value == Mood.Curious ? "?" : g.Feeling.Value == Mood.Asking ? "? ?" : g.Feeling.Value == Mood.Gossip ? ". . ." : "!";
                GUI.color = g.Feeling.Value == Mood.Curious ? Color.white : g.Feeling.Value == Mood.Alarmed ? new Color(1f, 0.35f, 0.3f) : new Color(1f, 0.8f, 0.35f);
                GUI.Label(new Rect(p.x / s - 60, (Screen.height - p.y) / s - 25, 120, 50), sign, big);
                GUI.color = Color.white;
            }
        }

        void Ending(GameDirector gd, float w, float h)
        {
            Fill(new Rect(0, 0, w, h), dark, 0.75f);
            int all = PlayerAvatar.Players.Count, saved = gd.Saved.Value;
            GUI.Label(new Rect(0, h * 0.34f, w, 60), saved == 0 ? "NOBODY GOT OUT" : saved == all ? "EVERYONE GOT OUT" : saved + " OF " + all + " GOT OUT", big);
            GUI.Label(new Rect(0, h * 0.46f, w, 30), "Jars saved: " + gd.Delivered.Value + " of " + gd.jars.Length + (saved > 0 && saved < all ? ". The others are still in the cellar" : ""), mid);
            GUI.Label(new Rect(0, h * 0.54f, w, 30), "A new night starts in a moment", mid);
        }

        static void Fill(`]]);
