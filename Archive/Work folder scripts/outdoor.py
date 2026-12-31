# ---------------------------------------------------------------- lot, street and neighbors
def leaf_cluster(o, m, c, r, sub=2):
    """A lumpy ball of leaves: a subdivided icosphere pushed in and out by noise."""
    o = O(o); mx = Matrix.Translation(c) @ Matrix.Diagonal((r, r, r * .8, 1))
    v = bmesh.ops.create_icosphere(o.bm, subdivisions=sub, radius=1, matrix=mx)["verts"]
    ph = rng.uniform(0, 9)
    for x in v:
        d = x.co - Vector(c)
        k = 1 + .18 * math.sin(d.x * 5 + ph) * math.sin(d.y * 5.3 + ph) * math.sin(d.z * 4.7) + rng.uniform(-.1, .1)
        x.co = Vector(c) + d * k
    o.tag(v, m)

def limb(o, m, a, b, r0, r1, n=7):
    """Tapered cylinder from point a to point b."""
    a, b = Vector(a), Vector(b); d = b - a; L = d.length
    q = Vector((0, 0, 1)).rotation_difference(d.normalized()).to_matrix()
    cyl(o, m, a, r0, L, n=n, r2=r1, rot=q)

def tree(o, x, y, s=1.0, col=None):
    """Broadleaf tree: tapered trunk, a few main limbs, and leaf clusters at their ends."""
    base = Vector((x, y, 0)); top = base + Vector((rng.uniform(-.2, .2), rng.uniform(-.2, .2), 2.6 * s))
    limb(o, "bark", base - Vector((0, 0, .2)), top, .22 * s, .13 * s, n=9)
    for k in range(4):                                       # root flare
        a = k * math.pi / 2 + rng.uniform(-.3, .3)
        limb(o, "bark", base + Vector((0, 0, .45 * s)), base + Vector((math.cos(a) * .45 * s, math.sin(a) * .45 * s, -.05)), .09 * s, .03 * s, n=5)
    if col: cyl(col, "bark", (x, y, 0), .22 * s, 2.4 * s, n=6)
    ends = []
    for k in range(rng.randint(4, 5)):
        a = k * 2 * math.pi / 5 + rng.uniform(-.4, .4); out = rng.uniform(1.3, 1.9) * s
        start = base + Vector((0, 0, rng.uniform(1.9, 2.5) * s))
        end = start + Vector((math.cos(a) * out, math.sin(a) * out, rng.uniform(1.3, 2.1) * s))
        limb(o, "bark", start, end, .1 * s, .04 * s, n=6); ends.append(end)
        mid = start.lerp(end, .55); twig = mid + Vector((math.cos(a + 1) * .7 * s, math.sin(a + 1) * .7 * s, .7 * s))
        limb(o, "bark", mid, twig, .045 * s, .02 * s, n=5); ends.append(twig)
    ends.append(top + Vector((0, 0, 1.6 * s)))
    for e in ends:
        leaf_cluster(o, "leaves", e + Vector((0, 0, .25 * s)), rng.uniform(.85, 1.2) * s)
    for _ in range(4):                                        # fill the crown so it reads as one canopy
        leaf_cluster(o, "leaves", top + Vector((rng.uniform(-1.2, 1.2) * s, rng.uniform(-1.2, 1.2) * s, rng.uniform(1.0, 2.2) * s)), rng.uniform(1.0, 1.4) * s)

def dead_tree(o, x, y, col):
    """Bare, crooked tree with forking branches."""
    base = Vector((x, y, 0)); top = base + Vector((.3, -.2, 4.8))
    limb(o, "bark", base - Vector((0, 0, .2)), top, .3, .07, n=9); cyl(col, "bark", (x, y, 0), .28, 2.4, n=6)
    def branch(p, d, L, r, depth):
        e = p + d.normalized() * L
        e.z += rng.uniform(-.15, .2) * L
        limb(o, "bark", p, e, r, r * .45, n=max(4, 6 - depth))
        if depth < 3:
            for _ in range(2):
                nd = Matrix.Rotation(rng.uniform(-.7, .7), 3, "Z") @ (d.normalized() + Vector((0, 0, rng.uniform(-.1, .5))))
                branch(e, nd, L * rng.uniform(.5, .7), r * .5, depth + 1)
    for a, h, L in ((30, 2.2, 1.8), (150, 2.9, 1.6), (260, 3.5, 1.4), (90, 4.0, 1.1), (200, 4.4, .9)):
        p = base.lerp(top, h / 4.8)
        branch(p, Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), .55)), L, .11, 1)

