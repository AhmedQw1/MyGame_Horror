# Eight heads on one sheet: 4 across, 2 down. blender -b -P atlas.py -- <in> <out>
import bpy, sys, numpy as np, os
src, out = sys.argv[sys.argv.index('--') + 1:]; T = 1024; W, H = T * 4, T * 2; sheet = {k: np.zeros((H, W, 3 if k in 'cn' else 1), np.uint8) for k in 'cnas'}; sheet['n'][:] = (128, 128, 255)
for i in range(8):
    z = np.load(f'{src}/Mascot_{i}.npz'); r, c = i // 4 * T, i % 4 * T
    for k in 'cnas': sheet[k][r:r + T, c:c + T] = z[k]
def save(a, path, fmt):
    h, w = a.shape[:2]; im = bpy.data.images.new('s', w, h, alpha=a.shape[2] == 4); im.colorspace_settings.name = 'Non-Color'; q = np.ones((h, w, 4), np.float32); q[..., :a.shape[2]] = a / 255.; im.pixels.foreach_set(q.ravel()); im.filepath_raw = path; im.file_format = fmt; im.save()
bpy.context.scene.render.image_settings.quality = 92
save(sheet['c'], f'{out}/Mascots_color.jpg', 'JPEG'); save(sheet['n'], f'{out}/Mascots_normal.jpg', 'JPEG'); half = lambda a: a.reshape(H // 2, 2, W // 2, 2, 1).mean((1, 3)); a, s = half(sheet['a']), half(sheet['s']); save(np.concatenate([np.zeros_like(a), a, np.zeros_like(a), s], -1), f'{out}/Mascots_mask.png', 'PNG')
bpy.ops.wm.read_factory_settings(use_empty=True); m = bpy.data.materials.new('Mascots')
for i in range(8):
    names = [f'Mascot_{i}' + e for e in ('', '_mid', '_far')]
    with bpy.data.libraries.load(f'{src}/Mascot_{i}.blend') as (a, b): b.objects = names
    for o in b.objects:
        bpy.context.collection.objects.link(o); o.data.materials.clear(); o.data.materials.append(m); uv = o.data.uv_layers.active.data; q = np.empty(len(uv) * 2, np.float32); uv.foreach_get('uv', q); q = q.reshape(-1, 2); q = (q + (i % 4, i // 4)) / (4, 2); uv.foreach_set('uv', q.ravel()); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        # The name of this computer has no place in a file that goes online.
        bpy.ops.export_scene.fbx(filepath=f'{out}/{o.name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
print('MADE atlas')
