using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The plan of the map in numbers. The builder and the game both read it, so they always agree. The first map is written here, others bring a MapPlan.</summary>
    [NoAutoStaticsCleanup]
    public static class Map
    {
        [System.Serializable]
        public class Room
        {
            /// <summary>From 1 on. Lamps with this number only light this room.</summary>
            public int index; public string name, title; public float x0, z0, x1, z1, y, h;
            /// <summary>Under the sky: no roof, and the lamps out there light everything that is outside.</summary>
            public bool open;
            /// <summary>Nobody walks in here by chance.</summary>
            public bool secret;
            public Vector3 Center => new Vector3((x0 + x1) / 2, y, (z0 + z1) / 2);
            public bool Has(Vector3 p) => p.x >= x0 && p.x <= x1 && p.z >= z0 && p.z <= z1 && p.y > y - (deep > 0 ? deep : 0.6f) && p.y < y + h + 0.5f;
            /// <summary>How far under its floor a room still counts. The stage reaches down to the cellar, or somebody on the lift would be outside for a moment.</summary>
            public float deep; public Room Deep(float d) { deep = d; return this; }
        }

        static Room R(int i, string name, string title, float x0, float z0, float x1, float z1, float y, float h, bool open = false, bool secret = false) => new Room { index = i, name = name, title = title, x0 = x0, z0 = z0, x1 = x1, z1 = z1, y = y, h = h, open = open, secret = secret };
        static MapPlan plan;
        /// <summary>A map brings its own plan when it wakes up, and takes it away again when it goes.</summary>
        public static void Use(MapPlan p, MapPlan only = null) { if (only != null && plan != only) return; plan = p; path = null; }
        /// <summary>Roof windows: room, from and to on z, from and to on x.</summary>
        public static readonly (string, float, float, float, float)[] Skylights = { ("Hall", -6.6f, -4.6f, -9.6f, 9.6f), ("Hall", 0.4f, 2.4f, -9.6f, 9.6f), ("Dye", 4f, 6.4f, 14f, 24f), ("Store", 15f, 17f, -9.6f, -0.4f) };
        /// <summary>Boxes that lie completely inside of the building, from corner to corner. Nobody sees through them, see <see cref="Behind"/>.</summary>
        public static (Vector3, Vector3)[] Blocks => plan != null ? System.Array.Empty<(Vector3, Vector3)>() : blocks;
        static (Vector3, Vector3) B(float x0, float z0, float x1, float z1, float h) => (new Vector3(x0, -0.5f, z0), new Vector3(x1, h, z1));
        static readonly (Vector3, Vector3)[] blocks =
        {
            B(-21.9f, -8.9f, 25.9f, 26.9f, 3.3f), B(-11.9f, -20.9f, 11.9f, 48.9f, 3.5f), B(-19.9f, -20.9f, 11.9f, 8.9f, 4.1f), B(-21.9f, -8.9f, 11.9f, 8.9f, 7.1f), B(-11.9f, -8.9f, 25.9f, 22.9f, 4.5f), B(12.1f, -16.9f, 25.9f, 28.9f, 4.9f), B(-11.9f, 29.1f, 11.9f, 48.9f, 7.9f), B(-11.9f, 29.1f, 21.9f, 48.9f, 5.9f),
            // The front wall above the yard.
            B(-21.9f, -21.2f, 13.2f, -20.8f, 10.2f),
        };
        public static Room[] rooms => plan != null ? plan.rooms : works;
        public static Vector3 Fitting => plan != null ? plan.fitting : new Vector3(7f, 0, 13.4f);
        public static Vector3 WatchFrom => plan != null ? plan.watchFrom : new Vector3(-9f, 3.2f, -30f); public static Vector3 WatchTurn => plan != null ? plan.watchTurn : new Vector3(4f, 0, 0);
        /// <summary>A room with a floor on the level of the street, picked by chance. Good enough as a goal for someone who walks around.</summary>
        public static Vector3 Somewhere { get { var a = rooms; if (a.Length == 0) return Vector3.zero; for (int i = 0; i < 12; i++) { var r = a[Random.Range(0, a.Length)]; if (r.y < 1.5f && !r.open && !r.secret && r.name != "Yard" && r.name != "Entry") return r.Center; } return a[0].Center; } }
        static readonly Room[] works =
        {
            R(1, "Hall", "Sewing hall", -12, -9, 12, 9, 0, 7.5f), R(2, "Break", "Break room", -22, -9, -12, -1, 0, 3.4f), R(3, "Clock", "Clock corridor", -22, -1, -12, 3, 0, 3.4f), R(4, "Wash", "Washroom", -22, 3, -12, 9, 0, 3.4f),
            R(5, "Store", "Display figures", -12, 9, 2, 23, 0, 4.6f), R(6, "Fitting", "Fitting room", 2, 9, 12, 19, 0, 4.6f), R(7, "Dye", "Dye works", 12, -3, 26, 13, 0, 6f), R(8, "Boiler", "Boiler and power", 12, -17, 26, -3, 0, 5f),
            R(9, "Pattern", "Pattern room", 2, -21, 12, -9, 0, 4.2f), R(10, "Dock", "Loading dock", -20, -21, 2, -9, 0, 5.5f), R(11, "Office", "Foreman's office", -22, -9, -12, 0, 4, 3.2f), R(12, "Records", "Records", -22, 0, -12, 9, 4, 3.2f),
            R(13, "Yard", "Outside", -24, -36, 6, -21, 0, 14f, true), R(14, "Entry", "Staff entrance", -22, -21, -20, -9, 0, 3f, false, true),
            R(15, "Theater", "Theater", -12, 29, 12, 41, 0, 8f), R(16, "Stage", "Stage", -12, 41, 12, 49, 1, 8f).Deep(0.85f), R(17, "Backstage", "Backstage", 12, 29, 22, 49, 0, 6f), R(18, "Foyer", "Foyer", -12, 23, 12, 29, 0, 3.6f), R(19, "Heads", "Heads department", 12, 13, 26, 29, 0, 5.5f),
            R(20, "Laundry", "Laundry", -22, 9, -12, 27, 0, 3.6f), R(21, "Film", "Film corridor", -15, 9, -12, 32, 4, 2.9f), R(22, "Booth", "Projection booth", -5, 23, 5, 29, 4, 3f), R(23, "Machines", "Under the stage", -8, 38, 12, 49, -3, 2.7f), R(24, "Hidden", "The room of the two sons", 12, 40, 20, 47, -3, 2.7f, false, true),
            R(25, "Cellar", "Cellar stairs", 12, 32, 14, 40, -3, 2.7f, false, true), R(26, "Throat", "Merry's throat", -3, 3.4f, 3, 38, -4f, 3.4f, false, true), R(27, "Cloak", "Cloakroom", 2, 19, 12, 23, 0, 4.6f),
            // The two places under the sky come last: where a building stands in them, the building counts.
            R(28, "Scrap", "Head scrapyard", -52, 1, 5, 62, 0, 14f, true), R(29, "Floats", "Float graveyard", 5, 1, 56, 62, 0, 14f, true),
        };

        public static Room At(Vector3 p)
        {
            // A room with walls counts more than the open sky around it, and between floor and ceiling more than a little above or below them.
            Room best = null; int most = -1;
            foreach (var r in rooms) { if (!r.Has(p)) continue; int k = (r.open ? 0 : 2) + (p.y > r.y - 0.02f && p.y < r.y + r.h + 0.02f ? 1 : 0); if (k > most || k == most && r.y > best.y) { best = r; most = k; } }
            return best;
        }
        /// <summary>The numbers on the door signs of the first map.</summary>
        static readonly Dictionary<string, int> numbers = new Dictionary<string, int> { { "Hall", 1 }, { "Break", 2 }, { "Wash", 3 }, { "Store", 4 }, { "Fitting", 5 }, { "Dye", 6 }, { "Boiler", 7 }, { "Pattern", 8 }, { "Dock", 9 }, { "Office", 10 }, { "Records", 11 }, { "Foyer", 12 }, { "Theater", 14 }, { "Backstage", 15 }, { "Stage", 16 }, { "Heads", 17 }, { "Laundry", 18 }, { "Booth", 19 }, { "Cloak", 20 }, { "Machines", 21 }, { "Scrap", 22 }, { "Floats", 23 } };
        static readonly Dictionary<string, string> ways = new Dictionary<string, string> { { "Office", "Upstairs. The stairs are in the sewing hall (1)" }, { "Records", "Upstairs. The stairs are in the sewing hall (1)" }, { "Booth", "Upstairs, through the records (11)" }, { "Film", "Upstairs, through the records (11)" }, { "Machines", "Downstairs. The stairs are backstage (15)" }, { "Scrap", "Outside. The door is in the laundry (18)" }, { "Floats", "Outside. The door is in the heads department (17)" } };
        /// <summary>The number on the sign over the door, or 0 for a room that has none.</summary>
        public static int No(string room) => plan == null && room != null && numbers.TryGetValue(room, out int n) ? n : 0;
        /// <summary>Exactly what stands on the door sign: "5  Fitting room".</summary>
        public static string Label(string room) { var r = Get(room); if (r == null) return ""; int n = No(room); return n > 0 ? n + "  " + r.title : r.title; }
        /// <summary>How to get to a room that is not on the ground floor.</summary>
        public static string Way(string room) => plan == null && room != null && ways.TryGetValue(room, out var s) ? s : "";
        public static Room Get(string name) { foreach (var r in rooms) if (r.name == name) return r; return null; }
        public static string Title(Vector3 p) { var r = At(p); return r != null ? r.title : ""; }

        /// <summary>Your own body. Your own flashlight does not see it, or your hand would block the light.</summary>
        public const uint Own = 1u << 15;
        /// <summary>Things that belong to no room: everything that moves and everything outside. Flashlights light these too.</summary>
        public const uint Outdoors = 1u | Moonlit;
        /// <summary>What stands under the open sky. The moon lights only this, so it never reaches into a room. One bit, because the engine rounds the mask of its main light.</summary>
        public const uint Moonlit = 1u << 14;
        /// <summary>Lamps only light their own room, so nothing shines through a wall.</summary>
        public static uint Layer(int room) => room == 14 ? 1u << 4 : room > 14 ? 1u << (room + 1) : room > 0 ? 1u << room : 1u; // the entrance shares its lamps with the washroom, which is far away. Bits 14 and 15 are taken, so the rooms after it move up by one

        // ---------- the overhead rail ----------

        public const float RailHeight = 3f;
        static Vector2[] corners => plan != null ? plan.rail : track; static readonly Vector2[] track = { new Vector2(-7, 9), new Vector2(-7, -1), new Vector2(19, -1), new Vector2(19, 11), new Vector2(7, 11), new Vector2(7, 39.5f), new Vector2(-7, 39.5f) };
        static List<Vector3> path; static float[] along; static float length;

        /// <summary>The rail as a closed row of points with rounded corners.</summary>
        public static List<Vector3> RailPath
        {
            get
            {
                if (path != null) return path; if (corners.Length < 3) { path = new List<Vector3> { Vector3.up * RailHeight, new Vector3(1, RailHeight, 0) }; along = new[] { 0f, 1f, 2f }; length = 2f; return path; }
                var p = new List<Vector3>(); int n = corners.Length; const float r = 1.3f;
                for (int i = 0; i < n; i++)
                {
                    Vector2 a = corners[(i + n - 1) % n], b = corners[i], c = corners[(i + 1) % n];
                    if (i == 0 && Mathf.Approximately(a.x, b.x)) { p.Add(new Vector3(b.x, RailHeight, b.y)); continue; }
                    Vector2 s = b + (a - b).normalized * r, e = b + (c - b).normalized * r;
                    for (int k = 0; k <= 6; k++) { float t = k / 6f; var q = Vector2.Lerp(Vector2.Lerp(s, b, t), Vector2.Lerp(b, e, t), t); p.Add(new Vector3(q.x, RailHeight, q.y)); }
                }
                path = p; along = new float[p.Count + 1];
                for (int i = 0; i < p.Count; i++) along[i + 1] = along[i] + Vector3.Distance(p[i], p[(i + 1) % p.Count]);
                length = along[p.Count];
                return path;
            }
        }
        public static float RailLength { get { var _ = RailPath; return length; } }

        /// <summary>Where you are after so many meters along the rail.</summary>
        public static Vector3 Rail(float d, out Vector3 dir)
        {
            var p = RailPath; d = Mathf.Repeat(d, length);
            int lo = 0, hi = p.Count;
            while (hi - lo > 1) { int m = (lo + hi) / 2; if (along[m] <= d) lo = m; else hi = m; }
            Vector3 a = p[lo], b = p[(lo + 1) % p.Count]; dir = (b - a).normalized;
            return Vector3.Lerp(a, b, (d - along[lo]) / Mathf.Max(along[lo + 1] - along[lo], 0.001f));
        }

        /// <summary>The spot on the rail nearest to a point.</summary>
        public static float RailNear(Vector3 at)
        {
            float best = float.MaxValue, d = 0;
            for (float q = 0; q < RailLength; q += 0.5f) { var p = Rail(q, out _); p.y = at.y; float s = (p - at).sqrMagnitude; if (s < best) { best = s; d = q; } }
            return d;
        }

        // ---------- small helpers ----------

        /// <summary>Distance for someone who has to walk: a floor up or down counts a lot more.</summary>
        public static float Far(Vector3 a, Vector3 b) { float y = Mathf.Abs(a.y - b.y); a.y = b.y = 0; return Vector3.Distance(a, b) + (y > 1.6f ? 12f : 0f); }
        /// <summary>The nearest place to walk. It looks close by first: a wide search prefers the floor straight below, which is wrong on stairs.</summary>
        public static Vector3 Ground(Vector3 p) { foreach (var r in new[] { 0.4f, 1f, 2f, 4f }) if (UnityEngine.AI.NavMesh.SamplePosition(p, out var hit, r, UnityEngine.AI.NavMesh.AllAreas)) return hit.position; return new Vector3(p.x, 0.05f, p.z); }
        /// <summary>Nothing solid between two points.</summary>
        public static bool Clear(Vector3 eye, Vector3 aim) => !Physics.Linecast(eye, aim, 1, QueryTriggerInteraction.Ignore);
    }
}
