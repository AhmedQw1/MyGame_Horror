# The cast: four homemade monster suits, the four people inside, Mr. Hush and the party guests.
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sculpt import *
A = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(A, 'out', 'Characters')
want = sys.argv[sys.argv.index('--') + 1:]
def go(n): return not want or n in want

def rig(s, hip, chest, neck, top, shoulder, elbow, hand, leg, knee, foot):
    """Shared skeleton. Side 1 is the right hand of the character in game axes."""
    s.bone('Hips', (0, hip, 0), (0, chest, 0)); s.bone('Chest', (0, chest, 0), (0, neck, 0), 'Hips'); s.bone('Head', (0, neck, 0), (0, top, 0), 'Chest')
    for n, k in (('L', -1), ('R', 1)):
        m = lambda p: (p[0] * k, p[1], p[2])
        s.bone('Arm' + n, m(shoulder), m(elbow), 'Chest'); s.bone('Fore' + n, m(elbow), m(hand), 'Arm' + n)
        s.bone('Leg' + n, m(leg), m(knee), 'Hips'); s.bone('Shin' + n, m(knee), m(foot), 'Leg' + n)
sides = (('L', -1), ('R', 1))
black, bone_c = srgb('0b0a0c'), srgb('cdbf9e')

def stitch(C, V, on, coord, color, step=0.035, width=0.45):
    """Paints a dashed line of thread where 'on' is true."""
    m = on & (np.mod(coord, step) < step * width); C[m] = color; return C

def cloth_paint(base_dark=0.72, patches=(), seed=0, belly=None, spots=None):
    def f(V, N, C):
        C = C * (1 + 0.16 * fbm(V, 5, 3, seed))[:, None] * (1 + 0.07 * noise(V, 60, seed + 3))[:, None]
        if belly is not None:
            c, r, col = belly; d = np.linalg.norm((V - np.array(c)) / np.array(r), axis=1) + 0.05 * noise(V, 9, seed); m = (d < 1) & (N[:, 2] > 0.1); C[m] = srgb(col) * (1 + 0.1 * noise(V[m], 14, seed))[:, None]
            e = (np.abs(d - 1.0) < 0.03) & (N[:, 2] > 0.1); C = stitch(C, V, e, np.arctan2(V[:, 0], V[:, 1] - c[1]) * r[0], srgb('d8ccab'))
        if spots is not None:
            col, f0, th, zmax = spots; m = (noise(V, f0, seed + 9) > th) & (N[:, 2] < zmax); C[m] = C[m] * 0.35 + srgb(col) * 0.65
        for c, r, col in patches:
            q = np.abs(V - np.array(c)); d = np.maximum(q[:, 0], q[:, 1]) / r; near = np.linalg.norm(V - np.array(c), axis=1) < r * 2.2
            m = (d < 1) & near; C[m] = srgb(col) * (0.9 + 0.14 * np.sign(np.sin(V[m, 0] * 160) * np.sin(V[m, 1] * 160)))[:, None]
            C = stitch(C, V, near & (np.abs(d - 0.9) < 0.07), V[:, 0] + V[:, 1], srgb('e8dfc4'), 0.026)
        # hem dirt rises from the floor
        return C * (1 - 0.45 * np.exp(-np.clip(V[:, 1], 0, 9) / 0.09))[:, None]
    return f
folds = lambda a=0.006, f=9: (lambda P: a * fbm(P * np.array([1, .55, 1], np.float32), f, 2, 5))

# ---------------- suits ----------------
if go('Runner'):
    s = Sculpt('Runner'); g, d, l = srgb('5f9a3c'), srgb('3f7030'), srgb('a9bf62')
    rig(s, .5, .72, 1.02, 1.4, (.37, .92, .02), (.52, .7, .06), (.52, .46, .12), (.2, .46, 0), (.25, .26, .04), (.27, .06, .04))
    s.ell((0, .66, 0), (.42, .4, .36), g, 'Hips', .1).ell((0, .93, .02), (.37, .3, .32), g, 'Chest', .14)
    s.ell((0, .74, .1), (.35, .33, .3), l, 'Hips', .06)
    s.ell((0, 1.09, .06), (.35, .16, .29), g, 'Head', .1)
    for n, k in sides:
        s.ell((k * .2, 1.24, .1), (.165, .165, .165), g, 'Head', .07)
        s.path([(k * .33, .92, .02), (k * .5, .7, .06), (k * .52, .48, .12)], [.105, .085, .08], g, ['Arm' + n, 'Fore' + n], .06)
        s.ell((k * .52, .43, .14), (.085, .08, .09), d, 'Fore' + n, .04)
        for i in (-1, 0, 1): s.cap((k * .52 + i * .05, .42, .16), (k * .53 + i * .085, .33, .22), .03, .036, d, 'Fore' + n, .02)
        s.path([(k * .2, .46, 0), (k * .25, .26, .03), (k * .26, .1, .02)], [.15, .115, .095], g, ['Leg' + n, 'Shin' + n], .07)
        s.ell((k * .27, .06, .12), (.14, .06, .22), d, 'Shin' + n, .05)
        for i in (-1, 0, 1): s.ell((k * .27 + i * .09, .05, .31), (.055, .045, .07), d, 'Shin' + n, .03)
        s.eye((k * .2, 1.27, .155), .135, 'Head', (k * .12, .02, 1), 'c79a22', pupil=.5)
        # heavy lids make it look permanently worried
        s.ell((k * .2, 1.37, .15), (.165, .075, .16), d, 'Head', .03, rot(z=-k * 14))
    s.ell((0, .99, .36), (.27, .028, .12), black, 'Head', .02, sub=True)
    s.cap((-.24, 1.02, .28), (0, .985, .37), .022, .026, d, 'Head', .02).cap((.24, 1.02, .28), (0, .985, .37), .022, .026, d, 'Head', .02)
    for x in (-.15, -.05, .06, .16): s.cone((x, 1.0, .345 - abs(x) * .25), (x * 1.02, .955, .36 - abs(x) * .25), .017, bone_c, 'Head', 6, rings=2, tip=.004)
    for i in range(5): s.cone((0, 1.24 - i * .15, -.2 - (0.13 if i in (2, 3) else .1 if i == 1 else .04 * (i > 0) + (.1 if i == 4 else 0))), (0, 1.33 - i * .15, -.36 - (0.11 if i in (2, 3) else .08 if i == 1 else .05)), .05, srgb('c96f2c'), 'Head' if i == 0 else 'Chest' if i < 3 else 'Hips', 6, rings=3)
    finish(s, OUT, 5200, .009, folds(), cloth_paint(patches=[((.2, .55, .3), .07, 'b8653a'), ((-.3, .8, -.15), .08, '7a5a94')], spots=('35602a', 7, .42, .2), seed=1))

