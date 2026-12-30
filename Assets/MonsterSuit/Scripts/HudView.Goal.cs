using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>
    /// The part of the screen that answers a new player's questions: what do I do now, where is it, did that work, does he see me, how many stitches
    /// are left, how late is it. Every line is short, comes when something changes, and goes away again. None of it comes up while he hunts you.
    /// </summary>
    public partial class HudView
    {
        readonly Todo step = new Todo(), other = new Todo(); readonly List<Line> was = new List<Line>(); readonly string[] briefs = { "", "", "", "" }; WorkOrder lastOrder; string lastGoal = "", lastRoom = "", roomNow = ""; readonly HashSet<string> seenRooms = new HashSet<string>();
        float goalUntil, doneUntil, goalShown, goalTick, signUntil, senseUntil, checkedAt = -9f, huntedAt = -9f, stitchUntil, hushTip, joinedAt = -1; int warned; bool wasHunted, wasChecked, wasSeen, sayHunt, sayCheck, saySeen, met, howOn; float seenAt_ = -9f; (string small, string big, string text, float seconds)? later;
        Label jobDone, jobPlate, jobRoom, jobWay, jobHow, jobNote, signNo, signName, senseBig, senseSmall, stitchText; VisualElement jobPlace, sign, sense;

        void Build()
        {
            jobDone = Ui.Text(job, "", "jobdone"); jobDone.PlaceBehind(jobTitle); jobPlace = Ui.Box(job, "jobplace"); jobPlate = Ui.Text(jobPlace, "", "plate"); jobRoom = Ui.Text(jobPlace, "", "jobroom"); jobWay = Ui.Text(job, "", "jobway"); jobHow = Ui.Text(job, "", "jobhow"); jobNote = Ui.Text(job, "", "jobnote"); var key = jobKeyCap.parent; key.RemoveFromHierarchy(); job.Add(key);
            sign = Ui.Box(Root, "roomsign"); var s = Ui.Box(sign, "roomplate"); signNo = Ui.Text(s, "", "roomno"); signName = Ui.Text(s, "", "roomname"); sign.style.opacity = 0; sense = Ui.Box(Root, "sense"); senseBig = Ui.Text(sense, "", "sensebig"); senseSmall = Ui.Text(sense, "", "sensesmall"); sense.Show(false); stitchText = Ui.Text(Root, "", "stitchtext"); stitchText.Show(false);
        }
        void FreshGoal() { lastOrder = null; lastGoal = lastRoom = roomNow = ""; goalUntil = doneUntil = goalShown = signUntil = senseUntil = stitchUntil = hushTip = 0; joinedAt = -1; warned = 0; wasHunted = wasChecked = wasSeen = met = howOn = false; checkedAt = huntedAt = seenAt_ = -9f; later = null; was.Clear(); seenRooms.Clear(); sign.style.opacity = 0; sense.Show(false); for (int i = 0; i < 4; i++) briefs[i] = ""; }

        /// <summary>He is after this player, or stands in front of them. Nothing may cover the picture now.</summary>
        bool Chased => me != null && me.State.Value == Fate.Free && (Monster.Hunted(me) || me.Inspected.Value);
        /// <summary>Whoever is out sees the goal of the friend they watch.</summary>
        PlayerAvatar Eyes => me.InPlay ? me : me.Watched;

        // ---------- the line that says what to do ----------

        static string Plain(string s) => Regex.Replace(s, @"\d+", "#"); static readonly Regex count = new Regex(@"(\d+) of (\d+)");
        void Order(bool on)
        {
            teach.style.opacity = me.OrderUp ? 0f : 1f; var who = Eyes; var o = g.Order; if (!on || who == null || o == null) { job.Show(false); goalShown = 0; return; }
            if (Time.time >= goalTick)
            {
                goalTick = Time.time + 0.15f; step.Clear(); o.Next(who, step); bool last = g.State.Value == Phase.Escape, first = lastOrder != o; Finished(o, first);
                jobTitle.Put(o is Arrival ? o.title.ToUpperInvariant() : last ? "ALL JOBS DONE  -  " + o.title.ToUpperInvariant() : "JOB " + (g.Current.Value + 1) + " OF " + g.Orders.Value + "  -  " + o.title.ToUpperInvariant()); jobStep.Put(step.Text);
                bool here = step.rooms.Count == 1 && Map.At(who.transform.position + Vector3.up) is { } r && r.name == step.rooms[0], one = step.rooms.Count == 1 && Map.No(step.rooms[0]) > 0; jobPlace.Show(step.rooms.Count > 0); jobPlate.Show(one); if (one) jobPlate.Put(Map.No(step.rooms[0]).ToString()); jobRoom.Put((step.rooms.Count > 1 ? "Look here:  " + step.Where : one ? Map.Get(step.rooms[0]).title : step.Where) + (here && one ? "  (you are here)" : "")); jobWay.Put(here ? "" : step.Way); jobWay.Show(jobWay.text.Length > 0);
                string goal = o.title + step.text + step.Where; if (goal != lastGoal) { lastGoal = goal; goalUntil = Time.time + 11f; string id = "how-" + step.pic; howOn = Rules.Help && !(o is Arrival) && step.how.Length > 0 && O.Knows(id) < 1 && me.InPlay; if (howOn) { O.Learnt(id); goalUntil += 5f; } }
                bool how = step.how.Length > 0 && (howOn || g.Stuck.Value >= 2); jobHow.Show(how); if (how) jobHow.Put(step.how); bool late = g.State.Value != Phase.Lobby && g.Hour >= 5f; string note = step.note; if (late) note = BoardView.Clock(g) + ".  Be in the car before 6.  " + note; jobNote.Show(note.Length > 0); jobNote.Put(note); jobKeyCap.Put(Keys.Show(Keys.Order)); jobKeyCap.parent.Show(me.InPlay);
                if (g.Stuck.Value >= 2 || last || late || !me.InPlay) goalUntil = Mathf.Max(goalUntil, Time.time + 1f);
                foreach (var p in PlayerAvatar.Players) { int n = p.Number.Value & 3; if (p == me || !p.InPlay || g.State.Value == Phase.Lobby) { briefs[n] = ""; continue; } other.Clear(); o.Next(p, other); briefs[n] = other.brief; }
            }
            if (me.OrderUp) goalUntil = Mathf.Max(goalUntil, Time.time + 5f); if (Chased && g.State.Value != Phase.Escape) goalUntil = Mathf.Max(goalUntil, Time.time + 4f); jobDone.Show(Time.time < doneUntil);
            bool show = Time.time < goalUntil && !me.OrderUp && callUntil <= 0 && (!Chased || g.State.Value == Phase.Escape) && me.State.Value != Fate.Hook && me.State.Value != Fate.Rail; goalShown = Mathf.MoveTowards(goalShown, show ? 1f : 0f, Time.deltaTime * (show ? 4f : 1.6f)); job.Show(goalShown > 0.01f); job.style.opacity = goalShown;
        }

        /// <summary>Something on the list was just finished, by anybody. Everybody hears it and reads what it was.</summary>
        void Finished(WorkOrder o, bool first)
        {
            lines.Clear(); o.Lines(lines); string news = null; if (!first) foreach (var l in lines)
                {
                    string plain = Plain(l.text); foreach (var b in was) { if (b.done || Plain(b.text) != plain) continue; var m = count.Match(l.text); var n = count.Match(b.text); if (l.done) news = l.text; else if (m.Success && n.Success && int.Parse(m.Groups[1].Value) > int.Parse(n.Groups[1].Value)) news = l.text; break; }
                }
            was.Clear(); was.AddRange(lines); lastOrder = o; if (news == null) return; jobDone.Put("DONE:  " + news); doneUntil = Time.time + 5f; goalUntil = Mathf.Max(goalUntil, Time.time + 9f); if (!(o is Arrival)) Sfx.Here("found", 0.45f);
        }

        // ---------- the name of the room ----------

        /// <summary>The sign of a room, when you come in for the first time tonight.</summary>
        void Sign(bool on)
        {
            float dt = Time.deltaTime; if (on) { var r = Map.At(me.transform.position + Vector3.up); string n = r != null && !r.secret && Map.No(r.name) > 0 ? r.name : ""; if (n != lastRoom) signUntil = Mathf.Min(signUntil, Time.time); if (n != roomNow) roomNow = n; else if (n != lastRoom && n != "") { lastRoom = n; if (seenRooms.Add(n) && !Chased) { signNo.Put(Map.No(n).ToString()); signName.Put(r.title); signUntil = Time.time + 3f; } } }
            float want = on && Time.time < signUntil && callUntil <= 0 && !Chased ? 1f : 0f; float now = sign.resolvedStyle.opacity; if (float.IsNaN(now)) now = 0; sign.style.opacity = Mathf.MoveTowards(now, want, dt * 3f);
        }

        // ---------- what he thinks of you ----------

        static readonly bool noGoal = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-msnogoal") >= 0; void Say(string big, string small, float seconds, bool red) { senseBig.Put(big); senseSmall.Put(small); senseSmall.Show(small.Length > 0); senseBig.EnableInClassList("red", red); senseUntil = Time.time + seconds; }
        /// <summary>On Normal and Hard each of these lines comes only the first two times, counted over all nights. After that you have to read him yourself. Easy always has them.</summary>
        static bool Tells(string id) { id = "he-" + id; if (Crew.Me.State.level == Level.Calm) return true; if (O.Knows(id) >= 2) return false; O.Learnt(id); Options.Save(); return true; }
        /// <summary>Seen, being checked, hunted, safe again. His strange moments are left alone: nobody explains those.</summary>
        void Sense(bool on)
        {
            bool free = on && me.State.Value == Fate.Free && !me.Scared; if (!free) { sense.Show(false); wasHunted = wasChecked = wasSeen = false; return; } bool hunted = Monster.Hunted(me), check = me.Inspected.Value; bool stares = false; foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && m.Stare.Value == me.NetworkObjectId && !(m is Hush { Doing: { Value: { what: not Odd.None } } })) stares = true;
            if (hunted) { if (!wasHunted) sayHunt = Tells("hunts"); huntedAt = Time.time; if (sayHunt) Say("HE IS AFTER YOU", me.HiddenIn != null ? "" : "Get out of his sight, then hide", 0.3f, true); } else if (check) { if (!wasChecked) sayCheck = Tells("checks"); checkedAt = Time.time; if (sayCheck) Say("HE CHECKS YOU", "Do not move", 0.3f, true); }
            else if (wasChecked && Time.time - checkedAt > 0.35f) { wasChecked = false; if (Tells("believes")) Say("HE BELIEVES YOU", "You are safe for now", 3f, false); return; } else if (wasHunted && Time.time - huntedAt > 0.5f) { wasHunted = false; if (Tells("lost")) Say("HE LOST YOU", "He still looks for you. Stay quiet", 3.5f, false); }
            else if (stares) { if (!wasSeen) saySeen = Tells("sees"); if (saySeen) Say("HE SEES SOMETHING", me.Suit.Value ? "Stand still" : "Get out of his sight", 0.3f, true); } if (stares) { wasSeen = true; seenAt_ = Time.time; } else if (Time.time - seenAt_ > 1f) wasSeen = false; if (hunted) wasHunted = true; if (check) wasChecked = true; if (hunted) wasChecked = false; sense.Show(Time.time < senseUntil);
        }

        // ---------- stitches ----------

        /// <summary>How many are left, as a row of stitches, and in words whenever it matters.</summary>
        void Stitches(bool on)
        {
            int all = g.Rules.Stitches, left = me.Left, key = all * 100 + left; if (hadStitches != key) { if (hadStitches != 0) stitchUntil = Time.time + 8f; hadStitches = key; stitches.MarkDirtyRepaint(); } stitches.Show(on); bool hook = me.State.Value == Fate.Hook || me.State.Value == Fate.Rail; bool words = on && !me.Scared && (Time.time < stitchUntil || me.OrderUp || hook); stitchText.Show(words); if (!words) return;
            stitchText.Put(left == 1 ? "1 stitch left. At zero you are out" : left + " stitches left. At zero you are out"); stitchText.style.left = 62 + all * 54 - 8;
        }
        void DrawStitches(MeshGenerationContext c)
        {
            if (g == null || me == null) return; var p = c.painter2D; float h = Root.layout.height; int all = hadStitches / 100, left = hadStitches % 100; p.lineCap = LineCap.Round; for (int i = 0; i < all; i++)
            {
                float x = 62 + i * 54, y = h - 74; void Bar(float x0, float y0, float x1, float y1) { p.BeginPath(); p.MoveTo(new Vector2(x + x0, y + y0)); p.LineTo(new Vector2(x + x1, y + y1)); p.Stroke(); }
                if (i < left) { p.strokeColor = new Color(0, 0, 0, 0.45f); p.lineWidth = 8; Bar(-13, -12, 13, 12); Bar(13, -12, -13, 12); p.strokeColor = Ui.Bone; p.lineWidth = 4.5f; Bar(-13, -12, 13, 12); Bar(13, -12, -13, 12); }
                else { p.strokeColor = Ui.Thread; p.lineWidth = 3.5f; Bar(-13, -12, -5, -5); Bar(5, 5, 13, 12); Bar(13, -12, 6, -6); Bar(-6, 6, -13, 12); } // torn: only the loose ends are left
            }
        }

        // ---------- the time, and whoever comes late ----------

        void Clocks()
        {
            float hour = g.Hour; int want = hour >= 5.65f ? 3 : hour >= 5f ? 2 : hour >= 4f ? 1 : 0; if (joinedAt < 0) { joinedAt = Time.time; warned = want; if (g.Now - g.StartedAt.Value > 25 && g.Order is { } o && me.InPlay) Call(g.State.Value == Phase.Escape ? "THE NIGHT IS ALMOST OVER" : "YOU ARE ON THE NIGHT SHIFT", o.title, o.Task, 9f); }
            if (want <= warned || Chased || me.Scared || callUntil > 0) return; warned = want; int left = Mathf.CeilToInt((6f - hour) / 6f * g.Length.Value / 60f); string min = left <= 1 ? "About one minute" : "About " + left + " minutes"; bool escape = g.State.Value == Phase.Escape; Sfx.Here("chime", 0.8f); int jobs = g.Orders.Value - g.Current.Value;
            Call(want == 1 ? "4 AM" : want == 2 ? "5 AM" : BoardView.Clock(g), want == 1 ? "Two hours left" : want == 2 ? "One hour left" : "Almost six", min + ". " + (escape ? "Get to the car and drive out of the gate." : jobs == 1 ? "One job left, then the way out." : jobs + " jobs left, then the way out.") + (want > 1 ? " Whoever is inside at six stays here." : ""), 6f);
        }

        // ---------- short explanations ----------

        /// <summary>His warnings are explained one at a time, with some quiet in between.</summary>
        void Warning(string title, string text, string id) { if (Time.time < hushTip || Chased || told.Contains(id)) return; int n = tips.Count; Tip(title, text, id); if (tips.Count > n) hushTip = Time.time + 22f; }

        void Learn(bool on)
        {
            if (!on) return; var h = Monster.Closest(me.transform.position); if (h != null && h.Away) h = null; float d = h == null ? 99f : Vector3.Distance(h.transform.position, me.transform.position); string suit = Keys.Show(Keys.Suit), use = Keys.Show(Keys.Use); float run = (float)(g.Now - g.StartedAt.Value);
            if (!g.Power.Value && run > 9f && !me.Torch.Value) Tip("Press " + Keys.Show(Keys.Light) + " for your flashlight", "", "torch"); if (run > 14f && Crew.Me.State.mates.Count > 1) Tip("Split up", "Everybody gets a different part to do. The list on the right shows who does what.", "split"); if (me.Has(ItemKind.Fuse) is { Honks: true }) Tip("His nose honks", "When you run with it, everybody can hear you.", "fuse");
            if (me.Running && g.Power.Value && O.Knows("run") < 1) Tip("He hears you run", "Running is loud, and he comes to look. Walk when he may be close, or crouch: that makes almost no sound.", "run");
            if (me.HiddenIn is Strap) Tip("You hang like a costume", "Press " + use + " to let go. When he is close, keep completely still: no steps, no quick looks.", "rail"); if (me.Worn != null) Tip("You wear a giant head", "Crouch at doors: " + Keys.Show(Keys.Crouch) + ". Press " + Keys.Show(Keys.Drop) + " to take it off.", "mask"); if (me.Stain.Value > 0) Tip("The color stays on you", "Wash it off in the washroom (3), or stay colorful. It does no harm.", "stain");
            if (h != null) met = true; else if (met) Warning("Mr. Hush will be back", "You have three choices then. Hold " + suit + " for your suit and stand still. Or hide in a locker before he sees you. Or run out of his sight.", "here"); if (me.Mark > 0) Warning("A burnt spot in the corner", "It means he is coming. The faster it flashes, the closer he is.", "mark"); if (h != null && d < 15f && g.Power.Value) Warning("The factory has gone quiet", "That happens when he is near. Listen for his steps and his scissors.", "quiet");
            if (h != null) foreach (var q in Door.All) if (q.Trembles && Vector3.Distance(q.transform.position, me.transform.position) < 7f) { Warning("The door trembles", "He stands behind it and listens. Do not open it.", "door"); break; }
            if (me.Suit.Value && me.Air.Value < 0.3f) Tip("Your air runs out", "Go where he cannot see you and hold " + suit + " to climb out. When it is empty you cough, and he hears it.", "air"); foreach (var w in Worker.All) if (w.Doing.Value == 2 && w.Seen.Value == me.NetworkObjectId) { Tip("The empty suit sees your face", "Put on your suit or get out of its sight, or it screams and calls him.", "worker"); break; }
            if (g.Trips.Value > 0) Tip("He sneezed", "The sum on his teeth was wrong, and everybody in the building heard it. Add up the numbers before you press his nose.", "sneeze");
        }
    }
}
