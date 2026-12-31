import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Calm.cs',[[`        /// <summary>Marks the points in the open scene.`,`        /// <summary>Every point of one room as rows of numbers, one table for each height: light times 1000, and in front of it how far from good the point is (0 good, 9 inside a wall).</summary>
        public static List<string> Table(ProbeVolumeBakingSet set, string room, string state)
        {
            var lines = new List<string>(); var r = Map.Get(room); var descs = (System.Collections.IDictionary)typeof(ProbeVolumeBakingSet).GetField("cellDescs", Any).GetValue(set); var ids = descs.Keys.Cast<int>().ToList(); typeof(ProbeVolumeBakingSet).GetMethod("ResolveCellData", Any).Invoke(set, new object[] { ids }); var get = typeof(ProbeVolumeBakingSet).GetMethod("GetCellData", Any); var all = new Dictionary<Vector3, (Vector3 c, float bad)>();
            foreach (var id in ids)
            {
                var d = get.Invoke(set, new object[] { id }); if (d == null) continue; var sc = (System.Collections.IDictionary)d.GetType().GetField("scenarios", Any).GetValue(d); if (!sc.Contains(state)) continue; var pos = (NativeArray<Vector3>)d.GetType().GetProperty("probePositions", Any).GetValue(d); var one = sc[state]; var sh = (NativeArray<ushort>)one.GetType().GetField("shL0L1RxData", Any).GetValue(one); var vp = d.GetType().GetProperty("validity", Any); var bad = vp != null ? (NativeArray<float>)vp.GetValue(d) : default;
                for (int i = 0; i < pos.Length && i * 4 + 2 < sh.Length; i++) { var p = pos[i]; if (p.x < r.x0 - 0.8f || p.x > r.x1 + 0.8f || p.z < r.z0 - 0.8f || p.z > r.z1 + 0.8f || p.y < r.y - 1.1f || p.y > r.y + r.h + 1.1f) continue; all[new Vector3(Mathf.Round(p.x * 50) / 50, Mathf.Round(p.y * 50) / 50, Mathf.Round(p.z * 50) / 50)] = (new Vector3(Mathf.HalfToFloat(sh[i * 4]), Mathf.HalfToFloat(sh[i * 4 + 1]), Mathf.HalfToFloat(sh[i * 4 + 2])), bad.IsCreated && i < bad.Length ? bad[i] : -1); }
            }
            foreach (var y in all.Keys.Select(k => k.y).Distinct().OrderBy(q => q))
            {
                var level = all.Where(k => k.Key.y == y).ToList(); var xs = level.Select(k => k.Key.x).Distinct().OrderBy(q => q).ToList(); lines.Add(room + " " + state + " y " + y.ToString("0.00") + "   x " + string.Join(" ", xs.Select(x => x.ToString("0.0").PadLeft(6))));
                foreach (var z in level.Select(k => k.Key.z).Distinct().OrderBy(q => q)) lines.Add("   z " + z.ToString("0.0").PadLeft(6) + "      " + string.Join(" ", xs.Select(x => all.TryGetValue(new Vector3(x, y, z), out var c) ? ((c.bad < 0 ? "?" : Mathf.Clamp((int)(c.bad * 10), 0, 9).ToString()) + ":" + ((c.c.x * 0.3f + c.c.y * 0.6f + c.c.z * 0.1f) * 1000).ToString("0")).PadLeft(6) : "     .")));
            }
            return lines;
        }

        /// <summary>Marks the points in the open scene.`]]);
ed('Editor/Factory.cs',[[`        /// <summary>Writes down how much bounced light every room has.</summary>`,`        /// <summary>-rooms Office,Break -state "Power on": the points of light of these rooms as tables.</summary>
        public static void Table() { var a = System.Environment.GetCommandLineArgs().ToList(); string Of(string k, string d) { int i = a.IndexOf(k); return i >= 0 ? a[i + 1] : d; } EditorSceneManager.OpenScene(ScenePath); var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"); foreach (var r in Of("-rooms", "Office").Split(',')) File.WriteAllLines(Of("-to", "Library") + "/Light of " + r + ".txt", Calm.Table(set, r, Of("-state", PowerOn))); }

        /// <summary>Writes down how much bounced light every room has.</summary>`]]);