if go('Thief'):
    s = Sculpt('Thief'); g, d, l = srgb('c9682a'), srgb('8c3f1c'), srgb('e2a35c')
    rig(s, .52, .95, 1.32, 1.72, (.36, 1.22, .02), (.55, .98, .05), (.6, .7, .1), (.17, .5, 0), (.19, .28, .02), (.2, .06, .03))
    s.bone('Arm2L', (-.33, .92, .02), (-.5, .72, .06), 'Chest').bone('Arm2R', (.33, .92, .02), (.5, .72, .06), 'Chest')
    s.ell((0, .7, 0), (.34, .34, .28), g, 'Hips', .1).ell((0, 1.05, 0), (.37, .34, .28), g, 'Chest', .14).ell((0, 1.4, .02), (.29, .26, .25), g, 'Head', .12)
    s.ell((0, .82, .08), (.26, .34, .24), l, 'Hips', .05)
    for n, k in sides:
        s.path([(k * .31, 1.2, .02), (k * .54, .98, .05), (k * .6, .72, .1)], [.1, .078, .07], g, ['Arm' + n, 'Fore' + n], .06)
        s.path([(k * .3, .9, .02), (k * .48, .74, .08), (k * .47, .56, .2)], [.085, .066, .06], g, 'Arm2' + n, .05)
        for c, b in (((k * .6, .66, .11), 'Fore' + n), ((k * .47, .52, .24), 'Arm2' + n)):
            s.ell(c, (.075, .08, .06), srgb('ded6c0'), b, .015)
            for i in (-1, 0, 1): s.cap((c[0] + i * .04, c[1] - .04, c[2] + .01), (c[0] + i * .055, c[1] - .13, c[2] + .045), .026, .022, srgb('ded6c0'), b, .015)
            s.cap((c[0] - k * .06, c[1], c[2] + .02), (c[0] - k * .1, c[1] - .06, c[2] + .05), .024, .02, srgb('ded6c0'), b, .015)
        s.path([(k * .17, .5, 0), (k * .19, .28, .02), (k * .2, .1, .01)], [.15, .12, .1], g, ['Leg' + n, 'Shin' + n], .06); s.ell((k * .2, .065, .09), (.12, .065, .19), d, 'Shin' + n, .04)
        s.cone((k * .2, 1.58, 0), (k * .33, 1.8, -.03), .06, srgb('d8c9a0'), 'Head', 8, (k * -.05, .03, 0), 5, .008, srgb('6d5a3c'))
    for x, y, r, z in ((-.15, 1.44, .075, .2), (0, 1.53, .095, .19), (.155, 1.42, .068, .2)): s.eye((x, y, z), r, 'Head', (-x * .8, -.05, 1), '5c8a3a', pupil=.42)
    s.ell((0, 1.26, .27), (.2, .055, .12), black, 'Head', .02, sub=True)
    for i in range(7):
        x = -.15 + i * .05; s.cone((x, 1.31 - abs(x) * .1, .235 - abs(x) * .28), (x, 1.245, .255 - abs(x) * .28), .02, bone_c, 'Head', 5, rings=2, tip=.003)
    finish(s, OUT, 4300, .009, None, cloth_paint(spots=('8c3f1c', 6, .35, 9), seed=2, patches=[((-.15, .6, .27), .07, '4f7a8a')]),
           tuft=dict(count=1150, length=.085, width=.02, droop=.75, where=lambda p: (p[:, 1] > .14) & ~((np.abs(p[:, 0]) < .23) & (p[:, 1] > 1.18) & (p[:, 1] < 1.62) & (p[:, 2] > .1)) & ~((np.abs(p[:, 0]) > .5) & (p[:, 1] < .76)) & ~((np.abs(p[:, 0]) > .38) & (p[:, 1] < .62)) & (p[:, 2] > -.24)))

if go('Talker'):
    s = Sculpt('Talker'); g, d, card = srgb('3a6fb0'), srgb('24497d'), srgb('a98a5e')
    rig(s, .62, .95, 1.36, 2.0, (.22, 1.28, 0), (.35, .98, .03), (.38, .66, .08), (.11, .6, 0), (.12, .33, .02), (.13, .06, .02))
    s.ell((0, .72, 0), (.2, .2, .16), g, 'Hips', .08).ell((0, 1.05, 0), (.23, .34, .18), g, 'Chest', .1).cap((0, 1.25, 0), (0, 1.45, .01), .1, .09, g, 'Chest', .06)
    for n, k in sides:
        s.path([(k * .2, 1.27, 0), (k * .34, .98, .03), (k * .38, .68, .08)], [.08, .06, .055], g, ['Arm' + n, 'Fore' + n], .05)
        s.ell((k * .385, .61, .1), (.055, .075, .045), d, 'Fore' + n, .02)
        for i in (-1, 0, 1): s.cap((k * .385 + i * .028, .57, .11), (k * .39 + i * .04, .46, .15), .02, .014, d, 'Fore' + n, .012)
        s.path([(k * .11, .6, 0), (k * .12, .33, .02), (k * .13, .1, .01)], [.095, .075, .065], g, ['Leg' + n, 'Shin' + n], .05); s.ell((k * .13, .055, .08), (.085, .055, .17), d, 'Shin' + n, .03)
        s.cone((k * .2, 1.87, 0), (k * .37, 2.1, -.05), .055, srgb('2b2630'), 'Head', 9, (k * .03, .09, 0), 6, .006, srgb('8d8494'))
        s.eye((k * .125, 1.72, .2), .075, 'Head', (k * -.1, 0, 1), '8a2f2a', pupil=.4)
        s.slab((k * .13, 1.815, .235), (.09, .02, .03), d, 'Head', rot(z=k * 13))
    # the head is a painted cardboard box with a hinged jaw
    s.box((0, 1.72, 0), (.265, .17, .215), .02, card, 'Head', .004).box((0, 1.475, .02), (.24, .055, .215), .015, card, 'Head', .004)
    s.box((0, 1.6, .0), (.2, .05, .16), .02, black, 'Head', .004)
    for i in range(6):
        x = -.19 + i * .076; s.cone((x, 1.555, .2), (x, 1.61, .205), .024, srgb('e6e0cf'), 'Head', 4, rings=1, tip=.001); s.cone((x + .03, 1.525, .218), (x + .03, 1.585, .222), .022, srgb('e6e0cf'), 'Head', 4, rings=1, tip=.001)
    s.slab((-.03, 1.33, .15), (.055, .035, .018), srgb('9c2b2b'), 'Chest', rot(z=22)).slab((.075, 1.33, .15), (.055, .035, .018), srgb('9c2b2b'), 'Chest', rot(z=-22)).ball((.022, 1.33, .165), .024, srgb('7a1f20'), 'Chest', 6)
    def paint(V, N, C):
        C = cloth_paint(seed=3, patches=[((.08, .95, .17), .055, 'c28a3a')], belly=((0, 1.0, .1), (.13, .24, .2), '9fb7cc'))(V, N, C); h = (V[:, 1] > 1.42) & (np.linalg.norm(C - black, axis=1) > .12)
        blue = h & (V[:, 1] > 1.53) & (fbm(V, 11, 3, 8) + (V[:, 1] - 1.7) > -.42); C[blue] = srgb('3f76b5') * (1 + .12 * noise(V[blue] * np.array([1, 7, 1]), 9, 4))[:, None]
        edge = h & (np.abs(V[:, 0]) > .243) & (np.abs(V[:, 2]) > .19); C[edge] = srgb('c9ab7c')
        tape = h & (np.abs(V[:, 0] - .17) < .03) & (V[:, 1] > 1.6) & (N[:, 2] < .5); C[tape] = srgb('8b8d8f'); return C
    finish(s, OUT, 4600, .008, lambda P: np.where(P[:, 1] < 1.4, .005 * fbm(P, 10, 2, 5), .0015 * noise(P * np.array([1, 14, 1], np.float32), 8, 2)), paint, sharp=.004)

