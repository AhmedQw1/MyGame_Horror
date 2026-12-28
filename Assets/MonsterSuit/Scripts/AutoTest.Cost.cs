using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;

namespace MonsterSuit
{
    public partial class AutoTest
    {
        /// <summary>What a place costs, and which part of it. One part at a time goes off and on again several times in the same game, so a warm graphics card can't fool anybody.</summary>
        IEnumerator Cost(string spot)
        {
            string[] names = { "SetPass Calls Count", "Draw Calls Count", "Total Batches Count", "Triangles Count", "Vertices Count", "Shadow Casters Count" }; var rec = names.Select(q => ProfilerRecorder.StartNew(ProfilerCategory.Render, q)).ToArray(); var sum = new double[names.Length]; for (int i = 0; i < 20; i++) { yield return null; for (int k = 0; k < rec.Length; k++) sum[k] += rec[k].LastValue / 20.0; } foreach (var r in rec) r.Dispose();
            var cam = Camera.main.transform.position; var lit = FindObjectsByType<Light>(FindObjectsInactive.Exclude).Where(q => q.enabled && q.type != LightType.Directional).ToArray(); var close = lit.Where(q => (q.transform.position - cam).magnitude < q.range + 40f).ToArray();
            Log("COST " + spot + " setpass " + (int)sum[0] + " draws " + (int)sum[1] + " batches " + (int)sum[2] + " tris " + (int)(sum[3] / 1000) + "k verts " + (int)(sum[4] / 1000) + "k casters " + (int)sum[5] + " lights " + lit.Length + " close " + close.Length + " with shadow " + lit.Count(q => q.shadows != LightShadows.None) + ": " + string.Join(", ", lit.Where(q => q.shadows != LightShadows.None).Select(q => q.name + " " + N(q.range))));
            if (Arg("-mscost") == "list")
            {
                var planes = GeometryUtility.CalculateFrustumPlanes(Camera.main); foreach (var grp in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(r => r.enabled && !r.forceRenderingOff && GeometryUtility.TestPlanesAABB(planes, r.bounds)).GroupBy(r => r.sharedMaterial != null ? r.sharedMaterial.name : "-").OrderByDescending(q => q.Count()))
                    Log("LIST " + spot + " " + grp.Key + " x" + grp.Count() + " tris " + grp.Sum(r => r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null ? (int)(f.sharedMesh.GetIndexCount(0) / 3) : 0) + " passes " + grp.First().sharedMaterial?.passCount + " casts " + grp.Count(r => r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) + " at " + (int)grp.Min(r => Mathf.Sqrt(r.bounds.SqrDistance(cam))) + ".." + (int)grp.Max(r => Mathf.Sqrt(r.bounds.SqrDistance(cam))));
                yield break;
            }
            if (Arg("-mscost") == "count") yield break; var parts = new List<(string, System.Action<bool>)>(); var air = OpenAir.Find().transform;
            void Drawn_(string name, IEnumerable<Renderer> what) { var all = what.Where(q => q.enabled).ToArray(); if (all.Length > 0) parts.Add((name + " (" + all.Length + ")", on => { foreach (var r in all) if (r != null) r.enabled = on; })); }
            var every = air.GetComponentsInChildren<Renderer>(false); string Top(Transform t) { while (t.parent != null && t.parent != air) t = t.parent; return t.name; }
            foreach (var grp in every.GroupBy(q => Top(q.transform)).OrderByDescending(q => q.Count()).Take(8)) Drawn_("part " + grp.Key, grp);
            foreach (string look in new[] { "gate", "old enamel", "decal", "ivy", "ground slab" }) Drawn_("look " + look, every.Where(r => r.sharedMaterials.Any(m => m != null && m.name.ToLower().Contains(look))));
            var woods = OpenAir.Find().woods; parts.Add(("woods", on => woods.enabled = on)); var lamps = lit.Where(q => q.transform.IsChildOf(air)).ToArray(); parts.Add(("lights outside (" + lamps.Length + ")", on => { foreach (var l in lamps) l.enabled = on; })); int had = Lamp.shadows; parts.Add(("lamp shadows", on => { foreach (var l in lamps) if (!on) l.shadows = LightShadows.None; Lamp.shadows = on ? had : 0; })); var moon = RenderSettings.sun; if (moon != null) parts.Add(("moon shadows", on => moon.shadows = on ? LightShadows.Soft : LightShadows.None));
            foreach (var (name, set) in parts)
            {
                double with = 0, without = 0; int a = 0, b = 0; for (int round = 0; round < 8; round++) { bool on = round % 2 == 1; set(on); yield return new WaitForSecondsRealtime(name == "lamp shadows" ? 0.5f : 0.12f); float t = 0; while (t < 0.45f) { yield return null; t += Time.unscaledDeltaTime; if (on) { with += Time.unscaledDeltaTime; a++; } else { without += Time.unscaledDeltaTime; b++; } } } set(true); Log("COST " + spot + " " + (with / a * 1000 - without / b * 1000).ToString("0.00") + " ms of " + (with / a * 1000).ToString("0.0") + " is " + name);
            }
        }
    }
}
