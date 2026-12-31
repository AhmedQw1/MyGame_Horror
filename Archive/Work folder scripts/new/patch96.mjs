import fs from 'fs';
const f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Editor/Factory.cs';let t=fs.readFileSync(f,'utf8');
const a='        /// <summary>Writes down how much bounced light every room has.</summary>';if(t.split(a).length!==2)throw 'x';
t=t.replace(a,`        /// <summary>-at "x,y,z;x,y,z": everything solid within arm's reach of a place, and what is straight below it.</summary>
        public static void Near()
        {
            var a = System.Environment.GetCommandLineArgs().ToList(); EditorSceneManager.OpenScene(ScenePath); Physics.SyncTransforms(); var c = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var s in a[a.IndexOf("-at") + 1].Split(';'))
            {
                var n = s.Split(',').Select(q => float.Parse(q, c)).ToArray(); var p = new Vector3(n[0], n[1], n[2]); var hits = Physics.RaycastAll(p + Vector3.up * 0.3f, Vector3.down, 40).OrderBy(h => h.distance).Select(h => h.collider.name + " " + (p.y + 0.3f - h.distance).ToString("0.00", c));
                Debug.Log("[MonsterSuit] NEAR " + s + " below: " + string.Join(", ", hits)); foreach (var h in Physics.OverlapCapsule(p + Vector3.up * 0.3f, p + Vector3.up * 1.4f, 0.6f)) Debug.Log("[MonsterSuit] NEAR " + s + "   " + h.name + " in " + h.transform.parent?.name + " " + h.GetType().Name + (h.isTrigger ? " trigger" : "") + " " + h.bounds.min.ToString("0.00") + " to " + h.bounds.max.ToString("0.00"));
            }
        }

`+a);fs.writeFileSync(f,t);
