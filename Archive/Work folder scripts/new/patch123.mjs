// play test of 2026-12-26, part 3: the Tab sheet, the paper's plain text, corners of the house, forest at the tunnel, the float, new checks
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',A=S+'st2/Assets/MonsterSuit/',E=A+'Editor/',C=A+'Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
// ---------- the sheet on the clipboard: it measures itself ----------
fs.writeFileSync(C+'BoardView.cs',`using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>
    /// The paper on the clipboard in your hand. It is drawn into a picture that lies on the board, so it is a real thing in the world. A long night
    /// can put a lot on it, so it works out how large it may write. When that would get too small it folds what is done into one line, then leaves out
    /// the hints, then shows only the first jobs on the side. The clock and the pockets have their own place at the foot and nothing can run into them.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class BoardView : MonoBehaviour
    {
        /// <summary>Everything that stands on the paper.</summary>
        public class Sheet
        {
            public string head = "", title = "", why = "", tip = "", clock = ""; public List<Line> lines = new List<Line>(), side = new List<Line>(); public List<string> pocket = new List<string>(); public Color? swatch;
            public string Key(bool time) => string.Join("\\t", head, title, why, tip, time ? clock : "", Pack(lines), Pack(side), string.Join("|", pocket), swatch.HasValue ? ColorUtility.ToHtmlStringRGB(swatch.Value) : "");
            static string Pack(List<Line> l) => string.Join("|", l.Select(q => (q.done ? "*" : "-") + q.text)); static List<Line> Open(string s) => s.Split('|').Where(q => q.Length > 1).Select(q => new Line(q.Substring(1), q[0] == '*')).ToList();
            public static Sheet Read(string s) { var p = s.Split('\\t'); var r = new Sheet { head = p[0], title = p[1], why = p[2], tip = p[3], clock = p[4].Length > 0 ? p[4] : "12:50 AM", lines = Open(p[5]), side = Open(p[6]), pocket = p[7].Split('|').Where(q => q.Length > 0).ToList() }; if (p[8].Length > 0 && ColorUtility.TryParseHtmlString("#" + p[8], out var c)) r.swatch = c; return r; }
        }

        public static RenderTexture Page { get; private set; } public static BoardView Me { get; private set; }
        const float Wide = 740 - 2 * 44, Top = 34, Bottom = 1024 - 34, Smallest = 0.5f;
        UIDocument doc; VisualElement page, list, swatch, foot; Label head, title, why, tip, clock, pocket; string shown = ""; readonly List<Line> show = new List<Line>(); float size = 1, need; int fold, wait; Sheet now; bool settled; string diary; HashSet<string> written;
        /// <summary>For the tests: how much of the room the text takes (more than 1 is too much), how large it is written, and how much is folded away.</summary>
        public float Used { get; private set; } public float Size => size; public int Fold => fold; public bool Settled => settled;

        void Start()
        {
            Me = this; if (Page == null) Page = new RenderTexture(740, 1024, 0, RenderTextureFormat.ARGB32) { name = "Work order", useMipMap = true, autoGenerateMips = true, anisoLevel = 8, filterMode = FilterMode.Trilinear };
            var p = ScriptableObject.CreateInstance<PanelSettings>(); p.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Theme"); p.targetTexture = Page; p.scaleMode = PanelScaleMode.ConstantPixelSize; p.scale = 1; p.clearColor = true; p.colorClearValue = new Color(0.81f, 0.76f, 0.65f); doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = p; var r = doc.rootVisualElement; if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) r.style.display = DisplayStyle.None; r.styleSheets.Add(Resources.Load<StyleSheet>("Style")); var b = Ui.Box(r, "all root board");
            page = Ui.Box(b, "bpage"); page.style.transformOrigin = new TransformOrigin(0, 0, 0); head = Ui.Text(page, "", "bhead"); title = Ui.Text(page, "", "btitle"); why = Ui.Text(page, "", "bwhy"); swatch = Ui.Box(page, "bswatch"); list = Ui.Box(page); tip = Ui.Text(page, "", "btip");
            foot = Ui.Box(b, "bfoot"); clock = Ui.Text(foot, "", "bclock"); pocket = Ui.Text(foot, "", "bpocket"); if (AutoTest.Arg("-mscrew") is { } notes && Directory.Exists(notes)) { diary = Path.Combine(notes, "sheets_" + (AutoTest.Arg("-msname") ?? "one") + ".txt"); written = new HashSet<string>(); }
        }

        Sheet Gather(GameDirector g, PlayerAvatar me)
        {
            var o = g.Order; var s = new Sheet { clock = Clock(g), pocket = Pocket(me) };
            if (o == null) { s.head = "NIGHT SHIFT"; s.title = "Tonight"; s.why = "Every order must be done. Nobody goes home before."; s.tip = "Push your card into the time clock to begin."; foreach (var l in new[] { g.first.title, "Finish " + (g.Orders.Value - 1) + " more orders", "Leave through the loading dock before 6 AM", "Wear your suit when he walks" }) s.lines.Add(new Line(l, false)); }
            else { s.head = o is Arrival ? Crew.Me.Map.job : o == g.last ? "LAST ORDER" : "ORDER " + (g.Current.Value + 1) + " OF " + g.Orders.Value; s.title = o.title; s.why = o.reason; s.tip = o.tip; o.Lines(s.lines); if (o is DyeOrder d) s.swatch = d.Swatch; }
            if (g.Power.Value && g.State.Value == Phase.Night) { if (Show.Busy) { Show.Me.Lines(show); s.side.AddRange(show); show.Clear(); } foreach (var q in SideQuest.All) if (q.IsSpawned && q.Active.Value) q.Lines(s.side); } return s;
        }

        void LateUpdate()
        {
            if (settled == false && now != null) Measure(); var g = GameDirector.Instance; var me = PlayerAvatar.Local; if (g == null || me == null || !g.IsSpawned) return;
            // A test night writes down every sheet it comes across, so that all of them can be measured later.
            if (diary != null && Time.frameCount % 10 == 0) { var s = Gather(g, me); if (written.Add(s.Key(false))) File.AppendAllText(diary, s.Key(false) + "\\n"); }
            if (!me.OrderUp || proving) return; var fresh = Gather(g, me); string key = fresh.Key(true); if (key == shown) return; shown = key; Fill(fresh);
        }

        // ---------- how large can it be written ----------

        /// <summary>How many rows a text needs. The typewriter letters are all equally wide, so this is nearly exact.</summary>
        static int Rows(string text, float letter, float wide) { int rows = 1; float x = 0; foreach (var word in text.Split(' ')) { float w = word.Length * letter; if (x > 0 && x + letter + w > wide) { rows++; x = w; } else x += (x > 0 ? letter : 0) + w; } return rows; }
        float Guess(Sheet s, float k)
        {
            float wide = Wide / k, y = 46 + 6 + Rows(s.title, 74 * 0.43f, wide) * 86; if (fold < 2 && s.why.Length > 0) y += Rows(s.why, 35 * 0.6f, wide) * 37 + 18; if (s.swatch.HasValue) y += 76; if (fold < 2 && !string.IsNullOrEmpty(s.tip)) y += Rows(s.tip, 35 * 0.6f, wide) * 37 + 10;
            foreach (var l in Folded(s.lines, 99)) y += Rows(l.text, 43 * 0.6f, wide - 58) * 45 + 12; var side = Folded(s.side, fold < 3 ? 99 : 3); if (side.Count > 0) { y += 66; foreach (var l in side) y += Rows(l.text, 33 * 0.6f, wide - 46) * 35 + 9; } return y;
        }
        /// <summary>What is still to do comes first. What is done is crossed off below it, and gets one line when there is little room.</summary>
        List<Line> Folded(List<Line> l, int most)
        {
            if (fold < 1) return l; var open = l.Where(q => !q.done).ToList(); int done = l.Count - open.Count, more = open.Count - most; if (more > 0) { open.RemoveRange(most, more); open.Add(new Line("and " + more + " more", false)); } if (done > 0) open.Add(new Line(done == 1 ? "1 thing done" : done + " things done", true)); return open;
        }

        public void Fill(Sheet s)
        {
            now = s; var names = s.pocket.GroupBy(q => q).Select(q => q.Count() > 1 ? q.Key + " (" + q.Count() + ")" : q.Key).ToList(); string all = string.Join(", ", names); for (int n = names.Count - 1; n > 0 && Rows("In your pockets: " + all, 31 * 0.6f, Wide) > 3; n--) all = string.Join(", ", names.Take(n)) + " and " + (names.Count - n) + " more";
            clock.Put(s.clock); pocket.Show(names.Count > 0); pocket.Put("In your pockets: " + all); float room = Bottom - Top - 70 - (names.Count > 0 ? Rows(pocket.text, 31 * 0.6f, Wide) * 33 : 0);
            // First guess: large and complete. Then smaller, then with less on it.
            for (fold = 0; ; fold++) { size = 1; while (size > 0.74f && Guess(s, size) * size > room) size -= 0.03f; if (Guess(s, size) * size <= room || fold == 3) break; } while (size > Smallest && Guess(s, size) * size > room) size -= 0.02f; Draw(); settled = false; wait = Time.frameCount;
        }

        void Draw()
        {
            var s = now; page.style.width = Wide / size; page.style.scale = new Scale(new Vector3(size, size, 1)); head.Put(s.head); title.Put(s.title); why.Put(s.why); why.Show(fold < 2 && s.why.Length > 0); tip.Put(s.tip ?? ""); tip.Show(fold < 2 && !string.IsNullOrEmpty(s.tip)); swatch.Show(s.swatch.HasValue); if (s.swatch.HasValue) swatch.style.backgroundColor = s.swatch.Value; list.Clear();
            void Row(Line l, string more) { var r = Ui.Box(list, "bline" + more); Ui.Box(r, (l.done ? "bbox done" : "bbox") + more); Ui.Text(r, l.text, (l.done ? "btext done" : "btext") + more); }
            foreach (var l in Folded(s.lines, 99)) Row(l, ""); var side = Folded(s.side, fold < 3 ? 99 : 3); if (side.Count == 0) return; Ui.Text(list, "ON THE SIDE", "bside"); foreach (var l in side) Row(l, " less");
        }

        /// <summary>The guess is checked against what was really drawn, one frame later.</summary>
        void Measure()
        {
            if (Time.frameCount < wait + 2) return; float high = page.layout.height * size, room = foot.layout.yMin - Top - 10; if (float.IsNaN(high) || float.IsNaN(room) || room <= 0) { if (Time.frameCount > wait + 60) settled = true; return; }
            Used = high / room; if (Used > 1f && size > Smallest) { size = Mathf.Max(Smallest, size * Mathf.Clamp(Mathf.Sqrt(1f / Used), 0.8f, 0.985f)); Draw(); wait = Time.frameCount; } else settled = true;
        }

        // ---------- the test ----------

        bool proving;
        /// <summary>Draws every sheet the test nights wrote down, and each of them once more with the longest pockets and the longest list on the side that anybody ever had.</summary>
        public IEnumerator Prove(string[] files, string dir, Action<string> log)
        {
            proving = true; var all = files.SelectMany(File.ReadAllLines).Distinct().Where(q => q.Split('\\t').Length == 9).Select(Sheet.Read).ToList(); if (all.Count == 0) { log("SHEET nothing to look at"); yield break; } var pockets = all.OrderByDescending(q => string.Join(", ", q.pocket).Length).First().pocket; var sides = all.OrderByDescending(q => q.side.Sum(l => l.text.Length + 20)).First().side; int bad = 0, count = 0; var hard = new List<(float size, Sheet s, string how)>();
            foreach (bool full in new[] { false, true }) foreach (var s in full ? all.GroupBy(q => q.title).SelectMany(q => q.OrderByDescending(l => l.lines.Sum(t => t.text.Length + 20)).Take(3)).ToList() : all)
            {
                if (full) { s.pocket = pockets; s.side = sides; } Fill(s); while (!settled) yield return null; count++; bool over = Used > 1.001f || !string.IsNullOrEmpty(Wider()); if (over) { bad++; log("SHEET TOO MUCH " + Used.ToString("0.000") + " size " + size.ToString("0.00") + " fold " + fold + " " + s.title + " " + Wider()); } hard.Add((size - fold, s, full ? "full" : "real"));
            }
            log("SHEET " + count + " sheets, too full " + bad + ", smallest writing " + hard.Min(q => q.size + Mathf.Ceil(-q.size)).ToString("0.00") + ", folded " + hard.Count(q => q.size < 0.1f)); int n = 0; var picks = hard.Where(q => q.how == "real").OrderBy(q => q.size).Take(3).Concat(hard.Where(q => q.how == "full").OrderBy(q => q.size).Take(3)).Concat(hard.Where(q => q.how == "real").OrderByDescending(q => q.size).Take(1)).ToList();
            foreach (var q in picks) { Fill(q.s); while (!settled) yield return null; yield return null; yield return new WaitForEndOfFrame(); var t = new Texture2D(Page.width, Page.height, TextureFormat.RGBA32, false); RenderTexture.active = Page; t.ReadPixels(new Rect(0, 0, Page.width, Page.height), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, "sheet" + n++ + ".jpg"), t.EncodeToJPG(90)); Destroy(t); log("SHEET picture " + (n - 1) + ": " + q.how + ", " + q.s.title + ", size " + size.ToString("0.00") + ", fold " + fold); } proving = false;
        }
        /// <summary>Any text that is wider than the paper, or that lies on another one.</summary>
        string Wider() { string s = ""; var texts = page.Query<Label>().ToList().Where(q => q.resolvedStyle.display != DisplayStyle.None && q.text.Length > 0 && q.layout.width > 0).ToList(); foreach (var q in texts) if (q.worldBound.xMax > 740 - 30) s += "[wide: " + q.text + "] "; for (int i = 0; i + 1 < texts.Count; i++) if (texts[i].worldBound.yMax > texts[i + 1].worldBound.yMin + 1.5f) s += "[on each other: " + texts[i].text + " / " + texts[i + 1].text + "] "; return s; }

        public static string Clock(GameDirector g) { int m = Mathf.FloorToInt(g.Hour * 60f); int h = m / 60; return (h == 0 ? 12 : h) + ":" + (m % 60 / 10 * 10).ToString("00") + " AM"; }
        static List<string> Pocket(PlayerAvatar me) { var l = new List<string>(); foreach (var i in Item.All) if (!i.big && i.Holder.Value == me.NetworkObjectId) l.Add(i.title); return l; }
    }
}
`);
// ---------- the paper on the car door ----------
ed(C+'HudView.cs',[
 ['paperHint = Ui.Text(paper, "", "paperhint"); paper.Show(false);','paperText = Ui.Box(paper, "papertext"); var hints = Ui.Box(paper, "paperhints"); paperHint = Ui.Key(hints, "", "", "paperhint"); paperMore = Ui.Key(hints, "", "", "paperhint"); paperText.Show(false); paper.Show(false);'],
 ['readonly Label paperHint; bool paperShown;','readonly (Label cap, Label text) paperHint, paperMore; readonly VisualElement paperText; bool paperShown, paperPlain;'],
 ['if (on && trip.PaperUntil - Time.time < 24.4f && (Keys.Use.WasPressedThisFrame() || Vector3.Distance(me.transform.position, trip.clip.position) > 4f)) { trip.PaperUntil = 0; on = false; Sfx.Here("paper", 0.6f); }',
  'if (on && trip.PaperUntil - Time.time < 89.85f && (Keys.Use.WasPressedThisFrame() || Vector3.Distance(me.transform.position, trip.clip.position) > 4f)) { trip.PaperUntil = 0; trip.PaperShut = Time.time; on = false; Sfx.Here("paper", 0.6f); } if (on && paperShown && Keys.Order.WasPressedThisFrame()) { paperPlain = !paperPlain; Sfx.Here("paper", 0.35f); }'],
 ['if (on != paperShown) { paperShown = on; paper.Show(on); if (on) paper[0].style.backgroundImage = trip.contract; } if (on) paperHint.Put(Keys.Show(Keys.Use) + "  Put it back");',
  'if (on != paperShown) { paperShown = on; paper.Show(on); if (on) { paper[0].style.backgroundImage = trip.contract; paperText.Clear(); var words = (trip.words ?? "").Split(\'|\'); for (int i = 0; i < words.Length; i++) Ui.Text(paperText, words[i], i % 2 == 0 ? "paperpart" : i == words.Length - 1 ? "paperline red" : "paperline"); } } if (!on) return; paper[0].Show(!paperPlain); paperText.Show(paperPlain); paperHint.cap.Put(Keys.Show(Keys.Use)); paperHint.text.Put("Put it back"); paperMore.cap.Put(Keys.Show(Keys.Order)); paperMore.text.Put(paperPlain ? "Show the paper" : "Show it as clear text");'],
]);
{ const p=S+'proj/Assets/MonsterSuit/Resources/Style.uss'; let t=fs.readFileSync(p,'utf8'); const r=(a,b)=>{ if(t.split(a).length!==2) throw 'uss '+t.split(a).length+' '+a; t=t.replace(a,()=>b) };
 r('.board { background-color: #cfc3a6; padding: 40px 44px;','.board { background-color: #cfc3a6; overflow: hidden;'); r('.bhead { font-size: 39px;','.bpage { position: absolute; left: 44px; top: 34px; }\n.bhead { font-size: 39px;');
 r('.bfoot { position: absolute; left: 52px; right: 52px; bottom: 38px; }','.btip { margin-top: 10px; }\n.bswatch { height: 58px; margin-bottom: 18px; border-width: 3px; border-color: #1d1812; }\n.bline.less { margin-bottom: 9px; }\n.bbox.less { width: 29px; height: 29px; margin: 2px 14px 0 0; }\n.btext.less { font-size: 33px; }\n.bside { font-size: 30px; letter-spacing: 2px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); margin-top: 12px; margin-bottom: 10px; padding-top: 8px; border-top-width: 2px; border-color: #857a63; }\n.bfoot { position: absolute; left: 44px; right: 44px; bottom: 34px; border-top-width: 3px; border-color: #1d1812; padding-top: 10px; }\n.bclock { font-size: 42px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }\n.bpocket { font-size: 31px; -unity-font-definition: resource("Fonts/CourierPrime-Regular"); color: #4a4032; }');
 r('.paperhint { font-size: 26px; margin-top: 14px; text-shadow: 0 2px 8px black; }','.paperhints { flex-direction: row; justify-content: center; margin-top: 10px; }\n.paperhints .prline { padding: 0 26px; margin-top: 0; background-image: none; }\n.paperhint { font-size: 27px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); text-shadow: 0 2px 8px black; }\n.papertext { width: 1060px; padding: 34px 60px 46px 60px; background-color: rgba(14, 12, 10, 0.92); border-left-width: 5px; border-left-color: #c9a45a; }\n.paperpart { font-size: 27px; color: #f3b676; letter-spacing: 3px; margin-top: 18px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }\n.paperline { font-size: 40px; white-space: normal; -unity-font-definition: resource("Fonts/BarlowCondensed-Medium"); }\n.paperline.red { color: #ff9a86; }'); fs.writeFileSync(p,t); }
