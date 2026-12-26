# Fine cloth for big things: the photographed fabric in gray around a middle of one half. blender -b -P detail.py -- <surfaces folder> <names...>
import bpy, sys, numpy as np
d, *names = sys.argv[sys.argv.index('--') + 1:]
for n in names:
    im = bpy.data.images.load(f'{d}/{n}_color.jpg'); w, h = im.size; a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); a = a.reshape(h, w, 4)[..., :3]; lin = np.where(a < .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4) @ np.array([.2126, .7152, .0722], np.float32)
    k = max(1, w // 1024); lin = lin[:h // k * k, :w // k * k].reshape(h // k, k, w // k, k).mean((1, 3)); g = lin / lin.mean(); g = np.clip(.5 * g, 0, 1); g += .5 - g.mean(); q = np.ones((*g.shape, 4), np.float32); q[..., :3] = np.clip(g, 0, 1)[..., None]
    o = bpy.data.images.new(n, g.shape[1], g.shape[0]); o.colorspace_settings.name = 'Non-Color'; o.pixels.foreach_set(q.ravel()); o.filepath_raw = f'{d}/{n}_detail.jpg'; o.file_format = 'JPEG'; o.save(); print('MADE', n, g.shape, 'spread', g.std())
