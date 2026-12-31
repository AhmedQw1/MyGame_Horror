import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
let p=M+'Editor/GrayTestBuilder.cs',s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');
const cut=(a,b,t)=>{const i=s.indexOf(a),j=s.indexOf(b,i);if(i<0||j<0)throw a+' / '+b;s=s.slice(0,i)+t+s.slice(j)};
const r=(a,b)=>{if(!s.includes(a))throw a;s=s.replace(a,()=>b)};
r("public static class GrayTestBuilder","public static partial class GrayTestBuilder");
r("WallHeight = 3.2f, Thick = 0.3f, DoorWidth = 1.7f, DoorHeight = 2.5f","Thick = 0.3f, DoorWidth = 2f, DoorHeight = 2.8f");
r("fogDensity = 0.035f","fogDensity = 0.021f");
cut('            var floor = Mat("Floor"','            var cam = new GameObject("Main Camera")',`            level = new GameObject("Level").transform;
            var director = new GameObject("Game Director").AddComponent<GameDirector>();
            director.gameObject.AddComponent<NetworkObject>();
            // The band plays from its stage, so you hear where the ballroom is.
            director.transform.position = new Vector3(0, 1.5f, 9f);
            director.level = level;
            BuildPalace(director);

`);
r("farClipPlane = 60f","farClipPlane = 90f");
r("new Vector3(-6.8f, 1.9f, -5f), Quaternion.Euler(4, 42, 0)","new Vector3(-9f, 7.6f, 10.5f), Quaternion.Euler(16, 140, 0)");
// Cases can stand on any floor.
r("var at = jar.transform.position; at.y = 0;","var at = jar.transform.position; at.y -= 0.25f;");
r("params Vector3[] cranks)","params Vector4[] cranks)");
cut("        static Crank MakeCrank(Vector3 at)","            go.AddComponent<NetworkObject>();\n            var c = go.AddComponent<Crank>();",`        /// <summary>The fourth number is the way it faces, in degrees.</summary>
        static Crank MakeCrank(Vector4 at)
        {
            var go = new GameObject("Crank");
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0, at.w, 0));
`);
cut("        static void WallX(","        static void MakeDoor(",`        static void WallX(float x0, float x1, float z, Material m, params Hole[] holes) => Wall(true, x0, x1, z, m, holes);
        static void WallZ(float z0, float z1, float x, Material m, params Hole[] holes) => Wall(false, z0, z1, x, m, holes);

        static void Wall(bool alongX, float from, float to, float across, Material m, Hole[] holes)
        {
            Vector3 P(float along, float y) => alongX ? new Vector3(along, floorY + y, across) : new Vector3(across, floorY + y, along);
            // Walls along Z are a hair thinner and lower, so crossing walls never flicker.
            Vector3 S(float along, float y) => alongX ? new Vector3(along, y, Thick) : new Vector3(Thick - 0.01f, y - 0.004f, along);
            float at = from - Thick / 2 + (alongX ? 0 : 0.01f), end = to + Thick / 2 - (alongX ? 0 : 0.01f);
            foreach (var d in holes.OrderBy(q => q.at))
            {
                float a = d.at - d.width / 2, b = d.at + d.width / 2, high = d.door ? DoorHeight : 3.4f;
                Box("Wall", P((at + a) / 2, wallHeight / 2), S(a - at, wallHeight), m);
                Box("Door top", P(d.at, (high + wallHeight) / 2), S(d.width, wallHeight - high), m);
                if (d.door) { doorSpots.Add(P(d.at, 0)); doorAlongX.Add(alongX); }
                at = b;
            }
            Box("Wall", P((at + end) / 2, wallHeight / 2), S(end - at, wallHeight), m);
        }

`);
cut("            // Doors swing into the rooms","            d.hinge.localRotation = Quaternion.Euler",`            // Doors swing into the rooms and leave the corridors clear.
            d.openAngle = 95f * (alongX ? -Mathf.Sign(at.z) : Mathf.Abs(at.x) > 16f ? -Mathf.Sign(at.x) : Mathf.Sign(at.x));
`);
fs.writeFileSync(p,s);

// Room names, so nobody is lost in a house this big.
p=M+'Scripts/Map.cs';s=fs.readFileSync(p,'utf8');
r("        /// <summary>-1 is the cellar",`        struct Room { public string name; public int floor; public float x0, x1, z0, z1; }
        static Room R(string name, int floor, float x0, float x1, float z0, float z1) => new Room { name = name, floor = floor, x0 = x0, x1 = x1, z0 = z0, z1 = z1 };
        static readonly Room[] rooms =
        {
            R("Ballroom", 0, -14, 14, -10, 12), R("Entrance hall", 0, -8, 8, -24, -10), R("Parlor", 0, -14, -8, -24, -10), R("Cloakroom", 0, 8, 14, -24, -10), R("Throne room", 0, -14, 14, 12, 24),
            R("Washroom", 0, -36, -18, -24, -10), R("Dining hall", 0, -36, -18, -10, 8), R("Kitchen", 0, -36, -18, 8, 24),
            R("Portrait gallery", 0, 18, 36, -24, -6), R("Museum", 0, 18, 36, -6, 6), R("Greenhouse", 0, 18, 36, 6, 24),
            R("West corridor", 0, -18, -14, -24, 24), R("East corridor", 0, 14, 18, -24, 24),
            R("Nursery", 1, -36, -18, -24, 0), R("Library", 1, -36, -18, 0, 24), R("Music room", 1, 18, 36, -24, 0), R("Observatory", 1, 18, 36, 0, 24),
            R("Map room", 1, -14, 14, -24, -10), R("Gallery above the ballroom", 1, -14, 14, -10, 12), R("Royal bedroom", 1, -14, 14, 12, 24),
            R("Upper west corridor", 1, -18, -14, -24, 24), R("Upper east corridor", 1, 14, 18, -24, 24),
            R("Wine cellar", -1, -36, -14, 0, 24), R("Cellar tunnel", -1, -14, 18, 17, 23), R("Crypt", -1, 18, 36, 0, 24),
        };

        public static string RoomName(Vector3 p)
        {
            int f = Floor(p.y);
            foreach (var r in rooms) if (r.floor == f && p.x >= r.x0 && p.x <= r.x1 && p.z >= r.z0 && p.z <= r.z1) return r.name;
            return "";
        }

        /// <summary>-1 is the cellar`);
r("    public static class Map","    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]\n    public static class Map");
fs.writeFileSync(p,s);
p=M+'Scripts/GameHud.cs';s=fs.readFileSync(p,'utf8');
r("            GUI.Label(new Rect(w / 2 - 100, 10,","            GUI.Label(new Rect(20, 36, 500, 24), Map.RoomName(me.transform.position), small);\n            GUI.Label(new Rect(w / 2 - 100, 10,");
fs.writeFileSync(p,s);
