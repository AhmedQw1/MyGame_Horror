import fs from 'fs';const D='C:/Users/build/.claude/projects/C--Windows-System32/memory/';
let f=D+'monster-suit-unity.md',p=fs.readFileSync(f,'utf8');
p=p.replace('- `-mstest solo` also checks',`- 2026-12-22, levels and real models patch: ahmed asked for levels, "each level is part has unique number of quests", and real 3D models instead of blocks. Details in [[monster-suit-levels]].
- \`-mstest solo\` also checks`);fs.writeFileSync(f,p);
fs.writeFileSync(D+'monster-suit-levels.md',`---
name: monster-suit-levels
description: Monster Suit's five levels and 25 quests, where the real 3D models come from, how to rebuild them, speed numbers and what is still missing
metadata:
  type: project
---

Built 2026-12-22 after ahmed asked for levels with their own number of quests, deep polish, and real 3D models instead of blocks.

**Levels (quests):** 1 The Invitation (3), 2 Midnight Snack (4), 3 The Collection (5), 4 Lights Out (6), 5 The Unmasking (7). Defined in \`Editor/Levels.cs\`; boards close off parts of the palace. Won when every quest is done and at least one player escapes, then the next level loads. All levels can be picked in the menu for now, because it is a test build.

**Models:** characters, suits and 69 palace parts are made by my Blender scripts (kept in \`C:\\Users\\build\\My project\\ArtSource\`: chars.py, sculpt.py, kit.py, portraits.py, masks.py; run Blender hidden with \`-b --factory-startup --python file.py -- args\`). 84 furniture models and 26 surfaces are from Poly Haven (CC0, no credit needed). ahmed approved downloads from Poly Haven, Sketchfab and Poly Pizza.

**Rules that keep it looking right:** \`Editor/Art.cs\` names every surface and its color, \`Editor/ArtImport.cs\` removes shine and wrong metal (ahmed dislikes metallic looks). Reflection is a dark warm cube map; the default daylight one made everything gray-blue.

**Speed:** 64 to 93 FPS at 1920x1080 on ahmed's GTX 1650 Max-Q in eight rooms, with the default "smooth and fast" picture (drawn at 77 percent and sharpened).

**Testing:** only automatic players so far, all five levels won by four of them. Test games do not save progress. Old version from before this patch: \`C:\\Users\\build\\My project\\Builds\\Backup before levels\`.

**Not built:** voice chat, internet play by code (now IP on the same network), Lord Gristle's dance, Madam Vesper, story.

**How to apply:** change the scene through the builder code and rebuild, never by hand. See [[monster-suit-unity]] and [[monster-suit]].
`);
f=D+'MEMORY.md';p=fs.readFileSync(f,'utf8');if(!p.includes('monster-suit-levels.md'))fs.writeFileSync(f,p.trimEnd()+'\n- [Monster Suit levels and models](monster-suit-levels.md) — five levels, 25 quests, model sources, art scripts, speed, what is missing\n');
