using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>
    /// Everything you see while playing. Most of the time that is almost nothing: a dot and one line that says what to do next.
    /// The rest appears when it matters and leaves again.
    /// </summary>
    public class HudView
    {
        public readonly VisualElement Root; readonly VisualElement mask, slots, black, prompt, job, team, marks, captions, call, teach, air, airFill, struggle, dot, stitches, bars, paper; readonly Label cap, act, why, jobTitle, jobStep, jobKeyCap, callSmall, callBig, callWhy, teachTitle, teachText, airName, struggleText; readonly Ring ring = new Ring();
        readonly List<(VisualElement box, Label text)> spots = new List<(VisualElement, Label)>(); readonly List<(Label l, float until)> spoken = new List<(Label, float)>(); readonly (Label name, Label state, VisualElement row, Signal line, VisualElement voice)[] mates = new (Label, Label, VisualElement, Signal, VisualElement)[4]; readonly List<Line> lines = new List<Line>(); readonly List<Vector3> places = new List<Vector3>(); readonly Queue<(string, string)> tips = new Queue<(string, string)>(); readonly HashSet<string> told = new HashSet<string>();
        float callUntil, maskNow, stuckSince, tipUntil, walked, still, looked; string lastStep = ""; int lesson = -1; bool lessonDone; Vector3 lastAt; PlayerAvatar me; GameDirector g; int hadStitches;
        static OptionData O => Options.Now;

        public HudView(VisualElement parent)
        {
            Root = Ui.Box(parent, "all"); marks = Ui.Box(Root, "all"); mask = Ui.Box(Root, "mask"); cue = Ui.Box(Root, "all"); cue.generateVisualContent += DrawCue; slots = Ui.Box(Root, "slots"); slots.Show(false); stitches = Ui.Box(Root, "all"); stitches.generateVisualContent += DrawStitches; dot = Ui.Box(Root, "dot"); Root.Add(ring);
            prompt = Ui.Box(Root, "prompt"); (cap, act) = Ui.Key(prompt, "E", ""); why = Ui.Text(prompt, "", "why"); job = Ui.Box(Root, "job"); jobTitle = Ui.Text(job, "", "jobtitle"); jobStep = Ui.Text(job, "", "jobstep"); var k = Ui.Box(job, "jobkey"); jobKeyCap = Ui.Text(k, "Tab", "cap"); Ui.Text(k, "Work order and the way there", "dim").style.fontSize = 20;
            team = Ui.Box(Root, "team"); for (int i = 0; i < 4; i++) { var r = Ui.Box(team, "mate"); var v = Ui.Box(r, "speaks"); var n = Ui.Text(r, "", "matename"); var t = Ui.Text(r, "", "matestate"); var l = new Signal(); r.Add(l); mates[i] = (n, t, r, l, v); r.Show(false); } mine = Ui.Text(team, "", "mymic"); weak = Ui.Text(Root, "", "weak"); weak.Show(false);
            air = Ui.Box(Root, "air"); var ab = Ui.Box(air, "airback"); airFill = Ui.Box(ab, "airfill"); airName = Ui.Text(air, "Air", "airname"); struggle = Ui.Box(Root, "struggle"); struggleText = Ui.Text(struggle, "", "prtext"); captions = Ui.Box(Root, "captions"); teach = Ui.Box(Root, "teach"); var tb = Ui.Box(teach, "teachbox"); teachTitle = Ui.Text(tb, "", "teachtitle"); teachText = Ui.Text(tb, "", "teachtext"); teach.Show(false);
            bars = Ui.Box(Root, "all"); foreach (bool top in new[] { true, false }) { var b = Ui.Box(bars, ""); b.style.position = Position.Absolute; b.style.left = b.style.right = 0; b.style.height = Length.Percent(11); b.style.backgroundColor = Color.black; if (top) b.style.top = 0; else b.style.bottom = 0; } bars.Show(false); paper = Ui.Box(Root, "paper"); Ui.Box(paper, "paperpage"); paperText = Ui.Box(paper, "papertext"); var hints = Ui.Box(paper, "paperhints"); paperHint = Ui.Key(hints, "", "", "paperhint"); paperMore = Ui.Key(hints, "", "", "paperhint"); paperText.Show(false); paper.Show(false);
            call = Ui.Box(Root, "call"); callSmall = Ui.Text(call, "", "callsmall"); callBig = Ui.Text(call, "", "callbig"); callWhy = Ui.Text(call, "", "callwhy"); call.Show(false); black = Ui.Box(Root, "all black"); black.style.opacity = 0; mask.style.opacity = 0; for (int i = 0; i < 6; i++) { var m = Ui.Box(marks, "mark"); var t = Ui.Text(marks, "", "marktext"); m.Show(false); t.Show(false); spots.Add((m, t)); }
            GameDirector.Said += OnSaid; Sfx.Caption += OnCaption; Arrival.Talk += OnTalk; Speech.Said += OnSpeech; Crew.Moved += OnMoved; Root.Show(false);
        }
        readonly Label mine, weak; readonly (Label cap, Label text) paperHint, paperMore; readonly VisualElement paperText; bool paperShown, paperPlain; float roadHelp;
        public void Close() { GameDirector.Said -= OnSaid; Sfx.Caption -= OnCaption; Arrival.Talk -= OnTalk; Speech.Said -= OnSpeech; Crew.Moved -= OnMoved; }
        /// <summary>Lines of the voices. They are written as far as they were said, so a line that is cut off is cut off here too.</summary>
        readonly List<(Label l, Speech.Line line)> talk = new List<(Label, Speech.Line)>();
        void OnSpeech(Speech.Line line) { var l = Ui.Text(captions, "", "caption talk"); spoken.Add((l, float.MaxValue)); talk.Add((l, line)); while (spoken.Count > 5) { spoken[0].l.RemoveFromHierarchy(); spoken.RemoveAt(0); } }
        void Voices() { for (int i = talk.Count - 1; i >= 0; i--) { var (l, line) = talk[i]; l.Put(line.who + ":  " + line.Now); if (!line.Over) continue; talk.RemoveAt(i); for (int k = 0; k < spoken.Count; k++) if (spoken[k].l == l) spoken[k] = (l, Time.time + 1.4f + line.Now.Length * 0.02f); } }
        void OnMoved(string who, bool back) { if (GameDirector.Instance != null) Tip(back ? who + " is back" : who + " dropped out", back ? "With everything they had, at the place where they were." : "What they carried lies where they were. Their place is kept for them."); }
        /// <summary>What people say is always written down, with or without captions.</summary>
        void OnTalk(string who, string text, float seconds) { var l = Ui.Text(captions, who + ":  " + text, "caption talk"); spoken.Add((l, Time.time + seconds)); while (spoken.Count > 4) { spoken[0].l.RemoveFromHierarchy(); spoken.RemoveAt(0); } }

        /// <summary>A new night: forget what was shown in the last one.</summary>
        public void Fresh() { told.Clear(); tips.Clear(); tipUntil = callUntil = 0; lesson = O.taught ? 5 : 0; lessonDone = false; walked = still = looked = 0; lastStep = ""; stuckSince = Time.time; call.Show(false); teach.Show(false); hadStitches = 0; foreach (var s in spoken) s.l.RemoveFromHierarchy(); spoken.Clear(); }

        // ---------- big messages ----------

        void OnSaid(string s, float seconds)
        {
            int cut = s.IndexOf('|'); string kind = cut < 0 ? "" : s.Substring(0, cut), rest = s.Substring(cut + 1); var d = GameDirector.Instance;
            if (kind == "ORDER" && d != null) { var o = d.Order; int n = d.State.Value == Phase.Escape ? 0 : d.Current.Value + 1; string why = ""; foreach (var q in new WorkOrder[] { d.first, d.last }) if (q.title == rest) why = q.reason; foreach (var q in d.others) if (q.title == rest) why = q.reason; Call(rest == d.last.title ? "THE LAST ORDER" : "WORK ORDER " + Math.Max(1, Number(d, rest)) + " OF " + d.Orders.Value, rest, why, seconds); }
            else if (kind == "CAUGHT") Call("HE HAS SOMEONE", rest, "Hanging in the fitting room. You can cut your friend down.", seconds); else if (kind == "LOST") Call("LOST", rest, "Sewn in. One more suit walks the floor now.", seconds); else Tip(rest, "");
        }
        static int Number(GameDirector d, string title) { for (int i = 0; i < d.Orders.Value; i++) if (d.OrderAt(i).title == title) return i + 1; return 1; }
        void Call(string small, string big, string text, float seconds) { callSmall.Put(small); callBig.Put(big); callWhy.Put(text); callUntil = Time.time + seconds; call.Show(true); }
        void OnCaption(string text, Vector3? at, bool monster)
        {
            if (!O.captions || Camera.main == null) return; string from = ""; if (at.HasValue) { var to = Camera.main.transform.InverseTransformPoint(at.Value); if (to.magnitude > 2.5f) from = Mathf.Abs(to.x) > Mathf.Abs(to.z) ? (to.x > 0 ? "  →" : "←  ") : to.z < 0 ? "  (behind you)" : ""; }
            string s = from.StartsWith("←") ? from + text : text + from; for (int i = 0; i < spoken.Count; i++) if (spoken[i].l.text == s) { spoken[i] = (spoken[i].l, Time.time + 2.6f); return; } var l = Ui.Text(captions, s, monster ? "caption red" : "caption"); spoken.Add((l, Time.time + 2.6f)); while (spoken.Count > 4) { spoken[0].l.RemoveFromHierarchy(); spoken.RemoveAt(0); }
        }
        // ---------- the mark in the corner ----------

        readonly VisualElement cue; float cueShown; int scratch; bool scratched;
        void Cue(bool on)
        {
            float now = on ? me.Mark : 0f; int tick = on && me.Near > 0.72f && !O.calmLights && O.marks && !Monster.Hunted(me) ? (int)(Time.time * 12f) : 0; if (tick == scratch && Mathf.Approximately(now, cueShown) && !(tick == 0 && scratched)) return; cueShown = now; scratch = tick; scratched = tick != 0; cue.MarkDirtyRepaint();
            if (now > 0 && !O.marksKnown && O.taught) { O.marksKnown = true; Options.Save(); Tip("He is coming", "The round mark in the corner announces him, like the next reel in an old cinema. The quicker it comes back, the closer he is. Then listen for his steps and his scissors."); }
        }
        static float Rough(int seed, int i) { float x = Mathf.Sin(seed * 12.9898f + i * 78.233f) * 43758.547f; return x - Mathf.Floor(x); }
        void DrawCue(MeshGenerationContext c)
        {
            var p = c.painter2D; float w = cue.layout.width, h = cue.layout.height; if (!(w > 0)) return;
            if (cueShown > 0.01f)
            {
                // A hole that somebody burnt into the film: wider than high, dark at the edge, and too bright in the middle.
                int seed = me != null ? me.Marks : 0; var at = new Vector2(w * 0.925f, h * (Crew.Me.State.mates.Count > 1 ? 0.3f : 0.135f)); float r = h * 0.021f;
                void Blot(float size, float rough, Color color, int salt) { color.a *= cueShown; p.fillColor = color; p.BeginPath(); for (int i = 0; i < 52; i++) { float a = i / 52f * Mathf.PI * 2f, d = r * size * (1f + ((Rough(seed + salt, i / 2) + Rough(seed + salt, (i + 1) / 2 % 26)) * 0.5f - 0.5f) * rough); var q = at + new Vector2(Mathf.Cos(a) * d * 1.28f, Mathf.Sin(a) * d); if (i == 0) p.MoveTo(q); else p.LineTo(q); } p.ClosePath(); p.Fill(); }
                for (int k = 0; k < 14; k++) Blot(3f - k * 0.13f, 0.03f, new Color(1f, 0.55f, 0.2f, 0.012f + 0.0022f * k), 0); Blot(1.24f, 0.22f, new Color(0.09f, 0.035f, 0.01f, 0.92f), 2); Blot(1.02f, 0.16f, new Color(0.86f, 0.36f, 0.09f, 1f), 3); Blot(0.86f, 0.14f, new Color(1f, 0.74f, 0.36f, 1f), 4); Blot(0.62f, 0.12f, new Color(1f, 0.95f, 0.82f, 1f), 5);
            }
            if (scratch != 0) for (int i = 0; i < 3; i++)
                {
                    if (Rough(scratch, i) > 0.4f) continue; float x = w * Rough(scratch / 5 + 7, i + 9), top = h * Rough(scratch, i + 20) * 0.5f, len = h * (0.25f + 0.75f * Rough(scratch, i + 30)); p.strokeColor = new Color(0.95f, 0.9f, 0.78f, 0.1f + 0.12f * Rough(scratch, i + 40)); p.lineWidth = 1.2f + 1.3f * Rough(scratch, i + 50); p.BeginPath(); p.MoveTo(new Vector2(x, top)); p.LineTo(new Vector2(x + 2f, Mathf.Min(h, top + len))); p.Stroke();
                }
        }

        /// <summary>A short piece of help. Every one is shown once per night.</summary>
        void Tip(string title, string text, string id = null) { if (id != null && (!Rules.Help || !told.Add(id))) return; tips.Enqueue((title, text)); }

        // ---------- every frame ----------

        public void Tick(bool menu)
        {
            me = PlayerAvatar.Local; g = GameDirector.Instance; bool on = me != null && g != null && g.IsSpawned && g.State.Value != Phase.Won && g.State.Value != Phase.Lost; Root.Show(on); if (!on) return; float size = Mathf.Lerp(0.8f, 1.4f, O.textSize); foreach (var e in new[] { prompt, captions, teach, job }) e.style.scale = new Scale(new Vector2(size, size)); job.style.transformOrigin = new TransformOrigin(0, 0); captions.style.transformOrigin = new TransformOrigin(0, Length.Percent(100)); teach.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));
            var trip = Arrival.Instance; bool night = g.State.Value == Phase.Night || g.State.Value == Phase.Escape, coming = trip != null && trip.IsSpawned && !trip.Over && g.State.Value == Phase.Lobby, play = me.InPlay && !me.Scared; float dark = Mathf.Max(me.Black, coming ? trip.Dark : 0f); black.style.opacity = dark; if (dark > 0.02f != black.visible) black.visible = dark > 0.02f;
            // the slots of a locker door
            var hid = me.HiddenIn; bool locker = hid != null && !hid.hook && !me.Scared && me.State.Value == Fate.Free; slots.Show(locker); if (locker) slots.style.translate = new Translate(me.LockerLook.x * -7f, me.LockerLook.y * -7f + Mathf.Sin(Time.time * 1.9f) * 3f);
            // the eye holes
            Voices(); maskNow = Mathf.MoveTowards(maskNow, (me.Suit.Value || me.Worn != null) && play && me.State.Value == Fate.Free ? 1f : 0f, Time.deltaTime * 4f); mask.style.opacity = maskNow; float breath = Mathf.Sin(Time.time * (1.4f + (1 - me.Air.Value) * 2f)); mask.style.translate = new Translate(me.HandSway.x * -900f, me.HandSway.y * 900f + breath * 5f + (1 - maskNow) * -260f); mask.style.scale = new Scale(Vector2.one * (1f + breath * 0.004f));
            foreach (var e in new[] { job, teach, team, captions, call, prompt, marks, air, struggle, stitches }) e.style.visibility = me.Scared ? Visibility.Hidden : StyleKeyword.Null;
            if (hidSaid != me.HidAt) { hidSaid = me.HidAt; tips.Clear(); tipUntil = 0; teach.Show(false); if (me.HidWatched) Call("HE SAW YOU GO IN", "Get out", "He is coming to open it.", 3f); else Call("HIDDEN", "He did not see you", "He cannot find you in here. Listen, and wait until he has gone.", 3.2f); }
            if (me.State.Value != fate && !me.Scared) { fate = me.State.Value; if (fate == Fate.Rail) { tips.Clear(); tipUntil = 0; teach.Show(false); var (a, b) = Reasons[(int)me.Why.Value]; Call("CAUGHT", a, b, 7f); } }
            Line(); Aim(play && !menu && !me.Riding); Order((night || coming && trip.Stage.Value == Trip.Out) && play && !paperShown); Team(); Air(play, night); Hang(); Marks((night || coming) && play && !menu && !paperShown); Cue(night && play && !menu); call.style.visibility = menu || paperShown ? Visibility.Hidden : Visibility.Visible; if (callUntil > 0) { float left = callUntil - Time.time; call.style.opacity = Mathf.Clamp01(left * 1.5f); if (left <= 0) { callUntil = 0; call.Show(false); } }
            for (int i = spoken.Count - 1; i >= 0; i--) if (Time.time > spoken[i].until) { spoken[i].l.RemoveFromHierarchy(); spoken.RemoveAt(i); } Paper(trip, menu); captions.style.bottom = coming && trip.Stage.Value != Trip.Out ? 300 : 120; bool film = coming && trip.Stage.Value == Trip.Intro; bars.Show(film); if (film) team.style.visibility = Visibility.Hidden; if (coming) Drive(trip); else if (g.State.Value == Phase.Lobby) Lesson(); else { if (lesson >= 0) { lesson = -1; teach.Show(false); if (!O.taught && Session.Instance != null) { O.taught = true; Options.Save(); } } Learn(night && play); Tips(); }
            if (hadStitches != me.Stitches.Value) { hadStitches = me.Stitches.Value; stitches.MarkDirtyRepaint(); }
        }

        /// <summary>The job itself, as a real sheet of paper in front of your eyes.</summary>
        void Paper(Arrival trip, bool menu)
        {
            bool on = trip != null && trip.PaperUntil > Time.time && !menu; if (on && trip.PaperUntil - Time.time < 89.85f && (Keys.Use.WasPressedThisFrame() || Vector3.Distance(me.transform.position, trip.clip.position) > 4f)) { trip.PaperUntil = 0; trip.PaperShut = Time.time; on = false; Sfx.Here("paper", 0.6f); } if (on && paperShown && Keys.Order.WasPressedThisFrame()) { paperPlain = !paperPlain; Sfx.Here("paper", 0.35f); }
            if (on != paperShown) { paperShown = on; paper.Show(on); if (on) { paper[0].style.backgroundImage = trip.contract; paperText.Clear(); var words = (trip.words ?? "").Split('|'); for (int i = 0; i < words.Length; i++) Ui.Text(paperText, words[i], i % 2 == 0 ? "paperpart" : i == words.Length - 1 ? "paperline red" : "paperline"); } } if (!on) return; paper[0].Show(!paperPlain); paperText.Show(paperPlain); paperHint.cap.Put(Keys.Show(Keys.Use)); paperHint.text.Put("Put it back"); paperMore.cap.Put(Keys.Show(Keys.Order)); paperMore.text.Put(paperPlain ? "Show the paper" : "Show it as clear text");
        }

        /// <summary>What to press on the way to the job. It is said once and then it is quiet, so you can look out of the window.</summary>
        void Drive(Arrival trip)
        {
            var s = trip.Stage.Value; int n = PlayerAvatar.Players.Count; float t = trip.Seconds; var van = trip.van; dot.Show(false);
            if (s == Trip.Wait) { if (n < 2) { teach.Show(false); return; } Say("Everybody is in the car", "Who gets the wheel is decided by chance."); return; }
            if (s == Trip.Intro) { teach.Show(false); if (t > 5f && told.Add("title")) Call(Crew.Me.Map.job, Crew.Me.Map.title, Crew.Me.Map.owner, 4f); return; }
            if (s == Trip.Road)
            {
                bool wheel = me.Seat == Van.Driver; if (t < 1f) roadHelp = Time.time + 13f; if (wheel && Mathf.Abs(van.Speed) < 1f) roadHelp = Mathf.Max(roadHelp, Time.time + 1f); string skip = g.IsServer ? "  Hold " + Keys.Show(Keys.Order) + " to skip the drive." : ""; ring.Set(trip.SkipPart); if (Time.time > roadHelp) { teach.Show(false); return; }
                var d = van.At(Van.Driver); if (wheel) Say(Keys.Pad ? "You drive. Left stick: gas, brake and steering" : "You drive. " + Keys.Show(Keys.Move) + ": gas, brake and steering", "Look around freely. " + Keys.Show(Keys.Use) + " is the horn, " + Keys.Show(Keys.Light) + " your flashlight." + skip); else Say((d != null ? d.Called : "Nobody") + " drives", "Look around freely, lean with " + Keys.Show(Keys.Move) + ", " + Keys.Show(Keys.Light) + " is your flashlight." + skip); return;
            }
            ring.Set(me.Target != null ? me.HoldPart : 0); if (s == Trip.Out && t < 7f && (Rules.Help || !O.taught) && !paperShown && spoken.Count == 0) Say(Keys.Pad ? "Walk with the left stick, look with the right" : "Walk with " + Keys.Show(Keys.Move) + ", look with the mouse", "Everybody takes a suit from the back of the car."); else teach.Show(false); if (s == Trip.Out) dot.Show(O.dot && !me.OrderUp && !paperShown);
        }

        float hidSaid; Fate fate;
        static readonly (string, string)[] Reasons =
        {
            ("He saw you without your suit", "When he stops and stares, get out of his sight at once."), ("He saw you go into hiding", "Lose him around a corner or behind a door first. Then hide."), ("You moved while he checked you", "When he stands in front of you, let go of everything until he turns away."),
            ("You had to breathe", "Climb out of your suit in time, somewhere he cannot see you."), ("He watched you put on the suit", "Put it on before he can see you."), ("He knows that pattern", "While you carry the first pattern, your suit does not fool him. Stay out of his sight."),
            ("He pulled you out of the car", "The doors do not hold for long. Start the engine before he gets one open."), ("Your line broke while he was after you", "He does not wait for anybody. A friend can cut you down."),
        };

        void Aim(bool on)
        {
            dot.Show(on && O.dot && me.State.Value == Fate.Free && !me.OrderUp); var t = on && me.State.Value == Fate.Free && !me.OrderUp ? me.Target : null; string dud = t == null && on && me.State.Value == Fate.Free && !me.OrderUp && Duds.Instance != null ? Duds.Instance.Near(me.Cam.transform) : null; prompt.Show(t != null || dud != null); cap.Show(t != null); ring.Set(t != null ? me.HoldPart : on ? me.DressPart : 0f); if (dud != null) { act.Put(dud); act.style.opacity = 0.6f; why.Show(false); } if (t == null) return; string reason = me.Reason, what = t.Prompt(me) ?? ""; cap.Put(Keys.Show(Keys.Use)); act.Put(what); act.style.opacity = cap.style.opacity = reason == null ? 1f : 0.6f;
            why.Show(reason != null); if (reason != null) why.Put(reason == "gloves" ? "Not with your suit on. Hold " + Keys.Show(Keys.Suit) + " to climb out." : reason);
        }

        void Order(bool on)
        {
            job.Show(on && (Rules.Help || g.Order is Arrival) && !me.OrderUp); if (!on) return; var o = g.Order; if (o == null) return; lines.Clear(); o.Lines(lines); string step = ""; foreach (var l in lines) if (!l.done) { step = l.text; break; } jobTitle.Put(o.title.ToUpperInvariant()); jobStep.Put(step); jobKeyCap.Put(Keys.Show(Keys.Order)); string all = o.title; foreach (var l in lines) all += l.text; if (all != lastStep) { lastStep = all; stuckSince = Time.time; }
        }

        void Team()
        {
            var crew = Crew.Me.State.mates; bool many = crew.Count > 1; team.Show(many); if (!many) return; var voice = Voice.Me; for (int i = 0; i < 4; i++)
            {
                bool there = i < crew.Count; mates[i].row.Show(there); if (!there) continue; var m = crew[i]; PlayerAvatar p = null; foreach (var q in PlayerAvatar.Players) if (q.Number.Value == m.number) p = q; mates[i].name.Put(m.Called + (p == me ? " (you)" : "")); mates[i].name.style.color = Crew.Colors[Mathf.Clamp(m.color, 0, 7)]; var s = p != null ? p.State.Value : Fate.Free;
                mates[i].state.Put(m.stay == Stay.Gone ? "dropped out" : m.stay == Stay.Coming || m.stay == Stay.Loading ? "is coming" : voice.Muted(m.number) ? "muted" : s == Fate.Free ? "" : s == Fate.Rail ? "taken away" : s == Fate.Hook ? "on a hook in the fitting room" : s == Fate.Safe ? "outside" : "lost"); mates[i].state.EnableInClassList("red", s == Fate.Hook || s == Fate.Rail); mates[i].row.style.opacity = m.stay == Stay.Gone ? 0.5f : 1f; mates[i].line.Set(m.stay == Stay.Gone ? 0 : m.line, m.line < 2 || m.stay == Stay.Gone); mates[i].voice.style.opacity = voice.Hears(m.number) ? 1f : 0f;
            }
            mine.Put(O.voice == 0 ? "" : voice.Trouble.Length > 0 ? voice.Trouble : voice.Talking ? "Friends hear you" : O.voice == 1 && voice.Open && g.Now - g.StartedAt.Value < 90 ? "Hold " + Keys.Show(Keys.Talk) + " to talk" : "");
        }

        /// <summary>The host has not been heard for a moment. Better said than guessed.</summary>
        void Line()
        {
            float quiet = Crew.Me.Silence; bool on = quiet > 2f; weak.Show(on); if (on) weak.Put("Connection problems. Waiting for the host. " + Mathf.CeilToInt(Mathf.Max(0, 12 - quiet)));
        }

        void Air(bool on, bool night)
        {
            bool show = on && me.State.Value == Fate.Free && !me.Riding && (me.Suit.Value && night || me.Air.Value < 0.98f || me.Stamina < 0.6f); air.Show(show); if (!show) return; bool lungs = me.Suit.Value || me.Air.Value < 0.98f; float v = lungs ? me.Air.Value : me.Stamina; airFill.style.width = Length.Percent(v * 100); airName.Put(lungs ? "Air" : "Breath"); airFill.style.backgroundColor = v < 0.25f ? Ui.Thread : Ui.Bone;
        }

        void Hang()
        {
            bool on = me.State.Value == Fate.Hook && !me.Scared && me.Black < 0.6f, watching = !me.InPlay; struggle.Show(on || watching); if (watching) { struggleText.Put(me.State.Value == Fate.Safe ? "You are outside. " + (me.Watched != null ? "Watching " + me.Watched.Called : "") : me.Watched != null ? "You are lost. Watching " + me.Watched.Called : ""); return; } if (!on) return;
            int left = me.Left - 1; string end = left <= 0 ? "Your last stitch. If you tear loose now, you are lost." : "Costs one stitch. After that you can take " + left + " more."; struggleText.Put("Pull " + (Keys.Pad ? "the left stick from side to side" : Keys.Show(Keys.Move, 3) + " and " + Keys.Show(Keys.Move, 4) + " quickly") + " to tear loose\n" + end + (PlayerAvatar.Players.Count > 1 ? "\nOr hold on. A friend can cut you down." : "")); struggleText.style.unityTextAlign = TextAnchor.MiddleCenter; ring.Set(me.Struggle);
        }

        /// <summary>Marks for the next places. You see them while you hold up the order, or after a minute without progress.</summary>
        void Marks(bool on)
        {
            bool help = Rules.Help, lost = help && Time.time - stuckSince > 75f; places.Clear(); if (on && help && (me.OrderUp || lost) && g.Order != null) g.Order.Places(places); else if (on && g.Order is Arrival) g.Order.Places(places); else if (g.State.Value == Phase.Lobby && lesson >= 5 && me.InPlay && g.SuitAllowed) places.Add(ClockAt()); var cam = me.Cam; var size = Root.layout; for (int i = 0; i < spots.Count; i++)
            {
                bool show = i < places.Count && cam != null; Vector2 at = default; if (show) { var v = cam.WorldToViewportPoint(places[i]); if (v.z < 0) { v.x = 1 - v.x; v.y = 0; } v.x = Mathf.Clamp(v.x, 0.05f, 0.95f); v.y = Mathf.Clamp(v.y, 0.09f, 0.92f); at = new Vector2(v.x * size.width, (1 - v.y) * size.height); }
                spots[i].box.Show(show); spots[i].text.Show(show); if (!show) continue; spots[i].box.style.left = at.x; spots[i].box.style.top = at.y; spots[i].text.style.left = at.x; spots[i].text.style.top = at.y + 14; float d = Vector3.Distance(me.transform.position, places[i]); float up = places[i].y - me.transform.position.y; spots[i].text.Put(Mathf.RoundToInt(d) + " m" + (up > 2.4f ? ", upstairs" : up < -1.6f ? ", downstairs" : ""));
            }
        }
        Vector3 ClockAt() { foreach (var i in Interactable.Everything) if (i is TimeClock c) return c.Point; return Vector3.zero; }

        void DrawStitches(MeshGenerationContext c)
        {
            var p = c.painter2D; float h = Root.layout.height; p.strokeColor = Ui.Thread; p.lineWidth = 5; p.lineCap = LineCap.Round; for (int i = 0; i < hadStitches; i++) { float x = 62 + i * 54, y = h - 74; p.BeginPath(); p.MoveTo(new Vector2(x - 16, y - 15)); p.LineTo(new Vector2(x + 16, y + 15)); p.Stroke(); p.BeginPath(); p.MoveTo(new Vector2(x + 16, y - 15)); p.LineTo(new Vector2(x - 16, y + 15)); p.Stroke(); }
        }

        // ---------- learning ----------

        void Say(string title, string text) { teachTitle.Put(title); teachText.Put(text); teachText.Show(text.Length > 0); teach.Show(true); }

        /// <summary>The lesson in the break room. Every step ends when you have done it.</summary>
        void Lesson()
        {
            float dt = Time.deltaTime; float moved = Vector3.Distance(me.transform.position, lastAt); lastAt = me.transform.position; if (moved > 1f) moved = 0; string suit = Keys.Show(Keys.Suit);
            switch (lesson)
            {
                case 0: Say(Keys.Pad ? "Walk with the left stick, look with the right" : "Walk with " + Keys.Show(Keys.Move) + ", look with the mouse", "Your crew has one night. Finish the work orders, bring everybody back to the car, and be gone before six."); walked += moved; if (walked > 3.5f) lesson++; break;
                case 1: Say("Hold " + suit + " to climb into your suit", "Mr. Hush, the foreman, walks here at night. He takes people. He does not take suits."); if (me.Suit.Value) { lesson++; still = 0; } break;
                case 2: still = moved < 0.004f ? still + dt : 0; Say("Now stand completely still", "He checks his stock. A suit that moves while he looks at it is not a suit."); ring.Set(Mathf.Clamp01(still / 2.5f)); if (still > 2.5f) lesson++; break;
                case 3: Say("Hold " + suit + " to climb out again", "Inside you have about one minute of air. You can only work, run and use your flashlight without the suit."); if (!me.Suit.Value) lesson++; break;
                case 4: Say("Hold " + Keys.Show(Keys.Order) + " to read your work order", Rules.Help ? "It says what to do. While you hold it, red marks show you where." : "It says what to do. The signs over the doors tell you where you are."); if (me.OrderUp) looked += dt; if (looked > 1f) lesson++; break;
                default: Say("Clock in at the time clock", PlayerAvatar.Players.Count >= Crew.Me.State.mates.Count ? "The shift starts when you do." : "Wait for your friends first. " + PlayerAvatar.Players.Count + " of " + Crew.Me.State.mates.Count + " are here."); break;
            }
        }

        void Learn(bool on)
        {
            if (!on) return; var h = Monster.Closest(me.transform.position); float d = h == null ? 99f : Vector3.Distance(h.transform.position, me.transform.position); var way = g.last as ExitOrder; string suit = Keys.Show(Keys.Suit); float run = (float)(g.Now - g.StartedAt.Value);
            if (!g.Power.Value && run > 7f && !me.Torch.Value) Tip("Press " + Keys.Show(Keys.Light) + " for your flashlight", "", "torch"); if (me.Has(ItemKind.Fuse) is Item part) Tip(part.Honks ? "That is his nose" : "That is one of his eyes", part.Honks ? "Merry wants it back. You can run with it, but it honks." : "Merry stands in the sewing hall. Put it back where it belongs.", "fuse"); if (me.HiddenIn is Strap) Tip("You hang like a costume", "Press " + Keys.Show(Keys.Use) + " to let go. When he is close, keep completely still: no steps, no quick looks.", "rail"); if (me.Worn != null) Tip("You wear a giant head", "You see little, and you do not fit through a door upright. Crouch, or press " + Keys.Show(Keys.Drop) + " to take it off.", "mask"); if (me.Stain.Value > 0) Tip("It does not come off", "Wash at the long sink next to the clock corridor. Or stay colorful.", "stain");
            if (h != null && !me.Suit.Value && me.State.Value == Fate.Free && d < 22f) Tip("He is in the building", "Hold " + suit + " to put on your suit and stand still when he looks at you. Or hide in a locker. He never opens one unless he saw you go in.", "here"); if (me.Inspected.Value) Tip("Do not move", "", "still"); if (Monster.Hunted(me) && me.HiddenIn == null) Tip("Run", "Get around a corner, shut a door behind you, then hide where he did not see you go.", "run");
            if (me.Suit.Value && me.Air.Value < 0.3f) Tip("Your air runs out", "Find a quiet corner and hold " + suit + " to climb out.", "air"); if (g.Trips.Value > 0 && told.Add("sneeze")) Tip("He sneezed", "Everybody in the building heard that." + (Rules.Help ? " Add up the numbers on his teeth before you honk his nose." : "")); foreach (var w in Worker.All) if (w.Doing.Value == 2 && w.Seen.Value == me.NetworkObjectId) { Tip("The empty suit sees your face", "Put on your suit or get out of its sight, or it will scream.", "worker"); break; }
            if (g.Power.Value && run > 40f && g.Order is PinOrder) Tip("They only move when nobody looks", "Walk backwards. Watch them.", "pins"); if (g.State.Value == Phase.Escape && way != null) Tip("Everybody to the loading dock", "The big door is slow and very loud. Be ready to hide while it opens. Your car is right behind it.", "exit"); if (g.State.Value == Phase.Escape && me.Seat == Van.Driver && way != null && !way.Started) Tip("Press " + Keys.Show(Keys.Move, 1) + " to start the engine", "It takes a moment. Who is not in the car stays here.", "crank"); else if (g.State.Value == Phase.Escape && me.Riding && me.Seat != Van.Driver && way != null && way.van.At(0) == null) Tip("Somebody has to drive", "Press " + Keys.Show(Keys.Use) + " to get out again.", "wheel"); foreach (var p in PlayerAvatar.Players) if (p != me && p.State.Value == Fate.Hook) Tip("Cut " + p.Called + " down", "The fitting room is north of the sewing hall. Hold " + Keys.Show(Keys.Use) + " on your friend.", "friend");
        }
        void Tips()
        {
            if (tipUntil > 0) { bool done = me.Torch.Value && teachTitle.text.EndsWith("flashlight") || g.last is ExitOrder { Started: true } && teachTitle.text.EndsWith("engine"); if (Time.time < tipUntil && !done) return; tipUntil = 0; teach.Show(false); } if (tips.Count == 0 || me.Scared || callUntil > 0 && callUntil - Time.time > 0.5f) return; var (a, b) = tips.Dequeue(); Say(a, b); tipUntil = Time.time + 3.2f + (a.Length + b.Length) * 0.045f;
        }
    }
}
