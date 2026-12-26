using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>The four graphics qualities of the engine: Low, Medium, High and Ultra, each with its own render pipeline settings.</summary>
    public static class Setup
    {
        const string Dir = Art.Root + "/Settings";
        public static readonly string[] names = { "Low", "Medium", "High", "Ultra" };

        public static UniversalRenderPipelineAsset Pipeline(int level) => AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Dir + "/" + names[level] + ".asset");

        public static void Run()
        {
            Art.Folder(Dir); Layers();
            var renderer = Renderer();
            for (int i = 0; i < 4; i++)
            {
                string path = Dir + "/" + names[i] + ".asset";
                var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
                if (a == null) { a = UniversalRenderPipelineAsset.Create(renderer); AssetDatabase.CreateAsset(a, path); }
                var s = new SerializedObject(a);
                void B(string n, bool v) => Prop(s, n).boolValue = v; void I(string n, int v) => Prop(s, n).intValue = v; void F(string n, float v) => Prop(s, n).floatValue = v;
                var list = Prop(s, "m_RendererDataList"); list.arraySize = 1; list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
                B("m_RequireDepthTexture", true); B("m_RequireOpaqueTexture", i > 0); B("m_SupportsHDR", true);
                I("m_MSAA", 1); F("m_RenderScale", new[] { 0.67f, 0.77f, 1f, 1f }[i]);
                I("m_UpscalingFilter", i < 2 ? (int)UpscalingFilterSelection.FSR : (int)UpscalingFilterSelection.Auto);
                B("m_MainLightShadowsSupported", true); I("m_MainLightShadowmapResolution", new[] { 1024, 2048, 2048, 4096 }[i]);
                I("m_AdditionalLightsRenderingMode", (int)LightRenderingMode.PerPixel); I("m_AdditionalLightsPerObjectLimit", 8); B("m_AdditionalLightShadowsSupported", true); I("m_AdditionalLightsShadowmapResolution", new[] { 1024, 2048, 2048, 4096 }[i]);
                I("m_AdditionalLightsShadowResolutionTierLow", 256); I("m_AdditionalLightsShadowResolutionTierMedium", i < 3 ? 512 : 1024); I("m_AdditionalLightsShadowResolutionTierHigh", 1024);
                F("m_ShadowDistance", new[] { 22f, 30f, 38f, 50f }[i]); I("m_ShadowCascadeCount", new[] { 2, 2, 2, 4 }[i]); B("m_SoftShadowsSupported", true); I("m_SoftShadowQuality", new[] { 1, 1, 2, 3 }[i]);
                F("m_ShadowDepthBias", 0.6f); F("m_ShadowNormalBias", 0.5f);
                B("m_ReflectionProbeBlending", true); B("m_ReflectionProbeBoxProjection", true); B("m_SupportsLightLayers", true); B("m_SupportsLightCookies", true); B("m_SupportsDynamicBatching", false);
                I("m_ColorGradingMode", (int)ColorGradingMode.HighDynamicRange); B("m_UseFastSRGBLinearConversion", false);
                I("m_LightProbeSystem", 1); B("m_SupportProbeVolumeScenarios", true); B("m_SupportProbeVolumeScenarioBlending", true); I("m_ProbeVolumeSHBands", 1);
                s.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a);
            }
            Quality(); AssetDatabase.SaveAssets();
        }

        /// <summary>One lamp layer for every room. The engine only looks at layers that have a name.</summary>
        public static void Layers()
        {
            var s = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var list = s.FindProperty("m_RenderingLayers"); if (list.arraySize < 31) list.arraySize = 31; list.GetArrayElementAtIndex(14).stringValue = "Moving";
            list.GetArrayElementAtIndex(15).stringValue = "Own body"; foreach (var r in Map.rooms) if (r.index != 14) list.GetArrayElementAtIndex(r.index > 14 ? r.index + 1 : r.index).stringValue = "Room " + r.name; s.ApplyModifiedPropertiesWithoutUndo();
        }

        static SerializedProperty Prop(SerializedObject s, string n) => s.FindProperty(n) ?? throw new System.Exception("no setting " + n);

        /// <summary>One renderer with every effect in it. An effect that a volume switches off costs nothing.</summary>
        static UniversalRendererData Renderer()
        {
            string path = Dir + "/Renderer.asset"; var r = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if (r == null)
            {
                string from = AssetDatabase.FindAssets("PC_Renderer t:UniversalRendererData").Select(AssetDatabase.GUIDToAssetPath).First();
                AssetDatabase.CopyAsset(from, path); r = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            }
            r.renderingMode = RenderingMode.ForwardPlus; r.depthPrimingMode = DepthPrimingMode.Auto; r.intermediateTextureMode = IntermediateTextureMode.Auto;
            Add<ScreenSpaceAmbientOcclusion>(r); Add<StyleFeature>(r).shader = AssetDatabase.LoadAssetAtPath<Shader>(Art.Root + "/Shaders/Style.shader");
#if VOLUMETRIC_FOG
            Add<VolumetricFogRendererFeature>(r);
#endif
            Add<ScreenSpaceReflectionRendererFeature>(r); var decal = Add<DecalRendererFeature>(r); Remove<SurfaceCacheGIRendererFeature>(r);
            var s = new SerializedObject(decal); var set = s.FindProperty("m_Settings"); set.FindPropertyRelative("technique").intValue = 1; set.FindPropertyRelative("maxDrawDistance").floatValue = 30; s.ApplyModifiedPropertiesWithoutUndo();
            foreach (var f in r.rendererFeatures) EditorUtility.SetDirty(f); EditorUtility.SetDirty(r); AssetDatabase.SaveAssets(); return r;
        }

        static void Remove<T>(UniversalRendererData r) where T : ScriptableRendererFeature
        {
            int at = r.rendererFeatures.FindIndex(q => q is T); if (at < 0) return; var f = r.rendererFeatures[at]; var s = new SerializedObject(r); var list = s.FindProperty("m_RendererFeatures"); var map = s.FindProperty("m_RendererFeatureMap");
            list.GetArrayElementAtIndex(at).objectReferenceValue = null; list.DeleteArrayElementAtIndex(at); if (at < map.arraySize) map.DeleteArrayElementAtIndex(at); s.ApplyModifiedPropertiesWithoutUndo(); Object.DestroyImmediate(f, true);
        }

        static T Add<T>(UniversalRendererData r) where T : ScriptableRendererFeature
        {
            var f = r.rendererFeatures.OfType<T>().FirstOrDefault(); if (f != null) return f;
            f = ScriptableObject.CreateInstance<T>(); f.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(f, r); AssetDatabase.TryGetGUIDAndLocalFileIdentifier(f, out string _, out long id);
            var s = new SerializedObject(r); var list = s.FindProperty("m_RendererFeatures"); var map = s.FindProperty("m_RendererFeatureMap");
            list.arraySize++; list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = f; map.arraySize++; map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id; s.ApplyModifiedPropertiesWithoutUndo(); return f;
        }

        static void Quality()
        {
            var o = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]; var s = new SerializedObject(o); var list = s.FindProperty("m_QualitySettings");
            for (int i = 0; i < 4; i++)
            {
                int at = -1; for (int k = 0; k < list.arraySize; k++) if (list.GetArrayElementAtIndex(k).FindPropertyRelative("name").stringValue == names[i]) at = k;
                if (at < 0) { at = list.arraySize; list.InsertArrayElementAtIndex(at); }
                var q = list.GetArrayElementAtIndex(at); q.FindPropertyRelative("name").stringValue = names[i]; q.FindPropertyRelative("customRenderPipeline").objectReferenceValue = Pipeline(i);
                q.FindPropertyRelative("vSyncCount").intValue = 0; q.FindPropertyRelative("skinWeights").intValue = i == 0 ? 2 : 4; q.FindPropertyRelative("globalTextureMipmapLimit").intValue = i == 0 ? 1 : 0; q.FindPropertyRelative("anisotropicTextures").intValue = 1;
                q.FindPropertyRelative("realtimeReflectionProbes").boolValue = false; q.FindPropertyRelative("streamingMipmapsActive").boolValue = true; q.FindPropertyRelative("streamingMipmapsMemoryBudget").floatValue = new[] { 400f, 700f, 1100f, 1800f }[i]; q.FindPropertyRelative("lodBias").floatValue = new[] { 0.7f, 1f, 1.5f, 2f }[i];
            }
            // The first two levels belong to the new project template. They stay in the file, the game only uses its own four.
            s.FindProperty("m_CurrentQuality").intValue = Index(2, list); s.ApplyModifiedPropertiesWithoutUndo();
            QualitySettings.SetQualityLevel(System.Array.IndexOf(QualitySettings.names, "High"), true);
        }
        static int Index(int level, SerializedProperty list) { for (int k = 0; k < list.arraySize; k++) if (list.GetArrayElementAtIndex(k).FindPropertyRelative("name").stringValue == names[level]) return k; return 0; }

        /// <summary>The camera look, one profile for every quality.</summary>
        /// <summary>The look that is there already, without making it again.</summary>
        public static VolumeProfile Now(int level) => AssetDatabase.LoadAssetAtPath<VolumeProfile>(Dir + "/Look " + names[level] + ".asset");
        public static VolumeProfile Look(int level)
        {
            string path = Dir + "/Look " + names[level] + ".asset"; AssetDatabase.DeleteAsset(path);
            var p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, path);
            T Add<T>() where T : VolumeComponent { var c = p.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); c.SetAllOverridesTo(false); return c; }
            var tone = Add<Tonemapping>(); tone.mode.Override(TonemappingMode.AgX);
            var bloom = Add<Bloom>(); bloom.threshold.Override(1.1f); bloom.intensity.Override(0.4f); bloom.scatter.Override(0.68f); bloom.highQualityFiltering.Override(level > 1);
            var color = Add<ColorAdjustments>(); color.postExposure.Override(1.5f); color.contrast.Override(8f); color.saturation.Override(4f);
            var split = Add<SplitToning>(); split.shadows.Override(new Color(0.42f, 0.5f, 0.55f)); split.highlights.Override(new Color(0.56f, 0.51f, 0.44f)); split.balance.Override(-10f);
            var lift = Add<LiftGammaGain>(); lift.gamma.Override(new Vector4(1f, 1f, 1f, 0.1f));
            var edge = Add<Vignette>(); edge.intensity.Override(0.26f); edge.smoothness.Override(0.45f);
            var grain = Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Thin1); grain.intensity.Override(0.2f); grain.response.Override(0.8f);
            var lens = Add<ChromaticAberration>(); lens.intensity.Override(0f);
            var bend = Add<LensDistortion>(); bend.intensity.Override(0f);
            var blur = Add<MotionBlur>(); blur.intensity.Override(0f); blur.quality.Override(level > 2 ? MotionBlurQuality.High : MotionBlurQuality.Medium); blur.clamp.Override(0.03f);
            // Reads the bounced light a little in front of a wall, never behind it: no bright patches from the room next door.
            var bounce = Add<ProbeVolumesOptions>(); bounce.normalBias.Override(0.4f); bounce.viewBias.Override(0.3f);
            var ex = Add<ExposureVolume>(); ex.fixedExposure.Override(0f);
