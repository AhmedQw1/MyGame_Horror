# After van.py: folds the sun visors up, rounds the cushions and the steering wheel, saves van/out3/Van.fbx. Front is -Y.
import bpy, bmesh, math, os
from mathutils import Vector, Matrix
R = "work/"; bpy.ops.wm.open_mainfile(filepath=R + 'van/van.blend'); sc = bpy.context.scene; o = bpy.data.objects['Body']; names = [m.name for m in o.data.materials]
def tris(o): return sum(len(p.vertices) - 2 for p in o.data.polygons)
def only(*q):
    bpy.ops.object.select_all(action='DESELECT')
    for x in q: x.select_set(True)
    bpy.context.view_layer.objects.active = q[0]
bm = bmesh.new(); bm.from_mesh(o.data); key = lambda v: (round(v.co.x, 4), round(v.co.y, 4), round(v.co.z, 4)); same = {}
for v in bm.verts: same.setdefault(key(v), []).append(v)
seen = set(); soft = {1: set(), 2: set()}; n = 0
for v0 in bm.verts:
    if v0 in seen: continue
    st = [v0]; c = []; seen.add(v0)
    while st:
        q = st.pop(); c.append(q)
        for w in same[key(q)] + [e.other_vert(q) for e in q.link_edges]:
            if w not in seen: seen.add(w); st.append(w)
    a = [min(q.co[i] for q in c) for i in range(3)]; b = [max(q.co[i] for q in c) for i in range(3)]; s = [b[i] - a[i] for i in range(3)]
    if not c[0].link_faces or names[c[0].link_faces[0].material_index] != 'VanIn': continue
    if b[1] < -1.2 and a[2] > 1.7 and .4 < s[0] < .5 and s[2] > .1:
        hinge = Vector((0, max(q.co.y for q in c if q.co.z > b[2] - .03), b[2] - .01)); m = Matrix.Translation(hinge) @ Matrix.Rotation(math.radians(143), 4, 'X') @ Matrix.Translation(-hinge); n += 1
        for q in c: q.co = m @ q.co
    elif len(c) in (64, 76, 88) and a[2] > .8 and b[2] < 1.52 and max(s[0], s[1]) > .4 and min(s) > .1: soft[2 if a[1] < -1 else 1].update(q.index for q in c)
print('VISORS', n, 'CUSHION verts', len(soft[1]), len(soft[2])); bm.to_mesh(o.data)
def smooth(obj, level):
    b2 = bmesh.new(); b2.from_mesh(obj.data); bmesh.ops.remove_doubles(b2, verts=b2.verts, dist=1e-4); b2.to_mesh(obj.data); b2.free(); m = obj.modifiers.new('s', 'SUBSURF'); m.levels = m.render_levels = level; m.uv_smooth = 'PRESERVE_BOUNDARIES'; m.boundary_smooth = 'PRESERVE_CORNERS'; only(obj); bpy.ops.object.modifier_apply(modifier='s')
    for p in obj.data.polygons: p.use_smooth = True
new = []
for level, idx in soft.items():
    b2 = bm.copy(); b2.verts.ensure_lookup_table(); bmesh.ops.delete(b2, geom=[v for v in b2.verts if v.index not in idx], context='VERTS'); me = bpy.data.meshes.new('soft'); b2.to_mesh(me); b2.free()
    for m in o.data.materials: me.materials.append(m)
    q = bpy.data.objects.new('soft', me); sc.collection.objects.link(q); smooth(q, level); print('SOFT', level, tris(q)); new.append(q)
gone = soft[1] | soft[2]; bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.index in gone], context='VERTS'); bm.to_mesh(o.data); bm.free(); only(o, *new); bpy.ops.object.join(); o.name = 'Body'
# The model came with normals that lean over every panel edge, so flat doors looked striped in the moonlight.
b2 = bmesh.new(); b2.from_mesh(o.data); n0 = len(b2.verts); bmesh.ops.remove_doubles(b2, verts=b2.verts, dist=1e-4); print('MERGED', n0, len(b2.verts)); b2.to_mesh(o.data); b2.free(); only(o)
if o.data.has_custom_normals: bpy.ops.mesh.customdata_custom_splitnormals_clear()
bpy.ops.object.shade_smooth_by_angle(angle=math.radians(38)); w = o.modifiers.new('WEIGHTED', 'WEIGHTED_NORMAL'); w.mode = 'FACE_AREA_WITH_ANGLE'; w.weight = 80; w.keep_sharp = True; only(o); bpy.ops.object.modifier_apply(modifier='WEIGHTED')
s = bpy.data.objects['Wheel steer']; before = max(v.co.length for v in s.data.vertices); smooth(s, 1); print('STEER', before, max(v.co.length for v in s.data.vertices), tris(s)); print('BODY', tris(o), [m.name for m in o.data.materials])
os.makedirs(R + 'van/out3', exist_ok=True); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=R + 'van/out3/Van.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', use_tspace=False, path_mode='STRIP', bake_anim=False); print('OUT', os.path.getsize(R + 'van/out3/Van.fbx'))
