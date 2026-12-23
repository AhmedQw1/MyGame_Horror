Z = B['hand_l'].z; HY = B['hand_l'].y; WX = B['hand_l'].x
# ---- what nobody can see goes away
def tag(i): return 'over' if i in OVER else 'boot' if i in STRAP else 'shirt' if i in SHIRT else 'hair' if i in OBJ else 'head' if i in HEAD else 'body' if i in BODY else 'arm' if i in ARM else 'eye' if i in EYE else 'none'
me = mesh.data; BROW = 1.735
def tree(kinds):
    F = [tuple(p.vertices) for p in me.polygons if tag(p.material_index) in kinds]; return BVHTree.FromPolygons([v.co for v in me.vertices], F)
skull = tree(('head', 'hair')); face = tree(('head',)); clothes = tree(('over', 'shirt')); overalls = tree(('over',)); allskin = tree(('head', 'over', 'shirt', 'boot', 'arm', 'body'))
grp = {g.index: g.name for g in mesh.vertex_groups}; src = [(v.co.copy(), {grp[g.group]: g.weight for g in v.groups}) for v in me.vertices]
from mathutils.kdtree import KDTree
kd = KDTree(len(src)); [kd.insert(s[0], i) for i, s in enumerate(src)]; kd.balance()
bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table(); lay = bm.faces.layers.int.new('part')
PART = ['over', 'boot', 'shirt', 'hair', 'head', 'body', 'sleeve', 'glove', 'eye']; dead = []
for f in bm.faces:
    k = tag(f.material_index); m = f.calc_center_median()
    if k == 'none': dead.append(f); continue
    if k == 'body' and (m.z < 1.44 or clothes.ray_cast(m + f.normal * .002, f.normal, .05)[0]): dead.append(f); continue
    if k == 'hair' and m.z > BROW + .035: dead.append(f); continue
    if k == 'head' and m.z > BROW + .045: dead.append(f); continue
    if k == 'arm':
        if abs(m.x) < .3: dead.append(f); continue
        k = 'glove' if abs(m.x) > WX - .035 else 'sleeve'
    f[lay] = PART.index(k)
bmesh.ops.delete(bm, geom=dead, context='FACES')
# sleeves with folds, gloves a little thicker than the hand
bm.normal_update(); arms = {v for f in bm.faces if PART[f[lay]] in ('sleeve', 'glove') for v in f.verts}
for v in arms:
    a = abs(v.co.x); w = max(0, min(1, (WX - .02 - a) / .05)); s = math.sin(a * 95 + 2.2 * noise.noise(v.co * 14)) * .5 + .5; elbow = math.exp(-((a - .437) / .07) ** 2)
    v.co += v.normal * (.0035 + w * (.0065 + .0055 * s * (.45 + elbow) + .004 * noise.noise(v.co * 22)))
bm.to_mesh(me); bm.free(); img = {}
for i, s in enumerate(mesh.material_slots): img[tag(i)] = next(x for x in s.material.node_tree.nodes if x.type == 'TEX_IMAGE').image
# ---- one object for each part, thinned out by itself
obs = {}
def split(k, tris):
    o = mesh.copy(); o.data = mesh.data.copy(); bpy.context.collection.objects.link(o); b = bmesh.new(); b.from_mesh(o.data); l = b.faces.layers.int['part']; bmesh.ops.delete(b, geom=[f for f in b.faces if PART[f[l]] != k], context='FACES'); bmesh.ops.remove_doubles(b, verts=b.verts, dist=.00005); b.to_mesh(o.data); b.free()
    o.modifiers.clear(); n = sum(len(p.vertices) - 2 for p in o.data.polygons)
    if n > tris: only(o); m = o.modifiers.new('d', 'DECIMATE'); m.ratio = tris / n; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d')
    o.data.materials.clear(); obs[k] = o; o.name = k; print('  part', k, n, '->', sum(len(p.vertices) - 2 for p in o.data.polygons)); return o
for k, n in (('over', 5200), ('boot', 1500), ('shirt', 3000), ('hair', 900), ('head', 3600), ('body', 300), ('sleeve', 1700), ('glove', 3400), ('eye', 240)): split(k, n)
# ---- things to wear
gear = []
def make(name, V, F, key, bone=None, uv=None, smooth=True):
    m = bpy.data.meshes.new(name); m.from_pydata([tuple(v) for v in V], [], F); u = m.uv_layers.new(name='UVMap')
    if uv:
        for l in m.loops: u.data[l.index].uv = uv[l.vertex_index]
    o = bpy.data.objects.new(key + '|' + name, m); bpy.context.collection.objects.link(o)
    for p in m.polygons: p.use_smooth = smooth
    b = bmesh.new(); b.from_mesh(m); bmesh.ops.remove_doubles(b, verts=b.verts, dist=.0002); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(m); b.free()
    for v in m.vertices:
        w = {bone: 1.} if bone else src[kd.find(v.co)[1]][1]; t = sum(w.values()) or 1
        for n, x in w.items(): (o.vertex_groups.get(n) or o.vertex_groups.new(name=n)).add([v.index], x / t, 'REPLACE')
    gear.append(o); return o
