import fs from 'fs'; const E=(f,...rs)=>{ let t=fs.readFileSync(f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+' '+t.split(a).length+' '+a.slice(0,90); t=t.replace(a,()=>b); } fs.writeFileSync(f,t); };
E('art3/kit.py',
 [`            z = float(S.cast(np.array([[x + x0, c, 0]], np.float32), np.array([[0, 0, 1]], np.float32), solid=True)[0, 2]); slope = float(S.cast(np.array([[x + x0 + .02, c, 0]], np.float32), np.array([[0, 0, 1]], np.float32), solid=True)[0, 2]) - z; yaw = -math.degrees(math.atan2(slope, .02))
            for on, sgn in ((up, 1), (low, -1)):
                if not on: continue
`,`            for on, sgn in ((up, 1), (low, -1)):
                if not on: continue
                # Each row stands just behind its own lip, or the upper one would vanish in the dark.
                front = lambda dx: float(S.cast(np.array([[x + x0 + dx, c + sgn * h * .8, 0]], np.float32), np.array([[0, 0, 1]], np.float32), solid=True)[0, 2]); z = front(0) + (.006 if up and low and sgn > 0 else -.004); yaw = -math.degrees(math.atan2(front(.02) - front(0), .02))
`],
 ['tris=2600, far=800,','tris=4400, mid=1900, far=700,'],
 [`bpy.data.objects.remove(high); only(low); bpy.ops.object.duplicate(); tw = bpy.context.view_layer.objects.active; tw.name = tw.data.name = S.name + '_far'; cnt = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons); m = tw.modifiers.new('d', 'DECIMATE'); m.ratio = min(1, far / cnt(tw)); m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d'); only(tw); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(180))`,
  `bpy.data.objects.remove(high); cnt = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons); sizes = [cnt(low)]
    for end, many in (('_mid', mid), ('_far', far)):
        only(low); bpy.ops.object.duplicate(); tw = bpy.context.view_layer.objects.active; tw.name = tw.data.name = S.name + end; m = tw.modifiers.new('d', 'DECIMATE'); m.ratio = min(1, many / cnt(tw)); m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d'); only(tw); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(180)); sizes.append(cnt(tw))`],
 ["print('MADE', S.name, 'tris', cnt(low), 'far', cnt(tw), 'in'","print('MADE', S.name, 'tris', sizes, 'in'"]);
let h=fs.readFileSync('art3/heads.py','utf8'); h=h.replace(/, tris=2800\)/,', tris=4800)').replace(/, tris=2900\)/,', tris=4900)').replace(/, tris=3000\)/g,', tris=5000)'); fs.writeFileSync('art3/heads.py',h);
E('art3/look.py',["'_far' if far else ''","('', '_mid', '_far')[far]"]);
