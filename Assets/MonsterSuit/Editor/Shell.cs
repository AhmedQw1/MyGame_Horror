using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>Walls, floors, roofs, stairs, the rail and the lamps. The furniture comes from Furnish.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class Shell
    {
        public const float Half = 0.15f;

        public class Gap
        {
            /// <summary>True when the wall runs along x, so line is a z.</summary>
            public bool alongX; public float line, at, w, y, h; public string kind;
            public Vector3 Center => alongX ? new Vector3(at, y, line) : new Vector3(line, y, at);
            public float Yaw => alongX ? 0f : 90f;
        }
        static Gap X(string kind, float x, float z, float w = 1.3f, float h = 2.25f, float y = 0) => new Gap { alongX = true, line = z, at = x, w = w, h = h, y = y, kind = kind };
        static Gap Z(string kind, float x, float z, float w = 1.3f, float h = 2.25f, float y = 0) => new Gap { alongX = false, line = x, at = z, w = w, h = h, y = y, kind = kind };

        public static readonly Gap[] gaps =
        {
            X("door", -17, -1), X("door", -15.5f, -9), Z("arch", -12, 1, 2.6f, 2.8f), X("door", -19, 3), Z("door", -12, 6),
            X("gate", -7, 9, 2.4f, 3.6f), X("door", -1, 9), X("door", 7.5f, 9), Z("gate", 12, -1, 2.4f, 3.6f), Z("door", 12, -6), X("arch", -5, -9, 3f, 3f), X("door", 7, -9), X("window", 10.2f, -9, 2.4f, 1.3f, 1.1f),
            Z("gate", 12, 11, 2.4f, 3.6f), X("door", 20, -3), Z("gate", 2, 14, 2.4f, 3.6f), Z("door", 12, -13), Z("door", 2, -15), X("shutter", -9, -21, 3.4f, 3.4f),
            Z("door", -12, -1.2f, 1.2f, 2.2f, 4), Z("door", -12, 4, 1.2f, 2.2f, 4), X("door", -18, 0, 1.2f, 2.2f, 4), Z("window", -12, -5.8f, 4f, 1.5f, 5f),
            // The way in from the yard, and the gate the car drives through.
            X("door", -21, -9, 1.2f), X("staff", -21, -21, 1.2f), X("open", -9, -36, 9.2f, 4.2f),
            // North of the old rooms: the foyer, the theater and everything around it. The rail runs through the five gates.
            X("gate", -7, 23, 2.4f, 3.4f), X("gate", -7, 29, 2.4f, 3.4f), X("gate", 7, 19, 2.4f, 3.6f), X("gate", 7, 23, 2.4f, 3.4f), X("gate", 7, 29, 2.4f, 3.4f),
            X("door", -13.4f, 9, 1.2f), Z("door", -12, 25), X("gate", 22.8f, 13, 2f, 3f), X("window", 19.75f, 13, 2.8f, 1.2f, 1.2f), X("gate", 16, 29, 2.4f, 3.2f), Z("door", 12, 26), Z("gate", 12, 45.5f, 2.4f, 3f, 1),
            X("door", -13.5f, 9, 1.2f, 2.2f, 4), Z("door", -12, 30.6f, 1.2f, 2.2f, 4), X("door", -3.5f, 29, 1.2f, 2.2f, 4), X("window", 0, 29, 3f, 1.1f, 5.2f), X("open", 0, 41, 20f, 5.2f, 1),
            // Under the stage.
            Z("arch", 12, 39, 1.5f, 2.2f, -3), Z("door", 12, 44, 1.2f, 2.2f, -3), X("mouth", 0, 38, 1.8f, 1.8f, -2.9f),
            // Out to the scrapyard in the west and the floats in the east.
            Z("door", -22, 16.5f), Z("door", -12, 35), Z("door", 26, 17.5f), Z("door", 22, 45.5f),
        };

        class Skin { public string floor, low, high, top, foot = "iron"; public float band; }
        static Skin S(string floor, string low, float band, string high, string top, string foot = "iron") => new Skin { floor = floor, low = low, band = band, high = high, top = top, foot = foot };
        static readonly Dictionary<string, Skin> skins = new Dictionary<string, Skin>
        {
            { "Hall", S("floor hall", "wall green brick", 1.7f, "wall brick", "ceiling sheet") }, { "Break", S("floor lino", "wall wood", 1.1f, "wall plaster", "ceiling", "wood") }, { "Clock", S("floor tiles", "wall green brick", 1.5f, "wall plaster", "ceiling") }, { "Wash", S("floor wash", "wall tile", 2.1f, "wall plaster", "ceiling") },
            { "Store", S("floor rubbed", "wall old brick", 0, "wall old brick", "ceiling concrete") }, { "Fitting", S("floor wood", "wall red", 1.4f, "wall peeling", "ceiling concrete", "wood") }, { "Dye", S("floor painted", "wall square", 2.4f, "wall concrete", "ceiling concrete") }, { "Boiler", S("floor rubbed", "wall green brick", 1.5f, "wall concrete", "ceiling concrete") },
            { "Pattern", S("floor wood", "wall wood", 1.1f, "wall factory", "ceiling concrete", "wood") }, { "Dock", S("floor dock", "wall yellow", 1.2f, "wall slab", "ceiling sheet") }, { "Office", S("floor wood", "wall wood", 1.2f, "wall plaster", "ceiling", "wood") }, { "Records", S("floor lino", "wall green brick", 1.2f, "wall factory", "ceiling") },
            { "Yard", S("floor dock", "wall works brick", 0, "wall works brick", null) }, { "Entry", S("floor tiles", "wall green brick", 1.3f, "wall peeling", "ceiling") },
            { "Theater", S("floor wood", "wall red", 2.6f, "wall peeling", "ceiling concrete", "wood") }, { "Stage", S("floor wood", "wall old brick", 0, "wall old brick", "ceiling sheet") }, { "Backstage", S("floor wood old", "wall wood", 1.4f, "wall old brick", "ceiling sheet") }, { "Foyer", S("floor tiles", "wall red", 1.3f, "wall plaster", "ceiling", "wood") },
            { "Heads", S("floor painted", "wall yellow", 1.4f, "wall factory", "ceiling sheet") }, { "Laundry", S("floor wash", "wall tile", 1.9f, "wall plaster", "ceiling concrete") }, { "Film", S("floor lino", "wall wood", 1.1f, "wall plaster", "ceiling", "wood") }, { "Booth", S("floor wood", "wall wood", 1.1f, "wall peeling", "ceiling", "wood") },
            { "Machines", S("floor rubbed", "wall old brick", 1.2f, "wall concrete", "ceiling concrete") }, { "Hidden", S("floor wood", "wall wood", 1.1f, "wall plaster", "ceiling concrete", "wood") }, { "Cellar", S("floor rubbed", "wall old brick", 0, "wall old brick", "ceiling concrete") }, { "Cloak", S("floor wood", "wall red", 1.4f, "wall plaster", "ceiling concrete", "wood") },
        };
        /// <summary>Roof windows: room, from and to on z, from and to on x.</summary>
        static (string, float, float, float, float)[] skylights => Map.Skylights;
        /// <summary>Holes in floors, and in roofs that lie under a floor: room, true for the roof, from and to on x, from and to on z.</summary>
        internal static readonly (string room, bool roof, float x0, float x1, float z0, float z1)[] holes = { ("Hall", false, -0.9f, 0.9f, 3.6f, 6.1f), ("Backstage", false, 12.15f, 13.85f, 32.6f, 37.8f), ("Cellar", true, 12.15f, 13.85f, 32.6f, 37.8f), ("Stage", false, -1.2f, 1.2f, 44.8f, 47.2f), ("Machines", true, -1.2f, 1.2f, 44.8f, 47.2f) };
        /// <summary>What is left of a floor or a roof around its hole.</summary>
        static IEnumerable<(float x0, float x1, float z0, float z1)> Left(Map.Room r, bool roof)
        {
            var h = holes.FirstOrDefault(q => q.room == r.name && q.roof == roof); if (h.room == null) { yield return (r.x0, r.x1, r.z0, r.z1); yield break; }
            yield return (r.x0, r.x1, r.z0, h.z0); yield return (r.x0, r.x1, h.z1, r.z1); yield return (r.x0, h.x0, h.z0, h.z1); yield return (h.x1, r.x1, h.z0, h.z1);
        }
        /// <summary>Under the sky, but not in the yard, which has walls of its own.</summary>
        static bool Out(Vector3 p) { var r = Map.At(p); return r == null || r.open && r.name != "Yard"; }

        public static void Build()
        {
            foreach (var r in Map.rooms) if (skins.TryGetValue(r.name, out var s)) Room(r, s);
            foreach (var g in gaps) if (g.kind != "open" && g.kind != "mouth") Frame(g);
            Hall(); Rail(); Theater(); Stage(); Backstage(); Under(); Throat(); Film();
        }

        static void Room(Map.Room r, Skin s)
        {
            Vector3 mid = r.Center + Vector3.up; float w = r.x1 - r.x0, d = r.z1 - r.z0;
            // Floor and roof reach under the walls, so no line of light shows.
            foreach (var (x0, x1, z0, z1) in Left(r, false)) if (x1 - x0 > 0.01f && z1 - z0 > 0.01f) { var c = new Vector3((x0 + x1) / 2, r.y, (z0 + z1) / 2); Face(Mat(s.floor), c, Vector3.right * (x1 - x0), Vector3.forward * (z1 - z0), mid, 2); Solid("Floor " + r.name, c + Vector3.down * 0.15f, new Vector3(x1 - x0, 0.3f, z1 - z0)); }
            if (s.top != null) Roof(r, s.top, mid);
            Side(r, s, mid, true, r.z0, 1); Side(r, s, mid, true, r.z1, -1); Side(r, s, mid, false, r.x0, 1); Side(r, s, mid, false, r.x1, -1);
        }

        static void Roof(Map.Room r, string look, Vector3 mid)
        {
            float top = r.y + r.h; var holes = skylights.Where(q => q.Item1 == r.name).OrderBy(q => q.Item2).ToList(); float z = r.z0;
            // Solid as well, else a head goes through it from the top of a shelf. On the layer of the handrails: it stops bodies, not looks, and nobody plans a way over it.
            void Cover(float x0, float x1, float z0, float z1, float at) => Solid("Ceiling", new Vector3((x0 + x1) / 2, at + 0.06f, (z0 + z1) / 2), new Vector3(x1 - x0, 0.12f, z1 - z0)).gameObject.layer = 2;
            void Part(float x0, float x1, float z0, float z1) { if (x1 - x0 > 0.01f && z1 - z0 > 0.01f) Cover(x0, x1, z0, z1, top); if (x1 - x0 > 0.01f && z1 - z0 > 0.01f) Face(Mat(look), new Vector3((x0 + x1) / 2, top, (z0 + z1) / 2), Vector3.right * (x1 - x0), Vector3.back * (z1 - z0), mid, 2); }
            if (Shell.holes.Any(q => q.room == r.name && q.roof)) { foreach (var (x0, x1, z0, z1) in Left(r, true)) Part(x0, x1, z0, z1); return; }
            foreach (var (_, a, b, x0, x1) in holes)
            {
                Part(r.x0, r.x1, z, a); Part(r.x0, x0, a, b); Part(x1, r.x1, a, b); z = b;
                float up = 0.5f; const float low = 0.025f; var c = new Vector3((x0 + x1) / 2, top + (up - low) / 2, (a + b) / 2);
                foreach (var q in new[] { -1, 1 }) { Beam("iron", c + new Vector3(0, 0, q * (b - a) / 2), new Vector3(x1 - x0 + 0.1f, up + low, 0.08f), null, 2, mid); Beam("iron", c + new Vector3(q * (x1 - x0) / 2, 0, 0), new Vector3(0.08f, up + low - 0.004f, b - a), null, 2, mid); }
                int n = Mathf.RoundToInt((x1 - x0) / 1.2f);
                for (int i = 1; i < n; i++) Beam("iron", new Vector3(Mathf.Lerp(x0, x1, i / (float)n), top + up, c.z), new Vector3(0.06f, 0.08f, b - a), null, 1, mid);
                Beam("iron", new Vector3(c.x, top + up, c.z), new Vector3(x1 - x0, 0.09f, 0.07f), null, 1, mid);
                Cover(x0, x1, a, b, top + up + 0.02f); Face(Mat("glass dirty"), new Vector3(c.x, top + up + 0.02f, c.z), Vector3.right * (x1 - x0), Vector3.back * (b - a), mid, 0);
            }
            Part(r.x0, r.x1, z, r.z1);
        }

        /// <summary>One wall seen from inside a room, with its doors and windows cut out.</summary>
        static void Side(Map.Room r, Skin s, Vector3 mid, bool alongX, float line, int inward)
        {
            float a = alongX ? r.x0 : r.z0, b = alongX ? r.x1 : r.z1, face = line + inward * Half, low = r.y, top = r.y + (r.name == "Yard" ? 4.2f : r.h);
            if (r.name == "Yard" && alongX && line > -25) { top = 7f; }
            var mine = gaps.Where(g => g.alongX == alongX && Mathf.Abs(g.line - line) < 0.01f && g.at > a && g.at < b && g.y + g.h > low && g.y < top).ToList();
            var cuts = new List<float> { a, b }; foreach (var g in mine) { cuts.Add(g.at - g.w / 2); cuts.Add(g.at + g.w / 2); } cuts = cuts.Distinct().OrderBy(q => q).ToList();
            Vector3 P(float u, float y, float off = 0) => alongX ? new Vector3(u, y, face + inward * off) : new Vector3(face + inward * off, y, u);
            Vector3 right = alongX ? Vector3.right * -inward : Vector3.forward * inward;
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float u0 = cuts[i], u1 = cuts[i + 1], c = (u0 + u1) / 2, w = u1 - u0; if (w < 0.01f) continue;
                var solid = new List<(float, float)>(); float y = low;
                foreach (var g in mine.Where(q => Mathf.Abs(q.at - c) < q.w / 2).OrderBy(q => q.y)) { if (g.y > y) solid.Add((y, g.y)); y = Mathf.Max(y, g.y + g.h); }
                if (y < top) solid.Add((y, top));
                foreach (var (y0, y1) in solid)
                {
                    float band = low + s.band;
                    void Wall(string look, float v0, float v1) { if (v1 - v0 > 0.005f) Face(Mat(look), P(c, (v0 + v1) / 2), right * w, Vector3.up * (v1 - v0), mid, 0); }
                    if (s.band > 0) { Wall(s.low, y0, Mathf.Min(y1, band)); Wall(s.high, Mathf.Max(y0, band), y1); } else Wall(s.high, y0, y1);
                    if (s.band > 0 && y0 < band && y1 > band) Beam(s.foot, P(c, band, 0.012f), alongX ? new Vector3(w, 0.05f, 0.03f) : new Vector3(0.03f, 0.05f, w), null, 0, mid);
                    if (y0 <= low + 0.01f && r.name != "Yard") Beam(s.foot, P(c, low + 0.07f, 0.014f), alongX ? new Vector3(w, 0.14f, 0.028f) : new Vector3(0.028f, 0.14f, w), null, 0, mid);
                    // Invisible blocks inside the wall and on top of it. They keep moonlight out, the thin faces alone let a line through.
                    bool Open(float u) => Out(P(u, (y0 + y1) / 2, -Half)); float e0 = i == 0 ? (Open(a - 0.4f) ? 0.7f : Half) : 0, e1 = i + 2 == cuts.Count ? (Open(b + 0.4f) ? 0.7f : Half) : 0, long_ = w + e0 + e1, at = c + (e1 - e0) / 2, under = y0 <= low + 0.01f ? 0.4f : 0f;
                    float deep = Open(c) && Out(P(c, (y0 + y1) / 2, -0.6f)) ? 0.3f : 0.19f, back = -0.08f - deep / 2; Beam("black", P(at, (y0 - under + y1) / 2, back), alongX ? new Vector3(long_, y1 - y0 + under, deep) : new Vector3(deep, y1 - y0 + under, long_), null, 3, mid);
                    if (y1 >= top - 0.01f && r.name != "Yard") { float thick = r.y < 0 ? 0.18f : 0.36f; Beam("black", P(at, top + 0.02f + thick / 2, 0.1f), alongX ? new Vector3(long_, thick, 0.5f) : new Vector3(0.5f, thick, long_), null, 3, mid); }
                    var box = P(c, (y0 + y1) / 2, -Half / 2); Solid("Wall", box, alongX ? new Vector3(w, y1 - y0, Half) : new Vector3(Half, y1 - y0, w));
                }
            }
        }

        static void Frame(Gap g)
        {
            // A frame is seen from both sides, so both rooms count it as their own.
            var way = g.alongX ? Vector3.forward : Vector3.right; int Room(Vector3 p) => Map.At(p)?.index ?? 0; between = (Room(g.Center + Vector3.up * 0.3f - way * 0.5f), Room(g.Center + Vector3.up * 0.3f + way * 0.5f)); try { Frame_(g); } finally { between = null; }
        }
        static void Frame_(Gap g)
        {
            var q = Quaternion.Euler(0, g.Yaw, 0); var c = g.Center; string look = g.kind == "gate" || g.kind == "shutter" ? "yellow" : g.kind == "window" ? "iron" : "girder"; float t = 0.09f, deep = Half * 2 + 0.06f;
            foreach (var s in new[] { -1, 1 }) Beam(look, c + q * new Vector3(s * (g.w / 2 - t / 2 + 0.02f), g.h / 2, 0), new Vector3(t, g.h, deep), q, 1, c + Vector3.up * 0.1f);
            Beam(look, c + Vector3.up * (g.h - t / 2 + 0.02f), new Vector3(g.w + 0.04f, t, deep), q, 1, c + Vector3.up * 0.1f);
            if (g.kind == "window")
            {
                Beam(look, c + Vector3.up * t / 2, new Vector3(g.w, t, deep + 0.12f), q);
                int n = Mathf.RoundToInt(g.w / 0.8f); for (int i = 1; i < n; i++) Beam(look, c + q * new Vector3(-g.w / 2 + g.w * i / n, g.h / 2, 0), new Vector3(0.035f, g.h, 0.05f), q);
                Beam(look, c + Vector3.up * g.h * 0.55f, new Vector3(g.w, 0.035f, 0.05f), q);
                Face(Mat("glass dirty"), c + Vector3.up * g.h / 2, q * Vector3.right * g.w, Vector3.up * g.h, c, 0); Solid("Window", c + Vector3.up * g.h / 2, new Vector3(g.w, g.h, 0.1f), q);
            }
            else Beam("floor plate", c + Vector3.up * 0.004f, new Vector3(g.w, 0.02f, deep + 0.2f), q, 0);
        }

        // ---------- the sewing hall: columns, trusses, catwalk and stairs ----------

        static void Hall()
        {
            const float top = 7.5f, walk = 4f;
            foreach (var x in new[] { -8.4f, -2.8f, 2.8f, 8.4f })
            {
                foreach (var z in new[] { -5.6f, 3.6f })
                {
                    if (x < -8 && z < 0) continue;
                    var p = new Vector3(x, 0, z); Girder("girder", p, p + Vector3.up * (top - 0.6f), 0.26f, 0.24f); Beam("iron", p + Vector3.up * 0.04f, new Vector3(0.5f, 0.08f, 0.5f)); Solid("Column", p + Vector3.up * (top - 0.6f) / 2, new Vector3(0.3f, top - 0.6f, 0.3f));
                    Beam("yellow", p + Vector3.up * 0.7f, new Vector3(0.275f, 0.5f, 0.29f));
                }
                // Roof trusses.
                Girder("girder", new Vector3(x, top - 0.18f, -9), new Vector3(x, top - 0.18f, 9), 0.26f); Girder("girder", new Vector3(x, top - 1.1f, -9), new Vector3(x, top - 1.1f, 9), 0.18f, 0.14f);
                for (int i = 0; i < 12; i++) { float z0 = -9 + i * 1.5f; Girder("girder", new Vector3(x, i % 2 == 0 ? top - 1.05f : top - 0.25f, z0), new Vector3(x, i % 2 == 0 ? top - 0.25f : top - 1.05f, z0 + 1.5f), 0.09f, 0.09f); }
            }
            // Catwalk: along the west wall from the stairs to the corner, then along the north wall to the east.
            Walk(-11.85f, -10f, -2.2f, 8.85f); Walk(-10f, 11.85f, 6.9f, 8.85f);
            void Walk(float x0, float x1, float z0, float z1)
            {
                var c = new Vector3((x0 + x1) / 2, walk, (z0 + z1) / 2); var room = new Vector3(c.x, 1, c.z);
                Face(Mat("floor grid"), c, Vector3.right * (x1 - x0), Vector3.forward * (z1 - z0), room, 2); Face(Mat("floor grid"), c + Vector3.down * 0.05f, Vector3.right * (x1 - x0), Vector3.back * (z1 - z0), room, 0);
                Solid("Walk", c + Vector3.down * 0.08f, new Vector3(x1 - x0, 0.16f, z1 - z0));
            }
            Girder("girder", new Vector3(-10, walk - 0.16f, -2.2f), new Vector3(-10, walk - 0.16f, 6.9f), 0.24f); Girder("girder", new Vector3(-10, walk - 0.16f, 6.9f), new Vector3(11.85f, walk - 0.16f, 6.9f), 0.24f);
            for (float x = -8.4f; x < 12; x += 2.8f) { Girder("girder", new Vector3(x, walk - 0.13f, 6.9f), new Vector3(x, walk - 0.13f, 8.9f), 0.16f, 0.1f); if (x > -6 && x < 10 && Mathf.Abs(x) > 1) { var p = new Vector3(x, 0, 6.9f); Girder("girder", p, p + Vector3.up * (walk - 0.28f), 0.16f, 0.16f); Solid("Post", p + Vector3.up * 2, new Vector3(0.18f, 4, 0.18f)); } }
            Handrail(new Vector3(-10, walk, -2.2f), new Vector3(-10, walk, 6.9f)); Handrail(new Vector3(-10, walk, 6.9f), new Vector3(10.4f, walk, 6.9f));
            Stairs(new Vector3(-11.1f, 0, -7.2f), new Vector3(-11.1f, walk, -2.2f), 1.4f); Stairs(new Vector3(11.1f, 0, 0.7f), new Vector3(11.1f, walk, 6.9f), 1.4f);
        }

        public static void Handrail(Vector3 a, Vector3 b, bool solid = true)
        {
            var d = b - a; float L = new Vector2(d.x, d.z).magnitude; int n = Mathf.Max(1, Mathf.RoundToInt(L / 1.3f)); var up = Vector3.up;
            Tube("yellow", new[] { a + up * 1.02f, b + up * 1.02f }, 0.022f, 7); Tube("yellow", new[] { a + up * 0.55f, b + up * 0.55f }, 0.016f, 6);
            for (int i = 0; i <= n; i++) { var p = Vector3.Lerp(a, b, i / (float)n); Tube("yellow", new[] { p, p + up * 1.02f }, 0.02f, 6); }
            if (solid) { var q = Quaternion.LookRotation(d); Solid("Rail", (a + b) / 2 + up * 0.6f, new Vector3(0.06f, 1.2f, d.magnitude - (Mathf.Abs(d.y) > 0.5f ? 0.85f : 0f)), q).gameObject.layer = 2; }
            Beam("iron", (a + b) / 2 + up * 0.06f, new Vector3(0.012f, 0.12f, d.magnitude), Quaternion.LookRotation(d));
        }

        static void Stairs(Vector3 a, Vector3 b, float w, bool rails = true)
        {
            var d = b - a; var flat = new Vector3(d.x, 0, d.z); int n = Mathf.RoundToInt(d.y / 0.2f); var q = Quaternion.LookRotation(flat);
            for (int i = 0; i < n; i++) Beam("floor grid", a + flat * ((i + 0.5f) / n) + Vector3.up * (d.y * (i + 1) / n - 0.02f), new Vector3(w, 0.04f, flat.magnitude / n + 0.03f), q, 1, a + Vector3.up);
            foreach (var s in new[] { -1, 1 }) { var o = q * Vector3.right * (s * (w / 2 + 0.03f)); Beam("girder", (a + b) / 2 + o - Vector3.up * 0.1f, new Vector3(0.05f, 0.26f, d.magnitude), Quaternion.LookRotation(d), 1, a + Vector3.up); if (rails && Map.At(a + o * 1.4f + Vector3.up) != null) Handrail(a + o + Vector3.up * 0.05f, b + o + Vector3.up * 0.05f, Mathf.Abs((a + o).x) < 11.2f); }
            // People and monsters walk on a smooth slope through the middle of the steps, so that no foot sinks into them. It starts half a step early and ends on the last one.
            var half = flat / (2 * n); Slope(a - half, b - half, w); Solid("Slope", b - half / 2 - Vector3.up * 0.05f, new Vector3(w, 0.1f, half.magnitude), q);
        }

        // ---------- the overhead rail ----------

        static void Rail()
        {
            var p = Map.RailPath;
            for (int i = 0; i < p.Count; i++)
            {
                Vector3 a = p[i], b = p[(i + 1) % p.Count]; var up = Vector3.up * 0.09f; float L = Vector3.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(L / 4f));
                for (int k = 0; k < n; k++) Girder("yellow", Vector3.Lerp(a, b, k / (float)n) + up, Vector3.Lerp(a, b, (k + 1) / (float)n) + up, 0.15f, 0.09f);
            }
            for (float d = 1.2f; d < Map.RailLength; d += 2.9f)
            {
                var at = Map.Rail(d, out var dir); var r = Map.At(new Vector3(at.x, 1, at.z)); if (r == null) continue; float top = r.y + r.h;
                if (gaps.Any(g => (g.Center - new Vector3(at.x, g.y, at.z)).magnitude < 0.6f)) continue;
                // Under the catwalk the rail hangs from the catwalk.
                if (r.name == "Hall" && (at.z > 6.8f)) top = 3.9f; if (r.name == "Theater" && at.z < 32f) top = 3.84f;
                Tube("iron", new[] { at + Vector3.up * 0.16f, new Vector3(at.x, top, at.z) }, 0.018f, 6); Beam("iron", at + Vector3.up * 0.18f, new Vector3(0.16f, 0.05f, 0.1f), Quaternion.LookRotation(dir));
            }
        }

        // ---------- lamps ----------

        public static Transform lamps;
        static Color warm => Styles.Lamp; static Color cold => Styles.Strip; static Color red => Styles.Emergency;

        public static Lamp Make(string name, Vector3 at, Vector3 aim, Lamp.Kind kind, Color c, float power, float range, float angle, bool shadow, float broken, Vector3 glass, Vector3 glassSize, string on, bool fog = true)
        {
            var t = Body(name, lamps); t.position = at; var l = Body("Light", t).gameObject.AddComponent<Light>(); l.transform.rotation = Quaternion.LookRotation(aim, Mathf.Abs(aim.y) > 0.9f ? Vector3.forward : Vector3.up);
            l.type = angle > 170 ? LightType.Point : LightType.Spot; if (l.type == LightType.Spot) { l.spotAngle = angle; l.innerSpotAngle = angle * 0.45f; }
            l.color = c; l.intensity = power; l.range = range; l.shadows = shadow ? LightShadows.Soft : LightShadows.None; l.lightmapBakeType = LightmapBakeType.Mixed; l.bounceIntensity = 2f; l.shadowNearPlane = 0.2f; l.shadowStrength = 1f;
            var data = l.gameObject.AddComponent<UniversalAdditionalLightData>(); var r = Map.At(at); data.renderingLayers = (r != null ? Map.Layer(r.index) : 0u) | 1u; data.customShadowLayers = false; data.softShadowQuality = SoftShadowQuality.UsePipelineSettings;
#if VOLUMETRIC_FOG
            data.affectsVolumetricFog = fog;
#endif
           
            var lamp = t.gameObject.AddComponent<Lamp>(); lamp.kind = kind; lamp.bulb = l; lamp.broken = broken; lamp.mayShadow = shadow; lamp.on = Mat(on); lamp.off = Mat("black");
            if (glassSize != Vector3.zero)
            {
                var g = GameObject.CreatePrimitive(glassSize.x > glassSize.y * 4 && glassSize.x < glassSize.z * 1.5f ? PrimitiveType.Cylinder : Mathf.Abs(glassSize.x - glassSize.z) < 0.02f ? PrimitiveType.Sphere : PrimitiveType.Cube); g.name = "Glass"; Object.DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(t, false); g.transform.localPosition = glass; g.transform.localScale = glassSize; g.transform.localRotation = Quaternion.identity;
                lamp.glass = g.GetComponent<Renderer>(); lamp.glass.sharedMaterial = lamp.off; lamp.glass.shadowCastingMode = ShadowCastingMode.Off;
            }
            return lamp;
        }

        /// <summary>A factory lamp on a chain. Drop is how far under the ceiling the shade hangs.</summary>
        public static void Hang(float x, float z, float ceiling, float drop, float power, bool shadow = true, float broken = 0, Lamp.Kind kind = Lamp.Kind.Main)
        {
            var top = new Vector3(x, ceiling, z); float roof = Art.Over(x, z, ceiling - 0.02f, ceiling + 1.6f) ?? ceiling; if (roof > ceiling + 0.004f) Tube("cable", new[] { top + Vector3.down * 0.02f, new Vector3(x, roof + 0.06f, z) }, 0.012f, 5, 0, 0); if (drop > 1.36f) Tube("cable", new[] { top, top + Vector3.down * (drop - 1.3f) }, 0.012f, 5, 0, 0);
            Put("hanging_industrial_lamp", top + (drop > 1.36f ? Vector3.down * (drop - 1.36f) : Vector3.up * 0.018f), (x * 37 + z * 61) % 360, 1, false, At.Top); var at = top + Vector3.down * (drop - 0.08f);
            Make("Hanging lamp", at, Vector3.down, kind, warm, power, drop + 9f, 118, shadow, broken, new Vector3(0, 0.1f, 0), new Vector3(0.2f, 0.02f, 0.2f), "lamp on");
        }

        /// <summary>A small lamp on a wall, for places where guests or workers walked past.</summary>
        public static Lamp Sconce(float x, float y, float z, float yaw, float power, float broken = 0, Lamp.Kind kind = Lamp.Kind.Main, bool cool = false)
        {
            var q = Quaternion.Euler(0, yaw, 0); var at = new Vector3(x, y, z); Put("industrial_wall_sconce", at, yaw, 1, false, At.Back);
            var l = Make("Wall lamp", at + q * new Vector3(0, -0.13f, 0.14f), q * new Vector3(0, -0.8f, 0.6f), kind, cool ? cold : warm, power, 7.5f, 156, false, broken, Vector3.zero, new Vector3(0.05f, 0.06f, 0.05f), cool ? "lamp cold" : "lamp on"); l.glass.transform.rotation = q; return l; // the shade hangs in front of its board, the bulb looks out below it
        }

        /// <summary>A strip light. Long side along x, or along z with turn.</summary>
        public static void Tubes(float x, float y, float z, bool turn, float power, bool shadow = false, float broken = 0, Lamp.Kind kind = Lamp.Kind.Main, float ceiling = 0)
        {
            var at = new Vector3(x, y, z); var q = Quaternion.Euler(0, turn ? 90 : 0, 0); Beam("whitepaint", at + Vector3.up * 0.05f, new Vector3(1.35f, 0.07f, 0.16f), q, 0); foreach (var s in new[] { -1, 1 }) Beam("whitepaint", at + q * new Vector3(s * 0.65f, 0, 0), new Vector3(0.05f, 0.09f, 0.17f), q, 0);
            if (ceiling > y + 0.12f) foreach (var s in new[] { -1, 1 }) Tube("cable", new[] { at + q * new Vector3(s * 0.5f, 0.08f, 0), at + q * new Vector3(s * 0.5f, ceiling - y, 0) }, 0.008f, 4, 0, 0);
            else foreach (var s in new[] { -1, 1 }) { var up = at + q * new Vector3(s * 0.5f, 0.07f, 0); float roof = Art.Over(up.x, up.z, up.y + 0.02f, up.y + 1.2f) ?? up.y; if (roof > up.y) Tube("iron", new[] { up, new Vector3(up.x, roof + 0.01f, up.z) }, 0.012f, 5, 0, 0); }
            var l = Make("Strip light", at, Vector3.down, kind, cold, power, 9f, 150, shadow, broken, Vector3.zero, new Vector3(1.22f, 0.035f, 0.09f), "lamp cold"); l.transform.rotation = q; l.bulb.transform.rotation = Quaternion.LookRotation(Vector3.down);
        }

        /// <summary>The red wall lamp that burns while the power is off.</summary>
        public static void Red(float x, float y, float z, float yaw, float power = 5f)
        {
            Bulkhead("Emergency lamp", new Vector3(x, y, z), yaw, new Vector3(0, -0.35f, 1), Lamp.Kind.Emergency, red, power, 11f, 160, true, 0, "red");
        }
        /// <summary>A lamp behind bars on a wall. Its own ribbed glass glows, nothing is stuck in front of it. Aim is seen from the lamp.</summary>
        public static Lamp Bulkhead(string name, Vector3 at, float yaw, Vector3 aim, Lamp.Kind kind, Color c, float power, float range, float angle, bool shadow, float broken, string tone)
        {
            const string model = "industrial_wall_lamp"; var q = Quaternion.Euler(0, yaw, 0); Put(model, at, yaw, 1, false, At.Back); var l = Make(name, at + q * new Vector3(0, 0, 0.25f), q * aim, kind, c, power, range, angle, shadow, broken, Vector3.zero, Vector3.zero, "lamp on");
            var g = Body("Glass", l.transform); g.SetPositionAndRotation(at, q); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Glass(model, 1, At.Back); var r = g.gameObject.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; l.on = Mat(model + "_1 lit " + tone); l.off = Mat(model + "_1"); r.sharedMaterial = l.off; var room = Map.At(l.transform.position); r.renderingLayerMask = (room != null ? Map.Layer(room.index) : 0u) | 1u; l.glass = r; return l;
        }
        /// <summary>This lamp shines into another room too, where nothing is between them.</summary>
        public static void Also(Lamp l, string room) => l.bulb.GetComponent<UniversalAdditionalLightData>().renderingLayers |= Map.Layer(Map.Get(room).index);

        /// <summary>
        /// Soft light that only exists while the bounced light is worked out: the night sky that leaks in everywhere, and the light of the lamps that comes back from everything.
        /// It ends up in the probes, so walls, doors, suits and people all get it, and the game pays nothing. The objects themselves are left out of the built game.
        /// </summary>
        public static void Fill(bool lampsOn, Color c, float power)
        {
            var all = Body(lampsOn ? "Fill power on" : "Fill power off", null); all.tag = "EditorOnly";
            foreach (var r in Map.rooms)
            {
                if (r.open || r.name == "Throat") continue; var l = Body(r.name, all).gameObject.AddComponent<Light>(); l.type = LightType.Rectangle; l.lightmapBakeType = LightmapBakeType.Baked; l.areaSize = new Vector2((r.x1 - r.x0) * 0.8f, (r.z1 - r.z0) * 0.8f);
                l.transform.SetPositionAndRotation(r.Center + Vector3.up * (r.h - 0.35f), Quaternion.Euler(90, 0, 0)); l.color = c; l.intensity = power * Mathf.Lerp(1.1f, 2.2f, Mathf.InverseLerp(3.4f, 7f, r.h)); l.bounceIntensity = 1; l.range = 30; l.shadows = LightShadows.Soft; l.gameObject.tag = "EditorOnly";
            }
        }

        public static Lamp Glow(string name, Vector3 at, Color c, float power, float range, Lamp.Kind kind, bool shadow = false) => Make(name, at, Vector3.down, kind, c, power, range, 180, shadow, 0, Vector3.zero, Vector3.zero, "lamp on");
        public static Lamp Desk(Vector3 at, Vector3 aim, float power, Lamp.Kind kind = Lamp.Kind.Main) => Make("Desk lamp", at, aim, kind, warm, power, 5f, 100, false, 0, Vector3.zero, new Vector3(0.05f, 0.05f, 0.05f), "lamp on", false);
    }
}
