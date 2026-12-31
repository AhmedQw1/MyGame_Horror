import re,io
F={}
def L(f):
    if f not in F: F[f]=io.open(f,encoding='utf-8-sig',newline='').read()
    return F[f]
def R(f,a,b,n=1):
    s=L(f); a2=a.replace('\n','\r\n') if '\r\n' in s else a; b2=b.replace('\n','\r\n') if '\r\n' in s else b
    assert s.count(a2)==n,(f,s.count(a2),a[:90]); F[f]=s.replace(a2,b2)
H='Hush.cs'
R(H,'Search, Leave, Grab }','Search, Leave, Grab, Hang, Locker }')
R(H,'if (Absorbed(dt)) return; PlayerAvatar odd','if (sated || State.Value == Mood.Hang || Absorbed(dt)) return; PlayerAvatar odd')
R(H,'+ (see ? quick : -0.35f) * dt); m.doubt = 0;','+ (see ? quick : -0.35f) * dt); m.doubt = 0; if (Mild(d)) m.notice = Mathf.Min(m.notice, 0.95f);')
R(H,'* Mathf.Lerp(0.7f, 1.3f, G.Pressure) * G.Rules.Eyes;\n','* Mathf.Lerp(0.7f, 1.3f, G.Pressure) * G.Rules.Eyes * Habits.doubtQuick;\n')
R(H,'if (m.doubt > 1f && Time.time > nextInspect &&','if (m.doubt > 1f && Stage > 1 && Time.time > nextInspect &&')
R(H,'staring = odd; stareFor = 1.1f; }','staring = odd; stareFor = Stage < 3 ? 2.2f : 1.1f; }')
R(H,'if (State.Value != Mood.Leave) { area = Map.Ground(last);','if (Stage < 3 && State.Value != Mood.Leave) { area = Map.Somewhere; areaSize = 6f; goal = Map.Ground(area); points = 1; Set(Mood.Patrol); Go(goal); } else if (State.Value != Mood.Leave) { area = Map.Ground(last);')
R(H,'if (Away || State.Value == Mood.Ride && d > 7f) return false;','if (Away || State.Value == Mood.Hang || State.Value == Mood.Ride && d > 7f) return false;')
R(H,'public bool Rides => State.Value == Mood.Ride;','public bool Rides => State.Value == Mood.Ride || State.Value == Mood.Hang;')
R(H,'if (opening || Away || Angry || Rides || State.Value == Mood.Inspect ||','if (opening || Away || Angry || Rides || State.Value == Mood.Inspect || State.Value == Mood.Locker ||')
R(H,'State.Value == Mood.Grab || State.Value == Mood.Inspect || State.Value == Mood.Approach) return;\n','State.Value == Mood.Grab || State.Value == Mood.Hang || State.Value == Mood.Locker) return;\n')
R(H,'if (d > range || HeardOdd(at, d)) return;','if (d > range) return; if (State.Value == Mood.Inspect || State.Value == Mood.Approach) { PulledBy(at, d); return; } if (Stage == 1 && Nearest(at) < 9f || HeardOdd(at, d)) return;')
R(H,'if (State.Value == Mood.Ride) Land(); Set(Mood.Chase);','if (Rides) Land(); sated = false; lockerNow = null; PickHunt(); Set(Mood.Chase);')
R(H,'{ Sfx.At("hush_spot", Head.position); puppet.Act("zombie-yell", 1.6f, 0.9f); }','=> Sfx.At("hush_tear", Head.position); // the threads tear, then nothing, then his feet')
R(H,'agent.speed = s == Mood.Chase ? Mathf.Lerp','agent.speed = s == Mood.Chase && Stalks.Value ? Mathf.Lerp(Habits.stalkPace.x, Habits.stalkPace.y, G.Pressure) : s == Mood.Chase ? Mathf.Lerp')
R(H,'s == Mood.Approach ? 1.9f :','s == Mood.Approach || s == Mood.Locker || s == Mood.Inspect ? 1.9f :')
R(H,'s != Mood.Grab && s != Mood.Ride; if (wait_','s != Mood.Grab && !Rides; if (wait_')
R(H,'if (staring != null) return; if','if (staring != null && s != Mood.Locker) return; if')
R(H,'case Mood.Ride: Riding(dt); break;','case Mood.Ride: Riding(dt); break;\n                case Mood.Hang: Hanging(dt); break;\n                case Mood.Locker: LockerTurn(); break;')
R(H,'case Mood.Grab: if (since > 2.9f) { transform.position = Map.Rail(0, out _) + Vector3.down * 2.9f; Vanish(); } break;','case Mood.Grab: if (since > (Fast.Value ? 1.7f : 2.9f)) Carry(); break;')
R(H,'if (!Away) return; area = near; areaSize = radius; railTo','if (!Away) return; if (!G.Rage && ArriveOther(near, radius)) return; area = near; areaSize = radius; railTo')
R(H,'if (ridden > 9f && close > 11f || ridden > 70f) Vanish();','if (ridden > 9f && close > 11f && !InView(transform.position) || ridden > 110f) Vanish();')
R(H,'void Vanish() { EndOdd();','void Vanish() { EndOdd(); sated = false; lockerNow = null;')
R(H,'            if (SeekWatch() || OnTheWay()) return; if (!There())','            FirstVisit(dt); if (SeekWatch() || OnTheWay()) return; if (!There())')

