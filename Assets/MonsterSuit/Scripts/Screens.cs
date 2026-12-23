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
        UIDocument doc; VisualElement root, main, friends, how, credits, pause, load, end, score; SettingsView settings; HudView hud; Label message, message2, loadText, loadTip, endSmall, endBig, endWhy, address; VisualElement loadFill; Button again; readonly Stack<VisualElement> open = new Stack<VisualElement>(); bool inGame, ended; float cursorIdle; TextField ip;
        static readonly string[] loadTips = { "Mr. Hush never runs unless he sees you move.", "Noise carries. The sewing machine, the bellows and the big door can be heard everywhere.", "Lockers are safe, unless he saw you climb in.", "In your suit you can hang between the empty suits on a free hook. Hardly anyone looks there.", "Empty suits scream when they see a face. Yours looks better covered.", "The breakers trip when the sum is wrong. Do the math first." };

        void Awake()
        {
            Instance = this; doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = Resources.Load<PanelSettings>("Panel"); root = doc.rootVisualElement; root.styleSheets.Add(Resources.Load<StyleSheet>("Style")); Ui.Classes(root, "root"); root.style.flexGrow = 1; root.pickingMode = PickingMode.Ignore; hud = new HudView(root); DontDestroyOnLoad(new GameObject("Clipboard page").AddComponent<BoardView>().gameObject);
            Main(); Friends(); How(); Credits(); Pause(); settings = new SettingsView(root, Back); End(); Loading(); Session.Changed += Refresh; Refresh();
        }
        void OnDestroy() { Session.Changed -= Refresh; hud.Close(); }

        // ---------- building ----------

        VisualElement Page(string classes) { var p = Ui.Box(root, "all " + classes, PickingMode.Position); p.Show(false); return p; }
        void Main()
        {
            main = Page(""); main.pickingMode = PickingMode.Ignore; var c = Ui.Box(main, "menucol"); Ui.Box(c, "logo"); Ui.Item(c, "Play alone", () => Session.Host(true)); Ui.Item(c, "Play with friends", () => Open(friends)); Ui.Item(c, "How a night works", () => Open(how)); Ui.Item(c, "Settings", () => { settings.Open(0); Open(settings.Root); settings.Focus(); }); Ui.Item(c, "Credits", () => Open(credits)); Ui.Item(c, "Quit", Quit); message = Ui.Text(c, "", "message"); Ui.Text(main, "For one to four players. Best with headphones.", "menufoot");
        }
        void Friends()
        {
            friends = Page("page"); var h = Ui.Box(friends, "pagehead"); Ui.Text(h, "Play with friends", "h1"); var s = Ui.Box(friends, "split"); var a = Ui.Box(s); a.style.width = 760; Ui.Text(a, "Open a night", "h2"); Ui.Text(a, "Up to three friends can join. They need to be in the same home network as you, or in a shared one such as Radmin or Hamachi.", "para").style.marginBottom = 20; Ui.Text(a, "Friends type in this address", "dim"); address = Ui.Text(a, "", "h1"); address.style.marginBottom = 18; var r = Ui.Box(a, "row"); Ui.Small(r, "Open the night", () => Session.Host(false), true); Ui.Small(r, "Copy the address", () => GUIUtility.systemCopyBuffer = Session.Address);
            var b = Ui.Box(s, "side"); b.style.paddingTop = 0; Ui.Text(b, "Join a night", "h2"); Ui.Text(b, "Ask your friend for the address.", "para").style.marginBottom = 20; ip = new TextField { value = PlayerPrefs.GetString("address", "") }; Ui.Classes(ip, "field"); ip.textEdition.placeholder = "192.168.1.20"; b.Add(ip); var q = Ui.Box(b, "row"); q.style.marginTop = 18; Ui.Small(q, "Join", Join, true); ip.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) Join(); }, TrickleDown.TrickleDown); message2 = Ui.Text(b, "", "message"); var f = Ui.Box(friends, "foot"); Ui.Small(f, "Back", Back);
        }
        void Join() { PlayerPrefs.SetString("address", ip.value); Session.Join(ip.value); }

        void How()
        {
            how = Page("page"); var h = Ui.Box(how, "pagehead"); Ui.Text(h, "How a night works", "h1"); Ui.Text(how, "Your crew takes jobs in places that nobody else wants to enter. Tonight it is a costume factory. Finish the work orders and get back to the car before six in the morning.", "para"); var c = Ui.Box(how, "cards");
            void Card(int n, string t, string s) { var k = Ui.Box(c, "card"); var p = Ui.Box(k, "cardpic"); var tex = Resources.Load<Texture2D>("Pictures/How" + n); if (tex != null) p.style.backgroundImage = tex; var b = Ui.Box(k, "cardtext"); Ui.Text(b, n.ToString(), "cardnum"); Ui.Text(b, t, "h2"); Ui.Text(b, s, "para"); }
            Card(1, "Work", "Hold up your order to see what to do and where. First comes the power, then three more orders. They change every night."); Card(2, "Listen", "Work makes noise, and Mr. Hush hears it. When the lights shiver, he is close."); Card(3, "Wear the suit", "He leaves suits alone, as long as they stand still. You have a minute of air, and you cannot work in it."); Card(4, "Get out", "Caught means hanging in the fitting room. Tear loose twice, but not a third time. Start the big door at the dock, and run."); var f = Ui.Box(how, "foot"); Ui.Small(f, "Back", Back);
        }
        void Credits()
        {
            credits = Page("page"); var h = Ui.Box(credits, "pagehead"); Ui.Text(h, "Credits", "h1"); var s = new ScrollView { horizontalScrollerVisibility = ScrollerVisibility.Hidden, mouseWheelScrollSize = 260 }; s.style.flexGrow = 1; credits.Add(s); var t = Resources.Load<TextAsset>("Credits"); var l = Ui.Text(s, t != null ? t.text : "", "para"); l.style.maxWidth = 1300; var f = Ui.Box(credits, "foot"); Ui.Small(f, "Back", Back);
        }
        void Pause()
        {
            pause = Page(""); pause.style.backgroundColor = new Color(0.03f, 0.027f, 0.024f, 0.8f); var c = Ui.Box(pause, "menucol"); Ui.Text(c, "Paused", "h1").name = "head"; Ui.Text(c, "", "para").name = "note"; Ui.Item(c, "Go on", Back); Ui.Item(c, "How a night works", () => Open(how)); Ui.Item(c, "Settings", () => { settings.Open(0); Open(settings.Root); settings.Focus(); }); Ui.Item(c, "Leave the night", () => { Shut(); Session.Leave(); }); Ui.Item(c, "Quit to the desktop", Quit);
        }
        void Loading() { load = Page("black center"); loadText = Ui.Text(load, "", "h2"); var b = Ui.Box(load, "barback"); b.style.width = 520; b.style.marginTop = 26; b.style.marginBottom = 40; loadFill = Ui.Box(b, "barfill"); loadTip = Ui.Text(load, "", "para"); }
        void End()
        {
            end = Page("end"); endSmall = Ui.Text(end, "", "callsmall"); endBig = Ui.Text(end, "", "callbig"); endWhy = Ui.Text(end, "", "callwhy"); score = Ui.Box(end, "score"); var r = Ui.Box(end, "row"); r.style.marginTop = 34; again = Ui.Small(r, "Another night", () => GameDirector.Instance.ServerAgain(), true); Ui.Small(r, "Main menu", Session.Leave);
        }

        static void Quit() { Options.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------- opening and closing ----------

        void Open(VisualElement p) { if (open.Count > 0) open.Peek().Show(false); else if (!inGame) main.Show(false); open.Push(p); p.Show(true); if (p == friends) address.Put(Session.Address); p.schedule.Execute(() => { if (p != settings.Root) First(p); }).ExecuteLater(30); }
        static void First(VisualElement p) { p.Query<Button>().Where(b => b.enabledInHierarchy).First()?.Focus(); }
        void Back() { if (open.Count == 0) return; Sfx.Here("ui_back", 0.6f); open.Pop().Show(false); if (open.Count > 0) { open.Peek().Show(true); First(open.Peek()); } else if (!inGame) { main.Show(true); First(main); } Message(); }
        void Shut() { while (open.Count > 0) open.Pop().Show(false); }
        void Message() { message.Put(Session.Message); message2.Put(Session.Message); }

        void Refresh()
        {
            bool was = inGame; inGame = PlayerAvatar.Local != null && !Session.Busy; load.Show(Session.Busy); if (Session.Busy) { loadText.Put(Session.Loaded > 0 || Session.Alone ? "The Costume Works" : "Connecting"); if (!loading) loadTip.Put(loadTips[Random.Range(0, loadTips.Length)]); } loading = Session.Busy; Message();
            if (inGame && !was) { Shut(); hud.Fresh(); ended = false; } bool menu = !inGame && !Session.Busy && GameDirector.Instance == null; if (menu && open.Count == 0) { main.Show(true); First(main); } else if (!menu) { main.Show(false); if (Session.Busy) Shut(); } if (!inGame) { end.Show(false); ended = false; }
        }
        bool loading;

        void Update()
        {
            if (inGame && PlayerAvatar.Local == null || !inGame && PlayerAvatar.Local != null && !Session.Busy) Refresh(); if (load.style.display == DisplayStyle.Flex) loadFill.style.width = Length.Percent(Mathf.Max(4, Session.Loaded * 100)); bool top = open.Count > 0; bool back = Keys.Pause.WasPressedThisFrame() || top && Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
            if (back && !settings.Waiting && !Session.Busy) { if (top) Back(); else if (inGame && !ended) { bool alone = Session.Alone; pause.Q<Label>("head").Put(alone ? "Paused" : "Menu"); pause.Q<Label>("note").Put(alone ? "" : "The night goes on while you are here."); Open(pause); } } if (top && open.Peek() == settings.Root) { settings.Tick(); var p = Gamepad.current; if (p != null && !settings.Waiting) { if (p.rightShoulder.wasPressedThisFrame) settings.Turn(1); if (p.leftShoulder.wasPressedThisFrame) settings.Turn(-1); } }
            var g = GameDirector.Instance; var me = PlayerAvatar.Local; if (inGame && g != null && !ended && (g.State.Value == Phase.Won || g.State.Value == Phase.Lost)) Finish(g, me); if (ended && g != null && g.State.Value == Phase.Lobby) { ended = false; end.Show(false); hud.Fresh(); }
            top = open.Count > 0 || ended; hud.Tick(top); PlayerAvatar.Frozen = top; float want = inGame && Session.Alone && open.Count > 0 ? 0f : 1f; if (Time.timeScale != want) { Time.timeScale = want; AudioListener.pause = want == 0f; } bool free = !inGame || top; if (me != null && me.Bot != null) return; var mode = free || !Application.isFocused ? CursorLockMode.None : CursorLockMode.Locked; if (UnityEngine.Cursor.lockState != mode) UnityEngine.Cursor.lockState = mode; bool see = free && !Keys.Pad; if (UnityEngine.Cursor.visible != see) UnityEngine.Cursor.visible = see;
        }

        void Finish(GameDirector g, PlayerAvatar me)
        {
            ended = true; Shut(); bool won = g.State.Value == Phase.Won, safe = me.State.Value == Fate.Safe; int outside = 0; foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Safe) outside++; int many = PlayerAvatar.Players.Count; endSmall.Put(won ? "JOB ONE IS DONE" : g.Hour >= 6f ? "SIX IN THE MORNING" : "THE SHIFT IS OVER"); endBig.Put(won ? (safe ? "You got out" : "They got out without you") : "You stay"); endWhy.Put(won ? (many > 1 && outside < many ? outside + " of " + many + " made it back to the car. " : "") + "There is an envelope on the dashboard. The next job, already paid. The date on it is eleven years old." : "Hollow & Sons thanks you for your loyalty.");
            score.Clear(); void Row(string a, string b) { var r = Ui.Box(score, "scorerow"); Ui.Text(r, a, "dim"); Ui.Text(r, b); } Row("Orders done", Mathf.Min(g.Current.Value, GameDirector.OrdersPerNight) + " of " + GameDirector.OrdersPerNight); Row(won ? "Out at" : "Lost at", BoardView.Clock(g)); Row("Fooled him", g.Fooled.Value + (g.Fooled.Value == 1 ? " time" : " times")); Row("Moved while he looked", g.Failed.Value + (g.Failed.Value == 1 ? " time" : " times")); Row("Empty suits that screamed", g.Alarms.Value.ToString()); Row("Caught", g.Caught.Value + (g.Caught.Value == 1 ? " time" : " times")); again.Show(g.IsServer); end.Show(true); Sfx.Here(won ? "end_won" : "end_lost"); if (g.IsServer) again.Focus();
        }

        /// <summary>For the automatic pictures.</summary>
        public void ShowForPicture(string page) { Shut(); if (page == "main") { main.Show(true); First(main); } else if (page == "friends") Open(friends); else if (page == "how") Open(how); else if (page == "credits") Open(credits); else if (page == "pause") Open(pause); else if (page.StartsWith("settings")) { settings.Open(int.Parse(page.Substring(8))); Open(settings.Root); settings.Focus(); } else if (page == "none") main.Show(false); }
    }
}
