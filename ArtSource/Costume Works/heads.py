# The eight mascot heads of Hollow & Sons. A head is one meter wide around its own middle and looks along +z.
# blender -b --factory-startup -P heads.py -- <pictures of the fabrics> <out> [names]
import sys, os
exec(open(os.path.dirname(os.path.abspath(__file__)) + '/kit.py').read())
SURF, OUT3, *only3 = sys.argv[sys.argv.index('--') + 1:]
TEDDY, VELVET, LINEN, CORD = (SURF + '/' + n + '_color.jpg' for n in ('curly_teddy_natural', 'velour_velvet', 'rough_linen', 'ribbed_corduroy'))

def arc(S, plane, a0, a1, c=(0, 0, 0), n=60, x=0.):
    """Points on the skin along a cut through the head. plane 'x': front over the top to the back. 'z': from ear to ear. 'y': around."""
    t = np.radians(np.linspace(a0, a1, n)).astype(np.float32); o = np.zeros_like(t)
    d = np.stack([o, np.sin(t), np.cos(t)], 1) if plane == 'x' else np.stack([np.sin(t), np.cos(t), o], 1) if plane == 'z' else np.stack([np.sin(t), o, np.cos(t)], 1)
    c = np.array(c, np.float32) + np.array((x, 0, 0), np.float32); return S.cast(np.tile(c, (n, 1)), d, solid=True)
def neck(S, y=-.36, r=.3, col='1c1614'):
    """The hole a head goes into, with a hem around it."""
    S.cap((0, y - .3, -.03), (0, y + .02, -.03), r, r * .9, srgb(col), 'hole', .02, True); S.neck = (y, r); t = np.linspace(0, 2 * np.pi, 90, dtype=np.float32); c = np.array((0, y - .02, -.03), np.float32)
    P = S.cast(np.tile(c, (90, 1)) + np.stack([np.sin(t) * (r + .035), 0 * t, np.cos(t) * (r + .035)], 1) * 1, np.tile(np.array((0, -1, 0), np.float32), (90, 1)), solid=True); S.seam(P, gap=.045, wide=.016); return S
def lid(S, c, r, look, col, down=.15, k=.012):
    """A cloth eyelid over the top of an eye. down: how far it hangs into the look."""
    c = np.array(c, np.float32); look = unit(look); up = unit(np.array((0, 1, 0), np.float32) - look * look[1]); cut = unit(up - look * down)
    def f(P): q = P - c; return np.maximum(np.linalg.norm(q, axis=-1) - r * 1.13, -(q @ cut) + r * .12)
    S.shape(f, c - r * 1.3, c + r * 1.3, col, 'lid', k); return S
def patch(S, at, d, w, h, col, turn=0, thread='c9bfa8'):
    """A sewn-on piece of other cloth: remembered for the paint, with stitches all around."""
    p = S.cast(np.array([at], np.float32), np.array([d], np.float32), solid=True)[0]; N = S.normal(p[None])[0]; u = unit(np.cross((0, 1, 0), N)); v = np.cross(N, u); a = math.radians(turn); u, v = u * math.cos(a) + v * math.sin(a), v * math.cos(a) - u * math.sin(a)
    ring = [(sx * w * (1 - abs(t) ** 6 * .08), sy * h) for sx, sy, t in []]; pts = []
    for (x0, y0), (x1, y1) in (((-w, -h), (w, -h * .92)), ((w, -h * .92), (w * .94, h)), ((w * .94, h), (-w * .97, h * .95)), ((-w * .97, h * .95), (-w, -h))):
        for t in np.linspace(0, 1, 12, endpoint=False): pts.append(p + u * (x0 + (x1 - x0) * t) + v * (y0 + (y1 - y0) * t) + N * .1)
    pts = np.array(pts + pts[:1], np.float32); Q = S.cast(pts, np.tile(N, (len(pts), 1)), far=.25, solid=True); S.seam(Q, thread, .03, .013); S.patches = getattr(S, 'patches', []) + [(p, u.astype(np.float32), v.astype(np.float32), N, w, h, srgb(col))]; return S
