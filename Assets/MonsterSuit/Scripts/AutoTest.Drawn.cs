using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>
    /// A hidden game with the screen asleep draws nothing at all: pictures are black, and every quality looks equally fast.
    /// So the tests ask for the picture themselves, after everything has moved. For the speed tests in every frame, and then the game waits for the graphics card the way a real screen makes it wait.
    /// </summary>
    [DefaultExecutionOrder(32001), Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Drawn : MonoBehaviour
    {
        static Drawn me; bool always; RenderTexture picture; Camera cam; readonly Queue<AsyncGPUReadbackRequest> waiting = new Queue<AsyncGPUReadbackRequest>(); readonly Queue<string> wanted = new Queue<string>(); RenderTexture words; int wordsAt = -1;
        static Drawn Get(string size) { if (me != null) return me; me = new GameObject("Drawn").AddComponent<Drawn>(); DontDestroyOnLoad(me.gameObject); var s = size.Split('x'); me.picture = new RenderTexture(int.Parse(s[0]), int.Parse(s[1]), 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); return me; }
        public static void Always(string size) => Get(size).always = true;
        public static void Shoot(string file, string size) => Get(size).wanted.Enqueue(file);
        /// <summary>A hidden game has no screen, so everything that is written on it goes to a picture of its own, and is laid over the picture of the camera.</summary>
        void Words(Texture2D tex)
        {
            var over = new Texture2D(picture.width, picture.height, TextureFormat.RGBA32, false); RenderTexture.active = words; over.ReadPixels(new Rect(0, 0, picture.width, picture.height), 0, 0); RenderTexture.active = null; var a = tex.GetPixels32(); var b = over.GetPixels32();
            byte Mix(byte under, byte on, float clear) => (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.LinearToGammaSpace(Mathf.GammaToLinearSpace(on / 255f) + Mathf.GammaToLinearSpace(under / 255f) * clear) * 255f), 0, 255);
            for (int i = 0; i < a.Length; i++) { if (b[i].a == 0) continue; float c = 1f - b[i].a / 255f; a[i] = new Color32(Mix(a[i].r, b[i].r, c), Mix(a[i].g, b[i].g, c), Mix(a[i].b, b[i].b, c), 255); } tex.SetPixels32(a); Destroy(over);
        }
        void LateUpdate()
        {
            if (wanted.Count > 0 && words == null && !always) { words = new RenderTexture(picture.width, picture.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var p = Resources.Load<UnityEngine.UIElements.PanelSettings>("Panel"); p.targetTexture = words; p.clearColor = true; p.colorClearValue = Color.clear; wordsAt = Time.frameCount + 4; }
            if (words != null && Time.frameCount < wordsAt) return;
            if (!always && wanted.Count == 0) return; if (cam == null || !cam.isActiveAndEnabled) cam = Camera.main; if (cam == null) return;
            var q = new RenderPipeline.StandardRequest { destination = picture }; if (RenderPipeline.SupportsRenderRequest(cam, q)) RenderPipeline.SubmitRenderRequest(cam, q);
            if (wanted.Count > 0) { var tex = new Texture2D(picture.width, picture.height, TextureFormat.RGB24, false); RenderTexture.active = picture; tex.ReadPixels(new Rect(0, 0, picture.width, picture.height), 0, 0); RenderTexture.active = null; if (words != null) Words(tex); File.WriteAllBytes(wanted.Dequeue(), tex.EncodeToJPG(90)); Destroy(tex); }
            if (always) { waiting.Enqueue(AsyncGPUReadback.Request(picture, 0, 0, 1, 0, 1, 0, 1)); if (waiting.Count > 2) waiting.Dequeue().WaitForCompletion(); }
        }
    }
}
