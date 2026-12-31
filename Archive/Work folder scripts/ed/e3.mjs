import {edit} from './rep.mjs';
edit('Scripts/Online/Doorbell.cs',[[`    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Doorbell`,`    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Doorbell`]]);
edit('Scripts/HudView.cs',[
[`(Label name, Label state, VisualElement row)[] mates = new (Label, Label, VisualElement)[4];`,`(Label name, Label state, VisualElement row, Signal line, VisualElement voice)[] mates = new (Label, Label, VisualElement, Signal, VisualElement)[4];`],
[`var r = Ui.Box(team, "mate"); mates[i] = (Ui.Text(r, "", "matename"), Ui.Text(r, "", "matestate"), r); r.Show(false); }`,`var r = Ui.Box(team, "mate"); var v = Ui.Box(r, "speaks"); var n = Ui.Text(r, "", "matename"); var t = Ui.Text(r, "", "matestate"); var l = new Signal(); r.Add(l); mates[i] = (n, t, r, l, v); r.Show(false); } mine = Ui.Text(team, "", "mymic"); weak = Ui.Text(Root, "", "weak"); weak.Show(false);`],
[`        readonly Label paperHint; bool paperShown;`,`        readonly Label mine, weak; readonly Label paperHint; bool paperShown;`],
[`Arrival.Talk += OnTalk; Root.Show(false);`,`Arrival.Talk += OnTalk; Crew.Moved += OnMoved; Root.Show(false);`],
[`Arrival.Talk -= OnTalk; }`,`Arrival.Talk -= OnTalk; Crew.Moved -= OnMoved; }
        void OnMoved(string who, bool back) { if (GameDirector.Instance != null) Tip(back ? who + " is back" : who + " dropped out", back ? "With everything they had, at the place where they were." : "What they carried lies where they were. Their place is kept for them."); }`],
[`foreach (var q in new WorkOrder[] { d.first, d.last }) if (q.title == rest) why = q.reason; foreach (var q in d.others) if (q.title == rest) why = q.reason; Call(rest == d.last.title ? "THE LAST ORDER" : "WORK ORDER " + Math.Max(1, Number(d, rest)) + " OF " + GameDirector.OrdersPerNight, rest, why, seconds); }`,`foreach (var q in new WorkOrder[] { d.first, d.last }) if (q.title == rest) why = q.reason; foreach (var q in d.others) if (q.title == rest) why = q.reason; Call(rest == d.last.title ? "THE LAST ORDER" : "WORK ORDER " + Math.Max(1, Number(d, rest)) + " OF " + d.Orders.Value, rest, why, seconds); }`],
[`for (int i = 0; i < GameDirector.OrdersPerNight; i++) if (d.OrderAt(i).title == title)`,`for (int i = 0; i < d.Orders.Value; i++) if (d.OrderAt(i).title == title)`],
[`Aim(play && !menu && !me.Riding);`,`Line(); Aim(play && !menu && !me.Riding);`],
[`if (s == Trip.Wait) { if (Session.Alone) { teach.Show(false); return; } if (g.IsServer) Say(n < 4 ? n + " of 4 are in the car" : "Everybody is in the car", "Press " + Keys.Show(Keys.Use) + " to drive to the job. Who gets the wheel is decided by chance."); else Say("Waiting for the others", n + " of 4 are in the car. Whoever opened the night starts the drive."); return; }`,`if (s == Trip.Wait) { if (n < 2) { teach.Show(false); return; } Say("Everybody is in the car", "Who gets the wheel is decided by chance."); return; }`],
[`Call("JOB ONE", "The Costume Works", "Hollow & Sons. Closed for years.", 4f);`,`Call(Crew.Me.Map.job, Crew.Me.Map.title, Crew.Me.Map.owner, 4f);`],
[`"The doors do not hold for long. Start the engine before he gets one open."),
        };`,`"The doors do not hold for long. Start the engine before he gets one open."), ("Your line broke while he was after you", "He does not wait for anybody. A friend can cut you down."),
        };`],
[`            bool many = PlayerAvatar.Players.Count > 1; team.Show(many); if (!many) return; for (int i = 0; i < 4; i++) { bool there = i < PlayerAvatar.Players.Count; mates[i].row.Show(there); if (!there) continue; var p = PlayerAvatar.Players[i]; mates[i].name.Put(p.Called + (p == me ? " (you)" : "")); mates[i].name.style.color = PlayerAvatar.Tag[p.Number.Value % 4]; var s = p.State.Value; mates[i].state.Put(s == Fate.Free ? "" : s == Fate.Rail ? "taken away" : s == Fate.Hook ? "on a hook in the fitting room" : s == Fate.Safe ? "outside" : "lost"); mates[i].state.EnableInClassList("red", s == Fate.Hook || s == Fate.Rail); }`,`            var crew = Crew.Me.State.mates; bool many = crew.Count > 1; team.Show(many); if (!many) return; var voice = Voice.Me; for (int i = 0; i < 4; i++)
            {
                bool there = i < crew.Count; mates[i].row.Show(there); if (!there) continue; var m = crew[i]; PlayerAvatar p = null; foreach (var q in PlayerAvatar.Players) if (q.Number.Value == m.number) p = q; mates[i].name.Put(m.Called + (p == me ? " (you)" : "")); mates[i].name.style.color = Crew.Colors[Mathf.Clamp(m.color, 0, 7)]; var s = p != null ? p.State.Value : Fate.Free;
                mates[i].state.Put(m.stay == Stay.Gone ? "dropped out" : m.stay == Stay.Coming || m.stay == Stay.Loading ? "is coming" : voice.Muted(m.number) ? "muted" : s == Fate.Free ? "" : s == Fate.Rail ? "taken away" : s == Fate.Hook ? "on a hook in the fitting room" : s == Fate.Safe ? "outside" : "lost"); mates[i].state.EnableInClassList("red", s == Fate.Hook || s == Fate.Rail); mates[i].row.style.opacity = m.stay == Stay.Gone ? 0.5f : 1f; mates[i].line.Set(m.stay == Stay.Gone ? 0 : m.line, m.line < 2 || m.stay == Stay.Gone); mates[i].voice.style.opacity = voice.Hears(m.number) ? 1f : 0f;
            }
            mine.Put(O.voice == 0 ? "" : voice.Trouble.Length > 0 ? voice.Trouble : voice.Talking ? "Friends hear you" : O.voice == 1 && voice.Open && g.Now - g.StartedAt.Value < 90 ? "Hold " + Keys.Show(Keys.Talk) + " to talk" : "");
        }

        /// <summary>The host has not been heard for a moment. Better said than guessed.</summary>
        void Line()
        {
            float quiet = Crew.Me.Silence; bool on = quiet > 2f; weak.Show(on); if (on) weak.Put("Connection problems. Waiting for the host. " + Mathf.CeilToInt(Mathf.Max(0, 12 - quiet)));`],
[`int left = 2 - me.Stitches.Value;`,`int left = me.Left - 1;`],
[`Session.Alone || PlayerAvatar.Players.Count > 3 ? "The shift starts when you do." : "Wait for your friends first. " + PlayerAvatar.Players.Count + " of 4 are here."`,`PlayerAvatar.Players.Count >= Crew.Me.State.mates.Count ? "The shift starts when you do." : "Wait for your friends first. " + PlayerAvatar.Players.Count + " of " + Crew.Me.State.mates.Count + " are here."`],
[`if (!on) return; var h = g.hush; float d = Vector3.Distance(h.transform.position, me.transform.position);`,`if (!on) return; var h = Monster.Closest(me.transform.position); float d = h == null ? 99f : Vector3.Distance(h.transform.position, me.transform.position); var way = g.last as ExitOrder;`],
[`if (!h.Away && !me.Suit.Value`,`if (h != null && !me.Suit.Value`],
[`if (h.Hunts(me) && me.HiddenIn == null)`,`if (Monster.Hunted(me) && me.HiddenIn == null)`],
[`if (g.State.Value == Phase.Escape) Tip("Everybody to the loading dock"`,`if (g.State.Value == Phase.Escape && way != null) Tip("Everybody to the loading dock"`],
[`g.State.Value == Phase.Escape && me.Seat == Van.Driver && g.last.Cranked.Value < 0)`,`g.State.Value == Phase.Escape && me.Seat == Van.Driver && way != null && !way.Started)`],
[`me.Seat != Van.Driver && g.last.van.At(0) == null)`,`me.Seat != Van.Driver && way != null && way.van.At(0) == null)`],
[`|| g.last.Cranked.Value >= 0 && teachTitle`,`|| g.last is ExitOrder { Started: true } && teachTitle`],
]);
edit('Scripts/Ui.cs',[[`    /// <summary>The ring in the middle`,`    /// <summary>How good a line is, as three bars.</summary>
    public class Signal : VisualElement
    {
        int bars = -1; public Signal() { pickingMode = PickingMode.Ignore; generateVisualContent += Draw; style.width = 30; style.height = 24; style.marginLeft = 12; style.flexShrink = 0; }
        public void Set(int n, bool show = true) { this.Show(show); if (n == bars) return; bars = n; MarkDirtyRepaint(); }
        void Draw(MeshGenerationContext c) { var p = c.painter2D; for (int i = 0; i < 3; i++) { float h = 8 + i * 7, x = 2 + i * 9; p.fillColor = i < bars ? bars == 1 ? Ui.Thread : bars == 2 ? new Color(0.9f, 0.7f, 0.3f) : new Color(0.62f, 0.8f, 0.5f) : new Color(0.91f, 0.89f, 0.82f, 0.22f); p.BeginPath(); p.MoveTo(new Vector2(x, 23 - h)); p.LineTo(new Vector2(x + 6, 23 - h)); p.LineTo(new Vector2(x + 6, 23)); p.LineTo(new Vector2(x, 23)); p.ClosePath(); p.Fill(); } if (bars > 0) return; p.strokeColor = Ui.Thread; p.lineWidth = 3; p.BeginPath(); p.MoveTo(new Vector2(3, 4)); p.LineTo(new Vector2(25, 22)); p.Stroke(); }
    }

    /// <summary>The ring in the middle`]]);
