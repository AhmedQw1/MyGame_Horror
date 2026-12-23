# ---- surfaces: every part gets its photographed colour or a plain one, then dirt, dye stains and worn edges, and all of it goes into one picture
sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.device = 'CPU'; sc.render.bake.margin = 8
sheetimg = bpy.data.images.load(T + '/p.png')
#        base colour, photo weight, roughness, metal, weave, dirt, stains
LOOK = {'over': ((.052, .064, .082), 1, .86, 0, .9, 1, 1), 'boot': ((.032, .026, .022), 1, .62, 0, .2, 1.1, .5), 'shirt': ((.05, .054, .05), .8, .9, 0, .8, .7, .5), 'sleeve': ((.03, .032, .032), 0, .9, 0, .8, .7, .3), 'hair': (None, 1, .7, 0, 0, 0, 0), 'head': (None, 1, .52, 0, 0, .75, 0), 'body': (None, 1, .55, 0, 0, .5, 0), 'eye': (None, 1, .15, 0, 0, 0, 0),
        'glove': ((.022, .02, .019), 0, .5, 0, .15, .7, .8), 'rubber': ((.02, .021, .022), 0, .55, 0, 0, .5, 0), 'plastic': ((.028, .03, .03), 0, .45, 0, 0, .6, 0), 'filter': ((.3, .27, .2), 0, .6, 0, 0, .8, .3), 'strap': ((.05, .046, .04), 0, .85, 0, .8, .5, 0), 'leather': ((.11, .052, .026), 0, .58, 0, .1, .9, .4), 'brass': ((.35, .22, .08), 0, .42, 1, 0, .8, 0), 'steel': ((.28, .28, .27), 0, .45, 1, 0, .8, 0),
        'yellow': ((.42, .24, .03), 0, .5, 0, 0, .8, 0), 'redplastic': ((.3, .03, .02), 0, .45, 0, 0, .5, 0), 'rag': ((.3, .26, .19), 0, .95, 0, 1, 1, 1.6), 'pad': ((.035, .036, .035), 0, .85, 0, .9, 1.2, .5), 'patch': ('patch', 1, .85, 0, .5, .8, .2), 'badge': ('badge', 1, .35, 0, 0, .4, 0)}
def mean(im):
    a = np.empty(im.size[0] * im.size[1] * 4, np.float32); im.pixels.foreach_get(a); a = a.reshape(-1, 4); a = a[a[:, 3] > .5][::37, :3]; a = np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4); return float((a @ np.array([.2126, .7152, .0722])).mean())
