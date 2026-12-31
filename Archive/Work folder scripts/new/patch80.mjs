import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Calm.cs',[[`        /// <summary>Every point of one room as rows of numbers,`,`        class Dot { public Room room; public Vector3 all, r, g, b; public bool odd; public readonly List<(int start, int count, int index)> places = new(); public float Lum => all.x * 0.3f + all.y * 0.6f + all.z * 0.1f; }

        /// <summary>
        /// A point of light is worked out with a limited number of rays, so two points side by side under the same ceiling could differ four times over. That painted blotches on every ceiling.
        /// This mixes every point in a closed room with the points around it in the same room. A point far brighter than all its neighbours (it sits inside a lamp) is filled from them. The result goes back into the files of the bake.
        /// </summary>
        public static string Smooth(ProbeVolumeBakingSet set, int rounds = 2)
        {
            var type = typeof(ProbeVolumeBakingSet); var descs = (System.Collections.IDictionary)type.GetField("cellDescs", Any).GetValue(set); var ids = descs.Keys.Cast<int>().ToList(); type.GetMethod("ResolveCellData", Any).Invoke(set, new object[] { ids }); var get = type.GetMethod("GetCellData", Any); var infos = (System.Collections.IDictionary)type.GetField("scenarios", Any).GetValue(set); string said = "";
            foreach (var name in set.lightingScenarios)
            {
                var info = infos[name]; var file = info.GetType().GetField("cellDataAsset", Any).GetValue(info); string path = (string)file.GetType().GetMethod("GetAssetPath", Any).Invoke(file, null); var starts = (System.Collections.IDictionary)file.GetType().GetProperty("streamableCellDescs", Any).GetValue(file); var bytes = System.IO.File.ReadAllBytes(path); var dots = new Dictionary<Vector3Int, Dot>();
                float Part(int at) => bytes[at] / 255f - 0.5f; ushort Half(int at) => (ushort)(bytes[at] | bytes[at + 1] << 8); void Put(int at, float v) { var h = Mathf.FloatToHalf(v); bytes[at] = (byte)h; bytes[at + 1] = (byte)(h >> 8); } byte Pack(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt((v + 0.5f) * 255), 0, 255);
                foreach (var id in ids)
                {
                    var d = get.Invoke(set, new object[] { id }); if (d == null) continue; var states = (System.Collections.IDictionary)d.GetType().GetField("scenarios", Any).GetValue(d); if (!states.Contains(name)) continue;
                    var pos = (NativeArray<Vector3>)d.GetType().GetProperty("probePositions", Any).GetValue(d); var bad = (NativeArray<float>)d.GetType().GetProperty("validity", Any).GetValue(d); var one = states[name]; int count = ((NativeArray<ushort>)one.GetType().GetField("shL0L1RxData", Any).GetValue(one)).Length / 4; var cell = starts[id]; int start = (int)cell.GetType().GetField("offset").GetValue(cell);
                    for (int i = 0; i < pos.Length && i < count; i++)
                    {
                        if (bad[i] > 0.2f) continue; var room = Map.At(pos[i]); if (room == null || room.open) continue; var key = Vector3Int.RoundToInt(pos[i]); if (dots.TryGetValue(key, out var dot)) { dot.places.Add((start, count, i)); continue; }
                        int a = start + i * 8, g = start + count * 8 + i * 4, b = start + count * 12 + i * 4; var c = new Vector3(Mathf.HalfToFloat(Half(a)), Mathf.HalfToFloat(Half(a + 2)), Mathf.HalfToFloat(Half(a + 4)));
                        dot = new Dot { room = room, all = c, r = new Vector3(Mathf.HalfToFloat(Half(a + 6)) - 0.5f, Part(g + 3), Part(b + 3)) * c.x, g = new Vector3(Part(g), Part(g + 1), Part(g + 2)) * c.y, b = new Vector3(Part(b), Part(b + 1), Part(b + 2)) * c.z }; dot.places.Add((start, count, i)); dots[key] = dot;
                    }
                }
                // The step to the next point is one meter close to things and three in the middle of a large empty room.
                IEnumerable<(Dot dot, float weight)> Around(Vector3Int k, Room room) { foreach (int step in new[] { 1, 3 }) { bool any = false; for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if ((x != 0 || y != 0 || z != 0) && dots.TryGetValue(k + new Vector3Int(x, y, z) * step, out var n) && n.room == room) { any = true; yield return (n, (x == 0 ? 1 : 0.6f) * (z == 0 ? 1 : 0.6f) * (y == 0 ? 1 : 0.35f)); } if (any) yield break; } }
                float Noise() { float sum = 0; int n = 0; foreach (var (k, d) in dots) { if (d.odd) continue; float s = 0, w = 0; foreach (var (o, q) in Around(k, d.room)) if (!o.odd) { s += o.Lum * q; w += q; } if (w < 2 || s <= 0) continue; sum += Mathf.Abs(d.Lum / (s / w) - 1); n++; } return n == 0 ? 0 : sum / n; }
                int odd = 0; foreach (var (k, d) in dots.ToList()) { var near = Around(k, d.room).Select(o => o.dot.Lum).OrderBy(q => q).ToList(); if (near.Count >= 3 && d.Lum > 0.03f && d.Lum > near[near.Count * 4 / 5] * 3f) { d.odd = true; odd++; } }
                float before = Noise(); for (int round = 0; round < rounds; round++)
                {
                    var next = new Dictionary<Vector3Int, Dot>(); foreach (var (k, d) in dots)
                    {
                        float w = d.odd ? 0 : 1; var o = new Dot { room = d.room, all = d.all * w, r = d.r * w, g = d.g * w, b = d.b * w }; o.places.AddRange(d.places); foreach (var (n, q) in Around(k, d.room)) { if (n.odd) continue; w += q; o.all += n.all * q; o.r += n.r * q; o.g += n.g * q; o.b += n.b * q; }
                        if (w <= 0) { next[k] = d; continue; } o.all /= w; o.r /= w; o.g /= w; o.b /= w; next[k] = o;
                    }
                    dots = next;
                }
                foreach (var d in dots.Values) foreach (var (start, count, i) in d.places)
                {
                    int a = start + i * 8, g = start + count * 8 + i * 4, b = start + count * 12 + i * 4; Vector3 Over(Vector3 v, float c) => c > 1e-6f ? v / c : Vector3.zero; Vector3 r1 = Over(d.r, d.all.x), g1 = Over(d.g, d.all.y), b1 = Over(d.b, d.all.z);
                    Put(a, d.all.x); Put(a + 2, d.all.y); Put(a + 4, d.all.z); Put(a + 6, r1.x + 0.5f); bytes[g] = Pack(g1.x); bytes[g + 1] = Pack(g1.y); bytes[g + 2] = Pack(g1.z); bytes[g + 3] = Pack(r1.y); bytes[b] = Pack(b1.x); bytes[b + 1] = Pack(b1.y); bytes[b + 2] = Pack(b1.z); bytes[b + 3] = Pack(r1.z);
                }
                System.IO.File.WriteAllBytes(path, bytes); UnityEditor.AssetDatabase.ImportAsset(path, UnityEditor.ImportAssetOptions.ForceUpdate); said += name + ": " + dots.Count + " points in closed rooms, " + odd + " far too bright, uneven before " + (before * 100).ToString("0") + " %, after " + (Noise() * 100).ToString("0") + " %. ";
            }
            return said;
        }

        /// <summary>Every point of one room as rows of numbers,`]]);
ed('Editor/Factory.cs',[[`        /// <summary>-rooms Office,Break -state "Power on": the points`,`        /// <summary>Only evens out the bounced light that is there. Only once after a bake: every time makes it softer.</summary>
        public static void Smooth() { EditorSceneManager.OpenScene(ScenePath); Say(Calm.Smooth(AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"))); AssetDatabase.SaveAssets(); }

        /// <summary>-rooms Office,Break -state "Power on": the points`]]);