// ---------- the corners of the house ----------
ed(E+'Grounds.cs',[
 ['var room = P((a + b) / 2, (y0 + y1) / 2, 2);\n','var room = P((a + b) / 2, (y0 + y1) / 2, 2); walls.Add((look, alongX, face, way, a, b, y0, y1));\n'],
 ['        static int outers;\n',`        static int outers; static readonly List<(string look, bool alongX, float face, int way, float a, float b, float y0, float y1)> walls = new List<(string, bool, float, int, float, float, float, float)>();
        /// <summary>
        /// The outer walls are single sheets, a quarter of a meter in front of the rooms. Where one ended before it met the next there was a slit at the
        /// corner, and through it you saw past the whole house. Here every end is led up to its neighbor, and an end without a neighbor gets a thickness.
        /// </summary>
        static void Corners()
        { using var track_ = Track("house back");
            int led = 0, thick = 0; foreach (var w in walls) foreach (float end in new[] { w.a, w.b })
            {
                float away = end == w.a ? -1 : 1; Vector3 P(float u, float y, float off) => w.alongX ? V(u, y, w.face + off) : V(w.face + off, y, u); var open = new List<(float lo, float hi)> { (w.y0, w.y1) };
                foreach (var n in walls)
                {
                    // The neighbor stands across this wall, and this wall's plane goes through it or close past its end.
                    if (n.alongX == w.alongX) continue; float gap = (n.face - end) * away, past = Mathf.Max(n.a - w.face, w.face - n.b); if (gap < -0.35f || gap > 0.75f || past > 0.75f) continue; float lo = Mathf.Max(w.y0, n.y0), hi = Mathf.Min(w.y1, n.y1); if (hi - lo < 0.05f) continue;
                    if (gap > 0.004f) { float c = end + away * gap / 2; Face(Mat(w.look), P(c, (lo + hi) / 2, 0), (w.alongX ? Vector3.right : Vector3.forward) * gap, Vector3.up * (hi - lo), P(c, (lo + hi) / 2, w.way * 2f), 2); led++; Debug.Log("[MonsterSuit] corner: " + w.look + " led on by " + gap.ToString("0.00") + " at " + P(end, lo, 0).ToString("0.0") + " from " + lo + " to " + hi); }
                    for (int i = open.Count - 1; i >= 0; i--) { var o = open[i]; if (hi <= o.lo || lo >= o.hi) continue; open.RemoveAt(i); if (lo > o.lo) open.Add((o.lo, lo)); if (hi < o.hi) open.Add((hi, o.hi)); }
                }
                foreach (var (lo, hi) in open) if (hi - lo > 0.2f) { Face(Mat(w.look), P(end - away * 0.004f, (lo + hi) / 2, -w.way * 0.3f), (w.alongX ? Vector3.forward : Vector3.right) * 0.6f, Vector3.up * (hi - lo), P(end + away * 2, (lo + hi) / 2, 0), 2); thick++; }
            }
            Debug.Log("[MonsterSuit] corners of the house: " + led + " led on, " + thick + " open ends closed");
        }
`],
 ['static void Grounds() { Back();','static void Grounds() { walls.Clear(); Back(); Corners();'],
]);
// ---------- the forest at the tunnel, and the float ----------
ed(E+'Outside.cs',[
 ['            foreach (var (ds, a, k, size) in new[] { (-0.6f, -13.1f, 0, 1.15f), (2.6f, -12.7f, 2, 1.05f), (-3.4f, -14.2f, 1, 1.1f) }) { var p = Road.At(treeFloat + ds, a, out _); list.Add((treeFloat + ds, new Vector4(p.x, p.y - 0.12f, p.z, a * 77), size, (byte)firs[k])); trunks.Add(new Vector3(p.x, 0.26f * size, p.z)); }',
 `            foreach (var (n, k, size) in new[] { (0, 0, 1.15f), (1, 2, 1.1f) }) { var p = StuckTrunk(n); list.Add((Road.Near(p), new Vector4(p.x, p.y - 0.12f, p.z, n * 77 + 20), size, (byte)firs[k])); trunks.Add(new Vector3(p.x, 0.26f * size, p.z)); }
            // The railway bank cuts through the forest. Its slopes were bare, and beside them you saw past the last trees to the painted ones far behind.
            {
                var own = new System.Random(674); float O(float a, float b) => Mathf.Lerp(a, b, (float)own.NextDouble()); int more = list.Count; bool Close(Vector3 p, float d) { foreach (var q in list) if (q.kind < 4) { float x = q.p.x - p.x, z = q.p.z - p.z; if (x * x + z * z < d * d) return true; } return false; }
                void Plant(int kind, float s, float side, float size, float sink) { var p = Road.At(s, side, out _); float up = Mathf.Abs(s - tunnel) < 13 ? BankHigh(s - tunnel, side) : 0; list.Add((s, new Vector4(p.x, p.y + up - sink, p.z, O(0, 360)), size, (byte)kind)); if (kind < 4 && Mathf.Abs(side) < 16 && up < 0.3f) trunks.Add(new Vector3(p.x, 0.26f * size, p.z)); }
                foreach (var q in new[] { -1f, 1f })
                {
                    // Close rows of trees before and behind the bank.
                    for (float s = 636; s < 714; s += 3.7f) for (float a = 13.5f; a < 56; a += 4.2f) { float ss = s + O(-1.5f, 1.5f), side = q * (a + O(-1.6f, 1.6f)), ds = ss - tunnel; if (Mathf.Abs(ds) < 13.4f || ds > 0 && Mathf.Abs(side) < 17 || ss > 704 && Mathf.Abs(side) < 30 || O(0, 1) < 0.1f) continue; var p = Road.At(ss, side, out _); if (Close(p, 2.7f)) continue; Plant(firs[own.Next(3)], ss, side, O(0.9f, 1.28f), 0.12f); }
                    // On the slopes: young firs, shrubs and ferns. Nothing between the rails.
                    for (float ds = -12.4f; ds <= 12.4f; ds += 1.3f) for (float a = 10.4f; a < 56; a += 1.5f)
                    {
                        float d = ds + O(-0.6f, 0.6f), side = q * (a + O(-0.7f, 0.7f)), s = tunnel + d; if (Mathf.Abs(d) < 2.2f) continue; float roll = O(0, 1); bool front = d < 0 && a < 14f; if (roll < 0.07f && !front && Mathf.Abs(d) > 4) { var p = Road.At(s, side, out _); if (!Close(p, 2.6f)) Plant(firs[own.Next(4)], s, side, O(0.5f, 0.95f), 0.25f); } else if (roll < 0.17f) Plant(bush[own.Next(3)], s, side, O(0.6f, 1.15f), 0.12f); else if (roll < 0.33f) Plant(ferns[own.Next(2)], s, side, O(0.9f, 1.6f), 0.08f); else if (roll < 0.62f) Plant(grass[own.Next(3)], s, side, O(1f, 1.9f), 0.05f);
                    }
                }
                Debug.Log("[MonsterSuit] at the tunnel: " + (list.Count - more) + " more plants, " + list.Skip(more).Count(q => q.kind < 4) + " of them trees");
            }`],
]);
ed(E+'Outside.Drive.cs',[
 ['(352, 380, -12.4f, -5, false)','(352, 380, -14.2f, -5, false)'],
 ['var p = Road.At(treeFloat, -9.9f, out var t); q = t * Quaternion.Euler(14, 28, 21); return p + Vector3.up * 4.9f; }','var p = Road.At(treeFloat, -10.5f, out var t); q = t * Quaternion.Euler(14, 28, 21); return p + Vector3.up * 4.7f; }\n        /// <summary>The two trees that hold it: one bit into its low edge, the other one caught its low end.</summary>\n        static Vector3 StuckTrunk(int n) { var c = StuckAt(out var q); var p = c + q * (n == 0 ? V(-1.04f, 0, 0.15f) : V(-0.25f, 0, 2.18f)); float s = Road.Near(p); return Road.At(s, Road.Side(p, s), out _); }'],
 ['            // What is left of the branches it fell through.\n','            // It hangs on thick limbs, and where it hit the trunk the boards are broken.\n            foreach (var (n, x, y, z, up) in new[] { (0, 0.86f, -0.66f, -0.35f, -0.25f), (0, 0.62f, -0.64f, 0.62f, -0.4f), (1, 0.7f, -0.7f, 1.55f, -0.1f), (1, -1.25f, -0.55f, 1.3f, -0.2f) }) { var t = StuckTrunk(n); var end = P(x, y, z); var at = V(t.x, end.y + up, t.z); var way = end - at; Tube("wood", new[] { at, at + way * 0.5f + Vector3.down * 0.05f, end, end + way * 0.12f }, 0.085f, 8, 0.2f); Tube("wood", new[] { end + way * 0.1f, end + way * 0.24f + Vector3.up * 0.06f }, 0.045f, 6, 0); Tube("wood", new[] { at + way * 0.6f, at + way * 0.75f + Vector3.up * 0.3f }, 0.035f, 6, 0); }\n            foreach (var (z, yaw, tilt) in new[] { (-0.34f, 24f, 16f), (-0.16f, -8f, 28f), (0.5f, 12f, 22f), (0.68f, -22f, 12f) }) Beam("wood", P(-0.8f, 0.1f, z), V(0.42f, 0.035f, 0.13f), q * Quaternion.Euler(0, yaw, tilt)); foreach (var (x, len) in new[] { (0.85f, 2.6f), (-0.85f, 1.2f) }) Tube("rope", new[] { P(x, 1.88f, 1.75f), P(x, 1.0f, 1.95f) + V(0.1f, 0, 0), P(x, 1.0f, 1.95f) + V(0.16f, -len, 0.05f) }, 0.016f, 5, 0.3f, 0);\n            // What is left of the branches it fell through.\n'],
]);
// ---------- new checks ----------
ed(C+'AutoTest.Scout.cs',[
 ['if (mode == "see") yield return SeeAll(cam, state);','if (mode == "sheet") { yield return new WaitForSecondsRealtime(1f); yield return BoardView.Me.Prove((Arg("-mssheets") ?? "").Split(\';\').Where(File.Exists).ToArray(), dir, Log); } else if (mode == "bank") Bank(); else if (mode == "see") yield return SeeAll(cam, state);'],
 ['        IEnumerator CheckAll(Camera cam, string state)\n',`        /// <summary>Drives at the railway bank from both sides, beside the tunnel and through it. Nobody may get into the earth, and the tunnel must stay open.</summary>
        void Bank()
        {
            var van = FindAnyObjectByType<Van>(); int runs = 0, inside = 0, through = 0, ways = 0; foreach (int way in new[] { 1, -1 }) for (float side = -14.5f; side <= 14.6f; side += 0.5f) foreach (float aim in new[] { -35f, -15f, 0f, 15f, 35f })
            {
                float deep = van.TryDrive(Road.Tunnel - way * 22f, side, way, aim, out float far); runs++; if (deep > 0.35f) { inside++; if (inside < 12) Log("BANK in the earth " + N(deep) + " m, side " + N(side) + " way " + way + " aim " + aim); } if (Mathf.Abs(side) < 2.6f && aim == 0) { ways++; if (far > 40) through++; }
            }
            Log("BANK " + runs + " drives, in the earth " + inside + ", through the tunnel " + through + " of " + ways);
        }

        IEnumerator CheckAll(Camera cam, string state)
`],
 ['                        if (n % 2 == 0 && !open)\n',`                        // A narrow strip between two pieces, as tall as a hand or more, and what you see in it is far behind them: a slit in a wall.
                        if (k < 4) for (int x = 1; x < W - 6; x++)
                        {
                            int row = 0, first = 0; for (int y = 0; y <= W; y++)
                            {
                                bool slit = false; if (y < W) { int i = y * W + x; float left = px[i - 1].y, own = px[i].x < 0.5f ? 99f : px[i].y; if (px[i - 1].x > 0.5f && own > left + 2.5f && left < 14f) for (int wide = 1; wide <= 4; wide++) { var q = px[i + wide]; if (q.x > 0.5f && q.y < own - 2.4f) { slit = Mathf.Abs(q.y - left) < 0.5f + 0.1f * left && wide * left * 2f / W < 0.42f && Big(by[Mathf.RoundToInt(px[i - 1].x)]) && Big(by[Mathf.RoundToInt(q.x)]); break; } if (wide == 4) break; } }
                                if (slit) { if (row++ == 0) first = y; continue; } if (row > 0) { int i = (first + row / 2) * W + x; float d = px[i - 1].y; if (row * d * 2f / W > 0.7f && row > 7) for (int c = 0; c < row; c++) Add("SLIT", by[Mathf.RoundToInt(px[i - 1].x)].name, eye + Dir(i) * d); } row = 0;
                            }
                        }
                        if (n % 2 == 0 && !open)
`],
 ['        /// <summary>Does this look go through one of the roof windows?','        static bool Big(Scout.Part p) { var s = p.r.bounds.size; return Mathf.Max(s.x, s.z) > 1.2f && s.y > 1.5f; }\n        /// <summary>Does this look go through one of the roof windows?'],
]);
ed(C+'Van.cs',[['        /// <summary>Trees, posts and walls. The car is three circles in a row.</summary>',`        /// <summary>For the test: lets the car roll on without a driver and says how deep it got into the railway bank and how far it came.</summary>
        public float TryDrive(float from, float side, int way, float aim, out float far)
        {
            var (p0, yaw0, v0, a0, m0) = (pos, yaw, v, Along, transform.position); float deep = 0; var start = Road.At(from, side, out var t); pos = start; yaw = t.eulerAngles.y + (way > 0 ? 0 : 180) + aim; v = 9f;
            for (int i = 0; i < 260; i++) { pos += Quaternion.Euler(0, yaw, 0) * Vector3.forward * 0.2f; v = 9f; Along = Road.Near(pos); Hit(1f); foreach (float k in new[] { -2.2f, 0f, 2.2f }) { var c = pos + Quaternion.Euler(0, yaw, 0) * Vector3.forward * k; float s = Road.Near(c), d = Mathf.Abs(s - Road.Tunnel), a = Mathf.Abs(Road.Side(c, s)); if (d < Road.BankFoot && a > Road.TunnelWall) deep = Mathf.Max(deep, Mathf.Min(Road.BankFoot - d, a - Road.TunnelWall)); } }
            far = Mathf.Abs(Road.Near(pos) - from); (pos, yaw, v, Along) = (p0, yaw0, v0, a0); return deep;
        }

        /// <summary>Trees, posts and walls. The car is three circles in a row.</summary>`]]);
