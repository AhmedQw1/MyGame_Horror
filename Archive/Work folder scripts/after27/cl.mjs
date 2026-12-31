import fs from 'fs'; const f='CHANGELOG.md'; let s=fs.readFileSync(f,'utf8'); const crlf=s.includes('\r\n'); s=s.replace(/\r\n/g,'\n'); if(s.includes('## 0.3.2')) throw 'there';
const t=`## 0.3.2 - 2026-12-27

Mr. Hush, and hints by difficulty.

### Mr. Hush
- His apron hangs and swings like heavy leather, and his legs no longer come through the front of it.
- You can tell that he is coming. A round mark burns in the corner of the picture, the sign from old cinema films that the next reel is about to start. The quicker it comes back, the closer he is. It can be switched off in the settings (Film marks), and with Calm lights it only glows softly.
- The factory goes quiet when he is near.
- His steps carry farther and sound as near as he really has to walk, not as near as he is through a wall. When he is close you also hear his scissors.
- Doors are fair: you hear him sniffing behind a closed one, he no longer waits right behind it, and he needs a moment when somebody opens it in front of him.

### Hints
- Easy (it used to be called Calm) always shows hints. On Normal they are off until you switch them on in the settings. Hard never shows them.
- Hints are the next step on the screen, the marks that show the way, the small print of the work order, and tips.

`; const i=s.indexOf('## 0.3.1'); s=s.slice(0,i)+t+s.slice(i); fs.writeFileSync(f,crlf?s.replace(/\n/g,'\r\n'):s);