if go('Tailor'):
    s = Sculpt('Tailor'); g, d = srgb('3c4a86'), srgb('29315c')
    rig(s, .4, .68, 1.0, 1.3, (.46, .8, .04), (.6, .62, .1), (.62, .42, .18), (.2, .28, 0), (.21, .16, .02), (.22, .05, .03))
    s.ell((0, .62, 0), (.5, .49, .47), g, 'Hips', .08).ell((0, .86, 0), (.42, .34, .4), g, 'Chest', .16).ell((0, 1.08, 0), (.2, .13, .2), g, 'Head', .12)
    for n, k in sides:
        s.path([(k * .42, .8, .04), (k * .58, .62, .1), (k * .62, .44, .18)], [.11, .09, .08], g, ['Arm' + n, 'Fore' + n], .06); s.ell((k * .625, .39, .2), (.085, .075, .08), d, 'Fore' + n, .03)
        s.cap((k * .57, .39, .24), (k * .52, .34, .3), .03, .028, d, 'Fore' + n, .02); s.cap((k * .64, .36, .24), (k * .65, .29, .3), .035, .03, d, 'Fore' + n, .02)
        s.path([(k * .2, .28, 0), (k * .21, .16, .02), (k * .22, .08, .02)], [.15, .13, .12], g, ['Leg' + n, 'Shin' + n], .06); s.ell((k * .22, .06, .1), (.14, .06, .19), d, 'Shin' + n, .04)
        s.cone((k * .12, 1.17, 0), (k * .3, 1.3, .02), .045, srgb('7a5a94'), 'Head', 8, (0, .12, 0), 5, .02, srgb('c96f8a'))
        s.ball((k * .3, 1.43, .02), .04, srgb('c96f8a'), 'Head', 7)
    s.eye((0, .9, .33), .185, 'Chest', (0, .04, 1), '7a4fa0', pupil=.45); s.ell((0, 1.05, .33), (.22, .09, .2), d, 'Chest', .03)
    s.ell((0, .57, .5), (.26, .035, .16), black, 'Hips', .02, sub=True)
    for i in range(7): x = -.21 + i * .07; s.slab((x, .57, .46 - abs(x) * .35), (.007, .052, .012), srgb('e8dfc4'), 'Hips', rot(z=8 * (-1) ** i))
    # a patchwork satchel, a tape measure, buttons
    s.box((0, .5, -.52), (.22, .17, .1), .04, srgb('8a6a45'), 'Hips', .01).box((0, .6, -.57), (.225, .08, .075), .03, srgb('6f5234'), 'Hips', .008)
    s.slab((0, .52, -.655), (.03, .035, .012), srgb('b09347'), 'Hips')
    for y in (.75, .64, .32): s.ball((.0 if y < .7 else .24, y if y < .7 else .7, .485 if y < .5 else .44), (.032, .032, .012), srgb('c9a24a'), 'Hips', 6) if y != .64 else None
    s.path([(-.34, 1.06, .1), (-.2, .92, .36), (-.24, .62, .46), (-.27, .36, .43)], [.018] * 4, srgb('d9c34a'), 'Chest', .003)
    finish(s, OUT, 4800, .009, folds(.007, 7), cloth_paint(patches=[((.3, .45, .36), .085, 'a5643c'), ((-.33, .9, .2), .075, '4f7a56'), ((.33, .85, -.2), .09, '7a5a94'), ((-.38, .5, -.2), .1, 'a08a50')], seed=4))

# ---------------- the people inside ----------------
def person(name, size, wide, skin, hair, top, legs, extra, paint=None, shoes='d8d2c4', hands=None):
    if not go(name): return
    s = Sculpt(name); sk, h, t, j = srgb(skin), srgb(hair), srgb(top), srgb(legs); z = size; w = wide; hc = sk if hands is None else srgb(hands)
    q = lambda *p: tuple(x * z for x in p); r = lambda *p: tuple(x * z for x in p)
    rig(s, .78 * z, 1.02 * z, 1.33 * z, 1.7 * z, q(.17 * w, 1.27, 0), q(.24 * w, 1.02, 0), q(.25 * w, .8, .04), q(.09, .76, 0), q(.095, .43, .01), q(.1, .07, 0))
    s.ell(q(0, .86, 0), r(.15 * w, .13, .12), j, 'Hips', .04 * z).ell(q(0, 1.0, 0), r(.145 * w, .17, .115), t, 'Hips', .03 * z).ell(q(0, 1.17, 0), r(.165 * w, .17, .12), t, 'Chest', .07 * z)
    s.cap(q(0, 1.28, 0), q(0, 1.42, .01), .05 * z, .047 * z, sk, 'Head', .03 * z)
    s.ell(q(0, 1.54, .01), r(.112, .14, .125), sk, 'Head', .03 * z).ell(q(0, 1.46, .05), r(.07, .06, .065), sk, 'Head', .04 * z).ell(q(0, 1.525, .14), r(.018, .026, .024), sk, 'Head', .02 * z)
    for n, k in sides:
        s.path([q(k * .16 * w, 1.27, 0), q(k * .24 * w, 1.03, 0), q(k * .25 * w, .83, .03)], [.056 * z, .046 * z, .04 * z], t, ['Arm' + n, 'Fore' + n], .035 * z)
        s.ell(q(k * .25 * w, .775, .045), r(.03, .048, .036) if hands is None else r(.05, .068, .055), hc, 'Fore' + n, .01 * z)
        for i in range(3): s.cap(q(k * .25 * w, .745, .025 + i * .02), q(k * .245 * w, .69, .035 + i * .024), (.0105 if hands is None else .018) * z, (.009 if hands is None else .016) * z, hc, 'Fore' + n, .008 * z)
        s.path([q(k * .085, .8, 0), q(k * .095, .43, .01), q(k * .1, .12, 0)], [.085 * z, .062 * z, .05 * z], j, ['Leg' + n, 'Shin' + n], .035 * z)
        s.ell(q(k * .1, .05, .05), r(.05, .05, .125), srgb(shoes), 'Shin' + n, .012 * z)
        s.ell(q(k * .114, 1.53, .0), r(.018, .034, .026), sk, 'Head', .01 * z); s.eye(q(k * .043, 1.55, .112), .021 * z, 'Head', (k * .04, 0, 1), '3a2414', 'e8e2d6', .55, 9)
        s.cap(q(k * .02, 1.59, .13), q(k * .072, 1.592, .112), .0075 * z, .006 * z, h, 'Head', .004)
    extra(s, z, q, r)
    def P(V, N, C):
        C = C * (1 + .07 * fbm(V, 9, 3, 4))[:, None]; y = V[:, 1] / z; x = V[:, 0] / z; f = (V[:, 2] / z > .08)
        m = f & (np.abs(x) < .034 - (y - 1.474) ** 2 * 60) & (np.abs(y - 1.474 + np.abs(x) * .12) < .0055); C[m] = srgb('6b2f2a')
        for k in (-1, 1): c = f & (np.hypot(x - k * .065, y - 1.505) < .026); C[c] = C[c] * .82 + srgb('c4553f') * .18
        sole = y < .018; C[sole] = srgb('3a3634'); lace = (y > .075) & (y < .1) & (V[:, 2] / z > .05) & (np.abs(np.abs(x) - .1) < .03) & (np.mod(V[:, 2] / z, .022) < .009); C[lace] = srgb('f0ece0')
        return paint(V, N, C, x, y) if paint else C
    finish(s, OUT, 4200, .0065 * z, lambda V: np.where((V[:, 1] < 1.36 * z), .004 * fbm(V * np.array([1, .7, 1], np.float32), 13, 2, 3), 0), P, sharp=.004, soft=.025)