def outward(o, front):
    """Open sheets have no inside, so their facing is set by hand."""
    m = o.data; q = sum(p.normal.y * p.area for p in m.polygons)
    if (q > 0) == front: m.flip_normals()
def basis(d): d = Vector(d).normalized(); u = Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((0, 1, 0)); s = u.cross(d).normalized(); return s, d.cross(s), d
def tubeF(rows, n): return [(j * n + i, j * n + (i + 1) % n, (j + 1) * n + (i + 1) % n, (j + 1) * n + i) for j in range(rows - 1) for i in range(n)]
def lathe(name, at, d, prof, key, bone=None, n=16):
    s, u, d = basis(d); at = Vector(at); V = []
    for h, r in prof:
        for i in range(n): a = i / n * math.tau; V.append(at + d * h + (s * math.cos(a) + u * math.sin(a)) * max(r, .0003))
    return make(name, V, tubeF(len(prof), n), key, bone)
def box(name, at, x, y, z, size, key, bone=None, round_=.004):
    b = bmesh.new(); bmesh.ops.create_cube(b, size=1); M = Matrix((Vector(x).normalized(), Vector(y).normalized(), Vector(z).normalized())).transposed()
    for v in b.verts: v.co = Vector([v.co[i] * size[i] for i in range(3)])
    bmesh.ops.bevel(b, geom=list(b.edges), offset=round_, segments=2, affect='EDGES', profile=.6)
    for v in b.verts: v.co = M @ v.co + Vector(at)
    b.verts.ensure_lookup_table(); b.verts.index_update(); o = make(name, [v.co.copy() for v in b.verts], [tuple(v.index for v in f.verts) for f in b.faces], key, bone); b.free(); return o
def sheet(name, P, nx, key, bone=None, front=True):
    ny = len(P) // nx; F = [(j * nx + i, j * nx + i + 1, (j + 1) * nx + i + 1, (j + 1) * nx + i) for j in range(ny - 1) for i in range(nx - 1)]; U = [(i / (nx - 1), 1 - j / (ny - 1)) for j in range(ny) for i in range(nx)]
    o = make(name, P, F, key, bone, U); outward(o, front); return o
def press(tr, o, d, far=.6): return tr.ray_cast(Vector(o), Vector(d), far)[0]
def patch(name, tr, x0, x1, z0, z1, front, nx, nz, lift, bulge, key, bone=None, y=.6):
    """Lies on the body like cloth. Seen from the front, or from the back."""
    P = []
    for j in range(nz):
        for i in range(nx):
            u, v = i / (nx - 1), j / (nz - 1); x = x0 + (x1 - x0) * (u if front else 1 - u); z = z1 + (z0 - z1) * v; q = -1 if front else 1; h = press(tr, (x, q * y, z), (0, -q, 0), y * 1.4) or Vector((x, 0, z)); rim = min(u, 1 - u, v, 1 - v); P.append(Vector((x, h.y + q * ((lift * .45 + .0008 if rim < .001 else lift) + bulge * math.sin(math.pi * u) * math.sin(math.pi * v)), z)))
    return sheet(name, P, nx, key, bone, front)
def around(name, tr, c, up, w, lift, key, bone=None, n=36, thick=.003):
    """A band around something: a belt, a strap."""
    s, u, d = basis(up); c = Vector(c); R = []
    for i in range(n): a = i / n * math.tau; e = s * math.cos(a) + u * math.sin(a); h = press(tr, c + e * .5, -e, .5); R.append((h - c).dot(e) if h else None)
    known = [r for r in R if r]; R = [r or sum(known) / len(known) for r in R]; R = [max(R[i], (R[i - 1] + R[(i + 1) % n]) / 2) for i in range(n)]; V = []
    prof = [(-w / 2, -.004), (-w / 2, thick), (0, thick * 1.35), (w / 2, thick), (w / 2, -.004)]
    for h, t in prof:
        for i in range(n): a = i / n * math.tau; V.append(c + d * h + (s * math.cos(a) + u * math.sin(a)) * (R[i] + lift + t))
    return make(name, V, tubeF(5, n), key, bone)
