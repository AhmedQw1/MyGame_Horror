# softgrain.py -- <out folder> <sigma> <normal.jpg...>: the curls of the cloth were baked smaller than one dot of the picture, so grazing light broke into black specks.
# Smooths these dots away and keeps folds, seams and stitches. The curls come back as a tiled cloth in the material (Art.cs).
import bpy, sys, os, numpy as np
out, sig, *files = sys.argv[sys.argv.index('--') + 1:]; sig = float(sig); r = int(sig * 3 + 1); k = np.exp(-np.arange(-r, r + 1) ** 2 / (2 * sig * sig)); k /= k.sum()
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.image_settings.quality = 94
def blur(a):
    for ax in (0, 1):
        p = np.pad(a, [(r, r) if i == ax else (0, 0) for i in range(3)], mode='edge'); s = np.zeros_like(a)
        for i, w in enumerate(k): s += w * (p[i:i + a.shape[0]] if ax == 0 else p[:, i:i + a.shape[1]])
        a = s
    return a
for f in files:
    im = bpy.data.images.load(f); im.colorspace_settings.name = 'Non-Color'; w, h = im.size; a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); n = a.reshape(h, w, 4)[..., :3] * 2 - 1; b = blur(n); rough = np.abs(n - b).mean(); b /= np.maximum(np.linalg.norm(b, axis=-1, keepdims=True), 1e-4)
    q = np.ones((h, w, 4), np.float32); q[..., :3] = b * .5 + .5; o = bpy.data.images.new('o', w, h); o.colorspace_settings.name = 'Non-Color'; o.pixels.foreach_set(q.ravel()); o.filepath_raw = f'{out}/{os.path.basename(f)}'; o.file_format = 'JPEG'; o.save(); print('MADE', os.path.basename(f), w, h, 'grain %.3f' % rough, 'after %.3f' % np.abs(b - blur(b)).mean())