def pine(o, x, y, s=1.0, n=9):
    """Spruce: trunk plus stacked, drooping, ragged tiers of needles."""
    cyl(o, "bark", (x, y, 0), .16 * s, 2.2 * s, n=6, r2=.1 * s)
    tiers = 6; h_total = 7.4 * s; z = 1.0 * s
    for i in range(tiers):
        t = i / (tiers - 1); r = (2.2 - 1.75 * t) * s; h = (2.0 - .9 * t) * s
        oo = O(o); mx = Matrix.Translation((x, y, z + h / 2)) @ Matrix.Rotation(rng.uniform(0, 6.3), 4, "Z")
        v = bmesh.ops.create_cone(oo.bm, cap_ends=False, segments=n, radius1=r, radius2=0, depth=h, matrix=mx)["verts"]
        for k, vv in enumerate(v):
            if vv.co.z < z + h / 2 - .01:                      # bottom ring: ragged and drooping tips
                d = Vector((vv.co.x - x, vv.co.y - y, 0)); f = (1.18 if k % 2 else .82) * rng.uniform(.9, 1.1)
                vv.co.x = x + d.x * f; vv.co.y = y + d.y * f; vv.co.z -= (.35 if k % 2 else .05) * s
        oo.tag(v, "pine")
        z += (h_total - 1.0 * s) / tiers * .95
    return

