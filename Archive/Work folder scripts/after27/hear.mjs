// node hear.mjs <recording.wav> <game log>: is the menu ever silent, ever too loud, and what happened when
import fs from 'fs'; import { load, look, db } from './ear.mjs';
const w = load(process.argv[2]), r = look(w), log = process.argv[3] ? fs.readFileSync(process.argv[3], 'utf8') : ''; const R = w.rate, sec = Math.floor(w.n / R);
const rms = (a, b) => { let s = 0; for (let i = a; i < b; i++) s += w.x[0][i] ** 2 + w.x[1][i] ** 2; return Math.sqrt(s / 2 / (b - a)); }, peak = (a, b) => { let m = 0; for (let i = a; i < b; i++) m = Math.max(m, Math.abs(w.x[0][i]), Math.abs(w.x[1][i])); return m; };
const lv = Array.from({ length: sec }, (_, k) => db(rms(k * R, (k + 1) * R))), pk = Array.from({ length: sec }, (_, k) => db(peak(k * R, (k + 1) * R))), from = 4, s = lv.slice(from).sort((a, b) => a - b);
console.log(`${sec}s peak ${r.peak.toFixed(0)} rms ${r.rms.toFixed(0)} held notes ${r.notes}% wide ${r.side.toFixed(0)} | seconds: quietest ${s[0].toFixed(0)} usual ${s[s.length >> 1].toFixed(0)} loudest ${s.at(-1).toFixed(0)} | ${r.bands.join(' ')}`);
console.log('level each second: ' + lv.map(v => v.toFixed(0)).join(' ')); console.log('peak each second:  ' + pk.map(v => v.toFixed(0)).join(' '));
// a jump between two neighbours that is far bigger than the sound around it is a click
let clicks = 0; for (let i = R; i < w.n - 1; i += 1) { const d = Math.abs(w.x[0][i + 1] - w.x[0][i]); if (d > 0.12) clicks++; } console.log('hard jumps: ' + clicks);
console.log([...log.matchAll(/\[Test\] (AIR .*|EAR .*)/g)].map(m => m[1].trim()).join(' | ')); const bad = log.match(/^\w*Exception.*|No sound called.*/gm); console.log('errors: ' + (bad ? bad.slice(0, 5).join(' / ') : 0));