def shared(S, seed, dirt='3a2c1c', wear=.35, under='a89878', more=None):
    """What years in a shed do: bald spots, damp from below, dust from above, stains that ran down."""
    D, U = srgb(dirt), srgb(under)
    def paint(V, N, C, W, sm):
        x, y, z = V.T; cloth = W > .5
        for p, u, v, n, w, h, col in getattr(S, 'patches', []):
            q = V - p; m = (np.abs(q @ u) < w) & (np.abs(q @ v) < h) & (np.abs(q @ n) < .09) & cloth; C[m] = col * (.85 + .3 * (np.sin((q @ u)[m] * 190) * np.sin((q @ v)[m] * 190) > 0))[:, None]; W[m] = .35
        bald = np.clip((fbm(V, 4.6, 3, seed) - (.62 - wear)) * 5, 0, 1) * cloth; C += (U * .62 - C) * (bald * .55)[:, None]; W *= 1 - .55 * bald
        low = np.clip((-.12 - y) * 2.6, 0, 1) * cloth * (.55 + .45 * noise(V, 7, seed + 1)); C += (D * .5 - C) * (low * .75)[:, None]
        run = np.clip(noise(V * np.array([1, .16, 1], np.float32), 15, seed + 2) - .3, 0, 1) * cloth * np.clip(.7 - np.abs(N[:, 1]), 0, 1); C *= (1 - .75 * run)[:, None]
        dust = np.clip(N[:, 1] - .35, 0, 1) * cloth; C += (np.array((.42, .4, .37), np.float32) - C) * (dust * .3)[:, None]; C *= (1 + .16 * fbm(V, 24, 2, seed + 4) * cloth)[:, None]
        if more is not None: C, W, sm = more(V, N, C, W, sm)
        return np.clip(C, 0, 1), W, sm
    return paint

def bear():
    S = Soft('Mascot_0'); f, lt = srgb('c4811f'), srgb('d8b67e'); S.ell((0, .03, -.03), (.465, .43, .43), f, 'fur', .08).ell((0, -.15, .05), (.475, .29, .39), f, 'fur', .1)
    for q in (-1, 1): S.ell((.365*q, .37, -.04), (.17, .17, .075), f, 'fur', .035).ell((.372*q, .365, .025), (.108, .108, .035), lt * .85, 'inner', .012); S.ell((.27*q, -.12, .33), (.13, .11, .09), f, 'fur', .05)
    S.ell((0, -.1, .345), (.24, .185, .17), lt, 'muzzle', .035); S.ell((0, -.005, .515), (.088, .062, .052), srgb('a01a22'), 'nose', .012); S.cloth.update(nose=0.)
    e = [((-.19, .135, .385), (-.2, .02, 1)), ((.19, .135, .385), (.2, .02, 1))]
    for c, l in e: lid(S, c, .082, l, f * .9, .2)
    grin(S, -.2, 1.15, .345, .062); teeth(S, 12, long=.78); neck(S)
    for c, l in e: S.eye2(c, .082, l, '6a3a12')
    S.seam(arc(S, 'x', 33, 170)); S.seam(arc(S, 'z', -52, 52, (0, 0, -.12))); S.seam(arc(S, 'x', 2, -6, n=12), stitch=False); patch(S, (.1, .2, 0), (.55, .55, .6), .085, .07, '7a2028', 14)
    bake2(S, OUT3, TEDDY, paint=shared(S, 3), seed=3)

