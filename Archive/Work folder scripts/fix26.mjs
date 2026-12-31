import fs from 'fs';const rep=(f,a,b)=>{let s=fs.readFileSync(f,'utf8');if(!s.includes(a))throw new Error(f+' '+a);fs.writeFileSync(f,s.replace(a,b))};const P='draft/PlayerAvatar.cs',H='draft/Hush.cs',U='draft/HudView.cs';
rep(P,'        public readonly NetworkVariable<bool> Inspected','        /// <summary>Why he got you, so that the game can say it.</summary>\n        public readonly NetworkVariable<Blame> Why = new NetworkVariable<Blame>();\n        public readonly NetworkVariable<bool> Inspected');
rep(P,'        public void ServerCatch()\n        {\n            if (Gone) return;','        public void ServerCatch(Blame why = Blame.Seen)\n        {\n            if (Gone) return; Why.Value = why;');
rep(P,'        [Rpc(SendTo.Owner)] void CaughtRpc()','        /// <summary>Told to you the moment you are hidden: did he watch you do it?</summary>\n        [Rpc(SendTo.Owner)] public void HidRpc(bool watched) { HidAt = Time.time; HidWatched = watched; }\n        public float HidAt { get; private set; } public bool HidWatched { get; private set; }\n        [Rpc(SendTo.Owner)] void CaughtRpc()');
rep(H,'    public enum Mood : byte','    public enum Blame : byte { Seen, Locker, Moved, NoAir, Dressed, Alarm }\n\n    public enum Mood : byte');
rep(H,'if (State.Value == Mood.Chase && prey == p && Time.time - Of(p).lastSeen < 1.6f) watched = p.HiddenIn; }','bool saw = State.Value == Mood.Chase && prey == p && Time.time - Of(p).lastSeen < 1.6f; if (saw) watched = p.HiddenIn; if (!Away && Map.Far(p.transform.position, transform.position) < 28f) p.HidRpc(saw); }');
rep(H,'bool raged; PlayerAvatar staring;','bool raged; Blame reason; Hide sniffed; PlayerAvatar staring;');
rep(H,'Stare.Value = ulong.MaxValue; prey = p;','Stare.Value = ulong.MaxValue; reason = p.Suit.Value ? (Of(p).dressedInSight ? Blame.Dressed : Blame.Alarm) : Blame.Seen; prey = p;');
rep(H,'Time.time > prey.SafeUntil) { Grab(prey); return; }','Time.time > prey.SafeUntil) { Grab(prey, hide != null ? Blame.Locker : reason); return; }');
rep(H,`            // Sometimes he opens a locker. The longer the night, the more often.
            foreach (var h in Hide.All) if (h.Inside != null && Map.Far(h.outside.position, transform.position) < 2.6f && Random.value < 0.1f + 0.16f * G.Pressure) { Grab(h.Inside); return; }`,`            // He stops in front of your locker and smells at the door. He never opens it, because he did not see you go in.
            foreach (var h in Hide.All) if (h.Inside != null && h != sniffed && Map.Far(h.outside.position, transform.position) < 2.2f) { sniffed = h; agent.isStopped = true; transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(h.inside.position - transform.position, Vector3.up)); wait = -2.6f; SniffRpc(); return; }`);
rep(H,'G.ServerCount("failed"); Grab(prey); return;','G.ServerCount("failed"); Grab(prey, prey.Air.Value <= 0f && m.moved <= 0.32f ? Blame.NoAir : Blame.Moved); return;');
rep(H,'void Grab(PlayerAvatar p)','void Grab(PlayerAvatar p, Blame why)');rep(H,'p.ServerCatch();','p.ServerCatch(why);');
rep(H,'Prey.Value = ulong.MaxValue; Set(Mood.Search); LostRpc(); }','Prey.Value = ulong.MaxValue; sniffed = null; Set(Mood.Search); LostRpc(); }');
rep(U,'            Aim(play && !menu); Order(night && play);',`            if (hidSaid != me.HidAt) { hidSaid = me.HidAt; if (me.HidWatched) Call("HE SAW YOU GO IN", "Get out", "He is coming to open it.", 3f); else Call("HIDDEN", "He did not see you", "He cannot find you in here. Listen, and wait until he has gone.", 3.2f); }
            if (me.State.Value != fate && !me.Scared) { fate = me.State.Value; if (fate == Fate.Rail) { var (a, b) = Reasons[(int)me.Why.Value]; Call("CAUGHT", a, b, 7f); } }
            Aim(play && !menu); Order(night && play);`);
rep(U,'        void Aim(bool on)',`        float hidSaid; Fate fate;
        static readonly (string, string)[] Reasons =
        {
            ("He saw you without your suit", "When he stops and stares, get out of his sight at once."), ("He saw you go into hiding", "Lose him around a corner or behind a door first. Then hide."), ("You moved while he checked you", "When he stands in front of you, let go of everything until he turns away."),
            ("You had to breathe", "Climb out of your suit in time, somewhere he cannot see you."), ("He watched you put on the suit", "Put it on before he can see you."), ("The empty suits gave you away", "When one screams, he knows what your suit looks like. Hide until he has gone."),
        };

        void Aim(bool on)`);
rep(U,'Or hide in a locker.','Or hide in a locker. He never opens one unless he saw you go in.');
