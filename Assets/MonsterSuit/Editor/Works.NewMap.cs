using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Makes a small map that already works in every way: rooms, doors, lockers, the rail, Mr. Hush, empty suits, three orders and a way out.
    /// It is in the room list, online and in the tests from the first second. Then you change it into whatever the new map should be.
    /// </summary>
    public static partial class Works
    {
        public static string Starter(string title, string id, int least = 1, int most = 4, bool hidden = false)
        {
            string scene = "Map_" + new string(title.Where(char.IsLetterOrDigit).ToArray()), path = Root + "/Scenes/" + scene + ".unity"; if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null && !hidden) return "There is already a map with this name.";
            pack = "Maps/" + scene + " "; try { Make(title, id, least, most, hidden, scene, path); } finally { pack = ""; Map.Use(null); } return null;
        }

        static void Make(string title, string id, int least, int most, bool hidden, string scene, string path)
        {
            Fresh(); Folder(Root + "/Scenes"); Folder(Root + "/Prefabs/Maps"); Folder(Root + "/Prefabs/Parts/Maps"); var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(s, path);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.02f, 0.024f, 0.03f); RenderSettings.skybox = null; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = AssetDatabase.LoadAssetAtPath<Cubemap>(Root + "/Prefabs/Dark.cubemap");
