using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>Photographs the game's own firs as one long row. The forest on the horizon is made of this picture.</summary>
    public static class Treeline
    {
        [MenuItem("Monster Suit/Photograph the row of trees")]
        public static void Photograph()
        {
            const int W = 2048, H = 512; if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.8f, 0.8f, 0.8f); RenderSettings.fog = false; var rnd = new System.Random(12); float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble());
            // Trees that reach over one end come in again at the other, so rows can stand side by side.
            for (int i = 0; i < 58; i++) { var x = i * 64f / 58 + R(-0.8f, 0.8f); float size = R(0.62f, 1.02f) * (i % 9 == 4 ? 1.08f : 1f), z = R(0, 10), yaw = R(0, 360); int kind = rnd.Next(4); foreach (var o in new[] { -64f, 0f, 64f }) { if (x + o < -8 || x + o > 72) continue; var t = Art.Model("Fir" + kind + "_1", null, new Vector3(x + o, 0, z), yaw, size, false); float tall = t.GetComponentsInChildren<Renderer>().Max(r => r.bounds.max.y); if (tall > 15.4f) t.localScale *= 15.4f / tall; } }
            var cam = new GameObject("Eye").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 8; cam.aspect = 4; cam.transform.position = new Vector3(32, 8, -30); cam.farClipPlane = 80; cam.clearFlags = CameraClearFlags.SolidColor; cam.allowHDR = false; cam.allowMSAA = false; var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.antialiasing = AntialiasingMode.None;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; Color[] Take(Color back) { cam.backgroundColor = back; for (int i = 0; i < 4; i++) cam.Render(); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); return t.GetPixels(); }
            // Once in front of black and once in front of white: where both are the same, there is a tree.
            var a = Take(Color.black); var b = Take(Color.white); var mean = Color.black; int n = 0; var p = new Color[a.Length]; for (int i = 0; i < p.Length; i++) { float see = Mathf.Clamp01(1 - (b[i].g - a[i].g)); p[i] = a[i]; p[i].a = see > 0.5f ? 1 : 0; if (see > 0.5f) { mean += a[i]; n++; } } mean /= Mathf.Max(n, 1); for (int i = 0; i < p.Length; i++) if (p[i].a == 0) { p[i] = mean; p[i].a = 0; }
            var o2 = new Texture2D(W, H, TextureFormat.RGBA32, false); o2.SetPixels(p); string path = Art.ArtRoot + "Props/Treeline_color.png"; File.WriteAllBytes(path, o2.EncodeToPNG()); AssetDatabase.ImportAsset(path); Debug.Log("[MonsterSuit] row of trees: " + n * 100 / p.Length + "% covered, mean " + mean);
        }
    }
}
