# Three monster suits around the shared skeleton, in T-pose. Game axes: x right, y up, z forward.
import sys, os, math
import numpy as np
A = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, A)
from sculpt2 import *
OUT = A + '/out/Characters'; want = sys.argv[sys.argv.index('--') + 1:]
J = dict(pelvis=(0,.917,-.05), spine_01=(0,1.017,-.024), spine_02=(0,1.14,-.009), spine_03=(0,1.282,-.013), neck_01=(0,1.452,-.051), head=(0,1.568,.011))
SIDE = {}
for s, q in (('l', -1), ('r', 1)):
    J.update({f'clavicle_{s}': (.019*q,1.425,.063), f'upperarm_{s}': (.174*q,1.446,-.065), f'lowerarm_{s}': (.47*q,1.444,-.073), f'hand_{s}': (.75*q,1.439,-.068),
              f'thumb_01_{s}': (.77*q,1.416,-.029), f'index_01_{s}': (.851*q,1.435,-.019), f'middle_01_{s}': (.857*q,1.437,-.045), f'ring_01_{s}': (.854*q,1.437,-.075),
              f'thigh_{s}': (.089*q,.932,.001), f'calf_{s}': (.089*q,.526,.019), f'foot_{s}': (.089*q,.098,-.048), f'ball_{s}': (.089*q,.015,.113)})
PAR = dict(pelvis='root', spine_01='pelvis', spine_02='spine_01', spine_03='spine_02', neck_01='spine_03', head='neck_01')
for s in 'lr': PAR.update({f'clavicle_{s}': 'spine_03', f'upperarm_{s}': f'clavicle_{s}', f'lowerarm_{s}': f'upperarm_{s}', f'hand_{s}': f'lowerarm_{s}', f'thumb_01_{s}': f'hand_{s}', f'index_01_{s}': f'hand_{s}', f'middle_01_{s}': f'hand_{s}', f'ring_01_{s}': f'hand_{s}', f'thigh_{s}': 'pelvis', f'calf_{s}': f'thigh_{s}', f'foot_{s}': f'calf_{s}', f'ball_{s}': f'foot_{s}'})
TIP = dict(pelvis='spine_01', spine_01='spine_02', spine_02='spine_03', spine_03='neck_01', neck_01='head')
for s in 'lr': TIP.update({f'clavicle_{s}': f'upperarm_{s}', f'upperarm_{s}': f'lowerarm_{s}', f'lowerarm_{s}': f'hand_{s}', f'hand_{s}': f'middle_01_{s}', f'thigh_{s}': f'calf_{s}', f'calf_{s}': f'foot_{s}', f'foot_{s}': f'ball_{s}'})

def rig(S):
    S.bone('root', (0, 0, 0), (0, 0, .1))
    for b, p in J.items():
        if b in TIP: t = J[TIP[b]]
        elif b == 'head': t = (0, 1.8, .011)
        elif b.startswith('ball'): t = (p[0], p[1], p[2] + .09)
        else: q = 1 if b.endswith('_r') else -1; t = (p[0] + .05 * q, p[1], p[2])
        S.bone(b, p, t, PAR[b])

