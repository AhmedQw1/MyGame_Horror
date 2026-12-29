# The giant of Merry Gas: painted fibreglass, forty winters old. One unit is 3.6 meters. The arm that waves is a part of its own.
# blender -b --factory-startup -P giant.py -- <pictures of the fabrics> <out> [names]
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(HERE + '/heads.py').read(); exec(src[:src.index('def bear():')].replace("exec(open(os.path.dirname(os.path.abspath(__file__)) + '/kit.py').read())", "K = open(HERE + '/kit.py').read().replace(\"os.path.dirname(os.path.abspath(__file__))\", 'HERE').replace('V2 = V + N * push[:, None]', 'V2 = V + N * (push + (S.height(V, N) if hasattr(S, \"height\") else 0))[:, None]'); exec(K)"))
gold, light, red, blue, cream, dark = (srgb(h) for h in ('a87a2c', 'bfa57a', '7c221e', '3c5a68', 'b9ad90', '15110e'))

def chips(V, seed): return fbm(V, 5.5, 4, seed) + .32 * fbm(V, 26, 3, seed + 7)
def old(S, seed, lose=.36, drips=(), more=None):
    """What rain, frost and boys with stones do to a painted figure."""
    def height(V, N): n = chips(V, seed); return -.0045 * np.clip((n - lose) * 18, 0, 1) - .004 * np.clip((n - lose - .16) * 14, 0, 1)
    S.height = height
    def paint(V, N, C, W, sm):
        x, y, z = V.T; C = C.copy(); W[:] = 0; sm[:] = .34
        if more is not None: C, sm = more(V, N, C, sm)
        hole = C.max(1) < .1
        # The sun bleaches what looks up, the shade keeps its color.
        sun = np.clip(N[:, 1] * .55 + .32 + .3 * fbm(V, 3, 3, seed + 1), 0, 1); g = C.mean(1, keepdims=True); C += ((g * .7 + C * .3) * 1.16 + .03 - C) * (sun * .62)[:, None]; C *= (1 + .13 * fbm(V, 14, 3, seed + 2))[:, None]
        # Hair cracks in the paint, a net of them where the sun was.
        q = V + .05 * np.stack([noise(V, 5, seed + k) for k in (11, 12, 13)], -1); net = np.minimum(np.abs(noise(q, 13, seed + 3)), np.abs(noise(q, 17, seed + 4))); crack = np.clip(1 - net / .028, 0, 1) * np.clip(fbm(V, 2.6, 2, seed + 5) * 2.4 + .35, 0, 1); C *= (1 - .62 * crack)[:, None]
        # Water runs down from everything that sticks out and leaves black stripes.
        run = np.clip(noise(V * np.array((1, .07, 1), np.float32), 24, seed + 6) * 1.4 - .25, 0, 1) * np.clip(1 - np.abs(N[:, 1]) * 1.3, 0, 1) * np.clip(.5 + fbm(V, 2.2, 2, seed + 8), 0, 1); C *= (1 - .6 * run)[:, None]
        for a, b, w, L, k in drips: t = np.clip((b - y) / L, 0, 1); thin = np.clip(.45 + 1.5 * noise(V * np.array((1, .05, 1), np.float32), 62, seed + 21), 0, 1); m = np.exp(-((x - a - .014 * noise(V, 9, seed)) / (w * (.7 + t * .5))) ** 2) * np.clip((b - y) * 26, 0, 1) * (1 - t) ** 1.3 * np.clip(z * 12, 0, 1) * k * thin; C += (srgb('4a2412') - C) * m[:, None]
        # Off it comes: the edge curls and is dark, below it the primer, below that bare glass fibre.
        n = chips(V, seed); a = np.clip((n - lose) * 16, 0, 1); e = np.exp(-((n - lose) / .028) ** 2); u = np.clip((n - lose - .16) * 10, 0, 1); C *= (1 - .55 * e * (a < .5))[:, None]; C += (cream * (.82 + .16 * fbm(V, 30, 2, seed + 9))[:, None] - C) * (a * ~hole)[:, None]; C += (srgb('6a6650') * (.8 + .3 * fbm(V * np.array((1, 3, 1), np.float32), 40, 2, seed + 10))[:, None] - C) * (u * ~hole)[:, None]; sm -= .2 * a
        # Green from below and in every fold that stays wet, dirt from the road.
        road = np.clip(.62 - y, 0, 1) * np.clip(.7 + fbm(V, 5, 3, seed + 16), 0, 1.2); C += (srgb('4c4234') - C) * np.clip(road * .8, 0, .7)[:, None]; wet = np.clip(-N[:, 1] * .7 + .1 + .7 * fbm(V, 6, 3, seed + 14), 0, 1) * .5 + np.clip(.34 - y, 0, 1) * 1.1 * np.clip(.6 + fbm(V, 8, 2, seed + 15), 0, 1); C += (srgb('2f3a22') - C) * np.clip(wet * .75, 0, .8)[:, None]
        C[hole] *= .5; return np.clip(C, 0, 1), W, np.clip(sm, .06, .5)
    return paint
