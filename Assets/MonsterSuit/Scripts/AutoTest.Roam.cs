using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// "-msscout folder -msmode roam": goes everywhere a player could ever get to, with every step, fall and jump, and with the size of a real player.
    /// It finds ways out of the map, places you fall out of the world, places you never get away from again, and high places nobody planned.
    /// </summary>
    public partial class AutoTest
    {
        const float RoamCell = 0.3f, RoamThick = 0.27f, RoamTall = 1.72f, RoamLow = 1f, RoamStep = 0.35f, RoamHop = 0.98f; // The height of a jump and a step together, a little more than a real player gets.
        static bool RoamSweep(Vector3 feet, float tall, Vector3 by, out RaycastHit hit) { float far = by.magnitude; return Physics.CapsuleCast(feet + Vector3.up * RoamThick, feet + Vector3.up * (tall - RoamThick), RoamThick - 0.02f, by / far, out hit, far, ~0, QueryTriggerInteraction.Ignore); }
        /// <summary>Whether something thin stands between where a jump ended and the place on the grid next to it. Without this the walk rounded itself through the shell of Merry's head.</summary>
        static bool RoamWall(Vector3 a, Vector3 b) { b.y = a.y; foreach (float up in new[] { 0.3f, 0.6f, 0.9f }) { var h = Vector3.up * up; if (Physics.Linecast(a + h, b + h, ~0, QueryTriggerInteraction.Ignore) || Physics.Linecast(b + h, a + h, ~0, QueryTriggerInteraction.Ignore)) return true; } return false; }
        static bool RoamFree(Vector3 feet, float tall) => !Physics.CheckCapsule(feet + Vector3.up * (RoamThick + 0.03f), feet + Vector3.up * (tall - RoamThick), RoamThick - 0.015f, ~0, QueryTriggerInteraction.Ignore); /* a little wider than the sweeps: a sweep that starts while it touches a wall does not see that wall at all */

        class Roamer
        {
            public readonly List<Vector3> at = new List<Vector3>(); public readonly List<int> from = new List<int>(); public readonly List<List<int>> to = new List<List<int>>(); public readonly List<bool> steep = new List<bool>(); readonly Dictionary<Vector3Int, int> known = new Dictionary<Vector3Int, int>();
            public readonly List<(Vector3 at, Vector3 way)> lost = new List<(Vector3, Vector3)>(), gone = new List<(Vector3, Vector3)>();
            public int Node(Vector3 p, int came, bool slope)
            {
                int x = Mathf.RoundToInt(p.x / RoamCell), z = Mathf.RoundToInt(p.z / RoamCell), y = Mathf.RoundToInt(p.y * 4); for (int d = -1; d <= 1; d++) if (known.TryGetValue(new Vector3Int(x, y + d, z), out int old) && Mathf.Abs(at[old].y - p.y) < 0.2f) return old;
                int i = at.Count; known[new Vector3Int(x, y, z)] = i; at.Add(p); from.Add(came); to.Add(new List<int>(8)); steep.Add(slope); return i;
            }
        }

        /// <summary>Lands somewhere below this point, or nowhere.</summary>
        static bool RoamLand(Vector3 p, float tall, out Vector3 feet, out bool steep)
        {
            feet = p; steep = false; if (!RoamSweep(p, tall, Vector3.down * 40f, out var hit)) return false; feet = p + Vector3.down * Mathf.Max(0, hit.distance - 0.02f); steep = hit.normal.y < 0.62f;
            // A round body on an edge touches it sideways. What counts is whether there is a flat place anywhere below the feet.
            if (steep) foreach (var o in new[] { Vector3.zero, new Vector3(0.16f, 0, 0), new Vector3(-0.16f, 0, 0), new Vector3(0, 0, 0.16f), new Vector3(0, 0, -0.16f) }) if (Physics.Raycast(feet + o + Vector3.up * 0.4f, Vector3.down, out var r, 0.72f, ~0, QueryTriggerInteraction.Ignore) && r.normal.y > 0.64f) { steep = false; break; }
            return true;
        }

        /// <summary>Runs a test so that a mistake in it ends the game at once instead of leaving it standing there for hours.</summary>
        IEnumerator Guard(IEnumerator body)
        {
            while (true)
            {
                object now; try { if (!body.MoveNext()) yield break; now = body.Current; } catch (System.Exception e) { Log("BROKEN " + e); Application.Quit(3); yield break; }
                if (now is IEnumerator inner) yield return StartCoroutine(Guard(inner)); else yield return now;
            }
        }

        /// <summary>Nobody on foot should ever get here. The walk does not go on from there, or it would walk back the whole road.</summary>
        static bool RoamOutside(Vector3 p) => p.x < -53.5f || p.x > 57.5f || p.z < -53f || p.z > 62.5f || p.y < -12;

        IEnumerator RoamAll(string state)
        {
            // The street has its floor and its borders only while the outside is switched on, which it always is for somebody standing there.
            if (Arrival.Instance != null) Arrival.Instance.enabled = false; OpenAir.Show(true); yield return null; yield return null;
            // Nobody and nothing that moves may stand in the way.
            foreach (var r in FindObjectsByType<Rigidbody>(FindObjectsInactive.Exclude)) r.detectCollisions = false; foreach (var i in Item.All.ToArray()) i.gameObject.SetActive(false); foreach (var c in FindObjectsByType<CharacterController>(FindObjectsInactive.Exclude)) c.enabled = false; if (Him != null) Him.gameObject.SetActive(false); yield return null; Physics.SyncTransforms();
            var doors = Door.All.ToArray(); foreach (bool open in new[] { false, true })
            {
                foreach (var d in doors) { d.enabled = false; d.panel.enabled = d.Locked.Value && !open || Arrival.Instance != null && d == Arrival.Instance.door && !open; } Physics.SyncTransforms(); yield return null; float began = Time.realtimeSinceStartup; var w = new Roamer(); var todo = new Queue<int>(); var starts = new List<int>();
                foreach (var s in open ? new[] { new Vector3(-16, 2, -30), new Vector3(-21f, 1f, -19f) } : new[] { new Vector3(-16, 2, -30) }) if (RoamLand(s, RoamTall, out var p, out _)) { int i = w.Node(new Vector3(Mathf.Round(p.x / RoamCell) * RoamCell, p.y, Mathf.Round(p.z / RoamCell) * RoamCell), -1, false); starts.Add(i); todo.Enqueue(i); }
                int casts = 0; float told = began; void Link(int a, Vector3 p, bool slope) { if (RoamOutside(p)) { w.gone.Add((w.at[a], p - w.at[a])); return; } int n = w.at.Count, b = w.Node(p, a, slope); if (b == a) return; if (!w.to[a].Contains(b)) w.to[a].Add(b); if (w.at.Count > n) todo.Enqueue(b); }
                while (todo.Count > 0 && w.at.Count < 900000 && Time.realtimeSinceStartup - began < 900)
                {
                    int a = todo.Dequeue(); var p = w.at[a]; bool slope = w.steep[a];
                    for (int k = 0; k < 8; k++)
                    {
                        var way = new Vector3(k % 4 == 0 ? 0 : k < 4 ? 1 : -1, 0, k == 2 || k == 6 ? 0 : k < 2 || k == 7 ? 1 : -1); var by = way * RoamCell; bool through = false; float drop = 0;
                        foreach (float climb in slope ? new[] { 0.03f } : new[] { RoamStep, RoamHop })
                        {
                            float up = climb; casts += 3; if (RoamSweep(p + Vector3.up * 0.03f, RoamLow, Vector3.up * climb, out var roof)) up = Mathf.Max(0, roof.distance - 0.03f); var high = p + Vector3.up * (0.03f + up); if (RoamSweep(high, RoamLow, by, out _)) continue; high += by; if (!RoamFree(high, RoamLow)) continue;
                            if (!RoamLand(high, RoamLow, out var feet, out bool s)) { w.lost.Add((p, way)); through = true; break; } if (feet.y - p.y > up + 0.02f || slope && feet.y > p.y - 0.01f || s && feet.y > p.y + 0.02f) continue; through = true; drop = p.y - feet.y; Link(a, feet, s); break;
                        }
                        // At an edge or in front of something a player can also jump, as far as a run carries.
                        if (slope || through && drop < 0.4f || !RoamFree(p, RoamTall)) continue; // nobody jumps while ducking under something
                        foreach (float pace in new[] { 5.3f, 3.1f })
                        {
                            var q = p + Vector3.up * 0.03f; float vy = 4.1f; var flat = way.normalized * pace; bool stopped = false;
                            for (int step = 0; step < 90; step++)
                            {
                                const float dt = 0.045f; casts += 2; var move = Vector3.up * (vy * dt - 6.5f * dt * dt); vy -= 13f * dt; if (!stopped) { if (RoamSweep(q, RoamTall, flat * dt, out var wall)) { q += flat.normalized * Mathf.Max(0, wall.distance - 0.03f); stopped = vy < 0; } else q += flat * dt; }
                                if (RoamSweep(q, RoamTall, move, out var stop)) { if (move.y > 0) { vy = 0; continue; } var g = q + move.normalized * Mathf.Max(0, stop.distance - 0.02f); var cell = new Vector3(Mathf.Round(g.x / RoamCell) * RoamCell, g.y + 0.3f, Mathf.Round(g.z / RoamCell) * RoamCell); if (!RoamWall(g, cell) && RoamFree(cell, RoamLow) && RoamLand(cell, RoamLow, out var feet, out bool s) && Mathf.Abs(feet.y - g.y) < 0.6f) Link(a, feet, s); break; }
                                q += move; if (q.y < -40f) { w.lost.Add((p, way)); break; }
                            }
                        }
                    }
                    if (casts > 90000) { casts = 0; if (Time.realtimeSinceStartup - told > 30) { told = Time.realtimeSinceStartup; Log("ROAM so far " + w.at.Count + " places, " + todo.Count + " to go, " + N1(told - began) + " s, last " + At(p)); } yield return null; }
                }
                // Who can get back?
                int N = w.at.Count; var back = new List<int>[N]; for (int i = 0; i < N; i++) back[i] = new List<int>(6); for (int i = 0; i < N; i++) foreach (int j in w.to[i]) back[j].Add(i); var home = new bool[N]; var q2 = new Queue<int>(starts.Take(1)); foreach (int i in q2) home[i] = true; while (q2.Count > 0) { int i = q2.Dequeue(); foreach (int j in back[i]) if (!home[j]) { home[j] = true; q2.Enqueue(j); } }
                string name = state + (open ? "_open" : "_shut"); var text = new List<string>(); void Say(string s) { text.Add(s); Log("ROAM " + name + " " + s); }
                Say(N + " places after " + (Time.realtimeSinceStartup - began).ToString("0") + " s" + (todo.Count > 0 ? ", NOT FINISHED" : "")); var rooms = w.at.GroupBy(p => Map.At(p + Vector3.up * 0.4f)?.name ?? "-").OrderByDescending(q => q.Count()); Say("rooms " + string.Join(", ", rooms.Select(q => q.Key + " " + q.Count())) + (open ? ", never " + string.Join(" ", Map.rooms.Where(r => rooms.All(q => q.Key != r.name)).Select(r => r.name)) : ""));
                var free = w.at.Where(p => Map.At(p + Vector3.up * 0.4f) == null).ToList(); if (free.Count > 0) Say("outside of every room x " + N1(free.Min(p => p.x)) + " to " + N1(free.Max(p => p.x)) + ", z " + N1(free.Min(p => p.z)) + " to " + N1(free.Max(p => p.z)) + ", y " + N1(free.Min(p => p.y)) + " to " + N1(free.Max(p => p.y)));
                void Groups(string kind, IEnumerable<int> which, float near, int most, System.Func<int, string> more)
                {
                    var left = new HashSet<int>(which); var grid = left.GroupBy(i => Vector3Int.FloorToInt(w.at[i] / near)).ToDictionary(q => q.Key, q => q.ToList()); var seen = new HashSet<Vector3Int>(); var groups = new List<List<int>>();
                    foreach (var c0 in grid.Keys) { if (!seen.Add(c0)) continue; var g = new List<int>(); var s = new Stack<Vector3Int>(); s.Push(c0); while (s.Count > 0) { var c = s.Pop(); g.AddRange(grid[c]); for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) for (int z = -1; z <= 1; z++) { var d = c + new Vector3Int(x, y, z); if (grid.ContainsKey(d) && seen.Add(d)) s.Push(d); } } groups.Add(g); }
                    Say(kind + " " + groups.Count + " groups, " + left.Count + " places"); foreach (var g in groups.OrderByDescending(q => q.Count).Take(most)) { var mid = g.Aggregate(Vector3.zero, (s, i) => s + w.at[i]) / g.Count; int one = g.OrderBy(i => (w.at[i] - mid).sqrMagnitude).First(); Say(kind + " " + g.Count + " around " + At(w.at[one]) + " x " + N1(g.Min(i => w.at[i].x)) + ".." + N1(g.Max(i => w.at[i].x)) + " z " + N1(g.Min(i => w.at[i].z)) + ".." + N1(g.Max(i => w.at[i].z)) + " in " + (Map.At(w.at[one] + Vector3.up * 0.4f)?.name ?? "-") + more(g.OrderBy(i => i).First())); }
                }
                string Came(int i) { int c = w.from[i]; return c < 0 ? "" : " from " + At(w.at[c]); }
                Groups("STUCK", Enumerable.Range(0, N).Where(i => !home[i] && !w.steep[i]), 0.9f, 60, Came);
                var fell = w.lost.GroupBy(q => Vector3Int.RoundToInt(q.at / 1.5f)).ToList(); Say("LOST " + fell.Count + " places where you fall out of the world"); foreach (var q in fell.OrderByDescending(q => q.Count()).Take(40)) Say("LOST " + q.Count() + " at " + At(q.First().at) + " going " + At(q.First().way));
                var exits = w.gone.GroupBy(q => Vector3Int.RoundToInt(q.at / 3f)).ToList(); Say("GONE " + exits.Count + " places where you leave the map"); foreach (var q in exits.OrderByDescending(q => q.Count()).Take(40)) Say("GONE " + q.Count() + " at " + At(q.First().at) + " going " + At(q.First().way));
                // Higher than the floor of the room or the ground by more than a table: is that wanted?
                float Floor(Vector3 p) { var r = Map.At(p + Vector3.up * 0.4f); return r != null ? r.y : 0; } Groups("HIGH", Enumerable.Range(0, N).Where(i => w.at[i].y - Floor(w.at[i]) > 1.25f && !w.steep[i]), 0.9f, 80, Came);
                File.WriteAllLines(Path.Combine(dir, "roam_" + name + ".txt"), text);
                // Every place as three numbers, for a map of it.
                using (var f = new BinaryWriter(File.Create(Path.Combine(dir, "roam_" + name + ".bin")))) for (int i = 0; i < N; i++) { f.Write(w.at[i].x); f.Write(w.at[i].y); f.Write(w.at[i].z); f.Write((float)((home[i] ? 1 : 0) + (w.steep[i] ? 2 : 0))); }
                yield return null;
            }
        }
        static string N1(float f) => f.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
    }
}
