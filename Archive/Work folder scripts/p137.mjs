import fs from 'fs'; const B='st2/Assets/MonsterSuit/Scripts/';
const ed=(f,rs)=>{let s=fs.readFileSync(B+f,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(s.split(a).length!==2)throw f+' '+(s.split(a).length-1)+'x: '+a.slice(0,110);s=s.replace(a,()=>b)}fs.writeFileSync(B+f,s)};
// no unsafe code in the apron
ed('Apron.cs',[["NativeArray<float3> p, v, aim, made;","NativeArray<float3> p, v, aim, made, old;"],["made = new NativeArray<float3>(All, Allocator.Persistent); legs","made = new NativeArray<float3>(All, Allocator.Persistent); old = new NativeArray<float3>(All, Allocator.Persistent); legs"],["made.Dispose(); legs","made.Dispose(); old.Dispose(); legs"],["made = made, legs = legs, h = h","made = made, old = old, legs = legs, h = h"],["public NativeArray<float3> p, v; [ReadOnly]","public NativeArray<float3> p, v, old; [ReadOnly]"],["            unsafe void Step","            void Step"],["float calm = math.exp(-3.4f * h); float3* old = stackalloc float3[All];","float calm = math.exp(-3.4f * h);"]]);
ed('PlayerAvatar.cs',[["        void Dread(float dt)\n        {\n","        void Dread(float dt)\n        {\n            Omen(dt);\n"],["        /// <summary>Fear you hear and feel. Nothing on the screen warns you.</summary>","        /// <summary>Fear you hear and feel. The one thing you see is in PlayerAvatar.Omen.</summary>"]]);
ed('GameDirector.cs',[["Sfx.Fade(hum, Power.Value && !OpenAir.On ? 1f : 0f); Sfx.Fade(air, Arrival.Instance != null && !Arrival.Instance.Over ? 0f : OpenAir.On ? 0.4f : 1f);","float quiet = PlayerAvatar.Local != null ? 1f - 0.75f * PlayerAvatar.Local.Near : 1f; Sfx.Fade(hum, Power.Value && !OpenAir.On ? quiet : 0f); Sfx.Fade(air, Arrival.Instance != null && !Arrival.Instance.Over ? 0f : (OpenAir.On ? 0.4f : 1f) * quiet);"]]);
ed('Door.cs',[
["            if (!IsSpawned) return; float want = Seen * 96f; if (Mathf.Approximately(angle, want)) { panel.enabled = Closed; return; }","            if (!IsSpawned) return; float want = Seen * 96f; if (Mathf.Approximately(angle, want)) { panel.enabled = Closed; if (shiver > 0) { shiver = Closed ? Mathf.MoveTowards(shiver, 0, Time.deltaTime * 1.4f) : 0; hinge.localRotation = Quaternion.Euler(0, angle + Mathf.Sin(Time.time * 41f) * shiver * 0.8f, 0); } return; }"],
["        sbyte Away(Vector3 from)","        /// <summary>Something leans against the other side. The door trembles in its frame.</summary>\n        public void Listen() => shiver = 1f; float shiver;\n\n        sbyte Away(Vector3 from)"],
["            if (!Shut || Locked.Value) return; Side.Value = Away(from); MoveRpc(how);","            if (!Shut || Locked.Value) return; Side.Value = Away(from); MoveRpc(how); if (how < 2) foreach (var m in Monster.All) m.ServerDoor(Point);"]]);
ed('Monster.cs',[["        /// <summary>Somebody in a suit did something odd.</summary>","        /// <summary>Somebody opened a door. If it stands right behind it, both are surprised.</summary>\n        public virtual void ServerDoor(Vector3 at) { }\n        /// <summary>Somebody in a suit did something odd.</summary>"]]);
ed('Online/Rules.cs',[
["l == Level.Calm ? \"Calm\" :","l == Level.Calm ? \"Easy\" :"],
["He is slower to notice.\"","He is slower to notice, and hints show you the way.\""],["He notices faster and comes back sooner.\"","He notices faster and comes back sooner. No hints.\""],["The way it is meant to be.\"","The way it is meant to be. Hints are off until you switch them on in the settings.\""],
["        public static string Name(Level l)","        /// <summary>Easy always helps, Hard never does. On Normal everybody decides that in the settings.</summary>\n        public static bool Helps(Level l, bool wanted) => l == Level.Calm || l == Level.Normal && wanted;\n        /// <summary>Whether you get hints tonight: the next step on the screen, the marks that show the way, and the small print of the work order.</summary>\n        public static bool Help => Helps(Crew.Me != null ? Crew.Me.State.level : Level.Normal, Options.Now.help);\n        public static string Name(Level l)"],
["        /// <summary>Seconds of air in the suit.</summary>","        /// <summary>Seconds he needs to understand who opened the door in front of him.</summary>\n        public float Startle => Hard(2.4f, 1.8f, 1.1f);\n        /// <summary>Seconds of air in the suit.</summary>"]]);
ed('Options.cs',[["public bool hints = true, captions","public bool help = false, marks = true, marksKnown = false, captions"],["o.hints = d.hints;","o.help = d.help; o.marks = d.marks;"]]);
ed('SettingsView.cs',[['Switch("Hints", "Tells you what to do next, and shows the way when you are stuck.", () => O.hints, b => O.hints = b);','Switch("Hints on Normal", "The next step on the screen, marks that show the way, and tips. Easy always has them, Hard never does.", () => O.help, b => O.help = b); Switch("Film marks", "A round mark in the corner of the picture tells you that he is coming, as in an old cinema. The quicker, the closer.", () => O.marks, b => O.marks = b);']]);
ed('BoardView.cs',[["s.tip = o.tip;",'s.tip = o is Arrival || Rules.Help ? o.tip : "";']]);
ed('HudView.cs',[
["lesson = O.taught || !O.hints ? 5 : 0;","lesson = O.taught ? 5 : 0;"],
["if (id != null && (!O.hints || !told.Add(id))) return;","if (id != null && (!Rules.Help || !told.Add(id))) return;"],
["if (s == Trip.Out && t < 7f && O.hints &&","if (s == Trip.Out && t < 7f && (Rules.Help || !O.taught) &&"],
["job.Show(on && O.hints && !me.OrderUp);","job.Show(on && (Rules.Help || g.Order is Arrival) && !me.OrderUp);"],
["bool lost = O.hints && Time.time - stuckSince > 75f; places.Clear(); if (on && (me.OrderUp || lost) && g.Order != null)","bool help = Rules.Help, lost = help && Time.time - stuckSince > 75f; places.Clear(); if (on && help && (me.OrderUp || lost) && g.Order != null)"],
['"It says what to do. While you hold it, red marks show you where."','Rules.Help ? "It says what to do. While you hold it, red marks show you where." : "It says what to do. The signs over the doors tell you where you are."'],
['if (g.Trips.Value > 0) Tip("He sneezed", "Everybody in the building heard that. Add up the numbers on his teeth before you honk his nose.", "trip");','if (g.Trips.Value > 0 && told.Add("sneeze")) Tip("He sneezed", "Everybody in the building heard that." + (Rules.Help ? " Add up the numbers on his teeth before you honk his nose." : ""));'],
["        /// <summary>A short piece of help. Every one is shown once per night.</summary>",`        // ---------- the mark in the corner ----------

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
                int seed = me != null ? me.Marks : 0; var at = new Vector2(w * 0.925f, h * (Crew.Me.State.mates.Count > 1 ? 0.3f : 0.135f)); float r = h * 0.0235f;
                void Blot(float size, float rough, Color color, int salt) { color.a *= cueShown; p.fillColor = color; p.BeginPath(); for (int i = 0; i < 26; i++) { float a = i / 26f * Mathf.PI * 2f, d = r * size * (1f + (Rough(seed + salt, i) - 0.5f) * rough); var q = at + new Vector2(Mathf.Cos(a) * d * 1.28f, Mathf.Sin(a) * d); if (i == 0) p.MoveTo(q); else p.LineTo(q); } p.ClosePath(); p.Fill(); }
                Blot(2.1f, 0.05f, new Color(1f, 0.55f, 0.2f, 0.07f), 0); Blot(1.62f, 0.08f, new Color(1f, 0.55f, 0.2f, 0.13f), 1); Blot(1.24f, 0.22f, new Color(0.09f, 0.035f, 0.01f, 0.92f), 2); Blot(1.02f, 0.16f, new Color(0.86f, 0.36f, 0.09f, 1f), 3); Blot(0.86f, 0.14f, new Color(1f, 0.74f, 0.36f, 1f), 4); Blot(0.62f, 0.12f, new Color(1f, 0.95f, 0.82f, 1f), 5);
            }
            if (scratch != 0) for (int i = 0; i < 3; i++)
                {
                    if (Rough(scratch, i) > 0.4f) continue; float x = w * Rough(scratch / 5 + 7, i + 9), top = h * Rough(scratch, i + 20) * 0.5f, len = h * (0.25f + 0.75f * Rough(scratch, i + 30)); p.strokeColor = new Color(0.95f, 0.9f, 0.78f, 0.1f + 0.12f * Rough(scratch, i + 40)); p.lineWidth = 1.2f + 1.3f * Rough(scratch, i + 50); p.BeginPath(); p.MoveTo(new Vector2(x, top)); p.LineTo(new Vector2(x + 2f, Mathf.Min(h, top + len))); p.Stroke();
                }
        }

        /// <summary>A short piece of help. Every one is shown once per night.</summary>`],
['marks = Ui.Box(Root, "all"); mask = Ui.Box(Root, "mask");','marks = Ui.Box(Root, "all"); mask = Ui.Box(Root, "mask"); cue = Ui.Box(Root, "all"); cue.generateVisualContent += DrawCue;']]);
ed('Hush.cs',[
["        /// <summary>A sound somewhere. Walls and floors are already counted in the distance.</summary>",`        /// <summary>He hangs on the rail and goes where it goes.</summary>
        public bool Rides => State.Value == Mood.Ride;
        float startled; bool held; Vector3 opened; int snip = 2;
        /// <summary>The door in front of him flies open. For a moment he only looks, and that moment belongs to whoever opened it.</summary>
        public override void ServerDoor(Vector3 at) { if (Away || Angry || Rides || State.Value == Mood.Inspect || (at - transform.position).sqrMagnitude > 16f) return; startled = Time.time + G.Rules.Startle; opened = at; }
        /// <summary>He never waits right behind a door. Whoever opens it should have a chance.</summary>
        static bool Behind(Vector3 at) { foreach (var d in Door.All) { var to = d.transform.position - at; if (d.Shut && Mathf.Abs(to.y) < 1.6f && new Vector2(to.x, to.z).sqrMagnitude < 5.3f) return true; } return false; }
        /// <summary>For tests: stand here and look around.</summary>
        public void ServerStand(Vector3 at, float yaw) { transform.rotation = Quaternion.Euler(0, yaw, 0); transform.position = at; Land(); minds.Clear(); staring = null; area = goal = transform.position; areaSize = 0.1f; lookIn = 99f; points = 0; Set(Mood.Patrol); }

        /// <summary>A sound somewhere. Walls and floors are already counted in the distance.</summary>`],
["* Mathf.Lerp(0.8f, 1.35f, G.Pressure) * G.Rules.Eyes; m.notice","* Mathf.Lerp(0.8f, 1.35f, G.Pressure) * G.Rules.Eyes * (Time.time < startled ? 0.12f : 1f); m.notice"],
["            if (staring != null) return; if (agent.enabled && s != Mood.Inspect","            bool wait_ = Time.time < startled && s != Mood.Chase && s != Mood.Grab && s != Mood.Ride; if (wait_ != held) { held = wait_; if (agent.enabled) agent.isStopped = held; } if (held) { Face(opened, 120f); return; }\n            if (staring != null) return; if (agent.enabled && s != Mood.Inspect"],
["var to = points % 4 == 3 ? Map.Somewhere + Fuzz(3f) : area + Fuzz(areaSize); goal = Map.Ground(to); Go(goal);","var to = points % 4 == 3 ? Map.Somewhere + Fuzz(3f) : area + Fuzz(areaSize); goal = Map.Ground(to); for (int k = 0; k < 6 && Behind(goal); k++) goal = Map.Ground(area + Fuzz(areaSize)); Go(goal);"],
['stride = 0; Sfx.At("hush_step", transform.position + Vector3.up * 0.1f, runs ? 1f : 0.7f, runs ? 1.08f : 0.94f);',`stride = 0;
            // Loud means near. A step right above you, with a long way around, sounds like what it is.
            float way = me != null ? me.Way : 99f, straight = me != null ? Vector3.Distance(me.transform.position, transform.position) : 99f; float around = way > straight * 1.6f + 4f ? 0.5f : 1f; Sfx.At("hush_step", transform.position + Vector3.up * 0.1f, (runs ? 1f : 0.85f) * around, runs ? 1.08f : 0.94f);
            if (!Angry && way < 14f && --snip <= 0) { snip = Random.Range(2, 5); Sfx.At("hush_snip", transform.position + Vector3.up * 1.2f + transform.right * 0.4f, Mathf.InverseLerp(16f, 5f, way)); }`]]);
