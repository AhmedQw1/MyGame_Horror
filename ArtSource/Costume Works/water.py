# Ripples for the river: a tiling normal map and an almost even dark color.
import bpy, sys, numpy as np
out = sys.argv[sys.argv.index('--') + 1]; n = 512; y, x = np.mgrid[0:n, 0:n] / n * 2 * np.pi; rng = np.random.default_rng(4); h = np.zeros((n, n))
for i in range(46): kx, ky = rng.integers(-9, 10), rng.integers(-16, 17); k = np.hypot(kx, ky); h += np.sin(kx * x + ky * y + rng.uniform(0, 6.3)) / (1 + k) ** 1.05 if k > 2 else 0
h /= h.std(); gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * 1.9; gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * 1.9; N = np.stack([-gx, -gy, np.ones_like(h)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True)
def save(a, name): im = bpy.data.images.new(name, n, n); im.colorspace_settings.name = 'Non-Color'; q = np.ones((n, n, 4), np.float32); q[..., :3] = a; im.pixels.foreach_set(q.ravel()); im.filepath_raw = f'{out}/{name}.jpg'; im.file_format = 'JPEG'; im.save()
save(N * .5 + .5, 'river_water_normal'); c = .5 + h * .035; save(np.stack([c, c * 1.02, c], -1), 'river_water_color'); print('MADE water')
