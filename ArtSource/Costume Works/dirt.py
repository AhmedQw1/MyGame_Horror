# Decals: puddles, leaks, grime, stains, drag marks, footprints. Seamless edges, all with soft alpha.
import bpy, os, math
import numpy as np
A = os.path.dirname(os.path.abspath(__file__)); O = A + '/out/Decals'; os.makedirs(O, exist_ok=True); N = 1024; rng = np.random.default_rng(7)
def noise(f, seed, w=N, h=N, fx=None):
    r = np.random.default_rng(seed); fy = f; fx = fx or f; g = r.random((fy + 2, fx + 2)).astype(np.float32); y = np.linspace(0, fy, h, endpoint=False); x = np.linspace(0, fx, w, endpoint=False); yi, xi = y.astype(int), x.astype(int); ty, tx = y - yi, x - xi; ty = (ty * ty * (3 - 2 * ty))[:, None]; tx = tx * tx * (3 - 2 * tx)
    return (g[yi][:, xi] * (1 - tx) + g[yi][:, xi + 1] * tx) * (1 - ty) + (g[yi + 1][:, xi] * (1 - tx) + g[yi + 1][:, xi + 1] * tx) * ty
def fbm(f, seed, o=5, fx=None): return sum(noise(f * 2 ** i, seed + i, fx=fx and fx * 2 ** i) * .5 ** i for i in range(o)) / sum(.5 ** i for i in range(o))
Y, X = np.mgrid[0:N, 0:N].astype(np.float32) / N * 2 - 1; R = np.hypot(X, Y)
def st(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def save(name, rgb, a, smooth=None):
    q = np.ones((N, N, 4), np.float32); q[..., :3] = np.clip(rgb, 0, 1); q[..., 3] = np.clip(a, 0, 1); im = bpy.data.images.new(name, N, N, alpha=True); im.colorspace_settings.name = 'Non-Color'; im.alpha_mode = 'STRAIGHT'; im.pixels.foreach_set(q.ravel()); im.filepath_raw = f'{O}/{name}_color.png'; im.file_format = 'PNG'; im.save()
    if smooth is not None: m = np.zeros((N, N, 4), np.float32); m[..., 1] = 1; m[..., 3] = np.clip(smooth, 0, 1); im = bpy.data.images.new(name + 'm', N, N, alpha=True); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(m.ravel()); im.filepath_raw = f'{O}/{name}_mask.png'; im.file_format = 'PNG'; im.save()
def col(*c): return np.ones((N, N, 3), np.float32) * np.array(c, np.float32)
for k in range(3):
    f = fbm(3, 40 + k * 9, 6) + .5 - R * .72 - st(.75, .98, R); a = st(.42, .52, f); save(f'Puddle{k}', col(.10, .095, .085) * (1 - .3 * st(.5, .6, f))[..., None], a * .82, .5 + .46 * st(.42, .56, f))
for k in range(3):
    f = fbm(4, 80 + k * 9, 6); a = st(.95, .1, R + (f - .5) * 1.3) * (.35 + .65 * fbm(12, 90 + k, 4)); save(f'Grime{k}', col(.085, .07, .05), a * .85, col(.12, 0, 0)[..., 0])
for k in range(3):
    s = fbm(2, 120 + k * 5, 3, fx=26); top = 1 - (Y * .5 + .5); L = .25 + .75 * noise(1, 130 + k, fx=22); a = st(.46, .8, s) * st(1., .4, (top) / L) * st(1, .82, np.abs(X)) * st(0, .02, top); a = np.maximum(a, st(.10, .0, top) * st(1, .7, np.abs(X)) * fbm(6, 140 + k) * .8); c = col(.20, .10, .045) if k < 2 else col(.06, .055, .045); save(f'Leak{k}', c * (.7 + .6 * fbm(9, 150 + k))[..., None], a * .8, col(.2, 0, 0)[..., 0])
for k, c in enumerate(((.42, .03, .03), (.05, .16, .40), (.45, .30, .03), (.07, .26, .12))):
    f = fbm(3, 200 + k * 9, 6) + .5 - R * .8; a = st(.4, .47, f); d = np.zeros((N, N), np.float32); r = np.random.default_rng(300 + k)
    for _ in range(70): an = r.random() * 6.28; di = .35 + r.random() ** .6 * .6; q = .006 + r.random() ** 3 * .035; d = np.maximum(d, st(q, q * .7, np.hypot(X - di * math.cos(an), Y - di * math.sin(an))))
    a = np.maximum(a, d); save(f'Dye{k}', col(*c) * (.55 + .7 * fbm(6, 220 + k))[..., None], a * (.7 + .25 * st(.4, .5, f)), .25 + .45 * st(.45, .6, f))
s = fbm(2, 400, 4, fx=1); path = (noise(3, 401, fx=1) - .5) * .5; w = np.abs(X - path); a = st(.34, .1, w + (fbm(3, 402, 5, fx=20) - .5) * .5) * st(1, .7, np.abs(Y)) * (.4 + .8 * fbm(2, 410, 4, fx=40)); save('Drag0', col(.11, .035, .025), a * .85, col(.35, 0, 0)[..., 0])
f = fbm(5, 500, 6); cr = np.abs(fbm(3, 510, 6) - .5); a = np.maximum(st(.012, .0, cr) * .9, st(.6, .75, f) * .0) * st(1, .6, R); save('Crack0', col(.03, .028, .025), a, col(.05, 0, 0)[..., 0])
a = np.zeros((N, N), np.float32)
for i in range(5):
    sx = .16 * (1 if i % 2 else -1); cy = -.8 + i * .4; u, v = (X - sx) / .085, (Y - cy) / .2; sole = st(1.05, .95, np.hypot(u * (1 + .25 * (v < 0)), v)); gap = st(.05, .09, np.abs(v + .22)); tread = .55 + .45 * (np.sin(v * 38) > -.2); a = np.maximum(a, sole * gap * tread * (1 - .16 * i))
save('Steps0', col(.075, .06, .045), a * .7 * (.5 + .7 * fbm(16, 610, 3)), col(.15, 0, 0)[..., 0]); print('DECALS', len(os.listdir(O)))
