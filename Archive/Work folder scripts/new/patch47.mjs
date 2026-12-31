import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }

// ---- lamps inside: one gold pool where people worked, and no wall without any light
sub('Editor/Furnish.cs',[
 ['foreach (var (x, z, br) in new[] { (-16f, -13f, 0.3f), (-16f, -18f, 0f), (-9f, -12.5f, 0f), (-9f, -18.4f, 0.9f), (-2.6f, -15f, 0f) }) Tubes(x, 4.4f, z, false, 9, x > -15, br, Lamp.Kind.Main, 5.5f);',
  'foreach (var (x, z, br) in new[] { (-16.6f, -12.6f, 0.3f), (-9f, -12.5f, 0f), (-2.6f, -15f, 0f) }) Tubes(x, 4.4f, z, false, 11, x > -15, br, Lamp.Kind.Main, 5.5f); Hang(-14.4f, -17.1f, 5.5f, 2.3f, 20, true); Hang(-8.2f, -18f, 5.5f, 2f, 22, true, 0.2f);'],
 ['Tubes(-16.2f, y + 3.05f, 4.4f, true, 6, true, 0.8f); Red(-17f, y + 2.6f, 8.85f, 180, 5);',
  'Tubes(-17.6f, y + 3.05f, 5.4f, true, 6.5f, true, 0.3f); Hang(-14.3f, 1.75f, y + 3.2f, 1.36f, 11, true, 0.1f); Red(-17f, y + 2.6f, 8.85f, 180, 5);'],
]);
sub('Editor/Shell.cs',[
 ['        /// <summary>A strip light. Long side along x, or along z with turn.</summary>',
  `        /// <summary>A small lamp on a wall, for places where guests or workers walked past.</summary>
        public static void Sconce(float x, float y, float z, float yaw, float power, float broken = 0, Lamp.Kind kind = Lamp.Kind.Main, bool cool = false)
        {
            var q = Quaternion.Euler(0, yaw, 0); var at = new Vector3(x, y, z); Put("industrial_pipe_lamp", at, yaw, 1, false, At.Back);
            var l = Make("Wall lamp", at + q * new Vector3(0, 0.02f, 0.2f), q * new Vector3(0, -0.2f, 1), kind, cool ? cold : warm, power, 7.5f, 180, false, broken, Vector3.zero, new Vector3(0.07f, 0.12f, 0.07f), cool ? "lamp cold" : "lamp on"); l.glass.transform.rotation = q;
        }

        /// <summary>A strip light. Long side along x, or along z with turn.</summary>`],
]);
sub('Editor/Furnish.Show.cs',[
 ['Red(-11.85f, 3.2f, 38.4f, 90, 9); Red(11.35f, 4.4f, 40.85f, 180, 9);',
  'foreach (var (x, z, br) in new[] { (-11.88f, 33.95f, 0f), (-11.88f, 39.4f, 0.4f), (11.88f, 32.9f, 0f), (11.88f, 36.2f, 0f), (11.88f, 39.4f, 0f) }) Sconce(x, 2.5f, z, x < 0 ? 90 : 270, 5f, br); Red(-11.85f, 3.2f, 38.4f, 90, 9); Red(11.35f, 4.4f, 40.85f, 180, 9);'],
 ['            // The stand of the host, in the middle of the front.',
  `            // Footlights: tin shells along the edge of the stage. They light the folds of the curtain from below.
            for (int i = 0; i < 9; i++) { float x = -7.2f + i * 1.8f; using (Track("footlight")) { Lathe("brass", V(x, 1.0f, 41.2f), Vector3.up, Line(0, 0.07f, 0.02f, 0.07f, 0.03f, 0.035f, 0.05f, 0.035f, 0.05f, 0), 12, 0); Ball("brass", V(x, 1.09f, 41.2f), V(0.26f, 0.26f, 0.26f), 14, 9, u => u.z > 0.1f || u.y < -0.35f, null, false, 0); Ball("brass", V(x, 1.09f, 41.2f), V(0.25f, 0.25f, 0.25f), 14, 9, u => u.z > 0.1f || u.y < -0.35f, null, true, 0); } if (i % 4 != 0) continue; var l = Make("Footlight", V(x, 1.1f, 41.26f), V(0, 0.75f, 1), Lamp.Kind.Main, Styles.Lamp, i == 4 ? 12 : 10, 9, 150, false, i == 8 ? 0.25f : 0, Vector3.zero, V(0.09f, 0.09f, 0.09f), "lamp on", false); }
            // Blue lamps in the wings, so that nobody walks into a rope.
            foreach (var s in new[] { -1, 1 }) { Sconce(s * 11.88f, 3.1f, 42.4f, s < 0 ? 90 : 270, 3.4f, 0, Lamp.Kind.Main, true); Sconce(s * 11.88f, 3.1f, 48.1f, s < 0 ? 90 : 270, 3f, s < 0 ? 0.3f : 0, Lamp.Kind.Main, true); }
            // The stand of the host, in the middle of the front.`],
 ['Hang(17f, 45.8f, 6f, 2.8f, 22, true); Red(21.85f, 3.4f, 37.6f, 270, 9);','Hang(17f, 45.8f, 6f, 2.8f, 22, true); Sconce(12.12f, 2.1f, 36.6f, 90, 5f); Red(21.85f, 3.4f, 37.6f, 270, 9);'],
]);

