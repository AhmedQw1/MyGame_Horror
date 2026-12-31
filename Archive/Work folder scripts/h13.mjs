import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k){console.log('!!',f+': '+n+' times: '+a.slice(0,110));continue;}s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Editor/Works.cs',[
[`void Locker(float x, float z, float yaw, bool stands = true) { var t = Art.Body("Locker", all); t.SetPositionAndRotation(new Vector3(x, 0, z), Yaw(yaw));`,`void Locker(float x, float z, float yaw, bool stands = true, float y = 0) { var t = Art.Body("Locker", all); t.SetPositionAndRotation(new Vector3(x, y, z), Yaw(yaw));`],
[`Hook(3.94f, 8.3f, 180);`,`Locker(-12.35f, 15.4f, 270, false); Locker(25.65f, 26.6f, 270, false); Locker(11.65f, 24.6f, 270, false); Locker(12.35f, 30.5f, 90, false); Locker(-11.65f, 40f, 90, false); Locker(11.65f, 42.3f, 270, false, -3); Locker(-14.65f, 28.4f, 90, false, 4);
            Hook(3.94f, 8.3f, 180);`],
[`S(-17.4f, 7.4f, 0); S(-15f, 1.9f, 0); return list.ToArray();`,`S(-17.4f, 7.4f, 0); S(-15f, 1.9f, 0);
            // The new rooms: at the tables of the heads department, in the laundry, behind the stage, in the foyer, and on the stage itself.
            S(17.6f, 16.2f, 0); S(17.6f, 20.1f, 0); S(23.7f, 22.4f, 90); S(20.6f, 26.4f, 0); S(-17.2f, 18.2f, 0); S(-19.2f, 24.2f, 0); S(-16.6f, 24.2f, 0); S(20.6f, 33.5f, 90); S(18.2f, 37.6f, 0); S(17.4f, 46.6f, 0); S(0f, 25.4f, 0); S(-8.6f, 24.6f, 180); S(7.6f, 21f, 90); S(-6.4f, 45.6f, 180, 1); S(5.4f, 46.2f, 180, 1); S(-10.6f, 36.4f, 90); return list.ToArray();`],
]);
edit('Editor/Check.cs',[]);
edit('Scripts/Sight.cs',[
[`        static float outUntil;`,`        /// <summary>For the test: every piece is drawn, but the lamps stay as they are.</summary>
        public static bool drawAll;
        static float outUntil;`],
[`uint now, before = uint.MaxValue;`,`uint now, before = uint.MaxValue, lit = uint.MaxValue;`],
[`bool changed = now != before; Seen = now;`,`Seen = now; uint draw = drawAll ? uint.MaxValue : now; bool changed = draw != before;
            if (now != lit) { lit = now; foreach (var (l, bit) in lamps) if (l != null) { bool hide = (bit & now) == 0; if (hide != l.hidden) { l.hidden = hide; if (l.isActiveAndEnabled) l.Burn(); } } }`],
[`bool show = (now >> i & 1) != 0; if (show ==`,`bool show = (draw >> i & 1) != 0; if (show ==`],
[`                foreach (var (l, bit) in lamps) if (l != null) { bool hide = (bit & now) == 0; if (hide != l.hidden) { l.hidden = hide; if (l.isActiveAndEnabled) l.Burn(); } } foreach (var (m, bit) in marks) if (m != null) { bool show = (bit & now) != 0; if (m.enabled != show) m.enabled = show; } before = now;`,`                foreach (var (m, bit) in marks) if (m != null) { bool show = (bit & draw) != 0; if (m.enabled != show) m.enabled = show; } before = draw;`],
[`bool hide = (t.where & now) == 0;`,`bool hide = (t.where & draw) == 0;`],
]);
edit('Scripts/AutoTest.Tour.cs',[
[`Sight.off = false; yield return null; OpenAir`,`Sight.drawAll = false; yield return null; OpenAir`],[`Sight.off = true; OpenAir.Show(true); OpenAir.Set(cam, true);`,`Sight.drawAll = true; OpenAir.Show(true); OpenAir.Set(cam, true);`],[`Time.timeScale = 1; Sight.off = false;`,`Time.timeScale = 1; Sight.drawAll = false;`],
[`foreach (var q in Door.All) { q.hinge`,`foreach (var q in Door.All.ToArray()) { q.hinge`],
[`while (t < 14f && me.transform.position.y > -2.5f)`,`while (t < 14f && (t < 0.5f || me.Carried))`],[`new Vector3(1.9f, -3, 46)`,`new Vector3(2.7f, -3, 46)`],
[`yield return Walk("Mouth", new Vector3(0, 0, 1.9f)); yield return Use("the slide", Slide.Instance, 0); float t = 0;`,`yield return Walk("Mouth", new Vector3(0, 0, 1.9f)); yield return Use("the slide", Slide.Instance, 0); float t = 0, shot = 0;`],[`if (Time.frameCount % 60 == 0) Picture("slide_" + (int)(t * 2));`,`if (t > shot) { shot = t + 0.7f; Picture("slide_" + (int)(t * 10)); }`],
]);
