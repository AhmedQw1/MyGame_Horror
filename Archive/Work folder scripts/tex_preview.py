import sys, os, time, bpy, numpy as np
sys.path.insert(0, r"C:\Users\build\OneDrive\Documents\my-game\art_source\scripts")
import foliage_textures as FT
out = sys.argv[sys.argv.index("--") + 1]
def save(name, rgba):
    n = rgba.shape[0]; im = bpy.data.images.new(name, n, n, alpha=True)
    if rgba.shape[2] == 3: rgba = np.concatenate([rgba, np.ones((n, n, 1))], 2)
    # show cards over grey so alpha is visible
    a = rgba[..., 3:4]; vis = rgba[..., :3] * a + .5 * (1 - a)
    px = np.concatenate([np.clip(vis, 0, 1) ** (1 / 2.2) * 0 + np.clip(vis, 0, 1), np.ones((n, n, 1))], 2)
    im.pixels.foreach_set(px.astype(np.float32).ravel()); im.filepath_raw = os.path.join(out, name + ".png"); im.file_format = "PNG"; im.save()
t = time.time(); c, h, r = FT.needle_card(512, 5); print("needles", round(time.time() - t, 1)); save("needles", c)
t = time.time(); c, h, r = FT.leaf_card(512, 6); print("leaves", round(time.time() - t, 1)); save("leaves", c)
t = time.time(); a, h, r = FT.bark(512, 7); print("bark", round(time.time() - t, 1)); save("bark", a)
