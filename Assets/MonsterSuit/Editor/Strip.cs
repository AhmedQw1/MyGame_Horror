using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Unity prepares a material for every mix of settings that could ever happen, which is thousands of versions and hours of waiting.
    /// This keeps only the mixes the four quality levels really use.
    /// </summary>
    class Strip : IPreprocessShaders, IPreprocessComputeShaders, IPostprocessBuildWithReport
    {
        public int callbackOrder => 1000;
        /// <summary>Set with -countshaders: nothing is compiled, the log says what would be.</summary>
        static readonly bool count = System.Environment.GetCommandLineArgs().Contains("-countshaders"); static readonly Dictionary<string, int> left = new Dictionary<string, int>();

        /// <summary>Features this game never switches on.</summary>
        static readonly string[] never = { "PROBE_VOLUMES_L2", "_SCREEN_SPACE_IRRADIANCE", "DOTS_INSTANCING_ON", "LOD_FADE_CROSSFADE", "_MAIN_LIGHT_SHADOWS", "_MAIN_LIGHT_SHADOWS_SCREEN", "LIGHTMAP_ON", "DYNAMICLIGHTMAP_ON", "SHADOWS_SHADOWMASK" };
        /// <summary>Features that every quality level has on, so the version without them is never seen.</summary>
        static readonly string[] always = { "PROBE_VOLUMES_L1", "_MAIN_LIGHT_SHADOWS_CASCADE", "_SHADOWS_SOFT", "_LIGHT_COOKIES", "_VOLUMETRIC_FOG" };

        static readonly string[] offCompute = { "_LIGHT_FALLOFF_QUADRATIC" };

        public void OnProcessShader(Shader shader, ShaderSnippetData pass, IList<ShaderCompilerData> data)
        {
            if (data.Count == 0) return; int before = data.Count; var platform = data[0].shaderCompilerPlatform; var space = shader.keywordSpace;
            LocalKeyword[] Known(string[] names) => names.Select(n => space.FindKeyword(n)).Where(k => k.isValid && ShaderUtil.PassHasKeyword(shader, pass.pass, k, pass.shaderType, platform)).ToArray();
            var off = Known(never); var on = Known(always);
            // Never take the last version away: some passes only exist with or without a feature.
            void Drop(LocalKeyword k, bool with) { int n0 = data.Count(d => d.shaderKeywordSet.IsEnabled(k) == with); if (n0 == 0) return; if (n0 == data.Count) { Debug.Log("[Shaders] kept " + shader.name + " | " + pass.passName + " | " + pass.shaderType + " although " + k.name + (with ? " is on" : " is off")); return; } for (int i = data.Count - 1; i >= 0; i--) if (data[i].shaderKeywordSet.IsEnabled(k) == with) data.RemoveAt(i); }
            // Only the forest is drawn in bulk, and it uses nothing but plain lit surfaces.
            var bulk = Known(new[] { "INSTANCING_ON" }); if (shader.name == "Monster Suit/Leaves") { } else if (shader.name != "Universal Render Pipeline/Lit") { foreach (var k in bulk) Drop(k, true); }
            else if (bulk.Length > 0) { var no = Known(new[] { "_EMISSION", "_SURFACE_TYPE_TRANSPARENT", "_PARALLAXMAP", "_DETAIL_MULX2", "_DETAIL_SCALED", "_SPECULAR_SETUP" }); for (int i = data.Count - 1; i >= 0; i--) if (data[i].shaderKeywordSet.IsEnabled(bulk[0]) && no.Any(q => data[i].shaderKeywordSet.IsEnabled(q))) data.RemoveAt(i); }
            foreach (var k in off) Drop(k, true); foreach (var k in on) Drop(k, false);
            string key = shader.name + " | " + pass.passName + " | " + pass.shaderType + " | " + platform; left.TryGetValue(key, out int n); left[key] = n + data.Count;
            if (!count) return; if (data.Count > 100) foreach (var k in space.keywords.Where(k => ShaderUtil.PassHasKeyword(shader, pass.pass, k, pass.shaderType, platform))) { int c = data.Count(d => d.shaderKeywordSet.IsEnabled(k)); if (c > 0) { string q = "  " + key + " : " + k.name + (c == data.Count ? " ALWAYS" : ""); left.TryGetValue(q, out int m); left[q] = m + c; } } data.Clear();
        }
        public void OnProcessComputeShader(ComputeShader shader, string kernel, IList<ShaderCompilerData> data)
        {
            string key = "compute " + shader.name + " | " + kernel; left.TryGetValue(key, out int n); for (int i = data.Count - 1; i >= 0; i--) { var set = data[i].shaderKeywordSet; if (offCompute.Any(q => set.IsEnabled(new ShaderKeyword(shader, q)))) data.RemoveAt(i); } left[key] = n + data.Count; if (!count) return; if (data.Count > 40) foreach (var k in shader.keywordSpace.keywords) { int c = data.Count(d => d.shaderKeywordSet.IsEnabled(k)); if (c > 0) { string q = "  " + key + " : " + k.name + (c == data.Count ? " ALWAYS" : ""); left.TryGetValue(q, out int m); left[q] = m + c; } } data.Clear();
        }
        public void OnPostprocessBuild(BuildReport report) => Say();
        public static void Say() { Debug.Log("[Shaders] " + left.Where(p => !p.Key.StartsWith("  ")).Sum(p => p.Value) + " versions\n" + string.Join("\n", left.Where(p => p.Value > 24 || p.Key.StartsWith("  ")).OrderByDescending(p => p.Value).Select(p => p.Value + "  " + p.Key))); left.Clear(); }
    }
}
