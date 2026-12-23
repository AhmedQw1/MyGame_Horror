import bpy, os, bmesh, json
import numpy as np
from mathutils import Vector, Matrix
A = os.path.dirname(os.path.abspath(__file__))
def islands(name):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{A}/out/Props/{name}.fbx'); o = next(x for x in bpy.data.objects if x.type == 'MESH'); bpy.context.view_layer.objects.active = o; o.select_set(True); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bm = bmesh.new(); bm.from_mesh(o.data); bm.verts.ensure_lookup_table(); seen = set(); out = []
    for v in bm.verts:
        if v.index in seen: continue
        st = [v]; seen.add(v.index); c = []
        while st:
            w = st.pop(); c.append(w.index)
            for e in w.link_edges:
                k = e.other_vert(w)
                if k.index not in seen: seen.add(k.index); st.append(k)
        out.append(c)
    P = np.array([v.co[:] for v in bm.verts]); return o, bm, out, P
def save(o, name):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.ops.export_scene.fbx(filepath=f'{A}/out/Props/{name}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False)
for name in ('sewing', 'CoffeeCart_01', 'dressform', 'boiler', 'safe'):
    o, bm, I, P = islands(name); big = sorted(I, key=lambda c: -len(c)); print(name, len(I), 'islands', [(len(c), np.round(P[c].min(0), 2).tolist(), np.round(P[c].max(0), 2).tolist()) for c in big[:4]]); low = [c for c in I if P[c][:, 2].max() < P[:, 2].min() + (P[:, 2].max() - P[:, 2].min()) * .28]; print('   low ones', len(low), [(len(c), np.round(P[c].min(0), 2).tolist(), np.round(P[c].max(0), 2).tolist()) for c in low[:6]])
    h = np.histogram(P[:, 2], 12); print('   heights', h[0].tolist(), np.round(h[1], 2).tolist())
o, bm, I, P = islands('sewing'); bm.verts.ensure_lookup_table(); bmesh.ops.delete(bm, geom=[bm.verts[i] for c in I if P[c][:, 2].max() < -.5 for i in c], context='VERTS'); bm.to_mesh(o.data); o.data.update(); save(o, 'sewing'); print('SEWING', [round(x, 2) for x in o.dimensions])