def rabbit():
    S = Soft('Mascot_1'); f, pk, lt = srgb('b9afa0'), srgb('b8716c'), srgb('d6ccb9'); S.ell((0, .02, -.03), (.415, .435, .41), f, 'fur', .08).ell((0, -.16, .04), (.4, .27, .37), f, 'fur', .1)
    for q in (-1, 1): S.ell((.13*q, -.11, .345), (.165, .135, .13), lt, 'muzzle', .03)
    S.ell((0, -.215, .32), (.12, .08, .12), lt, 'muzzle', .03).ell((0, -.005, .47), (.05, .037, .035), srgb('8e3a3c'), 'nose', .01); S.cloth.update(nose=0.)
    S.path([(-.17, .36, -.05), (-.23, .62, -.07), (-.25, .86, -.07), (-.22, 1.04, -.03)], [.085, .105, .09, .035], f, 'fur', .04); S.path([(-.175, .44, .02), (-.232, .63, .025), (-.248, .84, .01)], [.03, .058, .038], pk, 'inner', .014)
    S.path([(.17, .36, -.05), (.25, .58, -.06), (.36, .7, .03), (.42, .6, .16), (.43, .46, .2)], [.085, .1, .092, .08, .035], f, 'fur', .04); S.path([(.18, .44, .02), (.262, .585, .03), (.33, .625, .1)], [.03, .052, .03], pk, 'inner', .014)
    e = [((-.185, .15, .33), (-.35, .04, 1)), ((.185, .15, .33), (.35, .04, 1))]; lid(S, e[1][0], .07, e[1][1], f * .88, .45); grin(S, -.235, .95, .3, .045, zmin=.1)
    S.after(lambda s: [s.box((.043*q, -.255, .425), (.038, .062, .018), .014, srgb('d2c7a8') * (.95 + .05 * q), 'tooth', .004, rot(-4, 6*q, 3*q)) for q in (-1, 1)]); S.cloth['tooth'] = 0.; neck(S)
    S.eye2(e[0][0], .07, e[0][1], '7c1f1c', pupil=.36); S.eye2(e[1][0], .07, e[1][1], '7c1f1c', pupil=.36)
    S.seam(arc(S, 'x', 40, 170)); S.seam(arc(S, 'z', -44, 44, (0, 0, -.14))); S.seam(arc(S, 'x', -3, -22, n=16), 'a34744', .02, .012); patch(S, (-.1, 0, 0), (-1, .1, .35), .08, .09, '3f5a6c', -8)
    bake2(S, OUT3, TEDDY, paint=shared(S, 11, wear=.4), seed=11, tris=4800)

def pig():
    S = Soft('Mascot_2'); f, lt = srgb('bd7a74'), srgb('cf9288'); S.ell((0, .01, -.03), (.48, .435, .43), f, 'skin', .08).ell((0, -.17, .04), (.47, .27, .38), f, 'skin', .1)
    for q in (-1, 1): S.ell((.27*q, -.1, .3), (.15, .125, .11), lt, 'skin', .06); S.path([(.3*q, .32, .02), (.4*q, .47, .06), (.44*q, .45, .2), (.42*q, .33, .28)], [.1, .085, .06, .015], f * .93, 'ear', .03)
    def snout(P): r = np.linalg.norm((P[..., :2] - np.array((0, -.055), np.float32)) / np.array((1.12, .9), np.float32), axis=-1) - .15 - .02 * (P[..., 2] > .5); return np.maximum(r, np.maximum(P[..., 2] - .585, .2 - P[..., 2]))
    S.shape(snout, (-.2, -.25, .2), (.2, .12, .6), lt * .96, 'snout', .045)
    for q in (-1, 1): S.ell((.062*q, -.045, .59), (.03, .046, .05), srgb('2a1210'), 'hole', .014, None, True)
    e = [((-.2, .165, .345), (-.25, .02, 1)), ((.2, .165, .345), (.25, .02, 1))]
    for (c, l), d in zip(e, (.65, .3)): lid(S, c, .066, l, f * .85, d)
    grin(S, -.29, .75, .36, .045, zmin=.1); teeth(S, 10, up=False, long=.8, col='c9b98e', seed=4); S.after(lambda s: [s.path([(.235*q, -.235, .375), (.262*q, -.17, .425), (.255*q, -.09, .44)], [.026, .02, .004], srgb('d3c69f'), 'tooth', .004) for q in (-1, 1)]); neck(S)
    for c, l in e: S.eye2(c, .066, l, '3a4d2a')
    S.seam(arc(S, 'x', 30, 170)); S.seam(arc(S, 'z', -56, 56, (0, 0, -.1))); t = np.linspace(0, 2 * np.pi, 60, dtype=np.float32); S.seam(S.cast(np.stack([.185 * np.sin(t), -.055 + .152 * np.cos(t), 0 * t], 1), np.array((0, 0, 1), np.float32), solid=True) if False else S.cast(np.tile(np.array((0, -.055, .36), np.float32), (60, 1)), np.stack([np.sin(t), np.cos(t), 0 * t + .02], 1), far=.5, solid=True), gap=.04); patch(S, (0, .1, 0), (-.7, .55, .45), .09, .075, '8c7a3a', 20)
    bake2(S, OUT3, VELVET, paint=shared(S, 21, under='8a6a58', wear=.3), seed=21, repeat=.6, rough=.5, lump=.014)

