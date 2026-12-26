# The big things one by one, each with its own pictures. blender -b --factory-startup -P bigout.py -- <in> <out> <names...>
import bpy, bmesh, sys, os, math, numpy as np
src, out, *names = sys.argv[sys.argv.index('--') + 1:]
def save(a, path, fmt):
    h, w = a.shape[:2]; im = bpy.data.images.new('s', w, h, alpha=a.shape[2] == 4); im.colorspace_settings.name = 'Non-Color'; q = np.ones((h, w, 4), np.float32); q[..., :a.shape[2]] = a / 255.; im.pixels.foreach_set(q.ravel()); im.filepath_raw = path; im.file_format = fmt; im.save()
for n in names:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.image_settings.quality = 92; z = np.load(f'{src}/{n}.npz'); H, W = z['c'].shape[:2]; half = lambda a: a.reshape(H // 2, 2, W // 2, 2, 1).mean((1, 3)); a, s = half(z['a']), half(z['s'])
    save(z['c'], f'{out}/{n}_color.jpg', 'JPEG'); save(z['n'], f'{out}/{n}_normal.jpg', 'JPEG'); save(np.concatenate([np.zeros_like(a), a, np.zeros_like(a), s], -1), f'{out}/{n}_mask.png', 'PNG')
    m = bpy.data.materials.new(n)
    with bpy.data.libraries.load(f'{src}/{n}.blend') as (la, lb): lb.objects = [q for q in la.objects if q.startswith(n)]
    for o in lb.objects:
        bpy.context.collection.objects.link(o); o.data.materials.clear(); o.data.materials.append(m)
        if n == 'Merry' and o.name == 'Merry':
            # The way down his throat: the bottom of the mouth is open. (Blender counts z up and looks along -y.)
            bm = bmesh.new(); bm.from_mesh(o.data); gone = []
            for f in bm.faces:
                c = f.calc_center_median(); x, y, zf = c.x, c.z, -c.y; e = math.sqrt((x / .2) ** 2 + ((y + .15) / .15) ** 2)
                if e < 1.02 and zf > .1:
                    front = .235 + .155 * math.sqrt(max(0, 1 - (x / .29) ** 2 - ((y + .12) / .235) ** 2))
                    if zf < front - .085 and -f.normal.y > .35: gone.append(f)
            print('open', len(gone), 'of', len(bm.faces)); bmesh.ops.delete(bm, geom=gone, context='FACES')
            # Behind the lips the throat of the hall takes over (Shell.Show.cs). A clean cut at the narrowest place, and nothing of the old bottom behind it.
            cut = .35; bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, -cut, 0), plane_no=(0, 1, 0), dist=1e-6); gone = []
            for f in bm.faces:
                c = f.calc_center_median(); e = math.hypot(c.x / .197, (c.z + .15) / .147)
                if .08 < -c.y < cut and e < 1.06: gone.append(f)
            print('behind the lips', len(gone)); bmesh.ops.delete(bm, geom=gone, context='FACES'); bm.to_mesh(o.data); bm.free()
        me = o.data; me.calc_loop_triangles(); uv = np.empty(len(me.loops) * 2, np.float32); me.uv_layers.active.data.foreach_get('uv', uv); uv = uv.reshape(-1, 2); t = np.empty(len(me.loop_triangles) * 3, np.int32); me.loop_triangles.foreach_get('loops', t); t = t.reshape(-1, 3); ar = np.empty(len(me.loop_triangles), np.float32); me.loop_triangles.foreach_get('area', ar); p = uv[t]; au = np.abs((p[:, 1, 0] - p[:, 0, 0]) * (p[:, 2, 1] - p[:, 0, 1]) - (p[:, 1, 1] - p[:, 0, 1]) * (p[:, 2, 0] - p[:, 0, 0])) / 2
        co = np.empty(len(me.vertices) * 3, np.float32); me.vertices.foreach_get('co', co); co = co.reshape(-1, 3); print('OUT', o.name, 'tris', len(ar), 'units per sheet %.3f' % math.sqrt(ar.sum() / au.sum()), 'x %.3f %.3f up %.3f %.3f front %.3f %.3f' % (co[:, 0].min(), co[:, 0].max(), co[:, 2].min(), co[:, 2].max(), -co[:, 1].max(), -co[:, 1].min()))
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        bpy.ops.export_scene.fbx(filepath=f'{out}/{o.name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
print('MADE', *names)
