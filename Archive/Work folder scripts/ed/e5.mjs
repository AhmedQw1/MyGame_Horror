import {edit} from './rep.mjs';
edit('Editor/Works.cs',[
[`            // Nobody walks through the staff door except the players, so for everyone else it is a wall.
            var wall = Solid("Staff door", new Vector3(-21, 1.2f, -21), new Vector3(1.4f, 2.4f, 0.5f)); Physics.SyncTransforms();
`,`            // Nobody walks through the staff door except the players, so for everyone else it is a wall.
            var wall = Solid("Staff door", new Vector3(-21, 1.2f, -21), new Vector3(1.4f, 2.4f, 0.5f)); Walkable("Walkable floor", new Bounds(new Vector3(2, 3, -4), new Vector3(60, 14, 70))); UnityEngine.Object.DestroyImmediate(wall.gameObject);
        }
        /// <summary>Works out where people can walk inside this box, from everything solid in the scene, and keeps it under this name.</summary>
        static void Walkable(string file, Bounds box)
        {
            Physics.SyncTransforms();
`],
[`NavMeshBuilder.CollectSources(new Bounds(new Vector3(2, 3, -4), new Vector3(60, 14, 70)), 1,`,`NavMeshBuilder.CollectSources(box, 1,`],
[`NavMeshBuilder.BuildNavMeshData(s, list, new Bounds(new Vector3(2, 3, -4), new Vector3(60, 14, 70)), Vector3.zero, Quaternion.identity); string path = Root + "/Prefabs/Walkable floor.asset";`,`NavMeshBuilder.BuildNavMeshData(s, list, box, Vector3.zero, Quaternion.identity); string path = Root + "/Prefabs/" + file + ".asset";`],
[`Debug.Log("[MonsterSuit] walkable floor from " + list.Count + " shapes"); UnityEngine.Object.DestroyImmediate(wall.gameObject);`,`Debug.Log("[MonsterSuit] walkable floor from " + list.Count + " shapes");`],
[`        static void People()
        {
            string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" };
            // Mr. Hush
            var h =`,`        static readonly string[] kinds = { "SuitGrin", "SuitRabbit", "SuitGoat" };
        static void People() { Foreman(); Crowd(9); Player(); }
        /// <summary>Mr. Hush. He waits outside the map until the director calls him.</summary>
        static void Foreman()
        {
            var h =`],
[`director.hush = hush;
            // The empty suits
            director.workers = Enumerable.Range(0, 9)`,`director.hush = hush;
        }
        /// <summary>The empty suits. As many as can be on their feet at the same time.</summary>
        static void Crowd(int count)
        {
            director.workers = Enumerable.Range(0, count)`],
[`return k; }).ToArray();
            // The player
            var p =`,`return k; }).ToArray();
        }
        static void Player()
        {
            var p =`],
]);
edit('Editor/Interface.cs',[
[`Game(); Menu(); Scenes(); }`,`Game(); Menu(); Card(); Scenes(); }`],
[`        static void Scenes()
        {
            var mine = new[] { MenuPath, Factory.ScenePath }; EditorBuildSettings.scenes = mine.Select(s => new EditorBuildSettingsScene(s, true)).Concat(EditorBuildSettings.scenes.Where(s => !mine.Contains(s.path))).ToArray();
        }
`,`        /// <summary>The card of the first map. It is only written when there is none, so changes made in the inspector stay.</summary>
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
`],
[`Setup.Layers(); foreach (var s in new[] { MenuPath, Factory.ScenePath }) if`,`Setup.Layers(); var scenes = AllScenes(); foreach (var s in scenes) if`],
[`new BuildPlayerOptions { scenes = new[] { MenuPath, Factory.ScenePath }, `,`new BuildPlayerOptions { scenes = scenes, `],
[`utp.DisconnectTimeoutMS = 15000;`,`utp.DisconnectTimeoutMS = 12000; utp.HeartbeatTimeoutMS = 500;`],
]);
edit('Scripts/Online/MapCard.cs',[[`most = 4;


        /// <summary>Only`,`most = 4;
        /// <summary>Only`]]);
