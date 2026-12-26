# What stands on the parade floats. Written in meters around the middle of the deck and made smaller for the kit.
# blender -b --factory-startup -P floats.py -- <pictures of the fabrics> <out> [names]
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(HERE + '/big.py').read(); exec(src[:src.index('def merry():')].replace("HERE = os.path.dirname(os.path.abspath(__file__))", "pass"))
def ringpts(n, r, y, c=(0, 0), a0=0., a1=360.): t = np.radians(np.linspace(a0, a1, n)); return np.stack([c[0] + np.sin(t) * r, np.full(n, y), c[1] + np.cos(t) * r], 1)
def worn(S, seed, dirt='2c2016', wear=.3, under='a89878', more=None, floor=0., tall=1.):
    """Years in the rain: green from below, dust from above, runs down the sides, cloth that came off."""
    D, U = srgb(dirt), srgb(under)
    def paint(V, N, C, W, sm):
        x, y, z = V.T; cloth = W > .5
        for p, u, v, n, w, h, col in getattr(S, 'patches', []): q = V - p; m = (np.abs(q @ u) < w) & (np.abs(q @ v) < h) & (np.abs(q @ n) < .07) & cloth; C[m] = col * (.85 + .3 * (np.sin((q @ u)[m] * 190) * np.sin((q @ v)[m] * 190) > 0))[:, None]
        bald = np.clip((fbm(V, 5.2, 3, seed) - (.62 - wear)) * 5, 0, 1) * cloth; C += (U * .6 - C) * (bald * .5)[:, None]
        low = np.clip(1 - (y - floor) / (.3 * tall), 0, 1) * (.4 + .6 * noise(V, 8, seed + 1)).clip(0, 1); C += (D - C) * (low * .75)[:, None]; moss = np.clip(1 - (y - floor) / (.16 * tall), 0, 1) * np.clip(noise(V, 12, seed + 8) * 2, 0, 1); C += (srgb('3d4a22') - C) * (moss * .6)[:, None]
        run = np.clip(noise(V * np.array([1, .12, 1], np.float32), 17, seed + 2) - .22, 0, 1) * np.clip(.8 - np.abs(N[:, 1]), 0, 1); C *= (1 - .85 * run)[:, None]
        top = np.clip(N[:, 1] - .5, 0, 1); C += (np.array((.23, .21, .18), np.float32) - C) * (top * .45 * (.5 + .5 * noise(V, 9, seed + 6)).clip(0, 1))[:, None]; C *= (1 + .15 * fbm(V, 26, 2, seed + 4))[:, None]
        if more is not None: C, W, sm = more(V, N, C, W, sm)
        return np.clip(C, 0, 1), W, sm
    return paint

