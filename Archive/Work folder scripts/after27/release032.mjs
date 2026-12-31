// node release032.mjs: the prefilled link to the release page of 0.3.2
import fs from 'fs';
const title = 'Monster Suit 0.3.2: Mr. Hush';
const body = `**Mr. Hush moves better, and you can tell that he is coming.**

### Mr. Hush
- His apron hangs and swings like heavy leather, and his legs no longer come through the front of it
- A round burn mark in the corner of the picture announces him, like the sign for the next reel in old cinema films. The quicker it comes back, the closer he is
- The factory goes quiet when he is near, and his steps sound as near as he really has to walk
- When he is close you hear his scissors
- Doors are fair: you hear him sniffing behind a closed one, and he needs a moment when you open it in front of him

### Hints
- Easy (it used to be called Calm) always shows hints
- On Normal you can switch them on in the settings
- Hard never shows them

Everybody who plays together needs the same version. The full list is in CHANGELOG.md.`;
const url = 'https://github.com/AhmedQw1/MyGame_Horror/releases/new?tag=v0.3.2&title=' + encodeURIComponent(title) + '&body=' + encodeURIComponent(body).replace(/\*/g, '%2A').replace(/\(/g, '%28').replace(/\)/g, '%29');
fs.writeFileSync(new URL('./release_url032.txt', import.meta.url), url);
console.log(url.length + '\n' + url);