targets = {}
def surface(key):
    col, photo, rough, metal, weave, dirt, stain = LOOK[key]; m = bpy.data.materials.new('b ' + key); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new
    def math_(op, a, b=None, clamp=False):
        n = N('ShaderNodeMath'); n.operation = op; n.use_clamp = clamp
        for i, x in enumerate((a, b)):
            if x is None: continue
            if isinstance(x, (int, float)): n.inputs[i].default_value = x
            else: L(x, n.inputs[i])
        return n.outputs[0]
    def mix(f, a, b, mode='MIX'):
        n = N('ShaderNodeMix'); n.data_type = 'RGBA'; n.blend_type = mode; n.clamp_result = False
        for i, x in ((0, f), (6, a), (7, b)):
            if isinstance(x, bpy.types.NodeSocket): L(x, n.inputs[i])
            else: n.inputs[i].default_value = x if i == 0 else (*x[:3], 1)
        return n.outputs[2]
    def ramp(x, a, b): n = N('ShaderNodeMapRange'); n.interpolation_type = 'SMOOTHSTEP'; L(x, n.inputs[0]); n.inputs[1].default_value = a; n.inputs[2].default_value = b; return n.outputs[0]
    geo = N('ShaderNodeNewGeometry'); xyz = N('ShaderNodeSeparateXYZ'); L(geo.outputs['Position'], xyz.inputs[0])
    def ns(scale, detail=5, seed=0.): n = N('ShaderNodeTexNoise'); n.noise_dimensions = '4D'; n.inputs['W'].default_value = seed; n.inputs['Scale'].default_value = scale; n.inputs['Detail'].default_value = detail; L(geo.outputs['Position'], n.inputs['Vector']); return n.outputs[0]
    uv = N('ShaderNodeUVMap'); uv.uv_map = 'UVMap'; height = math_('MULTIPLY', ns(320, 3), .25)
    if photo:
        t = N('ShaderNodeTexImage')
        if col in ('patch', 'badge'):
            mp = N('ShaderNodeMapping'); L(uv.outputs[0], mp.inputs[0]); t.image = sheetimg
            if col == 'patch': mp.inputs['Location'].default_value = (0, 1 - 256 / 360, 0); mp.inputs['Scale'].default_value = (512 / 768, 256 / 360, 1)
            else: mp.inputs['Location'].default_value = (512 / 768, 0, 0); mp.inputs['Scale'].default_value = (256 / 768, 1, 1)
            L(mp.outputs[0], t.inputs[0]); c = t.outputs[0]
        else:
            t.image = img[key]; L(uv.outputs[0], t.inputs[0]); c = t.outputs[0]; bw = N('ShaderNodeRGBToBW'); L(c, bw.inputs[0]); height = math_('ADD', height, math_('MULTIPLY', bw.outputs[0], 2.2 if key in ('over', 'shirt', 'boot') else .8))
            if col is not None:
                g = math_('MAXIMUM', math_('POWER', math_('DIVIDE', bw.outputs[0], max(.01, mean(img[key]))), 1.5), .4); cc = N('ShaderNodeCombineColor')
                for i in range(3): L(math_('MULTIPLY', g, col[i]), cc.inputs[i])
                c = cc.outputs[0]
    else: c = mix(ramp(ns(30, 6), .3, .7), [x * .75 for x in col], [x * 1.25 for x in col])
    edge = hole = None
    if key not in ('hair', 'eye'): edge = ramp(geo.outputs['Pointiness'], .515, .56); hole = ramp(math_('SUBTRACT', 1, geo.outputs['Pointiness']), .505, .56)
    if edge is not None and isinstance(col, tuple): c = mix(math_('MULTIPLY', edge, math_('MULTIPLY', ramp(ns(60), .35, .6), .55)), c, [min(1, x * 2.6 + .03) for x in col])
    if weave:
        for ax in ('X', 'Z'):
            w = N('ShaderNodeTexWave'); w.bands_direction = ax; w.inputs['Scale'].default_value = 105; w.inputs['Distortion'].default_value = 1.2; w.inputs['Detail Scale'].default_value = 3; L(geo.outputs['Position'], w.inputs['Vector']); height = math_('ADD', height, math_('MULTIPLY', w.outputs[1], .22 * weave))
        c = mix(.35 * weave, c, mix(ns(420, 2), (.35, .35, .35), (1.65, 1.65, 1.65)), 'MULTIPLY')
    r = rough
    if dirt:
        low = math_('MULTIPLY', ramp(math_('SUBTRACT', .55, xyz.outputs[2]), 0, .5), .75) if key in ('over', 'boot', 'pad', 'plastic') else 0
        d = math_('ADD', math_('MULTIPLY', ramp(ns(9, 8, 1.3), .47, .72), .75), low); d = math_('MULTIPLY', math_('MULTIPLY', d, ramp(ns(45, 6, 3.1), .25, .65)), dirt * .62, True); c = mix(d, c, (.052, .036, .022)); r = math_('ADD', math_('MULTIPLY', d, .25), rough, True)
        c = mix(math_('MULTIPLY', ramp(ns(5.5, 7, 7.7), .55, .66), dirt * .5), c, (.008, .007, .006))
        if hole is not None: c = mix(math_('MULTIPLY', hole, .55), c, (.01, .008, .006))
    if stain:
        for k, (sc_, lo_, hue) in enumerate(((13, .665, (.16, .006, .008)), (15, .68, (.01, .035, .14)), (17, .69, (.2, .11, .008)))): c = mix(math_('MULTIPLY', ramp(ns(sc_, 4, 20 + k * 9.1), lo_, lo_ + .035), min(.85, .62 * stain)), c, hue)
    bump = N('ShaderNodeBump'); bump.inputs['Strength'].default_value = .55; bump.inputs['Distance'].default_value = .0016; L(height, bump.inputs['Height'])
    em = N('ShaderNodeEmission'); L(c, em.inputs[0]); em2 = N('ShaderNodeEmission'); cr = N('ShaderNodeCombineColor')
    if isinstance(r, (int, float)): cr.inputs[0].default_value = r
    else: L(r, cr.inputs[0])
    cr.inputs[1].default_value = metal; L(cr.outputs[0], em2.inputs[0]); bs = N('ShaderNodeBsdfPrincipled'); L(bump.outputs[0], bs.inputs['Normal']); out = N('ShaderNodeOutputMaterial'); L(em.outputs[0], out.inputs[0]); im = N('ShaderNodeTexImage'); nt.nodes.active = im; targets[key] = (nt, em, em2, bs, out, im); return m
work = []; tags = []
for k, o in list(obs.items()) + [(g.name.split('|')[0], g) for g in gear]:
    if k == 'TAG': tags.append(o); continue
    o.data.materials.clear(); o.data.materials.append(bpy.data.materials.get('b ' + k) or surface(k)); work.append(o)