R(H,'if (unseen > 1.3f && There(0.9f) || unseen > 9f) { area = m.at; areaSize = 6f; points = 0; prey = null; Prey.Value = ulong.MaxValue; sniffed = null; Set(Mood.Search); LostRpc(); }',
 '''// Walking he never stops: he goes on to where he thinks you are.
            if (Stalks.Value && hide == null && unseen > 0.8f && unseen < Habits.stalkOn && There(1.2f)) { m.at = Map.Ground(prey.transform.position + Fuzz(5f)); Go(m.at); return; }
            if (unseen > 1.3f && There(0.9f) || unseen > (Stalks.Value ? 14f : 9f)) { area = m.at; areaSize = 6f; points = 0; prey = null; Prey.Value = ulong.MaxValue; sniffed = null; LostRpc(); if (!WantsLocker(m.at)) Set(Mood.Search); }''')
R(H,'He never opens it, because he did not see you go in.','Now and then, right after a hunt, he opens one: see WantsLocker.')
s=L(H); i=s.index('        /// <summary>Face to face. Stand completely still, and he believes you.</summary>'); j=s.index('        void ClearInspected()'); F[H]=s[:i]+s[j:]
s=L(H); i=s.index('if (d < 1.55f) { agent.isStopped'); j=s.index('SniffRpc(); }',i)+len('SniffRpc(); }'); F[H]=s[:i]+'if (d < 1.55f) { SniffRpc(); BeginCheck(); }'+s[j:]
R(H,'prey.HiddenIn != null) { nextInspect','prey.HiddenIn is { } box && !box.hook) { nextInspect')
R(H,'p.ServerCatch(why, this); prey = null; Prey.Value = ulong.MaxValue;\n        }','''Seize(p); p.ServerCatch(why, this); prey = null; Prey.Value = ulong.MaxValue;
        }''')
