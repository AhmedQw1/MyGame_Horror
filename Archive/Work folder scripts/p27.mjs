import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');const crlf=t.includes('\r\n');if(crlf)t=t.replace(/\r\n/g,'\n');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);t=t.replace(a,()=>b);fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t);};
rep('Furnish.cs','scale) + 0.012f;','scale) + 0.006f;');
rep('Furnish.cs','P("industrial_pastic_container", 11.2f, -4.4f, 5); Pile(11.2f, 0.36f, -4.4f, 3, 95, 0.36f);','P("industrial_pastic_container", 11.2f, -4.4f, 5); Pile(11.2f, 0.36f, -4.4f, 3, 95, 0.27f);');
rep('Furnish.cs',' Small("vintage_telephone_wall_clock", -16.6f, y + 0.5f, -8.7f, 0, 0.8f);',' Small("oil_tin", -16.65f, y + 0.5f, -8.7f, 70);'); rep('Furnish.cs','Pile(-16.6f, y + 0.95f, -8.71f, 2, 0, 0.3f);','Small("vintage_stapler", -16.6f, y + 0.95f, -8.71f, 90);');
rep('Outside.cs','low + 0.03f)','low + 0.012f)');
let f=R+'Check.cs',t=fs.readFileSync(f,'utf8');t=t.replace(/"cardboard_box_01", \([\d.]+f/,'"cardboard_box_01", (0.25f').replace(/"clipboard", \([\d.]+f/,'"clipboard", (0.02f');fs.writeFileSync(f,t);
rep('Peek.cs','        public static void Seams()',`        public static void Hot()
        {
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
            EditorSceneManager.OpenScene(Factory.ScenePath); var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Bounce t:ProbeVolumeBakingSet")[0])); var sb = new System.Text.StringBuilder();
            var cells = ((System.Collections.IDictionary)typeof(ProbeReferenceVolume).GetField("m_Cells", all) == null ? null : null);
            var dict = (System.Collections.IDictionary)typeof(ProbeReferenceVolume).GetField("m_Cells", all).GetValue(ProbeReferenceVolume.instance); var ids = new List<int>(); foreach (var k in dict.Keys) ids.Add((int)k);
            Debug.Log("[MonsterSuit] cells " + ids.Count + " resolved " + typeof(ProbeVolumeBakingSet).GetMethod("ResolveCellData", all).Invoke(set, new object[] { ids })); var got = typeof(ProbeVolumeBakingSet).GetMethod("GetCellData", all);
            foreach (var name in new[] { "Power off", "Power on" })
            {
                var at = new List<Vector3>(); var lit = new List<float>();
                foreach (var id in ids) { var d = got.Invoke(set, new object[] { id }); var pos = (Unity.Collections.NativeArray<Vector3>)d.GetType().GetProperty("probePositions", all).GetValue(d); var sc = (System.Collections.IDictionary)d.GetType().GetField("scenarios", all).GetValue(d); if (!sc.Contains(name)) { sb.AppendLine("no " + name); continue; } var per = sc[name]; var sh = (Unity.Collections.NativeArray<ushort>)per.GetType().GetField("shL0L1RxData", all).GetValue(per); for (int i = 0; i < pos.Length && i * 4 + 2 < sh.Length; i++) { at.Add(pos[i]); lit.Add(Mathf.HalfToFloat(sh[i * 4]) * 0.3f + Mathf.HalfToFloat(sh[i * 4 + 1]) * 0.6f + Mathf.HalfToFloat(sh[i * 4 + 2]) * 0.1f); } }
                var grid = new Dictionary<Vector3Int, List<int>>(); for (int i = 0; i < at.Count; i++) { var c = Vector3Int.FloorToInt(at[i] / 1.6f); if (!grid.TryGetValue(c, out var l)) grid[c] = l = new List<int>(); l.Add(i); }
                sb.AppendLine(name + " probes " + at.Count + " mean " + lit.Average()); var seen = new HashSet<Vector3Int>();
                for (int i = 0; i < at.Count; i++) { if (lit[i] < 0.12f) continue; var near = new List<float>(); var c = Vector3Int.FloorToInt(at[i] / 1.6f); for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if (grid.TryGetValue(c + new Vector3Int(x, y, z), out var l)) foreach (var j in l) { float dd = (at[j] - at[i]).magnitude; if (dd > 0.05f && dd < 1.6f) near.Add(lit[j]); } if (near.Count < 3) continue; near.Sort(); float high = near[near.Count * 4 / 5]; if (lit[i] > high * 3f && seen.Add(Vector3Int.RoundToInt(at[i] * 10))) sb.AppendLine("hot " + N(at[i]) + " " + lit[i].ToString("0.00") + " around " + high.ToString("0.00")); }
            }
            File.WriteAllText(System.Environment.GetCommandLineArgs().SkipWhile(a => a != "-out").Skip(1).First(), sb.ToString());
        }
        public static void Seams()`);
let q=fs.readFileSync(R+'Peek.cs','utf8');q=q.replace(/ *var cells = .*\n/,'');fs.writeFileSync(R+'Peek.cs',q);
