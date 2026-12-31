import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); for(const [a,b] of pairs){ const n=t.split(a).length-1; if(n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.replace(a,()=>b); } fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Editor/Art.cs',[
 ['        public static void Fresh() { mats.Clear(); batches.Clear(); }',
  `        /// <summary>The files written for the map that is being built. Two parts with the same name used to share one: saving the second wiped out the first, and doors, straps and toys were there but could not be seen.</summary>
        static readonly HashSet<string> files = new HashSet<string>();
        public static void Fresh() { mats.Clear(); batches.Clear(); files.Clear(); }`],
 ['Folder(Root + "/Prefabs"); string path = Root + "/Prefabs/" + name + ".asset";','Folder(Root + "/Prefabs"); string file = name; for (int k = 2; !files.Add(file); k++) file = name + " - " + k; string path = Root + "/Prefabs/" + file + ".asset";'],
]);
sub('Editor/Check.cs',[
 ['Scripts_(scene); Reach();','Scripts_(scene); Lost(roots, Found); Reach();'],
 ['        /// <summary>A component whose file has another name works in the editor',
  `        /// <summary>Everything that should be seen has a shape and something it is made of. Text makes its shape when the game runs.</summary>
        public static void Lost(GameObject[] roots, System.Action<string, string> found)
        {
            foreach (var r in roots.SelectMany(q => q.GetComponentsInChildren<Renderer>(true)))
            {
                string name = r.name; for (var t = r.transform.parent; t != null; t = t.parent) name = t.name + "/" + name; if (r.GetComponent<TMPro.TMP_Text>() != null || r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                if (r is MeshRenderer && (!r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null) || r is SkinnedMeshRenderer s && s.sharedMesh == null) found("LOST", name + " has no shape, nobody can see it"); else if (r.sharedMaterials.Length == 0 || r.sharedMaterials.Any(m => m == null)) found("LOST", name + " has no material");
            }
            foreach (var c in roots.SelectMany(q => q.GetComponentsInChildren<MeshCollider>(true))) if (c.sharedMesh == null) found("LOST", c.name + " has no shape to bump into");
        }

        /// <summary>A component whose file has another name works in the editor`],
]);