def runner_x(s, z, q, r):
    red = srgb('b3271f'); s.shape(lambda P: np.maximum(np.linalg.norm((P / z - np.array([0, 1.585, -.01], np.float32)) / np.array([.138, .138, .155], np.float32), axis=-1) * .13 * z - .13 * z, (1.6 - .75 * np.clip(-P[..., 2] / z + .03, 0, .12)) * z - P[..., 1]), q(-.15, 1.45, -.18), q(.15, 1.74, .16), red, 'Head', .003)
    for n, k in sides: s.path([q(k * .125, 1.56, .02), q(k * .1, 1.45, .05), q(0, 1.4, .07)], [.008 * z] * 3, srgb('1c1a1a'), 'Head', .002)
    s.slab(q(0, 1.612, .15), r(.075, .008, .035), red * .6, 'Head', rot(x=12))
    for k in (-1, 0, 1): s.slab(q(k * .05, 1.7 - abs(k) * .008, .03), r(.012, .02, .07), srgb('2a2020'), 'Head', rot(x=8))
def runner_p(V, N, C, x, y):
    m = (y > .95) & (y < 1.3) & (np.mod(y, .07) < .03) & (np.abs(x) < .2) & (np.linalg.norm(C - srgb('d0a02a'), axis=1) < .3); C[m] = srgb('ece4cc'); return C
person('PersonRunner', .84, 1.0, 'c98f69', '2a1a10', 'd0a02a', '35506e', runner_x, runner_p)
def thief_x(s, z, q, r):
    h = srgb('3b2416'); s.ell(q(0, 1.6, -.02), r(.125, .105, .13), h, 'Head', .02)
    for i in range(11): a = -1.3 + i * .26; s.cone(q(math.sin(a) * .09, 1.67, math.cos(a) * .04 - .02), q(math.sin(a) * .19, 1.72 + math.cos(a * 1.4) * .07, math.cos(a) * .07 - .02), .035 * z, h, 'Head', 5, rings=2)
    s.ell(q(0, 1.4, 0), r(.09, .035, .085), srgb('3f6b52'), 'Chest', .01); s.cap(q(.03, 1.38, .08), q(.06, 1.2, .13), .03 * z, .035 * z, srgb('3f6b52'), 'Chest', .01)
person('PersonThief', .98, 1.18, 'e0b08c', '3b2416', '8c3226', '3a3a40', thief_x, None, '4a3626', '9a958a')
def talker_x(s, z, q, r):
    h = srgb('15110f'); s.ell(q(0, 1.605, -.02), r(.12, .1, .128), h, 'Head', .015); s.ell(q(.05, 1.66, .06), r(.08, .035, .06), h, 'Head', .03, rot(z=-15))
    for k in (-1, 1): s.slab(q(k * .035, 1.335, .1), r(.034, .02, .012), srgb('9c2b2b'), 'Chest', rot(z=k * 14))
    s.ball(q(0, 1.335, .108), .013 * z, srgb('6f1c1c'), 'Chest', 5)
def talker_p(V, N, C, x, y):
    f = (V[:, 2] > .05) & (y > 1.05) & (y < 1.33); m = f & (np.abs(x) < (y - 1.03) * .2); C[m] = srgb('e6e0d2'); b = f & (np.hypot(x, np.mod(y, .06) - .03) < .006); C[b] = .05
    e = f & (np.abs(np.abs(x) - (y - 1.03) * .2 - .012) < .012); C[e] = srgb('0c0d12'); return C
person('PersonTalker', 1.07, .95, '8a5a3c', '15110f', '232838', '232838', talker_x, talker_p, '15151a')
def tailor_x(s, z, q, r):
    h = srgb('8a3f24'); s.ell(q(0, 1.6, -.025), r(.128, .11, .135), h, 'Head', .02); s.ell(q(0, 1.72, -.09), r(.065, .06, .065), h, 'Head', .02)
    for k in (-1, 1):
        s.shape(lambda P, k=k: np.hypot(np.hypot(P[..., 0] - k * .046 * z, P[..., 1] - 1.55 * z) - .031 * z, P[..., 2] - .138 * z) - .0062 * z, q(k * .046 - .045, 1.5, .12), q(k * .046 + .045, 1.6, .155), srgb('2a2320'), 'Head', .0005)
    s.slab(q(0, 1.553, .137), r(.012, .004, .004), srgb('2a2320'), 'Head'); s.path([q(-.1, 1.36, .02), q(-.09, 1.2, .125), q(-.075, .98, .125)], [.013 * z] * 3, srgb('d9c34a'), 'Chest', .003); s.path([q(.1, 1.36, .02), q(.09, 1.2, .125), q(.1, 1.03, .12)], [.013 * z] * 3, srgb('d9c34a'), 'Chest', .003)
def tailor_p(V, N, C, x, y):
    m = (np.linalg.norm(C - srgb('6d4a7c'), axis=1) < .2) & (y > .9); i = (np.floor(V[:, 0] / .07).astype(int) * 3 + np.floor(V[:, 1] / .07).astype(int) * 5 + np.floor(V[:, 2] / .07).astype(int)) % 5
    for k, c in enumerate(('6d4a7c', '4f7a56', 'a5643c', '3c4a86', 'a08a50')): C[m & (i == k)] = srgb(c)
    e = m & ((np.mod(V[:, 0], .07) < .005) | (np.mod(V[:, 1], .07) < .005)); C[e] = srgb('ded4ba'); return C
person('PersonTailor', .8, 1.12, 'edc3a0', '8a3f24', '6d4a7c', '4a4038', tailor_x, tailor_p, '6b4630')