def cake():
    """One unit is four meters. Three layers of foam under felt, icing of padded cloth, a face that sleeps."""
    S = Soft('Float_Cake'); k = 1 / 4.; pink, white, red = srgb('a94f58'), srgb('c9bfa9'), srgb('8e1c22'); rng = np.random.default_rng(12); tiers = [(1.75, 0., 1.15), (1.25, 1.15, 1.0), (.75, 2.15, .85)]
    def drum(r, y0, h, rnd):
        def f(P): q = np.stack([np.hypot(P[..., 0], P[..., 2]) - (r * k - rnd), np.abs(P[..., 1] - (y0 + h / 2) * k) - (h / 2 * k - rnd)], -1); return np.linalg.norm(np.maximum(q, 0), axis=-1) + np.minimum(q.max(-1), 0) - rnd
        return f
    for i, (r, y0, h) in enumerate(tiers):
        S.shape(drum(r, y0, h, .022), (-r * k, y0 * k, -r * k), (r * k, (y0 + h) * k, r * k), pink if i % 2 == 0 else srgb('b98a7c'), 'cake', .001)
        # Icing: a thick lid that ran down the sides.
        n = [15, 11, 8][i]; drip = np.array([(j + rng.uniform(-.2, .2)) * 2 * np.pi / n for j in range(n)]); long = rng.uniform(.16, .5, n) * [1, .85, .7][i]; wide = rng.uniform(.1, .17, n); front = np.abs((drip + np.pi) % (2 * np.pi) - np.pi) < [1.0, .95, 0][i]; long[front] = np.minimum(long[front], [.2, .1, 1][i]) # room for the panel, the lamps and the face
        def lid_(P, r=r, y1=y0 + h, drip=drip, long=long, wide=wide):
            a = np.arctan2(P[..., 0], P[..., 2]); rad = np.hypot(P[..., 0], P[..., 2]); hang = np.full(a.shape, .1, np.float32)
            for d, L, w in zip(drip, long, wide): u = np.abs((a - d + np.pi) % (2 * np.pi) - np.pi) * r; hang = np.maximum(hang, .1 + L * np.sqrt(np.clip(1 - (u / w) ** 2, 0, 1)))
            edge = (y1 - hang) * k - P[..., 1]; shell = np.abs(np.maximum(rad - r * k, (P[..., 1] - y1 * k))) - .016; return np.maximum(shell, edge) * .8
        S.shape(lid_, (-r * k - .03, (y0 + .3) * k, -r * k - .03), (r * k + .03, (y0 + h) * k + .03, r * k + .03), white, 'icing', .014)
        # A twisted rope of icing where a layer stands, and cherries on every edge.
        m = [44, 32, 20][i]; ring = ringpts(m + 1, (r + .05) * k, (y0 + .07) * k)
        for j in range(m): S.ell(ring[j], (.024, .02, .024), white * .97, 'icing', .012)
        for j in range([9, 7, 5][i]): a = (j + .5) * 2 * np.pi / [9, 7, 5][i] + i; p = np.array((np.sin(a) * (r - .16) * k, (y0 + h + .07) * k, np.cos(a) * (r - .16) * k)); S.ell(p, (.026, .025, .026), red, 'cherry', .005)
    S.path([(0, 3.0 * k, 0), (0, 3.95 * k, 0)], [.031, .027], srgb('c2b592'), 'candle', .02); S.after(lambda s: s.path([(0, 3.93 * k, 0), (.004, 4.02 * k, .003)], [.005, .004], srgb('1c120c'), 'wick', .004)); S.cloth.update(cherry=.15, candle=.3, wick=0.)
    # The face on the middle layer looks where the stairs of the float are.
    R = 1.25 * k; yf = 1.79 * k; at = lambda x, y, o=0.: np.array([np.sin(x / R) * (R + o), y, np.cos(x / R) * (R + o)])
    for q in (-1, 1):
        S.after(lambda s, q=q: s.path([tuple(at(q * .1 + d, yf + .016 - .9 * (d * d * 9), .004)) for d in np.linspace(-.05, .05, 9)], [.0065] * 9, srgb('2a1410'), 'line', .003))
        for d in (-.045, -.015, .015, .045): S.after(lambda s, q=q, d=d: s.path([tuple(at(q * .1 + d, yf + .014 - 8 * d * d, .004)), tuple(at(q * .1 + d * 1.35, yf - .018 - 8 * d * d, .012))], [.004, .0025], srgb('2a1410'), 'line', .002))
        S.ell(at(q * .17, yf - .045, -.004), (.032, .026, .014), srgb('a8434a'), 'cheek', .012)
    S.after(lambda s: s.path([tuple(at(d, yf - .062 - .02 * (1 - (d / .075) ** 2), .004)) for d in np.linspace(-.075, .075, 13)], [.004] + [.0075] * 11 + [.004], srgb('5a1218'), 'line', .003))
    for i, (r, y0, h) in enumerate(tiers):
        for a in np.arange(0, 360, [30, 45, 60][i]): t = np.radians(a + 7); d = np.array((np.sin(t), 0, np.cos(t)), np.float32); ys = np.linspace((y0 + .16) * k, (y0 + h - .12) * k, 14, dtype=np.float32); S.seam(S.cast(np.stack([0 * ys, ys, 0 * ys], 1), np.tile(d, (14, 1)), far=.6, solid=True), gap=.03, wide=.01, r=.003, stitch=i < 2 and a % 90 == 0)
    bake2(S, OUT3, VELVET, tris=6200, mid=2600, far=900, voxel=.0066, size=1024, paint=worn(S, 131, floor=0., tall=1.), seed=131, repeat=.12, lump=.007, groove=.006, ext=.03)

