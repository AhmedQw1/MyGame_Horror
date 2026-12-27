using System.IO;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace MonsterSuit.EditorTools
{
    /// <summary>A test bench for the apron of Mr. Hush: every movement he has, without building the game. Counts what comes through and draws one strip of pictures for each movement.</summary>
    public static class ApronLab
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void Run()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); string dir = Arg("-out"); Directory.CreateDirectory(dir); RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.32f, 0.33f, 0.38f);
            var sun = new GameObject("Light").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.6f; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(38, 200, 0);
            var cam = new GameObject("Camera").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.45f, 0.5f, 0.55f); cam.fieldOfView = 27; const int P = 380; var rt = new RenderTexture(P, P, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt;
            var acts = new (string name, string clip, float speed, float pace)[] { ("still", "idle-subtle", 0, 1), ("walk", "walk-formal", 1.9f, 0.95f), ("search", "walk-formal", 2.7f, 1.35f), ("stride", "walk-large", 3.1f, 1.55f), ("chase", "sprint", 4.6f, 0.82f), ("sprint", "sprint", 5.6f, 1f), ("back", "walk-backwards", -1.5f, 0.75f), ("inspect", "tired-hunched", 0, 0.35f), ("grab", "zombie-idle", 0, 1), ("rail", "rope-hang", 3.6f, 0.7f), ("listen", "idle-listening", 0, 1), ("yell", "zombie-yell", 0, 0.9f), ("crouch", "crouch-idle", 0, 1) };
            Apron.Always = true; int bad = 0; float worst = 0; float rate = float.Parse(Arg("-rate") ?? "60"); string only = Arg("-only"); foreach (var a in acts)
            {
                if (only != null && !only.Split(',').Contains(a.name)) continue; var body = Works.Person("Hush", new GameObject("Bench").transform); var t = body.transform; t.position = Vector3.zero; t.rotation = Quaternion.identity; var animator = body.GetComponent<Animator>(); animator.applyRootMotion = false; animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; var clip = body.book.Get(a.clip); if (clip == null) { Debug.Log("[MonsterSuit] LAB no " + a.clip); Object.DestroyImmediate(body.gameObject); continue; } var graph = PlayableGraph.Create("lab"); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual); var play = AnimationClipPlayable.Create(graph, clip); play.SetApplyFootIK(true); play.SetSpeed(a.pace); var stand = AnimationClipPlayable.Create(graph, body.book.Get("idle-subtle")); var mix = AnimationMixerPlayable.Create(graph, 2); graph.Connect(stand, 0, mix, 0); graph.Connect(play, 0, mix, 1); mix.SetInputWeight(0, 1); AnimationPlayableOutput.Create(graph, "Body", animator).SetSourcePlayable(mix); graph.Play();
                var leather = Arg("-before") != null ? null : Apron.Find(animator); var check = new ApronCheck(t); int hits = 0, seen = 0, most = 0; int sunk = 0, sunkMost = 0; float deep = 0; Vector3 deepAt = default; float high = 0, quick = 0; Vector3 where = default; int frames = (int)(rate * 3f), shot = 0; var strip = new Texture2D(P * 6, P, TextureFormat.RGB24, false); string when = "", told = "";
                for (int i = 0; i < frames; i++)
                {
                    float dt = 1f / rate; t.position += t.forward * a.speed * dt; float w = Mathf.InverseLerp(rate * 0.5f, rate * 0.8f, i); mix.SetInputWeight(0, 1 - w); mix.SetInputWeight(1, w); graph.Evaluate(dt); if (clip.isLooping == false && play.GetTime() > clip.length) play.SetTime(clip.length); leather?.Follow(dt); if (i < rate * 0.7f) continue; if (leather != null) quick = Mathf.Max(quick, leather.Quick);
                    var (n, far, at) = check.Look(); seen++; var (sn, sf, sa) = check.Sunk(); if (sn > 0) sunk++; sunkMost = Mathf.Max(sunkMost, sn); if (sf > deep) { deep = sf; deepAt = sa; } if (n > 0) hits++; most = Mathf.Max(most, n); if (far > high) { high = far; where = at; when = i.ToString(); }
                    if (shot < 5 && i >= rate * 0.78f + shot * rate * 0.17f) { Shoot(shot, Arg("-side") != null ? 78 : shot % 2 == 0 ? 34 : -34); shot++; } if (n > 0 && far >= high) { Shoot(5, at.x > 0 ? 25 : -25); told = leather?.Tell(t.TransformPoint(at)); }
                    void Shoot(int k, float side)
                    {
                        // A body that is drawn several times in one frame of the editor shows its first pose every time. So a frozen copy is drawn.
                        var skin = t.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(q => q.sharedMesh.vertexCount).First(); var mesh = new Mesh(); skin.BakeMesh(mesh, true); var copy = new GameObject("Copy"); copy.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation); copy.transform.localScale = skin.transform.lossyScale; copy.AddComponent<MeshFilter>().sharedMesh = mesh; copy.AddComponent<MeshRenderer>().sharedMaterials = skin.sharedMaterials; skin.enabled = false;
                        var eye = t.position + Quaternion.AngleAxis(side, Vector3.up) * t.forward * 4.3f + Vector3.up * 1.15f; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(t.position + t.forward * 0.1f + Vector3.up * 0.95f - eye)); cam.Render(); RenderTexture.active = rt; strip.ReadPixels(new Rect(0, 0, P, P), P * k, 0); RenderTexture.active = null; skin.enabled = true; Object.DestroyImmediate(copy); Object.DestroyImmediate(mesh);
                    }
                }
                File.WriteAllBytes(Path.Combine(dir, a.name + ".jpg"), strip.EncodeToJPG(88)); bad += hits; worst = Mathf.Max(worst, high); Debug.Log("[MonsterSuit] LAB " + a.name + ": through in " + hits + " of " + seen + ", at most " + most + " points, " + (high * 100).ToString("0.0") + " cm at " + where.ToString("0.00") + " picture " + when + ", quickest " + (quick * 100).ToString("0.0") + " cm; leather in a leg in " + sunk + ", at most " + sunkMost + " points, " + (deep * 100).ToString("0.0") + " cm at " + deepAt.ToString("0.00")); if (Arg("-tell") != null) Debug.Log("[MonsterSuit] LAB tell " + a.name + " " + told); graph.Destroy(); Object.DestroyImmediate(body.gameObject); leather?.Drop();
            }
            Debug.Log("[MonsterSuit] LAB all: through in " + bad + ", worst " + (worst * 100).ToString("0.0") + " cm");
        }
    }
}
