import {ed} from './ed.mjs'
ed('Scripts/AutoTest.Cost.cs',[
['foreach (var (name, set) in parts)',`if (Arg("-mslooks") == "forest")
            {
                parts.Clear(); var ks = woods.kinds; var plants = ks.Where(k => !k.shadow).ToArray(); var trees = ks.Where(k => k.shadow).ToArray(); var was = ks.ToDictionary(k => k, k => k.until);
                void Until(string name, Woods.Kind[] which, System.Func<float[], float[]> less) => parts.Add((name, on => { foreach (var k in which) k.until = on ? was[k] : less(was[k]); }));
                parts.Add(("woods", on => woods.enabled = on)); Until("all plants", plants, u => new float[u.Length]); Until("all trees", trees, u => new float[u.Length]); Until("trees beyond 52", trees, u => new[] { u[0], u[1], 0f }); Until("trees beyond 17", trees, u => new[] { u[0], 0f, 0f }); Until("finest trees 17 or 10", trees, u => new[] { 10f, u[1], u[2] }); Until("finest trees 17 or 12, middle 52 or 34", trees, u => new[] { 12f, 34f, u[2] }); Until("plants to 70%", plants, u => u.Select(q => q * 0.7f).ToArray());
                parts.Add(("shadow of trees", on => { foreach (var k in trees) k.still = !on; })); parts.Add(("shadow of trees from the finest", on => Woods.plain = !on)); var casts = every.Where(r => r.enabled && r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.On && Top(r.transform) == "Road world").ToArray(); parts.Add(("shadow of road things (" + casts.Length + ")", on => { foreach (var r in casts) r.shadowCastingMode = on ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; }));
                if (moon != null) parts.Add(("moon shadows", on => moon.shadows = on ? LightShadows.Soft : LightShadows.None)); var sky = RenderSettings.skybox; parts.Add(("sky", on => RenderSettings.skybox = on ? sky : null)); Drawn_("road things", every.Where(r => Top(r.transform) == "Road world")); Drawn_("treeline", every.Where(r => r.sharedMaterial != null && r.sharedMaterial.name == "Treeline")); Drawn_("ground", every.Where(r => r.sharedMaterial != null && r.sharedMaterial.name == "road ground"));
            }
            int rounds = Arg("-mslooks") == "forest" ? 16 : 8;
            foreach (var (name, set) in parts)`],
['round < 8;','round < rounds;'],
])
ed('Scripts/Woods.cs',[
['[NonSerialized] public float reach = 1f;','[NonSerialized] public float reach = 1f;\n        /// <summary>The shadow of a tree close to you is drawn from its simpler version. Nobody can tell on the ground, and it is a quarter of the work.</summary>\n        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] public static bool plain;'],
['int have = count[i * Slots + s]; if (have == 0) continue; var k = kinds[i]; int lod = s / 2;','int have = count[i * Slots + s]; if (have == 0) continue; var k = kinds[i]; int lod = s / 2; bool swap = plain && s == 1 && k.meshes.Length > 1;\n                if (swap) for (int m = 0; m < k.use[1].Length; m++) { var r = new RenderParams(k.use[1][m]) { worldBounds = all, shadowCastingMode = ShadowCastingMode.ShadowsOnly, renderingLayerMask = Map.Outdoors, lightProbeUsage = LightProbeUsage.Off, camera = null }; for (int at = 0; at < have; at += 1023) Graphics.RenderMeshInstanced(r, k.meshes[1], m, now, Mathf.Min(1023, have - at), first[i * Slots + s] + at); }'],
['shadowCastingMode = s % 2 == 1 ? ShadowCastingMode.On','shadowCastingMode = s % 2 == 1 && !swap ? ShadowCastingMode.On'],
])