R(H,'doorWait = chase ? 1.05f : 0.5f; if (chase) d.PoundRpc();','doorWait = chase && !Stalks.Value ? 1.05f : 0.5f; if (chase && !Stalks.Value) d.PoundRpc();')
R(H,'(byte)(State.Value == Mood.Chase ? 2 : 0)','(byte)(State.Value == Mood.Chase && !Stalks.Value ? 2 : 0)')
R(H,'lantern.enabled = visible;','lantern.enabled = visible && s != Mood.Hang;')
R(H,'shown = s; if (s == Mood.Ride) puppet.Hold("rope-hang", 0.7f); else if (s == Mood.Inspect) puppet.Hold("tired-hunched", 0.35f, 2.5f); else if','shown = s; if (s == Mood.Ride || s == Mood.Hang) puppet.Hold("rope-hang", 0.7f); else if')
R(H,'s == Mood.Chase ? 0.62f + 0.3f * Mathf.PerlinNoise(Time.time * 5f, 0) : s == Mood.Inspect ? 0.14f * Mathf.PerlinNoise(Time.time * 9f, 3f) : 0f','s == Mood.Grab ? puppet.mouth : 0f')
R(H,'// The threads hold while he only looks. In a chase they do not.','// The threads hold until he has somebody in his hands.')
R(H,'visible && !Hushed ? (s','visible && !Hushed && s != Mood.Hang ? (s')
R(H,'puppet.neck = s == Mood.Inspect ? 80f : 65f; Hear(); var see = ShowOdd(face); puppet.watch = Strange != Odd.None ? see : face != null ? face.Chest + Vector3.up * 0.35f : null;','puppet.neck = 65f; Hear(); var see = ShowOdd(face); var eye = ShowCheck(); puppet.watch = eye ?? (Strange != Odd.None ? see : face != null ? face.Chest + Vector3.up * 0.35f : null); ShowMore(s);')
R(H,'if (s == Mood.Ride || !visible','if (s == Mood.Ride || s == Mood.Hang || !visible')
R(H,'if (!Angry && Strange != Odd.Watch && way','if (!Angry && s != Mood.Inspect && Strange != Odd.Watch && way')