# ---------------- Mr. Hush ----------------
if go('Hush'):
    # Too tall, too thin, arms past the knees. Black tailcoat, white gloves of skin.
    s = Sculpt('Hush'); co, tr, sk, sh = srgb('17171c'), srgb('1e1d22'), srgb('b9aea0'), srgb('b8b2a4')
    rig(s, 1.12, 1.42, 1.86, 2.4, (.235, 1.8, -.01), (.31, 1.3, -.03), (.31, .8, .03), (.09, 1.1, 0), (.1, .58, .01), (.105, .08, 0))
    s.ell((0, 1.14, 0), (.135, .13, .095), tr, 'Hips', .05).ell((0, 1.34, 0), (.115, .2, .085), co, 'Hips', .06).ell((0, 1.62, -.005), (.17, .24, .108), co, 'Chest', .08)
    s.cap((-.2, 1.81, -.015), (.2, 1.81, -.015), .058, .058, co, 'Chest', .06)
    s.cap((0, 1.84, -.005), (0, 2.09, .015), .042, .038, sk, 'Head', .03)
    for k in (-1, 1): s.cap((k * .024, 1.86, .03), (k * .018, 2.04, .04), .009, .008, sk, 'Head', .012)
    # tails of the coat
    for n, k in sides:
        s.path([(k * .075, 1.2, -.075), (k * .1, .9, -.1), (k * .105, .62, -.085)], [.07, .062, .03], co, 'Hips', .04)
        s.path([(k * .21, 1.8, -.01), (k * .31, 1.3, -.03), (k * .31, .86, .02)], [.062, .044, .036], co, ['Arm' + n, 'Fore' + n], .04)
        s.cap((k * .31, .885, .017), (k * .31, .85, .022), .043, .041, sh, 'Fore' + n, .003)
        s.ell((k * .31, .775, .032), (.024, .066, .042), sk, 'Fore' + n, .015)
        for i in range(4):
            zz = .0 + i * .021; L = (.2, .235, .24, .19)[i]
            s.path([(k * .312, .735, zz), (k * .322, .735 - L * .42, zz * 1.25 + .004), (k * .312, .735 - L * .76, zz * 1.35 + .016), (k * .3, .735 - L, zz * 1.4 + .034)], [.0105, .009, .0082, .0045], sk, 'Fore' + n, .006)
            for t in (.42, .76): s.ell((k * .32, .735 - L * t, zz * 1.3 + .008), (.0115, .0115, .0115), sk, 'Fore' + n, .008)
        s.path([(k * .3, .79, .06), (k * .285, .71, .095), (k * .28, .65, .105)], [.012, .0095, .005], sk, 'Fore' + n, .008)
        s.path([(k * .085, 1.12, 0), (k * .1, .58, .012), (k * .105, .1, 0)], [.085, .055, .042], tr, ['Leg' + n, 'Shin' + n], .03)
        s.ell((k * .105, .045, .07), (.047, .042, .17), srgb('0c0b0d'), 'Shin' + n, .015)
        # lapels
        s.path([(k * .02, 1.4, .1), (k * .066, 1.6, .112), (k * .07, 1.79, .068)], [.012, .03, .02], srgb('101014'), 'Chest', .012)
    s.ell((0, 1.63, .06), (.062, .2, .062), sh, 'Chest', .008); s.cap((-.045, 1.845, .005), (.045, 1.845, .005), .05, .05, sh, 'Chest', .01)
    for k in (-1, 1): s.slab((k * .04, 1.835, .075), (.036, .022, .012), srgb('0c0b0d'), 'Chest', rot(z=k * 16))
    s.ball((0, 1.835, .083), .013, srgb('0c0b0d'), 'Chest', 6)
    for y in (1.72, 1.64, 1.56): s.ball((0, y, .125), .008, srgb('0c0b0d'), 'Chest', 5)
    s.cap((.07, 1.68, .102), (.1, 1.71, .092), .011, .015, srgb('6d1416'), 'Chest', .003)
    def paint(V, N, C):
        C = C * (1 + .14 * fbm(V, 8, 3, 2))[:, None]; skin = np.linalg.norm(C - sk, axis=1) < .25; v = np.abs(noise(V * np.array([1, .35, 1]), 22, 6)) < .07; m = skin & v & (V[:, 1] < .9); C[m] = C[m] * .72 + srgb('4a3a52') * .28
        t = skin & (V[:, 1] < .62); C[t] *= np.clip((V[t, 1:2] - .46) / .16, .35, 1); pin = (np.linalg.norm(C - co, axis=1) < .12) & (np.mod(np.arctan2(V[:, 0], V[:, 2]) * .15, .02) < .0016); C[pin] = C[pin] * 1.7; return C
    finish(s, OUT, 6500, .0055, lambda P: .0035 * fbm(P * np.array([1, .45, 1], np.float32), 16, 2, 5) * (P[:, 1] > .87), paint, soft=.03, sharp=.004, size=1024, ext=.02)

def face(P):
    """A porcelain face with everything in place but the features: shallow sockets, a nose, no mouth."""
    q = P / np.array([.118, .178, .135], np.float32); a = np.linalg.norm(q, axis=-1); d = (a - 1) * .118
    x, y = np.abs(P[..., 0]), P[..., 1]; fr = P[..., 2] > 0
    d += fr * (.021 * np.exp(-((x - .045) / .026) ** 2 - ((y - .022) / .021) ** 2) - .02 * np.exp(-(x / .012) ** 2 - ((y + .012) / .034) ** 2) - .009 * np.exp(-((x - .04) / .034) ** 2 - ((y - .056) / .012) ** 2)
               - .007 * np.exp(-((x - .062) / .024) ** 2 - ((y + .03) / .022) ** 2) + .006 * np.exp(-((x - .05) / .02) ** 2 - ((y + .078) / .03) ** 2) - .006 * np.exp(-(x / .03) ** 2 - ((y + .14) / .02) ** 2) + .0025 * np.exp(-(x / .03) ** 2 - ((y + .085) / .004) ** 2))
    return d
porcelain = srgb('cfc7ba')
def face_paint(V, N, C):
    x, y = V[:, 0], V[:, 1]; C = C * (1 + .05 * fbm(V, 14, 3, 1))[:, None]
    for k in (-1, 1): s_ = np.exp(-((x - k * .045) / .03) ** 2 - ((y - .02) / .024) ** 2) * (V[:, 2] > 0); C = C * (1 - .55 * s_)[:, None] + srgb('57424e') * (.2 * s_)[:, None]
    crack = (np.abs(noise(V, 13, 3) + .3 * noise(V, 50, 4)) < .018) & (fbm(V, 6, 2, 9) > .12); C[crack] = srgb('2a2226')
    seam = np.abs(x) < .0016; C[seam & (V[:, 2] > 0)] = srgb('1c1216'); C *= (1 - .3 * np.clip((-y - .08) / .1, 0, 1))[:, None]
    line = (np.abs(y + .085) < .0016) & (np.abs(x) < .03) & (V[:, 2] > 0); C[line] *= .55; return C
for side, nm in ((-1, 'HushFaceLeft'), (1, 'HushFaceRight')):
    if go(nm):
        s = Sculpt(nm)
        s.shape(lambda P: np.maximum(np.maximum(np.maximum(face(P), -(face(P) + .009)), -P[..., 0] * side), -P[..., 2] + .004), (-.13, -.19, -.01), (.13, .19, .17), porcelain, 'x', .001)
        finish(s, OUT, 1500, .0024, None, face_paint, 512, ext=.004, dirt=.5, sharp=.004)
