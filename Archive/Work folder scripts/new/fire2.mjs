// fire.py: single tongues of flame of different height over a glowing bed, instead of one round ball
import fs from 'fs'; let t=fs.readFileSync('art3/fire.py','utf8'); const a=t.indexOf('# tongues:'), b=t.indexOf('# coal bed:'); if(a<0||b<0) throw 'parts';
t=t.slice(0,a)+`# tongues: every one has its own place, width and height, leans a little and frays at the tip
flame = np.zeros((n, n)); hot = np.zeros((n, n)); lean = .16 * (fbm(u * 2.2 + 5, v * 1.6, 11) - .5) * v * 3 + .05 * (fbm(u * 10, v * 7, 21) - .5) * np.clip(v * 3 - .6, 0, 1)
for i, (cx, wid, tall) in enumerate([(-.70, .15, .36), (-.52, .19, .54), (-.31, .16, .43), (-.13, .22, .72), (.07, .16, .50), (.23, .21, .64), (.44, .17, .40), (.60, .18, .52), (.77, .12, .30), (-.42, .10, .66), (.34, .09, .74)]):
    s = np.clip((v - .20) / tall, 0, 1.5); half = wid * np.clip(1 - s, 0, 1) ** .75 * (.62 + 1.1 * s * np.exp(-2.2 * s) * 1.6); d = np.abs(x + lean * (1 + .4 * i % 1) - cx - .10 * s * np.sin(i * 2.1 + s * 3.2)) / np.maximum(half, 1e-3)
    body = np.clip(1.15 - d, 0, 1) * np.clip((v - .12) * 8, 0, 1); body = smooth(np.clip(body * 1.5, 0, 1)); fray = np.clip(1.25 - s * .75 + .9 * (fbm(u * 8 + i, v * 5, 61 + i) - .5), 0, 1); one = body * fray * (1 - .55 * np.clip(s, 0, 1)); flame = 1 - (1 - flame) * (1 - .82 * one)
flame *= .72 + .5 * fbm(u * 6 + 9, v * 3 + 3, 31)
`+t.slice(b); t=t.replace(`h = np.maximum(glow * .95, flame * (1 - .5 * bed)); rim = np.clip((1.0 - np.hypot(x, y)) * 3.2, 0, 1); h = h * rim; h += .05 * rim * np.exp(-((v - .3) / .3) ** 2)`,`h = np.maximum(glow * .95, flame * (1 - .35 * bed)); rim = np.clip((1.12 - np.hypot(x, y * .9)) * 4, 0, 1); h = h * rim; h += (.10 * np.exp(-((v - .28) / .34) ** 2) + .05 * fbm(u * 5, v * 5, 71)) * rim`); fs.writeFileSync('art3/fire2.py',t);
