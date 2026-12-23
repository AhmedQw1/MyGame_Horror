using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>Turns the graphics settings into what the engine draws. It works on a copy, so the project's own quality levels are never changed.</summary>
    public class Picture : MonoBehaviour
    {
        [NoAutoStaticsCleanup] public static Picture Instance { get; private set; }
        [NoAutoStaticsCleanup] static readonly string[] levels = { "Low", "Medium", "High", "Ultra" };
        UniversalRenderPipelineAsset mine, source; int mineFrom = -1; Volume volume; VolumeProfile look; Camera lastCam;
        /// <summary>Kept up to date by the player: fear squeezes the picture, the suit narrows it.</summary>
        public float fear, choke;

        void Awake() { if (Instance != null) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }
        void OnEnable() { Options.Changed += Apply; }
        void OnDisable() { Options.Changed -= Apply; if (Instance == this) GiveBack(); }
        /// <summary>The engine remembers the last pipeline it was given for a quality level, so the real one has to go back.</summary>
        void GiveBack() { if (source != null) QualitySettings.renderPipeline = source; source = null; mineFrom = -1; if (mine != null) { if (Application.isPlaying) Destroy(mine); mine = null; } }
        void Start() => Apply();

        static int Base(OptionData o) => o.preset < 4 ? o.preset : Mathf.Clamp(Mathf.Max(o.shadows, o.fog), 0, 3);

        public void Apply()
        {
            var o = Options.Now; int b = Base(o);
            int q = System.Array.IndexOf(QualitySettings.names, levels[b]); if (q >= 0 && QualitySettings.GetQualityLevel() != q) { GiveBack(); QualitySettings.SetQualityLevel(q, true); }
            if (mineFrom != b)
            {
                GiveBack(); source = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (source == null) return; mine = Instantiate(source); mine.name = "Graphics now"; mineFrom = b;
            }
            mine.renderScale = o.scale; mine.upscalingFilter = o.scale > 0.99f || o.scaler == 0 ? UpscalingFilterSelection.Auto : o.scaler == 1 ? UpscalingFilterSelection.FSR : UpscalingFilterSelection.STP;
            mine.shadowDistance = new[] { 20f, 28f, 38f, 50f }[o.shadows]; mine.mainLightShadowmapResolution = new[] { 1024, 2048, 2048, 4096 }[o.shadows]; mine.additionalLightsShadowmapResolution = new[] { 1024, 2048, 2048, 4096 }[o.shadows]; mine.shadowCascadeCount = new[] { 2, 2, 2, 4 }[o.shadows];
            QualitySettings.renderPipeline = mine;
            Lamp.shadows = new[] { 1, 3, 5, 8 }[o.shadows];
            QualitySettings.globalTextureMipmapLimit = 2 - o.textures; QualitySettings.vSyncCount = o.vsync ? 1 : 0; Application.targetFrameRate = o.vsync || o.frames <= 0 ? -1 : o.frames;
            Window(o); Volumes(o); Eye(Camera.main); Application.runInBackground = true;
        }

        void Window(OptionData o)
        {
            if (Application.isEditor || Application.isBatchMode || Options.Untouched) return;
            var mode = o.window == 0 ? FullScreenMode.FullScreenWindow : o.window == 1 ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed;
            var full = Screen.currentResolution; int w = o.width > 0 ? o.width : Display.main.systemWidth, h = o.height > 0 ? o.height : Display.main.systemHeight;
            if (o.window == 2 && o.width <= 0) { w = Mathf.RoundToInt(w * 0.75f); h = Mathf.RoundToInt(h * 0.75f); }
            if (Screen.width != w || Screen.height != h || Screen.fullScreenMode != mode) Screen.SetResolution(w, h, mode);
        }

        T Part<T>() where T : VolumeComponent { if (!look.TryGet(out T c)) { c = look.Add<T>(); c.SetAllOverridesTo(false); } return c; }

        void Volumes(OptionData o)
        {
            if (volume == null) { volume = gameObject.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 100; look = ScriptableObject.CreateInstance<VolumeProfile>(); volume.sharedProfile = look; }
            var color = Part<ColorAdjustments>(); color.postExposure.Override(1.5f + Mathf.Lerp(-1.1f, 1.1f, o.brightness));
            var grain = Part<FilmGrain>(); grain.type.Override(FilmGrainLookup.Thin1); grain.intensity.Override(o.grain * 0.4f);
            var blur = Part<MotionBlur>(); blur.intensity.Override(o.blur * 0.6f); blur.clamp.Override(0.03f);
            var ssr = Part<ScreenSpaceReflectionVolumeSettings>(); ssr.mode.Override(o.mirrors > 0 ? ScreenSpaceReflectionVolumeSettings.ReflectionMode.OpaquesOnly : ScreenSpaceReflectionVolumeSettings.ReflectionMode.Disabled); ssr.maxRaySteps.Override(o.mirrors > 1 ? 48 : 24);
#if VOLUMETRIC_FOG
            var fog = Part<FogVolumeComponent>(); fog.volumetricFogEnabled.Override(o.fog > 0); fog.analyticFogEnabled.Override(o.fog == 0); fog.volumeSliceCount.Override(new[] { 32, 40, 64, 96 }[o.fog]); fog.screenResolutionPercentage.Override(new[] { 8f, 9f, 12.5f, 20f }[o.fog]); fog.enableLightCookies.Override(o.fog > 1);
#endif
            var ao = Part<ScreenSpaceAmbientOcclusionVolumeOverride>(); AO(ao, o.contact);
        }

        static void AO(ScreenSpaceAmbientOcclusionVolumeOverride ao, int level)
        {
            ao.active = true; ao.intensity = level == 0 ? 0f : 0.9f; ao.radius = 0.35f; ao.directLightingStrength = 0.3f;
            ao.mode = level > 1 ? ScreenSpaceAmbientOcclusionMode.GTAO : ScreenSpaceAmbientOcclusionMode.SSAO; ao.quality = level > 1 ? ScreenSpaceAmbientOcclusionQuality.High : ScreenSpaceAmbientOcclusionQuality.Low; ao.SetAllOverridesTo(true);
        }

        /// <summary>Settings that live on the camera. A new scene brings a new camera.</summary>
        void Eye(Camera cam)
        {
            lastCam = cam; if (cam == null) return; var o = Options.Now; var d = cam.GetUniversalAdditionalCameraData();
            d.antialiasing = o.smooth == 0 ? AntialiasingMode.None : o.smooth == 1 ? AntialiasingMode.FastApproximateAntialiasing : o.smooth == 2 ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.TemporalAntiAliasing; d.antialiasingQuality = AntialiasingQuality.High; d.renderPostProcessing = true;
        }

        void Update()
        {
            Keys.Tick(); if (Camera.main != lastCam) Eye(Camera.main);
            if (look == null) return;
            // Fear and thin air are felt in the picture, not written on it.
            var edge = Part<Vignette>(); edge.intensity.Override(0.26f + fear * 0.12f + choke * 0.3f); edge.smoothness.Override(0.45f + choke * 0.3f);
            var lens = Part<ChromaticAberration>(); lens.intensity.Override(Mathf.Clamp01(fear * 0.35f + choke * 0.5f));
            var color = Part<ColorAdjustments>(); color.saturation.Override(4f - fear * 26f - choke * 45f);
        }
    }
}