def seamline(V, C): """The two halves of the mold.""" ; m = np.exp(-(V[:, 2] / .0045) ** 2); C *= (1 - .55 * m)[:, None]; return C

def sculpt(S, *names):
    for n in names: S.cloth[n] = 0.
def giant():
    S = Soft('Merry_giant'); sculpt(S, 'body', 'cloth', 'shoe', 'sole', 'head', 'inner', 'muzzle', 'nose', 'eye', 'brow', 'glove', 'bow', 'cap', 'hole', 'mouth', 'tooth', 'lips', 'tool', 'button')
    for q in (-1, 1):
        S.ell((.155*q, .075, .07), (.12, .085, .205), red, 'shoe', .02); S.box((.155*q, .02, .07), (.118, .024, .2), .02, srgb('1c1613'), 'sole', .004); S.cap((.14*q, .13, 0), (.145*q, .46, 0), .082, .118, blue, 'cloth', .05); S.ell((.14*q, .175, 0), (.108, .03, .108), blue * 1.25, 'cloth', .008)
    S.ell((0, .7, .0), (.335, .345, .285), blue, 'cloth', .09); S.ell((0, 1.0, -.01), (.262, .25, .215), gold, 'body', .1); S.ell((0, 1.17, -.01), (.17, .11, .15), gold, 'body', .06)
    # The dungarees go on over it: a bib, two straps with buttons, a pocket for a rag.
    base = [p for p in S.parts if p.bone in ('body', 'cloth')]; skin = lambda P: S._add(np.full(P.shape[:-1], 9., np.float32), base, P)
    def bib(P): return np.maximum(skin(P) - .011, np.maximum(np.abs(P[..., 0]) - (.175 - .1 * np.clip(P[..., 1] - .85, 0, 1)), np.maximum(P[..., 1] - 1.035, .6 - P[..., 1]) + 9. * (P[..., 2] < 0)))
    def waist(P): return np.maximum(skin(P) - .010, P[..., 1] - .805 - .012 * np.sin(P[..., 0] * 9))
    def strap(P): return np.maximum(skin(P) - .014, np.maximum(np.abs(np.abs(P[..., 0]) - .148 + .06 * np.clip(1.1 - P[..., 1], -1, 1) * (P[..., 2] < 0)) - .028, .8 - P[..., 1]))
    def pocket(P): return np.maximum(skin(P) - .02, np.maximum(np.abs(P[..., 0]) - .085, np.abs(P[..., 1] - .9) - .062) + 9. * (P[..., 2] < 0))
    S.shape(waist, (-.4, .5, -.35), (.4, .82, .35), blue, 'cloth', .006); S.shape(bib, (-.2, .6, 0), (.2, 1.05, .35), blue * 1.08, 'cloth', .006); S.shape(strap, (-.25, .78, -.3), (.25, 1.35, .3), blue * 1.12, 'cloth', .005); S.shape(pocket, (-.1, .83, 0), (.1, .97, .35), blue * 1.2, 'cloth', .004)
    for q in (-1, 1): S.ell((.148*q, 1.0, .205), (.024, .024, .016), srgb('a08a50'), 'button', .003)
    # The arm at his side holds what he sold. It has lost two of its fingers.
    S.path([(.21, 1.09, -.01), (.44, .92, .0), (.42, .72, .17)], [.092, .082, .07], gold, 'body', .04); S.path([(.427, .752, .135), (.417, .715, .172)], [.088, .092], cream, 'glove', .01); S.ell((.405, .655, .225), (.082, .09, .08), cream, 'glove', .02)
    for k, (dx, dy) in enumerate(((.0, .05), (.0, .0))): S.path([(.45, .66 + dy, .24), (.43, .65 + dy, .31), (.36, .64 + dy, .305)], [.032, .031, .024], cream, 'glove', .012)
    S.path([(.36, .72, .22), (.35, .76, .27)], [.034, .026], cream, 'glove', .015); S.box((.395, .655, .285), (.03, .1, .036), .012, srgb('2a2826'), 'tool', .004, rot(0, 0, 4)); S.box((.4, .77, .3), (.04, .045, .07), .016, srgb('5a1a16'), 'tool', .008, rot(-10, 0, 0)); S.path([(.4, .785, .36), (.4, .8, .45), (.4, .76, .53)], [.02, .018, .017], srgb('5d5a54'), 'tool', .004)
    # The shoulder where the other arm turns.
    S.path([(-.17, 1.08, -.01), (-.262, 1.075, -.01)], [.095, .09], gold, 'body', .04)
    for q in (-1, 1): S.ell((.1*q, 1.212, .175), (.105, .068, .045), red, 'bow', .012, rot(0, 14*q, 8*q))
    S.ell((0, 1.212, .195), (.036, .04, .035), red * .85, 'bow', .006)
    # The head.
    S.ell((0, 1.52, 0), (.365, .325, .315), gold, 'head', .05)
    for q in (-1, 1): S.ell((.215*q, 1.405, .13), (.15, .13, .13), gold, 'head', .06); S.ell((.31*q, 1.775, -.03), (.125, .125, .062), gold, 'head', .04); S.ell((.315*q, 1.775, .022), (.078, .078, .03), light * .8, 'inner', .012)
    S.ell((.42, 1.86, -.03), (.055, .05, .1), gold, 'hole', .01, None, True); S.ell((0, 1.4, .215), (.225, .15, .15), light, 'muzzle', .035); S.ell((0, 1.505, .368), (.066, .05, .046), red, 'nose', .008)
    for q in (-1, 1): S.ell((.128*q, 1.615, .225), (.09, .108, .075), srgb('c9c0a6'), 'eye', .006)
    S.shape(lambda P: np.maximum(np.linalg.norm((P - np.array((.128, 1.618, .222), np.float32)) / np.array((1.08, 1.06, 1.1), np.float32), axis=-1) - .098, 1.655 - P[..., 1] + .25 * (P[..., 0] - .128)), (0, 1.5, .1), (.3, 1.75, .35), gold * .9, 'head', .006)
    for q in (-1, 1): S.path([(.045*q, 1.74, .262), (.13*q, 1.768, .245), (.215*q, 1.735, .2)], [.016, .024, .012], srgb('2c1c12'), 'brow', .01)
    grin(S, 1.335, 1.7, .185, .066, depth=.075, col=(.03, .016, .014), zmin=.1); teeth(S, 9, up=True, low=False, long=.62, col='b7a981', deep=.016, skip=(2,), seed=4)
    # A cap from the days when somebody came out and washed the windows for you.
    R = rot(6, 0, -9); S.ell((.05, 1.875, .0), (.205, .07, .2), red, 'cap', .01, R); S.shape(lambda P: np.maximum(np.hypot((P[..., 0] - .045) / .19, (P[..., 2] - .005) / .185) * .187 - .187, np.abs(P[..., 1] - 1.835 + .155 * (P[..., 0] - .045)) - .034), (-.2, 1.7, -.2), (.3, 1.95, .25), cream * .8, 'cap', .008)
    S.shape(lambda P: np.maximum(np.maximum(np.hypot((P[..., 0] - .045) / .17, (P[..., 2] - .14) / .15) * .16 - .16, .12 - P[..., 2]), np.abs(P[..., 1] - 1.815 + .155 * (P[..., 0] - .045) + .35 * (P[..., 2] - .17)) - .009), (-.2, 1.7, .1), (.3, 1.95, .32), srgb('241d1a'), 'cap', .004)
    # Somebody drove into him once, or shot at him. Inside he is hollow.
    S.shape(lambda P: np.linalg.norm((P - np.array((-.215, .6, .19), np.float32)) / np.array((.085, .11, .1), np.float32), axis=-1) * .09 - .09 + .02 * fbm(P, 16, 3, 5), (-.35, .45, .05), (-.1, .75, .32), dark * .4, 'hole', .003, True)
    S.shape(lambda P: np.linalg.norm((P - np.array((.17, 1.79, -.2), np.float32)) / np.array((.06, .05, .08), np.float32), axis=-1) * .06 - .06, (.1, 1.7, -.3), (.25, 1.9, -.1), dark * .4, 'hole', .003, True)
    def more(V, N, C, sm):
        x, y, z = V.T
        for q in (-1, 1):
            c = np.array((.128 * q, 1.615), np.float32); d = np.hypot((x - c[0]) / .09, (y - c[1]) / .108); eye = (d < 1.02) & (z > .24) & (C.min(1) > .5)
            # One eye still looks at the road. From the other one the paint fell years ago.
            px, py = x - c[0] + .018, y - c[1] + .012; r = np.hypot(px, py * .85); iris = eye & (r < .05); 
            if q > 0: C[iris] = srgb('4a5a30'); C[eye & (r < .03)] = dark; C[eye & (r > .046) & (r < .052)] = dark * 1.5; g = np.hypot(px + .012, py - .016) < .008; C[eye & g] = .75
            else: k = iris & (fbm(V, 24, 3, 77) > .12); C[k] = srgb('4d5a62'); C[iris & ~k] = srgb('8d8468')
        lips = (np.abs(S.mouth(V)) < .017) & (z > .16) & (y > 1.2) & (y < 1.48); C[lips] = red * .9
        # The name on his chest, and what is left of a stripe on the shoes.
        m = (np.abs(x) < .075) & (np.abs(y - .925) < .022) & (z > .15); C[m] = cream; k = m & (np.abs(np.sin((x + .003) * 210 + 3 * np.sin(x * 90))) > .72) & (np.abs(y - .925) < .012); C[k] = red
        stitch = np.exp(-((np.abs(x) - .165) / .003) ** 2) * (np.abs(y - .92) < .1) * (z > .1) * (np.sin(y * 420) > -.2); C += (srgb('8a7a4c') - C) * (stitch * .8)[:, None]
        # Birds.
        top = np.clip((y - 1.86) * 9, 0, 1) * np.clip(N[:, 1], 0, 1) + np.exp(-((x - .1) / .05) ** 2) * (y > 1.74) * .5; w = np.clip(noise(V * np.array((1, .22, 1), np.float32), 30, 31) * 3 - .9, 0, 1) * np.clip(top, 0, 1); C += (srgb('c4c0b2') - C) * w[:, None]
        return seamline(V, C), sm
    bake2(S, OUT3, VELVET, tris=11000, mid=5200, far=1600, voxel=.0056, size=2048, paint=old(S, 41, drips=((.128, 1.54, .03, .3, .8), (-.128, 1.54, .034, .42, .9), (.17, 1.36, .02, .22, .6), (-.2, .5, .05, .3, .8), (.148, .99, .012, .2, .7), (-.148, .99, .012, .24, .7)), more=more), seed=41, repeat=.2, ext=.03, dirt=.4)

