def furnish():
    """Furniture and dressing. Visual pieces go in House_Furniture; simple boxes the player
    bumps into go in House_FurnitureBlockers."""
    z = F0
    def v(m, lo, hi, bev=.012):                       # visual only
        box(FU, m, lo, hi, bev=bev)
    def s(m, lo, hi, bev=.012):                       # visual and solid
        box(FU, m, lo, hi, bev=bev); box(FC, m, lo, hi)
    def block(lo, hi): box(FC, "trim", lo, hi)
    def leg(x, y, h, r=.025, m="wood_dark", z0=z): cyl(FU, m, (x, y, z0), r, h, n=8)
    def books(x0, x1, y0, y1, zb, along="x"):
        p = x0 if along == "x" else y0; end = x1 if along == "x" else y1
        while p < end - .03:
            w = rng.uniform(.025, .055); h = rng.uniform(.18, .27); m = rng.choice(("fabric_red", "fabric_blue", "fabric_olive", "bedding", "wood_door"))
            if along == "x": v(m, (p, y0 + rng.uniform(0, .03), zb), (p + w, y1, zb + h), .004)
            else: v(m, (x0 + rng.uniform(0, .03), p, zb), (x1, p + w, zb + h), .004)
            p += w + .004
    def frame(cx, cy, zc, w, h, facing, paint):
        """Picture on a wall; facing is the room direction ((1,0), (-1,0), (0,1) or (0,-1))."""
        fx, fy = facing; t = .035
        if fx: lo, hi = (cx, cy - w / 2, zc - h / 2), (cx + fx * t, cy + w / 2, zc + h / 2)
        else: lo, hi = (cx - w / 2, cy, zc - h / 2), (cx + w / 2, cy + fy * t, zc + h / 2)
        lo, hi = [min(a, b) for a, b in zip(lo, hi)], [max(a, b) for a, b in zip(lo, hi)]
        v("wood_dark", lo, hi, .006)
        i = .05
        if fx: v(paint, (min(cx, cx + fx * (t + .003)), cy - w / 2 + i, zc - h / 2 + i), (max(cx, cx + fx * (t + .003)), cy + w / 2 - i, zc + h / 2 - i), 0)
        else: v(paint, (cx - w / 2 + i, min(cy, cy + fy * (t + .003)), zc - h / 2 + i), (cx + w / 2 - i, max(cy, cy + fy * (t + .003)), zc + h / 2 - i), 0)

    # ---------------- living room (x -8..-1, y 14..21)
    v("rug", (-6.3, 15.8, z), (-2.8, 19.2, z + .012), .004)
    # sofa: base, three seat cushions, three back cushions, rolled arms, feet
    s("fabric_olive", (-3.25, 16.25, z + .1), (-2.3, 18.75, z + .4), .03)
    for i in range(3):
        y0 = 16.5 + i * .67
        v("fabric_olive", (-3.2, y0 + .01, z + .4), (-2.55, y0 + .66, z + .55), .05)
        v("fabric_olive", (-2.62, y0 + .02, z + .45), (-2.34, y0 + .65, z + 1.0), .06)
    for y in (16.25, 18.5):
        v("fabric_olive", (-3.3, y, z + .1), (-2.3, y + .25, z + .7), .08)
    for x, y in ((-3.2, 16.3), (-3.2, 18.7), (-2.35, 16.3), (-2.35, 18.7)): leg(x, y, .1, .03)
    v("fabric_red", (-3.1, 18.2, z + .55), (-2.75, 18.45, z + .85), .08)          # throw pillow
    # coffee table with legs, magazines and a mug
    v("wood_dark", (-5.25, 16.85, z + .38), (-3.95, 18.15, z + .44), .01)
    for x in (-5.17, -4.03):
        for y in (16.93, 18.07): leg(x, y, .38, .025)
    v("wood_dark", (-5.15, 16.95, z + .12), (-4.05, 18.05, z + .14), .005)
    block((-5.25, 16.85, z), (-3.95, 18.15, z + .44))
    v("bedding", (-4.9, 17.1, z + .44), (-4.6, 17.5, z + .452), .002); v("fabric_red", (-4.85, 17.2, z + .452), (-4.55, 17.55, z + .46), .002)
    cyl(FU, "porcelain", (-4.3, 17.8, z + .44), .045, .1, n=12)
    # armchair facing the fireplace
    s("fabric_red", (-5.65, 19.55, z + .1), (-4.75, 20.45, z + .42), .03)
    v("fabric_red", (-5.6, 19.6, z + .42), (-4.8, 20.15, z + .55), .05)
    v("fabric_red", (-5.65, 20.15, z + .1), (-4.75, 20.5, z + 1.05), .06)
    for x in (-5.72, -4.82): v("fabric_red", (x, 19.55, z + .1), (x + .14, 20.45, z + .68), .06)
    # tv corner: stand with doors, CRT with a curved-looking screen, a VCR
    s("wood_dark", (-7.05, 19.95, z), (-6.15, 20.65, z + .55), .012)
    for x in (-7.0, -6.6): v("wood_door", (x, 19.93, z + .05), (x + .38, 19.95, z + .48), .004)
    v("black", (-6.95, 20.15, z + .55), (-6.25, 20.6, z + 1.08), .04)
    v("window_dark", (-6.88, 20.12, z + .62), (-6.32, 20.16, z + 1.0), .03)
    v("black", (-6.9, 20.05, z + .4), (-6.35, 20.35, z + .48), .005)
    # bookshelf full of books
    s("wood_dark", (-7.65, 20.5, z), (-6.3, 20.94, z + 2.0), .01)
    for i in range(5):
        zb = z + .06 + i * .38
        v("wood_dark", (-7.6, 20.52, zb - .02), (-6.35, 20.92, zb), .003)
        books(-7.58, -6.4, 20.55, 20.88, zb)
    # floor lamp: weighted base, pole, fabric shade
    cyl(FU, "metal_dark", (-2.55, 19.6, z), .16, .03, n=16)
    cyl(FU, "chrome", (-2.55, 19.6, z + .03), .015, 1.45, n=8)
    cyl(FU, "lamp_glow", (-2.55, 19.6, z + 1.42), .26, .34, n=20, r2=.17)
    block((-2.75, 19.4, z), (-2.35, 19.8, z + 1.8))
    marker("light", (-2.55, 19.6, z + 1.3), kind="floor_lamp", room="living", on=True)
    # mantel dressing: clock, candlesticks, a photo
    v("wood_door", (-7.75, 17.3, z + 1.35), (-7.45, 17.7, z + 1.6), .01)
    for y in (16.8, 18.2): cyl(FU, "chrome", (-7.6, y, z + 1.35), .025, .22, n=8)
    frame(-7.5, 17.5, z + 2.05, .9, .6, (1, 0), "painting_1")
    frame(-5.0, 20.94, z + 1.6, .7, .5, (0, -1), "painting_2")
    frame(-1.06, 15.4, z + 1.55, .5, .7, (-1, 0), "painting_3")
    # ---------------- kitchen (x -8..-1, y 21..26)
    def cabinets(x0, x1, y0, y1, along_x=True, upper=False, zb=z, h=.88):
        s("wood_door", (x0, y0, zb), (x1, y1, zb + h), .005)
        n = max(1, round(((x1 - x0) if along_x else (y1 - y0)) / .55))
        for i in range(n):
            if along_x:
                a = x0 + (x1 - x0) * i / n; b = x0 + (x1 - x0) * (i + 1) / n
                v("wood_door", (a + .015, y0 - .018, zb + .1 * (not upper)), (b - .015, y0, zb + h - .03), .008)
                v("chrome", ((a + b) / 2 - .06, y0 - .04, zb + (h - .12 if not upper else .1)), ((a + b) / 2 + .06, y0 - .018, zb + (h - .1 if not upper else .12)), .004)
            else:
                a = y0 + (y1 - y0) * i / n; b = y0 + (y1 - y0) * (i + 1) / n
                v("wood_door", (x1, a + .015, zb + .1 * (not upper)), (x1 + .018, b - .015, zb + h - .03), .008)
                v("chrome", (x1 + .018, (a + b) / 2 - .06, zb + (h - .12 if not upper else .1)), (x1 + .04, (a + b) / 2 + .06, zb + (h - .1 if not upper else .12)), .004)
    cabinets(-6.15, -2.4, 25.3, 25.88)
    cabinets(-7.88, -7.3, 21.95, 25.3, along_x=False)
    v("wall_tile", (-7.9, 25.2, z + .88), (-2.4, 25.9, z + .93), .006)          # counter tops
    v("wall_tile", (-7.88, 21.9, z + .88), (-7.25, 25.3, z + .93), .006)
    v("wall_tile", (-7.88, 25.84, z + .93), (-2.4, 25.875, z + 1.45), 0)        # backsplash
    v("chrome", (-3.85, 25.35, z + .86), (-3.0, 25.8, z + .935), .02)          # sink with tap
    v("black", (-3.8, 25.4, z + .87), (-3.05, 25.75, z + .93), .01)
    cyl(FU, "chrome", (-3.42, 25.78, z + .93), .02, .28, n=8)
    box(FU, "chrome", (-3.44, 25.58, z + 1.18), (-3.40, 25.8, z + 1.21))
    # stove with oven door, window, knobs, burners, a kettle
    s("enamel", (-6.95, 25.25, z), (-6.2, 25.88, z + .9), .01)
    v("black", (-6.9, 25.23, z + .15), (-6.25, 25.25, z + .7), .01)
    v("window_dark", (-6.8, 25.22, z + .3), (-6.35, 25.24, z + .6), .01)
    v("chrome", (-6.85, 25.18, z + .72), (-6.3, 25.21, z + .74), .005)
    for i in range(4): cyl(FU, "black", (-6.85 + i * .17, 25.22, z + .82), .022, .03, n=8, rot=Matrix.Rotation(math.pi / 2, 3, "X"))
    v("black", (-6.95, 25.25, z + .9), (-6.2, 25.88, z + .93), .005)
    for x in (-6.75, -6.4):
        for y in (25.43, 25.7): cyl(FU, "metal_dark", (x, y, z + .93), .09, .015, n=12)
    cyl(FU, "chrome", (-6.75, 25.43, z + .945), .09, .16, n=14, r2=.06); cyl(FU, "black", (-6.75, 25.43, z + 1.1), .015, .03, n=6)
    v("wood_door", (-6.95, 25.86, z + .93), (-6.2, 25.88, z + 1.15), .004)
    # fridge with two doors and handles
    s("enamel", (-7.88, 21.05, z), (-7.15, 21.85, z + 1.85), .03)
    v("chrome", (-7.16, 21.65, z + .2), (-7.12, 21.7, z + .9), .01); v("chrome", (-7.16, 21.65, z + 1.05), (-7.12, 21.7, z + 1.6), .01)
    v("metal_dark", (-7.17, 21.06, z + .98), (-7.14, 21.84, z + 1.0), 0)
    v("fabric_red", (-7.14, 21.25, z + 1.3), (-7.13, 21.4, z + 1.45), 0); v("bedding", (-7.14, 21.42, z + 1.2), (-7.13, 21.55, z + 1.38), 0)
    cabinets(-7.9, -4.3, 25.55, 25.88, upper=True, zb=z + 1.45, h=.75)
    cabinets(-2.85, -2.4, 25.55, 25.88, upper=True, zb=z + 1.45, h=.75)
    # table, four chairs with slatted backs, fruit bowl
    v("wood_dark", (-5.25, 22.7, z + .72), (-3.75, 23.7, z + .77), .015)
    for x in (-5.15, -3.85):
        for y in (22.8, 23.6): leg(x, y, .72, .03)
    block((-5.25, 22.7, z), (-3.75, 23.7, z + .77))
    cyl(FU, "porcelain", (-4.5, 23.2, z + .77), .15, .06, n=16, r2=.1)
    for i, (dx, dy) in enumerate(((-.06, 0), (.07, .04), (0, -.07))):
        blob(FU, "fabric_red" if i % 2 else "paint_yellow", Vector((-4.5 + dx, 23.2 + dy, z + .86)), (.045, .045, .045))
    for x, y, d in ((-4.5, 22.35, -1), (-4.5, 24.05, 1), (-5.65, 23.2, 0), (-3.35, 23.2, 0)):
        v("wood_dark", (x - .21, y - .21, z + .44), (x + .21, y + .21, z + .48), .01)
        for lx in (-.17, .17):
            for ly in (-.17, .17): leg(x + lx, y + ly, .44, .018)
        if d:
            for lx in (-.17, .17): v("wood_dark", (x + lx - .015, y + d * .19 - .015, z + .48), (x + lx + .015, y + d * .19 + .015, z + .95), .004)
            for zz in (.62, .78, .9): v("wood_dark", (x - .18, y + d * .19 - .012, z + zz), (x + .18, y + d * .19 + .012, z + zz + .04), .004)
        block((x - .22, y - .22, z), (x + .22, y + .22, z + .6))
    # ---------------- hall (x -1..1.4, y 14..26)
    v("rug", (-.55, 14.7, z), (.95, 25.3, z + .01), .004)
    s("wood_dark", (.97, 15.2, z + .7), (1.33, 16.2, z + .75), .008)
    for y in (15.25, 16.15): leg(1.25, y, .7, .02); leg(1.03, y, .7, .02)
    v("black", (1.05, 15.45, z + .75), (1.25, 15.7, z + .82), .015); v("black", (1.08, 15.5, z + .82), (1.22, 15.65, z + .86), .02)
    cyl(FU, "wood_dark", (-.75, 14.5, z), .03, 1.8, n=8); cyl(FU, "wood_dark", (-.75, 14.5, z), .2, .03, n=12)
    for a in range(4):
        cyl(FU, "wood_dark", (-.75, 14.5, z + 1.7), .012, .18, n=6, rot=Matrix.Rotation(math.radians(a * 90), 3, "Z") @ Matrix.Rotation(math.radians(60), 3, "Y"))
    v("fabric_blue", (-.95, 14.32, z + .85), (-.6, 14.58, z + 1.68), .06)
    block((-.95, 14.3, z), (-.55, 14.7, z + 1.8))
    for y, p in ((18.6, "painting_2"), (20.0, "painting_3"), (22.0, "painting_1")): frame(-.94, y, z + 1.55, .45, .35, (1, 0), p)
    frame(1.34, 21.0, z + 1.6, .4, .5, (-1, 0), "painting_2")
    # ---------------- master bedroom (x 1.4..8, y 14..19)
    s("wood_dark", (3.95, 16.7, z), (6.05, 18.93, z + .32), .015)
    v("bedding", (4.0, 16.75, z + .32), (6.0, 18.85, z + .55), .05)                 # mattress
    v("fabric_blue", (3.97, 16.72, z + .45), (6.03, 18.2, z + .6), .05)             # duvet
    v("fabric_blue", (3.97, 16.68, z + .2), (6.03, 16.74, z + .58), .02)            # duvet overhang
    for x in (4.15, 5.05): v("bedding", (x, 18.3, z + .55), (x + .8, 18.78, z + .72), .07)
    v("wood_dark", (3.95, 18.85, z), (6.05, 18.94, z + 1.15), .02)                  # headboard
    for x in (4.15, 4.85, 5.55): v("wood_door", (x, 18.83, z + .65), (x + .5, 18.85, z + 1.05), .01)
    for x in (3.4, 6.1):
        s("wood_dark", (x, 18.45, z), (x + .5, 18.93, z + .55), .01)
        v("wood_door", (x + .04, 18.43, z + .3), (x + .46, 18.45, z + .5), .005); v("chrome", (x + .23, 18.41, z + .39), (x + .27, 18.43, z + .41), .003)
    cyl(FU, "chrome", (3.65, 18.7, z + .55), .07, .03, n=12); cyl(FU, "chrome", (3.65, 18.7, z + .58), .012, .3, n=6)
    cyl(FU, "lamp_off", (3.65, 18.7, z + .82), .15, .2, n=14, r2=.09)
    marker("light", (3.65, 18.7, z + .85), kind="table_lamp", room="master", on=False)
    s("wood_dark", (1.8, 14.13, z), (3.0, 14.63, z + 1.0), .012)                    # dresser with drawers
    for i in range(3):
        v("wood_door", (1.84, 14.63, z + .08 + i * .3), (2.96, 14.65, z + .34 + i * .3), .005)
        for x in (2.1, 2.7): v("chrome", (x - .04, 14.65, z + .2 + i * .3), (x + .04, 14.67, z + .22 + i * .3), .003)
    v("chrome", (2.0, 14.13, z + 1.1), (2.8, 14.15, z + 1.85), .01)                 # mirror
    frame(1.46, 16.5, z + 1.6, .6, .45, (1, 0), "painting_1")
    # ---------------- bathroom (x 1.4..5, y 19..22)
    s("porcelain", (2.6, 21.15, z), (4.94, 21.94, z + .58), .05)                    # tub with a hollow
    v("tile_bath", (2.7, 21.25, z + .3), (4.84, 21.84, z + .585), 0)
    v("chrome", (4.7, 21.88, z + .75), (4.78, 21.94, z + .95), .01); cyl(FU, "chrome", (3.8, 21.9, z + 1.9), .06, .03, n=10)
    cyl(FU, "chrome", (3.8, 21.92, z + .7), .012, 1.2, n=6)
    for y0 in (21.1,): v("fabric_blue", (2.6, y0, z + .6), (2.62, 21.94, z + 1.95), 0)   # shower curtain
    cyl(FU, "porcelain", (4.62, 19.6, z), .17, .4, n=14, r2=.2)                    # toilet
    v("porcelain", (4.45, 19.3, z + .4), (4.8, 19.92, z + .45), .02)
    v("porcelain", (4.75, 19.3, z + .35), (4.93, 19.9, z + .82), .02)
    block((4.4, 19.3, z), (4.94, 19.95, z + .8))
    cyl(FU, "porcelain", (3.05, 19.25, z), .1, .78, n=12)                          # pedestal sink
    v("porcelain", (2.75, 19.07, z + .78), (3.35, 19.5, z + .88), .03)
    cyl(FU, "chrome", (3.05, 19.12, z + .88), .012, .12, n=6)
    block((2.75, 19.07, z), (3.35, 19.5, z + .9))
    v("wood_door", (2.7, 19.07, z + 1.15), (3.4, 19.2, z + 1.85), .01); v("chrome", (2.75, 19.2, z + 1.2), (3.35, 19.21, z + 1.8), .005)
    v("bedding", (1.8, 21.0, z), (2.5, 21.6, z + .015), .005)
    v("fabric_red", (1.47, 20.0, z + 1.0), (1.5, 20.5, z + 1.5), .01)
    # ---------------- walk-in closet (x 5..8, y 19..22)
    s("wood_dark", (5.1, 21.5, z), (7.9, 21.93, z + .06), .005)
    v("wood_dark", (5.1, 21.5, z + 1.85), (7.9, 21.93, z + 1.89), .005)
    cyl(FU, "chrome", (5.1, 21.7, z + 1.75), .012, 2.8, n=6, rot=Matrix.Rotation(math.pi / 2, 3, "Y"))
    x = 5.25
    while x < 7.7:
        w = rng.uniform(.04, .09)
        v(rng.choice(("fabric_red", "fabric_blue", "fabric_olive", "bedding")), (x, 21.52, z + rng.uniform(.6, 1.0)), (x + w, 21.9, z + 1.72), .02)
        x += w + .03
    for x0, y0, sz, zb in ((5.25, 19.35, .5, 0), (5.85, 19.25, .4, 0), (5.3, 19.4, .38, .5), (7.2, 19.3, .5, 0)):
        s("wood_door", (x0, y0, z + zb), (x0 + sz, y0 + sz, z + zb + sz * .8), .015)
    # ---------------- kid's room (x 1.4..8, y 22..26)
    s("wood_dark", (5.85, 24.95, z), (7.88, 25.93, z + .3), .015)
    v("bedding", (5.9, 25.0, z + .3), (7.85, 25.88, z + .48), .05)
    v("fabric_red", (5.88, 24.98, z + .42), (7.0, 25.9, z + .55), .05)
    v("bedding", (7.3, 25.1, z + .48), (7.8, 25.8, z + .6), .07)
    blob(FU, "wood_door", Vector((7.1, 25.4, z + .66)), (.1, .08, .12)); blob(FU, "wood_door", Vector((7.1, 25.4, z + .82)), (.07, .07, .07))
    s("wood_dark", (3.9, 25.4, z + .72), (5.1, 25.93, z + .76), .008)
    for xx in (3.95, 5.05):
        for yy in (25.45, 25.88): leg(xx, yy, .72, .02)
    books(4.0, 4.5, 25.7, 25.9, z + .76)
    v("fabric_blue", (4.55, 25.5, z + .76), (4.85, 25.75, z + .765), .002)
    s("wood_dark", (4.3, 24.75, z + .42), (4.75, 25.2, z + .46), .008)
    for xx in (4.34, 4.71):
        for yy in (24.79, 25.16): leg(xx, yy, .42, .015)
    s("fabric_red", (2.0, 25.3, z), (2.8, 25.88, z + .48), .02); v("wood_door", (1.98, 25.28, z + .46), (2.82, 25.9, z + .5), .01)
    s("wood_dark", (6.0, 22.07, z), (7.2, 22.4, z + 1.4), .01)
    for i in range(3): v("wood_dark", (6.03, 22.08, z + .05 + i * .45), (7.17, 22.39, z + .07 + i * .45), .003)
    for i in range(6):
        c = ("fabric_red", "fabric_blue", "paint_yellow")[i % 3]
        box(FU, c, (6.1 + i * .17, 22.12, z + .07 + (i // 3) * .45), (6.22 + i * .17, 22.24, z + .19 + (i // 3) * .45), bev=.01)
    for i in range(5): blob(FU, ["fabric_red", "bedding", "fabric_blue"][i % 3], Vector((6.2 + i * .22, 22.25, z + 1.47)), (.07, .07, .08))
    v("rug", (3.0, 22.9, z), (5.5, 24.8, z + .012), .004)
    for i, (xx, yy) in enumerate(((3.5, 23.4), (3.62, 23.5), (4.2, 23.9))):
        box(FU, ("fabric_red", "fabric_blue", "paint_yellow")[i], (xx, yy, z + .012), (xx + .1, yy + .1, z + .11), bev=.008)
    frame(1.46, 24.9, z + 1.5, .5, .7, (1, 0), "painting_3")
    frame(4.4, 22.06, z + 1.7, .55, .4, (0, 1), "painting_2")
    marker("light", (4.45, 25.65, z + 1.1), kind="desk_lamp", room="kid", on=False)
    cyl(FU, "metal_dark", (4.45, 25.65, z + .76), .07, .02, n=10); cyl(FU, "lamp_off", (4.45, 25.65, z + 1.0), .1, .16, n=12, r2=.05)
    cyl(FU, "metal_dark", (4.45, 25.65, z + .78), .01, .25, n=6)
    # light switches by the doors
    for (x0, y0, x1, y1) in ((-.98, 15.6, -.96, 15.68), (-1.07, 22.7, -1.05, 22.78), (1.47, 18.75, 1.49, 18.83), (1.33, 19.9, 1.35, 19.98),
                             (1.47, 24.3, 1.49, 24.38), (1.33, 23.0, 1.35, 23.08), (-3.7, 21.07, -3.62, 21.09)):
        v("trim", (x0, y0, z + 1.15), (x1, y1, z + 1.27), .003)
