using UnityEngine;
using UnityEngine.Rendering;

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

        public static OpenAir Find() { if (Instance == null) foreach (var o in FindObjectsByType<OpenAir>(FindObjectsInactive.Include)) Instance = o; return Instance; }
        public static void Show(bool on) { var o = Find(); if (o != null && o.gameObject.activeSelf != on) o.gameObject.SetActive(on); }

        void OnEnable()
        {
            Instance = this; fresh = true; RenderSettings.skybox = sky; if (night != null) RenderSettings.customReflectionTexture = night; Air(true, 0, 0); var cam = Camera.main; if (cam != null) Set(cam, true);
            var sun = RenderSettings.sun; if (sun != null) { moon = sun.intensity; turn = sun.transform.rotation; sun.intensity = moonlight; sun.transform.rotation = moonTurn; }
        }
        /// <summary>Its mist belongs outside. Whoever looks out from a room keeps the air of the room. Behind the factory, away from the lamps of the street, the sky gives a little more light.</summary>
        void LateUpdate() { var cam = Camera.main; if (cam == null) return; var p = cam.transform.position; float want = Sight.Roof(p) ? 0f : 1f; look.weight = fresh ? want : Mathf.MoveTowards(look.weight, want, Time.unscaledDeltaTime * 2.5f); Air(true, Mathf.InverseLerp(-34f, -8f, p.z), Mathf.InverseLerp(-262f, -236f, p.z)); fresh = false; }
        bool fresh;
        /// <summary>Back: 0 in the street, 1 behind the factory, away from the lamps. Town: 0 in the forest, 1 between the buildings, where brick walls need some warm light to be seen.</summary>
        public static void Air(bool on, float back, float town) { if (!on) { RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; return; } float k = Mathf.Lerp(0.85f, 1.15f, back) * more; RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = above * k; RenderSettings.ambientEquatorColor = Color.Lerp(beside, besideTown, town) * k; RenderSettings.ambientGroundColor = below * k; }
        void OnDisable() { Air(false, 0, 0); if (dark != null) RenderSettings.customReflectionTexture = dark; var cam = Camera.main; if (cam != null) Set(cam, false); var sun = RenderSettings.sun; if (sun != null && moon > 0) { sun.intensity = moon; sun.transform.rotation = turn; } }
        /// <summary>The sky is always there: from inside it shows through the windows in the roof.</summary>
        public static void Set(Camera cam, bool open) { var air = Find(); if (air != null && air.sky != null) RenderSettings.skybox = air.sky; cam.clearFlags = air != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.farClipPlane = open ? 260f : 80f; }
    }
}
