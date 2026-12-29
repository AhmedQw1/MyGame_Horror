using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>Builds the Costume Works from scratch, so the map can be changed in one place and made again.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Factory
    {
        public const string ScenePath = Art.Root + "/Scenes/Map01_CostumeWorks.unity", LightDir = Art.Root + "/Settings/Light";
        const string PowerOff = "Power off", PowerOn = "Power on";
        static readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
        static void Say(string s) => Debug.Log("[MonsterSuit] " + s + " (" + (clock.ElapsedMilliseconds / 1000f).ToString("0.0") + " s)");

        [MenuItem("Monster Suit/Rebuild the Costume Works")]
        public static void Build()
        {
            clock.Restart(); Setup.Run(); Say("quality levels ready");
            Art.Fresh(); Art.Folder(Art.Root + "/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(scene, ScenePath);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; 
#if !VOLUMETRIC_FOG
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.03f; RenderSettings.fogColor = new Color(0.018f, 0.022f, 0.026f);
#endif
            RenderSettings.skybox = null;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = Dark(); RenderSettings.reflectionIntensity = 1f;
            Art.level = new GameObject("Level").transform; Shell.lamps = Art.Body("Lamps", Art.level);
            Shell.Build(); Furnish.Build(); Say("rooms and furniture"); Art.saved.Clear(); Art.Save("Costume Works", Art.level); var pieces = Art.saved.ToList(); Say("joined");
            Moon(); Fills(); Probes(); Volumes(); Outside.Build(); Say("road, forest and the grounds"); Works.Build(); Works.Sights(pieces); Say("doors, items and people"); if (!Link(scene)) Debug.LogWarning("[MonsterSuit] no bounced light yet, bake it");
            var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); Eye(cam); cam.transform.SetPositionAndRotation(new Vector3(-10.8f, 5.6f, 6f), Quaternion.Euler(16, 118, 0));
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene, ScenePath);
            if (!EditorBuildSettings.scenes.Any(s => s.path == ScenePath)) EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets(); Say("map saved"); Interface.Build(); Say("menu and game object");
            Check.Run(); // looks for anything floating, sunken, clipping, hidden or out of scale
        }

        public static void Eye(Camera cam)
        {
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.012f, 0.02f, 0.034f); cam.nearClipPlane = 0.06f; cam.farClipPlane = 80f; cam.fieldOfView = 72f; cam.allowHDR = true;
            var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; d.antialiasingQuality = AntialiasingQuality.High; d.dithering = true; d.stopNaN = true;
        }

        /// <summary>The night sky as a small picture on a cube, for puddles, glass and paint outside. The same colors as in Sky.shader, with the moon as a soft spot.</summary>
        public static Cubemap NightSky()
        {
            string path = Art.Root + "/Prefabs/Night sky.cubemap"; AssetDatabase.DeleteAsset(path); const int n = 64; var c = new Cubemap(n, TextureFormat.RGBAHalf, true) { name = "Night sky" }; var moon = new Vector3(0.498f, 0.454f, 0.739f).normalized;
            foreach (CubemapFace f in System.Enum.GetValues(typeof(CubemapFace)))
            {
                if (f == CubemapFace.Unknown) continue; var px = new Color[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2 - 1, v = 1 - (y + 0.5f) / n * 2; var d = (f switch { CubemapFace.PositiveX => new Vector3(1, v, -u), CubemapFace.NegativeX => new Vector3(-1, v, u), CubemapFace.PositiveY => new Vector3(u, 1, -v), CubemapFace.NegativeY => new Vector3(u, -1, v), CubemapFace.PositiveZ => new Vector3(u, v, 1), _ => new Vector3(-u, v, -1) }).normalized;
                    float up = Mathf.Pow(Mathf.Clamp01(d.y), 0.55f), m = Mathf.Clamp01(Vector3.Dot(d, moon)), cloud = Mathf.PerlinNoise(d.x / (Mathf.Abs(d.y) + 0.3f) * 1.4f + 20, d.z / (Mathf.Abs(d.y) + 0.3f) * 1.4f + 20); var q = Color.Lerp(new Color(0.030f, 0.050f, 0.078f), new Color(0.010f, 0.018f, 0.034f), up) * (0.65f + 0.8f * cloud) + new Color(0.30f, 0.48f, 0.78f) * (Mathf.Pow(m, 60) * 0.35f + Mathf.Pow(m, 8) * 0.05f + Mathf.Pow(m, 900) * 1.6f); if (d.y < 0) q *= Mathf.Lerp(1f, 0.25f, Mathf.Clamp01(-d.y * 4)); q.a = 1; px[y * n + x] = q;
                }
                c.SetPixels(px, f);
            }
            c.SmoothEdges(2); c.Apply(true); c.wrapMode = TextureWrapMode.Clamp; AssetDatabase.CreateAsset(c, path); return c;
        }

        internal static Cubemap Dark()
        {
            string path = Art.Root + "/Prefabs/Dark.cubemap"; Art.Folder(Art.Root + "/Prefabs"); var c = AssetDatabase.LoadAssetAtPath<Cubemap>(path); if (c != null) return c;
            c = new Cubemap(16, TextureFormat.RGBAHalf, false); foreach (CubemapFace f in System.Enum.GetValues(typeof(CubemapFace))) if (f != CubemapFace.Unknown) c.SetPixels(Enumerable.Repeat(f == CubemapFace.PositiveY ? new Color(0.02f, 0.03f, 0.045f) : new Color(0.008f, 0.01f, 0.012f), 256).ToArray(), f);
            c.Apply(); AssetDatabase.CreateAsset(c, path); return c;
        }

        static void Moon()
        {
            var l = new GameObject("Moon").AddComponent<Light>(); l.transform.rotation = OpenAir.moonTurn; l.type = LightType.Directional; l.color = Styles.Moon; l.intensity = OpenAir.moonlight; l.shadows = LightShadows.Soft; l.lightmapBakeType = LightmapBakeType.Mixed; l.bounceIntensity = 1.6f; l.shadowStrength = 1f; l.shadowBias = 0.25f; l.shadowNormalBias = 0.25f;
            // Only this layer. The engine hands the mask of its main light over as a fraction with 24 bits: "every layer" became a number that fits none, and the moon lit nothing but the mist.
            var d = l.gameObject.AddComponent<UniversalAdditionalLightData>(); d.renderingLayers = Map.Moonlit; d.usePipelineSettings = false;
#if VOLUMETRIC_FOG
            d.affectsVolumetricFog = true;
#endif
            RenderSettings.sun = l;
        }

        /// <summary>The soft light between the lamps. It leans to stage blue, so the pools of lamp gold stand out and no wall is ever plain black.</summary>
        static void Fills() { Shell.Fill(false, new Color(0.42f, 0.62f, 0.86f), 0.6f); Shell.Fill(true, new Color(0.6f, 0.74f, 0.92f), 0.55f); }

        /// <summary>Tells the map where its bounced light is. The editor does this by itself only while it bakes. A map that was built again afterwards did not know its light: it was packed with the game, but nobody ever loaded it, and every wall away from a lamp stayed flat dark blue (all of 0.3.0).</summary>
        public static bool Link(UnityEngine.SceneManagement.Scene scene)
        {
            var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"); if (set == null) return false; var d = Object.FindObjectsByType<ProbeVolumePerSceneData>(FindObjectsInactive.Include).FirstOrDefault(); if (d == null) { var g = new GameObject("ProbeVolumePerSceneData"); UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(g, scene); d = g.AddComponent<ProbeVolumePerSceneData>(); }
            var s = new SerializedObject(d); s.FindProperty("serializedBakingSet").objectReferenceValue = set; s.FindProperty("sceneGUID").stringValue = AssetDatabase.AssetPathToGUID(ScenePath); s.ApplyModifiedPropertiesWithoutUndo(); return HasBounce();
        }
        /// <summary>Is the open map linked with bounced light for both power states?</summary>
        /// <summary>Tells every mesh made by code how large its picture lies on it. Without that the loader takes one meter for every picture and leaves walls, floors and signs a step too coarse.</summary>
        public static void Sharp()
        {
            int all = 0, changed = 0; var by = new List<float>(); void One(Mesh m, bool asset) { if (m == null || !m.isReadable || m.uv.Length == 0) return; all++; float old = m.GetUVDistributionMetric(0); m.RecalculateUVDistributionMetrics(); float now = m.GetUVDistributionMetric(0); by.Add(now); if (Mathf.Abs(now - old) <= 0.01f * Mathf.Abs(old)) return; changed++; if (asset) EditorUtility.SetDirty(m); }
            foreach (var path in AssetDatabase.FindAssets("t:Mesh", new[] { Art.Root + "/Prefabs", Art.Root + "/Resources" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().Where(p => p.EndsWith(".asset"))) foreach (var m in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>()) One(m, true);
            int loose = 0; foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include)) if (f.sharedMesh != null && !AssetDatabase.Contains(f.sharedMesh)) { loose++; One(f.sharedMesh, false); }
            AssetDatabase.SaveAssets(); by.Sort(); Debug.Log("[MonsterSuit] sharp pictures: " + all + " meshes, " + changed + " told anew, " + loose + " only in the scene" + (by.Count > 0 ? ", size of a picture low " + by[by.Count / 10].ToString("0.00") + " middle " + by[by.Count / 2].ToString("0.00") + " high " + by[by.Count * 9 / 10].ToString("0.00") : ""));
        }
        public static bool HasBounce() { var d = Object.FindObjectsByType<ProbeVolumePerSceneData>(FindObjectsInactive.Include).FirstOrDefault(); var set = d != null ? d.bakingSet : null; return set != null && new SerializedObject(d).FindProperty("sceneGUID").stringValue == AssetDatabase.AssetPathToGUID(ScenePath) && Baked(set, PowerOff) && Baked(set, PowerOn); }
        /// <summary>The set's own question (HasBakedData) says no as long as nothing has been drawn, so its list is read directly.</summary>
        static bool Baked(ProbeVolumeBakingSet set, string state) => typeof(ProbeVolumeBakingSet).GetField("scenarios", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.GetValue(set) is System.Collections.IDictionary d && d.Contains(state);

        /// <summary>Only the light again, on the map as it is: the soft fill, the red lamps, the styles and the bounced light.</summary>
        [MenuItem("Monster Suit/Light the Costume Works again")]
        public static void Relight()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; var scene = EditorSceneManager.OpenScene(ScenePath); foreach (var n in new[] { "Fill power off", "Fill power on" }) { var g = GameObject.Find(n); if (g != null) Object.DestroyImmediate(g); } Fills();
            foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include)) if (l.name == "Emergency lamp") l.bulb.color = Styles.Emergency;
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); Bake(); Shots();
        }

        /// <summary>Only evens out the bounced light that is there. Only once after a bake: every time makes it softer.</summary>
        public static void Smooth() { EditorSceneManager.OpenScene(ScenePath); Say(Calm.Smooth(AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"))); AssetDatabase.SaveAssets(); }

        /// <summary>Changes nothing: says how even the light is, and finds a place to look at every kind of thing (-out file).</summary>
        public static void Survey() { EditorSceneManager.OpenScene(ScenePath); Say(Calm.Smooth(AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"), 0)); Check.Views(); }

        /// <summary>-rooms Office,Break -state "Power on": the points of light of these rooms as tables.</summary>
        public static void Table() { var a = System.Environment.GetCommandLineArgs().ToList(); string Of(string k, string d) { int i = a.IndexOf(k); return i >= 0 ? a[i + 1] : d; } EditorSceneManager.OpenScene(ScenePath); var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"); foreach (var r in Of("-rooms", "Office").Split(',')) File.WriteAllLines(Of("-to", "Library") + "/Light of " + r + ".txt", Calm.Table(set, r, Of("-state", PowerOn))); }

        /// <summary>-at "x,y,z;x,y,z": everything solid within arm's reach of a place, and what is straight below it.</summary>
        public static void Near()
        {
            var a = System.Environment.GetCommandLineArgs().ToList(); EditorSceneManager.OpenScene(ScenePath); Physics.SyncTransforms(); var c = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var s in a[a.IndexOf("-at") + 1].Split(';'))
            {
                var n = s.Split(',').Select(q => float.Parse(q, c)).ToArray(); var p = new Vector3(n[0], n[1], n[2]); var hits = Physics.RaycastAll(p + Vector3.up * 0.3f, Vector3.down, 40).OrderBy(h => h.distance).Select(h => h.collider.name + " " + (p.y + 0.3f - h.distance).ToString("0.00", c));
                Debug.Log("[MonsterSuit] NEAR " + s + " below: " + string.Join(", ", hits)); foreach (var h in Physics.OverlapCapsule(p + Vector3.up * 0.3f, p + Vector3.up * 1.4f, 0.6f)) Debug.Log("[MonsterSuit] NEAR " + s + "   " + h.name + " in " + h.transform.parent?.name + " " + h.GetType().Name + (h.isTrigger ? " trigger" : "") + " " + h.bounds.min.ToString("0.00") + " to " + h.bounds.max.ToString("0.00"));
            }
        }

        /// <summary>Writes down how much bounced light every room has.</summary>
        public static void Measure()
        {
            EditorSceneManager.OpenScene(ScenePath); var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(LightDir + "/Bounce.asset"); foreach (var l in Calm.Rooms(set)) Debug.Log("[MonsterSuit] BOUNCE " + l);
        }

        static void Probes()
        {
            // Bounced light lives in a grid of small probes, finer inside the building.
            var pv = new GameObject("Bounced light").AddComponent<ProbeVolume>(); pv.mode = ProbeVolume.Mode.Local; pv.transform.position = new Vector3(2, 2.25f, 14); pv.size = new Vector3(50, 14.5f, 72); pv.fillEmptySpaces = false; pv.overridesSubdivLevels = false;
            foreach (var r in Map.rooms)
            {
                if (r.open && r.name != "Yard" || r.name == "Throat") continue;
                var p = new GameObject("Mirror " + r.name).AddComponent<ReflectionProbe>(); p.transform.position = r.Center + Vector3.up * Mathf.Min(r.h * 0.45f, 2.6f);
                p.mode = ReflectionProbeMode.Custom; p.resolution = 128; p.hdr = true; p.boxProjection = true; p.size = new Vector3(r.x1 - r.x0 + 0.1f, r.h + 0.4f, r.z1 - r.z0 + 0.1f); p.center = r.Center + Vector3.up * r.h / 2 - p.transform.position; p.blendDistance = 0.4f; p.importance = r.index; p.nearClipPlane = 0.1f; p.farClipPlane = 60f; p.clearFlags = ReflectionProbeClearFlags.SolidColor; p.backgroundColor = new Color(0.01f, 0.016f, 0.026f);
                p.gameObject.AddComponent<Mirror>();
            }
        }

        public static void Volumes(bool asTheyAre = false)
        {
            var v = new GameObject("Look").AddComponent<Volume>(); v.isGlobal = true; var looks = Enumerable.Range(0, 4).Select(i => asTheyAre ? Setup.Now(i) : Setup.Look(i)).ToArray(); v.sharedProfile = looks[2]; var book = v.gameObject.AddComponent<LookBook>(); book.profiles = looks; book.style = Styles.Over(v.transform);
        }

        // ---------- baking ----------

        /// <summary>Works out the bounced light twice: with the power off and with the power on. The game fades from one to the other.</summary>
        public static void Bake()
        {
            clock.Restart(); var scene = EditorSceneManager.OpenScene(ScenePath); Art.Folder(LightDir); string guid = AssetDatabase.AssetPathToGUID(ScenePath), path = LightDir + "/Bounce.asset";
            var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(path);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<ProbeVolumeBakingSet>(); typeof(ProbeVolumeBakingSet).GetMethod("SetDefaults", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(set, null); AssetDatabase.CreateAsset(set, path);
                set.TryAddScene(guid); foreach (var old in set.lightingScenarios.ToArray()) if (old != PowerOff) { set.TryAddScenario(PowerOff); set.RemoveScenario(old); } set.TryAddScenario(PowerOn);
            }
            set.minDistanceBetweenProbes = 1f; set.simplificationLevels = 2; EditorUtility.SetDirty(set); AssetDatabase.SaveAssets(); Say("scenarios " + string.Join(", ", set.lightingScenarios) + ", scenes " + set.sceneGUIDs.Count);
            string ls = LightDir + "/Baking.lighting"; var s = AssetDatabase.LoadAssetAtPath<LightingSettings>(ls); if (s == null) { s = new LightingSettings(); AssetDatabase.CreateAsset(s, ls); }
            s.bakedGI = true; s.realtimeGI = false; s.mixedBakeMode = MixedLightingMode.IndirectOnly; s.lightmapper = LightingSettings.Lightmapper.ProgressiveCPU; s.directSampleCount = 16; s.indirectSampleCount = 256; s.environmentSampleCount = 64; s.maxBounces = 4; s.lightProbeSampleCountMultiplier = 4; s.albedoBoost = 1.3f; s.indirectScale = 1f; Lightmapping.lightingSettings = s;
            ProbeReferenceVolume.instance.SetActiveBakingSet(set);
            var keep = typeof(UnityEngine.Rendering.AdaptiveProbeVolumes).GetField("s_IsFreezingPlacement", BindingFlags.NonPublic | BindingFlags.Static);
            foreach (var on in new[] { false, true })
                {
                    // The second state must use exactly the points of the first. Placed anew, they came out different (a lit bulb counts as a thing, a dark one does not), and the first state was read at the wrong places: colored squares on every wall.
                    keep.SetValue(null, on); Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff; bool ok = Lightmapping.Bake(); Say("bounced light, power " + (on ? "on" : "off") + ": " + ok + ", has data " + set.HasBakedData(on ? PowerOn : PowerOff));
                }
            keep.SetValue(null, false); long Size(string state) => new FileInfo(LightDir + "/Bounce-" + state + ".CellData.bytes").Length; if (Size(PowerOff) != Size(PowerOn)) Debug.LogError("[MonsterSuit] LIGHT: the two power states are stored for different points: " + Size(PowerOff) + " and " + Size(PowerOn) + " bytes");
            Say(Calm.Smooth(set));
            foreach (var on in new[] { false, true })
            {
                Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff;
                foreach (var p in Object.FindObjectsByType<ReflectionProbe>(FindObjectsInactive.Exclude))
                {
                    string f = LightDir + "/" + p.name + (on ? " on" : " off") + ".exr"; var mode = p.mode; p.mode = ReflectionProbeMode.Baked; if (!Lightmapping.BakeReflectionProbe(p, f)) Debug.LogWarning("[MonsterSuit] no reflections for " + p.name); p.mode = mode;
                    AssetDatabase.ImportAsset(f); var c = AssetDatabase.LoadAssetAtPath<Cubemap>(f); var m = p.GetComponent<Mirror>(); if (on) m.on = c; else m.off = c; if (!on) p.customBakedTexture = c; EditorUtility.SetDirty(m);
                }
            }
            // Left on "power off", the state a night starts in. It was left on "power on" before, so the editor showed the light of lamps that were off.
            Power(false); ProbeReferenceVolume.instance.lightingScenario = PowerOff; EditorUtility.SetDirty(set); if (!Link(scene)) Debug.LogError("[MonsterSuit] the map has no bounced light"); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets(); Say("reflections, saved");
        }

        /// <summary>Shows a power state in the editor, where the lamps do not run.</summary>
        static void Power(bool on)
        {
            foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include))
            {
                bool burns = l.kind == Lamp.Kind.Always || (l.kind == Lamp.Kind.Main) == on; if (l.bulb != null) l.bulb.enabled = burns;
                if (l.glass != null) { var m = l.glass.sharedMaterials; m[l.slot] = burns ? l.on : l.off; l.glass.sharedMaterials = m; }
            }
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) if (l.lightmapBakeType == LightmapBakeType.Baked && l.transform.parent != null && l.transform.parent.name.StartsWith("Fill power")) l.enabled = l.transform.parent.name.EndsWith("on") == on;
            foreach (var p in Object.FindObjectsByType<Mirror>(FindObjectsInactive.Include)) { var c = on ? p.on : p.off; if (c != null) p.GetComponent<ReflectionProbe>().customBakedTexture = c; }
        }

        // ---------- pictures ----------

        static readonly (string, Vector3, Vector3)[] views =
        {
            ("merry fur", new Vector3(-0.6f, 1.65f, -1.6f), new Vector3(-6, 5, 0)), ("mouth", new Vector3(0.2f, 1.5f, 1.4f), new Vector3(8, 0, 0)), ("foyer", new Vector3(-11.2f, 1.65f, 23.6f), new Vector3(3, 66, 0)), ("theater", new Vector3(-7f, 1.65f, 29.6f), new Vector3(-3, 28, 0)), ("theater_balcony", new Vector3(-8f, 5.65f, 30.6f), new Vector3(12, 32, 0)), ("theater_stage", new Vector3(3f, 2.65f, 47.6f), new Vector3(2, 196, 0)), ("backstage", new Vector3(13.2f, 2.6f, 46.4f), new Vector3(8, 150, 0)), ("backstage_in", new Vector3(16f, 1.65f, 29.7f), new Vector3(3, 20, 0)),
            ("heads", new Vector3(12.9f, 1.7f, 28.2f), new Vector3(5, 140, 0)), ("laundry", new Vector3(-12.8f, 1.65f, 22.4f), new Vector3(4, 282, 0)), ("laundry_lines", new Vector3(-13f, 1.65f, 9.8f), new Vector3(2, 310, 0)), ("film", new Vector3(-13.4f, 5.65f, 10.2f), new Vector3(3, 2, 0)), ("booth", new Vector3(-4.2f, 5.65f, 23.8f), new Vector3(8, 52, 0)), ("cloak", new Vector3(2.8f, 1.65f, 22.4f), new Vector3(3, 104, 0)), ("machines", new Vector3(10.4f, -1.4f, 39f), new Vector3(3, 304, 0)), ("machines_mouth", new Vector3(-2.6f, -1.4f, 42.4f), new Vector3(2, 148, 0)), ("hidden", new Vector3(12.8f, -1.4f, 41f), new Vector3(6, 58, 0)), ("cellar", new Vector3(13f, 1.5f, 31.6f), new Vector3(28, 0, 0)),
            ("out_hill", new Vector3(-23.4f, 1.65f, 16.4f), new Vector3(-6, 306, 0)), ("out_hill2", new Vector3(-28f, 1.65f, 7f), new Vector3(-8, 338, 0)), ("out_lane", new Vector3(-34f, 1.65f, 53.6f), new Vector3(-3, 96, 0)), ("out_cake", new Vector3(28.6f, 1.65f, 24f), new Vector3(-5, 42, 0)), ("out_duck", new Vector3(33f, 1.65f, 20f), new Vector3(-5, 118, 0)), ("out_floats", new Vector3(24f, 1.65f, 45.5f), new Vector3(-3, 128, 0)), ("out_moon", new Vector3(27.6f, 1.65f, 17.5f), new Vector3(-4, 150, 0)), ("out_ravine", new Vector3(-45.6f, 1.65f, 30f), new Vector3(4, 250, 0)), ("out_river", new Vector3(52.6f, 1.65f, 40f), new Vector3(3, 70, 0)), ("out_train", new Vector3(-8f, 1.65f, 52f), new Vector3(-6, 24, 0)), ("out_path_gate", new Vector3(-16f, 1.65f, -42.4f), new Vector3(2, 268, 0)), ("out_path_hole", new Vector3(-30f, 1.65f, -42f), new Vector3(0, 2, 0)), ("out_path", new Vector3(-30f, 3.0f, -16f), new Vector3(0, 0, 0)), ("out_drop", new Vector3(-31f, 3.35f, 0.4f), new Vector3(4, 350, 0)), ("out_wall", new Vector3(-44f, 1.65f, 24f), new Vector3(-6, 92, 0)), ("out_back", new Vector3(20f, 1.65f, 57f), new Vector3(-6, 200, 0)),
            ("hall", new Vector3(-10.4f, 5.7f, 7.6f), new Vector3(24, 128, 0)), ("hall_floor", new Vector3(-9.6f, 1.65f, 1f), new Vector3(2, 96, 0)), ("break", new Vector3(-21.2f, 1.65f, -1.6f), new Vector3(6, 128, 0)), ("clock", new Vector3(-21.4f, 1.65f, 1.4f), new Vector3(3, 92, 0)),
            ("wash", new Vector3(-12.8f, 1.65f, 4.6f), new Vector3(6, 292, 0)), ("store", new Vector3(-7f, 1.65f, 10f), new Vector3(2, 28, 0)), ("fitting", new Vector3(11.2f, 1.65f, 10f), new Vector3(3, 318, 0)), ("dye", new Vector3(13f, 1.7f, -1.8f), new Vector3(4, 36, 0)),
            ("sewing", new Vector3(4.1f, 1.75f, 11.5f), new Vector3(38, 272, 0)), ("sewtop", new Vector3(3.2f, 2.5f, 11.6f), new Vector3(85, 270, 0)), ("boiler", new Vector3(13.2f, 1.65f, -4.4f), new Vector3(4, 138, 0)), ("pattern", new Vector3(3.2f, 1.65f, -9.8f), new Vector3(6, 148, 0)), ("dock", new Vector3(0.6f, 1.65f, -9.8f), new Vector3(2, 226, 0)), ("office", new Vector3(-12.8f, 5.65f, -0.8f), new Vector3(8, 226, 0)),
        };

        static string Arg(string name) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        static float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        public static void Shots()
        {
            clock.Restart(); Setup.Layers(); EditorSceneManager.OpenScene(ScenePath);
            // For trying things: only the outside is made again, in a few minutes, and the map itself is not saved.
            if (Arg("-outside") != null) { foreach (var n in new[] { "Road world", "Grounds" }) { var old = GameObject.Find(n); if (old != null) Object.DestroyImmediate(old); } Art.Fresh(); Shell.lamps = new GameObject("Lab lamps").transform; Art.level = Shell.lamps; Outside.Build(); Say("outside made again"); }
            string dir = Arg("-shotdir") ?? "Shots", only = Arg("-only"); int level = int.Parse(Arg("-level") ?? "2"); Directory.CreateDirectory(dir);
            QualitySettings.SetQualityLevel(System.Array.IndexOf(QualitySettings.names, Setup.names[level]), true); var book = Object.FindAnyObjectByType<LookBook>(); book.GetComponent<Volume>().sharedProfile = book.profiles[level];
            if (only != null && only.Contains("sew")) { var sew = Object.FindAnyObjectByType<SewOrder>(); foreach (var i in new[] { 1, 3, 8 }) sew.onTable[i].SetActive(true); } var cam = Camera.main; var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32); var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false); cam.targetTexture = rt;
            foreach (var on in (Arg("-power") ?? "off,on").Split(',').Select(q => q == "on"))
            {
                Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff; bool settle = true, open = false; var air = Object.FindAnyObjectByType<OpenAir>(FindObjectsInactive.Include); var sun = RenderSettings.sun; float bright = sun.intensity; var high = sun.transform.rotation; if (air != null) air.gameObject.SetActive(false);
                void Sky(bool show) { if (air == null) return; air.gameObject.SetActive(show); RenderSettings.skybox = show ? air.sky : null; OpenAir.Air(show, 0, 1); sun.intensity = show ? OpenAir.moonlight : bright; sun.transform.rotation = show ? OpenAir.moonTurn : high; }
                foreach (var (name, at, turn) in Arg("-look") == null ? views : Arg("-look").Split(';').Select(q => q.Split(',')).Select(q => q[1][0] == 'r' ? (q[0], Road.At(F(q[1].Substring(1)), F(q[2]), out var way) + Vector3.up * F(q[3]), new Vector3(F(q[4]), way.eulerAngles.y + F(q[5]), 0)) /* along the road: how far, how far beside it, how high */ : (q[0], new Vector3(F(q[1]), F(q[2]), F(q[3])), new Vector3(F(q[4]), F(q[5]), 0))).ToArray())
                {
                    if (only != null && !only.Split(',').Contains(name)) continue;
                    bool wide = name.StartsWith("out"); if (wide != open) { open = wide; settle = true; Sky(open); OpenAir.Set(cam, open); } cam.transform.SetPositionAndRotation(at, Quaternion.Euler(turn)); File.AppendAllText(dir + "/world.txt", string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0},{1:0.00},{2:0.00},{3:0.00},{4:0.00},{5:0.00}\n", name, at.x, at.y, at.z, turn.x, turn.y)); if (open && air != null) air.Breathe(at, true); for (int i = 0; i < (open ? settle ? 20 : 5 : settle ? 90 : 14); i++) { if (open && air != null) air.woods.Draw(cam); cam.Render(); } settle = false;
                    RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply(); File.WriteAllBytes(dir + "/" + name + (on ? "_on" : "_off") + ".jpg", tex.EncodeToJPG(90));
                }
            }
            Say("pictures");
        }

        public static void All() { Build(); Bake(); Shots(); }
        public static void Compile() => Say("compiled");
    }
}