if go('HushSkull'):
    s = Sculpt('HushSkull'); s.shape(lambda P: np.maximum(face(P * np.array([1.0, 1.0, 1.0], np.float32)) + .0005, P[..., 2] - .0), (-.13, -.19, -.15), (.13, .19, .02), porcelain, 'x', .001)
    # thin strands of hair combed flat
    def paint(V, N, C):
        C = face_paint(V, N, C); a = np.arctan2(V[:, 0], V[:, 2] + .2); m = (V[:, 1] > -.05 + .02 * noise(V, 30, 1)) & (V[:, 2] < -.012 - .02 * noise(V, 24, 3)); C[m] = srgb('17120f') * (1 + .35 * np.sin(V[m, 0] * 420 + 3 * noise(V[m], 14, 2)))[:, None]; return C
    finish(s, OUT, 1100, .003, None, paint, 512, ext=.006, dirt=.4)
if go('HushMaw'):
    # What is under the face: folds of wet flesh around a deep throat, ringed with needles.
    s = Sculpt('HushMaw'); fl, dk = srgb('6d1c1c'), srgb('1a0506')
    s.ell((0, 0, .03), (.1, .16, .07), fl, 'x', .01)
    s.ell((0, -.005, .1), (.056, .105, .075), dk, 'x', .02, sub=True)
    for i in range(16): a = i / 16 * math.tau; s.ell((math.cos(a) * .078, math.sin(a) * .13, .075), (.02, .022, .022), srgb('8a2a28') if i % 2 else srgb('7a2222'), 'x', .014)
    s.path([(0, -.09, .05), (.004, -.06, .085), (.0, -.03, .1), (-.012, -.01, .125)], [.024, .022, .016, .006], srgb('93383a'), 'x', .01)
    rng = np.random.default_rng(4)
    for ring, (n, rx, ry, z0, L) in enumerate(((30, .082, .136, .092, .06), (24, .066, .114, .078, .055), (18, .05, .092, .062, .045))):
        for i in range(n):
            a = (i + ring * .4) / n * math.tau; l = L * (.55 + .8 * rng.random()); p = np.array([math.cos(a) * rx, math.sin(a) * ry, z0]); d = np.array([-math.cos(a) * .7, -math.sin(a) * .7, .75 + .5 * (rng.random() - .3)])
            d = d / np.linalg.norm(d); s.cone(p - d * .01, p + d * l, .0062 * (.8 + .5 * rng.random()), srgb('6b4a30'), 'x', 5, (0, 0, .008), 3, .0004, srgb('d8caa4'))
    def paint(V, N, C):
        r = np.hypot(V[:, 0] / .06, V[:, 1] / .11); C = C * (1 + .3 * fbm(V, 40, 3, 1))[:, None]; m = r < 1; C[m] *= np.clip(.12 + (V[m, 2:3] - .03) / .07, .05, 1); return C
    finish(s, OUT, 5200, .0028, lambda P: .003 * fbm(P, 45, 2, 3), paint, 512, ext=.006, dirt=.7)

