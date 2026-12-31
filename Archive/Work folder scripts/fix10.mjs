import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const M='proj/Assets/MonsterSuit/Editor/';
rep(M+'Setup.cs',[
[' Add<SurfaceCacheGIRendererFeature>(r);',' Remove<SurfaceCacheGIRendererFeature>(r);'],
['            var gi = Add<SurfaceCacheGIVolumeOverride>(); gi.enabled.Override(false);\n',''],
['I("m_ProbeVolumeSHBands", i < 3 ? 1 : 2);','I("m_ProbeVolumeSHBands", 1);'],
['new[] { 1, 2, 2, 4 }[i]); B("m_SoftShadowsSupported"','new[] { 2, 2, 2, 4 }[i]); B("m_SoftShadowsSupported"'],
['        static T Add<T>(UniversalRendererData r)',`        static void Remove<T>(UniversalRendererData r) where T : ScriptableRendererFeature
        {
            int at = r.rendererFeatures.FindIndex(q => q is T); if (at < 0) return; var f = r.rendererFeatures[at]; var s = new SerializedObject(r); var list = s.FindProperty("m_RendererFeatures"); var map = s.FindProperty("m_RendererFeatureMap");
            list.GetArrayElementAtIndex(at).objectReferenceValue = null; list.DeleteArrayElementAtIndex(at); if (at < map.arraySize) map.DeleteArrayElementAtIndex(at); s.ApplyModifiedPropertiesWithoutUndo(); Object.DestroyImmediate(f, true);
        }

        static T Add<T>(UniversalRendererData r)`],
]);
rep(M+'Strip.cs',[
['never = { };','never = { "PROBE_VOLUMES_L2", "_SCREEN_SPACE_IRRADIANCE", "INSTANCING_ON", "DOTS_INSTANCING_ON", "LOD_FADE_CROSSFADE", "_MAIN_LIGHT_SHADOWS", "_MAIN_LIGHT_SHADOWS_SCREEN", "LIGHTMAP_ON", "DYNAMICLIGHTMAP_ON", "SHADOWS_SHADOWMASK" };'],
['always = { };','always = { "PROBE_VOLUMES_L1", "_MAIN_LIGHT_SHADOWS_CASCADE", "_SHADOWS_SOFT", "_LIGHT_COOKIES", "_VOLUMETRIC_FOG" };'],
['left[key] = n + data.Count; if (!count) return; if (data.Count > 40)','for (int i = data.Count - 1; i >= 0; i--) { var set = data[i].shaderKeywordSet; if (offCompute.Any(q => set.IsEnabled(new ShaderKeyword(shader, q)))) data.RemoveAt(i); } left[key] = n + data.Count; if (!count) return; if (data.Count > 40)'],
['        public void OnProcessShader(','        static readonly string[] offCompute = { "_LIGHT_FALLOFF_QUADRATIC" };\n\n        public void OnProcessShader('],
]);
