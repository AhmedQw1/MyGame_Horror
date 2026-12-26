using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Tells the game which pieces belong to which room and through which openings one room is seen from another.</summary>
    public static partial class Works
    {
        public static void Sights(List<(MeshRenderer draw, int room)> pieces)
        {
            var s = Art.level.gameObject.AddComponent<Sight>(); var there = pieces.Where(p => p.draw != null).ToList(); s.pieces = there.Select(p => (Renderer)p.draw).ToArray(); s.faces = there.Select(p => Faces(p.draw)).ToArray();
            var doors = Object.FindObjectsByType<Door>(FindObjectsInactive.Include); int Room(Vector3 p) { var r = Map.At(p); return r == null || r.open ? 0 : r.index; } var list = new List<Sight.Portal>();
            void Add(int a, int b, Vector3 at, Vector3 right, Vector3 up, int kind, Door d = null) { if (a == b) return; list.Add(new Sight.Portal { a = a, b = b, at = at, right = right, up = up, kind = kind, door = d }); }
            foreach (var g in Shell.gaps)
            {
                if (g.kind == "mouth") continue; var c = g.Center; var out_ = g.alongX ? Vector3.forward : Vector3.right; var right = g.alongX ? Vector3.right : Vector3.forward; var knee = c + Vector3.up * 0.3f; Door d = doors.Where(q => (q.transform.position - c).magnitude < 1.4f).OrderBy(q => (q.transform.position - c).magnitude).FirstOrDefault(); bool leaf = g.kind == "door" || g.kind == "staff"; if (leaf && d == null) Debug.LogWarning("[MonsterSuit] no door in the opening at " + c);
                Add(Room(knee - out_ * 0.5f), Room(knee + out_ * 0.5f), c + Vector3.up * g.h / 2, right * (g.w / 2 + 0.05f), Vector3.up * (g.h / 2 + 0.05f), leaf ? 1 : g.kind == "shutter" ? 2 : 0, d);
            }
            int I(string name) => Map.Get(name).index; Add(I("Hall"), I("Throat"), new Vector3(0, 0, 4.85f), Vector3.right * 1f, Vector3.forward * 1.35f, 0); Add(I("Machines"), I("Throat"), new Vector3(0, -2f, 38), Vector3.right * 0.95f, Vector3.up * 0.95f, 0);
            Add(I("Stage"), I("Machines"), new Vector3(0, 0.6f, 46), Vector3.right * 1.25f, Vector3.forward * 1.25f, 3); Add(I("Backstage"), I("Cellar"), new Vector3(13, 0, 35.2f), Vector3.right * 0.9f, Vector3.forward * 2.65f, 0);
            s.portals = list.ToArray(); s.shutter = Object.FindAnyObjectByType<ExitOrder>(FindObjectsInactive.Include); s.lift = Object.FindAnyObjectByType<Lift>(FindObjectsInactive.Include); Debug.Log("[MonsterSuit] sight: " + s.pieces.Length + " pieces, " + s.faces.Count(f => f == 0) + " always drawn, " + s.faces.Count(f => (f & (f - 1)) != 0) + " seen from several rooms, " + list.Count + " openings");
        }
        /// <summary>The rooms the front sides of a piece look into, one bit each. From anywhere else nobody can see it.</summary>
        static uint Faces(MeshRenderer draw)
        {
            var m = draw.GetComponent<MeshFilter>().sharedMesh; var v = m.vertices; var t = m.triangles; uint mask = 0; void At(Vector3 p) { var r = Map.At(p); if (r != null) mask |= r.open ? 1u : 1u << r.index; }
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]], n = Vector3.Cross(b - a, c - a), mid = (a + b + c) / 3; if (n.sqrMagnitude < 1e-14f) continue; n = n.normalized * 0.06f; At(mid + n); float L = Mathf.Max((b - a).sqrMagnitude, Mathf.Max((c - a).sqrMagnitude, (c - b).sqrMagnitude)); if (L < 0.04f) continue;
                foreach (var p in new[] { a, b, c, (a + b) / 2, (b + c) / 2, (a + c) / 2 }) At(Vector3.Lerp(p, mid, 0.06f) + n);
            }
            return mask;
        }
    }
}
