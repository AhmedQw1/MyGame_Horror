import {edit} from './rep.mjs';
edit('Editor/Works.cs',[
[`int before = parent.childCount; draw(); Save("Parts/" + name, parent, false);`,`int before = parent.childCount; draw(); Save("Parts/" + pack + name, parent, false);`],
[`        /// <summary>Draws something once and keeps it as its own object, lit by every lamp like all moving things.</summary>`,`        /// <summary>Goes in front of every part that is drawn for a new map, so that nothing of the maps before it is ever written over.</summary>
        static string pack = "";
        /// <summary>Draws something once and keeps it as its own object, lit by every lamp like all moving things.</summary>`],
[`book = AssetDatabase.LoadAssetAtPath<ClipBook>(path); if (book == null)`,`book = AssetDatabase.LoadAssetAtPath<ClipBook>(path); if (book != null && pack.Length > 0) return book; if (book == null)`],
]);
edit('Editor/Factory.cs',[[`        public static void Volumes()
        {`,`        public static void Volumes(bool asTheyAre = false)
        {`],[`Enumerable.Range(0, 4).Select(Setup.Look).ToArray();`,`Enumerable.Range(0, 4).Select(i => asTheyAre ? Setup.Now(i) : Setup.Look(i)).ToArray();`]]);
edit('Editor/Setup.cs',[[`        public static VolumeProfile Look(int level)
        {`,`        /// <summary>The look that is there already, without making it again.</summary>
        public static VolumeProfile Now(int level) => AssetDatabase.LoadAssetAtPath<VolumeProfile>(Dir + "/Look " + names[level] + ".asset");
        public static VolumeProfile Look(int level)
        {`]]);
edit('Editor/Works.NewMap.cs',[
[`            Fresh(); Folder(Root + "/Scenes");`,`            pack = "Maps/" + scene + " "; try { Make(title, id, least, most, hidden, scene, path); } finally { pack = ""; Map.Use(null); } return null;
        }

        static void Make(string title, string id, int least, int most, bool hidden, string scene, string path)
        {
            Fresh(); Folder(Root + "/Scenes");`],
[`Folder(Root + "/Prefabs/Parts"); var s`,`Folder(Root + "/Prefabs/Parts/Maps"); var s`],
[`Part("Gate " + scene, gate,`,`Part("Gate", gate,`],
[`Factory.Volumes(); var cam`,`Factory.Volumes(true); var cam`],
[`EditorSceneManager.SaveScene(s, path); Map.Use(null);

            // 8.`,`EditorSceneManager.SaveScene(s, path);

            // 8.`],
[`Debug.Log("[MonsterSuit] new map: " + path); return null;`,`Debug.Log("[MonsterSuit] new map: " + path);`],
]);
