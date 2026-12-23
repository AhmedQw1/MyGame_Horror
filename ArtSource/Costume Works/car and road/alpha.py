import bpy, numpy as np, os, glob
R = "work/"; P = R + 'proj/Assets/MonsterSuit/Art/Props/'
def px(p): im = bpy.data.images.load(p); im.colorspace_settings.name = 'Non-Color'; a = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(im.size[1], im.size[0], 4)
for n in ('fern_02', 'shrub_01', 'shrub_02', 'shrub_03', 'grass_medium_01', 'grass_medium_02'):
    f = glob.glob(R + 'road/ph/' + n + '/alpha.*')
    if not f: print('NONE', n); continue
    c = px(R + 'road/out/Props/' + n + '_color.jpg'); a = px(f[0]); st = a.shape[0] // c.shape[0]; a = a[::max(1, st), ::max(1, st)]; c[..., 3] = a[..., 0]; im = bpy.data.images.new('x', c.shape[1], c.shape[0], alpha=True); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(c.ravel()); im.filepath_raw = P + n + '_color.png'; im.file_format = 'PNG'; im.save(); os.remove(P + n + '_color.jpg'); print('ALPHA', n, c.shape, float((c[..., 3] > .5).mean()))