def cat():
    S = Soft('Mascot_3'); f, lt, pk = srgb('2f2b2d'), srgb('56504c'), srgb('8a4648'); S.ell((0, .0, -.03), (.475, .415, .42), f, 'fur', .08).ell((0, -.15, .04), (.46, .26, .37), f, 'fur', .1)
    for q in (-1, 1):
        S.cap((.29*q, .28, -.02), (.375*q, .62, -.02), .17, .018, f, 'fur', .05, flat=(1, 1, .5)); S.cap((.3*q, .32, .045), (.368*q, .54, .02), .1, .01, pk, 'inner', .012, flat=(1, 1, .42)); S.ell((.115*q, -.1, .365), (.145, .115, .11), lt, 'muzzle', .03); S.cap((.4*q, -.14, .1), (.55*q, -.22, .08), .1, .015, f, 'fur', .06)
    S.ell((0, -.02, .475), (.045, .032, .03), srgb('a5605c'), 'nose', .01); S.cloth.update(nose=0.); e = [((-.195, .12, .34), (-.28, .02, 1)), ((.195, .12, .34), (.28, .02, 1))]
    for c, l in e: lid(S, c, .085, l, f * .9, .35)
    grin(S, -.2, 1.0, .385, .07); teeth(S, 18, long=.72, sharp=True, wide=.95, col='d4cab0', seed=7); neck(S)
    for c, l in e: S.eye2(c, .085, l, 'b8a41e', white='b9b04a', pupil=.62, slit=True, veins=False)
    for q in (-1, 1):
        for k in range(3): S.cone((.2*q, -.09 - .022 * k, .43), (.62*q, -.02 - .085 * k, .5 - .02 * k), .0065, srgb('b8b0a0'), 'whisker', 3, (0, -.035, 0), 2, .001)
    S.cloth['whisker'] = 0.; S.seam(arc(S, 'x', 30, 170)); S.seam(arc(S, 'x', -3, -16, n=14), '7d7468', .02, .012); S.seam(arc(S, 'z', -50, 50, (0, 0, -.12))); patch(S, (0, .1, 0), (.75, .5, .4), .08, .08, '6a5a2c', -12)
    bake2(S, OUT3, TEDDY, paint=shared(S, 31, under='6a6056', wear=.3), seed=31, tris=4900)

