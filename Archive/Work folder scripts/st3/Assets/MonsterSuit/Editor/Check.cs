using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// Goes over every single thing in the Costume Works and lists what floats, sinks in, cuts into something else, hangs on nothing, hides behind something,
    /// has the wrong size, can be walked through or cannot be reached. It draws the map once more on the side to know which piece is which, and changes nothing.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Check
    {
        class P { public string name, anchor = ""; public Vector3[] v; public int[] tri; public Bounds box; public bool shell, prop, moving, outside; public MeshCollider col; public List<Vector3> dots = new List<Vector3>(); public int up; public Vector3 front; }
        static List<P> all; static Dictionary<Collider, P> of; static StringBuilder log; static int bad; static List<string> kinds;
        const int Ours = 1 << 5;
        static string N(Vector3 p) => p.ToString("0.00");

        /// <summary>Found, looked at, and meant to be like that. The reason is part of the entry.</summary>
        static readonly (string what, string why)[] fine =
        {
            ("^CUT .*Works/Doors/.*iron 1 in beam girder", "hinges sit in the frame"), ("^WALL .*Works/Stage lift/", "the lift goes through the stage floor"), ("^HIDDEN .*industrial_wall_lamp at .-11.78, 6.20", "on the balcony, seen from up there"), ("^FLOAT .*Stage lift/Deck", "the deck has a hand of air around it"), ("^CUT .*SuitGoat_Hung in beam board at \\(-38", "Gerald hangs on his cross"), ("^SIZE Sheet_1 .*47.40", "a large cloth over a parade float"), ("^(CUT|WALL) .*Gate place/Gate/", "the shutter runs in its rails"), ("^CUT .*(Dye pipes|Valve wheel).*(Dye pipes|Valve wheel)", "the valves sit on their pipes"), ("^CUT .*Fuse/.*Power panel|^CUT .*Power panel.*Fuse/", "the fuses sit in their clips"), ("^CUT .*Order safe.*Safe plate", "the plate is part of the safe"),
            ("^CUT .*Order face/.*(cloth red|merry|Tongue|Tooth)", "teeth, tongue and gums of one face"), ("^CUT .*Audience/Guest", "they sit in their seats"), ("^(CUT|REST|FLOAT) .*(Gerald's arm)", "his arm comes out of his sleeve"), ("^CUT .*(Order spin/Drum inside|Order float/Cake panel)", "built into it"), ("^FLOAT .*Works/Coat 0/", "coats hang on hooks when the night begins"), ("^(CUT|SOLID|FLOAT|REST|HIDDEN|WALL) .*(On the belt|/Loose |Side seat|Lost crew|Passenger|Birthday hat|Parade|Head of a friend|Toy |Wear )", "moves or is only there sometimes"), ("^(CUT|FLOAT) .*Barrels .*Barrel|^(CUT|FLOAT) .*Boxes .*Box", "a pile"),
            ("^WALL .*Time clock body", "let into the wall"), ("^REST gap .*_Hung", "hangs from its hook"), ("^REST .*Sheet_", "cloth over something tall"), ("^REST .*bench_vice", "bolted to the bench"), ("^REST .*drawer_cabinet", "stands in an iron frame"), ("^REST .*cardboard_box_01", "an open box stands on the rim of the box below"), ("^REST .*plastic_broom", "leans against the wall"), ("^SOLID (plastic_broom|desk_lamp)", "too light to stop anybody"),
        };

        static void Head(string s) => log.AppendLine("\n== " + s);
        static void Found(string kind, string s)
        {
            string line = kind + " " + s; foreach (var (what, why) in fine) if (System.Text.RegularExpressions.Regex.IsMatch(line, what)) { log.AppendLine("ok   " + line + "   (" + why + ")"); return; }
            bad++; kinds.Add(kind); log.AppendLine(line);
        }

        [MenuItem("Monster Suit/Check the Costume Works")]
        public static void Run()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string before = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path; var args = System.Environment.GetCommandLineArgs().ToList(); int o = args.IndexOf("-out"); string file = o >= 0 ? args[o + 1] : "Library/Check of the Costume Works.txt";
            all = new List<P>(); of = new Dictionary<Collider, P>(); log = new StringBuilder(); kinds = new List<string>(); bad = 0; var watch = System.Diagnostics.Stopwatch.StartNew(); bool back = Physics.queriesHitBackfaces;
            try
            {
                EditorSceneManager.OpenScene(Factory.ScenePath); var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene(); foreach (var r in scene.GetRootGameObjects()) if (r.GetComponent<OpenAir>() != null) r.SetActive(true); Physics.SyncTransforms(); var roots = scene.GetRootGameObjects();
                Reach(); Collect(roots); Solids();
                foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include)) c.enabled = false;
                var holder = new GameObject("Check").transform; foreach (var p in all) { var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(p.v); m.SetTriangles(p.tri, 0); p.col = new GameObject(p.name).AddComponent<MeshCollider>(); p.col.transform.SetParent(holder); p.col.gameObject.layer = 5; p.col.sharedMesh = m; of[p.col] = p; if (!p.shell) Dots(p); }
                Physics.SyncTransforms(); Physics.queriesHitBackfaces = true;
                Floating(); Resting(); Cutting(); Walls(); Hanging(); Hidden(); Sizes();
            }
            finally { Physics.queriesHitBackfaces = back; Art.pieces = null; Art.Fresh(); if (before.Length > 0) EditorSceneManager.OpenScene(before); }
            string sum = all.Count + " pieces, " + all.Count(p => p.prop) + " props, " + all.Count(p => p.moving) + " moving. " + (bad == 0 ? "Nothing wrong." : bad + " to look at: " + string.Join(", ", kinds.GroupBy(k => k).Select(k => k.Key + " " + k.Count()))); File.WriteAllText(file, sum + "\n" + log);
            sum = "[MonsterSuit] check of the Costume Works, " + (watch.ElapsedMilliseconds / 1000) + " s: " + sum + " The list is in " + file; if (bad == 0) Debug.Log(sum); else Debug.LogWarning(sum); all = null; of = null;
        }

        static void Collect(GameObject[] roots)
        {
            var side = new GameObject("Drawn for the check").transform; var level = Art.level; Art.Fresh(); Art.pieces = new List<Art.Piece>(); Art.level = side; Shell.lamps = Art.Body("Lamps", side);
            Art.shellNow = true; Shell.Build(); Art.shellNow = false; Furnish.Build(); int inside = Art.pieces.Count; Outside.Draw(side); var rec = Art.pieces; Art.pieces = null; Art.level = level; Object.DestroyImmediate(side.gameObject);
            for (int i = 0; i < rec.Count; i++) { var q = rec[i]; var cut = q.name.Split('|'); bool wall = q.name.StartsWith("house") || q.name.StartsWith("backdrop"); all.Add(new P { name = cut[0], anchor = cut.Length > 1 ? cut[1] : "", prop = cut.Length > 1, v = q.v.ToArray(), tri = q.tri.ToArray(), box = q.box, outside = i >= inside, shell = q.shell && q.box.size.magnitude > 1.6f || wall }); }
            foreach (var r in roots) { if (r.name == "Level") continue; if (r.GetComponent<OpenAir>() != null) { var g = r.transform.Find("Ground"); if (g != null) foreach (var f in g.GetComponentsInChildren<MeshFilter>()) Add("ground", f.sharedMesh, f.transform.localToWorldMatrix, false).shell = true; continue; } Moving(r.transform); }
        }
        /// <summary>The road and what lies beside it, which is checked by other means.</summary>
        static bool Outer(Vector3 p) => p.z < -38;
        static P Add(string name, Mesh m, Matrix4x4 w, bool moving) { var v = m.vertices.Select(x => w.MultiplyPoint3x4(x)).ToArray(); var b = new Bounds(v[0], Vector3.zero); foreach (var x in v) b.Encapsulate(x); var p = new P { name = name, v = v, tri = Enumerable.Range(0, m.subMeshCount).SelectMany(i => m.GetTriangles(i)).ToArray(), box = b, moving = moving }; all.Add(p); return p; }

        static void Moving(Transform t)
        {
            foreach (var r in t.GetComponentsInChildren<Renderer>(false))
            {
                Mesh m = null; if (r is SkinnedMeshRenderer s) { m = new Mesh(); s.BakeMesh(m, true); } else if (r.TryGetComponent<MeshFilter>(out var f)) m = f.sharedMesh; if (m == null || m.vertexCount == 0 || Outer(r.bounds.center) || r.bounds.center.magnitude < 0.7f) continue;
                string path = r.name; var q = r.transform; for (int i = 0; i < 5 && q.parent != null; i++) { q = q.parent; path = q.name + "/" + path; }
                if (path.Contains("/Rail suits/")) continue; var p = Add(path, m, r.transform.localToWorldMatrix, true);
                // Things somebody has to look at from the front.
                foreach (var name in new[] { "Time clock body", "Power panel", "Safe plate", "Main line box" }) if (path.Contains(name)) { var h = r.transform; while (h != null && h.name != name) h = h.parent; if (h != null) p.front = h.forward; }
            }
        }

        /// <summary>Points all over the surface, about three centimetres apart, plus the corners.</summary>
        static void Dots(P p)
        {
            var rnd = new System.Random(5); var grid = new HashSet<Vector3Int>(); void Put(Vector3 x) { if (grid.Add(Vector3Int.RoundToInt(x / 0.028f))) p.dots.Add(x); }
            foreach (var x in p.v) Put(x);
            for (int i = 0; i < p.tri.Length; i += 3) { Vector3 a = p.v[p.tri[i]], b = p.v[p.tri[i + 1]], c = p.v[p.tri[i + 2]]; int n = Mathf.Min(400, Mathf.CeilToInt(Vector3.Cross(b - a, c - a).magnitude / 2 / 0.0008f)); for (int k = 0; k < n; k++) { float u = (float)rnd.NextDouble(), w = (float)rnd.NextDouble(); if (u + w > 1) { u = 1 - u; w = 1 - w; } Put(a + (b - a) * u + (c - a) * w); } }
            if (p.dots.Count > 5000) p.dots = p.dots.OrderBy(_ => rnd.Next()).Take(5000).ToList();
        }

        static int Top(int i) { while (all[i].up != i) i = all[i].up = all[all[i].up].up; return i; }

        /// <summary>Everything has to hang together, down to a floor, a wall or a ceiling.</summary>
        static void Floating()
        {
            Head("touches nothing that stands or hangs"); var id = new Dictionary<P, int>(); for (int i = 0; i < all.Count; i++) { all[i].up = i; id[all[i]] = i; } int ground = -1; for (int i = 0; i < all.Count; i++) if (all[i].shell) { if (ground < 0) ground = i; all[i].up = ground; } var hit = new Collider[64];
            for (int i = 0; i < all.Count; i++) { if (all[i].shell) continue; foreach (var d in all[i].dots) { int n = Physics.OverlapSphereNonAlloc(d, 0.012f, hit, Ours); for (int k = 0; k < n; k++) { var o = of[hit[k]]; if (o == all[i]) continue; int a = Top(i), b = Top(id[o]); if (a == b) continue; if (b == Top(ground)) all[a].up = b; else all[b].up = a; } } }
            int g = Top(ground);
            foreach (var grp in Enumerable.Range(0, all.Count).Where(i => Top(i) != g).GroupBy(Top)) { var list = grp.Select(i => all[i]).ToList(); var b = list[0].box; foreach (var p in list) b.Encapsulate(p.box); float gap = 99; foreach (var p in list) foreach (var d in p.dots) foreach (var way in new[] { Vector3.down, Vector3.up, Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) foreach (var h in Physics.RaycastAll(d, way, 1.5f, Ours)) if (!list.Contains(of[h.collider])) gap = Mathf.Min(gap, h.distance); Found("FLOAT", "gap " + gap.ToString("0.000") + " at " + N(b.center) + " size " + N(b.size) + " : " + string.Join(", ", list.Take(4).Select(p => p.name)) + (list.Count > 4 ? " +" + (list.Count - 4) : "")); }
        }

        /// <summary>Props that stand need something under their lowest points, and their middle must not hang in the air.</summary>
        static void Resting()
        {
            Head("does not rest properly");
            foreach (var p in all.Where(p => p.prop && p.anchor == "Floor" && !p.name.Contains("tree_")))
            {
                float low = p.box.min.y; var feet = p.dots.Where(d => d.y < low + 0.025f).ToList(); if (feet.Count == 0) continue; float best = 99; var held = new List<Vector3>();
                foreach (var f in feet) { float gap = 99; foreach (var h in Physics.RaycastAll(f + Vector3.up * 0.15f, Vector3.down, 1.6f, Ours)) { if (h.collider == p.col) continue; float g = h.distance - 0.15f + (low - f.y); if (Mathf.Abs(g) < Mathf.Abs(gap)) gap = g; } if (Mathf.Abs(gap) < Mathf.Abs(best)) best = gap; if (Mathf.Abs(gap) < 0.02f) held.Add(f); }
                string s = ""; if (best > 0.012f) s += " gap " + best.ToString("0.000"); if (best < -0.012f) s += " sunk " + best.ToString("0.000");
                if (held.Count > 0) { var c = p.box.center; float x0 = held.Min(h => h.x), x1 = held.Max(h => h.x), z0 = held.Min(h => h.z), z1 = held.Max(h => h.z); if (c.x < x0 - 0.02f || c.x > x1 + 0.02f || c.z < z0 - 0.02f || c.z > z1 + 0.02f) s += " falls over"; float share = held.Count / (float)feet.Count; if (share < 0.5f) s += " carried " + share.ToString("0%"); }
                if (s.Length > 0) Found("REST", s.Trim() + " : " + p.name + " at " + N(p.box.center) + " size " + N(p.box.size));
            }
        }

        static bool Inside(P b, Vector3 d, out float depth)
        {
            depth = 99; int back = 0; foreach (var way in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) { if (!b.col.Raycast(new Ray(d, way), out var h, 6f)) return false; if (Vector3.Dot(h.normal, way) > 0) back++; depth = Mathf.Min(depth, h.distance); } return back >= 5;
        }

        static void Cutting()
        {
            Head("cuts into something"); var list = new List<(float, string)>();
            foreach (var a in all.Where(p => !p.shell && (p.prop || p.moving))) foreach (var b in all)
            {
                if (a == b || b.name == "ground" || !a.box.Intersects(b.box)) continue; if (a.moving && b.moving && a.name.Split('/')[0] == b.name.Split('/')[0] && a.name.Split('/').Take(3).SequenceEqual(b.name.Split('/').Take(3))) continue;
                float max = 0; int n = 0; var at = Vector3.zero; foreach (var d in a.dots) { if (!b.box.Contains(d)) continue; if (Inside(b, d, out float q)) { n++; if (q > max) { max = q; at = d; } } }
                // A thing and an open one, such as a shelf, have no inside. Then their edges tell: a line of one passes through a face of the other.
                int cross = 0; var both = a.box; both.SetMinMax(Vector3.Max(a.box.min, b.box.min), Vector3.Min(a.box.max, b.box.max)); if (max <= 0.015f && (b.prop || b.moving) && both.size.x > 0.02f && both.size.y > 0.02f && both.size.z > 0.02f) for (int i = 0; i < a.tri.Length; i += 3) for (int k = 0; k < 3; k++) { Vector3 u = a.v[a.tri[i + k]], w = a.v[a.tri[i + (k + 1) % 3]]; float len = (w - u).magnitude; if (len < 0.03f || !both.Intersects(new Bounds((u + w) / 2, new Vector3(Mathf.Abs(u.x - w.x), Mathf.Abs(u.y - w.y), Mathf.Abs(u.z - w.z))))) continue; if (b.col.Raycast(new Ray(u, (w - u) / len), out var h, len) && h.distance > 0.012f && h.distance < len - 0.012f) { cross++; at = h.point; } }
                if (max > 0.015f) list.Add((max, max.ToString("0.000") + " (" + n + ") " + a.name + " in " + b.name + " at " + N(at) + " | " + N(a.box.center) + " / " + N(b.box.center))); else if (cross > 3) list.Add((0.01f, "edges " + cross + " " + a.name + " through " + b.name + " at " + N(at) + " | " + N(a.box.center) + " / " + N(b.box.center)));
            }
            foreach (var l in list.OrderByDescending(l => l.Item1)) Found("CUT", l.Item2);
        }

        /// <summary>Nothing may stick out of its room.</summary>
        static void Walls()
        {
            Head("goes through a wall or a floor"); foreach (var p in all.Where(p => !p.shell && !p.outside && (p.prop || p.moving))) { if (p.name.Contains("Door") || p.name.Contains("Rail") || p.name.Contains("Van/")) continue; var r = Map.At(p.box.center); if (r == null) { Found("WALL", "no room: " + p.name + " at " + N(p.box.center)); continue; } if (r.name == "Yard") continue; float h = 0.15f; float o = Mathf.Max(r.x0 + h - p.box.min.x, p.box.max.x - r.x1 + h, r.z0 + h - p.box.min.z, p.box.max.z - r.z1 + h, r.y - p.box.min.y); if (o > 0.012f) Found("WALL", o.ToString("0.000") + " " + r.name + ": " + p.name + " at " + N(p.box.center) + " size " + N(p.box.size)); }
        }

        /// <summary>A sign, a poster or anything else that hangs flat on a wall, and the way it looks.</summary>
        static bool Flat(P p, out Vector3 front)
        {
            front = p.front; if (front != Vector3.zero) return true; bool sign = p.name.StartsWith("face ") && File.Exists(Art.ArtRoot + "Signs/" + p.name.Substring(5) + "_color.jpg") || p.name.StartsWith("face ") && File.Exists(Art.ArtRoot + "Signs/" + p.name.Substring(5) + "_color.png");
            if (sign) { front = Vector3.Cross(p.v[p.tri[1]] - p.v[p.tri[0]], p.v[p.tri[2]] - p.v[p.tri[0]]).normalized; return Mathf.Abs(front.y) < 0.5f; }
            if (p.anchor != "Back") return false; float best = 9; foreach (var w in new[] { Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) foreach (var h in Physics.RaycastAll(p.box.center, w, 1.5f, Ours)) if (of[h.collider].shell && h.distance < best) { best = h.distance; front = -w; } return front != Vector3.zero;
        }

        static void Hanging()
        {
            Head("has no wall behind it, or looks into the wall");
            foreach (var p in all.Where(p => !p.shell)) { if (!Flat(p, out var f)) continue; if (p.moving) continue; int held = 0, n = 0, turned = 0; var side = Vector3.Cross(Vector3.up, f); float w = Mathf.Abs(Vector3.Dot(p.box.size, side)) * 0.42f, hh = p.box.size.y * 0.42f, deep = Mathf.Abs(Vector3.Dot(p.box.size, f)) / 2; foreach (var x in new[] { -1, 0, 1 }) foreach (var y in new[] { -1, 0, 1 }) { n++; var at = p.box.center + side * w * x + Vector3.up * hh * y; if (Physics.RaycastAll(at + f * (deep + 0.01f), -f, deep * 2 + 0.1f, Ours).Any(h => h.collider != p.col)) held++; if (Physics.RaycastAll(at + f * (deep + 0.004f), f, 0.12f, Ours).Any(h => h.collider != p.col && of[h.collider].shell)) turned++; } if (held < n * 0.7f) Found("HANG", held + " of " + n + " points have a wall: " + p.name + " at " + N(p.box.center) + " looks " + N(f)); if (turned > 3) Found("HANG", "looks into the wall: " + p.name + " at " + N(p.box.center)); }
        }

        /// <summary>Whatever hangs on a wall to be seen must not be behind something for a person who stands in front of it.</summary>
        static void Hidden()
        {
            Head("is hidden behind something");
            foreach (var p in all.Where(p => !p.shell))
            {
                if (!Flat(p, out var f)) continue; var side = Vector3.Cross(Vector3.up, f); float w = Mathf.Abs(Vector3.Dot(p.box.size, side)) * 0.45f, hh = p.box.size.y * 0.45f, deep = Mathf.Abs(Vector3.Dot(p.box.size, f)) / 2; var face = p.box.center + f * (deep + 0.015f); float free = 2.2f; foreach (var h in Physics.RaycastAll(face, f, 2.4f, Ours)) if (of[h.collider].shell) free = Mathf.Min(free, h.distance - 0.3f); if (free < 0.4f) continue;
                var r = Map.At(p.box.center); float floor = p.box.center.z < -36 ? 0 : r != null ? r.y : 0; int n = 0, no = 999; var by = new Dictionary<string, int>(); foreach (var (away, aside) in new[] { (free, 0f), (free * 0.6f, 0f), (free, 0.7f), (free, -0.7f), (free * 2.5f, 0f) }) { var eye = face + f * away + side * aside; eye.y = Mathf.Max(floor + 1.62f, p.box.center.y - 2.6f); int here = 0; n = 0; var who = new Dictionary<string, int>();
                for (int x = -4; x <= 4; x++) for (int y = -4; y <= 4; y++) { var at = face + side * w * x / 4 + Vector3.up * hh * y / 4; n++; var d = eye + side * w * x / 8 - at; bool cut = false; foreach (var h in Physics.RaycastAll(at, d.normalized, d.magnitude, Ours)) { var o = of[h.collider]; if (o == p || h.distance < 0.03f || p.moving && o.moving && o.name.Split('/')[0] == p.name.Split('/')[0] && o.name.Split('/').Take(2).SequenceEqual(p.name.Split('/').Take(2))) continue; if (o.name.Contains("floor grid")) continue; cut = true; who[o.name] = who.TryGetValue(o.name, out int q) ? q + 1 : 1; } if (cut) here++; } if (here < no) { no = here; by = who; } }
                if (no > n * 0.12f) Found("HIDDEN", (no * 100 / n) + "% " + p.name + " at " + N(p.box.center) + " behind " + string.Join(", ", by.OrderByDescending(q => q.Value).Take(3).Select(q => q.Key)));
            }
        }

        /// <summary>How high the real things are, in meters.</summary>
        static readonly Dictionary<string, (float, float)> real = new Dictionary<string, (float, float)>
        {
            { "all_purpose_cleaner", (0.26f, 0.38f) }, { "Barrel_01", (0.72f, 1.04f) }, { "Barrel_02", (0.72f, 1.04f) }, { "barrel_03", (0.76f, 1.10f) }, { "bench_vice_01", (0.24f, 0.34f) },
            { "bleach_bottle", (0.24f, 0.34f) }, { "cardboard_box_01", (0.25f, 0.40f) }, { "CashRegister_01", (0.41f, 0.59f) }, { "cement_bag", (0.15f, 0.21f) }, { "clipboard", (0.02f, 0.05f) },
            { "CoffeeCart_01", (1.27f, 1.83f) }, { "concrete_road_barrier", (0.68f, 0.98f) }, { "concrete_road_barrier_02", (0.90f, 1.30f) }, { "desk_lamp_arm_01", (0.58f, 0.84f) }, { "drawer_cabinet", (1.54f, 2.22f) },
            { "dressform", (1.27f, 1.83f) }, { "drill_press_01", (0.74f, 1.06f) }, { "dustpan", (0.08f, 0.12f) }, { "electric_stove", (0.71f, 1.01f) }, { "filmstrip_projector_8mm", (0.29f, 0.41f) },
            { "fire_alarm", (0.16f, 0.24f) }, { "folding_wooden_stool", (0.36f, 0.52f) }, { "garden_hose_wall_mounted_01", (0.55f, 0.79f) }, { "hand_truck", (1.16f, 1.66f) }, { "hanging_industrial_lamp", (1.12f, 1.60f) },
            { "hanging_picture_frame_02", (0.53f, 0.77f) }, { "hanging_picture_frame_03", (0.54f, 0.78f) }, { "horse_head", (0.34f, 0.50f) }, { "industrial_pastic_container", (0.34f, 0.50f) }, { "industrial_storage_cart", (1.13f, 1.63f) },
            { "industrial_wall_lamp", (0.35f, 0.51f) }, { "korean_fire_extinguisher_01", (0.54f, 0.78f) }, { "ladder_sectioned_01", (2.10f, 3.27f) }, { "locker", (1.60f, 2.30f) }, { "measuring_tape_01", (0.06f, 0.08f) },
            { "medical_box", (0.08f, 0.12f) }, { "metal_jerrycan", (0.37f, 0.53f) }, { "metal_office_desk", (0.65f, 0.93f) }, { "metal_stool_01", (0.72f, 1.04f) }, { "metal_stool_02", (0.38f, 0.54f) },
            { "metal_tool_chest", (0.53f, 0.77f) }, { "modified_thermos", (0.25f, 0.37f) }, { "oil_tin", (0.17f, 0.25f) }, { "old_military_compressor", (0.97f, 1.39f) }, { "old_tyre", (0.49f, 0.78f) },
            { "pipe_wrench", (0.33f, 0.47f) }, { "plastic_broom", (0.98f, 1.42f) }, { "plastic_container", (0.36f, 0.52f) }, { "plastic_crate_01", (0.21f, 0.31f) }, { "plastic_crate_02", (0.20f, 0.29f) },
            { "plastic_jerrycan", (0.20f, 0.38f) }, { "plastic_monobloc_chair_01", (0.72f, 1.04f) }, { "pliers", (0.15f, 0.21f) }, { "portable_generator", (0.48f, 0.68f) }, { "projector_screen", (1.48f, 2.12f) },
            { "propane_tank", (0.45f, 0.65f) }, { "rubber_boots", (0.30f, 0.44f) }, { "russian_food_cans_01", (0.07f, 0.13f) }, { "sewing", (0.94f, 1.36f) }, { "Sheet_0", (1.33f, 1.91f) },
            { "Sheet_1", (1.51f, 2.17f) }, { "Sheet_2", (1.22f, 1.76f) }, { "Shelf_01", (1.71f, 2.45f) }, { "small_lpg_tank", (0.52f, 0.76f) }, { "small_oil_can_01", (0.20f, 0.28f) },
            { "standing_chalkboard_01", (1.24f, 1.78f) }, { "stationery_supplies", (0.13f, 0.19f) }, { "steel_frame_shelves_02", (1.75f, 2.53f) }, { "steel_frame_shelves_03", (1.89f, 2.73f) }, { "SuitGoat_Head", (0.42f, 0.77f) },
            { "SuitGoat_Hung", (1.95f, 2.81f) }, { "SuitGrin_Head", (0.39f, 0.72f) }, { "SuitGrin_Hung", (1.84f, 2.64f) }, { "SuitRabbit_Head", (0.82f, 1.18f) }, { "SuitRabbit_Hung", (2.10f, 3.02f) },
            { "Television_01", (0.38f, 0.54f) }, { "throw_pillows_01", (0.44f, 0.64f) }, { "tool_cart", (0.79f, 1.13f) }, { "trashbag", (0.48f, 0.68f) }, { "utility_box_01", (0.92f, 1.32f) },
            { "utility_box_02", (0.92f, 1.32f) }, { "vintage_electric_kettle", (0.25f, 0.37f) }, { "vintage_flashlight", (0.11f, 0.17f) }, { "vintage_microscope", (0.33f, 0.47f) }, { "vintage_microwave", (0.27f, 0.39f) },
            { "vintage_radio_transceiver", (0.29f, 0.41f) }, { "vintage_stapler", (0.07f, 0.11f) }, { "vintage_telephone_wall_clock", (0.45f, 0.65f) }, { "wall_clock", (0.32f, 0.99f) }, { "Wet_0", (1.40f, 2.02f) },
            { "Wet_1", (1.09f, 1.57f) }, { "Wet_2", (1.64f, 2.36f) }, { "WetFloorSign_01", (0.52f, 0.74f) }, { "wheelchair_01", (0.90f, 1.30f) }, { "wooden_crate_01", (0.29f, 0.41f) },
            { "wooden_crate_02", (0.38f, 0.54f) }, { "wooden_ladder", (1.09f, 1.57f) }, { "wooden_military_crate", (0.38f, 0.54f) }, { "wooden_table_02", (0.75f, 1.09f) }, { "worn_metal_rack", (1.56f, 2.58f) },
        };
        static void Sizes()
        {
            Head("has the wrong size"); var seen = new Dictionary<string, List<P>>(); foreach (var p in all.Where(p => p.prop)) { if (!seen.TryGetValue(p.name, out var l)) seen[p.name] = l = new List<P>(); l.Add(p); }
            foreach (var k in seen.OrderBy(k => k.Key)) { if (!real.TryGetValue(k.Key, out var r)) { log.AppendLine("size " + k.Key + " " + string.Join(" | ", k.Value.Select(p => N(p.box.size)).Distinct().Take(4))); continue; } foreach (var p in k.Value) if (p.box.size.y < r.Item1 || p.box.size.y > r.Item2) Found("SIZE", k.Key + " is " + p.box.size.y.ToString("0.00") + " m high, real ones are " + r.Item1 + " to " + r.Item2 + " at " + N(p.box.center)); }
        }

        /// <summary>Big things nobody may walk through.</summary>
        static void Solids()
        {
            Head("can be walked through"); foreach (var p in all.Where(p => p.prop && p.anchor == "Floor")) { if (Outer(p.box.center) && p.box.center.z < -52) continue; var r = Map.At(p.box.center); float floor = r != null ? r.y : 0; if (p.box.size.y < 0.4f || p.box.min.y > floor + 0.9f || Mathf.Min(p.box.size.x, p.box.size.z) < 0.16f || p.box.size.x * p.box.size.z < 0.05f) continue; var c = p.box.center; if (!Physics.OverlapBox(c, Vector3.Scale(p.box.extents, new Vector3(0.5f, 0.6f, 0.5f)), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore).Any(h => !h.name.StartsWith("Floor") && h.name != "Wall" && h.name != "Walk")) Found("SOLID", p.name + " at " + N(c) + " size " + N(p.box.size)); }
        }

        /// <summary>Everything somebody can use has a place to stand from where it is close enough and in plain sight.</summary>
        static void Reach()
        {
            Head("cannot be reached"); var f = Object.FindAnyObjectByType<WalkFloor>(); UnityEngine.AI.NavMesh.RemoveAllNavMeshData(); if (f != null) UnityEngine.AI.NavMesh.AddNavMeshData(f.data); var home = Map.Ground(new Vector3(-8.6f, 0, 0.2f)); int n = 0; var path = new UnityEngine.AI.NavMeshPath();
            foreach (var i in Object.FindObjectsByType<Interactable>(FindObjectsInactive.Include)) { if (i is Item || i is PlayerAvatar || i.transform.root.GetComponentInChildren<Van>() != null && i.GetComponentInParent<Van>() != null) continue; Vector3 at; try { at = i.Point; } catch { continue; } if (at.z < -36.5f || at.magnitude < 0.5f) continue; n++; Try(i.transform.parent != null ? i.transform.parent.name + "/" + i.name : i.name, at, i.Reach, i.transform); }
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include)) if (t.parent != null && t.name.StartsWith(t.parent.name + " ") && t.parent.name.EndsWith("places")) {
                n++; var at = t.position + Vector3.up * 0.06f; int was = bad; Try(t.name, at, Interactable.Range, null); if (bad != was) continue;
                // An item needs room to lie there, and has to be seen from the nearest place to stand.
                foreach (var h in Physics.OverlapSphere(t.position + Vector3.up * 0.17f, 0.11f, 1, QueryTriggerInteraction.Ignore)) { Found("REACH", "no room for an item: " + t.name + " at " + N(at) + ", in " + h.name); break; }
                if (UnityEngine.AI.NavMesh.SamplePosition(Map.Ground(at), out var near, 2f, -1)) { var eye = near.position + Vector3.up * 1.6f; foreach (var h in Physics.RaycastAll(eye, (at - eye).normalized, Vector3.Distance(eye, at) - 0.12f, 1, QueryTriggerInteraction.Ignore)) if (Vector3.Distance(h.point, at) > 0.3f) { Found("REACH", "hidden from the nearest place to stand: " + t.name + " at " + N(at) + ", behind " + h.collider.name); break; } }
            }
            // The whole way a night takes: from the gate and the staff corridor into every room.
            foreach (var (name, at) in Map.rooms.Select(r => (r.name, r.Center)).Concat(new[] { ("the gate", new Vector3(-9, 0, -33)), ("the yard", new Vector3(-14, 0, -26)), ("the staff corridor, south end", new Vector3(-21, 0, -20)), ("the staff corridor, north end", new Vector3(-21, 0, -10)) }))
            {
                n++; if (name == "Throat") continue; bool way = false; foreach (var (x, z) in new[] { (0f, 0f), (1.8f, 0f), (-1.8f, 0f), (0f, 1.8f), (0f, -1.8f) }) { if (way) break; if (UnityEngine.AI.NavMesh.SamplePosition(Map.Ground(at + new Vector3(x, 0, z)), out var g, 2.5f, -1)) { UnityEngine.AI.NavMesh.CalculatePath(g.position, home, -1, path); way = path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete; } } if (way) continue; Found("REACH", "no way from " + name + " to the hall");
            }
            log.AppendLine(n + " things to use");
            void Try(string name, Vector3 at, float reach, Transform own)
            {
                bool near = false, walk = false; for (float r = 0.35f; r < reach; r += 0.25f) for (int a = 0; a < 24; a++)
                {
                    var p = at + Quaternion.Euler(0, a * 15, 0) * Vector3.forward * r; if (!UnityEngine.AI.NavMesh.SamplePosition(new Vector3(p.x, at.y - 0.9f, p.z), out var g, 1.5f, -1)) continue; if (new Vector2(g.position.x - p.x, g.position.z - p.z).magnitude > 0.15f) continue; var eye = g.position + Vector3.up * 1.6f; if (Vector3.Distance(g.position + Vector3.up * 1.2f, at) > reach) continue; near = true;
                    UnityEngine.AI.NavMesh.CalculatePath(g.position, home, -1, path); if (path.status != UnityEngine.AI.NavMeshPathStatus.PathComplete) continue; walk = true;
                    if (Physics.RaycastAll(eye, (at - eye).normalized, Vector3.Distance(eye, at) - 0.12f, 1, QueryTriggerInteraction.Ignore).All(h => own != null && (h.transform.IsChildOf(own) || own.IsChildOf(h.transform)) || Vector3.Distance(h.point, at) < 0.36f)) return;
                }
                Found("REACH", (walk ? "something is in front of it: " : near ? "no way there: " : "no place to stand near: ") + name + " at " + N(at));
            }
        }
    }
}
