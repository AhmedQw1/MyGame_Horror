import fs from 'fs'; let t=fs.readFileSync('art3/seat.py','utf8'); const ed=(x,y)=>{const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE',n,x.slice(0,60)); return} t=t.replace(x,()=>y)};
// own places for the extra lines, and plain boxes without a round edge
ed(`        for h, c in zip(half, cuts): q = h - r; lines.append([-h] + [-q + 2 * q * i / (c + 1) for i in range(c + 2)] + [h])`,`        for h, c in zip(half, cuts):
            q = h - r
            if r == 0: lines.append([-h, h])
            elif isinstance(c, list): lines.append([-h, -q] + [v for v in c if abs(v) < q - .004] + [q, h])
            else: lines.append([-h] + [-q + 2 * q * i / (c + 1) for i in range(c + 2)] + [h])`);
ed(`d = d.normalized() * r if d.length > 1e-9 else d`,`d = d.normalized() * r if d.length > 1e-9 and r > 0 else d`);
// five upright rolls with a narrow groove between them
ed(`    if z > 0: z += .020 * abs(math.cos(x / .37 * math.pi * 2.5)) * max(0, 1 - (y / .33) ** 4) - .010 * max(0, 1 - (y / .33) ** 4)`,`    if z > 0: k = abs(((x + W5 / 2) / W5) % 1 - .5) * 2 if False else abs((x / W5 + .5) % 1 - .5) * 2; z += (.030 * math.sqrt(max(0, 1 - k ** 2.4)) - .012) * max(0, 1 - (y / .325) ** 6)`);
ed(`def rolls(x, y, z):`,`W5 = .142; grooves = sorted(W5 * (i + d) for i in range(-3, 3) for d in (.36, .5, .64, 1.0))
def rolls(x, y, z):`);
ed(`.03, 'cloth red', (9, 1, 0), rolls`,`.03, 'cloth red', (grooves, 2, 0), rolls`);
ed(`side.soft((0, .012, z), (.045, .012, .045), .006, 'iron', (0, 0, 0))`,`side.soft((0, .012, z), (.045, .012, .045), 0, 'iron', (0, 0, 0), None, 0, ((1, -1),))`);
fs.writeFileSync('art3/seat.py',t);