def car(o, x, y, heading, paint, col=None):
    """Sedan: body and cabin from side profiles with wheel arches, glass, lights, bumpers, mirrors and wheels."""
    R = Matrix.Rotation(heading, 3, "Z"); p = Vector((x, y, 0))
    loc = Obj("tmp")   # built facing +Y in local space, then turned and moved into place
    def solid(m, prof, x0, x1, bev=0.0):
        bm = loc.bm
        a = [bm.verts.new((x0, py, pz)) for py, pz in prof]; b = [bm.verts.new((x1, py, pz)) for py, pz in prof]
        fa = bm.faces.new(a); fb = bm.faces.new(b[::-1])
        sides = [bm.faces.new((a[i], a[(i + 1) % len(a)], b[(i + 1) % len(b)], b[i])) for i in range(len(a))]
        bmesh.ops.recalc_face_normals(bm, faces=[fa, fb] + sides)
        loc.tag(a + b, m)
        if bev:
            edges = list(set(fa.edges) | set(fb.edges))
            try: bmesh.ops.bevel(bm, geom=edges, offset=bev, segments=2, affect="EDGES", profile=.5, clamp_overlap=True)
            except Exception: pass
    def lb(m, lo, hi, bev=.01): box(loc, m, lo, hi, bev=bev)
    body = [(2.3, .36), (1.75, .36), (1.75, .5), (1.62, .64), (1.4, .7), (1.18, .64), (1.05, .5), (1.05, .34), (-1.05, .34), (-1.05, .5),
            (-1.18, .64), (-1.4, .7), (-1.62, .64), (-1.75, .5), (-1.75, .36), (-2.3, .36), (-2.36, .6), (-2.25, .92), (-1.2, .98),
            (1.1, .95), (2.22, .84), (2.36, .58)]
    solid(paint, body, -.9, .9, bev=.05)
    cabin = [(-1.6, .94), (1.15, .94), (.38, 1.42), (-.95, 1.45)]
    solid(paint, cabin, -.8, .8, bev=.05)
    # glass: side windows split by the pillar, windshield and rear window
    for xs in (-.81, .79):
        solid("window_dark", [(-1.38, 1.0), (-.32, 1.0), (-.32, 1.39), (-.9, 1.39)], xs, xs + .02)
        solid("window_dark", [(-.22, 1.0), (.98, 1.0), (.34, 1.37), (-.22, 1.38)], xs, xs + .02)
    def slanted(a, b, w, off):
        d = (Vector(b) - Vector(a)).normalized(); nrm = Vector((-d.y, d.x)) * -1
        if nrm.y * (a[0] + b[0]) < 0: nrm = -nrm
        pa = Vector(a) + d * .07 + nrm * off; pb = Vector(b) - d * .07 + nrm * off
        solid("window_dark", [(pa.x, pa.y), (pb.x, pb.y), (pb.x + nrm.x * .015, pb.y + nrm.y * .015), (pa.x + nrm.x * .015, pa.y + nrm.y * .015)], -w, w)
    slanted((1.15, .94), (.38, 1.42), .7, .004); slanted((-1.6, .94), (-.95, 1.45), .7, .004)
    # lights, grille, plate, bumpers, mirrors, handles, door seams
    for sx in (-1, 1):
        lb("lamp_off", (sx * .55 if sx < 0 else .55, 2.28, .62), (sx * .82 if sx < 0 else .82, 2.37, .76)) if False else None
        lo_x, hi_x = sorted((sx * .55, sx * .82))
        lb("lamp_off", (lo_x, 2.27, .62), (hi_x, 2.37, .76), .015)
        lb("taillight", (lo_x, -2.36, .66), (hi_x, -2.27, .82), .015)
        lb("chrome" if paint != "car_5" else "black", (min(sx * .95, sx * .82), .95, .98), (max(sx * .95, sx * .82), 1.12, 1.1), .02)   # mirror
        for hy in (.45, -.7): lb("chrome", (min(sx * .9, sx * .92), hy, .82), (max(sx * .9, sx * .92), hy + .16, .85), .005)
        for sy in (1.02, -.2, -1.12):
            lb("black", (min(sx * .9, sx * .905), sy, .38), (max(sx * .9, sx * .905), sy + .012, .94), 0)
    lb("black", (-.45, 2.3, .56), (.45, 2.38, .74), .01)
    for i in range(4): lb("chrome", (-.43, 2.375, .58 + i * .045), (.43, 2.385, .59 + i * .045), 0)
    lb("paint_white", (-.26, -2.39, .42), (.26, -2.36, .54), .005); lb("paint_white", (-.26, 2.37, .4), (.26, 2.4, .52), .005)
    lb("black", (-.95, 2.28, .3), (.95, 2.45, .48), .04); lb("black", (-.95, -2.45, .3), (.95, -2.28, .48), .04)
    lb("black", (-.91, -1.75, .3), (-.88, 1.75, .4), .005); lb("black", (.88, -1.75, .3), (.91, 1.75, .4), .005)
    lb("chrome", (-.1, -2.46, .32), (.1, -2.44, .35), 0)
    for wx in (-.79, .79):
        for wy in (-1.4, 1.4):
            rot = Matrix.Translation((wx, wy, .33)) @ Matrix.Rotation(math.pi / 2, 4, "Y")
            loc.tag(bmesh.ops.create_cone(loc.bm, cap_ends=True, segments=16, radius1=.33, radius2=.33, depth=.22, matrix=rot)["verts"], "tire")
            sx = 1 if wx > 0 else -1
            rim = Matrix.Translation((wx + sx * .1, wy, .33)) @ Matrix.Rotation(math.pi / 2, 4, "Y")
            loc.tag(bmesh.ops.create_cone(loc.bm, cap_ends=True, segments=12, radius1=.2, radius2=.17, depth=.03, matrix=rim)["verts"], "chrome")
            hub = Matrix.Translation((wx + sx * .12, wy, .33)) @ Matrix.Rotation(math.pi / 2, 4, "Y")
            loc.tag(bmesh.ops.create_cone(loc.bm, cap_ends=True, segments=8, radius1=.06, radius2=.04, depth=.03, matrix=hub)["verts"], "metal_dark")
    mx = Matrix.Translation(p) @ R.to_4x4(); loc.bm.transform(mx)
    tgt = O(o)
    me = bpy.data.meshes.new("tmp"); loc.bm.to_mesh(me); tgt.bm.from_mesh(me)
    new = list(tgt.bm.faces)[-len(me.polygons):]
    for fa, pa in zip(new, me.polygons): fa.material_index = tgt.slot(loc.mats[pa.material_index])
    bpy.data.meshes.remove(me); loc.bm.free()
    if col:
        hx, hy = (2.3, .95) if abs(math.sin(heading)) > .5 else (.95, 2.3)
        box(col, "trim", (x - hx, y - hy, 0), (x + hx, y + hy, 1.45))

def street_lamp(x, y, face, on=True):
    """Tapered pole on a base, a curved arm, and a cobra-head lamp."""
    o = "Street_Lamps"
    cyl(o, "metal_dark", (x, y, 0), .2, .5, n=10, r2=.14)
    cyl(o, "metal_dark", (x, y, .5), .1, 5.6, n=10, r2=.065)
    pts = [Vector((x, y + face * d, z)) for d, z in ((0, 5.9), (.25, 6.15), (.6, 6.3), (1.0, 6.33), (1.35, 6.3))]
    for a, b in zip(pts, pts[1:]): limb(o, "metal_dark", a, b, .05, .045, n=6)
    ly = y + face * 1.55
    head = Matrix.Translation((x, ly, 6.22)) @ Matrix.Rotation(math.pi / 2, 4, "X") @ Matrix.Diagonal((1, .45, 1, 1))
    oo = O(o); oo.tag(bmesh.ops.create_cone(oo.bm, cap_ends=True, segments=12, radius1=.24, radius2=.12, depth=.7, matrix=head)["verts"], "metal_dark")
    cyl(o, "lamp_glow" if on else "lamp_off", (x, ly, 6.08), .17, .05, n=12)
    marker("light", (x, ly, 5.95), kind="street", on=on)
