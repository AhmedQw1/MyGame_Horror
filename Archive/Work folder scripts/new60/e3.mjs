import {ed} from '../after50/ed.mjs'
ed('Scripts/Online/Rules.cs',[[`"Three orders, a longer night, and you can tear loose three times. He is slower to notice, and hints show you the way."`,`"Best for a first night. Three jobs, more time, four stitches. He notices you later, and hints help you."`],
[`"Five orders, less time, and you can tear loose only once. He notices faster and comes back sooner. No hints."`,`"For crews who know the factory. Five jobs, less time, two stitches. He notices you sooner. Goals, but no hints."`],
[`"Four orders. You can tear loose twice. The way it is meant to be. Hints are off until you switch them on in the settings."`,`"The way it is meant to be. Four jobs, three stitches. Hints are on. You can switch them off in the settings."`],
[`/// <summary>Whether you get hints tonight: the next step on the screen, the marks that show the way, and the small print of the work order.</summary>`,`/// <summary>Whether you get hints tonight: tips the second time as well, reminders, and a mark when the crew is lost. The goal, the work order, the map and the first warning of each kind are there on every level.</summary>`]])
ed('Scripts/Options.cs',[[`public bool help = false,`,`public bool help = true,`],[`dyeNames = false;`,`dyeNames = true;`],[`        public bool taught;
`,`        public bool taught;
        /// <summary>How often each short explanation was shown, like "steps:1;hook:2". So nobody is taught the same thing again and again.</summary>
        public string knows = "";
        public int Knows(string id) { foreach (var s in knows.Split(';')) if (s.StartsWith(id + ":", StringComparison.Ordinal)) return int.TryParse(s.Substring(id.Length + 1), out int n) ? n : 0; return 0; }
        public void Learnt(string id) { int n = Knows(id); var all = new List<string>(knows.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)); all.RemoveAll(s => s.StartsWith(id + ":", StringComparison.Ordinal)); all.Add(id + ":" + (n + 1)); knows = string.Join(";", all); }
        /// <summary>The first lesson and all short explanations from the beginning.</summary>
        public void Forget() { taught = false; marksKnown = false; knows = ""; }
        /// <summary>For which version these settings were written. 0 is everything before 0.6.0.</summary>
        public int written;
`],[`now = new OptionData(); }
                return now;`,`now = new OptionData(); }
                // Until 0.6.0 hints were off on Normal, and most people never found the switch. They are switched on once. Whoever switches them off after that keeps it that way.
                if (now.written < 60) { now.written = 60; now.help = true; now.dyeNames = true; if (!Untouched) Save(); }
                return now;`]])