def duck2():
    """One unit is five meters. A bath duck of cloth over a wooden frame. Hollow, and one side is open."""
    S = Soft('Float_Duck'); k = 1 / 5.; f, bk, wood = srgb('bd8d1c'), srgb('a84c14'), srgb('4a3722'); P3 = lambda x, y, z: np.array((x * k, y * k, z * k), np.float32); c = P3(0, .89, -.3)
    S.ell(c, (1.55 * k, 1.45 * k, 2.15 * k), f, 'fur', .001); S.ell(P3(0, 1.25, .55), (1.2 * k, 1.25 * k, 1.05 * k), f, 'fur', .09); S.cap(P3(0, 1.7, .95), P3(0, 2.75, 1.2), .62 * k, .66 * k, f, 'fur', .07); S.ell(P3(0, 2.8, 1.2), (.97 * k, .93 * k, .97 * k), f, 'fur', .04)
    for q in (-1, 1): S.ell(P3(q * .52, 2.62, 1.72), (.34 * k, .3 * k, .3 * k), f, 'fur', .05)
    S.path([P3(0, 1.45, -2.0), P3(0, 1.85, -2.55), P3(0, 2.3, -2.85)], [.62 * k, .4 * k, .06 * k], f, 'fur', .06)
    # A wing on the closed side, folded feathers of felt.
    for j in range(5): S.ell(P3(1.44 - .02 * j, 1.35 - .17 * j, -.35 - .13 * j), (.16 * k, .24 * k, (1.15 - .1 * j) * k), f * (1.06 - .06 * j), 'wing', .012, rot(12, 0, 0))
    def bill(y0, r, th, up):
        def fn(P): x, y, z = P[..., 0] / k, P[..., 1] / k, P[..., 2] / k; t = np.clip((z - 1.9) / .95, 0, 1); w = r * (1 + .12 * np.sin(t * 2.6)); mid = y0 + up * t * t - x * x * .2; q = np.sqrt((x / w) ** 2 + ((z - 1.95) / .98) ** 2); return np.maximum(np.abs(y - mid) - th * np.sqrt(np.clip(1.1 - q * q, .02, 1)), (q - 1) * r * .7) * k
        return fn
    S.shape(bill(2.66, .62, .12, .2), P3(-.8, 2.2, 1.2), P3(.8, 3.2, 3.), bk, 'bill', .012).shape(bill(2.42, .54, .085, -.02), P3(-.8, 2.1, 1.2), P3(.8, 2.8, 3.), bk * .82, 'bill', .012); S.cloth.update(bill=.2)
    for q in (-1, 1): S.ell(P3(q * .15, 2.83, 2.6), P3(.04, .05, .08), srgb('32140a'), 'hole', .006, None, True)
    e = [(P3(q * .48, 3.1, 1.86), (q * .42, .06, 1)) for q in (-1, 1)]
    for (ce, l), d in zip(e, (.55, .12)): lid(S, ce, .27 * k, l, f * .82, d, .008)
    # Hollow: what was the inside of a ball, a door in the left side, and no floor of its own.
    S.shape(lambda P: np.maximum((np.linalg.norm((P - c) / np.array((1.4 * k, 1.3 * k, 2.0 * k), np.float32), axis=-1) - 1) * 1.3 * k, P[..., 2] - 1.35 * k), c - 2.2 * k, c + 2.2 * k, wood, 'inside', .008, True)
    S.shape(lambda P: np.maximum(np.maximum(np.abs(P[..., 2] - c[2]) - .86 * k, P[..., 1] - 1.62 * k), P[..., 0] + .5 * k), P3(-2, -1, -1.4), P3(-.4, 1.8, .8), wood, 'inside', .012, True); S.shape(lambda P: P[..., 1], (-1, -1, -1), (1, 0, 1), wood, 'inside', .002, True)
    # Ribs of the frame show inside.
    def ribs(s):
        for z in (-1.9, -1.2, .1, .8):
            r = math.sqrt(max(.05, 1 - ((z + .3 + .0) / 2.0) ** 2)); pts = [P3(math.sin(a) * 1.4 * r * .985, .89 + math.cos(a) * 1.3 * r * .985, z) for a in np.radians(np.linspace(-118, 118, 23))]; s.path([p for p in pts if p[1] > 0], [.03 * k * 1.2] * 23, wood * 1.5, 'rib', .004) if z < -1.17 or z > .55 else None
    S.after(ribs); S.cloth.update(rib=0., inside=.4)
    for ce, l in e: S.eye2(ce, .27 * k, l, '1d3f5c', pupil=.42, low=8)
    S.seam(arc(S, 'x', 30, 172, c, n=130), gap=.024, wide=.013, r=.0036); a = np.linspace(0, 2 * np.pi, 110, dtype=np.float32); S.seam(S.cast(np.tile(P3(0, 2.2, 1.05), (110, 1)), np.stack([np.sin(a), 0 * a, np.cos(a)], 1), far=.5, solid=True), gap=.024, wide=.012, r=.0034)
    patch(S, c, (.8, .75, .15), .05, .042, '2c5a52', 9); patch(S, c, (-.5, .8, -.55), .045, .05, '7c3a22', -14); patch(S, P3(0, 2.8, 1.2), (.75, .5, -.2), .034, .034, 'a5272c', 20)
    def more(V, N, C, W, sm):
        # Rough cut around the door: bare foam, then boards.
        d = np.maximum(np.abs(V[:, 2] - c[2]) - .86 * k, V[:, 1] - 1.62 * k); m = (V[:, 0] < -.5 * k) & (np.abs(d) < .012) & (np.abs(S.solid(V)) < .02); C[m] = srgb('8a7350') * (.8 + .3 * noise(V[m], 60, 2))[:, None]; return C, W, sm
    bake2(S, OUT3, TEDDY, tris=8200, mid=3400, far=1200, voxel=.0068, size=1024, paint=worn(S, 141, floor=0., tall=1.1, under='a08850', more=more), seed=141, repeat=.1, lump=.008, groove=.006, ext=.03)

