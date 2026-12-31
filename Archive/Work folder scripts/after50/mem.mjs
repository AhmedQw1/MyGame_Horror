import fs from 'fs'; const M=process.argv[2]+'/'; let f=M+'monster-suit-outside-0.5.0.md', t=fs.readFileSync(f,'utf8');
t=t.replace(/^description:.*$/m,'description: Version 0.5.0 (finished 2026-12-29) - the whole outside of map 1 rebuilt; what was decided, how it is built, traps, tools, what is still weak');
t=t.replace(/- \*\*Left to do:\*\*.*\n/,'');
t=t.trimEnd()+`

**2026-12-29 04:40 local, FINISHED as 0.5.0.** Online night with four won, final build measured on the whole drive against 0.4.2 (taking turns, charger in): Low 70 -> 72, Medium 56 -> 59, High 51 -> 53 pictures a second. Build \`Builds\\Monster Suit 0.5.0\` (1,253 MB as Windows shows it, +81) and \`MonsterSuitSetup-0.5.0.exe\` (573 MB, +31). The new installer was not installed on this PC, because that would replace ahmed's own copy. Before and after page: https://claude.ai/artifact/G5LcxHJtkq2y9RVLbfBu6S. Unity folder is on bf54483 with ahmed's own 8 changed files kept; GitHub upload of the same commit started 04:38 (see [[monster-suit-github]]).
- **Still weak, told to ahmed:** about 10% slower on High at the level crossing and the end of the street, on Medium in the scrapyard; moonlit street edges look a bit like snow; nobody has driven it by hand yet.
- **Graphics states** can be recorded hidden with a development build and \`-batchmode -msdraw 1 -mstrace file\`; do it again whenever materials or shaders change.
- The yes of 01:36 covered 0.5.0 only. The next version needs a new yes for GitHub and for the Unity folder.
`; fs.writeFileSync(f,t);
f=M+'MEMORY.md'; t=fs.readFileSync(f,'utf8'); t=t.replace(/^- \[Monster Suit 0\.5\.0, the outside\].*$/m,'- [Monster Suit 0.5.0, the outside](monster-suit-outside-0.5.0.md) — finished 2026-12-29: whole outside of map 1; decisions (no faces on entrances, old and rusty), how it is built, speed, traps; next version needs a new yes for GitHub and the Unity folder'); fs.writeFileSync(f,t);
f=M+'monster-suit-full-document.md'; t=fs.readFileSync(f,'utf8'); t=t.replace('describes version 0.4.2 since 2026-12-28','describes version 0.5.0 since 2026-12-29'); fs.writeFileSync(f,t);