# ---------------- guests ----------------
if go('Drape'):
    s = Sculpt('Drape'); c, gold = srgb('8a2230'), srgb('b08a3c')
    s.bone('Hips', (0, .1, 0), (0, .8, 0)).bone('Chest', (0, .8, 0), (0, 1.5, 0), 'Hips').bone('Head', (0, 1.5, 0), (0, 2.0, 0), 'Chest')
    s.bone('LegL', (-.12, .12, .02), (-.12, 0, .02), None).bone('LegR', (.12, .12, .02), (.12, 0, .02), None)
    def curtain(P):
        x, y, z = P[..., 0], P[..., 1], P[..., 2]; t = np.clip(y / 1.95, 0, 1); tie = np.exp(-((y - 1.02) / .16) ** 2); a = np.arctan2(x, z)
        r = .3 + .07 * (1 - t) ** 2 - .085 * tie; R = np.hypot(x, z * 1.55) ; w = np.sin(a * 13 + .5 * np.sin(y * 3)) * (.03 + .016 * (1 - t)) * (1 - .45 * tie) + np.sin(a * 5 + y * 2) * .012
        return np.maximum(np.maximum((R - r - w) * .6, y - 1.95), .07 + .02 * np.sin(a * 13) - y)
    for b, y0, y1 in (('Hips', 0, .8), ('Chest', .75, 1.45), ('Head', 1.4, 2)): s.shape(lambda P, y0=y0, y1=y1: np.maximum(curtain(P), np.maximum(y0 - P[..., 1], P[..., 1] - y1)), (-.5, 0, -.4), (.5, 1.96, .4), c, b, .02)
    s.cap((-.52, 1.97, 0), (.52, 1.97, 0), .026, .026, gold, 'Head', .004)
    for k in (-1, 1):
        s.ell((k * .56, 1.97, 0), (.05, .05, .05), gold, 'Head', .015).cap((k * .56, 1.97, 0), (k * .64, 1.97, 0), .025, .006, gold, 'Head', .01)
        s.eye((k * .1, 1.6, .215), .07, 'Head', (k * -.12, 0, 1), '7a8a2a', pupil=.36); s.ell((k * .1, 1.665, .215), (.085, .035, .08), srgb('6a1824'), 'Head', .01, rot(z=k * 9))
        s.ell((k * .12, .045, .09), (.065, .045, .12), srgb('1c1514'), 'Leg' + 'LR'[(k + 1) // 2], .01)
    for i in range(7): x = -.42 + i * .14; s.lathe([(0, .036), (.012, .036), (.012, .027), (0, .027)], gold, 'Head', (x, 1.93, 0), 10, rot(x=0, z=90))
    # tie-back rope with tassels
    s.shape(lambda P: np.hypot(np.hypot(P[..., 0], P[..., 2] * 1.55) - .262, P[..., 1] - 1.02 - .02 * np.sin(np.arctan2(P[..., 0], P[..., 2]) * 24)) - .022, (-.35, .95, -.3), (.35, 1.1, .3), gold, 'Chest', .004)
    s.lathe([(0, .02), (.05, .034), (.07, .024), (.24, .04), (.26, .0)][::-1] and [(-.27, .044), (-.08, .026), (-.055, .036), (-.02, .03), (0, .008)], gold, 'Chest', (.11, 1.0, .2), 12, wave=lambda a, y: 1 + .14 * math.cos(a * 6) * (y < -.1))
    def paint(V, N, C):
        C = C * (1 + .12 * fbm(V, 7, 3, 1))[:, None]; m = np.linalg.norm(C - c, axis=1) < .3; u = np.arctan2(V[:, 0], V[:, 2]) * .33; v = V[:, 1]; p = np.sin(u * 40) * np.sin(v * 24) + .5 * np.cos(u * 80) * np.cos(v * 48); q = m & (p > .55); C[q] = C[q] * .55 + srgb('b0763c') * .32
        h = m & (V[:, 1] < .19) & (V[:, 1] > .13); C[h] = gold * (.8 + .3 * (np.mod(u[h], .03) < .015))[:, None]; return C * (1 - .35 * np.exp(-V[:, 1] / .12))[:, None]
    finish(s, OUT, 3800, .009, None, paint, ext=.03)

if go('Aunt'):
    s = Sculpt('Aunt'); dr, lace, sk = srgb('7d4a78'), srgb('d6cbb4'), srgb('9aa468')
    rig(s, .45, .85, 1.2, 1.75, (.4, 1.08, .04), (.56, .82, .12), (.44, .7, .4), (.15, .3, 0), (.15, .15, 0), (.15, .03, 0))
    def dress(P):
        a = np.arctan2(P[..., 0], P[..., 2]); y = P[..., 1]; t = np.clip(y / 1.15, 0, 1); r = .6 * np.sqrt(np.clip(1 - (t - .12) ** 2 * .75, .05, 1)); w = .02 * np.sin(a * 18) * (1 - t) ** 1.2 + .03 * np.abs(np.sin(y * 9.4)) * (y < .9); return np.maximum((np.hypot(P[..., 0], P[..., 2] * 1.06) - r - w) * .7, np.maximum(.03 - y, y - 1.13))
    for b, y0, y1 in (('Hips', 0, .7), ('Chest', .65, 1.2)): s.shape(lambda P, y0=y0, y1=y1: np.maximum(dress(P), np.maximum(y0 - P[..., 1], P[..., 1] - y1)), (-.7, 0, -.7), (.7, 1.16, .7), dr, b, .03)
    s.ell((0, 1.0, .02), (.43, .24, .38), dr, 'Chest', .08).ell((0, 1.17, .02), (.2, .1, .18), sk, 'Head', .05)
    s.ell((0, 1.44, .03), (.27, .25, .25), sk, 'Head', .06).ell((0, 1.36, .2), (.2, .15, .14), sk, 'Head', .08).ell((0, 1.24, .12), (.23, .1, .18), sk, 'Head', .06)
    for i in (-1, 0, 1):
        s.path([(i * .1, 1.4, .27), (i * .125, 1.385, .37), (i * .14, 1.36, .43)], [.062, .052, .058], sk, 'Head', .04); s.ell((i * .143, 1.35, .47), (.034, .036, .05), srgb('2a1a1a'), 'Head', .01, sub=True)
    s.ell((0, 1.24, .29), (.12, .018, .07), black, 'Head', .01, sub=True); s.cap((-.1, 1.225, .27), (.1, 1.225, .27), .02, .02, srgb('8a2c3c'), 'Head', .015)
    for n, k in sides:
        s.eye((k * .125, 1.55, .2), .058, 'Head', (k * .1, -.1, 1), '8a6a2a', pupil=.4); s.ell((k * .125, 1.595, .2), (.075, .032, .07), srgb('6f5a8a'), 'Head', .01, rot(z=-k * 12))
        s.path([(k * .37, 1.07, .04), (k * .55, .84, .14), (k * .46, .72, .38)], [.13, .1, .06], dr, ['Arm' + n, 'Fore' + n], .06); s.ell((k * .45, .71, .4), (.075, .06, .05), lace, 'Fore' + n, .01); s.ell((k * .43, .71, .47), (.05, .05, .065), sk, 'Fore' + n, .02)
        s.ell((k * .15, .03, .5), (.07, .035, .1), srgb('2a1a24'), 'Leg' + n, .01); s.ball((k * .265, 1.36, .03), .03, srgb('c9a24a'), 'Head', 7)
    s.shape(lambda P: np.hypot(np.hypot(P[..., 0], P[..., 2] - .03) - .235 - .02 * np.sin(np.arctan2(P[..., 0], P[..., 2]) * 16), P[..., 1] - 1.15 - .015 * np.cos(np.arctan2(P[..., 0], P[..., 2]) * 16)) - .035, (-.32, 1.08, -.3), (.32, 1.22, .34), lace, 'Chest', .01)
    for i in range(13): a = -1.35 + i * .225; s.ball((math.sin(a) * .235, 1.1 - .055 * math.cos(a), .06 + math.cos(a) * .29), .027, srgb('e6dfce'), 'Chest', 7)
    # piled hair, small hat, feather
    hr = srgb('b9b3b8'); s.ell((0, 1.68, -.04), (.23, .15, .21), hr, 'Head', .04).ell((0, 1.83, -.05), (.16, .12, .15), hr, 'Head', .05); [s.ell((k * .24, 1.55, -.04), (.075, .085, .09), hr, 'Head', .03) for k in (-1, 1)]
    s.lathe([(0, .2), (.015, .2), (.02, .11), (.11, .1), (.12, .0)], srgb('4a2a4a'), 'Head', (.05, 1.9, -.03), 18, rot(z=-14, x=6)); s.cone((.13, 1.95, 0), (.3, 2.2, -.12), .03, srgb('c05a6a'), 'Head', 5, (.08, -.12, -.06), 7, .012, srgb('e0a0a0'))
    def paint(V, N, C):
        C = C * (1 + .12 * fbm(V, 6, 3, 1))[:, None]; m = np.linalg.norm(C - dr, axis=1) < .25; b = m & (np.abs(np.mod(V[:, 1] + .02, .334) - .03) < .022) & (V[:, 1] < .95); C[b] = lace * (.85 + .2 * (np.mod(np.arctan2(V[b, 0], V[b, 2]) * .5, .04) < .02))[:, None]
        w = (np.linalg.norm(C - sk, axis=1) < .25) & (noise(V, 22, 5) > .62); C[w] = C[w] * .7; k = np.linalg.norm(C - hr, axis=1) < .25; C[k] *= (.86 + .22 * np.sin(V[k, 1] * 90 + V[k, 0] * 40))[:, None]; return C
    finish(s, OUT, 6500, .01, None, paint, ext=.03)

if go('Knuckles'):
    s = Sculpt('Knuckles'); f, d, v = srgb('4b413c'), srgb('6b5a4e'), srgb('8f2222')
    rig(s, .75, 1.15, 1.75, 2.3, (.5, 1.65, .02), (.82, 1.15, .08), (.82, .55, .2), (.24, .7, 0), (.28, .38, .04), (.29, .08, .02))
    s.ell((0, .86, 0), (.4, .34, .33), f, 'Hips', .1).ell((0, 1.38, 0), (.55, .44, .38), f, 'Chest', .18).ell((0, 1.68, -.02), (.42, .22, .28), f, 'Chest', .1)
    s.ell((0, 1.95, .16), (.21, .22, .22), f, 'Head', .08).ell((0, 1.9, .3), (.15, .13, .12), d, 'Head', .05).ell((0, 2.1, .06), (.13, .13, .17), f, 'Head', .06).cap((-.13, 2.02, .33), (.13, 2.02, .33), .045, .045, f, 'Head', .04)
    s.ell((0, 1.855, .42), (.11, .012, .05), black, 'Head', .008, sub=True); [s.ell((k * .035, 1.94, .425), (.018, .014, .03), black, 'Head', .008, sub=True) for k in (-1, 1)]
    for n, k in sides:
        s.path([(k * .46, 1.62, .02), (k * .82, 1.16, .08), (k * .82, .6, .19)], [.2, .165, .15], f, ['Arm' + n, 'Fore' + n], .1); s.ell((k * .82, .42, .22), (.17, .17, .17), d, 'Fore' + n, .06)
        for i in range(4): s.path([(k * .82 + (i - 1.5) * .075, .36, .33), (k * .82 + (i - 1.5) * .078, .27, .34), (k * .82 + (i - 1.5) * .075, .24, .26)], [.047, .045, .04], d, 'Fore' + n, .02)
        s.path([(k * .24, .72, 0), (k * .28, .38, .05), (k * .29, .14, .01)], [.2, .16, .13], f, ['Leg' + n, 'Shin' + n], .07); s.ell((k * .29, .08, .12), (.15, .08, .25), d, 'Shin' + n, .04)
        s.eye((k * .085, 1.985, .365), .04, 'Head', (k * -.05, 0, 1), 'a0601c', 'cfc4ae', .5, 12)
        s.cone((k * .07, 1.85, .42), (k * .075, 1.92, .44), .018, bone_c, 'Head', 6, rings=2, tip=.003)
    # a waistcoat made for someone half his size
    s.shape(lambda P: np.maximum(np.maximum(np.linalg.norm((P - np.array([0, 1.36, 0])) / np.array([.565, .455, .395]), axis=-1) * .4 - .4, np.maximum(np.abs(P[..., 1] - 1.38) - .23, -P[..., 2] + .02)), np.maximum(np.abs(P[..., 0]) - .34, .035 - np.abs(P[..., 0]) + (1.42 - P[..., 1]) * .1)), (-.6, 1.1, 0), (.6, 1.66, .5), v, 'Chest', .006)
    for y in (1.44, 1.32, 1.22): s.ball((.075, y, .392 - abs(y - 1.36) * .16), (.022, .022, .01), srgb('c9a24a'), 'Chest', 6)
    for k in (-1, 1): s.slab((k * .085, 1.68, .315), (.08, .045, .025), srgb('16141a'), 'Chest', rot(z=k * 15, x=-25))
    s.ball((0, 1.68, .33), .03, srgb('16141a'), 'Chest', 7)
    finish(s, OUT, 5200, .012, lambda P: .01 * fbm(P * np.array([1, .5, 1], np.float32), 14, 2, 4), cloth_paint(seed=6), tuft=dict(count=1300, length=.12, width=.026, droop=.9, where=lambda p: (p[:, 1] > .2) & ~((p[:, 2] > .12) & (np.abs(p[:, 0]) < .4) & (p[:, 1] > 1.08) & (p[:, 1] < 1.7)) & ~((p[:, 2] > .2) & (np.abs(p[:, 0]) < .22) & (p[:, 1] > 1.7)) & ~((np.abs(p[:, 0]) > .6) & (p[:, 1] < .56))), soft=.06)

if go('Moss'):
    s = Sculpt('Moss'); m0, nv, wh = srgb('5f7a34'), srgb('2c3a66'), srgb('d8d2c2')
    rig(s, .34, .5, .68, 1.15, (.16, .6, 0), (.24, .47, .03), (.25, .34, .07), (.08, .3, 0), (.085, .17, .01), (.09, .04, .01))
    s.ell((0, .38, 0), (.16, .13, .14), nv, 'Hips', .04).ell((0, .53, 0), (.165, .16, .14), nv, 'Chest', .06).ell((0, .88, 0), (.26, .23, .24), m0, 'Head', .05)
    for n, k in sides:
        s.path([(k * .14, .6, 0), (k * .24, .47, .03), (k * .25, .36, .06)], [.06, .05, .045], nv, ['Arm' + n, 'Fore' + n], .03); s.ell((k * .25, .32, .07), (.04, .045, .04), m0, 'Fore' + n, .01); s.cap((k * .243, .37, .05), (k * .25, .355, .055), .051, .051, wh, 'Fore' + n, .002)
        s.path([(k * .08, .3, 0), (k * .085, .17, .01), (k * .09, .08, .01)], [.075, .055, .045], m0, ['Leg' + n, 'Shin' + n], .03); s.cap((k * .08, .3, 0), (k * .083, .22, .005), .083, .075, nv, 'Leg' + n, .01); s.ell((k * .09, .035, .04), (.055, .035, .09), srgb('3a2a1c'), 'Shin' + n, .01)
        s.eye((k * .1, .9, .185), .07, 'Head', (k * -.04, .03, 1), '5a3a18', pupil=.58); s.ell((k * .26, .87, 0), (.04, .06, .035), m0, 'Head', .02)
    s.ell((0, .77, .23), (.085, .02, .06), black, 'Head', .01, sub=True); s.cone((-.02, .785, .225), (-.02, .755, .235), .014, bone_c, 'Head', 5, rings=1, tip=.004); s.cone((.03, .785, .225), (.03, .76, .235), .012, bone_c, 'Head', 5, rings=1, tip=.004)
    s.shape(lambda P: np.maximum(np.abs(np.linalg.norm((P - np.array([0, .56, 0])) / np.array([.185, .16, .16]), axis=-1) - 1) * .15 - .012, .59 - P[..., 1]), (-.2, .56, -.2), (.2, .72, .2), wh, 'Chest', .006)
    s.slab((0, .565, .15), (.03, .03, .015), srgb('a02a2a'), 'Chest', rot(z=45)); s.lathe([(0, .13), (.02, .16), (.075, .165), (.08, .11), (.085, .0)], wh, 'Head', (0, 1.07, -.01), 20, rot(x=-8, z=8)); s.lathe([(0, .132), (.022, .164), (.03, .1)], nv, 'Head', (0, 1.062, -.01), 20, rot(x=-8, z=8))
    for x, y, z_, r in ((.16, 1.07, .05, .035), (-.19, 1.0, .05, .028), (.2, .98, -.08, .03)): s.cone((x, y - .03, z_), (x * 1.15, y + .06, z_), .009, srgb('d8caa4'), 'Head', 6, rings=2, tip=.009); s.lathe([(0, r), (.012, r * .95), (.03, r * .5), (.036, 0)], srgb('a8432c'), 'Head', (x * 1.15, y + .05, z_), 10)
    def paint(V, N, C):
        C = C * (1 + .3 * fbm(V, 16, 3, 1) * (np.linalg.norm(C - m0, axis=1) < .3))[:, None]; l = (np.linalg.norm(C - m0, axis=1) < .35) & (noise(V, 26, 4) > .45); C[l] = C[l] * .6 + srgb('9db04c') * .4; return C
    finish(s, OUT, 4200, .006, lambda P: .008 * fbm(P, 30, 2, 2) * ((P[:, 1] > .68) & (P[:, 1] < 1.06)), paint, tuft=dict(count=420, length=.035, width=.011, droop=.3, where=lambda p: (p[:, 1] > .7) & (p[:, 1] < 1.1) & (p[:, 2] < .15)), soft=.02)
