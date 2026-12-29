# Grass with real blades. The photographed kind had blades thinner than a point of the picture and could never be seen.
# blender -b --factory-startup -P grass.py -- <out folder>
import bpy, bmesh, math, random, sys, numpy as np
from mathutils import Vector
OUT = sys.argv[sys.argv.index('--') + 1].rstrip('/') + '/'; bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
# the picture: eight kinds of blade side by side, root below, tip above
W, H, N = 256, 256, 8; root = [(.10, .12, .05), (.12, .13, .06), (.09, .11, .045), (.14, .13, .07), (.17, .14, .08), (.20, .16, .09), (.23, .18, .11), (.16, .13, .08)]; tip = [(.20, .27, .10), (.25, .30, .12), (.17, .24, .10), (.32, .32, .15), (.42, .36, .20), (.50, .42, .25), (.56, .48, .31), (.36, .27, .16)]
a = np.ones((H, W, 4), np.float32); rng = np.random.default_rng(5); v = np.linspace(0, 1, H)[:, None]
for k in range(N):
    x0, x1 = k * W // N, (k + 1) * W // N; w = x1 - x0; u = np.abs(np.linspace(-1, 1, w))[None, :]; c = np.array(root[k])[None, None] * (1 - v[..., None]) ** 1.2 + np.array(tip[k])[None, None] * (1 - (1 - v[..., None]) ** 1.2)
    vein = 1 - .28 * np.exp(-(u * 7) ** 2) + .10 * u; streak = 1 + .16 * np.repeat(rng.normal(0, 1, (1, w)), H, 0) * .5; spots = 1 - .35 * (rng.random((H // 8, w // 4)) > .93).repeat(8, 0).repeat(4, 1).astype(np.float32); dry = np.clip((v - .72) / .28, 0, 1)[..., None] * (.55 if k < 4 else .2)
    c = c * (vein * streak * spots)[..., None]; c = (c * (1 - dry) + np.array((.40, .33, .19)) * dry) * .46; a[:, x0:x1, :3] = np.clip(c, 0, 1)
im = bpy.data.images.new('g', W, H, alpha=True); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set((np.dstack([np.where(a[..., :3] <= .0031308, a[..., :3] * 12.92, 1.055 * a[..., :3] ** (1 / 2.4) - .055), a[..., 3]])).astype(np.float32).ravel()); im.filepath_raw = OUT + 'grass_blades_color.png'; im.file_format = 'PNG'; im.save()
mat = bpy.data.materials.new('grass_blades')
def patch(name, seed, blades, wide, high, thick, kinds, steps, bend, heads=0):
    r = random.Random(seed); bm = bmesh.new(); uv = bm.loops.layers.uv.new('UVMap'); ns = []
    def strip(at, d, tall, w, kind, over, n=steps):
        s = Vector((-d.y, d.x, 0)); rows = []; x0 = (kind + .12) / N; x1 = (kind + .88) / N
        for i in range(n + 1):
            t = i / n; p = at + Vector((0, 0, 1)) * tall * (t - .28 * over * t * t) + d * tall * over * t * t; k = w * (1 - t ** 1.8) * (.75 + .5 * t) / 2 if i < n else 0; no = (Vector((0, 0, 1.0)) + d * .8 + Vector((at.x, at.y, 0)) * 1.2).normalized()
            if i < n: rows.append(([bm.verts.new(p - s * k), bm.verts.new(p + s * k)], t)); ns.extend([no, no])
            else: rows.append(([bm.verts.new(p)], t)); ns.append(no)
        for (lo, t0), (hi, t1) in zip(rows, rows[1:]):
            f = bm.faces.new([lo[0], lo[1], hi[1], hi[0]] if len(hi) == 2 else [lo[0], lo[1], hi[0]]); cs = [(x0, t0), (x1, t0), (x1, t1), (x0, t1)] if len(hi) == 2 else [(x0, t0), (x1, t0), ((x0 + x1) / 2, t1)]
            for l, c in zip(f.loops, cs): l[uv].uv = c
    clumps = [(r.uniform(0, math.tau), wide * math.sqrt(r.random()) * .8) for _ in range(max(3, blades // 11))]
    for b in range(blades):
        ca, cr = clumps[b % len(clumps)]; at = Vector((math.cos(ca) * cr, math.sin(ca) * cr, -.02)) + Vector((r.gauss(0, 1), r.gauss(0, 1), 0)) * wide * .13; an = r.uniform(0, math.tau); d = Vector((math.cos(an), math.sin(an), 0)); strip(at, d, high * r.uniform(.5, 1.12), thick * r.uniform(.75, 1.25), r.choice(kinds), bend * r.uniform(.3, 1.5))
    for h in range(heads):
        ca, cr = clumps[h % len(clumps)]; an = r.uniform(0, math.tau); d = Vector((math.cos(an), math.sin(an), 0)); at = Vector((math.cos(ca) * cr, math.sin(ca) * cr, -.02)); tall = high * r.uniform(1.15, 1.5); strip(at, d, tall, thick * .55, 6, .16, 2); top = at + Vector((0, 0, 1)) * tall * (.8 - .28 * .16 * .64) + d * tall * .16 * .64
        for q in range(4): e = Vector((math.cos(q * 1.7 + h), math.sin(q * 1.7 + h), 0)); strip(top + Vector((0, 0, q * .035 * high / .6)), e, high * .10, thick * .62, 5 + q % 2, .4, 2)
    me = bpy.data.meshes.new(name); bm.verts.index_update(); bm.to_mesh(me); bm.free(); me.materials.append(mat); [setattr(p, 'use_smooth', True) for p in me.polygons]; me.normals_split_custom_set_from_vertices(ns); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.export_scene.fbx(filepath=OUT + name + '.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='OFF', path_mode='STRIP', bake_anim=False); print('MADE', name, sum(len(p.vertices) - 2 for p in me.polygons), [round(x, 2) for x in o.dimensions])
patch('Sward0', 1, 66, .36, .20, .017, (0, 1, 2, 2, 3), 2, .55)
patch('Sward1', 2, 60, .32, .33, .018, (0, 1, 3, 4, 7), 3, .5)
patch('Sward2', 3, 46, .27, .52, .019, (3, 4, 5, 6, 7), 3, .42, 5)
