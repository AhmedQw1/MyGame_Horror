# The big things: Merry's five meter head and what stands on the parade floats. One unit is as long as "scale" says.
# blender -b --factory-startup -P big.py -- <pictures of the fabrics> <out> [names]
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(HERE + '/heads.py').read(); exec(src[:src.index('def bear():')].replace("__file__", "HERE + '/big.py'"))

def on(S, x, y):
    """The point of the front above (x, y)."""
    return S.cast(np.array([[x, y, 0]], np.float32), np.array([[0, 0, 1]], np.float32), far=1., solid=True)[0]

def merry():
    """His eyes, his nose and his teeth are missing: they belong to the first order. One unit is five meters."""
    S = Soft('Merry'); f, lt, red, dark = srgb('bd7b1f'), srgb('d6b47c'), srgb('971a21'), srgb('3a2412')
    S.ell((0, 0, 0), (.5, .6, .36), f, 'fur', .001)
    for q in (-1, 1):
        S.ell((.35*q, -.035, .2), (.125, .115, .1), f, 'fur', .06); S.ell((.185*q, .375, .235), (.14, .045, .06), f * .95, 'fur', .05)
        S.ell((.35*q, .5, -.03), (.155, .155, .066), f, 'fur', .045); S.ell((.357*q, .5, .03), (.1, .1, .036), lt * .8, 'inner', .014)
    S.ell((-.44, .6, -.03), (.05, .045, .09), f, 'fur', .02, None, True)
    S.ell((0, -.12, .235), (.29, .235, .155), lt, 'muzzle', .03)
    # Hair that somebody combed once.
    for k, (x, dx, h) in enumerate(((-.05, -.09, .1), (.0, .015, .14), (.05, .1, .11), (.02, .06, .07))): S.path([(x, .585, .0), (x + dx * .5, .585 + h * .75, .02), (x + dx, .585 + h, .06)], [.035, .026, .006], f * .85, 'fur', .03)
    flat = lambda P: (np.sqrt((P[..., 0] / .2) ** 2 + ((P[..., 1] + .15) / .15) ** 2) - 1) * .165
    S.mouth = flat; S.mouthcol = np.array((.02, .006, .008), np.float32)
    # Heavy lids, and sockets as deep as his glass eyes are.
    eyes = [np.array((q * .18, .252, .25), np.float32) for q in (-1, 1)]
    for q, c in zip((-1, 1), eyes): lid(S, c, .108, (q * .12, .02, 1), f * .82, .16 if q < 0 else .42, .014)
    for q, c in zip((-1, 1), eyes): S.ell(c + (0, 0, .002), (.104, .106, .104), srgb('140c08'), 'hole', .006, None, True); S.shape(lambda P, c=c: np.maximum(np.hypot(P[..., 0] - c[0], P[..., 1] - c[1]) - .09, np.maximum(c[2] - P[..., 2], P[..., 2] - .5)), c - .2, c + .25, srgb('140c08'), 'hole', .012, True)
    S.shape(lambda P: np.maximum(np.maximum(flat(P), -S.solid(P) - .12), .05 - P[..., 2]), (-.21, -.31, .05), (.21, .01, .5), (.02, .006, .008), 'mouth', .012, True)
    # Padded lips, and a round scar where the nose was.
    S.after(lambda s: s.shape(lambda P: np.maximum(np.sqrt(flat(P) ** 2 + np.minimum(np.abs(s.solid(P)), .2) ** 2) - .034, .08 - P[..., 2]), (-.25, -.35, .08), (.25, .05, .55), red, 'lips', .008)); S.cloth['lips'] = .8
    S.ell((0, .062, .366), (.05, .046, .022), dark, 'scar', .006, None, True)
    # A frill round his neck, where he comes out of the floor.
    t = np.linspace(0, 2 * np.pi, 97); r = 1 + .05 * np.cos(t * 24); ring = np.stack([np.sin(t) * .385 * r, np.full(97, -.352), np.cos(t) * .285 * r], 1)
    S.path([tuple(p) for p in ring], [.036] * 97, red, 'frill', .012); S.path([tuple(p * (.9, 1, .9) + (0, .045, 0)) for p in ring[::2]], [.02] * 49, red * .8, 'frill', .015)
    S.shape(lambda P: P[..., 1] + .425, (-.6, -.7, -.6), (.6, -.42, .6), dark, 'hole', .002, True)
    # Seams: over the top, down the forehead, around the muzzle, from the corners of the mouth, and where the ears sit.
    S.seam(arc(S, 'x', 38, 158, n=110), gap=.026, wide=.017, r=.0046); S.seam(arc(S, 'z', -72, 72, (0, 0, -.08), n=130), gap=.026, wide=.014, r=.004)
    a = np.linspace(0, 2 * np.pi, 120, dtype=np.float32); S.seam(S.cast(np.stack([.283 * np.sin(a), -.12 + .228 * np.cos(a), 0 * a], 1), np.tile(np.array((0, 0, 1), np.float32), (120, 1)), far=1., solid=True), gap=.026, wide=.013, r=.0036)
    for q in (-1, 1):
        u = np.linspace(0, 1, 20, dtype=np.float32); S.seam(S.cast(np.stack([q * (.235 + .16 * u), -.13 + .15 * u ** 1.6, 0 * u], 1), np.tile(np.array((0, 0, 1), np.float32), (20, 1)), far=1., solid=True), '6e1a1c', gap=.02, wide=.016, r=.0042)
        S.seam(S.cast(np.stack([q * .372 + .062 * np.sin(a), .02 + .056 * np.cos(a), 0 * a], 1), np.tile(np.array((0, 0, 1), np.float32), (120, 1)), far=1., solid=True), 'd8c9a4', gap=.022, wide=.01, r=.003)
    patch(S, (0, .2, 0), (-.62, .62, .42), .062, .052, '2f4a5a', 11); patch(S, (0, -.1, 0), (.95, .12, .3), .06, .075, '5e6a2e', -7)
    brow = [np.array([on(S, q * x, y) for x, y in ((.075, .425), (.13, .462), (.2, .47), (.27, .445), (.31, .405))]) for q in (-1, 1)]
    S.after(lambda s: [s.path([tuple(p + (0, 0, .006)) for p in b], [.012, .02, .023, .019, .008], dark, 'brow', .012) for b in brow]); S.cloth['brow'] = .9
    def more(V, N, C, W, sm):
        x, y, z = V.T; cloth = W > .5
        for q in (-1, 1): m = cloth & (z > .1) & (((x - q * .372) / .06) ** 2 + ((y - .02) / .054) ** 2 < 1) & (N[:, 2] > .1); C[m] = srgb('8c2426') * (.85 + .2 * noise(V[m], 30, 4))[:, None]
        # Rust runs down from the eyes, and people have touched his lower lip for thirty years.
        for q in (-1, 1): m = np.exp(-((x - q * .18) / (.05 + .02 * noise(V * (1, .2, 1), 20, 9))) ** 2) * np.clip((.17 - y) * 6, 0, 1) * np.clip((y + .16) * 5, 0, 1) * (z > .1) * cloth; C *= (1 - .5 * m * (.6 + .4 * noise(V * np.array([1, .1, 1], np.float32), 40, 3)))[:, None]
        m = np.exp(-(((x) / .14) ** 2 + ((y + .31) / .03) ** 2)) * (z > .2); C += (srgb('c4756a') - C) * (m * .5)[:, None]
        for c in eyes: d = np.linalg.norm(V - c, axis=1); m = d < .1015; C[m] = (.035, .016, .012); W[m] = 0; sm[m] = .1
        return C, W, sm
    bake2(S, OUT3, VELVET, tris=9500, mid=4200, far=1500, voxel=.0072, size=2048, paint=shared(S, 91, wear=.24, under='9a7a48', more=more), seed=91, repeat=.09, lump=.008, groove=.007, ext=.035)

os.makedirs(OUT3, exist_ok=True)
for fn in (merry,):
    if not only3 or fn.__name__ in only3: fn()
