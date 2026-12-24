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

        /// <summary>Marks the points in the open scene. Returns how many are new.</summary>
        public static int Mark(ProbeVolumeBakingSet set)
        {
            var home = GameObject.Find("Calm light"); if (home == null) home = new GameObject("Calm light"); int count = 0;
            foreach (var p in Find(set)) { if (home.transform.Cast<Transform>().Any(t => (t.position - p).sqrMagnitude < 0.01f)) continue; var v = new GameObject("Point").AddComponent<ProbeAdjustmentVolume>(); v.transform.SetParent(home.transform); v.transform.position = p; v.shape = ProbeAdjustmentVolume.Shape.Sphere; v.radius = 0.3f; v.mode = ProbeAdjustmentVolume.Mode.InvalidateProbes; count++; }
            return count;
        }
    }
}
