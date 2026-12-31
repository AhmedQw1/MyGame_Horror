using System; using System.Collections; using System.Globalization; using System.Linq; using System.Reflection; using UnityEngine; using UnityEngine.Rendering;
namespace Peeking
{
    /// <summary>Looks into a built game without building it again: loaded as one more library. Only for my test folders.</summary>
    public class Peek : MonoBehaviour
    {
        const BindingFlags all = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { var g = new GameObject("Peek"); DontDestroyOnLoad(g); g.AddComponent<Peek>(); }
        static object Get(object o, string name) { if (o == null) return null; for (var t = o.GetType(); t != null; t = t.BaseType) { var f = t.GetField(name, all); if (f != null) return f.GetValue(o); var p = t.GetProperty(name, all); if (p != null) return p.GetValue(o); } return "?" + name; }
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        IEnumerator Start()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(4);
                var v = ProbeReferenceVolume.instance; string s = "[Peek] scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                try
                {
                    var set = v.currentBakingSet; s += " | init " + v.isInitialized + " set " + (set != null ? set.name : "none") + " loaded " + v.DataHasBeenLoaded() + " cells " + Get(Get(v, "m_LoadedCells"), "size") + " waiting " + Get(Get(v, "m_ToBeLoadedCells"), "size") + " blend cells " + Get(Get(v, "m_LoadedBlendingCells"), "size") + " blend waiting " + Get(Get(v, "m_ToBeLoadedBlendingCells"), "size") + " scenario " + v.lightingScenario + " other " + Get(v, "otherScenario") + " by " + Get(v, "scenarioBlendingFactor") + " enabled " + Get(v, "m_EnabledBySRP") + " vertex " + Get(v, "m_VertexSampling") + " active scenes " + ((ICollection)Get(v, "m_ActiveScenes"))?.Count + " perscene " + ((ICollection)Get(v, "perSceneDataList"))?.Count + " blending support " + Get(v, "m_SupportScenarioBlending") + " streaming " + Get(v, "m_SupportGPUStreaming") + "/" + Get(v, "m_SupportDiskStreaming") + " files " + Get(v, "m_UseStreamingAssets");
                    var st = VolumeManager.instance.stack?.GetComponent<ProbeVolumesOptions>(); s += " | options weight " + st?.intensityMultiplier.value + " bias " + st?.normalBias.value + " leak " + st?.leakReductionMode.value + " offset " + st?.worldOffset.value; s += " | key L1 " + Shader.IsKeywordEnabled("PROBE_VOLUMES_L1") + " sky " + RenderSettings.ambientMode + " " + RenderSettings.ambientSkyColor + " probe0 " + RenderSettings.ambientProbe[0, 0].ToString("0.000", CultureInfo.InvariantCulture) + " usage " + string.Join(",", FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).GroupBy(r => r.lightProbeUsage + (r.lightmapIndex >= 0 ? " map" + r.lightmapIndex : "")).Select(q => q.Key + " " + q.Count()));
                }
                catch (Exception e) { s += " " + e; }
                Debug.Log(s);
            }
        }
    }
}