def moon():
    """One unit is four meters. The paper moon people had their pictures taken with."""
    S = Soft('Float_Moon'); k = 1 / 4.; f, dark = srgb('c7ad62'), srgb('3a2a14'); P3 = lambda x, y, z: np.array((x * k, y * k, z * k), np.float32); m = P3(0, 2.14, .7)
    pts, rs = [], []
    for i in range(29): t = i / 28; a = math.radians(-128 + 256 * t); pts.append(m + np.array((0, -math.sin(a) * 1.72, -math.cos(a) * 1.72), np.float32) * k); rs.append((.035 + .66 * math.sin(t * math.pi) ** .8) * k)
    for a, b, r0, r1 in zip(pts, pts[1:], rs, rs[1:]): S.cap(a, b, r0, r1, f, 'fur', .02, flat=(.72, 1, 1))
    # The face looks out of the inner curve: brow, nose, lips and chin.
    S.path([m + P3(0, .62, -1.02), m + P3(0, .32, -.86), m + P3(0, -.02, -.56), m + P3(0, -.12, -.72)], [.2 * k, .15 * k, .2 * k, .12 * k], f, 'fur', .05); S.ell(m + P3(0, .78, -.98), (.42 * k, .16 * k, .22 * k), f, 'fur', .06)
    S.ell(m + P3(0, -.36, -.84), (.26 * k, .075 * k, .16 * k), srgb('8c3a2c'), 'lip', .012); S.ell(m + P3(0, -.54, -.84), (.23 * k, .085 * k, .15 * k), srgb('8c3a2c'), 'lip', .012); S.ell(m + P3(0, -.86, -.8), (.24 * k, .2 * k, .24 * k), f, 'fur', .07)
    for q in (-1, 1): S.ell(m + P3(q * .34, -.12, -1.02), (.2 * k, .24 * k, .24 * k), f, 'fur', .06); S.ell(m + P3(q * .4, .45, -1.12), (.13 * k, .16 * k, .2 * k), f * .5, 'shade', .04, None, True)
    e = [(m + P3(q * .33, .44, -1.02), (q * .55, -.05, 1)) for q in (-1, 1)]
    for ce, l in e: lid(S, ce, .15 * k, l, f * .84, .62, .008)
    # A nightcap that slid over the upper horn, with a star that hangs by a thread.
    top = pts[2]; S.path([m + P3(0, 1.42, -.72), m + P3(0, 1.7, -.2), m + P3(0, 1.62, .55), m + P3(0, 1.05, 1.0)], [.46 * k, .36 * k, .2 * k, .06 * k], srgb('2c3f5e'), 'cap', .012); ring = [m + P3(math.cos(a) * .42, 1.32 + .1 * math.sin(a), -.86 + math.sin(a) * .42) for a in np.linspace(0, 2 * np.pi, 25)]; S.path(ring, [.075 * k] * 25, srgb('b8ad94'), 'hem', .01); S.ell(m + P3(0, .96, 1.03), (.13 * k, .13 * k, .13 * k), srgb('b8ad94'), 'hem', .006)
    # Boards that hold him up.
    for z in (-.95, -.35): S.box(m + P3(0, -1.95, z), (.55 * k, .3 * k, .05 * k), .004, srgb('4a3722'), 'board', .004)
    S.cloth.update(lip=.7, board=0.)
    for ce, l in e: S.eye2(ce, .15 * k, l, '5a7a86', pupil=.4, low=7)
    a = np.linspace(0, 1, 90); back = np.array([m + np.array((0, -math.sin(t) * 3, -math.cos(t) * 3)) * k for t in np.radians(-95 + 190 * a)], np.float32); S.seam(S.cast(np.tile(m, (90, 1)), unit(back - m), far=.8, solid=True), gap=.028, wide=.013, r=.0036)
    patch(S, m + P3(0, -.9, -1.1), (.9, -.2, -.1), .045, .05, '6a3a2a', 12); patch(S, m + P3(0, .2, -1.6), (-.95, .1, -.1), .05, .042, '3f5a4c', -9)
    def more(V, N, C, W, sm):
        # Craters are sewn-on circles of darker cloth.
        for p, r in ((( .3, -.55, -1.55), .2), ((-.35, .9, -1.35), .17), ((.35, .5, -1.75), .13), ((-.3, -1.2, -1.0), .15), ((.28, 1.0, -.95), .1)): d = np.linalg.norm(V - (m + P3(*p)), axis=1) / k; q = np.clip((r + .12 - d) * 9, 0, 1) * (W > .5); C *= (1 - .4 * q)[:, None]
        return C, W, sm
    bake2(S, OUT3, VELVET, tris=5600, mid=2400, far=800, voxel=.0066, size=1024, paint=worn(S, 151, floor=0., tall=1., under='8a7a50', wear=.34, more=more), seed=151, repeat=.12, lump=.012, groove=.006, ext=.03)

os.makedirs(OUT3, exist_ok=True)
for fn in (cake, duck2, moon):
    if not only3 or fn.__name__ in only3: fn()
