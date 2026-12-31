using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
namespace MonsterSuit.EditorTools
{
    public static class Peek
    {
        static string N(Vector3 p) => p.ToString("0.00");
        public static void Who()
        {
            EditorSceneManager.OpenScene(Factory.ScenePath); for (float d = 180; d < 340; d += 10) Debug.Log("[MonsterSuit] road " + d + " " + Road.At(900 - d, out _)); var side = new GameObject("x").transform; Art.Fresh(); Art.pieces = new List<Art.Piece>(); Art.level = side; Shell.lamps = Art.Body("Lamps", side); Shell.Build(); Furnish.Build(); var rec = Art.pieces; Art.pieces = null; var sb = new System.Text.StringBuilder();
            foreach (var p in rec) if (p.box.center.y > 3.6f && p.box.center.y < 5.2f && p.box.center.x > 13 && p.box.center.x < 21 && p.box.center.z < -9 && p.box.center.z > -17) sb.AppendLine("boiler " + p.name + " " + N(p.box.center) + " " + N(p.box.size));
            foreach (var p in rec.Where(p => p.name.StartsWith("drawer_cabinet")).Take(1)) { sb.AppendLine("cabinet " + N(p.box.min) + N(p.box.max)); foreach (var g in p.v.GroupBy(v => Mathf.RoundToInt((v.y - p.box.min.y) / 0.08f)).OrderBy(g => g.Key)) sb.AppendLine("  y " + g.Key * 0.08f + " n " + g.Count() + " x " + g.Min(v => v.x) + ".." + g.Max(v => v.x) + " z " + g.Min(v => v.z) + ".." + g.Max(v => v.z)); }
            foreach (var p in rec.Where(p => p.name.StartsWith("desk_lamp"))) { sb.AppendLine("lamp " + N(p.box.min) + N(p.box.max)); foreach (var g in p.v.GroupBy(v => Mathf.RoundToInt((v.y - p.box.min.y) / 0.06f)).OrderBy(g => g.Key)) sb.AppendLine("  y " + (p.box.min.y + g.Key * 0.06f) + " n " + g.Count() + " x " + g.Min(v => v.x) + ".." + g.Max(v => v.x) + " z " + g.Min(v => v.z) + ".." + g.Max(v => v.z)); }
            foreach (var p in rec.Where(p => p.name.StartsWith("Wet_")).Take(3)) { float t = p.box.max.y; var top = p.v.Where(v => v.y > t - 0.03f).ToList(); sb.AppendLine(p.name + " top z " + top.Min(v => v.z) + ".." + top.Max(v => v.z) + " x " + top.Min(v => v.x) + ".." + top.Max(v => v.x) + " box " + N(p.box.center)); }
            foreach (var p in rec.Where(p => p.name.StartsWith("hanging_picture_frame_02"))) sb.AppendLine("frame z " + p.box.min.z + ".." + p.box.max.z + " middle " + string.Join(",", p.v.Where(v => Mathf.Abs(v.x - p.box.center.x) < 0.41f && Mathf.Abs(v.y - p.box.center.y) < 0.25f).Select(v => v.z.ToString("0.000")).Distinct().Take(6)));
            { var c = new Vector3(16.5f, 4.4f, -13.5f); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include)) if (!r.transform.IsChildOf(side) && r.bounds.size.magnitude < 12 && r.bounds.Intersects(new Bounds(c, new Vector3(3, 1.2f, 3)))) sb.AppendLine("near " + r.transform.parent?.name + "/" + r.name + " on " + r.gameObject.activeInHierarchy + N(r.bounds.center) + N(r.bounds.size) + " " + r.sharedMaterial?.name); foreach (var r in Object.FindObjectsByType<UnityEngine.Rendering.Universal.DecalProjector>(FindObjectsInactive.Include)) if ((r.transform.position - c).magnitude < 3) sb.AppendLine("decal " + r.name + N(r.transform.position)); } File.WriteAllText(System.Environment.GetCommandLineArgs().SkipWhile(a => a != "-out").Skip(1).First(), sb.ToString());
        }
        public static void Hot()
        {
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
            EditorSceneManager.OpenScene(Factory.ScenePath); var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Bounce t:ProbeVolumeBakingSet")[0])); var sb = new System.Text.StringBuilder();
            var dict = (System.Collections.IDictionary)typeof(ProbeVolumeBakingSet).GetField("cellDescs", all).GetValue(set); var ids = new List<int>(); foreach (var k in dict.Keys) ids.Add((int)k);
            Debug.Log("[MonsterSuit] cells " + ids.Count + " resolved " + typeof(ProbeVolumeBakingSet).GetMethod("ResolveCellData", all).Invoke(set, new object[] { ids })); var got = typeof(ProbeVolumeBakingSet).GetMethod("GetCellData", all);
            foreach (var name in new[] { "Power off", "Power on" })
            {
                var at = new List<Vector3>(); var lit = new List<float>();
                foreach (var id in ids) { var d = got.Invoke(set, new object[] { id }); var pos = (Unity.Collections.NativeArray<Vector3>)d.GetType().GetProperty("probePositions", all).GetValue(d); var sc = (System.Collections.IDictionary)d.GetType().GetField("scenarios", all).GetValue(d); if (!sc.Contains(name)) { sb.AppendLine("no " + name); continue; } var per = sc[name]; var sh = (Unity.Collections.NativeArray<ushort>)per.GetType().GetField("shL0L1RxData", all).GetValue(per); for (int i = 0; i < pos.Length && i * 4 + 2 < sh.Length; i++) { at.Add(pos[i]); lit.Add(Mathf.HalfToFloat(sh[i * 4]) * 0.3f + Mathf.HalfToFloat(sh[i * 4 + 1]) * 0.6f + Mathf.HalfToFloat(sh[i * 4 + 2]) * 0.1f); } }
                var grid = new Dictionary<Vector3Int, List<int>>(); for (int i = 0; i < at.Count; i++) { var c = Vector3Int.FloorToInt(at[i] / 1.6f); if (!grid.TryGetValue(c, out var l)) grid[c] = l = new List<int>(); l.Add(i); }
                foreach (var (bx, mn, mx) in new[] { ("boiler", new Vector3(20, 3, -10), new Vector3(26, 6, -4)), ("fit", new Vector3(5, 2, 8.5f), new Vector3(9, 5, 11)), ("curtain", new Vector3(-1, 0, 16), new Vector3(4, 4, 20)), ("break", new Vector3(-22, 2, -7), new Vector3(-17, 4, -2)) }) for (int i = 0; i < at.Count; i++) if (at[i].x >= mn.x && at[i].y >= mn.y && at[i].z >= mn.z && at[i].x <= mx.x && at[i].y <= mx.y && at[i].z <= mx.z) sb.AppendLine(bx + " " + at[i].x + " " + at[i].y + " " + at[i].z + " " + lit[i].ToString("0.000")); sb.AppendLine(name + " probes " + at.Count + " mean " + lit.Average()); var seen = new HashSet<Vector3Int>();
                for (int i = 0; i < at.Count; i++) { if (lit[i] < 0.12f) continue; var near = new List<float>(); var c = Vector3Int.FloorToInt(at[i] / 1.6f); for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if (grid.TryGetValue(c + new Vector3Int(x, y, z), out var l)) foreach (var j in l) { float dd = (at[j] - at[i]).magnitude; if (dd > 0.05f && dd < 1.6f) near.Add(lit[j]); } if (near.Count < 3) continue; near.Sort(); float high = near[near.Count * 4 / 5]; if (lit[i] > high * 3f && seen.Add(Vector3Int.RoundToInt(at[i] * 10))) sb.AppendLine("hot " + N(at[i]) + " " + lit[i].ToString("0.00") + " around " + high.ToString("0.00")); }
            }
            File.WriteAllText(System.Environment.GetCommandLineArgs().SkipWhile(a => a != "-out").Skip(1).First(), sb.ToString());
        }
        public static void Seams()
        {
            EditorSceneManager.OpenScene(Factory.ScenePath); QualitySettings.SetQualityLevel(System.Array.IndexOf(QualitySettings.names, Setup.names[2]), true); var book = Object.FindAnyObjectByType<LookBook>(); book.GetComponent<Volume>().sharedProfile = book.profiles[2]; typeof(Factory).GetMethod("Power", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, new object[] { true }); ProbeReferenceVolume.instance.lightingScenario = "Power on";
            var a = System.Environment.GetCommandLineArgs(); string dir = a[System.Array.IndexOf(a, "-shotdir") + 1]; Directory.CreateDirectory(dir); var cam = Camera.main; var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32); var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false); cam.targetTexture = rt;
            var v = new GameObject("try").AddComponent<Volume>(); v.isGlobal = true; v.priority = 99; var prof = ScriptableObject.CreateInstance<VolumeProfile>(); v.sharedProfile = prof; var o = prof.Add<ProbeVolumesOptions>();
            foreach (var mode in new[] { "as_is" })
            {
                foreach (var p in o.parameters) p.overrideState = false; if (mode == "none") o.leakReductionMode.Override(APVLeakReductionMode.None); if (mode == "quality") o.leakReductionMode.Override(APVLeakReductionMode.Quality); if (mode == "nolight") o.intensityMultiplier.Override(0f); if (mode == "novirtual") { o.normalBias.Override(0.3f); o.viewBias.Override(0.3f); }
                foreach (var q in a[System.Array.IndexOf(a, "-look") + 1].Split(';').Select(q => q.Split(','))) { float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture); cam.transform.SetPositionAndRotation(new Vector3(F(q[1]), F(q[2]), F(q[3])), Quaternion.Euler(F(q[4]), F(q[5]), 0)); for (int i = 0; i < 10; i++) cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply(); File.WriteAllBytes(dir + "/" + q[0] + "_" + mode + ".jpg", tex.EncodeToJPG(90)); }
            }
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) if (l.enabled) Debug.Log("[MonsterSuit] light " + l.transform.parent?.name + " " + l.type + " " + l.transform.position + " " + l.intensity + " range " + l.range);
        }
    }
}
