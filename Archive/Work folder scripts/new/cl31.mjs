import fs from 'fs';
const p='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/CHANGELOG.md'; let t=fs.readFileSync(p,'utf8'); if(t.includes('## 0.3.1')) process.exit(0);
const nl=t.includes('\r\n')?'\r\n':'\n'; const add=`## 0.3.1 - 2026-12-26

Everything from the first play test of 0.3.0.

### The car
- The headlights and the flashlight get softer when something is close, so nothing turns white any more.
- The steering is calmer. The hands hold the wheel and turn with it.
- The sun visors lie flat below the roof. They used to go through it.
- The hill beside the tunnel is solid.

### Papers and lists
- The work order (Tab) never writes one text over another. Long lists get smaller first, then finished things fold together. The clock and your pockets have their own place at the bottom.
- The job on the back door goes back with one press of E, and Tab shows it as clear text. The paper itself is sharp at every picture setting.

### The map
- Flags flutter on their own instead of jumping when the wind changes.
- The dye tub has an inside.
- The doors of the shipping containers are closed.
- Open corners and edges of the building, the halls across the street and the ground behind the street are closed.
- Real trees and plants stand on both sides of the tunnel instead of flat pictures.
- The parade float sits in its tree with broken branches and ropes, instead of hanging in the air.
- The moon no longer shines out below the walls.

`.replace(/\n/g,nl); t=t.replace('## 0.3.0 - 2026-12-26',()=>add+'## 0.3.0 - 2026-12-26'); fs.writeFileSync(p,t);
