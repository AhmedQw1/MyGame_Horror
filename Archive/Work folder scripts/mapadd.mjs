import fs from 'fs';
const f='proj/Assets/MonsterSuit/Scripts/Map.cs';let s=fs.readFileSync(f,'utf8');
const add=`
        // ---------- small helpers ----------

        /// <summary>Distance for someone who has to walk: a floor up or down counts a lot more.</summary>
        public static float Far(Vector3 a, Vector3 b) { float y = Mathf.Abs(a.y - b.y); a.y = b.y = 0; return Vector3.Distance(a, b) + (y > 1.6f ? 12f : 0f); }
        public static Vector3 Ground(Vector3 p) => UnityEngine.AI.NavMesh.SamplePosition(p, out var hit, 4f, UnityEngine.AI.NavMesh.AllAreas) ? hit.position : new Vector3(p.x, 0.05f, p.z);
        /// <summary>Nothing solid between two points.</summary>
        public static bool Clear(Vector3 eye, Vector3 aim) => !Physics.Linecast(eye, aim, 1, QueryTriggerInteraction.Ignore);
`;
const i=s.lastIndexOf('    }\n}');if(i<0)throw 1;s=s.slice(0,i)+add+s.slice(i);fs.writeFileSync(f,s);
