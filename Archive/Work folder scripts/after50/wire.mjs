import fs from 'fs'
const rd=f=>fs.readFileSync(f,'utf8'), wr=(f,s)=>fs.writeFileSync(f,s); const one=(s,a,b,n)=>{const i=s.indexOf(a); if(i<0||s.indexOf(a,i+1)>=0) throw new Error('match '+(n||a.slice(0,60))+' '+(i<0?'none':'twice')); return s.replace(a,()=>b)}
const cut=(s,a,b,put='')=>{const i=s.indexOf(a), j=s.indexOf(b,i); if(i<0||j<0) throw new Error('cut '+a); return s.slice(0,i)+put+s.slice(j)}
const out={}; let f='Editor/Outside.Drive.cs', s=rd(f)
s=cut(s,'        static void Gas()','        // ---------- the float in the tree ----------'); s=cut(s,'        static void Tunnel()','        /// <summary>The earth of the bank')
s=one(s,'using (Track("gas station")) Gas();','Gas();'); s=one(s,'using (Track("clown tunnel")) Tunnel();','Tunnel();'); s=one(s,'using (Track("bus stop")) Stop();','Stop();'); s=one(s,'the billboards, Merry Gas, a parade float in a tree, the tunnel with a mouth, Merry on the roof and the bus stop.','the billboards, a parade float in a tree, Merry on the roof and the bus stop. Merry Gas, the tunnel and the gate have files of their own.')
s=cut(s,'            // He still waves.','            // Half of its lamps still burn.','            MerryLives(on); GateDoors_(on);\n')
s=cut(s,'            // Merry of Merry Gas, and his name','            // Two lamps over the long board are dead')
s=cut(s,'            // The face of the tunnel is lit from below','            // Merry on the roof. One eye is lit',`            // One lamp still burns on the wall of the tunnel, and one is left inside.
            Road.At(tunnel - deep, out var t); foreach (var side in new[] { -1, 1 }) Goose(T(-deep - 0.95f, side * 6.55f, 6.75f), t * Vector3.back, side < 0 ? 34 : 0, 0.35f, 0.85f, true, 13); Out(Shell.Make("Tunnel lamp", T(1.5f, 0.6f, 4.82f), Vector3.down, Lamp.Kind.Always, Styles.Lamp, 8, 8.5f, 150, false, 1.4f, V(0, 0, 0), V(0.08f, 0.13f, 0.08f), "lamp on", false));
`)
s=cut(s,'        static void Stop()','        // ---------- wind and rain ----------',rd('../../../after50/stop.txt')+'\n'); out[f]=s
f='Editor/Outside.cs'; s=rd(f); s=one(s,'Wall(-24.4f, -11.9f, 4.2f, "wall brick"); Wall(-6.1f, 6.4f, 4.2f, "wall brick");','Wall(-24.4f, -13.5f, 4.2f, "wall brick"); Wall(-4.5f, 6.4f, 4.2f, "wall brick");')
s=cut(s,'            foreach (var s in new[] { -1, 1 }) { float x = -9 + s * 2.95f;','            // The factory above the yard','            Gatehouse(); GateLampArms();\n')
s=one(s,'if (i < 2 || i > 6) Window(V(x, 8.8f','if (i < 6) Window(V(x, 8.8f'); s=one(s,'i == 8 ? 0 : 1, up, rnd); }','i == 4 ? 0 : 1, up, rnd); }'); s=one(s,'Beam("sign back", V(-8.05f, 8.85f, -21.45f), new Vector3(15.4f, 2.7f, 0.12f), null, 1, up); Face(Mat("Front_Name"), V(-8.05f, 8.85f, -21.52f), V(15.2f, 0, 0), V(0, 2.5f, 0), up, 0, true);','Beam("sign back", V(6.2f, 8.85f, -21.45f), new Vector3(13.1f, 2.32f, 0.12f), null, 1, up); Face(Mat("Front_Name"), V(6.2f, 8.85f, -21.52f), V(12.9f, 0, 0), V(0, 2.12f, 0), up, 0, true);'); out[f]=s
f='Editor/Outside.Fronts.cs'; s=rd(f); { const i=s.indexOf('            // The gate: two lamps on its piers'); if(i<0) throw new Error('fronts'); const j=s.indexOf('\n        }',i); console.log('removed from Fronts:',s.slice(i,j)); s=s.slice(0,i).replace(/\s+$/,'')+s.slice(j) } out[f]=s
f='Editor/Shell.cs'; s=rd(f); s=one(s,'X("open", -9, -36, 5f, 4.2f)','X("open", -9, -36, 9.2f, 4.2f)'); out[f]=s
f='Editor/Art.cs'; s=rd(f); s=one(s,'{ "pole", T("wood_peeling_paint_weathered", 1.4f, "3a3026", 0.4f) },','{ "pole", T("wood_peeling_paint_weathered", 1.4f, "3a3026", 0.4f) }, { "wall stone", T("concrete_wall_008", 1.7f, "6f675a") }, { "wall soot brick", T("worn_brick_wall", 3f, "3d2e27") }, { "rust sheet", T("rusty_metal_02", 1.9f, "4c3228", 0.8f) }, { "thread iron", T("rusty_metal_04", 0.9f, "6e241c", 0.8f) }, { "letter iron", T("rusty_metal_04", 1.3f, "5a4434", 0.8f) }, { "wood old", T("wood_floor_worn", 1.5f, "4e4437", 0.4f) },'); out[f]=s
f='Editor/Art.Shapes.cs'; s=rd(f); s=one(s,'        /// <summary>A flat board sawn to a shape.',`        /// <summary>One tile of a picture on a card, both sides. The light sees it as if it looked along n, so that leaves on a wall do not each get a brightness of their own.</summary>
        public static void Card(string look, Vector3 c, Vector3 right, Vector3 up, Rect tile, Vector3 n, int shadows = 0)
        { using var track_ = Track("card " + look);
            var b = In(Mat(look), c + n * 0.2f, shadows); int k = b.v.Count; var r = right.normalized; foreach (var (x, y) in new[] { (-1, -1), (-1, 1), (1, 1), (1, -1) }) { b.v.Add(c + right * 0.5f * x + up * 0.5f * y); b.n.Add(n); b.t.Add(new Vector4(r.x, r.y, r.z, -1)); b.uv.Add(new Vector2(x < 0 ? tile.xMin : tile.xMax, y < 0 ? tile.yMin : tile.yMax)); }
            bool front = Vector3.Dot(Vector3.Cross(up, right), n) > 0; b.tri.AddRange(front ? new[] { k, k + 1, k + 2, k, k + 2, k + 3 } : new[] { k, k + 2, k + 1, k, k + 3, k + 2 });
        }

        /// <summary>A flat board sawn to a shape.`); out[f]=s
for(const k in out) wr(k,out[k]); console.log('written',Object.keys(out).length)