def body(S, fur, belly, sole, claw, tail=False):
    f, b = srgb(fur), srgb(belly)
    # A big sagging body: heavy hips, round belly, no neck.
    S.ell((0, 1.02, .0), (.30, .25, .25), f, 'pelvis', .1).ell((0, 1.1, .045), (.29, .30, .25), f, 'spine_01', .1).ell((0, 1.2, .02), (.29, .28, .225), f, 'spine_02', .12)
    S.ell((0, 1.36, -.02), (.27, .19, .19), f, 'spine_03', .12)
    S.ell((0, 1.1, .12), (.215, .30, .20), b, 'spine_01', .035)
    for s, q in (('l', -1), ('r', 1)):
        S.cap((.13*q, 1.43, -.045), (.24*q, 1.445, -.062), .125, .118, f, f'clavicle_{s}', .1)
        S.cap((.22*q, 1.446, -.065), (.47*q, 1.444, -.073), .112, .098, f, f'upperarm_{s}', .07)
        S.cap((.47*q, 1.444, -.073), (.70*q, 1.439, -.068), .102, .112, f, f'lowerarm_{s}', .06)
        S.ell((.69*q, 1.44, -.068), (.05, .125, .125), f, f'lowerarm_{s}', .03)
        S.ell((.80*q, 1.437, -.055), (.095, .058, .10), srgb(sole), f'hand_{s}', .04)
        for bn, dz, L in (('index_01', .03, .10), ('middle_01', -.045, .115), ('ring_01', -.118, .10)):
            a = (.855*q, 1.437, dz); e = ((.855 + L)*q, 1.432, dz * 1.12); S.cap(a, e, .038, .034, srgb(sole), f'{bn}_{s}', .022)
            S.cone((e[0] + .018*q, e[1] - .004, e[2]), (e[0] + .095*q, e[1] - .035, e[2]), .021, srgb(claw), f'{bn}_{s}', bend=(0, -.012, 0), tip=.003, colortip=srgb(claw) * .55)
        S.cap((.77*q, 1.42, .02), (.845*q, 1.405, .085), .036, .032, srgb(sole), f'thumb_01_{s}', .025)
        S.cone((.852*q, 1.402, .096), (.895*q, 1.375, .148), .019, srgb(claw), f'thumb_01_{s}', tip=.003, colortip=srgb(claw) * .55)
        S.cap((.135*q, .90, .0), (.15*q, .55, .015), .135, .108, f, f'thigh_{s}', .045)
        S.cap((.15*q, .55, .015), (.15*q, .2, -.03), .108, .122, f, f'calf_{s}', .04)
        S.ell((.15*q, .185, -.025), (.134, .06, .14), f, f'calf_{s}', .025)
        S.ell((.152*q, .085, .02), (.105, .085, .16), srgb(sole), f'foot_{s}', .035)
        S.ell((.158*q, .065, .15), (.112, .068, .10), srgb(sole), f'ball_{s}', .035)
        for k in (-1, 0, 1): S.cone(((.158 + k*.06)*q, .06, .225 - abs(k)*.02), ((.16 + k*.075)*q, .022, .31 - abs(k)*.03), .025, srgb(claw), f'ball_{s}', bend=(0, -.008, 0), tip=.004, colortip=srgb(claw) * .55)

def seam(d, w): return np.exp(-(d / w) ** 2)
def stitches(P, axis, line, freq, w=.004, long=.022):
    """Crossing thread along a seam. line = distance from the seam, axis = position along it."""
    return (np.abs(line) < long) & (np.abs(((axis * freq) % 1) - .5) < .5 * w * freq)

def folds(P):
    x, y, z = np.abs(P[..., 0]), P[..., 1], P[..., 2]; b = fbm(P, 9, 3, 3) * .006 + fbm(P, 28, 2, 5) * .0022
    arm = np.clip((x - .3) * 8, 0, 1) * (x < .72); b += arm * np.sin(x * 95 + noise(P, 11, 2) * 2.6) * .0055 * (.35 + .65 * np.exp(-((x - .47) / .09) ** 2) + .5 * np.exp(-((x - .66) / .05) ** 2))
    leg = np.clip((.86 - y) * 6, 0, 1) * (y > .16) * (x < .4); b += leg * np.sin(y * 78 + noise(P, 9, 4) * 2.8) * .008 * (.25 + .75 * np.exp(-((y - .54) / .09) ** 2) + .8 * np.exp(-((y - .26) / .07) ** 2))
    b += np.exp(-((y - .9) / .05) ** 2) * (x < .4) * np.sin(y * 120 + noise(P, 14, 6) * 2) * .005
    front = (x < .02) * (z > .05) * (y < 1.5) * (y > .8); b += np.exp(-(P[..., 0] / .008) ** 2) * (np.abs(z) > .05) * (y < 1.56) * (y > .75) * .007
    return b