def solid(o, t): only(o); m = o.modifiers.new('s', 'SOLIDIFY'); m.thickness = t; bpy.ops.object.modifier_apply(modifier='s')
# cap: the crown follows the head, the brim keeps the eyes in the dark
hc = Vector((0, .03, BROW + .005)); N = 30; rows = 9; V = []; P = []; ring = []; nb = 15; top = .1
for i in range(N):
    a = i / N * math.tau; e = Vector((math.cos(a), math.sin(a), 0)); rr = []
    for dz in (.0, .02, .035): h = press(skull, hc + Vector((0, 0, dz)) + e * .4, -e, .4); rr.append((h - hc - Vector((0, 0, dz))).length if h else .1)
    ring.append(max(rr) + .008)
ring = [(ring[i - 1] + ring[i] * 2 + ring[(i + 1) % N]) / 4 for i in range(N)]
for j in range(rows):
    t = j / (rows - 1); r = max(.001, (1 - t ** 2.3) ** .55)
    for i in range(N): a = i / N * math.tau; fr = max(0, -math.sin(a)); V.append(hc + Vector((math.cos(a) * (ring[i] * r + (.0024 if i % 5 == 0 and j < rows - 1 else 0)), math.sin(a) * (ring[i] * r + (.0024 if i % 5 == 0 and j < rows - 1 else 0)) - .006 * fr * math.sin(math.pi * t), top * t - .006 - .008 * (1 - fr) * (1 - t))))
make('crown', V, tubeF(rows, N), 'TAG', 'head')
for j in range(6):
    t = j / 5
    for i in range(nb): a = math.radians(-90 + (i / (nb - 1) - .5) * 124); k = int(round(a / math.tau * N)) % N; q = abs(i / (nb - 1) - .5) * 2; r = ring[k] - .004 + t * .078 * (1 - q ** 3.2); P.append(hc + Vector((math.cos(a) * ring[k], math.sin(a) * r, -.006 - .016 * t - .017 * q * q)))
solid(sheet('brim', P, nb, 'TAG', 'head'), .005); lathe('button', hc + Vector((0, 0, top - .004)), (0, 0, 1), [(-.002, .009), (.004, .008), (.006, 0)], 'TAG', 'head', 10)
# breathing mask over mouth and nose
MZ = 1.632; nx, nz = 13, 11; P = []
for j in range(nz):
    for i in range(nx):
        u, v = i / (nx - 1) * 2 - 1, j / (nz - 1) * 2 - 1; x = u * .051 * (1 - .28 * max(0, -v)) * (1 - .42 * abs(v) ** 2.5); z = MZ - v * .054 * (1 - .22 * u * u); h = press(face, (x, -.5, z), (0, 1, 0)); e = max(abs(u), abs(v)); P.append(Vector((x, (h.y if h else -.05) - (.0015 + .026 * (1 - e ** 3) ** .7), z)))
sheet('mask', P, nx, 'rubber', 'head'); tip = press(face, (0, -.5, MZ), (0, 1, 0)).y - .028
lathe('valve', (0, tip + .012, MZ - .012), (0, -1, -.15), [(0, .021), (.012, .021), (.015, .019), (.017, .012), (.017, 0)], 'plastic', 'head', 16)
for q in (-1, 1):
    at = Vector((q * .037, tip + .026, MZ - .006)); d = Vector((q * .82, -.52, -.24)); lathe('filter', at, d, [(-.004, .015), (.012, .016), (.013, .032), (.017, .0345), (.034, .0345), (.037, .032), (.0372, 0)], 'filter', 'head', 20); lathe('ring', at, d, [(.0365, .025), (.0388, .025), (.0388, .021), (.0365, .021)], 'steel', 'head', 18)
around('strap up', skull, (0, .035, 1.685), (0, .55, 1), .013, .001, 'strap', 'head', 30); around('strap low', face, (0, .045, 1.62), (0, .12, 1), .013, .001, 'strap', 'head', 30)
# belt with a tailor's tools
BZ = 1.045; around('belt', overalls, (0, .015, BZ), (0, 0, 1), .046, .003, 'leather', None, 40, .004); f = press(overalls, (0, -.6, BZ), (0, 1, 0)).y
X, Y, UP = (1, 0, 0), (0, 1, 0), Vector((0, 0, 1)); box('buckle', (0, f - .01, BZ), X, Y, UP, (.06, .008, .054), 'brass', 'pelvis', .003); box('buckle2', (0, f - .0145, BZ), X, Y, UP, (.036, .004, .03), 'leather', 'pelvis', .001)
def hip(a, z, off=0):
    a = math.radians(a); e = Vector((math.sin(a), -math.cos(a), 0)); c = Vector((0, .015, z)); h = press(overalls, c + e * .6, -e) or c + e * .17; return h + e * off, e, UP.cross(e)
