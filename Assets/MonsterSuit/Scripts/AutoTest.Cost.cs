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
            { var rooms = new List<string>(); for (int i = 0; i < 32; i++) if ((Sight.Seen >> i & 1) != 0) { string n = i == 0 ? "sky" : null; foreach (var r in Map.rooms) if (r.index == i) n = r.name; rooms.Add(n ?? i.ToString()); } Log("ROOMS " + spot + " " + (Sight.All ? "ALL " : "") + string.Join(", ", rooms)); }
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
            if (Arg("-mslooks") != null) parts.Clear(); foreach (string look in (Arg("-mslooks") ?? "gate,old enamel,decal,ivy,ground slab").Split(',')) Drawn_("look " + look, every.Where(r => r.sharedMaterials.Any(m => m != null && m.name.ToLower().Contains(look))));
            var woods = OpenAir.Find().woods; parts.Add(("woods", on => woods.enabled = on)); if (Arg("-mslooks") != null) foreach (var grp in woods.kinds.GroupBy(k => new string(k.name.TakeWhile(char.IsLetter).ToArray()))) { var these = grp.ToArray(); var far = these.Select(k => k.until).ToArray(); parts.Add(("kind " + grp.Key, on => { for (int i = 0; i < these.Length; i++) these[i].until = on ? far[i] : new float[far[i].Length]; })); parts.Add(("shadow of " + grp.Key, on => { foreach (var k in these) k.still = !on; })); } var lamps = lit.Where(q => q.transform.IsChildOf(air)).ToArray(); parts.Add(("lights outside (" + lamps.Length + ")", on => { foreach (var l in lamps) l.enabled = on; })); int had = Lamp.shadows; parts.Add(("lamp shadows", on => { foreach (var l in lamps) if (!on) l.shadows = LightShadows.None; Lamp.shadows = on ? had : 0; })); var moon = RenderSettings.sun; if (moon != null) parts.Add(("moon shadows", on => moon.shadows = on ? LightShadows.Soft : LightShadows.None));
            if (Arg("-mslooks") == "forest")
            {
                parts.Clear(); var ks = woods.kinds; var plants = ks.Where(k => !k.shadow).ToArray(); var trees = ks.Where(k => k.shadow).ToArray(); var was = ks.ToDictionary(k => k, k => k.until);
                void Until(string name, Woods.Kind[] which, System.Func<float[], float[]> less) => parts.Add((name, on => { foreach (var k in which) k.until = on ? was[k] : less(was[k]); }));
                parts.Add(("woods", on => woods.enabled = on)); Until("all plants", plants, u => new float[u.Length]); Until("all trees", trees, u => new float[u.Length]); Until("trees beyond 52", trees, u => new[] { u[0], u[1], 0f }); Until("trees beyond 17", trees, u => new[] { u[0], 0f, 0f }); Until("finest trees 17 or 10", trees, u => new[] { 10f, u[1], u[2] }); Until("finest trees 17 or 12, middle 52 or 34", trees, u => new[] { 12f, 34f, u[2] }); Until("plants to 70%", plants, u => u.Select(q => q * 0.7f).ToArray());
                parts.Add(("shadow of trees", on => { foreach (var k in trees) k.still = !on; })); var casts = every.Where(r => r.enabled && r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.On && Top(r.transform) == "Road world").ToArray(); parts.Add(("shadow of road things (" + casts.Length + ")", on => { foreach (var r in casts) r.shadowCastingMode = on ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; }));
                if (moon != null) parts.Add(("moon shadows", on => moon.shadows = on ? LightShadows.Soft : LightShadows.None)); var sky = RenderSettings.skybox; parts.Add(("sky", on => RenderSettings.skybox = on ? sky : null)); Drawn_("road things", every.Where(r => Top(r.transform) == "Road world")); Drawn_("treeline", every.Where(r => r.sharedMaterial != null && r.sharedMaterial.name == "Treeline")); Drawn_("ground", every.Where(r => r.sharedMaterial != null && r.sharedMaterial.name == "road ground"));
            }
            int rounds = Arg("-mslooks") == "forest" ? 16 : 8;
            foreach (var (name, set) in parts)
            {
                double with = 0, without = 0; int a = 0, b = 0; for (int round = 0; round < rounds; round++) { bool on = round % 2 == 1; set(on); yield return new WaitForSecondsRealtime(name == "lamp shadows" ? 0.5f : 0.12f); float t = 0; while (t < 0.45f) { yield return null; t += Time.unscaledDeltaTime; if (on) { with += Time.unscaledDeltaTime; a++; } else { without += Time.unscaledDeltaTime; b++; } } } set(true); Log("COST " + spot + " " + (with / a * 1000 - without / b * 1000).ToString("0.00") + " ms of " + (with / a * 1000).ToString("0.0") + " is " + name);
            }
        }
    }
}