def cover(fur, belly, sole, patch, seed):
    F0, B0, S0, P0 = srgb(fur), srgb(belly), srgb(sole), srgb(patch)
    def spots(P):
        """Bald patches and sewn-on cloth. Returns how bald, and where the cloth is."""
        n = fbm(P, 5.2, 3, seed); bald = np.clip((n - .30) * 7, 0, 1)
        cloth = np.zeros(len(P), np.float32); edge = np.full(len(P), 9., np.float32)
        for c, r in PATCH[seed]:
            q = (P - np.array(c)) @ rot(seed * 20 % 50, 30, seed * 13 % 40); d = np.abs(q).max(-1) - r; cloth = np.maximum(cloth, (d < 0)); edge = np.minimum(edge, np.abs(d) + 0.0)
        return bald, cloth, edge
    def paint(V, N, C):
        x, y, z = V.T; C = C * (1 + fbm(V, 7, 3, seed + 9) * .22 + fbm(V, 60, 2, seed + 2) * .12)[:, None]
        bald, cloth, edge = spots(V); C += (S0 * .55 - C) * (bald * .6)[:, None]
        C[cloth > 0] = P0 * (1 + .25 * np.sin(x * 420) * np.sin(y * 420))[cloth > 0][:, None]
        th = (edge < .012) & (np.sin((x + y + z) * 260) > .1); C[th] = (.72, .66, .55)
        # Years of dirt from the floor up, under the arms and down the front.
        low = np.clip((.42 - y) * 2.2, 0, 1) * (np.abs(x) < .5); C *= (1 - .62 * low * (.6 + .4 * noise(V, 13, 1)))[:, None]
        drip = np.clip(noise(V * np.array([1, .18, 1], np.float32), 26, seed) - .25, 0, 1) * np.clip((1.5 - y) * 2, 0, 1); C *= (1 - .5 * drip)[:, None]
        s = (np.abs(z) > .04) & (y < 1.56) & (y > .75) & (np.abs(x) < .3); d = np.where(s, x, 9.)
        C *= (1 - .75 * seam(d, .007))[:, None]; C[stitches(V, y, d, 26, .006, .018)] = (.62, .56, .45)
        return C
    def fur_len(V, N):
        x, y, z = V.T; bald, cloth, _ = spots(V); d = np.abs(np.where((y < 1.56) & (y > .75), x, 9.)); L = np.ones(len(V), np.float32) * (.75 + .25 * noise(V, 5, 8))
        L *= 1 - .85 * bald; L[cloth > 0] = 0; L *= np.clip(d / .03, .1, 1)
        hand = np.abs(x) > .735; foot = (y < .135) | ((z > .13) & (y < .16)); L[hand | foot] = .12
        return L
    return paint, fur_len
PATCH = {1: [((.17, 1.02, .22), .075), ((-.2, .72, .12), .06), ((.5, 1.5, -.05), .05), ((-.12, 1.85, .2), .05)], 2: [((-.16, 1.2, .2), .08), ((.2, .5, .1), .06), ((-.58, 1.5, -.05), .055), ((.18, 1.62, .2), .045)], 3: [((.15, 1.3, .15), .07), ((-.14, .95, .24), .06), ((.1, .4, .14), .055), ((-.15, 1.95, .1), .05)]}

def surf(S, c, look, r):
    """Moves a point out until all of its rim is just above the cloth."""
    c = np.array(c, np.float32); u = np.cross((0, 1, 0), look); u /= np.linalg.norm(u); w = np.cross(look, u); best = -9
    for i in range(9):
        o = c + (0 if i == 8 else (u * math.cos(i * math.pi / 4) + w * math.sin(i * math.pi / 4)) * r); T = np.linspace(-.1, .12, 111, dtype=np.float32); d = S.field(o[None] + look[None] * T[:, None]); k = np.nonzero(d < 0)[0]
        if len(k): best = max(best, T[k[-1]]) if i < 8 else max(best, T[k[-1]] - .004)
    return (c + look * (best + .004)).astype(np.float32)
def hole_eye(S, c, r, look, ring):
    """A see-through eye: a stitched rim around black mesh."""
    look = np.array(look, np.float32); look /= np.linalg.norm(look); u = np.cross((0, 1, 0), look); u /= np.linalg.norm(u); w = np.cross(look, u); c = surf(S, c, look, r); V, F = [], []
    for i in range(24):
        a = 2 * math.pi * i / 24; e = u * math.cos(a) + w * math.sin(a)
        for j in range(8): t = 2 * math.pi * j / 8; V.append(c + e * (r + .014 * math.cos(t)) + look * .014 * math.sin(t))
    for i in range(24):
        for j in range(8): F.append((i * 8 + j, i * 8 + (j + 1) % 8, (i + 1) % 24 * 8 + (j + 1) % 8, (i + 1) % 24 * 8 + j))
    S.mesh(V, F, srgb(ring), 'head'); V = [c - look * .006] + [c - look * .004 + (u * math.cos(2 * math.pi * i / 20) + w * math.sin(2 * math.pi * i / 20)) * r for i in range(20)]
    S.mesh(V, [(0, i + 1, (i + 1) % 20 + 1) for i in range(20)], (.012, .012, .014), 'head')

def button(S, c, r, look, col):
    look = np.array(look, np.float32); look /= np.linalg.norm(look); c = surf(S, c, look, r); R = np.stack([np.cross((0, 1, 0), look) / np.linalg.norm(np.cross((0, 1, 0), look)), np.cross(look, np.cross((0, 1, 0), look)) / np.linalg.norm(np.cross((0, 1, 0), look)), look], 1).astype(np.float32)
    Rz = R @ rot(90, 0, 0); S.lathe([(-.008, r * .96), (.004, r), (.012, r * .96), (.013, r * .78), (.006, r * .7), (.006, .001)], srgb(col), 'head', c, 22, Rz)
    for a, b in ((-1, -1), (1, 1)): S.cap  # thread is painted by the pieces below
    for k in (45, -45): S.slab(np.array(c, np.float32) + look * .011, (r * .5, .0035, .003), srgb('c9bfa8'), 'head', R @ rot(0, 0, k))