def arm():
    """It turns around its shoulder, the middle of the model. He waves with four fingers."""
    S = Soft('Merry_giant_arm'); sculpt(S, 'body', 'glove', 'iron')
    S.path([(0, 0, 0), (-.2, .1, .01), (-.27, .36, .03)], [.088, .082, .068], gold, 'body', .04); S.path([(-.262, .33, .028), (-.273, .375, .031)], [.086, .09], cream, 'glove', .01); S.ell((-.285, .465, .035), (.095, .1, .055), cream, 'glove', .02)
    for a, L in ((-34, .15), (-8, .175), (17, .165)): t = math.radians(a); p = np.array((-.285 + .07 * math.sin(t), .465 + .075 * math.cos(t), .035)); d = np.array((math.sin(t), math.cos(t), .0)); S.path([tuple(p), tuple(p + d * L * .5 + (0, 0, .004)), tuple(p + d * L + (0, 0, .022))], [.036, .036, .027], cream, 'glove', .014)
    S.path([(-.215, .44, .045), (-.155, .475, .062), (-.12, .53, .075)], [.036, .034, .025], cream, 'glove', .016)
    def more(V, N, C, sm):
        x, y, z = V.T; back = (z < 0) & (y > .4)
        for k in (-.035, 0, .035): m = np.exp(-((x + .285 - k) / .005) ** 2) * (np.abs(y - .47) < .05) * back; C *= (1 - .7 * m)[:, None]
        return C, sm
    bake2(S, OUT3, VELVET, tris=3000, mid=1500, far=600, voxel=.0056, size=1024, paint=old(S, 57, lose=.33, more=more), seed=57, repeat=.2, ext=.03, dirt=.4)
os.makedirs(OUT3, exist_ok=True)
for fn in (giant, arm):
    if not only3 or fn.__name__ in only3: fn()