// ---- suits on the rail give way like a curtain when somebody walks into them
sub('Scripts/Rail.cs',[
 ['bool[] swung; AudioSource hum; Vector3 hookAt;','bool[] swung; Vector3[] aside, force; AudioSource hum; Vector3 hookAt; float cloth;'],
 ['swung ??= new bool[suits.Length]; var cam','swung ??= new bool[suits.Length]; aside ??= new Vector3[suits.Length]; force ??= new Vector3[suits.Length]; float step = Mathf.Min(Time.deltaTime, 0.05f); var cam'],
 ['                suits[i].SetPositionAndRotation(p, q);',
  `                // Whoever walks into a suit pushes it away. It swings back, the way heavy cloth does.
                var want = Vector3.zero; foreach (var a_ in PlayerAvatar.Players) Push(a_.transform.position, p, ref want); if (MrHush.Instance != null) Push(MrHush.Instance.transform.position, p, ref want);
                if (want.sqrMagnitude > 0.05f && aside[i].sqrMagnitude < 0.02f && Time.time > cloth) { cloth = Time.time + 0.5f; Sfx.At("cloth", p + Vector3.down * 1.2f, 0.5f, 0.85f); }
                force[i] += ((want - aside[i]) * (want == Vector3.zero ? 26f : 90f) - force[i] * (want == Vector3.zero ? 3.2f : 13f)) * step; aside[i] += force[i] * step; if (aside[i].sqrMagnitude > 1e-5f) q = Quaternion.AngleAxis(Mathf.Min(46f, aside[i].magnitude * 40f), Vector3.Cross(aside[i], Vector3.up).normalized) * q;
                suits[i].SetPositionAndRotation(p, q);`],
 ['            hookAt = Vector3.Lerp(hookAt, near','            hookAt = Vector3.Lerp(hookAt, near'],
 ['        void Update()\n','        /// <summary>How far somebody at these feet moves a suit that hangs from this hook out of the way: nothing from 80 cm on, all of it when they stand in it.</summary>\n        static void Push(Vector3 feet, Vector3 hook, ref Vector3 sum)\n        {\n            if (feet.y + 1.8f < hook.y - 2.1f || feet.y > hook.y - 0.6f) return; var d = hook - feet; d.y = 0; float far = d.magnitude; if (far > 0.8f) return; sum += (far > 0.03f ? d / far : Vector3.right) * (1f - far / 0.8f);\n        }\n\n        void Update()\n'],
]);

// ---- small things the check of the last build found
sub('Editor/Works.Quests.cs',[
 ['o.slot.localPosition = On(-1.2f, 1.12f, 1.86f)','o.slot.localPosition = On(-1.25f, 1.12f, 1.95f)'],
 ['for (int i = 0; i < 46; i++) { float s = R(0.14f, 0.5f); Ball("felt white", V(R(-3.45f, 3.45f), 0, R(-2.1f, 2.1f)), V(s * R(1, 2.2f), s * 0.24f, s * R(1, 1.7f)), 9, 6, u => u.y < -0.05f, Yaw(R(0, 180)), false, 0); }','Put("Foam_floor", Vector3.zero, 0, 1, false, At.Origin);'],
]);
sub('Editor/ArtImport.cs',[
 ['name.StartsWith("Float_");','name.StartsWith("Float_") || name.StartsWith("Foam_");'],
]);
