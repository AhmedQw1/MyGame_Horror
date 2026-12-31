// how much bounced light every room really has, read from the baked points
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a)=>{let t=fs.readFileSync(R+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Calm.cs',[[`        /// <summary>Marks the points in the open scene. Returns how many are new.</summary>`,`        /// <summary>One line for every room: how bright the bounced light is there with the power off and on. The middle of all points, and the darkest and brightest tenth.</summary>
        public static List<string> Rooms(ProbeVolumeBakingSet set)
        {
            var lines = new List<string>(); var descs = (System.Collections.IDictionary)typeof(ProbeVolumeBakingSet).GetField("cellDescs", Any).GetValue(set); var ids = descs.Keys.Cast<int>().ToList(); typeof(ProbeVolumeBakingSet).GetMethod("ResolveCellData", Any).Invoke(set, new object[] { ids }); var get = typeof(ProbeVolumeBakingSet).GetMethod("GetCellData", Any);
            var lit = new Dictionary<(string, string), List<Vector3>>(); int points = 0;
            foreach (var name in set.lightingScenarios) foreach (var id in ids)
            {
                var d = get.Invoke(set, new object[] { id }); if (d == null) continue; var all = (System.Collections.IDictionary)d.GetType().GetField("scenarios", Any).GetValue(d); if (!all.Contains(name)) continue;
                var pos = (NativeArray<Vector3>)d.GetType().GetProperty("probePositions", Any).GetValue(d); var one = all[name]; var sh = (NativeArray<ushort>)one.GetType().GetField("shL0L1RxData", Any).GetValue(one);
                for (int i = 0; i < pos.Length && i * 4 + 2 < sh.Length; i++) { points++; var r = Map.At(pos[i]); if (r == null) continue; var key = (r.name, name); if (!lit.TryGetValue(key, out var l)) lit[key] = l = new List<Vector3>(); l.Add(new Vector3(Mathf.HalfToFloat(sh[i * 4]), Mathf.HalfToFloat(sh[i * 4 + 1]), Mathf.HalfToFloat(sh[i * 4 + 2]))); }
            }
            lines.Add("cells " + ids.Count + ", points " + points); float Lum(Vector3 c) => c.x * 0.3f + c.y * 0.6f + c.z * 0.1f;
            foreach (var r in Map.rooms) { string s = r.name.PadRight(10); foreach (var name in set.lightingScenarios) { if (!lit.TryGetValue((r.name, name), out var l)) { s += "| " + name + ": none ".PadRight(40); continue; } l.Sort((a, b) => Lum(a).CompareTo(Lum(b))); var mid = l[l.Count / 2]; s += "| " + (name + " " + l.Count + " points, middle " + Lum(mid).ToString("0.000") + " (" + (mid.x / Mathf.Max(Lum(mid), 1e-4f)).ToString("0.0") + " " + (mid.y / Mathf.Max(Lum(mid), 1e-4f)).ToString("0.0") + " " + (mid.z / Mathf.Max(Lum(mid), 1e-4f)).ToString("0.0") + ") from " + Lum(l[l.Count / 10]).ToString("0.000") + " to " + Lum(l[l.Count * 9 / 10]).ToString("0.000")).PadRight(74); } lines.Add(s); }
            return lines;
        }

        /// <summary>Marks the points in the open scene. Returns how many are new.</summary>`]]);
ed('Editor/Factory.cs',[[`        static void Probes()
        {`,`        /// <summary>Writes down how much bounced light every room has.</summary>
        public static void Measure()
        {
            EditorSceneManager.OpenScene(ScenePath); var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"); foreach (var l in Calm.Rooms(set)) Debug.Log("[MonsterSuit] BOUNCE " + l);
        }

        static void Probes()
        {`]]);
