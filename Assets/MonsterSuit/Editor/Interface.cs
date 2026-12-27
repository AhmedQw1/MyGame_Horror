using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>Everything outside the map itself: the screen settings, the object that runs the network, and the room behind the main menu.</summary>
    public static class Interface
    {
        public const string MenuPath = "Assets/MonsterSuit/Scenes/Menu.unity"; const string Res = "Assets/MonsterSuit/Resources";

        public static void Build() { Folder(Res); Sounds.Build(); Panel(); Game(); Menu(); Card(); Scenes(); }

        static void Panel()
        {
            string path = Res + "/Panel.asset"; var p = AssetDatabase.LoadAssetAtPath<PanelSettings>(path); if (p == null) { p = ScriptableObject.CreateInstance<PanelSettings>(); AssetDatabase.CreateAsset(p, path); }
            p.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Res + "/Theme.tss"); p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1920, 1080); p.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; p.match = 1f; p.sortingOrder = 10; EditorUtility.SetDirty(p);
        }

        static void Game()
        {
            var g = new GameObject("Game"); var net = g.AddComponent<NetworkManager>(); var utp = g.AddComponent<UnityTransport>(); g.AddComponent<Session>(); utp.MaxConnectAttempts = 12; utp.ConnectTimeoutMS = 700; utp.DisconnectTimeoutMS = 12000; utp.HeartbeatTimeoutMS = 500;
            string listPath = Root + "/Prefabs/Network list.asset"; var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(listPath); if (list == null) { list = ScriptableObject.CreateInstance<NetworkPrefabsList>(); AssetDatabase.CreateAsset(list, listPath); }
            foreach (var q in list.PrefabList.ToArray()) list.Remove(q); list.Add(new NetworkPrefab { Prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Player.prefab") }); EditorUtility.SetDirty(list);
            net.NetworkConfig = new NetworkConfig { NetworkTransport = utp, TickRate = 30, ConnectionApproval = true, EnableSceneManagement = true, ClientConnectionBufferTimeout = 12, LoadSceneTimeOut = 180 }; net.NetworkConfig.Prefabs.NetworkPrefabsLists.Clear(); net.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(list); net.RunInBackground = true;
            PrefabUtility.SaveAsPrefabAsset(g, Res + "/Game.prefab"); Object.DestroyImmediate(g);
        }

        /// <summary>A short piece of the factory at night: suits come out of the dark on the rail, pass under one lamp, and leave again.</summary>
        static void Menu()
        {
            Fresh(); var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.012f, 0.015f, 0.02f); RenderSettings.skybox = null; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = AssetDatabase.LoadAssetAtPath<Cubemap>(Root + "/Prefabs/Dark.cubemap");
#if !VOLUMETRIC_FOG
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.05f; RenderSettings.fogColor = new Color(0.014f, 0.018f, 0.022f);
#endif
            var o = new Vector3(200, 0, 0); level = new GameObject("Backdrop").transform; Shell.lamps = Body("Lamps", level); var mid = o + Vector3.up; Vector3 P(float x, float y, float z) => o + new Vector3(x, y, z);
            Face(Mat("floor hall"), P(0, 0, 2), Vector3.right * 30, Vector3.forward * 18, mid, 2); Face(Mat("wall green brick"), P(0, 0.9f, 7), Vector3.right * 30, Vector3.up * 1.8f, mid, 2); Face(Mat("wall brick"), P(0, 3.9f, 7), Vector3.right * 30, Vector3.up * 4.2f, mid, 2); Face(Mat("ceiling sheet"), P(0, 6, 2), Vector3.right * 30, Vector3.back * 18, mid, 2); Beam("iron", P(0, 1.8f, 6.98f), new Vector3(30, 0.06f, 0.05f), null, 0);
            foreach (var x in new[] { -9f, -3f, 3f, 9f }) { Beam("girder", P(x, 3, 6.3f), new Vector3(0.24f, 6, 0.24f)); Beam("yellow", P(x, 0.5f, 6.3f), new Vector3(0.27f, 1f, 0.27f)); Girder("girder", P(x, 5.5f, 7), P(x, 5.5f, -6), 0.3f); }
            // the rail with its yellow edge
            Girder("iron", P(-15, 3.16f, 2.2f), P(15, 3.16f, 2.2f), 0.16f, 0.12f); Beam("yellow", P(0, 3.27f, 2.2f), new Vector3(30, 0.05f, 0.14f)); for (float x = -14; x < 15; x += 3.4f) Tube("iron", new[] { P(x, 3.3f, 2.2f), P(x, 6, 2.2f) }, 0.02f, 6, 0);
            for (int i = 0; i < 5; i++) { float x = -8.4f + i * 4.2f; Put("sewing", P(x, 0, 5.2f), 180 + (i * 37 % 20) - 10); } Put("folding_wooden_stool", P(-4f, 0, 4.3f), 30); Put("cardboard_box_01", P(4.6f, 0, 5.9f), 12); Put("throw_pillows_01", P(5.6f, 0, 5.6f), 80); Put("dressform", P(7.4f, 0, 5.7f), 200); Put("Sheet_0", P(1.3f, 0, 6.1f), Quaternion.Euler(0, 160, 0), Vector3.one, true, At.Floor, "cloth white thin"); Put("wooden_crate_01", P(-6.4f, 0, 5.9f), 20);
            Put("hanging_industrial_lamp", P(3.1f, 5.2f, 1.6f), 0, 1, false, At.Top); Tube("cable", new[] { P(3.1f, 6, 1.6f), P(3.1f, 5.1f, 1.6f) }, 0.012f, 5, 0, 0); Shell.Red(o.x - 6.4f, 3.4f, 6.97f, 180, 7); Save("Menu room", level, false);
            var lamp = Shell.Glow("Menu lamp", P(3.1f, 3.78f, 1.6f), Styles.Lamp, 46, 13, Lamp.Kind.Always, true); lamp.bulb.type = LightType.Spot; lamp.bulb.spotAngle = 112; lamp.bulb.innerSpotAngle = 40; lamp.bulb.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
            var back = new GameObject("Window light").AddComponent<Light>(); back.transform.SetParent(level); back.transform.SetPositionAndRotation(P(9.5f, 5.6f, 6.2f), Quaternion.Euler(38, 232, 0)); back.type = LightType.Spot; back.spotAngle = 64; back.innerSpotAngle = 20; back.range = 24; back.intensity = 90; back.color = Styles.Moon; back.shadows = LightShadows.Soft; var bd = back.gameObject.AddComponent<UniversalAdditionalLightData>(); bd.renderingLayers = uint.MaxValue;
#if VOLUMETRIC_FOG
            bd.affectsVolumetricFog = true;
#endif
            var show = new GameObject("Show").AddComponent<MenuShow>(); show.transform.position = o; show.lamp = lamp; string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" }; show.suits = Enumerable.Range(0, 9).Select(i => { var s = Body("Suit " + i, show.transform); var m = Model(kinds[(i * 2 + i / 3) % 3] + "_Hung", s, P(0, 0, 0)); m.localPosition = new Vector3(0, -2.2f, 0.06f); foreach (var r in m.GetComponentsInChildren<Renderer>()) { r.renderingLayerMask = 1u; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } return s; }).ToArray();
            var hush = Works.Person("Hush", show.transform); show.hush = hush; hush.transform.localPosition = new Vector3(-1.2f, 0, 5.7f);
            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); Factory.Eye(cam); cam.fieldOfView = 46; cam.transform.SetPositionAndRotation(P(0.2f, 1.45f, -4.6f), Quaternion.Euler(-2.5f, 6f, 0)); show.eye = cam.transform; Factory.Volumes(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene, MenuPath);
        }

        /// <summary>The card of the first map. It is only written when there is none, so changes made in the inspector stay.</summary>
        public static void Card()
        {
            string path = Res + "/Maps/CostumeWorks.asset"; Folder(Res + "/Maps"); if (AssetDatabase.LoadAssetAtPath<MapCard>(path) != null) return; var c = ScriptableObject.CreateInstance<MapCard>(); c.about = "A sewing factory that has been closed for years. Its last foreman never went home, and he still checks everybody who wears a suit. Bring back the power, do the orders that came in, and drive away."; c.picture = AssetDatabase.LoadAssetAtPath<Texture2D>(Res + "/Pictures/Map1.jpg"); AssetDatabase.CreateAsset(c, path); AssetDatabase.SaveAssets();
        }

        /// <summary>Every map that has a card, in the order of the menu. This is what makes a new map part of the game.</summary>
        public static string[] AllScenes()
        {
            var list = new List<string> { MenuPath }; foreach (var c in AssetDatabase.FindAssets("t:MapCard").Select(g => AssetDatabase.LoadAssetAtPath<MapCard>(AssetDatabase.GUIDToAssetPath(g))).Where(c => c != null).OrderBy(c => c.place)) { string p = AssetDatabase.FindAssets(c.scene + " t:Scene").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(s => Path.GetFileNameWithoutExtension(s) == c.scene); if (p == null) Debug.LogError("[MonsterSuit] the card of " + c.title + " names a scene that does not exist: " + c.scene); else if (!list.Contains(p)) list.Add(p); } return list.ToArray();
        }
        public static void Scenes()
        {
            var mine = AllScenes(); var now = EditorBuildSettings.scenes; var want = mine.Select(s => new EditorBuildSettingsScene(s, true)).Concat(now.Where(s => !mine.Contains(s.path))).ToArray(); if (!now.Select(s => s.path).SequenceEqual(want.Select(s => s.path))) EditorBuildSettings.scenes = want;
        }
        /// <summary>A new or changed card puts its map into the build by itself.</summary>
        class Watch : AssetPostprocessor { static void OnPostprocessAllAssets(string[] made, string[] gone, string[] moved, string[] from) { if (made.Concat(gone).Concat(moved).Any(p => p.Contains("/Resources/Maps/"))) EditorApplication.delayCall += Scenes; } }

        /// <summary>For an older project: brings in what playing together needs, without building any map again.</summary>
        [MenuItem("Monster Suit/Prepare playing together")]
        public static void Online() { Folder(Res); Game(); Card(); Scenes(); AssetDatabase.SaveAssets(); Debug.Log("[MonsterSuit] ready to play together, maps: " + string.Join(", ", AllScenes().Skip(1).Select(Path.GetFileNameWithoutExtension))); }

        /// <summary>One picture of the menu room, to judge it without starting the game.</summary>
        public static void Shot()
        {
            var a = System.Environment.GetCommandLineArgs(); string dir = a[System.Array.IndexOf(a, "-shotdir") + 1]; Directory.CreateDirectory(dir); Setup.Layers(); EditorSceneManager.OpenScene(MenuPath); QualitySettings.SetQualityLevel(System.Array.IndexOf(QualitySettings.names, "High"), true); var show = Object.FindAnyObjectByType<MenuShow>(); show.Place(0.4f);
            var cam = Camera.main; var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32); var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false); cam.targetTexture = rt; for (int i = 0; i < 14; i++) cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply(); File.WriteAllBytes(dir + "/menu.jpg", tex.EncodeToJPG(90)); Debug.Log("[MonsterSuit] menu picture");
        }

        [MenuItem("Monster Suit/Build the game for Windows")]
        public static void Export() { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-out"); Export(i >= 0 ? a[i + 1] : "Builds/MonsterSuit/MonsterSuit.exe"); }
        /// <summary>True when the game was made.</summary>
        public static bool Export(string to)
        {
            var a = System.Environment.GetCommandLineArgs(); Release.Identity(); Setup.Layers(); if (System.Array.IndexOf(a, "-testmap") >= 0) NewMap.Test(); var scenes = AllScenes(); foreach (var s in scenes) if (!File.Exists(s)) { Debug.LogError("[MonsterSuit] scene is missing: " + s); return false; }
            EditorSceneManager.OpenScene(Factory.ScenePath); if (!Factory.HasBounce()) { Debug.LogError("[MonsterSuit] error: the map does not know its bounced light. No game was made."); return false; }
            Factory.Sharp();
            var watch = System.Diagnostics.Stopwatch.StartNew(); var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = scenes, locationPathName = to, target = BuildTarget.StandaloneWindows64, options = System.Array.IndexOf(a, "-clean") >= 0 ? BuildOptions.CleanBuildCache : System.Array.IndexOf(a, "-dev") >= 0 ? BuildOptions.Development : BuildOptions.None }); Debug.Log("[MonsterSuit] game " + r.summary.result + ", errors " + r.summary.totalErrors + ", MB " + r.summary.totalSize / 1048576 + ", seconds " + watch.ElapsedMilliseconds / 1000 + "\n" + string.Join("\n", r.steps.Where(q => q.duration.TotalSeconds > 4).Select(q => "  " + new string(' ', q.depth * 2) + q.name + " " + (int)q.duration.TotalSeconds + " s"))); return r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
        }
    }
}
