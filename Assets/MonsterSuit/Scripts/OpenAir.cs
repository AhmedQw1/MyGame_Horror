using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit
{
    /// <summary>Everything outside the yard. It is only switched on while somebody can see it, so it costs nothing during the night.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class OpenAir : MonoBehaviour
    {
        public static OpenAir Instance { get; private set; }
        public Woods woods; public Material sky; public Volume look;
        public static readonly Color dim = new Color(0.016f, 0.021f, 0.031f); public const float moonlight = 0.5f; public static readonly Quaternion moonTurn = Quaternion.Euler(27, 202, 0);
        public static bool On => Instance != null && Instance.gameObject.activeInHierarchy;
        float moon; Quaternion turn;

        public static OpenAir Find() { if (Instance == null) foreach (var o in FindObjectsByType<OpenAir>(FindObjectsInactive.Include)) Instance = o; return Instance; }
        public static void Show(bool on) { var o = Find(); if (o != null && o.gameObject.activeSelf != on) o.gameObject.SetActive(on); }

        void OnEnable()
        {
            Instance = this; RenderSettings.skybox = sky; RenderSettings.ambientLight = dim; var cam = Camera.main; if (cam != null) Set(cam, true);
            var sun = RenderSettings.sun; if (sun != null) { moon = sun.intensity; turn = sun.transform.rotation; sun.intensity = moonlight; sun.transform.rotation = moonTurn; }
        }
        void OnDisable() { RenderSettings.ambientLight = Color.black; var cam = Camera.main; if (cam != null) Set(cam, false); RenderSettings.skybox = null; var sun = RenderSettings.sun; if (sun != null && moon > 0) { sun.intensity = moon; sun.transform.rotation = turn; } }
        public static void Set(Camera cam, bool open) { cam.clearFlags = open ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.farClipPlane = open ? 260f : 80f; }
    }
}