P='PlayerAvatar.cs'
R(P,'float near = Closeness(); if (Time.time > torchFail) torchFail = near > 0.35f && Random.value < near * 0.5f ? Time.time + Random.Range(0.05f, 0.28f) : Time.time + 0.2f; bool dip = near > 0.35f && torchFail - Time.time < 0.12f && !Options.Now.calmLights;','float near = Closeness();')
R(P,"// The beam gutters when he is near. Friends see the warning too. No flicker for players who asked for calm lights.","// The lamps around him sink, your flashlight never fails you. It only gets a little weaker.")
R(P,'(dip ? 0.25f : 1f - near * 0.2f)','(1f - near * 0.2f)')
R(P,'torchPower, torchReach = 0.5f, coughIn, tilt, lastStruggle, bobAt, torchFail,','torchPower, torchReach = 0.5f, coughIn, tilt, lastStruggle, bobAt,')
R(P,'HiddenIn == null && Show.Bows(this);','HiddenIn == null && (Show.Bows(this) || Checked && Believed.Value >= HushHabits.Now.bowAfter);')
R(P,'HungSince.Value = GameDirector.Instance.Now + 2.9;','HungSince.Value = GameDirector.Instance.Now + (by is Hush { Fast: { Value: true } } ? 1.7 : 2.9);')
s=L(P); i=s.index('        IEnumerator Scare(Monster hush)'); j=s.index('        /// <summary>Whoever joins late may have caught me',i); F[P]=s[:i]+s[j:]
R(P,'if (State.Value == Fate.Rail) { var p = Map.Rail','if (State.Value == Fate.Rail && t < 0 && Held(out var grip, out var turned)) { to = grip; face = turned; } else if (State.Value == Fate.Rail) { var p = Map.Rail')
R(P,"chased ? 0.35f + close * 0.5f : Inspected.Value ? 0.12f : close * 0.15f, dt * 3f); Sfx.Fade(dread, chased ? 1f : Inspected.Value ? 0.8f : close * 0.6f, chased ? 1.25f : 1f);","chased ? 0.35f + close * 0.5f : Checked ? 0.04f : close * 0.15f, dt * 3f); Sfx.Fade(dread, chased ? 1f : 0f, 1.25f); /* nothing announces a hunt */ Listened(dt);")
R(P,'if (beatIn <= 0 && (close > 0.2f || chased || Inspected.Value))','if (beatIn <= 0 && !Checked && (close > 0.2f || chased))')
O='PlayerAvatar.Omen.cs'
R(O,'if (h == null || Gone) { Path = 99f; closing = 0; }','if (h == null) told = 0; if (h == null || Gone) { Path = 99f; closing = 0; }')
R(O,'bool tell = Options.Now.marks &&','bool tell = Options.Now.marks && h is not Hush { State: { Value: Mood.Hang } } && (Rules.level == Level.Calm || told < 2) &&')
R(O,'markAge = 0; Marks++;','markAge = 0; Marks++; told++;')
R(O,'closing; NavMeshPath route;','closing; int told; NavMeshPath route;')
HI='Hide.cs'
R(HI,'open = Mathf.MoveTowards(open, 0f, Time.deltaTime * 1.6f);','bool shown = Time.time < shownUntil || Who.Value != ulong.MaxValue && GameDirector.Instance != null && GameDirector.Instance.hush is Hush h && Inside is { } p && h.Examines(p); open = shown ? Mathf.MoveTowards(open < 0.5f ? open : 1f - open, 0.5f, Time.deltaTime * 0.8f) : Mathf.MoveTowards(open, 0f, Time.deltaTime * 1.6f);')
R(HI,'public Transform inside, outside, lid; float open;','public Transform inside, outside, lid; float open, shownUntil;\n        /// <summary>He opens it and looks in.</summary>\n        public void ServerShown() => ShownRpc();\n        [Rpc(SendTo.Everyone)] void ShownRpc() { shownUntil = Time.time + 1.6f; Sfx.At("locker_open", inside.position, 1f, 0.8f); }')
LA='Lamp.cs'
R(LA,'void Update() => Burn();','''float sink = 1f, goneUntil; [AutoStaticsCleanup] static float nextGone; [AutoStaticsCleanup] static int hisFrame = -1; [AutoStaticsCleanup] static Hush his;
        /// <summary>The light gets weaker around him, softly, and comes back when he has gone on. When he hunts, the lamps behind him go out one after another, never more than two in a second.</summary>
        float Around()
        {
            if (hisFrame != Time.frameCount) { hisFrame = Time.frameCount; his = GameDirector.Instance != null && GameDirector.Instance.IsSpawned ? GameDirector.Instance.hush as Hush : null; if (his != null && (his.Away || his.Rides)) his = null; }
            float want = 1f, pace = Options.Now.calmLights ? 0.12f : 0.2f; if (his != null)
            {
                var h = HushHabits.Now; var d = transform.position - his.transform.position; float far = new Vector2(d.x, d.z).magnitude; if (Mathf.Abs(d.y - 2f) < 3f && far < h.sinkFar) { want = Mathf.Lerp(h.sinkTo, 1f, Mathf.InverseLerp(h.sinkFar * 0.45f, h.sinkFar, far)); pace = Options.Now.calmLights ? 0.3f : 0.9f; }
                if (his.State.Value == Mood.Chase && Time.time > nextGone && Time.time > goneUntil && far > 1f && far < 7f && Mathf.Abs(d.y - 2f) < 3f && Vector3.Dot(his.transform.forward, d) < -0.5f) { nextGone = Time.time + 0.55f; goneUntil = Time.time + h.lampsGone; Sfx.At("lamp_fail", transform.position, 0.5f, 0.8f); }
            }
            if (Time.time < goneUntil) { want = 0.03f; pace = Options.Now.calmLights ? 0.4f : 2.4f; } return sink = Mathf.MoveTowards(sink, want, pace * Time.deltaTime);
        }
        void Update() => Burn();''')
