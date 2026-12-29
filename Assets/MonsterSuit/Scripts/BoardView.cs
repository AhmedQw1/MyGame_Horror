using System;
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
            public string head = "", title = "", now = "", how = "", where = "", way = "", pic = "", rooms = "", why = "", clock = ""; public List<Line> lines = new List<Line>(), side = new List<Line>(); public List<string> pocket = new List<string>(); public Color? swatch;
            public string Key(bool time) => string.Join("\t", head, title, now, how, where, way, pic, rooms, why, time ? clock : "", Pack(lines), Pack(side), string.Join("|", pocket), swatch.HasValue ? ColorUtility.ToHtmlStringRGB(swatch.Value) : "");
            static string Pack(List<Line> l) => string.Join("|", l.Select(q => (q.done ? "*" : "-") + q.text)); static List<Line> Open(string s) => s.Split('|').Where(q => q.Length > 1).Select(q => new Line(q.Substring(1), q[0] == '*')).ToList();
            public static Sheet Read(string s) { var p = s.Split('\t'); var r = new Sheet { head = p[0], title = p[1], now = p[2], how = p[3], where = p[4], way = p[5], pic = p[6], rooms = p[7], why = p[8], clock = p[9].Length > 0 ? p[9] : "12:50 AM", lines = Open(p[10]), side = Open(p[11]), pocket = p[12].Split('|').Where(q => q.Length > 0).ToList() }; if (p[13].Length > 0 && ColorUtility.TryParseHtmlString("#" + p[13], out var c)) r.swatch = c; return r; }
        }

        public static RenderTexture Page { get; private set; } public static BoardView Me { get; private set; }
        const float Wide = 740 - 2 * 44, Top = 34, Bottom = 1024 - 34, Smallest = 0.5f;
        UIDocument doc; VisualElement page, list, swatch, foot, photo, place; FactoryMap map; readonly Todo step = new Todo(); Label head, title, now_, how, plate, where, way, why, clock, pocket; string shown = ""; readonly List<Line> show = new List<Line>(); float size = 1, need; int fold, wait; Sheet now; bool settled; string diary; HashSet<string> written;
        /// <summary>For the tests: how much of the room the text takes (more than 1 is too much), how large it is written, and how much is folded away.</summary>
        public float Used { get; private set; } public float Size => size; public int Fold => fold; public bool Settled => settled;

        void Start()
        {
            Me = this; if (Page == null) Page = new RenderTexture(740, 1024, 0, RenderTextureFormat.ARGB32) { name = "Work order", useMipMap = true, autoGenerateMips = true, anisoLevel = 8, filterMode = FilterMode.Trilinear };
            var p = ScriptableObject.CreateInstance<PanelSettings>(); p.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Theme"); p.targetTexture = Page; p.scaleMode = PanelScaleMode.ConstantPixelSize; p.scale = 1; p.clearColor = true; p.colorClearValue = new Color(0.81f, 0.76f, 0.65f); doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = p; var r = doc.rootVisualElement; if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) r.style.display = DisplayStyle.None; r.styleSheets.Add(Resources.Load<StyleSheet>("Style")); var b = Ui.Box(r, "all root board");
            page = Ui.Box(b, "bpage"); page.style.transformOrigin = new TransformOrigin(0, 0, 0); // What to do, where it is, how it is done, the whole list, and last and small why somebody wants it.
            head = Ui.Text(page, "", "bhead"); title = Ui.Text(page, "", "btitle"); now_ = Ui.Text(page, "", "bnow"); place = Ui.Box(page, "bplace"); plate = Ui.Text(place, "", "bplate"); where = Ui.Text(place, "", "bwhere"); way = Ui.Text(page, "", "bway"); how = Ui.Text(page, "", "bhow"); var middle = Ui.Box(page, "bmiddle"); map = new FactoryMap(474, false); middle.Add(map); var right = Ui.Box(middle, "bright"); photo = Ui.Box(right, "bphoto"); swatch = Ui.Box(right, "bswatch"); list = Ui.Box(page); why = Ui.Text(page, "", "bwhy");
            foot = Ui.Box(b, "bfoot"); clock = Ui.Text(foot, "", "bclock"); pocket = Ui.Text(foot, "", "bpocket"); if (AutoTest.Arg("-mscrew") is { } notes && Directory.Exists(notes)) { diary = Path.Combine(notes, "sheets_" + (AutoTest.Arg("-msname") ?? "one") + ".txt"); written = new HashSet<string>(); }
        }

        Sheet Gather(GameDirector g, PlayerAvatar me)
        {
            var o = g.Order; var s = new Sheet { clock = Clock(g), pocket = Pocket(me) }; step.Clear(); if (o != null) { o.Next(me, step); s.now = step.Text; s.how = step.how; s.where = step.Where; s.way = step.Way; s.pic = step.pic; s.rooms = string.Join(",", step.rooms); }
            if (o == null) { s.head = "THE PLAN FOR TONIGHT"; s.title = ""; s.now = "Finish " + g.Orders.Value + " jobs and get out before 6 AM"; s.how = "To begin, hold " + Keys.Show(Keys.Use) + " at the time clock. Then all doors open."; s.where = "To begin:  time clock, break room"; s.pic = "clock"; s.rooms = "Break"; s.why = "The room of every job is red on the map. The numbers are on the door signs."; foreach (var l in new[] { "Find Merry's eyes and nose. Then the lights come on", "Do " + (g.Orders.Value - 1) + " more jobs, one after another", "Open the big door at the loading dock (9)", "Get everybody into the car", "When Mr. Hush is close: suit on, stand still" }) s.lines.Add(new Line(l, false)); }
            else { int left = g.Orders.Value - g.Current.Value - 1; s.head = o is Arrival ? Crew.Me.Map.job : o == g.last ? "ALL " + g.Orders.Value + " JOBS DONE" : "JOB " + (g.Current.Value + 1) + " OF " + g.Orders.Value + " - " + (left == 0 ? "THEN THE WAY OUT" : left + " MORE, THEN THE WAY OUT"); s.title = o.title; s.why = o.reason; o.Lines(s.lines); if (o is DyeOrder d) s.swatch = d.Swatch; }
            if (g.Power.Value && g.State.Value == Phase.Night) { if (Show.Busy) { Show.Me.Lines(show); s.side.AddRange(show); show.Clear(); } foreach (var q in SideQuest.All) if (q.IsSpawned && q.Active.Value) q.Lines(s.side); } return s;
        }

        void LateUpdate()
        {
            if (settled == false && now != null) Measure(); var g = GameDirector.Instance; var me = PlayerAvatar.Local; if (g == null || me == null || !g.IsSpawned) return;
            // A test night writes down every sheet it comes across, so that all of them can be measured later.
            if (diary != null && Time.frameCount % 10 == 0) { var s = Gather(g, me); if (written.Add(s.Key(false))) File.AppendAllText(diary, s.Key(false) + "\n"); }
            if (!me.OrderUp || proving) return; var fresh = Gather(g, me); map.Set(fresh.rooms.Length > 0 ? fresh.rooms.Split(',') : new string[0], Hooks(), me.transform.position, me.transform.eulerAngles.y); string key = fresh.Key(true); if (key == shown) return; shown = key; Fill(fresh);
        }

        // ---------- how large can it be written ----------

        /// <summary>How many rows a text needs. The typewriter letters are all equally wide, so this is nearly exact.</summary>
        static int Rows(string text, float letter, float wide) { int rows = 1; float x = 0; foreach (var word in text.Split(' ')) { float w = word.Length * letter; if (x > 0 && x + letter + w > wide) { rows++; x = w; } else x += (x > 0 ? letter : 0) + w; } return rows; }
        float Guess(Sheet s, float k)
        {
            float wide = Wide / k, y = 40 + (s.title.Length > 0 ? 44 : 0) + Rows(s.now, 60 * 0.43f, wide) * 62 + 8 + (s.where.Length > 0 ? Rows(s.where, 40 * 0.45f, wide - 90) * 46 + 14 : 0) + (s.way.Length > 0 ? 36 : 0) + (fold < 3 && s.how.Length > 0 ? Rows(s.how, 34 * 0.44f, wide) * 41 + 10 : 0) + 420; if (fold < 2 && s.why.Length > 0) y += Rows(s.why, 26 * 0.6f, wide) * 28 + 14;
            foreach (var l in Folded(s.lines, Most)) y += Rows(l.text, 34 * 0.44f, wide - 50) * 41 + 7; var side = Folded(s.side, fold < 3 ? 99 : 3); if (side.Count > 0) { y += 50; foreach (var l in side) y += Rows(l.text, 28 * 0.44f, wide - 46) * 34 + 6; } return y;
        }
        /// <summary>What is still to do comes first. What is done is crossed off below it, and gets one line when there is little room.</summary>
        List<Line> Folded(List<Line> l, int most)
        {
            if (fold < 1) return l; var open = l.Where(q => !q.done).ToList(); int done = l.Count - open.Count, more = open.Count - most; if (more > 0) { open.RemoveRange(most, more); open.Add(new Line("and " + more + " more", false)); } if (done > 0) open.Add(new Line(done == 1 ? "1 thing done" : done + " things done", true)); return open;
        }

        /// <summary>How many open jobs may stand on the sheet. Only a list far longer than any in the game ever needs this.</summary>
        int Most => fold < 4 ? 99 : Mathf.Max(2, 13 - 2 * (fold - 3)); const int Last = 8;
        public void Fill(Sheet s)
        {
            now = s; var names = s.pocket.GroupBy(q => q).Select(q => q.Count() > 1 ? q.Key + " (" + q.Count() + ")" : q.Key).ToList(); string all = string.Join(", ", names); for (int n = names.Count - 1; n > 0 && Rows("In your pockets: " + all, 31 * 0.6f, Wide) > 3; n--) all = string.Join(", ", names.Take(n)) + " and " + (names.Count - n) + " more";
            clock.Put(s.clock); pocket.Show(names.Count > 0); pocket.Put("In your pockets: " + all); float room = Bottom - Top - 70 - (names.Count > 0 ? Rows(pocket.text, 31 * 0.6f, Wide) * 33 : 0);
            // First guess: large and complete. Then smaller, then with less on it.
            for (fold = 0; ; fold++) { size = 1; while (size > 0.74f && Guess(s, size) * size > room) size -= 0.03f; if (Guess(s, size) * size <= room || fold == 3) break; } while (size > Smallest && Guess(s, size) * size > room) size = Mathf.Max(Smallest, size - 0.02f); while (fold < Last && fold > 2 && Guess(s, size) * size > room) fold++; Draw(); settled = false; wait = Time.frameCount;
        }

        void Draw()
        {
            var s = now; page.style.width = Wide / size; page.style.scale = new Scale(new Vector3(size, size, 1)); head.Put(s.head); title.Put(s.title); title.Show(s.title.Length > 0); now_.Put(s.now); int no = s.rooms.Length > 0 && !s.rooms.Contains(',') ? Map.No(s.rooms) : 0; place.Show(s.where.Length > 0); plate.Show(no > 0); plate.Put(no.ToString()); where.Put(no > 0 ? Map.Get(s.rooms).title : s.rooms.Contains(',') ? "One of:  " + s.where : s.where); way.Put(s.way); way.Show(s.way.Length > 0); how.Put(s.how); how.Show(fold < 3 && s.how.Length > 0); why.Put(s.why); why.Show(fold < 2 && s.why.Length > 0); var tex = s.pic.Length > 0 ? Resources.Load<Texture2D>("Pictures/Things/" + s.pic) : null; photo.Show(tex != null); if (tex != null) photo.style.backgroundImage = tex; if (proving) map.Set(s.rooms.Split(','), new string[0], new Vector3(-17, 0, -5), 90); swatch.Show(s.swatch.HasValue); if (s.swatch.HasValue) swatch.style.backgroundColor = s.swatch.Value; list.Clear();
            void Row(Line l, string more) { var r = Ui.Box(list, "bline" + more); Ui.Box(r, (l.done ? "bbox done" : "bbox") + more); Ui.Text(r, l.text, (l.done ? "btext done" : "btext") + more); }
            foreach (var l in Folded(s.lines, Most)) Row(l, ""); var side = Folded(s.side, fold < 3 ? 99 : 3); if (side.Count == 0) return; Ui.Text(list, "OPTIONAL: YOU DO NOT NEED THESE TO WIN", "bside"); foreach (var l in side) Row(l, " less");
        }

        /// <summary>The guess is checked against what was really drawn, one frame later.</summary>
        void Measure()
        {
            if (Time.frameCount < wait + 2) return; float high = page.layout.height * size, room = foot.layout.yMin - Top - 10; if (float.IsNaN(high) || float.IsNaN(room) || room <= 0) { if (Time.frameCount > wait + 60) { settled = true; Used = 9; } return; }
            Used = high / room; if (Used > 1f && size > Smallest) { size = Mathf.Max(Smallest, size * Mathf.Clamp(Mathf.Sqrt(1f / Used), 0.8f, 0.985f)); Draw(); wait = Time.frameCount; } else if (Used > 1f && fold < Last) { fold++; Draw(); wait = Time.frameCount; } else settled = true;
        }

        // ---------- the test ----------

        bool proving;
        /// <summary>Draws every sheet the test nights wrote down, and each of them once more with the longest pockets and the longest list on the side that anybody ever had.</summary>
        public IEnumerator Prove(string[] files, string dir, Action<string> log)
        {
            proving = true; doc.rootVisualElement.style.display = DisplayStyle.Flex; var all = files.SelectMany(File.ReadAllLines).Distinct().Where(q => q.Split('\t').Length == 14).Select(Sheet.Read).ToList(); if (all.Count == 0) { log("SHEET nothing to look at"); yield break; } var pockets = all.OrderByDescending(q => string.Join(", ", q.pocket).Length).First().pocket; var sides = all.OrderByDescending(q => q.side.Sum(l => l.text.Length + 20)).First().side; int bad = 0, count = 0; var hard = new List<(float size, Sheet s, string how, float small)>();
            foreach (bool full in new[] { false, true }) foreach (var s in full ? all.GroupBy(q => q.title).SelectMany(q => q.OrderByDescending(l => l.lines.Sum(t => t.text.Length + 20)).Take(3)).ToList() : all)
            {
                if (full) { s.pocket = pockets; s.side = sides; } Fill(s); while (!settled) yield return null; count++; bool over = Used > 1.001f || !string.IsNullOrEmpty(Wider()); if (over) { bad++; log("SHEET TOO MUCH " + Used.ToString("0.000") + " size " + size.ToString("0.00") + " fold " + fold + " " + s.title + " " + Wider()); } hard.Add((size - fold, s, full ? "full" : "real", size));
            }
            log("SHEET " + count + " sheets, too full " + bad + ", smallest writing " + hard.Min(q => q.small).ToString("0.00") + ", folded " + hard.Count(q => q.size < 0.45f)); int n = 0; var picks = hard.Where(q => q.how == "real").OrderBy(q => q.size).Take(3).Concat(hard.Where(q => q.how == "full").OrderBy(q => q.size).Take(3)).Concat(hard.Where(q => q.how == "real").OrderByDescending(q => q.size).Take(1)).ToList();
            foreach (var q in picks) { Fill(q.s); while (!settled) yield return null; yield return null; yield return new WaitForEndOfFrame(); var t = new Texture2D(Page.width, Page.height, TextureFormat.RGBA32, false); RenderTexture.active = Page; t.ReadPixels(new Rect(0, 0, Page.width, Page.height), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, "sheet" + n++ + ".jpg"), t.EncodeToJPG(90)); Destroy(t); log("SHEET picture " + (n - 1) + ": " + q.how + ", " + q.s.title + ", size " + size.ToString("0.00") + ", fold " + fold); } proving = false;
        }
        /// <summary>Any text that is wider than the paper, or that lies on another one.</summary>
        string Wider() { string s = ""; var texts = page.Query<Label>().ToList().Where(q => q.resolvedStyle.display != DisplayStyle.None && q.text.Length > 0 && q.layout.width > 0 && q.GetFirstAncestorOfType<FactoryMap>() == null).ToList(); foreach (var q in texts) if (q.worldBound.xMax > 740 - 30) s += "[wide: " + q.text + "] "; for (int i = 0; i + 1 < texts.Count; i++) if (texts[i].worldBound.yMax > texts[i + 1].worldBound.yMin + 1.5f && texts[i].worldBound.xMax > texts[i + 1].worldBound.xMin + 1.5f) s += "[on each other: " + texts[i].text + " / " + texts[i + 1].text + "] "; return s; }

        /// <summary>The rooms where a friend hangs on a hook, for the map.</summary>
        public static IEnumerable<string> Hooks() { foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Hook && Map.At(p.transform.position + Vector3.up) is { } r) yield return r.name; }
        public static string Clock(GameDirector g) { int m = Mathf.FloorToInt(g.Hour * 60f); int h = m / 60; return (h == 0 ? 12 : h) + ":" + (m % 60 / 10 * 10).ToString("00") + " AM"; }
        static List<string> Pocket(PlayerAvatar me) { var l = new List<string>(); foreach (var i in Item.All) if (!i.big && i.Holder.Value == me.NetworkObjectId) l.Add(i.title); return l; }
    }
}
