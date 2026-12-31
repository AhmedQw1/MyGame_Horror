def pine(o, x, y, s=1.0, n=10):
    """Spruce: trunk plus stacked tiers; each tier droops from the trunk and ends in ragged branch tips."""
    cyl(o, "bark", (x, y, 0), .16 * s, 2.2 * s, n=6, r2=.1 * s)
    oo = O(o); bm = oo.bm; tiers = 6; z = 1.0 * s
    for i in range(tiers):
        t = i / (tiers - 1); r = (2.2 - 1.75 * t) * s; h = (2.0 - .9 * t) * s; ph = rng.uniform(0, 6.3)
        tip = bm.verts.new((x, y, z + h)); mid = []; rim = []
        for k in range(n * 2):
            a = ph + k * math.pi / n; out = k % 2 == 0
            rr = r * (1.12 if out else .72) * rng.uniform(.9, 1.1)
            rim.append(bm.verts.new((x + math.cos(a) * rr, y + math.sin(a) * rr, z - (.3 if out else 0) * s)))
            if out: mid.append(bm.verts.new((x + math.cos(a) * r * .5, y + math.sin(a) * r * .5, z + h * .52)))
        for k in range(n):
            m0, m1 = mid[k], mid[(k + 1) % n]
            bm.faces.new((tip, m0, m1))
            bm.faces.new((m0, rim[2 * k], rim[2 * k + 1])); bm.faces.new((m0, rim[2 * k + 1], m1)); bm.faces.new((m1, rim[2 * k + 1], rim[(2 * k + 2) % (2 * n)]))
        under = bm.verts.new((x, y, z + h * .2))                   # underside so tiers aren't hollow from below
        for k in range(2 * n): bm.faces.new((rim[(k + 1) % (2 * n)], rim[k], under))
        oo.tag([tip, under] + mid + rim, "pine")
        z += (7.4 * s - 1.0 * s) / tiers * .95

