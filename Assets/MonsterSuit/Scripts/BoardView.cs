using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>The paper on the clipboard in your hand. It is drawn into a picture that lies on the board, so it is a real thing in the world.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class BoardView : MonoBehaviour
    {
        public static RenderTexture Page { get; private set; }
        UIDocument doc; Label head, title, why, tip, foot; VisualElement list, swatch; string shown = ""; readonly List<Line> lines = new List<Line>(), side = new List<Line>(), show = new List<Line>();

        void Start()
        {
            if (Page == null) Page = new RenderTexture(740, 1024, 0, RenderTextureFormat.ARGB32) { name = "Work order", useMipMap = true, autoGenerateMips = true, anisoLevel = 8, filterMode = FilterMode.Trilinear };
            var p = ScriptableObject.CreateInstance<PanelSettings>(); p.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Theme"); p.targetTexture = Page; p.scaleMode = PanelScaleMode.ConstantPixelSize; p.scale = 1; p.clearColor = true; p.colorClearValue = new Color(0.81f, 0.76f, 0.65f); doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = p; var r = doc.rootVisualElement; if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) r.style.display = DisplayStyle.None; r.styleSheets.Add(Resources.Load<StyleSheet>("Style")); var b = Ui.Box(r, "all root board");
            head = Ui.Text(b, "", "bhead"); title = Ui.Text(b, "", "btitle"); why = Ui.Text(b, "", "bwhy"); swatch = Ui.Box(b); swatch.style.height = 58; swatch.style.marginBottom = 18; swatch.style.borderBottomWidth = swatch.style.borderTopWidth = swatch.style.borderLeftWidth = swatch.style.borderRightWidth = 3; swatch.style.borderBottomColor = swatch.style.borderTopColor = swatch.style.borderLeftColor = swatch.style.borderRightColor = new Color(0.11f, 0.09f, 0.07f); list = Ui.Box(b); tip = Ui.Text(b, "", "btip"); foot = Ui.Text(b, "", "typed bfoot"); foot.style.fontSize = 34;
        }

        void LateUpdate()
        {
            var g = GameDirector.Instance; var me = PlayerAvatar.Local; if (g == null || me == null || !me.OrderUp || !g.IsSpawned) return; var o = g.Order; string pocket = Pocket(me), all; lines.Clear();
            if (o == null) { lines.Add(new Line(g.first.title, false)); lines.Add(new Line("Finish " + (g.Orders.Value - 1) + " more orders", false)); lines.Add(new Line("Leave through the loading dock before 6 AM", false)); lines.Add(new Line("Wear your suit when he walks", false)); all = "lobby"; } else { o.Lines(lines); all = o.title; } if (g.Power.Value && g.State.Value == Phase.Night) { side.Clear(); foreach (var q in SideQuest.All) if (q.IsSpawned && q.Active.Value) q.Lines(side); if (Show.Busy) { Show.Me.Lines(show); side.InsertRange(0, show); show.Clear(); } } else side.Clear(); foreach (var l in side) all += l.text + l.done; foreach (var l in lines) all += l.text + l.done; all += pocket + Clock(g); if (all == shown) return; shown = all;
            head.Put("" + (o == null ? "NIGHT SHIFT" : o is Arrival ? Crew.Me.Map.job : o == g.last ? "LAST ORDER" : "ORDER " + (g.Current.Value + 1) + " OF " + g.Orders.Value)); title.Put(o == null ? "Tonight" : o.title); why.Put(o == null ? "Every order must be done. Nobody goes home before." : o.reason); list.Clear(); foreach (var l in lines) { var r = Ui.Box(list, "bline"); Ui.Box(r, l.done ? "bbox done" : "bbox"); Ui.Text(r, l.text, l.done ? "btext done" : "btext"); }
            if (side.Count > 0) { var h = Ui.Text(list, "On the side", "typed"); h.style.fontSize = 30; h.style.marginTop = 14; foreach (var l in side) { var r = Ui.Box(list, "bline"); Ui.Box(r, l.done ? "bbox done" : "bbox"); var t = Ui.Text(r, l.text, l.done ? "btext done" : "btext"); t.style.fontSize = 27; } } swatch.Show(o is DyeOrder); if (o is DyeOrder d) swatch.style.backgroundColor = d.Swatch; tip.Put(o == null ? "Push your card into the time clock to begin." : o.tip); foot.Put(Clock(g) + (pocket.Length > 0 ? "\nIn your pockets: " + pocket : ""));
        }
        public static string Clock(GameDirector g) { int m = Mathf.FloorToInt(g.Hour * 60f); int h = m / 60; return (h == 0 ? 12 : h) + ":" + (m % 60 / 10 * 10).ToString("00") + " AM"; }
        static string Pocket(PlayerAvatar me) { string s = ""; foreach (var i in Item.All) if (!i.big && i.Holder.Value == me.NetworkObjectId) s += (s.Length > 0 ? ", " : "") + i.title; return s; }
    }
}