#if !VOLUMETRIC_FOG
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.03f; RenderSettings.fogColor = new Color(0.018f, 0.022f, 0.026f);
#endif
            level = new GameObject("Level").transform; Shell.lamps = Body("Lamps", level); root = Body("Works", null);

            // 1. The night, and the plan of the rooms. Everything that asks "where am I" reads it from here.
            var night = Body("Night", root); var plan = night.gameObject.AddComponent<MapPlan>(); director = Net<GameDirector>(night);
            plan.rooms = new[] { Room(1, "Hall", "Workshop", -10, -8, 10, 8, 5), Room(2, "Break", "Break room", -18, -8, -10, 0, 3.4f), Room(3, "Store", "Store", 10, -8, 18, 8, 4), Room(4, "Back", "Back room", -18, 0, -10, 8, 3.4f) }; plan.rail = new[] { new Vector2(-7, 5), new Vector2(-7, -5), new Vector2(7, -5), new Vector2(7, 5) }; plan.fitting = new Vector3(7, 0, 5); plan.watchFrom = new Vector3(-9, 4, -7); plan.watchTurn = new Vector3(20, 50, 0); Map.Use(plan);

            // 2. Floor, ceiling and walls. The solid boxes are what people walk on and bump into.
            foreach (var r in plan.rooms)
            {
                var mid = r.Center + Vector3.up; float wide = r.x1 - r.x0, deep = r.z1 - r.z0; Face(Mat("floor hall"), r.Center, Vector3.right * wide, Vector3.forward * deep, mid, 2); Face(Mat("ceiling sheet"), r.Center + Vector3.up * r.h, Vector3.right * wide, Vector3.back * deep, mid, 2); Solid("Floor " + r.name, r.Center + Vector3.down * 0.25f, new Vector3(wide, 0.5f, deep));
                Shell.Tubes(r.Center.x - wide / 4, r.h - 0.3f, r.Center.z, false, 22, true); Shell.Tubes(r.Center.x + wide / 4, r.h - 0.3f, r.Center.z, false, 22, false, r.index == 3 ? 0.6f : 0); Shell.Red(r.x0 + 0.12f, 2.6f, r.Center.z + 1.8f, 90, 7);
            }
            Wall(new Vector3(-18, 0, 8), new Vector3(18, 0, 8), 5); Wall(new Vector3(-18, 0, -8), new Vector3(18, 0, -8), 5, (15.5f, 3.2f, 2.9f)); Wall(new Vector3(-18, 0, -8), new Vector3(-18, 0, 8), 5); Wall(new Vector3(18, 0, -8), new Vector3(18, 0, 8), 5);
            Wall(new Vector3(-10, 0, -8), new Vector3(-10, 0, 8), 5, (-4, 1.1f, 2.2f), (4, 1.1f, 2.2f)); Wall(new Vector3(10, 0, -8), new Vector3(10, 0, 8), 5, (-4, 1.1f, 2.2f), (4, 2.4f, 2.6f)); Wall(new Vector3(-18, 0, 0), new Vector3(-10, 0, 0), 5, (-14, 1.1f, 2.2f));
            for (int i = 0; i < 4; i++) { var c = plan.rail[i]; var e = plan.rail[(i + 1) % 4]; Girder("iron", new Vector3(c.x, 3.16f, c.y), new Vector3(e.x, 3.16f, e.y), 0.16f, 0.12f); }

            // 3. Furniture is anything from Art/Props. Give it a solid box if people should not walk through it.
            void Thing_(string model, float x, float z, float yaw, Vector3 size) { Put(model, new Vector3(x, 0, z), yaw); Solid(model, new Vector3(x, size.y / 2, z), size, Yaw(yaw)); }
            foreach (float x in new[] { -4f, 0f, 4f }) { Thing_("sewing", x, 1.6f, 0, new Vector3(1.1f, 1.1f, 0.6f)); Thing_("sewing", x, -1.6f, 180, new Vector3(1.1f, 1.1f, 0.6f)); } Thing_("wooden_crate_01", 16.8f, 6.8f, 20, new Vector3(0.9f, 0.8f, 0.9f)); Thing_("wooden_crate_01", 12f, -6.9f, 70, new Vector3(0.9f, 0.8f, 0.9f));
            Solid("Outside", new Vector3(15.5f, -0.25f, -11), new Vector3(6, 0.5f, 6)); Face(Mat("floor hall"), new Vector3(15.5f, 0, -11), Vector3.right * 6, Vector3.forward * 6, new Vector3(15.5f, 1, -11), 2); foreach (float x in new[] { 12.4f, 18.6f }) Solid("Outside wall", new Vector3(x, 2, -11), new Vector3(0.2f, 4, 6)); Solid("Outside end", new Vector3(15.5f, 2, -14.1f), new Vector3(6, 4, 0.2f));
            Save("Maps/" + scene, level); Walkable("Maps/" + scene + " floor", new Bounds(new Vector3(0, 2, -2), new Vector3(44, 10, 30)));

            // 4. Doors and hiding places.
            Door_("Door 1", new Vector3(-10, 0, -4), 90); Door_("Door 2", new Vector3(-10, 0, 4), 90); Door_("Door 3", new Vector3(10, 0, -4), 90); Door_("Door 4", new Vector3(-14, 0, 0), 0);
            foreach (var (x, z, yaw) in new[] { (-17.5f, -4f, 90f), (-17.5f, 5f, 90f), (9.5f, 0f, 270f), (17.5f, 0f, 270f), (-2f, 7.5f, 180f) }) Locker_(x, z, yaw);
            RailSuits();

            // 5. The orders. One is first, one is last, the rest come by chance. They find their place in the night by themselves.
            var a = Order_<ChoreOrder>("Order power", "Bring back the power", "Nothing in here works without it.", "Look for the grey boxes on the walls."); a.turn = Turn.First; a.chores = new[] { Chore_(a, "Switch on the breakers", "Switch it on", 1.5f, "switch", (1, 2, 3, 3), (-13f, 7.8f, 180), (17.8f, 3f, 270), (6f, -7.8f, 0), (-6f, 7.8f, 180)) };
            var b = Order_<ChoreOrder>("Order machines", "Wake up the machines", "They have to run before the shift ends.", "The machines are in the workshop."); b.chores = new[] { Chore_(b, "Oil the machines", "Oil it", 2.5f, "tape_in", (2, 3, 4, 5), (-4f, 1.2f, 0), (0f, 1.2f, 0), (4f, 1.2f, 0), (-4f, -1.2f, 180), (0f, -1.2f, 180), (4f, -1.2f, 180)), Chore_(b, "Start the main belt", "Start the belt", 2f, "main_line", (1, 1, 1, 1), (9.8f, 7f, 270)) };
            var o = Order_<ChoreOrder>("Order store", "Count the store", "Somebody has taken things.", "The store is east of the workshop."); o.inOrder = false; o.chores = new[] { Chore_(o, "Count the crates", "Count them", 2f, "paper", (2, 2, 3, 3), (16.4f, 6f, 0), (12.4f, -6.2f, 0), (17.6f, -5f, 270)), Chore_(o, "Knock on the pipes", "Knock", 1f, "knock", (1, 2, 2, 3), (10.3f, 6.6f, 90), (17.8f, -2f, 270), (14f, 7.8f, 180)) };
            var w = Order_<WalkOutOrder>("Order out", "Get out", "All orders are done.", "The shutter is in the store."); var gate = Body("Gate place", w.transform); gate.position = new Vector3(15.5f, 0, -8); w.gate = Part("Gate", gate, () => Beam("shutter", new Vector3(0, 1.45f, 0), new Vector3(3.2f, 2.9f, 0.08f))); var gc = gate.gameObject.AddComponent<BoxCollider>(); gc.center = Vector3.up * 1.45f; gc.size = new Vector3(3.2f, 2.9f, 0.2f); w.gateWall = gc; w.exit = Spot("Exit", new Vector3(15.5f, 0, -11.5f), 180, w.transform); w.seconds = 20; Box_(w.transform, new Vector3(13.2f, 1.3f, -7.8f), 0); Work(w, 0, new Vector3(13.2f, 1.3f, -7.7f)); w.marks = new[] { Spot("Switch", new Vector3(13.2f, 1.3f, -7.7f), 0, w.transform) };

            // 6. The clock that starts the shift, where people begin, where they hang, and where empty suits work.
            Clock_(new Vector3(-17.85f, 1.35f, -6.4f), 90); director.starts = Enumerable.Range(0, 4).Select(i => Spot("Start " + i, new Vector3(-14.6f + i % 2 * 1.4f, 0.05f, -5.6f + i / 2 * 1.4f), 270)).ToArray(); director.hooks = Enumerable.Range(0, 4).Select(i => Spot("Hook " + i, new Vector3(5.6f + i * 0.9f, 0.5f, 7.4f), 180)).ToArray();
            director.stations = new[] { (-4f, 2.6f, 180f), (0f, 2.6f, 180f), (4f, 2.6f, 180f), (-4f, -2.6f, 0f), (4f, -2.6f, 0f), (-8f, 6f, 90f), (8f, -6f, 270f), (14f, 5f, 0f), (14f, -3f, 180f), (-14f, 5f, 0f), (-12f, 2f, 90f), (0f, -6.5f, 0f) }.Select((q, i) => Spot("Station " + i, new Vector3(q.Item1, 0, q.Item2), q.Item3)).ToArray(); var f = new GameObject("Spark").AddComponent<Light>(); f.transform.SetParent(root); f.type = LightType.Point; f.range = 9; f.color = new Color(0.7f, 0.85f, 1f); f.enabled = false; director.flash = f;

            // 7. Who walks around. Another monster is its own class that inherits from Monster. Put it here instead of Mr. Hush.
            Foreman(); Crowd(6); director.playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Player.prefab");
            Factory.Volumes(true); var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); Factory.Eye(cam); cam.transform.SetPositionAndRotation(plan.watchFrom, Quaternion.Euler(plan.watchTurn)); Check.Lost(s.GetRootGameObjects(), (kind, line) => Debug.LogWarning("[MonsterSuit] " + kind + " " + line)); EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s, path);

            // 8. The card. From now on the map is in the game.
            string cardPath = "Assets/MonsterSuit/Resources/Maps/" + scene.Substring(4) + ".asset"; Folder("Assets/MonsterSuit/Resources/Maps"); var card = AssetDatabase.LoadAssetAtPath<MapCard>(cardPath); if (card == null) { card = ScriptableObject.CreateInstance<MapCard>(); AssetDatabase.CreateAsset(card, cardPath); } card.id = id; card.title = title; card.scene = scene; card.job = "NEW JOB"; card.owner = "Nobody knows who called."; card.about = "A new map. Write here what waits for the crew."; card.place = hidden ? 99 : 10 + Resources.LoadAll<MapCard>("Maps").Length; card.least = least; card.most = most; card.hidden = hidden; EditorUtility.SetDirty(card); AssetDatabase.SaveAssets(); Interface.Scenes(); Debug.Log("[MonsterSuit] new map: " + path);
        }

        static Map.Room Room(int i, string name, string title, float x0, float z0, float x1, float z1, float h) => new Map.Room { index = i, name = name, title = title, x0 = x0, z0 = z0, x1 = x1, z1 = z1, y = 0, h = h };
        /// <summary>A straight wall with holes in it. A hole is where it is along the wall, how wide and how high.</summary>
        static void Wall(Vector3 a, Vector3 b, float h, params (float at, float w, float h)[] holes)
        {
            bool x = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.z - a.z); float from = x ? a.x : a.z, to = x ? b.x : b.z, fix = x ? a.z : a.x; void Block(float p, float q, float y0, float y1) { if (q - p < 0.02f || y1 - y0 < 0.02f) return; var mid = x ? new Vector3((p + q) / 2, (y0 + y1) / 2, fix) : new Vector3(fix, (y0 + y1) / 2, (p + q) / 2); var size = x ? new Vector3(q - p, y1 - y0, 0.2f) : new Vector3(0.2f, y1 - y0, q - p); Beam("wall brick", mid, size, null, 2, new Vector3(0, -50, 0)); Solid("Wall", mid, size); }
            float at = from; foreach (var g in holes.OrderBy(q => q.at)) { Block(at, g.at - g.w / 2, 0, h); Block(g.at - g.w / 2, g.at + g.w / 2, g.h, h); at = g.at + g.w / 2; } Block(at, to, 0, h);
        }
        static T Order_<T>(string name, string title, string reason, string tip) where T : WorkOrder { var o = Net<T>(Body(name, root)); o.title = title; o.reason = reason; o.tip = tip; o.marks = new Transform[0]; return o; }
        static Chore Chore_(ChoreOrder o, string text, string prompt, float seconds, string sound, (int, int, int, int) many, params (float x, float z, float yaw)[] at)
        {
            return new Chore { text = text, prompt = prompt, seconds = seconds, sound = sound, one = many.Item1, two = many.Item2, three = many.Item3, four = many.Item4, places = at.Select((q, i) => { var p = new Vector3(q.x, 1.2f, q.z); if (sound == "switch" || sound == "main_line") Box_(o.transform, p, q.yaw); return Work(o, i, p + Yaw(q.yaw) * Vector3.forward * 0.12f); }).ToArray() };
        }
        static void Box_(Transform parent, Vector3 at, float yaw) { var b = Part("Switch box", parent, () => { Beam("panel", Vector3.zero, new Vector3(0.42f, 0.6f, 0.12f)); Beam("hazard red", new Vector3(0, 0.05f, 0.08f), new Vector3(0.06f, 0.24f, 0.05f)); }); b.SetPositionAndRotation(at, Yaw(yaw)); }
        static void Door_(string name, Vector3 at, float yaw)
        {
            const float w = 1.04f, h = 2.12f; var t = Body(name, root); t.SetPositionAndRotation(at, Yaw(yaw)); var d = Net<Door>(t); d.hinge = Body("Hinge", t); d.hinge.localPosition = new Vector3(-w / 2, 0.01f, 0); Part("Plain door", d.hinge, () => { Beam("door green", new Vector3(w / 2, h / 2, 0), new Vector3(w, h, 0.05f)); foreach (var s in new[] { -1f, 1f }) Beam("brass", new Vector3(w - 0.11f, 1.02f, s * 0.04f), new Vector3(0.05f, 0.18f, 0.04f)); }); var c = t.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, h / 2, 0); c.size = new Vector3(w, h, 0.09f); d.panel = c;
        }
        static void Locker_(float x, float z, float yaw) { var t = Body("Locker", root); t.SetPositionAndRotation(new Vector3(x, 0, z), Yaw(yaw)); Prop("locker", t, Vector3.zero); var c = t.gameObject.AddComponent<BoxCollider>(); c.center = Vector3.up; c.size = new Vector3(1.32f, 2, 0.46f); var h = Net<Hide>(t); h.inside = Spot("Inside", t.TransformPoint(0, 0.02f, 0.02f), yaw, t); h.outside = Spot("Outside", t.TransformPoint(0, 0.05f, 0.85f), yaw, t); }
        static void Clock_(Vector3 at, float yaw) { var t = Body("Time clock", root); t.SetPositionAndRotation(at, Yaw(yaw)); Part("Time clock plain", t, () => { Beam("wood", Vector3.zero, new Vector3(0.44f, 0.72f, 0.2f)); Beam("panel", new Vector3(0, -0.02f, 0.105f), new Vector3(0.34f, 0.16f, 0.02f)); }); var c = Net<TimeClock>(t); c.point = Spot("Slot", t.TransformPoint(0, 0, 0.15f), yaw, t); }
    }

    /// <summary>The small window behind the menu item.</summary>
    public class NewMap : EditorWindow
    {
        string title_ = "", problem = ""; int least = 1, most = 4;
        [MenuItem("Monster Suit/Make a new map...")] static void Open() { var w = GetWindow<NewMap>(true, "A new map"); w.minSize = new Vector2(420, 190); }
        void OnGUI()
        {
            EditorGUILayout.HelpBox("Makes a small map that already works alone and online. Then change it into yours. Docs/NEW-MAP.md explains every part.", MessageType.Info); title_ = EditorGUILayout.TextField("Name of the map", title_); least = EditorGUILayout.IntSlider("Players at least", least, 1, 4); most = EditorGUILayout.IntSlider("Players at most", most, least, 4); string id = new string(title_.ToLowerInvariant().Select(c => c >= 'a' && c <= 'z' || c >= '0' && c <= '9' ? c : '-').ToArray()).Trim('-'); if (problem.Length > 0) EditorGUILayout.HelpBox(problem, MessageType.Error);
            using (new EditorGUI.DisabledScope(id.Length < 3)) if (GUILayout.Button("Make it", GUILayout.Height(30)) && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) { problem = Works.Starter(title_.Trim(), id, least, most) ?? ""; if (problem.Length == 0) Close(); }
        }
        /// <summary>The hidden one that the automatic tests play, to prove that a map made this way works online.</summary>
        public static void Test() { string p = Works.Starter("Test Yard", "test-yard", 1, 4, true); if (p != null) Debug.LogError("[MonsterSuit] " + p); }
    }
}
