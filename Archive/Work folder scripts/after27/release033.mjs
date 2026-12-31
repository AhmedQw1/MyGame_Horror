// node release033.mjs: the prefilled link to the release page of 0.3.3
import fs from 'fs';
const title = 'Monster Suit 0.3.3: The empty factory';
const body = `**The main menu has no music any more. You hear the empty factory instead.**

- Wind that comes and goes, rain on the roof, the humming lamp and the rail
- Dripping water, and far-off steps, doors, pipes, hooks and creaking steel. Nothing big comes twice in a row
- When the lamp fails, the factory goes quiet for a moment. Sometimes you hear Mr. Hush
- The Factory volume in the settings now also belongs to the menu

Everybody who plays together needs the same version. The full list is in CHANGELOG.md.`;
const url = 'https://github.com/AhmedQw1/MyGame_Horror/releases/new?tag=v0.3.3&title=' + encodeURIComponent(title) + '&body=' + encodeURIComponent(body).replace(/\*/g, '%2A').replace(/\(/g, '%28').replace(/\)/g, '%29');
fs.writeFileSync(new URL('./release_url033.txt', import.meta.url), url); console.log(url);
