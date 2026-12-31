import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8').replaceAll('\r\n','\n');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('Editor/Shell.cs','red = new Color(1f, 0.30f, 0.15f);','red = new Color(1f, 0.36f, 0.20f);');
rep('Editor/Factory.cs','new Color(0.42f, 0.62f, 0.86f), 0.05f)','new Color(0.42f, 0.62f, 0.86f), 0.3f)');
rep('Editor/Factory.cs','new Color(1f, 0.84f, 0.66f), 0.035f); }',`new Color(1f, 0.84f, 0.66f), 0.1f); }

        /// <summary>Only the light again, on the map as it is: the soft fill, the red lamps, the styles and the bounced light.</summary>
        [MenuItem("Monster Suit/Light the Costume Works again")]
        public static void Relight()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath); foreach (var n in new[] { "Fill power off", "Fill power on" }) { var g = GameObject.Find(n); if (g != null) Object.DestroyImmediate(g); } Fills();
            foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include)) if (l.name == "Emergency lamp") l.bulb.color = Shell.red; Object.FindAnyObjectByType<LookBook>().styles = Styles.Make();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); Bake(); Shots();
        }`);
let t=fs.readFileSync(R+'Editor/Shell.cs','utf8');t=t.replace('static readonly Color warm =','public static readonly Color warm =');fs.writeFileSync(R+'Editor/Shell.cs',t);
