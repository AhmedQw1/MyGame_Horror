using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>Small helpers to put screens together, and the two things we draw ourselves: the red thread and the ring that fills while you hold a key.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Ui
    {
        public static readonly Color Thread = new Color(0.82f, 0.25f, 0.18f), Bone = new Color(0.91f, 0.89f, 0.82f);
        public static VisualElement Box(VisualElement parent, string classes = "", PickingMode pick = PickingMode.Ignore) { var e = new VisualElement { pickingMode = pick }; Classes(e, classes); parent?.Add(e); return e; }
        public static Label Text(VisualElement parent, string text, string classes = "") { var l = new Label(text) { pickingMode = PickingMode.Ignore }; Classes(l, classes); parent?.Add(l); return l; }
        public static T Classes<T>(T e, string classes) where T : VisualElement { foreach (var c in classes.Split(' ', StringSplitOptions.RemoveEmptyEntries)) e.AddToClassList(c); return e; }
        public static void Show(this VisualElement e, bool on) { var d = on ? DisplayStyle.Flex : DisplayStyle.None; if (e.style.display != d) e.style.display = d; }
        public static void Put(this Label l, string s) { if (l.text != s) l.text = s; }

        /// <summary>A menu entry. A red thread is sewn under the one you are on.</summary>
        public static Button Item(VisualElement parent, string text, Action click)
        {
            var b = new Button(() => { Sfx.Here("ui_press", 0.7f); click(); }) { text = text }; Classes(b, "item"); b.RemoveFromClassList("unity-button"); var t = new Stitch { pickingMode = PickingMode.Ignore }; t.style.position = Position.Absolute; t.style.left = 4; t.style.bottom = 4; t.style.height = 6; t.style.width = 0; b.Add(t); parent.Add(b);
            void On(bool on) { t.Sew(on ? Mathf.Max(60, b.MeasureTextSize(b.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x) : 0); if (on) Sfx.Here("ui_move", 0.35f); }
            b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledInHierarchy) b.Focus(); }); b.RegisterCallback<FocusEvent>(_ => On(true)); b.RegisterCallback<BlurEvent>(_ => On(false)); return b;
        }
        public static Button Small(VisualElement parent, string text, Action click, bool main = false) { var b = new Button(() => { Sfx.Here("ui_press", 0.7f); click(); }) { text = text }; b.RemoveFromClassList("unity-button"); Classes(b, main ? "small main" : "small"); parent.Add(b); return b; }

        /// <summary>A key as it looks on the keyboard, followed by what it does.</summary>
        public static (Label cap, Label text) Key(VisualElement parent, string key, string text, string textClass = "prtext") { var r = Box(parent, "prline"); return (Text(r, key, "cap"), Text(r, text, textClass)); }
    }

    /// <summary>A row of red stitches that sews itself across.</summary>
    public class Stitch : VisualElement
    {
        float want, now; IVisualElementScheduledItem tick;
        public Stitch() { generateVisualContent += Draw; }
        public void Sew(float width) { want = width; style.width = Mathf.Max(width, now); tick ??= schedule.Execute(Step).Every(16); tick.Resume(); }
        void Step() { now = Mathf.MoveTowards(now, want, 34f + Mathf.Abs(want - now) * 0.12f); MarkDirtyRepaint(); if (Mathf.Approximately(now, want)) { style.width = want; tick.Pause(); } }
        void Draw(MeshGenerationContext c) { var p = c.painter2D; p.strokeColor = Ui.Thread; p.lineWidth = 3f; p.lineCap = LineCap.Round; for (float x = 2; x < now - 6; x += 17f) { p.BeginPath(); p.MoveTo(new Vector2(x, 3.4f)); p.LineTo(new Vector2(Mathf.Min(x + 9f, now), 2.4f)); p.Stroke(); } }
    }

    /// <summary>How good a line is, as three bars.</summary>
    public class Signal : VisualElement
    {
        int bars = -1; public Signal() { pickingMode = PickingMode.Ignore; generateVisualContent += Draw; style.width = 30; style.height = 24; style.marginLeft = 12; style.flexShrink = 0; }
        public void Set(int n, bool show = true) { this.Show(show); if (n == bars) return; bars = n; MarkDirtyRepaint(); }
        void Draw(MeshGenerationContext c) { var p = c.painter2D; for (int i = 0; i < 3; i++) { float h = 8 + i * 7, x = 2 + i * 9; p.fillColor = i < bars ? bars == 1 ? Ui.Thread : bars == 2 ? new Color(0.9f, 0.7f, 0.3f) : new Color(0.62f, 0.8f, 0.5f) : new Color(0.91f, 0.89f, 0.82f, 0.22f); p.BeginPath(); p.MoveTo(new Vector2(x, 23 - h)); p.LineTo(new Vector2(x + 6, 23 - h)); p.LineTo(new Vector2(x + 6, 23)); p.LineTo(new Vector2(x, 23)); p.ClosePath(); p.Fill(); } if (bars > 0) return; p.strokeColor = Ui.Thread; p.lineWidth = 3; p.BeginPath(); p.MoveTo(new Vector2(3, 4)); p.LineTo(new Vector2(25, 22)); p.Stroke(); }
    }

    /// <summary>The ring in the middle of the screen while a job runs.</summary>
    public class Ring : VisualElement
    {
        float part = -1; public Ring() { pickingMode = PickingMode.Ignore; generateVisualContent += Draw; style.position = Position.Absolute; style.width = 76; style.height = 76; style.left = Length.Percent(50); style.top = Length.Percent(50); style.marginLeft = -38; style.marginTop = -38; }
        public void Set(float p) { if (Mathf.Abs(p - part) < 0.004f) return; part = p; this.Show(p > 0); MarkDirtyRepaint(); }
        void Draw(MeshGenerationContext c) { if (part <= 0) return; var p = c.painter2D; var m = new Vector2(38, 38); p.lineWidth = 6; p.strokeColor = new Color(0, 0, 0, 0.45f); p.BeginPath(); p.Arc(m, 31, 0, 360); p.Stroke(); p.strokeColor = Ui.Bone; p.lineCap = LineCap.Round; p.BeginPath(); p.Arc(m, 31, -90, -90 + 360 * Mathf.Min(part, 0.9999f)); p.Stroke(); }
    }
}