only(*work); bpy.ops.object.join(); body = bpy.context.view_layer.objects.active; print('BODY tris', sum(len(p.vertices) - 2 for p in body.data.polygons), 'tags', sum(len(p.vertices) - 2 for o in tags for p in o.data.polygons))
for p in body.data.polygons: p.use_smooth = True
for u in [u.name for u in body.data.uv_layers if u.name != 'UVMap']: body.data.uv_layers.remove(body.data.uv_layers[u])
body.data.uv_layers.new(name='Atlas'); body.data.uv_layers.active = body.data.uv_layers['Atlas']; body.data.uv_layers['Atlas'].active_render = True; only(body)
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(62), island_margin=.002, area_weight=.2); bpy.ops.object.mode_set(mode='OBJECT')
hot = {i for i, s in enumerate(body.material_slots) if s.material.name in ('b head', 'b eye', 'b rubber', 'b patch', 'b badge', 'b filter')}; at = body.data.uv_layers['Atlas']
for p in body.data.polygons:
    if p.material_index in hot:
        for l in p.loop_indices: at.data[l].uv = at.data[l].uv * 1.7
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(margin=.0025, rotate=True); bpy.ops.object.mode_set(mode='OBJECT')
mesh.hide_render = True
def bake(kind, size, how):
    im = bpy.data.images.new('bake ' + kind, size, size, float_buffer=False); im.colorspace_settings.name = 'sRGB' if kind == 'color' else 'Non-Color'
    for nt, em, em2, bs, out, t in targets.values(): t.image = im; nt.links.new({'color': em, 'rough': em2}.get(kind, bs).outputs[0], out.inputs[0])
    only(body); bpy.ops.object.bake(type=how, margin=8); a = np.empty(size * size * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(size, size, 4)
col = bake('color', 2048, 'EMIT'); nrm = bake('normal', 2048, 'NORMAL'); rgh = bake('rough', 1024, 'EMIT'); ao = bake('ao', 1024, 'AO'); big = np.repeat(np.repeat(ao, 2, 0), 2, 1)[..., :1]; col[..., :3] *= .55 + .45 * np.clip(big, 0, 1); col[..., 3] = 1; nrm[..., 3] = 1
save(col, OUT + '/Person_color.jpg'); save(nrm, OUT + '/Person_normal.jpg'); q = np.zeros_like(rgh); q[..., 0] = rgh[..., 1]; q[..., 1] = np.clip(ao[..., 0], 0, 1); q[..., 3] = 1 - rgh[..., 0]; save(q, OUT + '/Person_mask.png', False)
body.data.uv_layers.remove(body.data.uv_layers['UVMap']); body.data.uv_layers['Atlas'].name = 'UVMap'; pm = bpy.data.materials.new('Person'); body.data.materials.clear(); body.data.materials.append(pm)
for p in body.data.polygons: p.material_index = 0
tm = bpy.data.materials.new('PersonTag')
for o in tags:
    o.data.materials.clear(); o.data.materials.append(tm); u = o.data.uv_layers['UVMap']
    for p in o.data.polygons:
        n = p.normal; p.use_smooth = True
        for l in p.loop_indices: v = o.data.vertices[o.data.loops[l].vertex_index].co; u.data[l].uv = (v.y, v.z) if abs(n.x) > max(abs(n.y), abs(n.z)) else (v.x, v.z) if abs(n.y) > abs(n.z) else (v.x, v.y)
only(body, *tags); bpy.ops.object.join(); bpy.data.objects.remove(mesh); mesh = body; m = mesh.modifiers.new('Armature', 'ARMATURE'); m.object = arm; mesh.parent = arm
if 'part' in mesh.data.attributes: mesh.data.attributes.remove(mesh.data.attributes['part'])
for v in mesh.data.vertices:
    g = sorted(((x.group, x.weight) for x in v.groups), key=lambda q: -q[1])
    for i, _ in g[4:]: mesh.vertex_groups[i].remove([v.index])
# look at it with the finished pictures
def show(m, c=None):
    m.use_nodes = True; nt = m.node_tree; p = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED'); p.inputs['Roughness'].default_value = .75
    if c: p.inputs['Base Color'].default_value = (*c, 1); return
    for f, s, cs in (('_color.jpg', 'Base Color', 'sRGB'), ('_normal.jpg', 'Normal', 'Non-Color')):
        t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(OUT + '/Person' + f, check_existing=False); t.image.colorspace_settings.name = cs
        if s == 'Normal': n = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(t.outputs[0], n.inputs[1]); nt.links.new(n.outputs[0], p.inputs[s])
        else: nt.links.new(t.outputs[0], p.inputs[s])
show(pm); show(tm, (.3, .15, .03)); export('Person', arm, mesh); picture(mesh, A + '/out/preview_Person2.png')
cam = sc.camera; Q = []
for i, (d, tz, r) in enumerate((((.45, -1, .05), 1.6, .62), ((-.9, -.75, .1), 1.45, 1.0), ((.6, 1, .15), 1.35, 1.15), ((-.7, -.9, 0), .85, 1.15))):
    d = Vector(d).normalized(); cam.location = Vector((0, 0, tz)) + d * r * 1.7; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); sc.render.filepath = A + f'/out/close{i}.png'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(sc.render.filepath); Q.append(px(im, 4096))
save(np.concatenate([np.concatenate(Q[2:], 1), np.concatenate(Q[:2], 1)], 0), A + '/out/preview_Person3.png', False)
