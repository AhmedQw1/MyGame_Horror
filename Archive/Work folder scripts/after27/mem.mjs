import fs from 'fs'; const M='C:/Users/build/.claude/projects/C--Windows-System32/memory/'; const head=process.argv[2];
let f=M+'monster-suit-playtest-1.md',s=fs.readFileSync(f,'utf8'); const r=(a,b)=>{if(s.split(a).length!==2)throw a;s=s.replace(a,()=>b)};
r('Asked ahmed: put it into their Unity project and on GitHub? Open: how the steering feels to a person.','ahmed said yes (18:58 UTC): their project folder is on e4f4763 and GitHub `main` + tag `v0.3.1` are up; the release page is published by ahmed through a prefilled link. Open: how the steering feels to a person.');
r('**Not pushed: needs a new yes from ahmed**, and ahmed\'s Unity must be closed before their project folder gets it.','Every later version needs a new yes for the upload, and ahmed\'s Unity must be closed before their project folder gets it. Next one: [[monster-suit-hush-0.3.2]].'); fs.writeFileSync(f,s);
fs.writeFileSync(M+'monster-suit-hush-0.3.2.md',`---
name: monster-suit-hush-0.3.2
description: Version 0.3.2 (2026-12-27) - Mr. Hush's apron net, the film burn mark that announces him, footsteps, fair doors, hints by difficulty; how it is tested, traps
metadata:
  type: project
---

ahmed asked on 2026-12-26: fix the leg coming through the apron ("not much movement but a bit"), a unique and a bit scary sign that he is coming, footsteps that tell how near he is (he once stood right behind a door), and fewer hints: "on easy the hints show otherwise normal just u have to switch it on from settings and hard u cant".

- **Delivered 2026-12-27 00:45 local:** \`C:\\Users\\build\\My project\\Builds\\Monster Suit 0.3.2\`, local commit ${head} on \`play-test-1\` (scratch copy). Not in ahmed's Unity project and not on GitHub until ahmed says yes.
- **Decisions:** the sign is a cinema "cigarette burn" in the upper right corner (fits [[monster-suit-phase1-hook]] Last Matinee), quicker by the real walking distance, off by the setting Film marks. Level Calm is shown as Easy. Old saved hint settings do not count, the new field is \`help\`.
- **Code:** \`Apron.cs\` (net of 9x9 knots as bones, Burst job, about 0.4 ms while he is on screen), \`PlayerAvatar.Omen.cs\` (distance, mark, sniffing at doors), \`Rules.Helps\`, \`Rules.Startle\`, \`Hush.ServerDoor\`.
- **Tests:** \`ApronLab.Run\` in the editor (one minute, strips of pictures, \`-only walk,chase -before 1\`), in the game \`-msmode apron\` (\`-msapron off\` must show the fault) and \`-msmode omen\`. Bots: on Hard a night needs a plan with four jobs, on Normal three, else the bot repeats a finished one and stalls.
- **Not judged by anybody yet:** how the steps, scissors and sniffing sound to a person, and whether the mark is scary or disturbing.

**Traps**
- The front of the hips turns round when he bends past 90 degrees: take the direction from his side, not from his front.
- Calves hang on twist bones: measure thickness over all bones between two joints.
- A skinned body drawn several times in one editor frame shows its first pose every time: draw a baked copy.
- The bench has to come from standing, as the game does; starting in the pose hid the worst fault.
`);
f=M+'MEMORY.md'; s=fs.readFileSync(f,'utf8'); r("version 0.3.1 (not pushed yet), new tests, traps","version 0.3.1 (on GitHub), new tests, traps"); s=s.trimEnd()+"\n- [Monster Suit 0.3.2, Mr. Hush](monster-suit-hush-0.3.2.md) — apron net, burn mark, footsteps, doors, hints by difficulty; needs a yes before Unity folder and GitHub\n"; fs.writeFileSync(f,s);
f=M+'monster-suit-github.md'; s=fs.readFileSync(f,'utf8').trimEnd()+"\n- **2026-12-27:** 0.3.0 release page is online. 0.3.1 is uploaded (main = e4f4763, tag v0.3.1), its release page was still to be published by ahmed. An upload of about 400 MB took 20 minutes.\n"; fs.writeFileSync(f,s);
