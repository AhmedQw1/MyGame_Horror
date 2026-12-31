# fire.py -- <out.jpg> [size]: the bed of a furnace as one looks into it: glowing coal below, tongues of flame in the middle, soot at the rim.
import bpy, sys, numpy as np
A = sys.argv[sys.argv.index('--') + 1:]; out = A[0]; n = int(A[1]) if len(A) > 1 else 512
rng = np.random.default_rng(7)
def smooth(t): return t * t * (3 - 2 * t)
def noise(x, y, seed):
    r = np.random.default_rng(seed); g = r.random((128, 128)); xi = np.floor(x).astype(int); yi = np.floor(y).astype(int); fx = smooth(x - xi); fy = smooth(y - yi); a = lambda i, j: g[(yi + j) % 128, (xi + i) % 128]
    return (a(0, 0) * (1 - fx) + a(1, 0) * fx) * (1 - fy) + (a(0, 1) * (1 - fx) + a(1, 1) * fx) * fy
def fbm(x, y, seed, o=5): return sum(noise(x * 2 ** i, y * 2 ** i, seed + i) * .5 ** i for i in range(o)) / sum(.5 ** i for i in range(o))
v, u = np.mgrid[0:n, 0:n] / n; v = v[:, :]; x = u * 2 - 1; y = v * 2 - 1  # y up, as Blender stores pictures from below
# tongues: stretched upwards, pulled sideways by slow noise
wx = x + .22 * (fbm(u * 3 + 5, v * 2.2, 11) - .5) + .07 * (fbm(u * 9, v * 5, 21) - .5)
tong = fbm(wx * 4.2 + 9, v * 1.7 + 3, 31); ridge = 1 - np.abs(2 * fbm(wx * 3.1 + 2, v * 1.35, 41) - 1)
height = .95 - .62 * np.abs(x) ** 1.6; up = (v - .16) / np.maximum(height, .05)
flame = np.clip(1.25 - up * 1.12, 0, 1) * np.clip((ridge - .52) * 3.4, 0, 1) ** 1.2 * (.55 + .8 * tong) * np.clip((v - .1) * 9, 0, 1)
# coal bed: cells with dark crusts and glowing cracks
pts = rng.random((230, 2)) * (1, .42) ; d1 = np.full((n, n), 9.); d2 = np.full((n, n), 9.); who = np.zeros((n, n), int)
for i, (px, py) in enumerate(pts):
    d = np.hypot(u - px, (v - py) * 1.25); closer = d < d1; d2 = np.where(closer, d1, np.minimum(d2, d)); who = np.where(closer, i, who); d1 = np.where(closer, d, d1)
crack = np.clip(1 - (d2 - d1) / .020, 0, 1); heat = rng.random(230)[who]; bed = np.clip((.40 + .05 * np.sin(u * 17) - v) * 14, 0, 1); lump = np.clip(1.2 - d1 / .045, 0, 1)
glow = bed * (.09 * lump + .85 * crack ** 2.2 * (.25 + 1.0 * fbm(u * 7, v * 7, 51)) + .42 * (heat > .7) * lump * (.4 + .9 * fbm(u * 14, v * 14, 61)))
h = np.maximum(glow * .95, flame * (1 - .5 * bed)); rim = np.clip((1.0 - np.hypot(x, y)) * 3.2, 0, 1); h = h * rim; h += .05 * rim * np.exp(-((v - .3) / .3) ** 2)
stops = np.array([0, .12, .3, .52, .74, 1.]); cols = np.array([(.006, .003, .002), (.10, .012, .004), (.55, .075, .012), (.98, .27, .03), (1., .58, .14), (1., .86, .46)])
rgb = np.stack([np.interp(np.clip(h, 0, 1), stops, cols[:, k]) for k in range(3)], -1); srgb = np.where(rgb <= .0031308, rgb * 12.92, 1.055 * np.clip(rgb, 0, 1) ** (1 / 2.4) - .055)
im = bpy.data.images.new('fire', n, n); q = np.ones((n, n, 4), np.float32); q[..., :3] = np.clip(srgb, 0, 1); im.pixels.foreach_set(q.ravel()); im.filepath_raw = out; im.file_format = 'JPEG'; im.save(); print('MADE', out)
