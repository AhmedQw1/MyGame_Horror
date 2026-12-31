def fence_run(a, b, height=1.8, mat_="fence"):
    """Privacy fence: boards, posts with caps, and two rails on the inner side."""
    a, b = Vector((a[0], a[1], 0)), Vector((b[0], b[1], 0)); L = (b - a).length; d = (b - a).normalized(); n = Vector((-d.y, d.x, 0))
    p0 = a - n * .03; p1 = b + n * .03
    box("Fences-col", mat_, (min(p0.x, p1.x), min(p0.y, p1.y), 0), (max(p0.x, p1.x), max(p0.y, p1.y), height))
    for i in range(int(L / 2.4) + 1):
        p = a + d * min(i * 2.4, L)
        box("Fences-col", "wood_dark", (p.x - .06, p.y - .06, 0), (p.x + .06, p.y + .06, height + .08), bev=.01)
        box("Fences", "wood_dark", (p.x - .08, p.y - .08, height + .08), (p.x + .08, p.y + .08, height + .12), bev=.015)
    for zz in (.35, height - .3):
        q0, q1 = a + n * .03, b + n * .07
        box("Fences", "wood_dark", (min(q0.x, q1.x), min(q0.y, q1.y), zz), (max(q0.x, q1.x), max(q0.y, q1.y), zz + .09), bev=.01)

def picket(x0, x1, y, h=1.1):
    """White picket fence with pointed pickets."""
    box("Fences-col", "trim", (x0, y - .03, .25), (x1, y + .03, .33), bev=.008); box("Fences-col", "trim", (x0, y - .03, h - .25), (x1, y + .03, h - .17), bev=.008)
    box("Fences-colonly", "trim", (x0, y - .06, 0), (x1, y + .06, h))
    x = x0
    while x < x1 - .05:
        box("Fences", "trim", (x, y + .03, 0), (x + .09, y + .06, h - .08), bev=.006)
        prism("Fences", "trim", [(x, y + .03, h - .08), (x + .09, y + .03, h - .08), (x + .09, y + .06, h - .08), (x, y + .06, h - .08)], .001)
        oo = O("Fences"); bm = oo.bm
        tip = [bm.verts.new(v) for v in ((x, y + .03, h - .08), (x + .09, y + .03, h - .08), (x + .045, y + .03, h)),] if False else None
        bm2 = [bm.verts.new(v) for v in ((x, y + .03, h - .08), (x + .09, y + .03, h - .08), (x + .045, y + .03, h),
                                          (x, y + .06, h - .08), (x + .09, y + .06, h - .08), (x + .045, y + .06, h))]
        bm.faces.new((bm2[0], bm2[1], bm2[2])); bm.faces.new((bm2[5], bm2[4], bm2[3]))
        bm.faces.new((bm2[1], bm2[4], bm2[5], bm2[2])); bm.faces.new((bm2[0], bm2[2], bm2[5], bm2[3]))
        oo.tag(bm2, "trim")
        x += .16

