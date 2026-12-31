import fs from 'fs'; let f = 'new/patch5.mjs', s = fs.readFileSync(f, 'utf8');
const cut = s.indexOf("edit('GameDirector.cs'"); let head = s.slice(0, cut), tail = s.slice(cut);
head = head.replace(/(?<![\w.])Show\.(Seat|Call|Busy|Me)/g, 'MonsterSuit.Show.$1'); fs.writeFileSync(f, head + tail);
f = 'new/Scripts/Intercom.cs'; s = fs.readFileSync(f, 'utf8'); console.log(s.split('\n')[85].slice(230, 420)); s = s.replace(/Map\.All\b/g, 'Map.rooms'); fs.writeFileSync(f, s);
