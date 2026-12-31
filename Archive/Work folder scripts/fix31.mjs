import fs from 'fs'; const f='proj/Assets/MonsterSuit/Editor/Art.cs'; let s=fs.readFileSync(f,'utf8');
const add=(sig,label)=>{const i=s.indexOf(sig); if(i<0) throw sig; const j=s.indexOf('{',i+sig.length-1); s=s.slice(0,j+1)+` using var track_ = Track(${label});`+s.slice(j+1)};
add('public static Bounds Put(string name, Vector3 at, Quaternion turn, Vector3 scale,','name + "|" + anchor');
add('public static void Face(Material m,','"face " + m.name'); add('public static void Beam(string look,','"beam " + look'); add('public static void Girder(string look,','"girder"');
add('public static void Tube(string look,','"tube " + look'); add('public static void Lathe(string look,','"lathe " + look'); add('public static void Holed(string look,','"holed"'); add('public static void Rivets(string look,','"rivets"'); add('public static void Heap(string look,','"heap"'); add('public static void Disc(string look,','"disc " + look');
s=s.replace('        /// <summary>Shadows: 0 none, 1 normal',`        // ---------- for the check that nothing floats or cuts into something else ----------

        public class Piece { public string name; public List<Vector3> v = new List<Vector3>(); public List<int> tri = new List<int>(); public Bounds box; public bool shell; public Vector3 room; }
        /// <summary>Filled only while the map is being checked.</summary>
        public static List<Piece> pieces; public static bool shellNow; static int deep; static readonly Dictionary<Batch, int> seen = new Dictionary<Batch, int>();
        sealed class Tracker : System.IDisposable
        {
            public string name;
            public void Dispose()
            {
                if (--deep > 0) return; var p = new Piece { name = name, shell = shellNow };
                foreach (var b in batches.Values) { seen.TryGetValue(b, out int from); if (from == b.tri.Count) continue; var map = new Dictionary<int, int>(); for (int i = from; i < b.tri.Count; i++) { int j = b.tri[i]; if (!map.TryGetValue(j, out int k)) { map[j] = k = p.v.Count; p.v.Add(b.v[j]); } p.tri.Add(k); } seen[b] = b.tri.Count; }
                if (p.v.Count == 0) return; p.box = new Bounds(p.v[0], Vector3.zero); foreach (var q in p.v) p.box.Encapsulate(q); pieces.Add(p);
            }
        }
        static System.IDisposable Track(string name) { if (pieces == null) return null; deep++; return new Tracker { name = name }; }

        /// <summary>Shadows: 0 none, 1 normal`);
fs.writeFileSync(f,s);
