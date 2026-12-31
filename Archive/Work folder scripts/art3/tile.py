# tile.py -- <png> <cols> <width of one> pictures...: puts pictures side by side on a brick-coloured ground, so that see-through ones can be judged
import bpy, sys, numpy as np
A = sys.argv[sys.argv.index('--') + 1:]; png, cols, W, files = A[0], int(A[1]), int(A[2]), A[3:]
ims = []
for f in files:
    im = bpy.data.images.load(f); w, h = im.size; H = max(1, round(W * h / w)); im.scale(W, H); a = np.empty(W * H * 4, np.float32); im.pixels.foreach_get(a); a = a.reshape(H, W, 4); g = np.array([.36, .22, .17], np.float32); ims.append(a[..., :3] * a[..., 3:] + g * (1 - a[..., 3:]))
rows = [ims[i:i + cols] for i in range(0, len(ims), cols)]; hs = [max(x.shape[0] for x in r) + 8 for r in rows]; out = np.zeros((sum(hs), cols * (W + 8), 4), np.float32); out[..., 3] = 1; y = out.shape[0]
for r, h in zip(rows, hs):
    y -= h
    for k, x in enumerate(r): out[y + h - 8 - x.shape[0]:y + h - 8, k * (W + 8):k * (W + 8) + W, :3] = x
o = bpy.data.images.new('o', out.shape[1], out.shape[0]); o.pixels.foreach_set(out.ravel()); o.filepath_raw = png; o.file_format = 'PNG'; o.save(); print('MADE tile')