R(LA,'            if (!Mathf.Approximately(want, last))','            if (kind != Kind.Emergency) want *= Around();\n            if (!Mathf.Approximately(want, last))')
S='Sfx.cs'
R(S,'readonly List<Loop> loops = new List<Loop>(); int turn;','readonly List<Loop> loops = new List<Loop>(); int turn; readonly Dictionary<AudioSource, (float volume, bool his)> played = new Dictionary<AudioSource, (float, bool)>(); static float duckUntil = -1f, duckTo; \n        /// <summary>How loud everything is that is neither your breath nor him: 1 as always, 0 silent.</summary>\n        public static float Others { get; private set; } = 1f;\n        /// <summary>The world goes silent as long as somebody keeps calling this. Only your breath, the air and he are left.</summary>\n        public static void Hush_(float to = 0f) { duckUntil = Time.unscaledTime + 0.25f; duckTo = to; _ = Me; }\n        static bool His(string name) => name.StartsWith("hush_") || name == "breath_suit" || name == "cough" || name == "locker_open" || name == "hooks" || name == "scare";')
R(S,'            s.Play();\n            if (e.caption','            played[s] = (s.volume, His(name)); if (!played[s].his) s.volume *= Others; s.Play();\n            if (e.caption')
R(S,'            for (int i = loops.Count - 1; i >= 0; i--)','            float others = Time.unscaledTime < duckUntil ? duckTo : 1f; if (!Mathf.Approximately(others, Others)) { Others = Mathf.MoveTowards(Others, others, Time.unscaledDeltaTime * (others < Others ? 2.2f : 0.8f)); foreach (var s in pool) if (s.isPlaying && played.TryGetValue(s, out var q) && !q.his) s.volume = q.volume * Others; }\n            for (int i = loops.Count - 1; i >= 0; i--)')
R(S,'l.source.volume = l.now * l.entry.volume * Level(l.entry.bus);','l.source.volume = l.now * l.entry.volume * Level(l.entry.bus) * (His(l.entry.name) ? 1f : Others);')
SP='Speech.cs'
R(SP,'p.source.volume = (p.speaker ? 0.34f : 0.75f) * p.loud * Sfx.Level(p.speaker ? Bus.Ambience : Bus.Monsters); p.source.Play(); } }','p.source.Play(); } }\n                if (p.source != null) p.source.volume = (p.speaker ? 0.34f : 0.75f) * p.loud * Sfx.Level(p.speaker ? Bus.Ambience : Bus.Monsters) * Sfx.Others;')
V='Online/Voice.cs'
R(V,'Options.Now.voices * 1.6f *','Options.Now.voices * 1.6f * Mathf.Lerp(0.35f, 1f, Sfx.Others) *')
R(V,'if (!a.InPlay) return !b.InPlay;','if (!a.InPlay) return !b.InPlay; if (a.State.Value == Fate.Rail) return false; /* he has them: the voice stops in the middle of a word */')
N='Nonsense.cs'
R(N,'r < 0.1f ? Night.Small : r < 0.15f ? Night.Passenger : r < 0.2f ? Night.Ovation','r < 0.1f ? Night.Passenger : r < 0.15f ? Night.Ovation')
R(N,'if (p.GetComponentInParent<Worker>(true) == null && p.GetComponentInParent<Hush>(true) == null) continue; bool he = p.GetComponentInParent<Hush>(true) != null;','if (p.GetComponentInParent<Worker>(true) == null && p.GetComponentInParent<PlayerAvatar>(true) == null) continue; /* everybody except him */')
R(N,'(he ? 0.3f : 0.52f)','0.52f')
R(N,'            if (n == Night.Small && !small) { small = true; foreach (var m in Monster.All) if (m.Puppet != null) m.Puppet.transform.localScale *= 0.56f; }\n','')
R(N,'bool fell, hats, small, clapped;','bool fell, hats, clapped;')
SH='Show.cs'
R(SH,'Now_.Value == Part.On) Close(false); wanted = 0;','Now_.Value == Part.On) Cut_(); wanted = 0;')
R(SH,'        void Close(bool good)\n','''        /// <summary>The last job is done and the way out is open. Nobody failed, the show is simply over.</summary>
        void Cut_() { Good.Value = false; Cut.Value = true; Set(Part.End); }
        void Close(bool good)
''')
R(SH,'public readonly NetworkVariable<bool> Stopped = new NetworkVariable<bool>(),','public readonly NetworkVariable<bool> Cut = new NetworkVariable<bool>(), Stopped = new NetworkVariable<bool>(),')
R(SH,'            else if (p == Part.End && Stopped.Value)','            else if (p == Part.End && Cut.Value) { if (G.State.Value == Phase.Escape) GameDirector.Tell("The show is over. The way out is open.", 5f); Sfx.At("speaker_off", voice.position); }\n            else if (p == Part.End && Stopped.Value)')
G='GameDirector.cs'
R(G,'if (Show.Busy) return; visit += dt;','if (Show.Busy || now is Hush { State: { Value: Mood.Hang } }) return; here += dt; visit += dt;')
R(G,'Rules.Rest(Pressure) * Random.Range(0.8f, 1.25f)); now = Choose();','Rules.Rest(Pressure) * Random.Range(0.75f, 1.25f)); hurried = false; now = Choose();')
R(G,'away = Mathf.Min(away, Rules.Alarm); }','if (!hurried) { hurried = true; away = Mathf.Max(Mathf.Min(away, Rules.Alarm), away * 0.6f); } }')
R(G,'float calmUntil;','bool hurried; float here;\n        /// <summary>For tests: how much of the night with power he was in the building, from 0 to 1.</summary>\n        public float HereShare => Power.Value ? here / Mathf.Max(1f, (float)(Now - PowerSince.Value)) : 0f;\n        float calmUntil;')
RU='Online/Rules.cs'
R(RU,'Mathf.Lerp(By(48f, 54f, 60f, 60f), By(85f, 98f, 110f, 110f), pressure) * Hard(0.8f, 1f, 1.1f)','Mathf.Lerp(By(40f, 42f, 44f, 45f), By(65f, 68f, 72f, 75f), pressure) * Hard(0.8f, 1f, 1.1f)')
R(RU,'Mathf.Lerp(By(46f, 40f, 36f, 34f), By(24f, 19f, 15f, 14f), pressure) * Hard(1.35f, 1f, 0.85f)','Mathf.Lerp(By(95f, 90f, 85f, 80f), By(65f, 63f, 61f, 60f), pressure) * Hard(1.35f, 1f, 0.85f)')
s=L(RU); s=re.sub(r'public float Look => [^\n]*?(\r?\n)',lambda m:'public float LookFor(float pressure) => Random.Range(Mathf.Lerp(Hard(3f, 4f, 5f), Hard(3.6f, 5f, 6.2f), pressure), Mathf.Lerp(Hard(4.2f, 5.6f, 6.6f), Hard(5f, 7f, 8f), pressure));'+m.group(1),s,1); F[RU]=s
HB='HushHabits.cs'
R(HB,'        public float Weight(Odd o)','''        [Header("The check")]
        [Tooltip("How much quicker a suit that he sees makes him doubtful than in version 0.6.")] public float doubtQuick = 2.5f;
        [Tooltip("Meters between you and him while he bends to your mask.")] public float measureAt = 1.05f;
        [Tooltip("Degrees his back bends, and meters his knees go down.")] public float bendDown = 62f, kneesDown = 0.34f;
        [Tooltip("Meters between you and him when he walks around you.")] public float aroundAt = 1.15f;
        [Tooltip("Meters he walks away before he looks back once.")] public float backFar = 2.5f;
        [Tooltip("How often he may hear you in one check, and how much longer he looks each time, in seconds.")] public int shushes = 2; public float shushLonger = 1f;
        [Tooltip("After this many checks you may bow to him, as the empty suits do. Then he leaves you alone for so many seconds.")] public int bowAfter = 2; public float bowRest = 60f;

        [Header("How he comes and goes")]
        [Tooltip("He never starts to hang between the suits closer to anybody than this.")] public float hangFrom = 13f;
        [Tooltip("Seconds he hangs there if nobody comes past.")] public float hangFor = 24f;
        [Tooltip("In his first two visits he only takes you if you run into him: closer than this, in meters.")] public float intoHim = 2.5f;

        [Header("Lamps")]
        [Tooltip("Lamps closer than this sink to so much of their light. In a hunt they go out behind him for so many seconds.")] public float sinkFar = 6f, sinkTo = 0.3f, lampsGone = 9f;

        [Header("The hunt")]
        [Tooltip("Meters per second when he walks after you, early and late in the night.")] public Vector2 stalkPace = new Vector2(2.85f, 3.2f);
        [Tooltip("Seconds he keeps walking after you although he does not see you.")] public float stalkOn = 7f;

        [Header("Lockers")]
        [Tooltip("The chance that he opens a locker after he lost somebody, and that it is yours if you are in one close by.")] [Range(0, 1)] public float lockerChance = 0.5f, lockerRight = 0.5f;
        [Tooltip("At most so often in one night, and only this close to where he lost you, in meters.")] public int lockersNight = 2; public float lockerNear = 6f;
        [Tooltip("Seconds between his nose at the door and the door opening.")] public float lockerWarn = 3.2f;

        public float Weight(Odd o)''')
