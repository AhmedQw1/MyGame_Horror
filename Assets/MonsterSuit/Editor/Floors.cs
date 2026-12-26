using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Writes down what every quarter of a meter of the map is made of, so that steps sound like the floor. On the way it compares the floor one sees with the floor one stands on.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Floors
    {
        const int See = 6;
        static readonly (Floor.Kind kind, Regex what)[] looks =
        {
            (Floor.Kind.Soft, new Regex("^(carpet|cloth|felt|fur |hessian|leather|foam|Foam_|merry|Merry|Mascot|Suit|Sheet|throw_pillows|paper|cement_bag|trashbag|rope|soot)")),
            (Floor.Kind.Tile, new Regex("^(floor tiles|floor wash|tile|wall tile|wall square|dye )")),
            (Floor.Kind.Metal, new Regex("^(floor grid|floor plate|iron|rust|steel|girder|yellow|redpaint|hazard|pipe|vat|shutter|strip|band |rail|chrome|brass|panel|black|whitepaint|wall sheet|wall corrugated|Container|Van|metal_|barrel|Barrel|industrial_|hand_truck|propane|portable_|old_military|utility_|modular_|washing|tool|power_|steel_)")),
            (Floor.Kind.Wood, new Regex("^(floor wood|wood|bench|board|ply|pole|wall wood|wall ply|sign |Float_|Shelf|Table|table|chair|Chair|dining|painted_wooden|folding_wooden|school|desk|cabinet|drawer|sofa|ladder)")),
        };
        public static Floor.Kind Of(string look) { foreach (var (kind, what) in looks) if (what.IsMatch(look)) return kind; return Floor.Kind.Stone; }

        /// <summary>Found takes a kind and a line, like the check does.</summary>
        public static void Run(GameObject[] roots, System.Action<string> head, System.Action<string, string> found)
        {
            // What one stands on, before anything is added.
            int n = Floor.Wide * Floor.Deep * Floor.Layers; var stand = new float[n]; var see = new float[n]; var room = new Map.Room[n]; for (int i = 0; i < n; i++) stand[i] = see[i] = float.NaN; var hits = new RaycastHit[64]; var spot = new Vector3[n]; var under = new string[n];
            for (int l = 0; l < Floor.Layers; l++) for (int z = 0; z < Floor.Deep; z++) for (int x = 0; x < Floor.Wide; x++)
            {
                int i = (l * Floor.Deep + z) * Floor.Wide + x; var p = new Vector3(Floor.X0 + (x + 0.5f) * Floor.Cell, Floor.From(l), Floor.Z0 + (z + 0.5f) * Floor.Cell); var r = Map.At(p); if (l != 1 && (r == null || r.open)) continue; if (l == 1 && r == null && (p.z < -21 && p.x > 7 || p.z < -36)) continue; room[i] = r; spot[i] = p;
                int c = Physics.RaycastNonAlloc(p + Vector3.up * 0.6f, Vector3.down, hits, 5f, ~(1 << See), QueryTriggerInteraction.Ignore); float top = float.NaN; float level = r != null ? r.y : 0; for (int k = 0; k < c; k++) { float y = hits[k].point.y; if (hits[k].normal.y < 0.4f || y > level + (r == null || r.open ? 1.9f : 0.24f)) continue; if (float.IsNaN(top) || y > top) { top = y; under[i] = hits[k].collider.name; } } stand[i] = top;
            }
            // What one sees: the drawn map, one material for each piece.
            var holder = new GameObject("Floors").transform; var look = new Dictionary<Collider, string>();
            foreach (var root in roots) foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false))
            {
                bool level = root.name == "Level", ground = root.GetComponent<OpenAir>() != null && r.transform.parent != null; if (!level && !ground || !r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null || r.bounds.max.z < -37 || r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly || r.sharedMaterial == null || r.sharedMaterial.renderQueue > 2900) continue;
                var g = new GameObject(r.name); g.transform.SetParent(holder); g.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); g.transform.localScale = r.transform.lossyScale; g.layer = See; var m = g.AddComponent<MeshCollider>(); m.sharedMesh = f.sharedMesh; look[m] = r.sharedMaterial.name;
            }
            Physics.SyncTransforms(); var data = new byte[2 * n]; var count = new Dictionary<string, int[]>(); var wrong = new Dictionary<string, List<(float, Vector3)>>();
            for (int i = 0; i < n; i++)
            {
                if (spot[i] == default) continue; var p = spot[i]; var r = room[i]; bool air = r != null && Mathf.Abs(p.y - (r.y < -1.5f ? -2.4f : r.y < 2.6f ? 1.2f : 4.6f)) > 1f; /* high up in a tall room, nobody walks there */ float level = r != null ? r.y : 0; bool open = r == null || r.open; int c = Physics.RaycastNonAlloc(p + Vector3.up * 0.6f, Vector3.down, hits, 5f, 1 << See); float low = float.NaN, high = float.NaN; string a = null, b = null;
                for (int k = 0; k < c; k++)
                {
                    if (hits[k].normal.y < 0.4f) continue; float y = hits[k].point.y; string s = look[hits[k].collider]; if (!float.IsNaN(stand[i]) && y < stand[i] - 0.4f) continue;
                    if (y <= level + (open ? 1.9f : 0.24f) && (float.IsNaN(low) || y > low)) { low = y; a = s; } if (y > level + 0.24f && (float.IsNaN(high) || y > high)) { high = y; b = s; }
                }
                var A = a == null ? Floor.Kind.Stone : a == "road ground" ? Outside.Soil(p.x, p.z) : Of(a); var B = b == null ? A : b == "road ground" ? Outside.Soil(p.x, p.z) : Of(b); data[i] = Floor.Pack(A, B); float tip = float.IsNaN(high) ? low : high; data[n + i] = float.IsNaN(tip) ? (byte)0 : (byte)Mathf.Clamp(Mathf.RoundToInt((tip - Floor.From(i / (Floor.Wide * Floor.Deep)) + Floor.Under) * 100f) + 1, 1, 255);
                string name = r != null ? r.name : "Outside"; if (!count.TryGetValue(name, out var q)) count[name] = q = new int[8]; if (!air) q[(int)A]++;
                if (!float.IsNaN(stand[i]) && !float.IsNaN(low) && Mathf.Abs(low - stand[i]) > 0.05f && float.IsNaN(high) && (r != null && !r.open || p.x > -46.6f && p.x < 53.6f && p.z > 3f && p.z < 59f || p.z < 2f && p.x > -40.6f && p.x < -25.2f) && !Physics.CheckSphere(new Vector3(p.x, stand[i] + 0.56f, p.z), 0.2f, ~(1 << See), QueryTriggerInteraction.Ignore)) { /* nobody can stand inside a machine */ string key = name + ", on " + under[i] + ", " + a + (low > stand[i] ? " above" : " below"); if (!wrong.TryGetValue(key, out var w)) wrong[key] = w = new List<(float, Vector3)>(); w.Add((low - stand[i], new Vector3(p.x, low, p.z))); }
            }
            Object.DestroyImmediate(holder.gameObject); Art.Folder(Art.Root + "/Resources/Maps"); string path = Art.Root + "/Resources/Maps/" + Path.GetFileNameWithoutExtension(Factory.ScenePath) + " floor.bytes"; if (!File.Exists(path) || !File.ReadAllBytes(path).SequenceEqual(data)) { File.WriteAllBytes(path, data); AssetDatabase.ImportAsset(path); }
            Debug.Log("[MonsterSuit] floors: " + string.Join(", ", count.Select(k => k.Key + " " + (Floor.Kind)System.Array.IndexOf(k.Value, k.Value.Max()) + " " + Mathf.RoundToInt(100f * k.Value.Max() / k.Value.Sum()) + "%")));
            head("the floor one sees and the floor one stands on"); foreach (var w in wrong) { var worst = w.Value.OrderByDescending(q => Mathf.Abs(q.Item1)).First(); if (w.Value.Count >= 3) found("STAND", w.Value.Count + " spots in " + w.Key + ", most " + worst.Item1.ToString("0.00") + " m at " + worst.Item2.ToString("0.00") + " x " + w.Value.Min(q => q.Item2.x).ToString("0.0") + ".." + w.Value.Max(q => q.Item2.x).ToString("0.0") + " z " + w.Value.Min(q => q.Item2.z).ToString("0.0") + ".." + w.Value.Max(q => q.Item2.z).ToString("0.0")); }
        }
    }
}