p, e, s = hip(62, BZ - .055, .026); box('pouch', p, s, e, UP, (.105, .042, .13), 'leather', 'pelvis', .01); p2, _, _ = hip(62, BZ - .012, .049); box('flap', p2, s, e, UP, (.111, .01, .055), 'leather', 'pelvis', .004); lathe('stud', p2 + e * .004 - UP * .015, e, [(0, .007), (.004, .006), (.005, 0)], 'brass', 'pelvis', 10)
p, e, s = hip(-58, BZ - .03, .03); lathe('tape', p - e * .019, e, [(0, .034), (.003, .038), (.034, .038), (.037, .034), (.038, 0)], 'yellow', 'pelvis', 20); box('clip', p + UP * .045 - e * .012, s, e, UP, (.026, .012, .05), 'steel', 'pelvis', .002)
p, e, s = hip(-95, BZ - .07, .02); box('sheath', p, s, e, UP, (.05, .02, .13), 'leather', 'pelvis', .005)
for q in (-1, 1):
    c = p + UP * .098 + s * q * .021; V = []
    for i in range(14):
        t = i / 14 * math.tau; r = s * math.cos(t) * .017 + UP * math.sin(t) * .024; o = r.normalized()
        for k in range(5): t2 = k / 5 * math.tau; V.append(c + r + (o * math.cos(t2) + e * math.sin(t2)) * .0045)
    make('scissor', V, [(i * 5 + k, i * 5 + (k + 1) % 5, ((i + 1) % 14) * 5 + (k + 1) % 5, ((i + 1) % 14) * 5 + k) for i in range(14) for k in range(5)], 'redplastic', 'pelvis')
p, e, s = hip(150, BZ - .02, .014); P = [p + s * (u - .5) * .12 - UP * v * .2 + e * (.012 + .03 * v + .008 * math.sin(u * 13 + v * 3) + .02 * v) for v in [k / 7 for k in range(8)] for u in [k / 8 for k in range(9)]]; solid(sheet('rag', P, 9, 'rag', None, False), .004)
# chest: badge, radio; back and cap: the company patch
patch('capband', tree(('head', 'hair')) if 0 else BVHTree.FromObject(gear[0], bpy.context.evaluated_depsgraph_get()), -.036, .036, BROW + .012, BROW + .046, True, 7, 5, .002, .0005, 'patch', 'head')
patch('badge', clothes, .055, .108, 1.235, 1.312, True, 4, 5, .006, .001, 'badge', 'spine_03'); b0 = press(clothes, (.082, -.6, 1.318), Y); box('badge clip', b0 + Vector((0, -.006, .002)), X, Y, UP, (.02, .008, .018), 'steel', 'spine_03', .002)
r0 = press(clothes, (-.088, -.6, 1.365), Y); tilt = ((1, 0, 0), (0, 1, .12), (0, -.12, 1)); box('radio', r0 + Vector((0, -.017, 0)), *tilt, (.052, .032, .098), 'plastic', 'spine_03', .006); lathe('antenna', r0 + Vector((-.016, -.018, .045)), (0, .05, 1), [(0, .006), (.01, .006), (.014, .0045), (.085, .0035), (.088, 0)], 'rubber', 'spine_03', 8); lathe('knob', r0 + Vector((.012, -.02, .048)), UP, [(0, .007), (.012, .0065), (.013, 0)], 'steel', 'spine_03', 10)
for k in range(4): box('grille', r0 + Vector((0, -.0335, .02 - k * .009)), *tilt, (.034, .003, .003), 'steel', 'spine_03', .0008)
patch('back', allskin, -.105, .105, 1.17, 1.275, False, 11, 7, .005, .0, 'patch')
# knees, cuffs of the gloves, the band on the arm
for q in (-1, 1):
    lr = 'l' if q > 0 else 'r'; x = B['calf_l'].x * q; patch('knee', overalls, x - .062, x + .062, .5, .665, True, 9, 11, .008, .012, 'pad'); patch('knee cap', overalls, x - .04, x + .04, .53, .635, True, 7, 9, .0195, .009, 'plastic')
    lathe('cuff', (q * (WX - .062), HY, Z), (q, 0, 0), [(0, .03), (0, .0475), (.004, .049), (.03, .0445), (.05, .039), (.062, .034)], 'glove', 'lowerarm_' + lr, 20); lathe('cuff strap', (q * (WX - .024), HY, Z), (q, 0, 0), [(0, .038), (0, .0415), (.014, .0395), (.014, .036)], 'strap', 'lowerarm_' + lr, 20)
    c = Vector((q * .285, HY, Z - .003)); s, u, d = basis((1, 0, 0)); V = []; n = 26
    for h, t in ((-.036, .001), (-.033, .011), (0, .0165), (.034, .0175), (.037, .002)):
        for i in range(n): a = i / n * math.tau; ee = s * math.cos(a) + u * math.sin(a); hh = press(clothes, c + d * h + ee * .4, -ee, .4); V.append((hh or c + d * h + ee * .07) + ee * t)
    make('armband', V, tubeF(5, n), 'TAG')