edit('Scripts/SettingsView.cs',[
[`"Graphics", "Sound", "Controls", "Gameplay" };`,`"Graphics", "Sound", "Controls", "Gameplay", "Friends" };`],
[`else if (p == 2) Controls(); else Play();`,`else if (p == 2) Controls(); else if (p == 3) Play(); else Mates();`],
[`            frames++; if (Time.unscaledTime < fpsAt + 0.5f) return;`,`            if (meter != null && page == 4) { float now = Voice.Me != null && Voice.Me.Open ? Voice.Me.Level : 0; meter.style.width = Length.Percent(now * 100); } frames++; if (Time.unscaledTime < fpsAt + 0.5f) return;`],
[`            var r = Row("Your name", "Friends see this name."); r.focusable = false; var f = new TextField { value = O.name, maxLength = 14 }; Ui.Classes(f, "field"); r.Add(f); f.RegisterValueChangedCallback(e => { O.name = e.newValue; Options.Save(); });
            Section("Help");`,`            Section("Help");`],
[`        void Play()
        {`,`        VisualElement meter;
        void Mates()
        {
            meter = null; var r = Row("Your name", "Friends see this name. Up to 14 letters. Rude names are not shown."); r.focusable = false; var f = new TextField { value = O.name, maxLength = 14 }; Ui.Classes(f, "field"); r.Add(f); Voice.Watch(f); f.RegisterValueChangedCallback(e => { O.name = e.newValue; Options.Save(); }); f.RegisterCallback<FocusOutEvent>(_ => { string n = Names.Clean(f.value); if (n != f.value) f.value = n; Crew.Me.Rename(n); });
            Choice("Your color", "Cap, arm bands and your name. If somebody else in the room has it, you get the next one.", () => O.color, i => { O.color = i; Crew.Me.Paint(i); }, Crew.ColorNames);
            Section("Voice"); Choice("Your voice", "Friends hear you as far as a voice carries. " + Keys.Show(Keys.Talk) + " is the key, you can change it under Controls. Your microphone is only on while you are with others.", () => O.voice, i => O.voice = i, "Off", "Hold the key", "Always open"); Slider("Voices of friends", "How loud the others are. Use the list in the pause menu to mute only one of them.", () => O.voices, v => O.voices = v, 0, 1, 0.01f, Percent);
            var mics = new List<string> { "The one Windows uses" }; mics.AddRange(Microphone.devices); Choice("Microphone", "Which one to use.", () => Mathf.Max(0, mics.IndexOf(O.micName)), i => O.micName = i == 0 ? "" : mics[i], mics.Select(m => m.Length > 24 ? m.Substring(0, 23) + "…" : m).ToArray()); Slider("Microphone volume", "Raise it if friends say that you are too quiet.", () => O.mic, v => O.mic = v, 0, 1, 0.01f, Percent); Slider("Leave out quiet sounds", "Only for \\"Always open\\". Higher keeps out fans and keyboards, but may cut off a whisper.", () => O.gate, v => O.gate = v, 0, 1, 0.01f, Percent);
            var level = Row("You right now", "Moves while you speak. It only works while you are in a room with somebody."); level.focusable = false; var bar = Ui.Box(level, "bar"); Ui.Box(bar, "barback"); meter = Ui.Box(bar, "barfill"); meter.style.top = 15; meter.style.width = 0;
            Section("Invitations"); Switch("Links open the game", "Lets Windows start the game when you click an invitation that begins with monstersuit://. It writes one entry for your user into Windows, and switching it off removes it.", () => O.links, b => { O.links = b; Doorbell.Register(b); });
            Section("Blocked"); if (O.blocked.Count == 0) Ui.Text(list, "Nobody. Somebody you block cannot come into your rooms, and you never hear them.", "para").style.marginLeft = 18; foreach (var b in O.blocked.ToArray()) { var q = b; var row = Row(b.name, "Let this player back in."); row.focusable = false; Ui.Small(row, "Unblock", () => { O.blocked.Remove(q); Options.Touch(); Open(4); }); }
        }

        void Play()
        {`],
]);
edit('Scripts/Online/Voice.cs',[[`        public static bool Typing;`,`        public static bool Typing { get; private set; }
        public static void Watch(UnityEngine.UIElements.TextField f) { f.RegisterCallback<UnityEngine.UIElements.FocusInEvent>(_ => Typing = true); f.RegisterCallback<UnityEngine.UIElements.FocusOutEvent>(_ => Typing = false); f.RegisterCallback<UnityEngine.UIElements.DetachFromPanelEvent>(_ => Typing = false); }`]]);
