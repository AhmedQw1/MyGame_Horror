using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit
{
    /// <summary>
    /// The first time something is drawn the graphics card needs its recipe, and working that out can stop the picture for half a second. This prepares all recipes while the menu is open.
    /// The list is written by the game itself, but only by a development build (export with -dev): start it with -mstrace "file.graphicsstate", play, close it, and put the file into Resources/States.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Warm
    {
        static GraphicsStateCollection trace;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            if (Application.isEditor || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return; var args = System.Environment.GetCommandLineArgs(); int k = System.Array.IndexOf(args, "-mstrace");
            if (k >= 0 && k + 1 < args.Length)
            {
                string file = args[k + 1]; trace = new GraphicsStateCollection(); if (!trace.BeginTrace()) Debug.LogWarning("[MonsterSuit] this build cannot write down graphics states"); Application.quitting += () => { trace.EndTrace(); bool ok = trace.SaveToFile(file); Debug.Log("[MonsterSuit] wrote down " + trace.totalGraphicsStateCount + " graphics states: " + ok); }; return;
            }
            int n = 0; foreach (var c in Resources.LoadAll<GraphicsStateCollection>("States")) if (c.graphicsDeviceType == SystemInfo.graphicsDeviceType) { c.WarmUp(); n += c.totalGraphicsStateCount; } if (n > 0) Debug.Log("[MonsterSuit] preparing " + n + " graphics states");
        }
    }
}
