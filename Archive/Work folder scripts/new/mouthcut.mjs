import fs from 'fs'; const f='proj/ArtSource/Costume Works/bigout.py'; let t=fs.readFileSync(f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n');
const a="bmesh.ops.delete(bm, geom=gone, context='FACES'); bm.to_mesh(o.data); bm.free()"; if(t.split(a).length!==2) throw 'not once';
t=t.replace(a,()=>`bmesh.ops.delete(bm, geom=gone, context='FACES')
            # Behind the lips the throat of the hall takes over (Shell.Show.cs). A clean cut at the narrowest place, and nothing of the old bottom behind it.
            cut = .35; bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, -cut, 0), plane_no=(0, 1, 0), dist=1e-6); gone = []
            for f in bm.faces:
                c = f.calc_center_median(); e = math.hypot(c.x / .197, (c.z + .15) / .147)
                if .08 < -c.y < cut and e < 1.06: gone.append(f)
            print('behind the lips', len(gone)); bmesh.ops.delete(bm, geom=gone, context='FACES'); bm.to_mesh(o.data); bm.free()`); fs.writeFileSync(f,crlf?t.replace(/\n/g,'\r\n'):t);