#if VOLUMETRIC_FOG
            var fog = Add<FogVolumeComponent>(); fog.analyticFogEnabled.Override(level == 0); fog.analyticFogColor.Override(new Color(0.018f, 0.022f, 0.026f)); fog.analyticFogDensity.Override(0.03f);
            fog.volumetricFogEnabled.Override(level > 0); fog.volumetricFogDensity.Override(0.045f); fog.volumetricFogAlbedo.Override(new Color(0.62f, 0.66f, 0.7f)); fog.anisotropy.Override(0.6f); fog.cutoffDistance.Override(34f); fog.volumeSliceCount.Override(new[] { 32, 40, 64, 96 }[level]); fog.screenResolutionPercentage.Override(new[] { 8f, 9f, 12.5f, 20f }[level]); fog.enableLightCookies.Override(level > 1); fog.volumetricFogMaximumHeight.Override(60f);
#endif
            var ssr = Add<ScreenSpaceReflectionVolumeSettings>(); ssr.mode.Override(level > 1 ? ScreenSpaceReflectionVolumeSettings.ReflectionMode.OpaquesOnly : ScreenSpaceReflectionVolumeSettings.ReflectionMode.Disabled); ssr.minimumSmoothness.Override(0.45f); ssr.smoothnessFadeStart.Override(0.62f); ssr.maxRayLength.Override(14f); ssr.maxRaySteps.Override(level > 2 ? 48 : 24); ssr.objectThickness.Override(0.12f); ssr.clampReflectedColor.Override(true); ssr.maxColorValue.Override(4f);
            EditorUtility.SetDirty(p); return p;
        }
    }
}
