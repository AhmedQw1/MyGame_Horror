import fs from 'fs'; import {ed} from '../after50/ed.mjs'
const f='st2/Assets/MonsterSuit/Scripts/HudView.cs'; let t=fs.readFileSync(f,'utf8').replace(/\r\n/g,'\n')
const cut=(a,b)=>{const i=t.indexOf(a), j=t.indexOf(b,i); if(i<0||j<0) throw new Error(a.slice(0,50)); t=t.slice(0,i)+t.slice(j)}
cut('        void Order(bool on)\n','        void Team()\n'); cut('        void DrawStitches(','        // ---------- learning ----------'); cut('        void Learn(bool on)\n','        void Tips()\n')
fs.writeFileSync(f,t)
ed('Scripts/HudView.cs',[[`public class HudView`,`public partial class HudView`],
[`Ui.Text(k, "Work order and the way there", "dim").style.fontSize = 20;`,`Ui.Text(k, "Work order and map", "dim").style.fontSize = 20;`],[`            GameDirector.Said += OnSaid;`,`            Build(); GameDirector.Said += OnSaid;`],
[`lesson = O.taught ? 5 : 0; lessonDone = false;`,`FreshGoal(); lesson = O.taught ? Ready : 0; lessonDone = false; lit = false;`],
[`Call(rest == d.last.title ? "THE LAST ORDER" : "WORK ORDER " + Math.Max(1, Number(d, rest)) + " OF " + d.Orders.Value, rest, why, seconds);`,`bool last = rest == d.last.title; Call(last ? "ALL JOBS DONE" : "JOB " + Math.Max(1, Number(d, rest)) + " OF " + d.Orders.Value, last ? "Get out of here" : rest, why, last ? 9f : 7f);`],
[`why = q.reason; foreach (var q in d.others) if (q.title == rest) why = q.reason;`,`why = q.Task.Length > 0 ? q.Task : q.reason; foreach (var q in d.others) if (q.title == rest) why = q.Task.Length > 0 ? q.Task : q.reason;`],
[`Call("HE HAS SOMEONE", rest, "Hanging in the fitting room. You can cut your friend down.", seconds); else if (kind == "LOST") Call("LOST", rest, "Sewn in. One more suit walks the floor now.", seconds); else Tip(rest, "");`,`Call("HE HAS CAUGHT", rest, "Go to room 5, the fitting room, and hold " + Keys.Show(Keys.Use) + " on your friend to cut them down.", 7f, true); else if (kind == "LOST") Call("OUT FOR TONIGHT", rest, "No stitches left. One more empty suit walks around now.", seconds); else if (kind == "SHOW") Call("OPTIONAL: THE SHOW", "On stage in " + Mathf.CeilToInt(Show.Call) + " seconds", "Stage, room 16. Wear your suit, stay in your light, stop when the music stops, and crouch at the end. A good show mends one stitch. Or use the time and work.", 9f); else Tip(rest, "");`],
[`        void Call(string small, string big, string text, float seconds) {`,`        /// <summary>A large message. While he hunts you it waits, unless it is about that.</summary>
        void Call(string small, string big, string text, float seconds, bool now = false) { if (!now && Chased) { later = (small, big, text, seconds); return; }`],
[`            if (now > 0 && !O.marksKnown && O.taught) { O.marksKnown = true; Options.Save(); Tip("He is coming", "The round mark in the corner announces him, like the next reel in an old cinema. The quicker it comes back, the closer he is. Then listen for his steps and his scissors."); }
`,``],
[`/// <summary>A short piece of help. Every one is shown once per night.</summary>
        void Tip(string title, string text, string id = null) { if (id != null && (!Rules.Help || !told.Add(id))) return; tips.Enqueue((title, text)); }`,`/// <summary>A short piece of help. Everybody gets each one the first time it matters, on every level. With hints it comes a second night, and then never again.</summary>
        void Tip(string title, string text, string id = null) { if (id != null) { if (!told.Add(id) || O.Knows(id) >= (Rules.Help ? 2 : 1)) return; O.Learnt(id); Options.Save(); } tips.Enqueue((title, text)); }`],
[`if (me.HidWatched) Call("HE SAW YOU GO IN", "Get out", "He is coming to open it.", 3f); else Call("HIDDEN", "He did not see you", "He cannot find you in here. Listen, and wait until he has gone.", 3.2f); }`,`if (me.HidWatched) Call("HE SAW YOU GO IN", "Get out", "He is coming to open it.", 3f, true); else Call("HIDDEN", "He did not see you", "He cannot find you in here. Listen, and wait until he has gone.", 3.2f, true); }`],
[`Call("CAUGHT", a, b, 7f); } }`,`Call("CAUGHT", a, b, 7f, true); } } if (later is { } l8 && !Chased && callUntil <= 0) { later = null; Call(l8.small, l8.big, l8.text, l8.seconds); }`],
[`Order((night || coming && trip.Stage.Value == Trip.Out) && play && !paperShown); Team(); Air(play, night);`,`Order((night || coming && trip.Stage.Value == Trip.Out) && !me.Scared && !paperShown && !menu); Sign((night || g.State.Value == Phase.Lobby && !coming) && play && !menu); Sense(night && play && !menu); Stitches(night && play); if (night) Clocks(); Team(); Air(play, night || lesson >= 0 && me.Suit.Value);`],
[`
            if (hadStitches != me.Stitches.Value) { hadStitches = me.Stitches.Value; stitches.MarkDirtyRepaint(); }`,``],
[`(Rules.Help || !O.taught) && !paperShown && spoken.Count == 0)`,`!O.taught && !paperShown)`],[`"Everybody takes a suit from the back of the car."`,`"Then take a suit from the back of the car. " + Keys.Show(Keys.Light) + " is your flashlight."`],
[`"Not with your suit on. Hold " + Keys.Show(Keys.Suit) + " to climb out."`,`"Your suit is in the way. Hold " + Keys.Show(Keys.Suit) + " to take it off"`],
[`voice.Muted(m.number) ? "muted" : s == Fate.Free ? "" : s == Fate.Rail ? "taken away" : s == Fate.Hook ? "on a hook in the fitting room" : s == Fate.Safe ? "outside" : "lost"`,`voice.Muted(m.number) ? "muted" : s == Fate.Free ? Does(p) : s == Fate.Rail ? "is taken away" : s == Fate.Hook ? "hangs in the fitting room (5). Cut them down" : s == Fate.Safe ? "got out" : "is out for tonight"`],
[`        /// <summary>The host has not been heard for a moment.`,`        /// <summary>What a friend is doing: the job item they carry, or their part of the job.</summary>
        string Does(PlayerAvatar p)
        {
            if (p == null || g.State.Value == Phase.Lobby) return p != null && Arrival.Instance is { IsSpawned: true, Stage: { Value: Trip.Out } } a ? a.Has(p) ? "has a suit" : "needs a suit" : ""; if (p == me) return ""; if (g.State.Value == Phase.Escape && p.Riding) return "is in the car"; string b = briefs[p.Number.Value & 3]; return b.Length > 0 ? b : me.InPlay ? "" : "is still inside";
        }

        /// <summary>The host has not been heard for a moment.`],
[`me.State.Value == Fate.Safe ? "You are outside. " + (me.Watched != null ? "Watching " + me.Watched.Called : "") : me.Watched != null ? "You are lost. Watching " + me.Watched.Called : ""`,`(me.State.Value == Fate.Safe ? "You got out. " : "You are out for tonight. ") + (me.Watched != null ? "You watch " + me.Watched.Called + (PlayerAvatar.Players.FindAll(q => q != me && q.InPlay).Count > 1 ? ".  " + Keys.Show(Keys.Use) + ": next friend" : "") : "")`],
[`int left = me.Left - 1; string end = left <= 0 ? "Your last stitch. If you tear loose now, you are lost." : "Costs one stitch. After that you can take " + left + " more."; struggleText.Put("Pull " + (Keys.Pad ? "the left stick from side to side" : Keys.Show(Keys.Move, 3) + " and " + Keys.Show(Keys.Move, 4) + " quickly") + " to tear loose\\n" + end + (PlayerAvatar.Players.Count > 1 ? "\\nOr hold on. A friend can cut you down." : ""));`,`int left = me.Left; bool friends = PlayerAvatar.Players.FindAll(q => q != me && q.State.Value == Fate.Free).Count > 0; string end = left <= 1 ? "This is your last stitch. If you tear it, you are out for tonight." : "That tears 1 of your " + left + " stitches. At zero you are out."; struggleText.Put((Keys.Pad ? "Move the left stick from side to side" : "Press " + Keys.Show(Keys.Move, 3) + " and " + Keys.Show(Keys.Move, 4) + " quickly") + " to break free\\n" + end + (friends ? "\\nOr wait. A friend can cut you down, and that costs nothing." : ""));`],
[`/// <summary>Marks for the next places. You see them while you hold up the order, or after a minute without progress.</summary>`,`/// <summary>Marks for the next places: in the yard, on the way out, and when the crew has been lost for a long while. The rest of the night the room is named, and that is all.</summary>`],
[`bool help = Rules.Help, lost = help && Time.time - stuckSince > 75f; places.Clear(); if (on && help && (me.OrderUp || lost) && g.Order != null) g.Order.Places(places); else if (on && g.Order is Arrival) g.Order.Places(places); else if (g.State.Value == Phase.Lobby && lesson >= 5 && me.InPlay`,`bool lost = Rules.Help && g.Stuck.Value >= 3 && !Chased; places.Clear(); if (on && (lost || g.State.Value == Phase.Escape && !me.Riding || g.Order is Arrival) && g.Order != null) g.Order.Places(places); else if (g.State.Value == Phase.Lobby && lesson >= Ready && me.InPlay`],
[`if (tipUntil > 0) {`,`if (Chased) { if (tipUntil > 0) { tipUntil = 0; teach.Show(false); } return; } if (tipUntil > 0) {`],
[`else { if (lesson >= 0) { lesson = -1; teach.Show(false); if (!O.taught && Session.Instance != null) { O.taught = true; Options.Save(); } }`,`else { if (lesson >= 0) { lesson = -1; teach.Show(false); if (!O.taught && Session.Instance != null) { O.taught = true; Options.Save(); } joinedAt = -1; }`]])
let u=fs.readFileSync(f,'utf8'); const i=u.indexOf('            switch (lesson)\n'), j=u.indexOf('        void Tips()\n')
u=u.slice(0,i)+`            string use = Keys.Show(Keys.Use); if (me.Torch.Value) lit = true; if (lesson == 1 && lit) lesson = 2;
            switch (lesson)
            {
                // One thing at a time. Whoever knows it can go straight to the clock.
                case 0: Say(Keys.Pad ? "Walk with the left stick, look with the right" : "Walk with " + Keys.Show(Keys.Move) + ", look with the mouse", "You know all this? Go to the time clock and begin."); walked += moved; if (walked > 3f) lesson++; break;
                case 1: Say("Press " + Keys.Show(Keys.Light) + " for your flashlight", "Inside it is dark until the first job is done."); break;
                case 2: Say("Hold " + Keys.Show(Keys.Order) + " to read your work order", "It always says what to do now, and where. The numbers are the same as on the door signs."); if (me.OrderUp) looked += dt; if (looked > 1.5f && !me.OrderUp) lesson++; break;
                case 3: Say("Hold " + suit + " to put on your suit", "Mr. Hush, the foreman, walks here at night. He takes people. He does not take suits. Try it now, he is not here yet."); if (me.Suit.Value) { lesson++; still = 0; } break;
                case 4: still = moved < 0.004f ? still + dt : 0; Say("Now stand completely still", "Suit on and standing still: he believes you. Move while he looks, and he knows."); ring.Set(Mathf.Clamp01(still / 2.5f)); if (!me.Suit.Value) lesson = 3; else if (still > 2.5f) { lesson++; looked = 0; } break;
                case 5: looked += dt; Say("Watch your air", "The line below is your air. When it is empty you cough, and he hears you."); if (looked > 5f || !me.Suit.Value) lesson++; break;
                case 6: Say("Hold " + suit + " to take the suit off", "You need free hands to work. Your air comes back outside of the suit."); if (!me.Suit.Value) lesson++; break;
                default: Say("Put your card into the time clock: hold " + use, PlayerAvatar.Players.Count >= Crew.Me.State.mates.Count ? "Then the shift starts. A map of the factory hangs on the wall." : "Wait for your friends first. " + PlayerAvatar.Players.Count + " of " + Crew.Me.State.mates.Count + " are here."); break;
            }
        }
        /// <summary>The lesson is over and only the clock is left.</summary>
        const int Ready = 7; bool lit;

`+u.slice(j); fs.writeFileSync(f,u)
