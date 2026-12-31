import {edit} from './rep.mjs';
edit('Scripts/Session.cs',[[`        // ---------- loading ----------

        void OnScene`,`        /// <summary>All public rooms that fit this game: first the ones at home, then the ones on the internet.</summary>
        public static async Task<(List<RoomCard> rooms, string trouble)> Look()
        {
            var lan = new LanRoute(); var near = lan.List(); var far = new List<RoomCard>(); string trouble = ""; try { far = await new NetRoute().List(); } catch (Exception e) { trouble = Words(e); } var all = await near; all.AddRange(far); all.RemoveAll(c => !c.Fits); return (all, trouble);
        }

        // ---------- loading ----------

        void OnScene`]]);
edit('Scripts/Screens.cs',[
[`VisualElement root, main, friends, how, credits, pause, load, end, score;`,`VisualElement root, main, alone, how, credits, pause, load, end, gone, goneRows, score;`],
[`Label message, message2, loadText, loadTip, endSmall, endBig, endWhy, address; VisualElement loadFill; Button again;`,`Label message, loadText, loadDoing, loadTip, endSmall, endBig, endWhy, endWait, goneSmall, goneBig, goneText; VisualElement loadFill, loadBar; Button again, toRoom, cancel, goBack; RoomView room; CrewList crew; NightCard soloCard; bool friendly;`],
[` float cursorIdle; TextField ip;`,``],
[`Main(); Friends(); How(); Credits(); Pause(); settings = new SettingsView(root, Back); End(); Loading(); Session.Changed += Refresh; Refresh();`,`Main(); Solo(); room = new RoomView(root, Back, () => { settings.Open(4); Open(settings.Root); settings.Focus(); }); How(); Credits(); Pause(); settings = new SettingsView(root, Back); End(); Gone(); Loading(); Session.Changed += Refresh; Refresh();`],
[`Ui.Box(c, "logo"); Ui.Item(c, "Play alone", () => Session.Host(true)); Ui.Item(c, "Play with friends", () => Open(friends));`,`Ui.Box(c, "logo"); goBack = Ui.Item(c, "Go back to the night", () => Session.Return()); Ui.Item(c, "Play alone", () => { soloCard.Tick(); Open(alone); }); Ui.Item(c, "Play with friends", () => { friendly = true; Open(room.Find); room.Enter(); });`],
[`        void Friends()
        {
            friends = Page("page"); var h = Ui.Box(friends, "pagehead"); Ui.Text(h, "Play with friends", "h1"); var s = Ui.Box(friends, "split"); var a = Ui.Box(s); a.style.width = 760; Ui.Text(a, "Open a night", "h2"); Ui.Text(a, "Up to three friends can join. They need to be in the same home network as you, or in a shared one such as Radmin or Hamachi.", "para").style.marginBottom = 20; Ui.Text(a, "Friends type in this address", "dim"); address = Ui.Text(a, "", "h1"); address.style.marginBottom = 18; var r = Ui.Box(a, "row"); Ui.Small(r, "Open the night", () => Session.Host(false), true); Ui.Small(r, "Copy the address", () => GUIUtility.systemCopyBuffer = Session.Address);
            var b = Ui.Box(s, "side"); b.style.paddingTop = 0; Ui.Text(b, "Join a night", "h2"); Ui.Text(b, "Ask your friend for the address.", "para").style.marginBottom = 20; ip = new TextField { value = PlayerPrefs.GetString("address", "") }; Ui.Classes(ip, "field"); ip.textEdition.placeholder = "192.168.1.20"; b.Add(ip); var q = Ui.Box(b, "row"); q.style.marginTop = 18; Ui.Small(q, "Join", Join, true); ip.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) Join(); }, TrickleDown.TrickleDown); message2 = Ui.Text(b, "", "message"); var f = Ui.Box(friends, "foot"); Ui.Small(f, "Back", Back);
        }
        void Join() { PlayerPrefs.SetString("address", ip.value); Session.Join(ip.value); }
`,`        void Solo()
        {
            alone = Page("page"); var h = Ui.Box(alone, "pagehead"); Ui.Text(h, "Play alone", "h1"); var s = Ui.Box(alone, "split"); var a = Ui.Box(s); a.style.width = 860; var o = Options.Now; soloCard = new NightCard(a, () => true, () => o.roomMap, m => { o.roomMap = m; Options.Save(); soloCard.Tick(); }, () => (Level)Mathf.Clamp(o.roomLevel, 0, 2), l => { o.roomLevel = (int)l; Options.Save(); soloCard.Tick(); }); var b = Ui.Box(s, "side"); b.style.paddingTop = 0; Ui.Text(b, "Nobody else can come in", "h2"); Ui.Text(b, "The night knows how many you are. Alone you have more time, fewer empty suits walk around, and he stays away longer. You can stop the clock with the pause menu.", "para"); var f = Ui.Box(alone, "foot"); Ui.Small(f, "Back", Back); Ui.Small(f, "Start the night", () => Session.Host(true), true).style.marginRight = 0;
        }
        /// <summary>The host is gone, and with them the night. This page says so in peace instead of throwing you back to the menu.</summary>
        void Gone()
        {
            gone = Page("end"); goneSmall = Ui.Text(gone, "", "callsmall"); goneBig = Ui.Text(gone, "", "callbig"); goneText = Ui.Text(gone, "", "callwhy"); goneRows = Ui.Box(gone, "score"); var r = Ui.Box(gone, "row"); r.style.marginTop = 34; Ui.Small(r, "Main menu", () => { Session.Ending = null; Home(); }, true);
        }
`],
[`First comes the power, then three more orders. They change every night.`,`First comes the power, then more orders. They change every night.`],
[`Tear loose twice, but not a third time.`,`You can tear loose, but not every time.`],
[`pause = Page(""); pause.style.backgroundColor = new Color(0.03f, 0.027f, 0.024f, 0.8f); var c`,`pause = Page(""); pause.style.backgroundColor = new Color(0.03f, 0.027f, 0.024f, 0.8f); crewSide = Ui.Box(pause, "crewside"); Ui.Text(crewSide, "The crew", "h2"); crew = new CrewList(crewSide, false); crewCode = Ui.Text(crewSide, "", "dim"); crewCode.style.marginTop = 12; var c`],
[`loadText = Ui.Text(load, "", "h2"); var b = Ui.Box(load, "barback"); b.style.width = 520; b.style.marginTop = 26; b.style.marginBottom = 40; loadFill = Ui.Box(b, "barfill"); loadTip = Ui.Text(load, "", "para"); }`,`loadText = Ui.Text(load, "", "h2"); loadDoing = Ui.Text(load, "", "dim"); loadDoing.style.marginTop = 8; loadDoing.style.minHeight = 30; var b = loadBar = Ui.Box(load, "barback"); b.style.width = 520; b.style.marginTop = 18; b.style.marginBottom = 40; loadFill = Ui.Box(b, "barfill"); loadTip = Ui.Text(load, "", "para"); cancel = Ui.Small(load, "Stop", Session.Cancel); cancel.style.marginTop = 40; }`],
[`again = Ui.Small(r, "Another night", () => GameDirector.Instance.ServerAgain(), true); Ui.Small(r, "Main menu", Session.Leave);`,`again = Ui.Small(r, "Another night", () => GameDirector.Instance.ServerAgain(), true); toRoom = Ui.Small(r, "Back to the room", Session.BackToRoom); Ui.Small(r, "Main menu", Session.Leave); endWait = Ui.Text(end, "", "dim"); endWait.style.marginTop = 20;`],
[`else if (!inGame) main.Show(false); open.Push(p); p.Show(true); if (p == friends) address.Put(Session.Address); p.schedule`,`else if (!inGame) { main.Show(false); room.Room.Show(false); } open.Push(p); p.Show(true); p.schedule`],
[`        void Back() { if (open.Count == 0) return; Sfx.Here("ui_back", 0.6f); open.Pop().Show(false); if (open.Count > 0) { open.Peek().Show(true); First(open.Peek()); } else if (!inGame) { main.Show(true); First(main); } Message(); }`,`        void Back() { if (open.Count == 0) return; Sfx.Here("ui_back", 0.6f); var was = open.Pop(); was.Show(false); if (was == room.Find) friendly = false; Session.Message = ""; if (open.Count > 0) { open.Peek().Show(true); First(open.Peek()); } else if (!inGame) Home(); Message(); }
        /// <summary>The page under all others: the end of a lost night, the room you are in, or the main menu.</summary>
        void Home()
        {
            var e = Session.Ending; bool lost = e != null, inRoom = !lost && Crew.Me.In && !Crew.Me.State.alone && Crew.Me.State.phase == Together.Room; gone.Show(lost); room.Room.Show(inRoom); main.Show(!lost && !inRoom); goBack.Show(Session.Saved != null);
            if (lost) { goneSmall.Put(e.small); goneBig.Put(e.big); goneText.Put(e.text); goneRows.Clear(); foreach (var (a, b) in e.rows) { var r = Ui.Box(goneRows, "scorerow"); Ui.Text(r, a, "dim"); Ui.Text(r, b); } First(gone); } else if (inRoom) { room.Tick(true); room.FirstFocus(); } else if (friendly && Session.Message.Length > 0) { Open(room.Find); room.Enter(); } else First(main);
        }
        VisualElement crewSide; Label crewCode;`],
[`void Message() { message.Put(Session.Message); message2.Put(Session.Message); }`,`void Message() => message.Put(Session.Message);`],
[`if (Session.Busy) { loadText.Put(Session.Loaded > 0 || Session.Alone ? "The Costume Works" : "Connecting"); if (!loading) loadTip.Put(loadTips[Random.Range(0, loadTips.Length)]); } loading = Session.Busy; Message();`,`if (Session.Busy) { var s = Session.Step; loadText.Put(s == Step.Loading ? Crew.Me.State.phase == Together.Loading && Crew.Me.Map != null ? Crew.Me.Map.title : Session.Doing : s == Step.Leaving ? "Leaving" : Session.Doing); cancel.Show(s is Step.Opening or Step.Joining or Step.Returning || s == Step.Loading && !Crew.Me.Hosting); loadBar.style.visibility = s == Step.Loading ? Visibility.Visible : Visibility.Hidden; if (!loading) loadTip.Put(loadTips[Random.Range(0, loadTips.Length)]); } loading = Session.Busy; Message();`],
[`if (menu && open.Count == 0) { main.Show(true); First(main); } else if (!menu) { main.Show(false); if (Session.Busy) Shut(); }`,`if (menu && open.Count == 0) Home(); else if (!menu) { main.Show(false); room.Room.Show(false); gone.Show(false); if (Session.Busy) Shut(); }`],
[`loadFill.style.width = Length.Percent(Mathf.Max(4, Session.Loaded * 100)); bool top`,`{ loadFill.style.width = Length.Percent(Mathf.Max(4, Session.Loaded * 100)); loadDoing.Put(Session.Step == Step.Loading ? Session.Doing == loadText.text ? "" : Session.Doing : Session.Step is Step.Joining or Step.Returning ? new string('.', 1 + (int)(Time.unscaledTime * 2) % 3) : ""); } room.Tick(); if (top_ != Crew.Me.State.phase) { top_ = Crew.Me.State.phase; Refresh(); } if (pause.style.display == DisplayStyle.Flex && Time.unscaledTime > crewAt) { crewAt = Time.unscaledTime + 0.2f; bool many = Crew.Me.State.mates.Count > 1; crewSide.Show(many || !Session.Alone); crew.Tick(); crewCode.Put(Session.Alone ? "" : "Room code " + Crew.Me.State.code); } if (ended) endWait.Put(again.style.display == DisplayStyle.Flex ? "" : "The host decides what comes next."); bool top`],
[`        void Finish(GameDirector g`,`        Together top_; float crewAt;
        void Finish(GameDirector g`],
[`endSmall.Put(won ? "JOB ONE IS DONE" :`,`endSmall.Put(won ? Crew.Me.Map.job + " IS DONE" :`],
[`Mathf.Min(g.Current.Value, GameDirector.OrdersPerNight) + " of " + GameDirector.OrdersPerNight)`,`Mathf.Min(g.Current.Value, g.Orders.Value) + " of " + g.Orders.Value)`],
[`again.Show(g.IsServer); end.Show(true);`,`again.Show(g.IsServer); toRoom.Show(g.IsServer && !Session.Alone); end.Show(true);`],
[`else if (page == "friends") Open(friends);`,`else if (page == "friends") { Open(room.Find); room.Enter(); } else if (page == "alone") { soloCard.Tick(); Open(alone); } else if (page == "room") Home();`],
]);
edit('Resources/Style.uss',[[`/* ---- how it works ---- */`,`/* ---- playing with friends ---- */
.crew { flex-shrink: 0; }
.seat { flex-direction: row; align-items: center; height: 96px; margin-bottom: 10px; padding: 0 18px 0 0; background-color: rgba(233, 226, 210, 0.06); }
.seat.empty { background-color: rgba(233, 226, 210, 0.02); }
.seatbar { width: 8px; height: 96px; margin-right: 22px; }
.seat.empty .seattext { margin-left: 30px; }
.seattext { flex-grow: 1; flex-shrink: 1; }
.seatname { font-size: 34px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }
.seatstate { font-size: 23px; color: var(--dim); }
.seatstate.good { color: #a5cf86; }
.seatstate.red { color: #f0705c; }
.seatping { width: 92px; -unity-text-align: middle-right; font-size: 23px; color: var(--dim); }
.seatbtn { height: 44px; font-size: 23px; padding: 0 16px; margin: 0 8px 0 0; }
.tiny { width: 48px; padding: 0; font-size: 30px; }
.speaks { width: 12px; height: 12px; border-radius: 6px; margin: 4px 12px 0 12px; background-color: #a5cf86; opacity: 0; }
.crewside { position: absolute; right: 110px; top: 150px; width: 860px; }
.pick { flex-direction: row; align-items: center; height: 54px; border-bottom-width: 1px; border-color: rgba(233, 226, 210, 0.09); }
.pickname { flex-grow: 1; font-size: 26px; color: var(--dim); }
.pickval { width: 270px; -unity-text-align: middle-center; font-size: 27px; }
.pick .arrow:focus { color: var(--bone); background-color: rgba(233, 226, 210, 0.18); }
.pickhelp { font-size: 22px; color: var(--dim); margin-top: 8px; min-height: 56px; }
.mappic { height: 240px; flex-shrink: 1; margin-bottom: 12px; justify-content: flex-end; -unity-background-scale-mode: scale-and-crop; background-color: #15120f; }
.maptitle { font-size: 48px; padding: 6px 20px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); text-shadow: 0 2px 10px black; background-color: rgba(9, 8, 7, 0.5); }
.codebox { align-items: flex-end; }
.code { font-size: 72px; letter-spacing: 10px; -unity-font-definition: resource("Fonts/CourierPrime-Bold"); margin-bottom: -8px; }
.chip { width: 34px; height: 34px; margin: 0 6px 0 0; padding: 0; border-width: 3px; border-color: rgba(0, 0, 0, 0); border-radius: 17px; }
.chip:hover, .chip:focus { border-color: rgba(233, 226, 210, 0.6); }
.chip.on { border-color: white; width: 42px; height: 42px; border-radius: 21px; }
.found { flex-direction: row; align-items: center; height: 88px; padding: 0 0 0 20px; margin-bottom: 8px; background-color: rgba(233, 226, 210, 0.06); }
.found .small { margin-left: 20px; }
.mymic { font-size: 21px; color: var(--dim); margin-top: 4px; text-shadow: 0 1px 5px rgba(0, 0, 0, 0.9); }
.weak { position: absolute; left: 0; right: 0; top: 40px; -unity-text-align: upper-center; font-size: 28px; color: #ff9a86; text-shadow: 0 2px 6px black; }

/* ---- how it works ---- */`]]);
