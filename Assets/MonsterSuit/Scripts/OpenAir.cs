using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>Everything outside the yard. It is only switched on while somebody can see it, so it costs nothing during the night.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class OpenAir : MonoBehaviour
    {
        public static OpenAir Instance { get; private set; }
        /// <summary>Under the sky, not in a room.</summary>
        public static bool At(Vector3 p) => Map.At(p + Vector3.up) is not { open: false };
        public Woods woods; public Material sky; public Volume look;
        /// <summary>Light from the whole sky: from above, from the side, and what the ground gives back. Three colors instead of one, so shapes can be read without a lamp.</summary>
        static readonly Color above = new Color(0.135f, 0.181f, 0.270f), beside = new Color(0.150f, 0.198f, 0.290f), besideTown = new Color(0.265f, 0.235f, 0.300f), below = new Color(0.050f, 0.060f, 0.080f);
        /// <summary>The one moon, for inside and outside. It shines a little steeper than it stands in the picture. Otherwise the forest would keep all of its light. Only tests change these.</summary>
        public static float moonlight = 1.6f, more = 1f; public static Quaternion moonTurn = Quaternion.Euler(38, 214, 0);
        /// <summary>What smooth things show outside: the night sky. Inside every room has its own picture.</summary>
        public Texture night, dark;
        public static bool On => Instance != null && Instance.gameObject.activeInHierarchy;
        float moon; Quaternion turn;

        /// <summary>The air of one place: where on the road, how thick the mist is on the ground, how many meters above the ground it ends, how much of the sky comes through, and its color.</summary>
        public struct Breath { public float s, thick, top, light; public Color color; public Breath(float s, float thick, float top, float light, float r, float g, float b) { this.s = s; this.thick = thick; this.top = top; this.light = light; color = new Color(r, g, b); } public static Breath Lerp(Breath a, Breath b, float t) { var c = Color.Lerp(a.color, b.color, t); return new Breath(0, Mathf.Lerp(a.thick, b.thick, t), Mathf.Lerp(a.top, b.top, t), Mathf.Lerp(a.light, b.light, t), c.r, c.g, c.b); } }
        /// <summary>Along the road. Deep mist in the first forest, clear air at the station, thick around the float that got lost, thin and dark where somebody stands, and smoke that never quite left the street of the factories.</summary>
        static readonly Breath[] road =
        {
            new Breath(-300, 0.028f, 52, 1f, 0.36f, 0.45f, 0.58f), new Breath(40, 0.026f, 50, 1f, 0.36f, 0.45f, 0.58f), new Breath(150, 0.034f, 34, 0.95f, 0.34f, 0.45f, 0.56f), new Breath(205, 0.026f, 38, 1f, 0.36f, 0.45f, 0.56f), new Breath(238, 0.013f, 44, 1f, 0.40f, 0.45f, 0.54f), new Breath(275, 0.013f, 44, 1f, 0.40f, 0.45f, 0.54f), new Breath(325, 0.030f, 32, 1f, 0.36f, 0.45f, 0.58f),
            new Breath(372, 0.042f, 24, 1f, 0.38f, 0.46f, 0.58f), new Breath(405, 0.030f, 34, 0.9f, 0.32f, 0.41f, 0.54f), new Breath(436, 0.020f, 60, 0.74f, 0.22f, 0.30f, 0.42f), new Breath(560, 0.021f, 60, 0.74f, 0.22f, 0.30f, 0.42f), new Breath(625, 0.032f, 36, 0.9f, 0.33f, 0.42f, 0.55f), new Breath(664, 0.018f, 36, 1f, 0.36f, 0.42f, 0.52f), new Breath(690, 0.013f, 52, 1f, 0.40f, 0.42f, 0.49f), new Breath(850, 0.012f, 52, 1f, 0.40f, 0.42f, 0.49f), new Breath(900, 0.011f, 48, 1f, 0.38f, 0.42f, 0.50f)
        };
        /// <summary>Behind the gate: the yard is clear, between the old heads lies a low fog, and in the meadow of the floats it stands as high as a knee.</summary>
        static readonly Breath yard = new Breath(0, 0.012f, 44, 1f, 0.38f, 0.42f, 0.50f), heads = new Breath(0, 0.030f, 15, 1f, 0.35f, 0.44f, 0.46f), meadow = new Breath(0, 0.036f, 12, 1f, 0.38f, 0.46f, 0.58f);
        public static Breath Of(Vector3 p)
        {
            if (p.z > Road.Gate.z) { var back = Breath.Lerp(heads, meadow, Mathf.InverseLerp(-6, 14, p.x)); return Breath.Lerp(yard, back, Mathf.Max(Mathf.InverseLerp(-26, -34, p.x), Mathf.Max(Mathf.InverseLerp(8, 16, p.x), Mathf.InverseLerp(20, 34, p.z)))); }
            float s = Road.Near(p); int i = 1; while (i < road.Length - 1 && road[i].s < s) i++; return Breath.Lerp(road[i - 1], road[i], Mathf.SmoothStep(0, 1, Mathf.InverseLerp(road[i - 1].s, road[i].s, s)));
        }
        Breath air; float ground;
        /// <summary>The mist follows whoever looks. At once after a jump, otherwise slowly enough that nobody sees it change.</summary>
        public void Breathe(Vector3 p, bool now)
        {
            var want = Of(p); float t = now ? 1 : 1 - Mathf.Exp(-Time.unscaledDeltaTime * 1.1f), y = p.z > Road.Gate.z ? 0 : Road.At(Road.Near(p), out _).y; air = Breath.Lerp(air, want, t); ground = Mathf.Lerp(ground, y, now ? 1 : 1 - Mathf.Exp(-Time.unscaledDeltaTime * 3f));
#if VOLUMETRIC_FOG
            if (mist == null) { if (look == null || !look.profile.TryGet(out mist)) return; mist.volumetricFogDensityMode.Override(VolumetricFogDensityMode.Height); mist.analyticFogDensityMode.Override(AnalyticFogDensityMode.Height); }
            float low = ground + 0.2f; mist.volumetricFogBaseHeight.Override(low); mist.volumetricFogMaximumHeight.Override(low + air.top); mist.analyticFogBaseHeight.Override(low); mist.analyticFogMaximumHeight.Override(low + air.top); mist.volumetricFogDensity.Override(air.thick); mist.volumetricFogAlbedo.Override(air.color); mist.analyticFogDensity.Override(air.thick * 0.68f); mist.analyticFogColor.Override(new Color(air.color.r * 0.0355f, air.color.g * 0.0424f, air.color.b * 0.0491f) * air.light);
#endif
        }
#if VOLUMETRIC_FOG
        FogVolumeComponent mist;
#endif
        static float light = 1f;

        public static OpenAir Find() { if (Instance == null) foreach (var o in FindObjectsByType<OpenAir>(FindObjectsInactive.Include)) Instance = o; return Instance; }
        public static void Show(bool on) { var o = Find(); if (o != null && o.gameObject.activeSelf != on) o.gameObject.SetActive(on); }

        void OnEnable()
        {
            Instance = this; fresh = true; RenderSettings.skybox = sky; if (night != null) RenderSettings.customReflectionTexture = night; Air(true, 0, 0); var cam = Camera.main; if (cam != null) Set(cam, true);
            var sun = RenderSettings.sun; if (sun != null) { moon = sun.intensity; turn = sun.transform.rotation; sun.intensity = moonlight; sun.transform.rotation = moonTurn; }
        }
        /// <summary>Its mist belongs outside. Whoever looks out from a room keeps the air of the room. Behind the factory, away from the lamps of the street, the sky gives a little more light.</summary>
        void LateUpdate() { var cam = Camera.main; if (cam == null) return; var p = cam.transform.position; float want = Sight.Roof(p) ? 0f : 1f; look.weight = fresh ? want : Mathf.MoveTowards(look.weight, want, Time.unscaledDeltaTime * 2.5f); bool far = fresh || (p - last).sqrMagnitude > 64f; last = p; Breathe(p, far); light = air.light; Air(true, Mathf.InverseLerp(-34f, -8f, p.z), Mathf.InverseLerp(-262f, -236f, p.z)); fresh = false; }
        bool fresh; Vector3 last;
        /// <summary>Back: 0 in the street, 1 behind the factory, away from the lamps. Town: 0 in the forest, 1 between the buildings, where brick walls need some warm light to be seen.</summary>
        public static void Air(bool on, float back, float town) { if (!on) { RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; Leaves(Color.black, Color.black, Color.black); return; } float k = Mathf.Lerp(0.85f, 1.15f, back) * more * light; RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = above * k; RenderSettings.ambientEquatorColor = Color.Lerp(beside, besideTown, town) * k; RenderSettings.ambientGroundColor = below * k; Leaves(above * k, RenderSettings.ambientEquatorColor, below * k); }
        static readonly int Above = Shader.PropertyToID("_AirAbove"), Beside = Shader.PropertyToID("_AirBeside"), Below = Shader.PropertyToID("_AirBelow");
        /// <summary>The same light for everything that grows. Its shader does not ask the engine, that would cost more than the leaves themselves.</summary>
        static void Leaves(Color a, Color b, Color c) { Shader.SetGlobalVector(Above, a.linear); Shader.SetGlobalVector(Beside, b.linear); Shader.SetGlobalVector(Below, c.linear); }
        void OnDisable() { Air(false, 0, 0); if (dark != null) RenderSettings.customReflectionTexture = dark; var cam = Camera.main; if (cam != null) Set(cam, false); var sun = RenderSettings.sun; if (sun != null && moon > 0) { sun.intensity = moon; sun.transform.rotation = turn; } }
        /// <summary>The sky is always there: from inside it shows through the windows in the roof.</summary>
        public static void Set(Camera cam, bool open) { var air = Find(); if (air != null && air.sky != null) RenderSettings.skybox = air.sky; cam.clearFlags = air != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.farClipPlane = open ? 260f : 80f; }
    }
}
