using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Bounced light is stored in a grid of points. A point that happens to sit right beside a lamp is many times brighter than all points around it,
    /// and paints a bright square with hard edges on the next wall or ceiling. This finds such points and marks them, so the next bake fills them from their neighbours.
    /// </summary>
    public static class Calm
    {
        const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

        public static List<Vector3> Find(ProbeVolumeBakingSet set)
        {
            var found = new List<Vector3>(); var descs = (System.Collections.IDictionary)typeof(ProbeVolumeBakingSet).GetField("cellDescs", Any).GetValue(set); var ids = descs.Keys.Cast<int>().ToList(); if (ids.Count == 0) return found;
            typeof(ProbeVolumeBakingSet).GetMethod("ResolveCellData", Any).Invoke(set, new object[] { ids }); var get = typeof(ProbeVolumeBakingSet).GetMethod("GetCellData", Any);
            foreach (var name in set.lightingScenarios)
            {
                var at = new List<Vector3>(); var lit = new List<float>();
                foreach (var id in ids)
                {
                    var d = get.Invoke(set, new object[] { id }); if (d == null) continue; var all = (System.Collections.IDictionary)d.GetType().GetField("scenarios", Any).GetValue(d); if (!all.Contains(name)) continue;
                    var pos = (NativeArray<Vector3>)d.GetType().GetProperty("probePositions", Any).GetValue(d); var one = all[name]; var sh = (NativeArray<ushort>)one.GetType().GetField("shL0L1RxData", Any).GetValue(one);
                    for (int i = 0; i < pos.Length && i * 4 + 2 < sh.Length; i++) { at.Add(pos[i]); lit.Add(Mathf.HalfToFloat(sh[i * 4]) * 0.3f + Mathf.HalfToFloat(sh[i * 4 + 1]) * 0.6f + Mathf.HalfToFloat(sh[i * 4 + 2]) * 0.1f); }
                }
                const float reach = 1.6f; var grid = new Dictionary<Vector3Int, List<int>>(); for (int i = 0; i < at.Count; i++) { var c = Vector3Int.FloorToInt(at[i] / reach); if (!grid.TryGetValue(c, out var l)) grid[c] = l = new List<int>(); l.Add(i); }
                for (int i = 0; i < at.Count; i++)
                {
                    if (lit[i] < 0.12f) continue; var near = new List<float>(); var c = Vector3Int.FloorToInt(at[i] / reach);
                    for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if (grid.TryGetValue(c + new Vector3Int(x, y, z), out var l)) foreach (var j in l) { float d = (at[j] - at[i]).magnitude; if (d > 0.05f && d < reach) near.Add(lit[j]); }
                    if (near.Count < 3) continue; near.Sort(); if (lit[i] > near[near.Count * 4 / 5] * 3f && !found.Any(f => (f - at[i]).sqrMagnitude < 0.01f)) found.Add(at[i]);
                }
            }
            return found;
        }

        /// <summary>One line for every room: how bright the bounced light is there with the power off and on. The middle of all points, and the darkest and brightest tenth.</summary>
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

        class Dot { public Map.Room room; public Vector3 all, r, g, b; public bool odd; public readonly List<(int start, int count, int index)> places = new(); public float Lum => all.x * 0.3f + all.y * 0.6f + all.z * 0.1f; }

        /// <summary>
        /// A point of light is worked out with a limited number of rays, so two points side by side under the same ceiling could differ four times over. That painted blotches on every ceiling.
        /// This mixes every point in a closed room with the points around it in the same room. A point far brighter than all its neighbours (it sits inside a lamp) is filled from them. The result goes back into the files of the bake.
        /// </summary>
        public static string Smooth(ProbeVolumeBakingSet set, int rounds = 2)
        {
            var type = typeof(ProbeVolumeBakingSet); var descs = (System.Collections.IDictionary)type.GetField("cellDescs", Any).GetValue(set); var ids = descs.Keys.Cast<int>().ToList(); type.GetMethod("ResolveCellData", Any).Invoke(set, new object[] { ids }); var get = type.GetMethod("GetCellData", Any); var infos = (System.Collections.IDictionary)type.GetField("scenarios", Any).GetValue(set); string said = "";
            foreach (var name in set.lightingScenarios)
            {
                var info = infos[name]; var file = info.GetType().GetField("cellDataAsset", Any).GetValue(info); string path = (string)file.GetType().GetMethod("GetAssetPath", Any).Invoke(file, null); var starts = (System.Collections.IDictionary)file.GetType().GetProperty("streamableCellDescs", Any).GetValue(file); var bytes = System.IO.File.ReadAllBytes(path); var dots = new Dictionary<Vector3Int, Dot>(); int broken = 0;
                float Part(int at) => bytes[at] / 255f - 0.5f; ushort Half(int at) => (ushort)(bytes[at] | bytes[at + 1] << 8); void Put(int at, float v) { var h = Mathf.FloatToHalf(v); bytes[at] = (byte)h; bytes[at + 1] = (byte)(h >> 8); } byte Pack(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt((v + 0.5f) * 255), 0, 255);
                foreach (var id in ids)
                {
                    var d = get.Invoke(set, new object[] { id }); if (d == null) continue; var states = (System.Collections.IDictionary)d.GetType().GetField("scenarios", Any).GetValue(d); if (!states.Contains(name)) continue;
                    var pos = (NativeArray<Vector3>)d.GetType().GetProperty("probePositions", Any).GetValue(d); var bad = (NativeArray<float>)d.GetType().GetProperty("validity", Any).GetValue(d); var one = states[name]; int count = ((NativeArray<ushort>)one.GetType().GetField("shL0L1RxData", Any).GetValue(one)).Length / 4; var cell = starts[id]; int start = (int)cell.GetType().GetField("offset").GetValue(cell);
                    for (int i = 0; i < pos.Length && i < count; i++)
                    {
                        if (bad[i] > 0.2f) continue; var room = Map.At(pos[i]); if (room == null || room.open) continue; var key = Vector3Int.RoundToInt(pos[i]); if (dots.TryGetValue(key, out var dot)) { dot.places.Add((start, count, i)); continue; }
                        int a = start + i * 8, g = start + count * 8 + i * 4, b = start + count * 12 + i * 4; var c = new Vector3(Mathf.HalfToFloat(Half(a)), Mathf.HalfToFloat(Half(a + 2)), Mathf.HalfToFloat(Half(a + 4))); if (!(c.x >= 0 && c.y >= 0 && c.z >= 0 && c.x < 50 && c.y < 50 && c.z < 50)) { broken++; continue; }
                        dot = new Dot { room = room, all = c, r = new Vector3(Mathf.HalfToFloat(Half(a + 6)) - 0.5f, Part(g + 3), Part(b + 3)) * c.x, g = new Vector3(Part(g), Part(g + 1), Part(g + 2)) * c.y, b = new Vector3(Part(b), Part(b + 1), Part(b + 2)) * c.z }; dot.places.Add((start, count, i)); dots[key] = dot;
                    }
                }
                // The step to the next point is one meter close to things and three in the middle of a large empty room.
                IEnumerable<(Dot dot, float weight)> Around(Vector3Int k, Map.Room room) { foreach (int step in new[] { 1, 3 }) { bool any = false; for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) if ((x != 0 || y != 0 || z != 0) && dots.TryGetValue(k + new Vector3Int(x, y, z) * step, out var n) && n.room == room) { any = true; yield return (n, (x == 0 ? 1 : 0.6f) * (z == 0 ? 1 : 0.6f) * (y == 0 ? 1 : 0.35f)); } if (any) yield break; } }
                float Noise() { float sum = 0; int n = 0; foreach (var (k, d) in dots) { if (d.odd) continue; float s = 0, w = 0; foreach (var (o, q) in Around(k, d.room)) if (!o.odd) { s += o.Lum * q; w += q; } if (w < 2 || s <= 0) continue; sum += Mathf.Abs(d.Lum / (s / w) - 1); n++; } return n == 0 ? 0 : sum / n; }
                // Which rooms are uneven, and where the single bright points are, so that nobody has to search for them.
                string Rooms() => string.Join(", ", dots.GroupBy(q => q.Value.room.name).Select(g => { float sum = 0; int n = 0; foreach (var (k, d) in g) { if (d.odd) continue; float s = 0, w = 0; foreach (var (o, q) in Around(k, d.room)) if (!o.odd) { s += o.Lum * q; w += q; } if (w < 2 || s <= 0) continue; sum += Mathf.Abs(d.Lum / (s / w) - 1); n++; } return (g.Key, v: n == 0 ? 0 : sum / n); }).OrderByDescending(q => q.v).Take(6).Select(q => q.Key + " " + (q.v * 100).ToString("0")));
                var peaks = new List<(float how, string text)>(); int odd = 0; foreach (var (k, d) in dots.ToList()) { var near = Around(k, d.room).Select(o => o.dot.Lum).OrderBy(q => q).ToList(); if (near.Count >= 3 && d.Lum > 0.03f && d.Lum > near[near.Count * 4 / 5] * 3f) { d.odd = true; odd++; peaks.Add((d.Lum / Mathf.Max(near[near.Count * 4 / 5], 1e-4f), d.room.name + " " + k + " " + (d.Lum / Mathf.Max(near[near.Count * 4 / 5], 1e-4f)).ToString("0") + "x")); } }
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
                if (peaks.Count > 0) said += "Single bright points: " + string.Join("; ", peaks.OrderByDescending(q => q.how).Take(12).Select(q => q.text)) + ". "; if (broken > 0) { said += "BROKEN NUMBERS: " + broken + ". "; Debug.LogError("[MonsterSuit] LIGHT: " + broken + " points of " + name + " hold numbers that cannot be light"); } said += "Most uneven rooms: " + Rooms() + ". "; if (rounds > 0) { System.IO.File.WriteAllBytes(path, bytes); UnityEditor.AssetDatabase.ImportAsset(path, UnityEditor.ImportAssetOptions.ForceUpdate); } said += name + ": " + dots.Count + " points in closed rooms, " + odd + " far too bright, uneven before " + (before * 100).ToString("0") + " %, after " + (Noise() * 100).ToString("0") + " %. ";
            }
            return said;
        }

        /// <summary>Every point of one room as rows of numbers, one table for each height: light times 1000, and in front of it how far from good the point is (0 good, 9 inside a wall).</summary>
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

        /// <summary>Marks the points in the open scene. Returns how many are new.</summary>
        public static int Mark(ProbeVolumeBakingSet set)
        {
            var home = GameObject.Find("Calm light"); if (home == null) home = new GameObject("Calm light"); int count = 0;
            foreach (var p in Find(set)) { if (home.transform.Cast<Transform>().Any(t => (t.position - p).sqrMagnitude < 0.01f)) continue; var v = new GameObject("Point").AddComponent<ProbeAdjustmentVolume>(); v.transform.SetParent(home.transform); v.transform.position = p; v.shape = ProbeAdjustmentVolume.Shape.Sphere; v.radius = 0.3f; v.mode = ProbeAdjustmentVolume.Mode.InvalidateProbes; count++; }
            return count;
        }
    }
}
