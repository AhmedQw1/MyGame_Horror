import fs from 'fs'; const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/'; let t=fs.readFileSync(R+'Editor/Check.cs','utf8');
const a='Reach(); Collect(roots); Solids();'; if(t.split(a).length!==2) throw 'no';
t=t.replace(a,'Scripts_(scene); Reach(); Collect(roots); Solids();').replace('        static void Collect(GameObject[] roots)',`        /// <summary>A component whose file has another name works in the editor, but the built game can not load the map with it.</summary>
        static void Scripts_(UnityEngine.SceneManagement.Scene scene)
        {
            var seen = new HashSet<System.Type>(); foreach (var r in scene.GetRootGameObjects()) foreach (var m in r.GetComponentsInChildren<MonoBehaviour>(true)) { if (m == null) { Found("SCRIPT", "a component without its script under " + r.name); continue; } if (seen.Add(m.GetType()) && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(m)))) Found("SCRIPT", m.GetType().Name + " needs a file with its own name, the built game can not load it"); }
        }
        static void Collect(GameObject[] roots)`); fs.writeFileSync(R+'Editor/Check.cs',t); console.log('ok');
