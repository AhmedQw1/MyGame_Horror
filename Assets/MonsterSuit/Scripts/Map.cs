using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The plan of the factory in numbers. The builder and the game both read it, so they always agree.</summary>
    [NoAutoStaticsCleanup]
    public static class Map
    {
        public class Room
        {
            public int index; public string name, title; public float x0, z0, x1, z1, y, h;
            public Vector3 Center => new Vector3((x0 + x1) / 2, y, (z0 + z1) / 2);
            public bool Has(Vector3 p) => p.x >= x0 && p.x <= x1 && p.z >= z0 && p.z <= z1 && p.y > y - 0.6f && p.y < y + h + 0.5f;
        }

        static Room R(int i, string name, string title, float x0, float z0, float x1, float z1, float y, float h) => new Room { index = i, name = name, title = title, x0 = x0, z0 = z0, x1 = x1, z1 = z1, y = y, h = h };
        public static readonly Room[] rooms =
        {
            R(1, "Hall", "Sewing hall", -12, -9, 12, 9, 0, 7.5f), R(2, "Break", "Break room", -22, -9, -12, -1, 0, 3.4f), R(3, "Clock", "Clock corridor", -22, -1, -12, 3, 0, 3.4f), R(4, "Wash", "Washroom", -22, 3, -12, 9, 0, 3.4f),
            R(5, "Store", "Display figures", -12, 9, 2, 23, 0, 4.6f), R(6, "Fitting", "Fitting room", 2, 9, 12, 19, 0, 4.6f), R(7, "Dye", "Dye works", 12, -3, 26, 13, 0, 6f), R(8, "Boiler", "Boiler and power", 12, -17, 26, -3, 0, 5f),
            R(9, "Pattern", "Pattern room", 2, -21, 12, -9, 0, 4.2f), R(10, "Dock", "Loading dock", -20, -21, 2, -9, 0, 5.5f), R(11, "Office", "Foreman's office", -22, -9, -12, 0, 4, 3.2f), R(12, "Records", "Records", -22, 0, -12, 9, 4, 3.2f),
            R(13, "Yard", "Outside", -24, -36, 6, -21, 0, 14f), R(14, "Entry", "Staff entrance", -22, -21, -20, -9, 0, 3f),
        };

        public static Room At(Vector3 p)
        {
            Room best = null;
            foreach (var r in rooms) if (r.Has(p) && (best == null || r.y > best.y)) best = r;
            return best;
        }
        public static Room Get(string name) { foreach (var r in rooms) if (r.name == name) return r; return null; }
        public static string Title(Vector3 p) { var r = At(p); return r != null ? r.title : ""; }

        /// <summary>Your own body. Your own flashlight does not see it, or your hand would block the light.</summary>
        public const uint Own = 1u << 15;
        /// <summary>Things that belong to no room: everything that moves and everything outside. Flashlights light these too.</summary>
        public const uint Outdoors = 1u | 1u << 14;
        /// <summary>Lamps only light their own room, so nothing shines through a wall.</summary>
        public static uint Layer(int room) => room == 14 ? 1u << 4 : room > 0 ? 1u << room : 1u; // the entrance shares its lamps with the washroom, which is far away

        // ---------- the overhead rail ----------

        public const float RailHeight = 3f;
        static readonly Vector2[] corners = { new Vector2(-7, 9), new Vector2(-7, -1), new Vector2(19, -1), new Vector2(19, 11), new Vector2(7, 11), new Vector2(7, 14), new Vector2(-7, 14) };
        static List<Vector3> path; static float[] along; static float length;

        /// <summary>The rail as a closed row of points with rounded corners.</summary>
        public static List<Vector3> RailPath
        {
            get
            {
                if (path != null) return path;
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
