import {edit} from './edit.mjs';
edit('HudView.cs',[
[`        void OnSpeech(Speech.Line line) { var l`,`        void OnSpeech(Speech.Line line) { if (!O.captions) return; var l`],
[`        /// <summary>What people say is always written down, with or without captions.</summary>
        void OnTalk(string who, string text, float seconds) { var l`,`        /// <summary>What people say is written down, unless somebody switched that off. Sounds have their own switch.</summary>
        void OnTalk(string who, string text, float seconds) { if (!O.captions) return; var l`],
[`if (!O.captions || Camera.main == null) return;`,`if (!O.soundCaptions || Camera.main == null) return;`],
[`"He cannot find you in here. Listen, and wait until he has gone."`,`"Listen, and wait."`],
[`stop when the music stops, and crouch at the end.`,`stop when the music stops, and bow at the end.`],
[`if (lesson >= 0) { lesson = -1; teach.Show(false); if (!O.taught && Session.Instance != null) { O.taught = true; Options.Save(); } joinedAt = -1; }`,`if (lesson >= 0) { if (Clock() is { } c && c.By.Value == me.NetworkObjectId) Taught(); /* whoever starts the shift has decided to skip the rest */ lesson = -1; teach.Show(false); if (me.Learning.Value) me.Learning.Value = false; joinedAt = -1; }`],
[`(me.Watched != null ? "You watch "`,`(g.Holding.Value > 0 ? "A friend dropped out. The night waits for them: " + g.Holding.Value : me.Watched != null ? "You watch "`],
[`        Vector3 ClockAt() { foreach (var i in Interactable.Everything) if (i is TimeClock c) return c.Point; return Vector3.zero; }`,`        static TimeClock Clock() { foreach (var i in Interactable.Everything) if (i is TimeClock c) return c; return null; }
        static Vector3 ClockAt() => Clock() is { } c ? c.Point : Vector3.zero;`],
[`        /// <summary>The lesson in the break room. Every step ends when you have done it.</summary>`,`        /// <summary>You finished the lesson, or skipped it yourself. A friend who starts the shift does not count: then it comes again on your next night.</summary>
        static void Taught() { if (O.taught) return; O.taught = true; Options.Save(); }
        double askedAt = -99;
        /// <summary>The lesson in the break room. Every step ends when you have done it.</summary>`],
[`if (me.Torch.Value) lit = true; if (lesson == 1`,`bool learns = lesson < Ready; if (me.Learning.Value != learns) me.Learning.Value = learns; var clock = Clock(); if (clock != null && clock.Asked.Value != askedAt) { askedAt = clock.Asked.Value; if (learns && clock.Sure) Call("YOUR FRIENDS ARE READY", "They want to start", "Finish the lesson, or hold your card in the time clock to skip it.", 5f); }
            if (me.Torch.Value) lit = true; if (lesson == 1`],
[`                default: Say("Put your card into the time clock: hold " + use, PlayerAvatar`,`                default: Taught(); string slow = TimeClock.Learning(me); Say("Put your card into the time clock: hold " + use, slow.Length > 0 ? "Still in the first lesson: " + slow + ". Hold a second time to start anyway." : PlayerAvatar`],
]);
edit('HudView.Goal.cs',[
[`int warned; bool wasHunted, wasChecked, howOn;`,`int warned; bool wasHunted, wasChecked, wasSeen, sayHunt, sayCheck, saySeen, met, howOn; float seenAt_ = -9f;`],
[`wasHunted = wasChecked = howOn = false; checkedAt = huntedAt = -9f;`,`wasHunted = wasChecked = wasSeen = met = howOn = false; checkedAt = huntedAt = seenAt_ = -9f;`],
[`        /// <summary>Seen, being checked, hunted, safe again. His`,`        /// <summary>On Normal and Hard each of these lines comes only the first two times, counted over all nights. After that you have to read him yourself. Easy always has them.</summary>
        static bool Tells(string id) { id = "he-" + id; if (Crew.Me.State.level == Level.Calm) return true; if (O.Knows(id) >= 2) return false; O.Learnt(id); Options.Save(); return true; }
        /// <summary>Seen, being checked, hunted, safe again. His`],
[`if (!free) { sense.Show(false); wasHunted = wasChecked = false; return; }`,`if (!free) { sense.Show(false); wasHunted = wasChecked = wasSeen = false; return; }`],
[`if (hunted) { huntedAt = Time.time; Say(`,`if (hunted) { if (!wasHunted) sayHunt = Tells("hunts"); huntedAt = Time.time; if (sayHunt) Say(`],
[`else if (check) { checkedAt = Time.time; Say(`,`else if (check) { if (!wasChecked) sayCheck = Tells("checks"); checkedAt = Time.time; if (sayCheck) Say(`],
[`{ wasChecked = false; Say("HE BELIEVES YOU"`,`{ wasChecked = false; if (Tells("believes")) Say("HE BELIEVES YOU"`],
[`{ wasHunted = false; Say("HE LOST YOU"`,`{ wasHunted = false; if (Tells("lost")) Say("HE LOST YOU"`],
[`else if (stares) Say("HE SEES SOMETHING", me.Suit.Value ? "Stand still" : "Get out of his sight", 0.3f, true);`,`else if (stares) { if (!wasSeen) saySeen = Tells("sees"); if (saySeen) Say("HE SEES SOMETHING", me.Suit.Value ? "Stand still" : "Get out of his sight", 0.3f, true); } if (stares) { wasSeen = true; seenAt_ = Time.time; } else if (Time.time - seenAt_ > 1f) wasSeen = false;`],
[`if (h != null) Warning("Mr. Hush is in the building", "You have three choices. Hold "`,`if (h != null) met = true; else if (met) Warning("Mr. Hush will be back", "You have three choices then. Hold "`],
[`            if (me.HiddenIn is Strap) Tip(`,`            if (me.Running && g.Power.Value && O.Knows("run") < 1) Tip("He hears you run", "Running is loud, and he comes to look. Walk when he may be close, or crouch: that makes almost no sound.", "run");
            if (me.HiddenIn is Strap) Tip(`],
]);
edit('Options.cs',[
[`captions = true, calmLights`,`captions = true, soundCaptions = false, calmLights`],
[`                if (now.written < 60) { now.written = 60; now.help = true; now.dyeNames = true; now.captions = true; if (!Untouched) Save(); }`,`                // In 0.6.1 captions became two switches. What people say is on for everybody, the sounds are off once: they told you where he is, through every wall.
                if (now.written < 61) { if (now.written < 60) { now.help = true; now.dyeNames = true; } now.captions = true; now.soundCaptions = false; now.written = 61; if (!Untouched) Save(); }`],
[`o.music = d.music; o.quietAway`,`o.music = d.music; o.captions = d.captions; o.soundCaptions = d.soundCaptions; o.quietAway`],
[`o.marks = d.marks; o.captions = d.captions; o.calm`,`o.marks = d.marks; o.calm`],
]);
edit('SettingsView.cs',[
[`v => O.master = v, 0, 1, 0.01f, Percent); Section("Mix");`,`v => O.master = v, 0, 1, 0.01f, Percent);
            Section("Captions"); Switch("Captions for speech", "Writes down what the radio, Merry and your crew say.", () => O.captions, b => O.captions = b); Switch("Captions for sounds", "For players who cannot hear well. Writes down steps, doors and Mr. Hush, with an arrow to where it comes from, also through walls. That makes the game easier and less scary.", () => O.soundCaptions, b => O.soundCaptions = b);
            Section("Mix");`],
[` Switch("Captions for sounds", "Writes down what you hear and where it comes from.", () => O.captions, b => O.captions = b);`,``],
]);