def duck():
    S = Soft('Mascot_4'); f, bk = srgb('c9981c'), srgb('bb5a14'); S.ell((0, .03, -.04), (.445, .455, .43), f, 'fur', .08).ell((0, -.18, .02), (.42, .27, .37), f, 'fur', .1)
    for q in (-1, 1): S.ell((.28*q, -.1, .26), (.14, .13, .11), f, 'fur', .06)
    S.path([(0, .46, -.02), (.02, .6, .0), (.1, .68, .04)], [.05, .04, .012], f, 'fur', .03).path([(-.04, .46, -.04), (-.08, .57, -.05), (-.17, .6, -.04)], [.045, .034, .01], f, 'fur', .03).path([(.03, .45, -.07), (.07, .55, -.12), (.06, .62, -.2)], [.045, .032, .01], f, 'fur', .03)
    def bill(y0, r, th, up):
        def fn(P): x, y, z = P[..., 0], P[..., 1], P[..., 2]; t = np.clip((z - .3) / .36, 0, 1); w = r * (1.0 + .18 * np.sin(t * 2.6)) ; mid = y0 + up * t * t - x * x * .55; q = np.sqrt((x / w) ** 2 + ((z - .34) / .34) ** 2); return np.maximum((np.abs(y - mid) - th * np.sqrt(np.clip(1.1 - q * q, .02, 1))) , (q - 1) * r * .7)
        return fn
    S.shape(bill(-.055, .25, .05, .075), (-.32, -.2, .1), (.32, .16, .72), bk, 'bill', .02).shape(bill(-.155, .215, .034, -.01), (-.3, -.3, .1), (.3, .0, .7), bk * .82, 'bill', .02); S.cloth.update(bill=.12)
    for q in (-1, 1): S.ell((.055*q, .02, .56), (.014, .02, .03), srgb('32140a'), 'hole', .008, None, True)
    S.after(lambda s: s.ell((0, -.115, .4), (.15, .02, .17), srgb('7a1a1c'), 'tongue', .01)); S.cloth['tongue'] = 0.; e = [((-.185, .175, .335), (-.28, 0, 1)), ((.185, .175, .335), (.28, 0, 1))]
    for (c, l), d in zip(e, (.12, .7)): lid(S, c, .088, l, f * .85, d)
    neck(S)
    for c, l in e: S.eye2(c, .088, l, '1d3f5c', pupil=.4)
    S.seam(arc(S, 'x', 36, 170)); S.seam(arc(S, 'z', -50, 50, (0, 0, -.14))); patch(S, (0, .0, 0), (1, .1, .35), .085, .08, '2c5a52', 9); patch(S, (0, .1, 0), (-.5, .75, .35), .06, .06, 'a5272c', -20)
    bake2(S, OUT3, TEDDY, paint=shared(S, 41, under='a08850', wear=.3), seed=41)

def clown():
    S = Soft('Mascot_5'); f, hair, red = srgb('b7b2a4'), srgb('2f6a55'), srgb('a3161f'); S.ell((0, .03, -.04), (.43, .46, .42), f, 'skin', .08).ell((0, -.17, .03), (.42, .28, .37), f, 'skin', .1); rng = np.random.default_rng(5)
    for q in (-1, 1):
        S.ell((.27*q, -.08, .295), (.12, .11, .1), srgb('b0635a'), 'skin', .06)
        for k in range(17): a, b = rng.uniform(-.24, .27), rng.uniform(-.2, .16); r = rng.uniform(.07, .115); S.ell((q * (.43 + rng.uniform(-.02, .12)), .1 + a, -.04 + b), (r, r, r), hair * rng.uniform(.75, 1.15), 'hair', .025)
    S.ell((0, .02, .45), (.098, .095, .095), red, 'nose', .006); S.cloth.update(nose=0.)
    e = [((-.17, .185, .335), (-.22, 0, 1)), ((.17, .185, .335), (.22, 0, 1))]
    for (c, l), d in zip(e, (.3, .1)): lid(S, c, .073, l, f * .9, d)
    grin(S, -.2, 1.35, .32, .072); lipf = S.mouth
    def lips(P): d = np.abs(lipf(P)) - .03; return np.maximum(d, np.maximum(np.abs(S.solid(P)) - .022, .05 - P[..., 2]))
    teeth(S, 11, long=.7, seed=9, col='c9bc92', skip=(3,)); S.after(lambda s: s.shape(lips, (-.4, -.33, 0), (.4, .06, .6), red, 'lips', .012)); S.cloth['lips'] = .25; neck(S)
    for c, l in e: S.eye2(c, .073, l, '20506e', pupil=.3)
    S.seam(arc(S, 'x', 28, 170)); S.seam(arc(S, 'z', -58, 58, (0, 0, -.12)))
    def more(V, N, C, W, sm):
        x, y, z = V.T; front = (z > .1) & (W > .5)
        for c, l in e:
            u = np.abs(x - c[0]) / .075; v = np.abs(y - c[1] + .0) / .2; star = front & (u + v < 1.12) & (y < c[1] + .22); C[star] = srgb('23405a') * (.8 + .3 * noise(V[star], 30, 2))[:, None]
            brow = front & (np.abs(y - (c[1] + .245 - 5 * (x - c[0]) ** 2)) < .016) & (np.abs(x - c[0]) < .09); C[brow] = (.05, .03, .03)
        return C, W, sm
    bake2(S, OUT3, LINEN, paint=shared(S, 51, under='7e7568', wear=.22, more=more), seed=51, repeat=.5, rough=.6, tris=5000)

