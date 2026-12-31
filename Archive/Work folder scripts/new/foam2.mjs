import fs from 'fs'; let t=fs.readFileSync('art3/foam.py','utf8'); const ed=(x,y)=>{const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE',n,x.slice(0,70)); return} t=t.replace(x,()=>y)};
t=t.replace(/^# Soap foam.*$/m,'# Soap foam on a floor: heaps and hollows as big as a fist, thin places where the tiles show through, islands around it, and over all of it a tile of real bubbles. blender -b --factory-startup -P foam.py -- <out> <preview png>');
// the tile of bubbles becomes the fine second layer
ed(`img('c', np.clip(C, 0, 1), OUT5 + '/Foam_floor_color.jpg', 'JPEG'); n8 = img('n', N * .5 + .5, OUT5 + '/Foam_floor_normal.jpg', 'JPEG'); M = np.stack([H * 0, .45 + .55 * shade, H * 0, H * 0 + .62 + .2 * shade], -1).reshape(T // 2, 2, T // 2, 2, 4).mean((1, 3)); img('m', M, OUT5 + '/Foam_floor_mask.png', 'PNG')`,`img('c', np.clip(C / C.mean((0, 1)) * .5, 0, 1), OUT5 + '/Foam_bubbles_detail.jpg', 'JPEG'); n8 = img('n', N * .5 + .5, OUT5 + '/Foam_bubbles_normal.jpg', 'JPEG')`);
const a=t.indexOf('# ---- the cushion'), b=t.indexOf('me = bpy.data.meshes.new(\'Foam_floor\')'); 
t=t.slice(0,a)+`# ---- the foam: 7.5 by 4.5 meters, a point every 3.7 millimeters ----
W, D, SX, SZ = 2048, 1024, 7.5, 4.5; px = np.array([SX / W, SZ / D]); X, Z = np.meshgrid((np.arange(W) + .5) / W * SX - SX / 2, (np.arange(D) + .5) / D * SZ - SZ / 2); X, Z = X.astype(np.float32), Z.astype(np.float32); F = np.zeros_like(X)
def blob(x, z, s, k=1.): global F; F = F + k * np.exp(-((X - x) ** 2 + (Z - z) ** 2) / (2 * s * s))
for _ in range(46):
    a, r = rng.uniform(0, 2 * math.pi), math.sqrt(rng.uniform(0, 1)); blob(math.cos(a) * r * 2.75, math.sin(a) * r * 1.45, rng.uniform(.26, .5), rng.uniform(.5, .9))
for x, z, s in ((3.2, 1.5, .2), (-3.25, -1.35, .22), (3.3, -.9, .16), (-2.9, 1.65, .24), (.6, 1.95, .18), (-1.1, -1.95, .2), (2.2, -1.8, .15), (-3.35, .5, .14)): blob(x, z, s, .95)
def soft(a, meters):
    f = np.fft.rfft2(a); fz, fx = np.fft.fftfreq(D)[:, None] / px[1], np.fft.rfftfreq(W)[None] / px[0]; return np.fft.irfft2(f * np.exp(-2 * (math.pi * meters) ** 2 * (fx * fx + fz * fz)), s=(D, W)).astype(np.float32)
def noisy(meters): q = soft(rng.standard_normal((D, W)).astype(np.float32), meters); return q / q.std()
edge = F - .44 + .13 * noisy(.16) + .07 * noisy(.05) - .22 * np.clip(noisy(.24) - .9, 0, 2); edge = np.where((np.abs(X) > 3.66) | (np.abs(Z) > 2.16), -1, edge)
# round heaps of every size, the big ones only in the middle
L = np.zeros_like(X); sizes = np.sort(np.concatenate([rng.uniform(.10, .19, 420), rng.uniform(.045, .10, 2600), rng.uniform(.018, .045, 9000)]))[::-1]
for r in sizes:
    x, z = rng.uniform(-3.7, 3.7), rng.uniform(-2.2, 2.2); i, j = int((x + SX / 2) / px[0]), int((z + SZ / 2) / px[1]); e = edge[min(j, D - 1), min(i, W - 1)]
    if e < r * .9 - .06: continue
    ni, nj = int(r / px[0]) + 1, int(r / px[1]) + 1; i0, i1, j0, j1 = max(i - ni, 0), min(i + ni + 1, W), max(j - nj, 0), min(j + nj + 1, D); q = 1 - ((X[j0:j1, i0:i1] - x) ** 2 + (Z[j0:j1, i0:i1] - z) ** 2) / (r * r); cap = np.sqrt(np.maximum(q, 0)) * r * rng.uniform(.5, .72); L[j0:j1, i0:i1] = np.maximum(L[j0:j1, i0:i1], cap)
inside = np.clip(edge / .10, 0, 1); body = .022 * np.sqrt(inside) + .030 * np.clip(edge, 0, .8) + L * (.35 + .65 * inside); h = np.where(edge > 0, soft(body, .006), 0); h = np.where(edge > -.02, np.maximum(h, 0), 0); big = soft(h, .035)
fine = h - big; gz, gx = np.gradient(soft(h, .004), px[1], px[0]); bz, bx = np.gradient(big, px[1], px[0]); nx, nz = -(gx - bx * .75) * .9, -(gz - bz * .75) * .9; N2 = np.stack([nx, nz, np.ones_like(nx)], -1); N2 /= np.linalg.norm(N2, axis=-1, keepdims=True)
hollow = np.clip(.62 + (h - soft(h, .05)) * 22, 0, 1); wide = np.clip(.7 + (h - soft(h, .16)) * 9, 0, 1); cave = hollow * .6 + wide * .4; thick = np.clip(h / .035, 0, 1); tint = np.clip(noisy(.3) * .5, -1, 1)[..., None]
C2 = np.array([.70, .735, .745], np.float32) * (.40 + .60 * cave)[..., None] * (1 + tint * np.array([.045, .0, -.04], np.float32)); under = np.array([.235, .15, .105], np.float32); k = (.30 + .70 * thick)[..., None]; C2 = C2 * k + under * (1 - k); C2 = C2 * (1 - .22 * (1 - cave)[..., None] * np.array([1.1, .55, .2], np.float32))
c8 = img('c2', np.clip(C2, 0, 1), OUT5 + '/Foam_floor_color.jpg', 'JPEG'); n9 = img('n2', N2 * .5 + .5, OUT5 + '/Foam_floor_normal.jpg', 'JPEG'); M = np.stack([h * 0, .35 + .65 * cave, h * 0, .50 + .22 * cave], -1).reshape(D // 2, 2, W // 2, 2, 4).mean((1, 3)); img('m', M, OUT5 + '/Foam_floor_mask.png', 'PNG')
step = 11; H3 = soft(h, .012); js, is_ = np.arange(0, D, 9), np.arange(0, W, step); xs, zs = X[0, is_], Z[js, 0]; hh = H3[np.ix_(js, is_)]; ee = edge[np.ix_(js, is_)]; hh = np.where(ee > 0, np.maximum(hh, .004), -.015); X, Z, h = *np.meshgrid(xs, zs), hh
V = np.stack([X, h, Z], -1).reshape(-1, 3); n = len(xs); q = []
for j in range(len(zs) - 1):
    for i in range(n - 1):
        a = j * n + i; k = (a, a + n, a + n + 1, a + 1)
        if h.ravel()[list(k)].max() > 0: q.append(k)
`+t.slice(b);
ed(`m.ratio = min(1, 4200 / (len(q) * 2))`,`m.ratio = min(1, 9000 / (len(q) * 2))`);
ed(`u.data[l.index].uv = (-c.x / .42, -c.y / .42)`,`u.data[l.index].uv = (-c.x / SX + .5, -c.y / SZ + .5)`);
ed(`b.image = n8;`,`b.image = n9;`);
fs.writeFileSync('art3/foam2.py',t);