ed('Scripts/PlayerAvatar.cs',[[`(night && !Gone && !Show.Breathes(this) ? -step / Rules.Air : 0f)`,`(night && !Gone && !Show.Breathes(this) || g.State.Value == Phase.Lobby && Air.Value > 0.5f ? -step / Rules.Air : 0f)`]])
ed('Scripts/GameDirector.cs',[[`        /// <summary>One more empty suit starts to work, somewhere nobody is looking.</summary>`,`        // ---------- when nobody gets on ----------

        /// <summary>How long the crew has been without progress: 0 they are fine, 1 somebody reminded them, 2 the line on the screen stays and says how, 3 a mark shows the place.</summary>
        public readonly NetworkVariable<byte> Stuck = new NetworkVariable<byte>(); float idle; string lastState = ""; static readonly List<Line> state = new List<Line>(); static readonly Todo hintStep = new Todo();
        /// <summary>The clock stands still while he hunts somebody, during the show, and while a friend hangs. They are busy then, not lost.</summary>
        void Nudge(float dt)
        {
            var o = Order; if (o == null || State.Value != Phase.Night && State.Value != Phase.Escape) return; state.Clear(); o.Lines(state); string now_ = o.title; foreach (var l in state) now_ += l.done ? "*" : l.text; if (now_ != lastState) { lastState = now_; idle = 0; if (Stuck.Value != 0) Stuck.Value = 0; return; }
            if (Show.Busy) return; PlayerAvatar who = null; foreach (var p in PlayerAvatar.Players) { if (Monster.Hunted(p) || p.Inspected.Value || p.State.Value == Fate.Rail || p.State.Value == Fate.Hook) return; if (who == null && p.State.Value == Fate.Free) who = p; } if (who == null || Rules.level == Level.Hard) return; idle += dt;
            byte want = (byte)(idle > 230f ? 3 : idle > 150f ? 2 : idle > 80f ? 1 : 0); if (want == Stuck.Value || want == 1 && Power.Value && !Intercom.Quiet(16f) && idle < 140f) return; Stuck.Value = want; if (want != 1) return;
            hintStep.Clear(); o.Next(who, hintStep); if (hintStep.Empty) return; if (Power.Value) Intercom.Me?.ServerSay("Dear night shift, a small reminder. " + hintStep.Said + "."); else RadioRpc("Lantern, are you still there? " + hintStep.Said + ".");
        }
        /// <summary>Before Merry has his eyes back, only the radio on your belt talks.</summary>
        [Rpc(SendTo.Everyone)] void RadioRpc(string text) => Arrival.Radio(text, 7f);

        /// <summary>One more empty suit starts to work, somewhere nobody is looking.</summary>`],
[`{ Direct(Time.deltaTime); Judge(); }`,`{ Direct(Time.deltaTime); Nudge(Time.deltaTime); Judge(); }`]])
ed('Scripts/Arrival.cs',[[`            (96, "Lantern, come in. You should be on the old forest road by now."),
            (205, "Job one. Hollow & Sons, Costume Works. Closed for years, but somebody still pays the power bill."),
            (330, "Finish the work orders you find there and bring everybody back. The client pays per order. No questions."),
            (515, "Say again? No. Nobody lives out there."),
            (650, "One more thing. The crew before you never signed out. Probably just forgot."),
            (800, "That is the place. The suits are in the back. Wear them when he..."),`,`            (70, "Lantern, come in. Tonight it is Hollow & Sons, an old costume factory."),
            (175, "Inside you get work orders. Finish all of them. Then the big door lets you out."),
            (290, "You are not alone in there. The foreman still walks around. Mr. Hush. Do not let him catch you."),
            (515, "Say again? No. Nobody lives out there."),
            (610, "Be back at the car before six in the morning. All of you. The last crew never signed out."),
            (725, "He takes people. He does not take costumes. When he looks at you, wear your suit and stand still."),
            (825, "That is the place. The suits are in the back. And if he ever..."),`],
[`        static void Bodies()`,`        /// <summary>What everybody has to know, for a crew that skipped the drive.</summary>
        static readonly string[] brief = { "Lantern, listen. Finish all work orders in there, and be back at the car before six.", "Do not let Mr. Hush catch you. When he looks at you, wear your suit and stand still.", "Take your suits from the back of the car and read the job." };
        int told; float tellAt = -1;
        /// <summary>The radio on your belt. It works everywhere.</summary>
        public static void Radio(string text, float seconds) { Sfx.Here("radio_talk", 0.5f); Talk?.Invoke("Radio", text, seconds); }
        static void Bodies()`],
[`            Figure(s, last);
`,`            // Whoever skipped the drive hears the short version in the yard.
            if (s == Trip.Out && line < 5 && told < brief.Length && t > 1.2f && Time.time > tellAt && !Reading) { Radio(brief[told], 6.5f); told++; tellAt = Time.time + 7.2f; }
            Figure(s, last);
`]])
ed('Scripts/Show.cs',[[`G.ServerSay("Places, everybody! Go on stage in your suit, or use the empty factory.");`,`G.ServerSay("SHOW|");`],
[`"The show starts in " + Mathf.Max(0, Mathf.CeilToInt(Call - t)) + " seconds. Be on stage in your suit"`,`"The show starts in " + Mathf.Max(0, Mathf.CeilToInt(Call - t)) + " seconds, on the stage (16). A good show mends one stitch"`],[`"The show  " + Mathf.Max(0, Mathf.CeilToInt(Long - t)) + " seconds left"`,`"The show on the stage (16)  " + Mathf.Max(0, Mathf.CeilToInt(Long - t)) + " seconds left"`],
[`else if (On.Value != 0) { Sfx.At("speaker_off", voice.position);`,`else if (On.Value != 0) { if (PlayerAvatar.Local is { } who && (On.Value >> who.Number.Value & 1) != 0) GameDirector.Tell("The show failed. No stitch this time.", 5f); Sfx.At("speaker_off", voice.position);`]])
ed('Scripts/GeraldQuest.cs',[[`"Gerald wants his hat"`,`"GERALDLINE"`]])