def frog():
    S = Soft('Mascot_6'); f, lt = srgb('4f7a35'), srgb('a3a35a'); S.ell((0, -.05, -.04), (.5, .36, .43), f, 'skin', .08).ell((0, -.2, .05), (.485, .21, .4), lt, 'belly', .07)
    for q in (-1, 1): S.ell((.255*q, .25, .1), (.165, .165, .155), f, 'skin', .06); S.ell((.05*q, .03, .43), (.012, .016, .03), srgb('16200e'), 'hole', .01, None, True)
    e = [((-.262, .265, .19), (-.25, .06, 1)), ((.262, .265, .19), (.25, .06, 1))]
    for (c, l), d in zip(e, (.18, .5)): lid(S, c, .105, l, f * .85, d)
    grin(S, -.2, .55, .455, .055, .09, zmin=-.02); S.after(lambda s: s.path([(.05, -.2, .3), (.07, -.2, .42), (.09, -.27, .475), (.1, -.35, .47)], [.075, .075, .066, .05], srgb('93262a'), 'tongue', .01)); S.cloth['tongue'] = 0.; neck(S, -.32)
    for c, l in e: S.eye2(c, .105, l, '9a7a14', pupil=.45, white='c9c08e')
    S.seam(arc(S, 'x', 12, 170)); S.seam(arc(S, 'z', -28, 28, (0, 0, -.1))); patch(S, (0, 0, 0), (-1, .25, .25), .085, .075, '7a4a26', 12)
    def more(V, N, C, W, sm):
        spot = (fbm(V, 5.5, 2, 77) > .33) & (V[:, 1] > -.12) & (W > .5); C[spot] *= .55; return C, W, sm
    bake2(S, OUT3, CORD, paint=shared(S, 61, under='8a8a5a', wear=.25, more=more), seed=61, repeat=.45, rough=.7)

