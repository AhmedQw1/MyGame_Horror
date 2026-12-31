import fs from 'fs';
const S = 'C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad', T = S + '/st2/Assets/MonsterSuit/', X = S + '/proj/Assets/MonsterSuit/Shaders/'; let n = 0;
function edit(f, ...pairs) { let t = fs.readFileSync(f, 'utf8'); const crlf = t.includes('\r\n'); if (crlf) t = t.replaceAll('\r\n', '\n'); for (const [a, b] of pairs) { const c = t.split(a).length - 1; if (c !== 1) { console.log('NOT ONCE (' + c + ') in ' + f.split('/').pop() + ': ' + a.slice(0, 90)); process.exit(1) } t = t.replace(a, () => b); n++ } if (crlf) t = t.replaceAll('\n', '\r\n'); fs.writeFileSync(f, t) }
// 1. Which room a point is in: walls before sky, inside before a little above or below. Ceilings and lamps of the cellar were counted as outside.
edit(T + 'Scripts/Map.cs',
  [`            Room best = null;
            foreach (var r in rooms) if (r.Has(p) && (best == null || r.y > best.y)) best = r;
            return best;`, `            // A room with walls counts more than the open sky around it, and between floor and ceiling more than a little above or below them.
            Room best = null; int most = -1;
            foreach (var r in rooms) { if (!r.Has(p)) continue; int k = (r.open ? 0 : 2) + (p.y > r.y - 0.02f && p.y < r.y + r.h + 0.02f ? 1 : 0); if (k > most || k == most && r.y > best.y) { best = r; most = k; } }
            return best;`],
  ['p.y > y - 0.6f && p.y < y + h + 0.5f;', 'p.y > y - (deep > 0 ? deep : 0.6f) && p.y < y + h + 0.5f; /// <summary>How far under its floor a room still counts. The stage reaches down to the cellar, or somebody on the lift would be outside for a moment.</summary>\n            public float deep;'],
  ['-12, 41, 12, 49, 1, 8f)', '-12, 41, 12, 49, 1, 8f).Deep(0.85f)']);
let m = fs.readFileSync(T + 'Scripts/Map.cs', 'utf8'); console.log(m.match(/class Room[^\n]*\n(?:.*\n){0,12}/)[0].slice(0, 900)); console.log(n, 'edits');