def grin():
    S = Sculpt('SuitGrin'); rig(S); fur, belly, sole = '5a3c28', '8f7a58', '241b16'; f = srgb(fur); body(S, fur, belly, sole, 'b9ab8c')
    S.ell((0, 1.80, .03), (.255, .27, .245), f, 'head', .08).ell((0, 1.70, .06), (.27, .19, .235), f, 'head', .08)
    S.ell((0, 1.735, .165), (.21, .15, .135), srgb('6e573c'), 'head', .03)
    # A mouth far too wide, cut out of the cloth.
    def mouth(P):
        x, y, z = P[..., 0], P[..., 1], P[..., 2]; c = 1.655 + 1.15 * x * x; h = .043 * np.sqrt(np.clip(1 - (x / .205) ** 2, 0, 1)); return np.maximum(np.maximum(np.abs(y - c) - h, np.abs(x) - .205) , .165 - z - .55 * x * x)
    S.shape(mouth, (-.22, 1.58, .1), (.22, 1.75, .34), (.02, .012, .012), 'head', .012, True)
    for i in range(11):
        x = (i - 5) * .036; y = 1.655 + 1.15 * x * x; h = .043 * math.sqrt(max(0, 1 - (x / .205) ** 2)); z = .285 - 1.35 * x * x; k = .6 + .4 * math.sin(i * 2.3)
        if h > .008: S.cone((x, y + h + .008, z), (x + .003, y + h - .052 * k, z + .004), .0175, srgb('cfc3a2'), 'head', 6, tip=.003, colortip=srgb('8f8262')); S.cone((x + .018, y - h - .008, z), (x + .016, y - h + .046 * k, z + .002), .0165, srgb('cfc3a2'), 'head', 6, tip=.003, colortip=srgb('8f8262'))
    hole_eye(S, (-.1, 1.835, .253), .052, (-.3, .12, 1), '3a2a1c'); hole_eye(S, (.105, 1.85, .25), .06, (.3, .16, 1), '3a2a1c')
    for q in (-1, 1): S.path([(.13*q, 2.0, -.01), (.2*q, 2.08, -.02), (.215*q, 2.16, .0)], [.045, .032, .012], srgb('8a7a5c'), 'head', .02); S.ell((.245*q, 1.86, -.02), (.05, .075, .035), f, 'head', .03, rot(0, 0, -25*q))
    paint, L = cover(fur, belly, sole, '5c2a22', 1)
    def paint2(V, N, C):
        dark = (V[:, 2] < .34) & (V[:, 2] > .1) & (mouth(V) < .006); C = paint(V, N, C); C[dark] = (.018, .01, .01)
        x, y, z = V.T; m = np.abs(y - (1.655 + 1.15 * x * x)); h = .043 * np.sqrt(np.clip(1 - (x / .205) ** 2, 0, 1)); rim = (np.abs(m - h - .012) < .007) & (np.abs(x) < .2) & (z > .18) & (np.sin(x * 330) > .2); C[rim] = (.6, .52, .42); return C
    def L2(V, N):
        l = L(V, N); x, y, z = V.T; l[(mouth(V) < .012) & (z > .1)] = 0; face = np.clip((z - .19) * 9, 0, 1) * (y > 1.6) * (y < 1.98); l *= 1 - .78 * face; return l
    return finish(S, OUT, tris=9500, voxel=.0062, bump=folds, paint=paint2, fur=L2, size=2048, ext=.022, dirt=.5, soft=.045)

