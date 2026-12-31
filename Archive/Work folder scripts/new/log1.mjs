import fs from 'fs';const f='CHANGELOG.md';let t=fs.readFileSync(f,'utf8');const nl=t.includes('\r\n')?'\r\n':'\n';
const a='- The game prepares its graphics while the menu is open, so the picture no longer stops for a moment when something appears for the first time.';if(t.split(a).length!==2)throw 'x';
t=t.replace(a,a+`

### Polish of the whole map, the drive and the grounds
- New models for theater seats, coats, brick heaps, foam, planks, shipping containers, the parade floats, the scrapyard heads, film reels and the reception shelves.
- Bounced light reaches the built game now, and fits both with and without power. Before, only the editor had it.
- Walls, ceilings and floors look calmer. Nothing shines like metal that is not wet, glass or a mirror.
- No open gap beside the big shutter, no bare wall ends in the yard, no missing brick on the front, and every doorway shows its door.
- You could leave the map around the barriers at both ends of the back lane, and get stuck behind two machines. Both are closed.
- Step sounds, collision and surfaces fit together everywhere.
- After every rebuild the map checks itself: things that float, sink, cut through each other, hang the wrong way, hide a sign or block a way. A scripted walk tries every step, jump and climb a player could make.`.replace(/\n/g,nl));fs.writeFileSync(f,t);
