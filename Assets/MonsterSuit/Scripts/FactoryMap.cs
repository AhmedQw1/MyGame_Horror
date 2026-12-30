using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>
    /// The plan of the building, drawn from the same numbers it was built with. It lies the way it hangs on the wall of the break room: the entrance on
    /// the left, the stage on the right. The numbers are the ones on the door signs. The room of the job is red, and it also has a frame, so nobody needs the color.
    /// </summary>
    public class FactoryMap : VisualElement
    {
        const float Left = -31.5f, Right = 50f, Low = -34.5f, High = 34.5f; readonly float k; readonly bool big; readonly Dictionary<string, Label> names = new Dictionary<string, Label>(); readonly Label here, floor; readonly List<string> goals = new List<string>(), friends = new List<string>(); Vector3? me; float yaw; string key = "";
        static readonly Color ink = new Color(0.11f, 0.09f, 0.07f), room = new Color(0.93f, 0.88f, 0.75f), other = new Color(0.72f, 0.66f, 0.53f), red = new Color(0.68f, 0.14f, 0.09f), open = new Color(0.62f, 0.62f, 0.5f);
        /// <summary>The ones that are drawn, with places under the sky cut to a strip next to the building.</summary>
        static bool Box(Map.Room r, out Rect b)
        {
            b = Rect.MinMaxRect(r.z0, r.x0, r.z1, r.x1); if (r.name == "Scrap") b = Rect.MinMaxRect(8, -33.5f, 34, -23.2f); else if (r.name == "Floats") b = Rect.MinMaxRect(8, 27.2f, 34, 33.5f); else if (r.name == "Yard") b = Rect.MinMaxRect(-30.5f, -24, -21.4f, 6); return !r.secret && r.name != "Machines" || r.name == "Machines";
        }
        static int Floor(string name) => name is "Office" or "Records" or "Film" or "Booth" ? 1 : name == "Machines" ? -1 : 0;

        public FactoryMap(float width, bool big)
        {
            k = width / (Right - Left); this.big = big; pickingMode = PickingMode.Ignore; style.width = width; style.height = (High - Low) * k; style.flexShrink = 0; generateVisualContent += Draw;
            foreach (var r in Map.rooms) { if (r.secret || !Box(r, out var b)) continue; int n = Map.No(r.name); string s = r.name == "Yard" ? "CAR" : n > 0 ? n.ToString() : ""; if (big && n > 0 && b.width * k > 90) s += "\n" + r.title.ToUpperInvariant(); if (s.Length == 0) continue; var l = Ui.Text(this, s, big ? "mapname big" : "mapname small"); var a = At(b.xMin, b.yMin); l.style.left = a.x; l.style.top = a.y; l.style.width = b.width * k; l.style.height = b.height * k; if (big && n > 0) l.style.fontSize = b.width * k > 130 ? 25 : 21; names[r.name] = l; }
            here = Ui.Text(this, big ? "YOU ARE HERE" : "", "maphere"); floor = Ui.Text(this, "", "mapfloor"); here.Show(false); Floors();
        }
        Vector2 At(float z, float x) => new Vector2((z - Left) * k, (x - Low) * k);
        int Level { get { foreach (var g in goals) return Floor(g); return 0; } }
        /// <summary>The floor of the job. Rooms of the other floors stay as thin lines, so you still know where you are.</summary>
        void Floors() { int f = Level; foreach (var (n, l) in names) { bool on = Floor(n) == f || f != 0 && Floor(n) == 0 && !Covered(n, f); l.Show(on); bool goal = goals.Contains(n); l.EnableInClassList("goal", goal); } floor.Put(f > 0 ? "UPSTAIRS IS SHOWN" : f < 0 ? "DOWNSTAIRS IS SHOWN" : big ? "" : "GROUND FLOOR"); }
        static bool Covered(string name, int f) => f > 0 ? name is "Break" or "Clock" or "Wash" or "Laundry" or "Foyer" : name is "Stage" or "Backstage" or "Theater";

        /// <summary>Where the job is, where friends hang, and where you stand and look. It is only drawn again when something has changed.</summary>
        public void Set(IEnumerable<string> rooms, IEnumerable<string> hooks, Vector3? at, float turn)
        {
            string now = string.Join(",", rooms) + "|" + string.Join(",", hooks) + (at.HasValue ? Mathf.RoundToInt(at.Value.x) + ":" + Mathf.RoundToInt(at.Value.z) + ":" + Mathf.RoundToInt(turn / 15f) : ""); if (now == key) return; key = now; goals.Clear(); goals.AddRange(rooms); friends.Clear(); friends.AddRange(hooks); me = at; yaw = turn; Floors(); MarkDirtyRepaint();
            here.Show(me.HasValue); if (me.HasValue) { var p = At(Mathf.Clamp(me.Value.z, Left + 1, Right - 1), Mathf.Clamp(me.Value.x, Low + 1, High - 1)); here.style.left = p.x - 80; here.style.top = p.y + (big ? 16 : 9); }
        }

        void Draw(MeshGenerationContext c)
        {
            var p = c.painter2D; int f = Level; void Frame(Rect b, Color fill, Color line, float width) { var a = At(b.xMin, b.yMin); var e = At(b.xMax, b.yMax); p.BeginPath(); p.MoveTo(a); p.LineTo(new Vector2(e.x, a.y)); p.LineTo(e); p.LineTo(new Vector2(a.x, e.y)); p.ClosePath(); if (fill.a > 0) { p.fillColor = fill; p.Fill(); } if (width <= 0) return; p.lineWidth = width; p.strokeColor = line; p.Stroke(); }
            foreach (int pass in new[] { 0, 1, 2 }) foreach (var r in Map.rooms)
                {
                    if (r.secret || !Box(r, out var b)) continue; int l = Floor(r.name); bool goal = goals.Contains(r.name); if (pass == 0 ? l != 0 || goal : pass == 1 ? l != f || l == 0 || goal : !goal) continue;
                    Frame(b, goal ? red : r.open ? open : f != 0 && l == 0 ? other : room, ink, big ? 4 : 2.4f); if (goal) { var i = b; float m = (big ? 7 : 4) / k; i.xMin += m; i.yMin += m; i.xMax -= m; i.yMax -= m; Frame(i, Color.clear, new Color(1, 0.94f, 0.8f), big ? 3 : 1.8f); }
                }
            foreach (var n in friends) if (Map.Get(n) is { } r && Box(r, out var b)) { var m = At(b.xMax - 2f, b.yMin + 2f); float s = big ? 11 : 7; p.strokeColor = red; p.lineWidth = big ? 6 : 4; p.lineCap = LineCap.Round; foreach (int d in new[] { -1, 1 }) { p.BeginPath(); p.MoveTo(m + new Vector2(-s * d, -s)); p.LineTo(m + new Vector2(s * d, s)); p.Stroke(); } }
            if (!me.HasValue) return; var at = At(Mathf.Clamp(me.Value.z, Left + 1, Right - 1), Mathf.Clamp(me.Value.x, Low + 1, High - 1)); float z = big ? 15 : 10; float rad = yaw * Mathf.Deg2Rad; var to = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)); var side = new Vector2(-to.y, to.x); p.BeginPath(); p.MoveTo(at + to * z * 1.25f); p.LineTo(at - to * z * 0.7f + side * z * 0.8f); p.LineTo(at - to * z * 0.3f); p.LineTo(at - to * z * 0.7f - side * z * 0.8f); p.ClosePath(); p.fillColor = new Color(0.07f, 0.2f, 0.45f); p.Fill(); p.lineWidth = 2; p.strokeColor = Color.white; p.Stroke();
        }
    }
}
