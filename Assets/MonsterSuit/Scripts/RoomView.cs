using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>Who is in the crew, how good their line is, and what you can do about them. The same list is in the room and in the pause menu.</summary>
    public class CrewList
    {
        class Seat { public VisualElement row, bar, speaks, buttons; public Label name, state, ping; public Signal line; public Button mute, block, kick, left, right; public int number = -1; public float sure; public Button asked; }
        readonly Seat[] seats = new Seat[4]; readonly bool empty; static Crew C => Crew.Me;

        /// <summary>With empty seats it also shows how many can still come.</summary>
        public CrewList(VisualElement parent, bool empty)
        {
            this.empty = empty; var box = Ui.Box(parent, "crew"); for (int i = 0; i < 4; i++)
            {
                var s = seats[i] = new Seat(); s.row = Ui.Box(box, "seat"); s.bar = Ui.Box(s.row, "seatbar"); var t = Ui.Box(s.row, "seattext"); var top = Ui.Box(t, "row"); s.name = Ui.Text(top, "", "seatname"); s.speaks = Ui.Box(top, "speaks"); s.state = Ui.Text(t, "", "seatstate"); s.left = Small(s.row, "‹", () => Paint(-1)); s.right = Small(s.row, "›", () => Paint(1)); s.left.AddToClassList("tiny"); s.right.AddToClassList("tiny"); s.buttons = Ui.Box(s.row, "row");
                s.mute = Small(s.buttons, "Mute", () => { Voice.Me.Mute(s.number, !Voice.Me.Muted(s.number)); Tick(); }); s.block = Small(s.buttons, "Block", () => { if (!Sure(s, s.block)) return; var m = C.Of(s.number); if (m == null) return; Card.Block(m, !Card.Blocked(m.id)); if (C.Hosting && Card.Blocked(m.id)) C.Kick(m.number); Tick(); }); s.kick = Small(s.buttons, "Remove", () => { if (Sure(s, s.kick)) C.Kick(s.number); }); s.ping = Ui.Text(s.row, "", "seatping"); s.line = new Signal(); s.row.Add(s.line);
            }
        }
        static Button Small(VisualElement p, string text, Action click) { var b = Ui.Small(p, text, click); b.AddToClassList("seatbtn"); return b; }
        /// <summary>The first click only asks.</summary>
        static bool Sure(Seat s, Button b) { if (s.asked == b && Time.unscaledTime < s.sure) { s.asked = null; return true; } s.asked = b; s.sure = Time.unscaledTime + 3f; b.text = "Sure?"; return false; }
        static void Paint(int by) { var m = C.Mine; if (m == null) return; int c = m.color; for (int i = 0; i < 8; i++) { c = (c + by + 8) % 8; bool taken = false; foreach (var q in C.State.mates) if (q != m && q.color == c) taken = true; if (!taken) break; } Options.Now.color = c; Options.Save(); C.Paint(c); }

        public void Tick()
        {
            var all = C.State.mates; bool room = C.State.phase == Together.Room; for (int i = 0; i < 4; i++)
            {
                var s = seats[i]; var m = i < all.Count ? all[i] : null; s.row.Show(m != null || empty && i < C.State.cap); s.row.EnableInClassList("empty", m == null); s.number = m != null ? m.number : -1; bool me = m != null && m.number == C.MyNumber; foreach (var e in new VisualElement[] { s.bar, s.line, s.ping }) e.Show(m != null); s.left.Show(me && room); s.right.Show(me && room); s.buttons.Show(m != null && !me); if (m == null) { s.name.Put("Free place"); s.name.style.color = new Color(0.91f, 0.89f, 0.82f, 0.3f); s.state.Put(""); s.speaks.style.opacity = 0; continue; }
                var col = Crew.Colors[Mathf.Clamp(m.color, 0, 7)]; s.bar.style.backgroundColor = col; s.name.style.color = col; s.name.Put(m.Called + (me ? " (you)" : "")); s.speaks.style.opacity = Voice.Me.Hears(m.number) ? 1f : 0f; bool bad = m.line == 0 && m.stay != Stay.Gone && m.stay != Stay.Coming;
                s.state.Put(m.stay == Stay.Gone ? "Dropped out. The place is kept." : m.stay == Stay.Coming ? "Coming in" : bad ? "Connection problems" : m.stay == Stay.Loading ? "Loading" : room ? m.host ? "Host" : m.ready ? "Ready" : "Not ready" : m.host ? "Host" : ""); s.state.EnableInClassList("red", bad || m.stay == Stay.Gone); s.state.EnableInClassList("good", room && m.ready && !bad); s.line.Set(m.stay == Stay.Gone ? 0 : m.line, !m.host); s.ping.Put(m.host || m.stay == Stay.Gone || m.stay == Stay.Coming ? "" : m.ping + " ms"); s.ping.Show(!m.host);
                if (s.asked != null && Time.unscaledTime > s.sure) s.asked = null; if (s.asked != s.mute) s.mute.text = Voice.Me.Muted(m.number) ? "Unmute" : "Mute"; if (s.asked != s.block) s.block.text = Card.Blocked(m.id) ? "Unblock" : "Block"; s.kick.Show(C.Hosting && !me); if (s.asked != s.kick) s.kick.text = "Remove";
            }
        }
    }

    /// <summary>A map with its picture, and what the night is going to be like.</summary>
    public class NightCard
    {
        readonly VisualElement pic; readonly Label title, about, levelText; readonly Line map, level; readonly Func<bool> may; readonly Func<string> getMap; readonly Func<Level> getLevel;
        /// <summary>One thing to choose: a name, an arrow to each side, and the value between them. Without the right to change it only the value is there.</summary>
        public class Line
        {
            public readonly VisualElement row; readonly Label value; readonly Button left, right; readonly Func<string> show;
            public Line(VisualElement parent, string name, Func<string> show, Action<int> step)
            {
                this.show = show; row = Ui.Box(parent, "pick"); Ui.Text(row, name, "pickname"); Button A(string s, int d) { var b = new Button(() => { step(d); Sfx.Here("ui_move", 0.6f); }) { text = s }; b.RemoveFromClassList("unity-button"); Ui.Classes(b, "arrow"); row.Add(b); return b; } left = A("‹", -1); value = Ui.Text(row, "", "pickval"); right = A("›", 1);
            }
            public void Tick(bool may) { value.Put(show()); left.style.visibility = right.style.visibility = may ? Visibility.Visible : Visibility.Hidden; }
        }

        public NightCard(VisualElement parent, Func<bool> may, Func<string> getMap, Action<string> setMap, Func<Level> getLevel, Action<Level> setLevel)
        {
            this.may = may; this.getMap = getMap; this.getLevel = getLevel; pic = Ui.Box(parent, "mappic"); title = Ui.Text(pic, "", "maptitle"); about = Ui.Text(parent, "", "para"); about.style.marginBottom = 12; map = new Line(parent, "Map", () => Maps.Get(getMap()).title, d => setMap(Maps.Next(getMap(), d).id)); level = new Line(parent, "Difficulty", () => Rules.Name(getLevel()), d => setLevel((Level)(((int)getLevel() + d + 3) % 3))); levelText = Ui.Text(parent, "", "pickhelp");
        }
        public void Tick() { var c = Maps.Get(getMap()); pic.style.backgroundImage = c.picture; title.Put(c.title); about.Put(c.about); map.Tick(may() && Maps.All.Length > 1); level.Tick(may()); levelText.Put((!Options.Now.taught && getLevel() != Level.Calm ? "First time here? Choose Easy.  " : "") + Rules.About(getLevel())); }
    }

    /// <summary>Everything before a night with friends: opening a room, finding one, and the room itself.</summary>
    public class RoomView
    {
        public readonly VisualElement Find, Room; readonly TextField code, name; readonly Label message, listText, roomHead, codeText, hint, say, copied; readonly VisualElement rooms, chips, hostSide; readonly CrewList crew; readonly NightCard card; readonly NightCard.Line cap, open, late, ears; readonly Button ready, look; readonly List<VisualElement> colors = new List<VisualElement>(); bool looking; float copiedUntil, next; int openKind, wayKind;
        static OptionData O => Options.Now; static Crew C => Crew.Me; static RoomState S => Crew.Me.State;

        public RoomView(VisualElement parent, Action back, Action settings)
        {
            // ---------- opening and joining ----------
            Find = Ui.Box(parent, "all page", PickingMode.Position); Find.Show(false); var h = Ui.Box(Find, "pagehead"); Ui.Text(h, "Play with friends", "h1"); var s = Ui.Box(Find, "split"); var a = Ui.Box(s); a.style.width = 700; a.style.flexShrink = 0;
            Ui.Text(a, "This is you", "h2 overfield"); var n = Ui.Box(a, "row"); name = new TextField { value = O.name, maxLength = 14 }; Ui.Classes(name, "field"); name.style.width = 330; name.textEdition.placeholder = "Your name"; n.Add(name); Voice.Watch(name); name.RegisterValueChangedCallback(e => { O.name = e.newValue; Options.Save(); }); name.RegisterCallback<FocusOutEvent>(_ => { string c = Names.Clean(name.value); if (c != name.value) name.value = c; });
            chips = Ui.Box(n, "row"); chips.style.marginLeft = 20; for (int i = 0; i < 8; i++) { int k = i; var b = new Button(() => { O.color = k; Options.Save(); Sfx.Here("ui_press", 0.5f); Chips(); }) { tooltip = Crew.ColorNames[i] }; b.RemoveFromClassList("unity-button"); Ui.Classes(b, "chip"); b.style.backgroundColor = Crew.Colors[i]; chips.Add(b); colors.Add(b); }
            var t = Ui.Text(a, "Open a room", "h2"); t.style.marginTop = 34; var who = new NightCard.Line(a, "Who can find it", () => openKind == 0 ? "Only with the code" : "Everybody", d => openKind = 1 - openKind); var way = new NightCard.Line(a, "Connection", () => wayKind == 0 ? "Internet" : "Home network only", d => wayKind = 1 - wayKind); lines = new[] { who, way }; hint = Ui.Text(a, "", "pickhelp"); hint.style.height = 96; var r = Ui.Box(a, "row"); r.style.marginTop = 12; Ui.Small(r, "Open the room", Open, true);
            var q = Ui.Box(s, "side"); q.style.paddingTop = 0; Ui.Text(q, "Join a room", "h2 overfield"); var j = Ui.Box(q, "row"); code = new TextField(); Ui.Classes(code, "field"); code.style.width = 380; code.textEdition.placeholder = "Code or invitation"; j.Add(code); Voice.Watch(code); code.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode is KeyCode.Return or KeyCode.KeypadEnter) Join(code.value); }, TrickleDown.TrickleDown); var jb = Ui.Small(j, "Join", () => Join(code.value), true); jb.style.marginLeft = 14; Ui.Small(j, "Paste", () => { code.value = (GUIUtility.systemCopyBuffer ?? "").Trim(); Join(code.value); }); message = Ui.Text(q, "", "message"); message.style.maxWidth = 760; message.style.minHeight = 34;
            var l = Ui.Box(q, "row"); l.style.justifyContent = Justify.SpaceBetween; l.style.marginTop = 22; Ui.Text(l, "Public rooms", "h2"); look = Ui.Small(l, "Look for rooms", Look); listText = Ui.Text(q, "Rooms that are open to everybody, on the internet and in your home network.", "para"); var sc = new ScrollView { horizontalScrollerVisibility = ScrollerVisibility.Hidden, mouseWheelScrollSize = 200 }; sc.style.flexGrow = 1; q.Add(sc); rooms = sc; var f = Ui.Box(Find, "foot"); Ui.Small(f, "Back", back); Ui.Text(f, "No account and no open ports needed. Only you and your friends know the code.", "dim");

            // ---------- the room ----------
            Room = Ui.Box(parent, "all page", PickingMode.Position); Room.Show(false); h = Ui.Box(Room, "pagehead"); roomHead = Ui.Text(h, "", "h1"); var cs = Ui.Box(h, "codebox"); Ui.Text(cs, "ROOM CODE", "section").style.marginTop = 0; codeText = Ui.Text(cs, "", "code"); s = Ui.Box(Room, "split"); a = Ui.Box(s); a.style.width = 960; a.style.flexShrink = 0; crew = new CrewList(a, true); r = Ui.Box(a, "row"); r.style.marginTop = 16; Ui.Small(r, "Copy the invitation", () => Copy(Invite.Text(S.code, C.Map.title))); Ui.Small(r, "Copy only the code", () => Copy(S.code)); copied = Ui.Text(r, "", "dim"); say = Ui.Text(a, "", "message"); say.style.maxWidth = 900;
            q = Ui.Box(s, "side"); q.style.paddingTop = 0; bool May() => C.Hosting; card = new NightCard(q, May, () => S.map, m => C.Set(x => { x.map = m; O.roomMap = m; Options.Save(); }), () => S.level, v => C.Set(x => { x.level = v; O.roomLevel = (int)v; Options.Save(); })); hostSide = Ui.Box(q); hostSide.style.marginTop = 8;
            cap = new NightCard.Line(hostSide, "Places", () => S.cap == 1 ? "Only you" : S.cap + " players", d => C.Set(x => { int most = C.Map.most, k = x.cap + d; x.cap = k > most ? Mathf.Max(1, x.mates.Count) : k < Mathf.Max(1, x.mates.Count) ? most : k; O.roomCap = x.cap; Options.Save(); })); open = new NightCard.Line(hostSide, "Who can find it", () => S.open ? "Everybody" : "Only with the code", d => C.Set(x => { x.open = !x.open; O.roomOpen = x.open; Options.Save(); })); late = new NightCard.Line(hostSide, "Coming in late", () => S.late ? "Allowed" : "Not allowed", d => C.Set(x => { x.late = !x.late; O.roomLate = x.late; Options.Save(); })); ears = new NightCard.Line(hostSide, "He hears your voices", () => S.ears ? "Yes" : "No", d => C.Set(x => { x.ears = !x.ears; O.roomEars = x.ears; Options.Save(); }));
            f = Ui.Box(Room, "foot"); var fl = Ui.Box(f, "row"); Ui.Small(fl, "Leave the room", Session.Leave); Ui.Small(fl, "Settings", settings); var fr = Ui.Box(f, "row"); wait = Ui.Text(fr, "", "dim"); wait.style.marginRight = 24; ready = Ui.Small(fr, "Ready", Ready, true); ready.style.marginRight = 0; ready.style.minWidth = 260;
        }
        readonly NightCard.Line[] lines; readonly Label wait;

        void Copy(string s) { GUIUtility.systemCopyBuffer = s; copied.Put("Copied"); copiedUntil = Time.unscaledTime + 2f; }
        void Chips() { for (int i = 0; i < colors.Count; i++) colors[i].EnableInClassList("on", i == O.color); }
        /// <summary>The page to open or find a room is being shown.</summary>
        public void Enter() { if (!AutoTest.Runs || O.roomLan == false) _ = NetRoute.Measure(); openKind = O.roomOpen ? 1 : 0; wayKind = O.roomLan ? 1 : 0; name.value = O.name; Chips(); Tick(true); }
        void Open() { O.roomOpen = openKind == 1; O.roomLan = wayKind == 1; Options.Save(); Session.OpenRoom(new RoomState { map = Maps.Get(O.roomMap).id, level = (Level)Mathf.Clamp(O.roomLevel, 0, 2), cap = Mathf.Clamp(O.roomCap, 2, Maps.Get(O.roomMap).most), open = O.roomOpen, lan = O.roomLan, late = O.roomLate, ears = O.roomEars }); }
        void Join(string what) { Session.Join(what); message.Put(Session.Message); }
        void Ready() { if (C.Hosting) Session.StartNight(); else C.Ready(!C.Mine.ready); Tick(true); }

        async void Look()
        {
            if (looking) return; looking = true; look.SetEnabled(false); rooms.Clear(); listText.Put("Looking..."); var (found, trouble) = await Session.Look(); looking = false; if (look.panel == null) return; look.SetEnabled(true); look.text = "Look again"; listText.Put(found.Count > 0 ? "" : (trouble.Length > 0 ? trouble + " " : "") + "No public rooms right now. Open one yourself, or ask a friend for a code."); listText.Show(listText.text.Length > 0);
            foreach (var c in found) { var k = c; var r = Ui.Box(rooms, "found"); var t = Ui.Box(r, "seattext"); Ui.Text(t, (c.host.Length > 0 ? c.host : "Somebody") + (c.lan ? ", home network" : ""), "seatname"); Ui.Text(t, Maps.Get(c.map).title + ", " + Rules.Name((Level)Mathf.Clamp(c.level, 0, 2)).ToLowerInvariant() + (c.phase == 2 ? ", the night is running" : ""), "seatstate"); Ui.Text(r, c.players + " of " + c.cap, "seatping"); var b = Ui.Small(r, c.Full ? "Full" : "Join", () => Join(k.code), true); b.SetEnabled(!c.Full); }
        }

        public void Tick(bool now = false)
        {
            if (!now && Time.unscaledTime < next) return; next = Time.unscaledTime + 0.15f; if (Find.style.display == DisplayStyle.Flex) { message.Put(Session.Message); foreach (var l in lines) l.Tick(true); hint.Put((openKind == 0 ? "Nobody sees this room. Send the code to your friends." : "The room stands in the public list, and anybody can come in.") + (wayKind == 0 ? " It works over the internet, nobody has to change anything on their router." : " Only for computers in the same network. It also works without the internet.")); }
            if (Room.style.display != DisplayStyle.Flex || !C.In) return; crew.Tick(); card.Tick(); bool host = C.Hosting; foreach (var l in new[] { cap, open, late, ears }) l.Tick(host); roomHead.Put(host ? "Your room" : "Room of " + (C.Of(0)?.Called ?? "")); codeText.Put(S.code); if (copied.text.Length > 0 && Time.unscaledTime > copiedUntil) copied.Put(""); say.Put(S.warning); var mine = C.Mine; string not = C.NotYet; ready.text = host ? "Start the night" : mine != null && mine.ready ? "Not ready" : "Ready"; ready.SetEnabled(!host || not == null); ready.EnableInClassList("main", host || mine == null || !mine.ready); wait.Put(host ? not ?? (S.mates.Count == 1 ? "You can also start alone. Friends can come in later." : "Everybody is ready.") : mine != null && mine.ready ? "Waiting for the host" : "");
        }
        public void FirstFocus() => ready.Focus();
    }
}