def wolf():
    S = Soft('Mascot_7'); f, lt = srgb('6e6a66'), srgb('a59c8c'); S.ell((0, .03, -.05), (.425, .415, .4), f, 'fur', .08).ell((0, -.13, .0), (.42, .27, .36), f, 'fur', .1).cap((0, -.07, .2), (0, -.115, .5), .19, .115, f * 1.08, 'fur', .07).cap((0, -.19, .2), (0, -.21, .45), .14, .085, lt, 'muzzle', .04)
    S.ell((0, -.045, .605), (.06, .045, .045), srgb('151314'), 'nose', .012); S.cloth.update(nose=0.)
    for q in (-1, 1):
        S.cap((.26*q, .3, -.05), (.33*q, .66, -.06), .145, .012, f, 'fur', .05, flat=(1, 1, .5)); S.cap((.27*q, .34, .01), (.325*q, .57, -.02), .085, .008, srgb('6a3c3a'), 'inner', .012, flat=(1, 1, .42))
        for k in range(4): S.cap((.37*q, -.02 - .09 * k, .04 - .02 * k), ((.55 - .03 * k)*q, -.09 - .11 * k, .0 - .02 * k), .085, .01, f * (.9 + .06 * k), 'fur', .04)
    S.ell((.37, .5, -.05), (.05, .07, .1), f, 'fur', .015, None, True)
    def flat(P): y = P[..., 1]; z = P[..., 2]; c = -.175 + .5 * np.clip(.42 - z, 0, 1) ** 2 * .6; h = .042 * np.clip((z - .08) / .1, 0, 1); return np.abs(y - c) - h
    S.shape(lambda P: np.maximum(np.maximum(flat(P), -S.solid(P) - .07), .1 - P[..., 2]), (-.4, -.3, .1), (.4, .1, .7), (.02, .008, .01), 'mouth', .01, True); S.mouth = flat; S.mouthcol = np.array((.022, .008, .01), np.float32); rng = np.random.default_rng(3)
    def bite(s):
        for up in (1, -1):
            for k in range(17):
                a = math.radians(-78 + k * 156 / 16); d = np.array([[math.sin(a), 0, math.cos(a) + .15]], np.float32); p = S.cast(np.array([[0, -.175, .3]], np.float32), d, far=.6, solid=True)[0]
                if p[2] < .17: continue
                c = -.175 + .3 * max(0, .42 - p[2]) ** 2; q = p - unit(d[0]) * .03; big = 1.7 if k in (6, 10) else 1; L = .04 * big * rng.uniform(.8, 1.15); s.cap((q[0], c + up * .046, q[2]), (q[0], c + up * (.046 - L), q[2] + .006), .0165 * (1.15 if big > 1 else 1), .003, srgb('cbbf9e') * rng.uniform(.75, 1.05), 'tooth', .004)
    S.after(bite); S.cloth['tooth'] = 0.; good, lost = ((-.185, .145, .295), (-.3, .05, 1)), ((.185, .145, .3), (.3, .05, 1)); lid(S, good[0], .072, good[1], f * .85, .5); neck(S); S.eye2(good[0], .072, good[1], 'b06a10', pupil=.34)
    p = S.cast(np.array([lost[0]], np.float32) * np.array((1, 1, 0), np.float32), np.array([[0, 0, 1]], np.float32), solid=True)[0]; n = S.normal(p[None])[0]; u = unit(np.cross((0, 1, 0), n)); v = np.cross(n, u)
    for a in (45, -45):
        d = u * math.cos(math.radians(a)) + v * math.sin(math.radians(a)); S.thread(p - d * .06, p + d * .06, n, .009, srgb('c9bfa8')); S.thread(p - d * .055 + n * .004, p + d * .058 + n * .004, n, .008, srgb('b5a98c'))
    S.seam(arc(S, 'x', 24, 170)); S.seam(arc(S, 'z', -44, 44, (0, 0, -.14))); patch(S, (0, 0, -.05), (-1, .05, .1), .08, .09, '3c4a5e', 8)
    def more(V, N, C, W, sm): m = np.linalg.norm(V - p, axis=1); C *= (1 - .75 * np.exp(-(m / .055) ** 2) * (W > .5))[:, None]; return C, W, sm
    bake2(S, OUT3, TEDDY, paint=shared(S, 71, under='7c7468', wear=.33, more=more), seed=71, tris=5000)

os.makedirs(OUT3, exist_ok=True)
for fn in (bear, rabbit, pig, cat, duck, clown, frog, wolf):
    if not only3 or fn.__name__ in only3: fn()