OP='Options.cs'
R(OP,'public bool quietAway = true;','public bool quietAway = true, hushHears = true;')
R(OP,'o.quietAway = d.quietAway; }','o.quietAway = d.quietAway; o.hushHears = d.hushHears; }')
SV='SettingsView.cs'
s=L(SV); i=s.index('() => O.quietAway'); i=s.index(';',s.index('O.quietAway = b',i))+1 if 'O.quietAway = b' in s else None; F[SV]=s[:i]+' Switch("Mr. Hush hears me during a check", "Only how loud you are, and only while your voice goes out to your friends. He looks at you a little longer then. Nothing is recorded.", () => O.hushHears, b => O.hushHears = b);'+s[i:]
C='Hush.Check.cs'
R(C,'Show_.Breathes(p)','MonsterSuit.Show.Breathes(p)')
R(C,' pulledAway |= false;','')
R(C,'bool bowed = believed >= Habits.bowAfter && Time.time - bowedAt < wait + 1f; believed++;','bool bowed = prey.Believed.Value >= Habits.bowAfter && Time.time - bowedAt < wait + 1f; if (prey.Believed.Value < 200) prey.Believed.Value++;')
R(C,'if (bowed) prey.BowRpc(); FooledRpc();','FooledRpc();')
R(C,'awayTo; int believed; float airless;','awayTo; float airless;')
R(C,'bool Equals(Exam o)','bool Equals(Exam o)')
R(C,'x.part = 1; Checking.Value = x; }','x.part = 1; Checking.Value = x; if (awayTo == default) awayTo = transform.position; }')
K='Hush.Come.cs'
s=L(K); i=s.index('            visitNo++; pulledAway'); j=s.index('            lastWay = Way_.Rail;'); F[K]=s[:i]+'''            visitNo++; pulledAway = false; outline = false; seekUntil = 0; var ways = new List<Way_> { Way_.Rail, Way_.Foot, Way_.Hanging }; ways.Remove(lastWay); if (visitNo < 2) ways.Remove(Way_.Hanging); if (ways.Count > 1 && Random.value < 0.5f) ways.Reverse(); if (forceWay >= 0) { ways.Clear(); ways.Add((Way_)forceWay); }
            foreach (var way in ways) { if (way == Way_.Rail) break; if (way == Way_.Foot ? !OnFoot(near) : !Hang(near)) continue; lastWay = way; Debug.Log("[MonsterSuit] he comes " + (way == Way_.Foot ? "on foot" : "hanging between the suits") + ", visit " + visitNo); return true; }
'''+s[j:]
R(K,'bool lastStalk, huntedOnce, full, outline;','bool lastStalk, huntedOnce, outline, sated;')
R(K,'bool looked = false;','bool looked = G.Rage;')
R(K,'float t = Time.time - hangSince; PlayerAvatar','float t = Time.time - hangSince; if (G.Rage && Nearest(transform.position) > 3f) { Land(); Set(Mood.Patrol); area = goal = Map.Ground(area); Go(goal); return; } PlayerAvatar')
R(K,'            if (Nearest(goal) < 11f) {','            if (Time.time > keepAway && Nearest(goal) < 11f) { keepAway = Time.time + 1f;')
R(K,'float hangSince, closest;','float hangSince, closest, keepAway;')
for f,s in F.items(): io.open(f,'w',encoding='utf-8',newline='').write(s)