def rabbit():
    S = Sculpt('SuitRabbit'); rig(S); fur, belly, sole = '8f8678', 'b7a99a', '4a3c36'; f = srgb(fur); body(S, fur, belly, sole, '8f826c')
    S.ell((0, 1.80, .02), (.225, .265, .225), f, 'head', .08).ell((0, 1.71, .07), (.215, .165, .2), f, 'head', .08)
    for q in (-1, 1): S.ell((.075*q, 1.70, .215), (.095, .078, .075), srgb('b7a99a'), 'head', .03)
    S.ell((0, 1.755, .275), (.03, .022, .02), srgb('5c2f2c'), 'head', .01)
    S.path([(-.1, 2.02, -.02), (-.13, 2.22, -.05), (-.14, 2.42, -.06), (-.13, 2.54, -.03)], [.05, .06, .052, .022], f, 'head', .03)
    S.path([(.1, 2.02, -.02), (.15, 2.2, -.03), (.23, 2.29, .05), (.27, 2.2, .14), (.275, 2.09, .17)], [.05, .06, .055, .05, .022], f, 'head', .03)
    for q in (-1,): S.path([(-.1, 2.06, .03), (-.13, 2.22, .005), (-.14, 2.40, -.012)], [.02, .032, .024], srgb('7d4a48'), 'head', .012)
    hole_eye(S, (-.098, 1.86, .2), .058, (-.42, .1, 1), '2b2420'); button(S, (.1, 1.868, .212), .052, (.4, .12, 1), '1c1a1e')
    paint, L = cover(fur, belly, sole, '3d4a5c', 2)
    def paint2(V, N, C):
        C = paint(V, N, C); x, y, z = V.T; f = z > .2; mouthline = f & (np.abs(y - (1.665 + np.abs(x) * .16)) < .006) & (np.abs(x) < .15); C[mouthline] = (.03, .02, .02)
        cross = f & (np.abs(y - (1.665 + np.abs(x) * .16)) < .026) & (np.abs(x) < .15) & (np.abs(((x * 27) % 1) - .5) < .1); C[cross] = (.04, .03, .03); return C
    def L2(V, N):
        l = L(V, N); x, y, z = V.T; face = np.clip((z - .16) * 9, 0, 1) * (y > 1.6) * (y < 2.0); l *= 1 - .72 * face; l[(z > .2) & (np.abs(y - 1.68) < .03) & (np.abs(x) < .16)] *= .25; return l
    return finish(S, OUT, tris=9500, voxel=.0062, bump=folds, paint=paint2, fur=L2, size=2048, ext=.022, dirt=.5, soft=.045)

def goat():
    S = Sculpt('SuitGoat'); rig(S); fur, belly, sole = '3a3634', '6b5d50', '1e1a19'; f = srgb(fur); body(S, fur, belly, sole, 'a59a80')
    S.ell((0, 1.80, .0), (.215, .25, .22), f, 'head', .08).cap((0, 1.80, .1), (0, 1.66, .33), .145, .1, f, 'head', .07).ell((0, 1.635, .355), (.085, .06, .055), srgb('6b5d50'), 'head', .03)
    S.cap((0, 1.60, .27), (0, 1.45, .3), .04, .012, srgb('4d4640'), 'head', .03)
    for q in (-1, 1):
        S.path([(.11*q, 1.99, -.03), (.2*q, 2.13, -.09), (.31*q, 2.17, -.17), (.4*q, 2.09, -.2), (.43*q, 1.98, -.16)], [.055, .047, .038, .027, .012], srgb('7c6e56'), 'head', .02)
        S.cap((.2*q, 1.85, -.02), (.36*q, 1.78, .0), .045, .02, f, 'head', .03); S.ell((.032*q, 1.65, .402), (.013, .009, .012), (.02, .015, .015), 'head', .004)
    hole_eye(S, (-.135, 1.85, .175), .05, (-.75, .12, 1), '241e1c'); hole_eye(S, (.135, 1.85, .175), .05, (.75, .12, 1), '241e1c')
    paint, L = cover(fur, belly, sole, '6a5a34', 3)
    def bump(P):
        b = folds(P); x, y, z = np.abs(P[..., 0]), P[..., 1], P[..., 2]; horn = (y > 1.96) & (x > .1) | (x > .3) & (y > 1.93); a = np.arctan2(y - 2.0, x - .25); return np.where(horn, np.sin(a * 26) * .0045, b)
    def paint2(V, N, C):
        C = paint(V, N, C); x, y, z = V.T; m = (z > .26) & (np.abs(y - (1.622 + (z - .3) * -.12)) < .006) & (y < 1.68); C[m] = (.02, .012, .012); return C
    def L2(V, N):
        l = L(V, N); x, y, z = V.T; l[((y > 1.98) & (np.abs(x) > .1)) | ((np.abs(x) > .37) & (y > 1.9))] = 0; face = np.clip((z - .15) * 6, 0, 1) * (y > 1.58) * (y < 2.0); l *= 1 - .75 * face; l[(y < 1.6) & (z > .24) & (np.abs(x) < .06)] = 1; return l
    return finish(S, OUT, tris=9500, voxel=.0062, bump=bump, paint=paint2, fur=L2, size=2048, ext=.022, dirt=.5, soft=.045)
for fn in (grin, rabbit, goat):
    if not want or fn.__name__ in want: fn()
