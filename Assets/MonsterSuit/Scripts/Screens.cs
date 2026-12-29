using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>All screens in one place: main menu, playing with friends, how it works, settings, pause, loading and the end of the night.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Screens : MonoBehaviour
    {
        public static Screens Instance { get; private set; }
        UIDocument doc; VisualElement root, main, alone, how, credits, pause, load, end, gone, goneRows, score; SettingsView settings; HudView hud; Label message, loadText, loadDoing, loadTip, endSmall, endBig, endWhy, endWait, goneSmall, goneBig, goneText; VisualElement loadFill, loadBar; Button again, toRoom, cancel, goBack; RoomView room; CrewList crew; NightCard soloCard; bool friendly; readonly Stack<VisualElement> open = new Stack<VisualElement>(); bool inGame, ended;
        static readonly string[] loadTips = { "Suit on and standing still: Mr. Hush believes you. Suit on and walking: he does not.", "The number on your work order is the number on the door sign.", "Hold up your work order whenever you are lost. It shows a map.", "Mr. Hush never runs unless he sees you move.", "Noise carries. The sewing machine, the bellows and the big door can be heard everywhere.", "Lockers are safe, unless he saw you climb in.", "In your suit you can hang between the empty suits on a free hook. Hardly anyone looks there.", "Empty suits scream when they see a face. Yours looks better covered.", "He sneezes when the sum on his teeth is wrong. Do the math first.", "Nobody has to go on stage. But a good show mends a stitch.", "With a giant head on you have to bend down at every door.", "Foam is slippery. Do not run on it. Fine, run on it.", "The bus has not come since 1961. They still wait." };

        void Awake()
        {
            Instance = this; doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = Resources.Load<PanelSettings>("Panel"); root = doc.rootVisualElement; root.styleSheets.Add(Resources.Load<StyleSheet>("Style")); Ui.Classes(root, "root"); root.style.flexGrow = 1; root.pickingMode = PickingMode.Ignore; hud = new HudView(root); DontDestroyOnLoad(new GameObject("Clipboard page").AddComponent<BoardView>().gameObject);
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) root.style.display = DisplayStyle.None; // test copies without a screen cannot draw text
            Main(); Solo(); room = new RoomView(root, Back, () => { settings.Open(4); Open(settings.Root); settings.Focus(); }); How(); Credits(); Pause(); settings = new SettingsView(root, Back); End(); Gone(); Loading(); Session.Changed += Refresh; Refresh();
        }
        /// <summary>Everything that is written on the screen of the game right now, for the tests.</summary>
        internal string Words() { var s = new System.Text.StringBuilder(); void Go(VisualElement e) { if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.opacity < 0.05f || e.resolvedStyle.visibility == Visibility.Hidden) return; if (e is Label { text: { Length: > 0 } } l) s.Append(l.text).Append(" | "); foreach (var c in e.Children()) Go(c); } Go(hud.Root); return s.ToString().Replace('\n', '/'); }
        void OnDestroy() { Session.Changed -= Refresh; hud.Close(); }

        // ---------- building ----------

        VisualElement Page(string classes) { var p = Ui.Box(root, "all " + classes, PickingMode.Position); p.Show(false); return p; }
        void Main()
        {
            main = Page(""); main.pickingMode = PickingMode.Ignore; var c = Ui.Box(main, "menucol"); Ui.Box(c, "logo"); goBack = Ui.Item(c, "Go back to the night", () => Session.Return()); Ui.Item(c, "Play alone", () => { soloCard.Tick(); Open(alone); }); Ui.Item(c, "Play with friends", () => { friendly = true; Open(room.Find); room.Enter(); }); Ui.Item(c, "How a night works", () => Open(how)); Ui.Item(c, "Settings", () => { settings.Open(0); Open(settings.Root); settings.Focus(); }); Ui.Item(c, "Credits", () => Open(credits)); Ui.Item(c, "Quit", Quit); message = Ui.Text(c, "", "message"); Ui.Text(main, "For one to four players. Best with headphones.", "menufoot");
        }
        void Solo()
        {
            alone = Page("page"); var h = Ui.Box(alone, "pagehead"); Ui.Text(h, "Play alone", "h1"); var s = Ui.Box(alone, "split"); var a = Ui.Box(s); a.style.width = 860; var o = Options.Now; soloCard = new NightCard(a, () => true, () => o.roomMap, m => { o.roomMap = m; Options.Save(); soloCard.Tick(); }, () => (Level)Mathf.Clamp(o.roomLevel, 0, 2), l => { o.roomLevel = (int)l; Options.Save(); soloCard.Tick(); }); var b = Ui.Box(s, "side"); b.style.paddingTop = 0; Ui.Text(b, "Nobody else can come in", "h2"); Ui.Text(b, "The night knows how many you are. Alone you have more time, fewer empty suits walk around, and he stays away longer. You can stop the clock with the pause menu.", "para"); var f = Ui.Box(alone, "foot"); Ui.Small(f, "Back", Back); Ui.Small(f, "Start the night", () => Session.Host(true), true).style.marginRight = 0;
        }
        /// <summary>The host is gone, and with them the night. This page says so in peace instead of throwing you back to the menu.</summary>
        void Gone()
        {
            gone = Page("end"); goneSmall = Ui.Text(gone, "", "callsmall"); goneBig = Ui.Text(gone, "", "callbig"); goneText = Ui.Text(gone, "", "callwhy"); goneRows = Ui.Box(gone, "score"); var r = Ui.Box(gone, "row"); r.style.marginTop = 34; Ui.Small(r, "Main menu", () => { Session.Ending = null; Home(); }, true);
        }

        Button replay;
        void How()
        {
            how = Page("page"); var h = Ui.Box(how, "pagehead"); Ui.Text(h, "How a night works", "h1"); Ui.Text(how, "Your crew takes jobs in places that nobody else wants to enter. Tonight it is a costume factory. Finish all work orders and drive away before six in the morning.", "para"); var c = Ui.Box(how, "cards");
            void Card(int n, string t, string s) { var k = Ui.Box(c, "card"); var p = Ui.Box(k, "cardpic"); var tex = Resources.Load<Texture2D>("Pictures/How" + n); if (tex != null) p.style.backgroundImage = tex; var b = Ui.Box(k, "cardtext"); Ui.Text(b, n.ToString(), "cardnum"); Ui.Text(b, t, "h2"); Ui.Text(b, s, "para"); }
            Card(1, "Do the jobs", "Your work order says what to do now, and where. The numbers are on the door signs. First you repair Merry, the giant head, and he turns on the lights."); Card(2, "Fool Mr. Hush", "He hunts people, not suits. When he is close: suit on, stand still, and he believes you. Move or run out of air, and he knows."); Card(3, "Or hide", "Get into a locker before he sees you, or run out of his sight. A flashing mark in the corner means he is coming."); Card(4, "If he catches you", "You hang in the fitting room, room 5. Break free, that costs one stitch. A friend can cut you down for free. No stitches left: you are out."); Card(5, "Get out", "After the last job, pull the lever at the loading dock, room 9. Hide while the big door opens. Then everybody into the car."); var f = Ui.Box(how, "foot"); Ui.Small(f, "Back", Back); replay = Ui.Small(f, "Show me the first lesson again", () => { Options.Now.Forget(); Options.Save(); replay.text = "The lesson comes on your next night"; });
        }
        void Credits()
        {
            credits = Page("page"); var h = Ui.Box(credits, "pagehead"); Ui.Text(h, "Credits", "h1"); var s = new ScrollView { horizontalScrollerVisibility = ScrollerVisibility.Hidden, mouseWheelScrollSize = 260 }; s.style.flexGrow = 1; credits.Add(s); var t = Resources.Load<TextAsset>("Credits"); var l = Ui.Text(s, t != null ? t.text : "", "para"); l.style.maxWidth = 1300; var f = Ui.Box(credits, "foot"); Ui.Small(f, "Back", Back);
        }
        void Pause()
        {
            pause = Page(""); pause.style.backgroundColor = new Color(0.03f, 0.027f, 0.024f, 0.8f); crewSide = Ui.Box(pause, "crewside"); Ui.Text(crewSide, "The crew", "h2"); crew = new CrewList(crewSide, false); crewCode = Ui.Text(crewSide, "", "dim"); crewCode.style.marginTop = 12; var c = Ui.Box(pause, "menucol"); Ui.Text(c, "Paused", "h1").name = "head"; Ui.Text(c, "", "para").name = "note"; Ui.Item(c, "Go on", Back); Ui.Item(c, "How a night works", () => Open(how)); Ui.Item(c, "Settings", () => { settings.Open(0); Open(settings.Root); settings.Focus(); }); Ui.Item(c, "Leave the night", () => { Shut(); Session.Leave(); }); Ui.Item(c, "Quit to the desktop", Quit);
        }
        void Loading() { load = Page("black center"); loadText = Ui.Text(load, "", "h2"); loadDoing = Ui.Text(load, "", "dim"); loadDoing.style.marginTop = 8; loadDoing.style.minHeight = 30; var b = loadBar = Ui.Box(load, "barback"); b.style.width = 520; b.style.marginTop = 18; b.style.marginBottom = 40; loadFill = Ui.Box(b, "barfill"); loadTip = Ui.Text(load, "", "para"); cancel = Ui.Small(load, "Stop", Session.Cancel); cancel.style.marginTop = 40; }
        void End()
        {
            end = Page("end"); endSmall = Ui.Text(end, "", "callsmall"); endBig = Ui.Text(end, "", "callbig"); endWhy = Ui.Text(end, "", "callwhy"); score = Ui.Box(end, "score"); var r = Ui.Box(end, "row"); r.style.marginTop = 34; again = Ui.Small(r, "Another night", () => GameDirector.Instance.ServerAgain(), true); toRoom = Ui.Small(r, "Back to the room", Session.BackToRoom); Ui.Small(r, "Main menu", Session.Leave); endWait = Ui.Text(end, "", "dim"); endWait.style.marginTop = 20;
        }

        static void Quit() { Options.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------- opening and closing ----------

        void Open(VisualElement p) { if (open.Count > 0) open.Peek().Show(false); else if (!inGame) { main.Show(false); room.Room.Show(false); } open.Push(p); p.Show(true); p.schedule.Execute(() => { if (p != settings.Root) First(p); }).ExecuteLater(30); }
        static void First(VisualElement p) { p.Query<Button>().Where(b => b.enabledInHierarchy).First()?.Focus(); }
        void Back() { if (open.Count == 0) return; Sfx.Here("ui_back", 0.6f); var was = open.Pop(); was.Show(false); if (was == room.Find) friendly = false; Session.Message = ""; if (open.Count > 0) { open.Peek().Show(true); First(open.Peek()); } else if (!inGame) Home(); Message(); }
        /// <summary>The page under all others: the end of a lost night, the room you are in, or the main menu.</summary>
        void Home()
        {
            var e = Session.Ending; bool lost = e != null, inRoom = !lost && Crew.Me.In && !Crew.Me.State.alone && Crew.Me.State.phase == Together.Room; gone.Show(lost); room.Room.Show(inRoom); main.Show(!lost && !inRoom); goBack.Show(Session.Saved != null);
            if (lost) { goneSmall.Put(e.small); goneBig.Put(e.big); goneText.Put(e.text); goneRows.Clear(); foreach (var (a, b) in e.rows) { var r = Ui.Box(goneRows, "scorerow"); Ui.Text(r, a, "dim"); Ui.Text(r, b); } First(gone); } else if (inRoom) { room.Tick(true); room.FirstFocus(); } else if (friendly && Session.Message.Length > 0) { Open(room.Find); room.Enter(); } else First(main);
        }
        VisualElement crewSide; Label crewCode;
        void Shut() { while (open.Count > 0) open.Pop().Show(false); }
        void Message() => message.Put(Session.Message);

        void Refresh()
        {
            bool was = inGame; inGame = PlayerAvatar.Local != null && !Session.Busy; load.Show(Session.Busy); if (Session.Busy) { var s = Session.Step; loadText.Put(s == Step.Loading ? Crew.Me.State.phase == Together.Loading && Crew.Me.Map != null ? Crew.Me.Map.title : Session.Doing : s == Step.Leaving ? "Leaving" : Session.Doing); cancel.Show(s is Step.Opening or Step.Joining or Step.Returning || s == Step.Loading && !Crew.Me.Hosting); loadBar.style.visibility = s == Step.Loading ? Visibility.Visible : Visibility.Hidden; if (!loading) loadTip.Put(loadTips[Random.Range(0, loadTips.Length)]); } loading = Session.Busy; Message();
            if (inGame && !was) { Shut(); hud.Fresh(); ended = false; } bool menu = !inGame && !Session.Busy && GameDirector.Instance == null; if (menu && open.Count == 0) Home(); else if (!menu) { main.Show(false); room.Room.Show(false); gone.Show(false); if (Session.Busy) Shut(); } if (!inGame) { end.Show(false); ended = false; }
        }
        bool loading;

        void Update()
        {
            if (inGame && PlayerAvatar.Local == null || !inGame && PlayerAvatar.Local != null && !Session.Busy) Refresh(); if (load.style.display == DisplayStyle.Flex) { loadFill.style.width = Length.Percent(Mathf.Max(4, Session.Loaded * 100)); loadDoing.Put(Session.Step == Step.Loading ? Session.Doing == loadText.text ? "" : Session.Doing : Session.Step is Step.Joining or Step.Returning ? new string('.', 1 + (int)(Time.unscaledTime * 2) % 3) : ""); } room.Tick(); if (top_ != Crew.Me.State.phase) { top_ = Crew.Me.State.phase; Refresh(); } if (pause.style.display == DisplayStyle.Flex && Time.unscaledTime > crewAt) { crewAt = Time.unscaledTime + 0.2f; bool many = Crew.Me.State.mates.Count > 1; crewSide.Show(many || !Session.Alone); crew.Tick(); crewCode.Put(Session.Alone ? "" : "Room code " + Crew.Me.State.code); } if (ended) endWait.Put(again.style.display == DisplayStyle.Flex ? "" : "The host decides what comes next."); bool top = open.Count > 0; bool back = Keys.Pause.WasPressedThisFrame() || top && Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
            if (back && !settings.Waiting && !Session.Busy) { if (top) Back(); else if (inGame && !ended) { bool alone = Session.Alone; pause.Q<Label>("head").Put(alone ? "Paused" : "Menu"); pause.Q<Label>("note").Put(alone ? "" : "The night goes on while you are here."); Open(pause); } } if (open.Count > 0 && open.Peek() == settings.Root) { settings.Tick(); var p = Gamepad.current; if (p != null && !settings.Waiting) { if (p.rightShoulder.wasPressedThisFrame) settings.Turn(1); if (p.leftShoulder.wasPressedThisFrame) settings.Turn(-1); } }
            var g = GameDirector.Instance; var me = PlayerAvatar.Local; if (inGame && g != null && !ended && (g.State.Value == Phase.Won || g.State.Value == Phase.Lost)) Finish(g, me); if (ended && g != null && g.State.Value == Phase.Lobby) { ended = false; end.Show(false); hud.Fresh(); }
            top = open.Count > 0 || ended; hud.Tick(top); PlayerAvatar.Frozen = top; float want = inGame && Session.Alone && open.Count > 0 ? 0f : 1f; if (Time.timeScale != want) { Time.timeScale = want; AudioListener.pause = want == 0f; } bool free = !inGame || top; if (me != null && me.Bot != null) return; var mode = free || !Application.isFocused ? CursorLockMode.None : CursorLockMode.Locked; if (UnityEngine.Cursor.lockState != mode) UnityEngine.Cursor.lockState = mode; bool see = free && !Keys.Pad; if (UnityEngine.Cursor.visible != see) UnityEngine.Cursor.visible = see;
        }

        Together top_; float crewAt;
        void Finish(GameDirector g, PlayerAvatar me)
        {
            ended = true; Shut(); bool won = g.State.Value == Phase.Won, safe = me.State.Value == Fate.Safe; int outside = 0; foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Safe) outside++; int many = PlayerAvatar.Players.Count; endSmall.Put(won ? Crew.Me.Map.job + " IS DONE" : g.Hour >= 6f ? "SIX IN THE MORNING" : "THE SHIFT IS OVER"); endBig.Put(won ? (safe ? "You got out" : "They got out without you") : "You stay"); endWhy.Put(won ? (many > 1 && outside < many ? outside + " of " + many + " made it back to the car. " : "") + "There is an envelope on the dashboard. The next job, already paid. The date on it is eleven years old." : "Hollow & Sons thanks you for your loyalty.");
            score.Clear(); void Row(string a, string b) { var r = Ui.Box(score, "scorerow"); Ui.Text(r, a, "dim"); Ui.Text(r, b); } Row("Orders done", Mathf.Min(g.Current.Value, g.Orders.Value) + " of " + g.Orders.Value); Row(won ? "Out at" : "Lost at", BoardView.Clock(g)); Row("Fooled him", g.Fooled.Value + (g.Fooled.Value == 1 ? " time" : " times")); Row("Moved while he looked", g.Failed.Value + (g.Failed.Value == 1 ? " time" : " times")); Row("Empty suits that screamed", g.Alarms.Value.ToString()); Row("Caught", g.Caught.Value + (g.Caught.Value == 1 ? " time" : " times")); var best = Awards.Make(); if (best.Count > 0) { var h = Ui.Text(score, "Awards of the night", "dim"); h.style.marginTop = 16; foreach (var (who, what) in best) { Row(who, what); if (who == me.Called) Awards.Keep(what); } Options.Save(); Row("Your collection", Awards.Collection); } again.Show(g.IsServer); toRoom.Show(g.IsServer && !Session.Alone); end.Show(true); Sfx.Here(won ? "end_won" : "end_lost"); if (g.IsServer) again.Focus();
        }

        /// <summary>For the automatic pictures.</summary>
        public void ShowForPicture(string page) { Shut(); if (page == "main") { main.Show(true); First(main); } else if (page == "friends") { Open(room.Find); room.Enter(); } else if (page == "alone") { soloCard.Tick(); Open(alone); } else if (page == "room") Home(); else if (page == "how") Open(how); else if (page == "credits") Open(credits); else if (page == "pause") Open(pause); else if (page.StartsWith("settings")) { settings.Open(int.Parse(page.Substring(8))); Open(settings.Root); settings.Focus(); } else if (page == "none") main.Show(false); }
    }
}
