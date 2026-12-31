using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace MonsterSuit
{
    /// <summary>Clocking in, the orders, the escape, and how it ended.</summary>
    public enum Phase : byte { Lobby, Night, Escape, Won, Lost }

    /// <summary>
    /// Runs the night. It also decides how much fear is healthy: it knows how long the players were under pressure,
    /// sends the monster to a rough area when it was quiet for too long, and calls it off when it was too much.
    /// It finds the orders and monsters of a map by itself. How much of everything there is comes from the Rules, and never from here.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class GameDirector : NetworkBehaviour
    {
        public static GameDirector Instance { get; private set; }
        /// <summary>All of these may stay empty on a new map, except for the starts and the player. Orders and monsters that are not in here are found anyway.</summary>
        public Monster hush; public Worker[] workers = new Worker[0]; public WorkOrder first; public WorkOrder[] others = new WorkOrder[0]; public WorkOrder last;
        public Transform[] starts, hooks, stations; public GameObject playerPrefab; public Light flash;

        public readonly NetworkVariable<Phase> State = new NetworkVariable<Phase>();
        public readonly NetworkVariable<bool> Power = new NetworkVariable<bool>();
        public readonly NetworkVariable<double> PowerSince = new NetworkVariable<double>(), StartedAt = new NetworkVariable<double>(), EndedAt = new NetworkVariable<double>();
        public readonly NetworkVariable<float> Length = new NetworkVariable<float>(1700f);
        /// <summary>Tonight's orders after the first one, eight bits each.</summary>
        public readonly NetworkVariable<ulong> Plan = new NetworkVariable<ulong>();
        /// <summary>Which order is running, and how many there are before the last one.</summary>
        public readonly NetworkVariable<int> Current = new NetworkVariable<int>(), Orders = new NetworkVariable<int>(4);
        public readonly NetworkVariable<int> Caught = new NetworkVariable<int>(), Fooled = new NetworkVariable<int>(), Failed = new NetworkVariable<int>(), Trips = new NetworkVariable<int>(), Alarms = new NetworkVariable<int>();

        /// <summary>Everybody else is out or safe, but a friend dropped out and may come back: so many seconds the night still waits for them. 0 is not waiting.</summary>
        public readonly NetworkVariable<byte> Holding = new NetworkVariable<byte>(); public const float Patience = 75f;

        // server only
        /// <summary>For tests: his visit never ends.</summary>
        [System.NonSerialized] public bool KeepHim;
        float stress, visit, away, rageUntil, firstVisit, hint; Vector3 ragePoint; Monster now; readonly HashSet<ulong> spawned = new HashSet<ulong>();
        // everyone
        float blend; bool blended; static float fittingRail = -1; AudioSource air, hum;
        /// <summary>Short messages on the screen: text and how long.</summary>
        public static event System.Action<string, float> Said;
        /// <summary>A message that only this computer shows.</summary>
        public static void Tell(string text, float seconds = 5f) => Said?.Invoke(text, seconds);

        /// <summary>The network clock runs on while you are alone and paused, so that time is taken off again.</summary>
        double paused;
        /// <summary>For filming in a test: the clock then follows the pictures.</summary>
        public void SetClock(double now) => paused += Now - now;
        public double Now => (NetworkManager != null && NetworkManager.IsListening ? NetworkManager.ServerTime.Time : Time.timeAsDouble) - paused;
        /// <summary>The clock on the wall, from 0 to 6.</summary>
        public float Hour => State.Value == Phase.Lobby ? 0f : Mathf.Clamp((float)((EndedAt.Value > 0 ? EndedAt.Value : Now) - StartedAt.Value) / Length.Value * 6f, 0f, 6f);
        public float Pressure => Rules.Pressure(Current.Value, State.Value == Phase.Escape);
        /// <summary>How many are still in it. Somebody who drops out makes the night smaller, somebody who comes back makes it bigger again.</summary>
        public int Size { get { int n = 0; foreach (var p in PlayerAvatar.Players) if (p.InPlay) n++; return n; } }
        public Rules Rules => new Rules(Size, Crew.Me != null ? Crew.Me.State.level : Level.Normal);
        public bool Over => State.Value == Phase.Won || State.Value == Phase.Lost;
        public bool Rage => IsServer && Time.time < rageUntil;
        /// <summary>You put it on for the first time in the break room, so nobody learns it too late.</summary>
        public bool SuitAllowed => Arrival.Instance == null || Arrival.Instance.Over;
        public static float FittingRail { get { if (fittingRail < 0) fittingRail = Map.RailNear(Map.Fitting); return fittingRail; } }

        public WorkOrder OrderAt(int i) => i == 0 ? first : i < Orders.Value ? others[(int)(Plan.Value >> ((i - 1) * 8) & 255) % others.Length] : last;
        public WorkOrder Order => State.Value == Phase.Lobby ? Arrival.Instance != null && Arrival.Instance.Stage.Value == Trip.Out ? Arrival.Instance : null : OrderAt(Mathf.Min(Current.Value, Orders.Value));

        void Awake() { Instance = this; fittingRail = -1; Gather(); }
        /// <summary>
        /// Everything in this map that is an order takes its place in the night. The ones that were put in by hand keep their numbers, new ones follow
        /// by name, so that every computer counts them in the same way.
        /// </summary>
        void Gather()
        {
            var found = new List<WorkOrder>(); foreach (var g in gameObject.scene.GetRootGameObjects()) found.AddRange(g.GetComponentsInChildren<WorkOrder>(true)); found.Sort((a, b) => string.CompareOrdinal(a.GetType().Name + a.title + a.name, b.GetType().Name + b.title + b.name)); var middle = new List<WorkOrder>(others); foreach (var o in found) { if (o.When == Turn.First && first == null) first = o; else if (o.When == Turn.Last && last == null) last = o; else if (o.When == Turn.Middle && !middle.Contains(o)) middle.Add(o); } others = middle.ToArray();
            if (first == null || last == null) Debug.LogError("[MonsterSuit] this map needs one order that comes first and one that comes last");
        }
        /// <summary>The orders of the middle that make sense for so many people.</summary>
        int[] Fitting(int players) => Enumerable.Range(0, others.Length).Where(i => players >= others[i].least && players <= others[i].most).ToArray();
        int Count => 1 + Mathf.Min(Rules.Orders - 1, Fitting(Rules.players).Length);
        public override void OnDestroy() { base.OnDestroy(); if (Instance == this) Instance = null; }
        public override void OnNetworkSpawn()
        {
            Lamp.power = Power.Value; blend = Power.Value ? 1f : 0f; Power.OnValueChanged += (_, on) => { Lamp.power = on; if (on) Lamp.Scare(first.Heart, 200f, 0.6f); }; air = Sfx.Endless(gameObject, "factory", 1f, 0f); hum = Sfx.Endless(gameObject, "power_hum", 0f, 0f); if (!IsServer) return;
            NetworkManager.SceneManager.OnSceneEvent += OnScene; together = NetworkManager.ConnectedClientsIds.Count > 1; if (!together) Begin();
        }
        public override void OnNetworkDespawn() { if (IsServer && NetworkManager != null && NetworkManager.SceneManager != null) NetworkManager.SceneManager.OnSceneEvent -= OnScene; }

        // ---------- who is in it ----------

        /// <summary>Everybody loads the map at the same time. Nobody may appear before the last one is ready, or the slower ones never see them.</summary>
        bool together;
        void OnScene(SceneEvent e)
        {
            // Those who come in while the night runs are ready when they have caught up with everything that happened.
            if (e.SceneEventType == SceneEventType.SynchronizeComplete || e.SceneEventType == SceneEventType.LoadComplete && !together && e.SceneName == gameObject.scene.name) SpawnPlayer(e.ClientId);
            else if (e.SceneEventType == SceneEventType.LoadEventCompleted && e.SceneName == gameObject.scene.name) Begin();
        }
        void Begin() { together = false; Crew.Me.Go(Together.Night); foreach (var id in NetworkManager.ConnectedClientsIds.ToArray()) SpawnPlayer(id); Orders.Value = Count; }

        /// <summary>Puts a player into the night. Somebody who was already in it gets back everything they had, at the place where they were.</summary>
        void SpawnPlayer(ulong id)
        {
            if (together || !NetworkManager.ConnectedClients.ContainsKey(id)) return; var m = Crew.Me.By(id); if (m == null || !spawned.Add(id)) return; var kept = m.kept; m.kept = null; var spot = StartSpot(m.number); var at = spot.position; var turn = spot.rotation; bool back = kept != null && Arrival.Instance is not { Riding: true };
            if (back) { at = Map.Ground(kept.at) + Vector3.up * 0.05f; turn = Quaternion.Euler(0, kept.yaw, 0); } var g = Instantiate(playerPrefab, at, turn); g.GetComponent<PlayerAvatar>().ServerPrepare(m.number, back ? kept : null); g.GetComponent<NetworkObject>().SpawnAsPlayerObject(id, true); Crew.Me.Arrived(id);
        }
        /// <summary>The network gave this connection up. If the same person comes back, they come with a new one.</summary>
        public void ServerGone(ulong id) => spawned.Remove(id);
        Transform StartSpot(int number) { var a = Arrival.Instance != null ? Arrival.Instance.SpotFor(number) : null; return a != null ? a : starts[number % starts.Length]; }
        public Transform HookSpot(int number) => hooks[number % hooks.Length];

        // ---------- the night ----------

        /// <summary>Someone pushed a card into the clock. The shift begins.</summary>
        public void ServerClockIn()
        {
            if (State.Value != Phase.Lobby || !SuitAllowed) return; Orders.Value = Count; var pick = ForcePlan ?? Fitting(Rules.players).OrderBy(_ => Random.value).ToArray(); ulong plan = 0; for (int i = 0; i < Orders.Value - 1; i++) plan |= (ulong)pick[i % pick.Length] << (i * 8); Plan.Value = plan; Length.Value = Rules.Night; StartedAt.Value = Now; State.Value = Phase.Night; first.ServerStart(); SayRpc("ORDER|" + first.title, 6f);
        }
        /// <summary>The automatic test picks its own orders.</summary>
        public static int[] ForcePlan;

        public void ServerOrderDone(WorkOrder o)
        {
            if (o == first) { Power.Value = true; PowerSince.Value = Now; firstVisit = Time.time + 16f; away = 999f; for (int i = 0; i < Rules.WorkersFirst; i++) Raise(); }
            else if (Current.Value < Orders.Value) { for (int i = 0; i < Rules.WorkersMore; i++) Raise(); stress = Mathf.Max(0, stress - 0.3f); }
            if (o == last) return; Current.Value++; BellRpc(); var next = OrderAt(Current.Value); if (Current.Value >= Orders.Value) State.Value = Phase.Escape; next.ServerStart(); SayRpc("ORDER|" + next.title, 6f); Show.Me?.ServerOrderDone(Current.Value, Orders.Value); if (o != first) Intercom.Me?.ServerTopic("done"); Debug.Log("[MonsterSuit] order done: " + o.title + ", next: " + next.title);
        }
        [Rpc(SendTo.Everyone)] void BellRpc() => Sfx.Here("order_done");

        // ---------- when nobody gets on ----------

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

        /// <summary>One more empty suit starts to work, somewhere nobody is looking.</summary>
        void Raise()
        {
            Worker w = null; foreach (var q in workers) if (!q.Up.Value) { w = q; break; } if (w == null) return; Transform best = null; float far = 0; foreach (var s in stations.OrderBy(_ => Random.value).Take(12)) { float close = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) close = Mathf.Min(close, Map.Far(p.transform.position, s.position)); if (close > far) { far = close; best = s; } } if (best != null) w.ServerRise(best.position, (byte)Random.Range(0, 3));
        }
        public Transform FreeStation(Worker who)
        {
            for (int i = 0; i < 12; i++) { var s = stations[Random.Range(0, stations.Length)]; bool taken = false; foreach (var w in workers) if (w != who && w.Station == s) taken = true; if (!taken && Vector3.Distance(s.position, who.transform.position) > 2f && Vector3.Distance(s.position, who.transform.position) < 26f) return s; } return null;
        }

        /// <summary>The house hums to itself. Outside one only hears that close to its walls, so the forest, the street and the yards sound like themselves.</summary>
        static float Walls() { var c = Camera.main; if (c == null) return 0f; float near = 99f; var p = c.transform.position; foreach (var (a, b) in Map.Blocks) near = Mathf.Min(near, Vector3.Distance(p, Vector3.Min(Vector3.Max(p, a), b))); return Mathf.InverseLerp(16f, 3f, near); }
        void Update()
        {
            if (Time.timeScale == 0f && IsSpawned) { paused += Time.unscaledDeltaTime; return; }
            if (!IsSpawned) return; Light(); if (!IsServer || Time.deltaTime <= 0) return; if (State.Value == Phase.Lobby && !together && Orders.Value != Count) Orders.Value = Count; if (State.Value == Phase.Night || State.Value == Phase.Escape) { Direct(Time.deltaTime); Nudge(Time.deltaTime); Judge(); }
        }

        /// <summary>The bounced light fades from the dark factory to the lit one, together with the lamps.</summary>
        void Light()
        {
            float quiet = PlayerAvatar.Local != null ? 1f - 0.75f * PlayerAvatar.Local.Near : 1f; Sfx.Fade(hum, Power.Value && !OpenAir.On ? quiet : 0f); Sfx.Fade(air, Arrival.Instance != null && !Arrival.Instance.Over ? 0f : (OpenAir.On ? 0.3f * Walls() : 1f) * quiet); float want = Power.Value ? 1f : 0f; if (blended && Mathf.Approximately(blend, want)) return; blend = Mathf.MoveTowards(blend, want, Time.deltaTime * 0.7f); blended = true; var v = ProbeReferenceVolume.instance; if (v == null || !v.isInitialized || v.currentBakingSet == null) return; if (v.lightingScenario != "Power off") v.lightingScenario = "Power off"; v.BlendLightingScenario("Power on", blend);
        }

        void Direct(float dt)
        {
            if (!Power.Value) return; if (now == null) now = Choose(); if (now == null) return; var rules = Rules; if (firstVisit > 0) { if (Time.time < firstVisit) return; firstVisit = 0; away = 0; }
            float near = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) near = Mathf.Min(near, Map.Far(p.transform.position, now.transform.position)); bool chase = now.Prey.Value != ulong.MaxValue && now.Angry;
            if (now.Away)
            {
                stress = Mathf.Max(0, stress - dt * 0.03f); away -= dt; if (Rage && away > 1f) away = 1f; if (away > 0) return; var where = Rage ? ragePoint : Target(); now.ServerCome(where, Rage ? 4f : Mathf.Lerp(10f, 6.5f, Pressure)); visit = 0; hint = 16f; Debug.Log("[MonsterSuit] " + now.called + " comes, pressure " + Pressure.ToString("0.00")); return;
            }
            if (Show.Busy || now is Hush { State: { Value: Mood.Hang } }) return; here += dt; visit += dt; stress = Mathf.Clamp(stress + dt * (chase ? 0.028f : near < 7f ? 0.02f : near < 14f ? 0.008f : -0.004f), 0f, 1.4f); hint -= dt; if (hint <= 0 && !chase) { hint = Mathf.Lerp(22f, 13f, Pressure); now.ServerArea(Target(), Mathf.Lerp(9f, 5.5f, Pressure)); }
            if (!Rage && !chase && !KeepHim && (stress > 1f || visit > rules.Visit(Pressure))) now.ServerSendAway();
        }
        /// <summary>A monster has left the building. Another one may come next time, if the map has more than one.</summary>
        public void ServerLeft(Monster m) { if (m != now) return; away = Mathf.Max(away, Rage ? 3f : Rules.Rest(Pressure) * Random.Range(0.75f, 1.25f)); hurried = false; now = Choose(); }
        Monster Choose() { var a = Monster.All.FindAll(m => m.IsSpawned); return a.Count == 0 ? null : a[Random.Range(0, a.Count)]; }

        /// <summary>A rough place to look: near whoever is alone. Never the exact spot.</summary>
        Vector3 Target()
        {
            PlayerAvatar pick = null; float best = -1; foreach (var p in PlayerAvatar.Players) { if (p.Gone) continue; float lonely = 12f; foreach (var q in PlayerAvatar.Players) if (q != p && !q.Gone) lonely = Mathf.Min(lonely, Map.Far(p.transform.position, q.transform.position)); lonely += Random.value * 6f; if (lonely > best) { best = lonely; pick = p; } } if (pick == null) return Map.Somewhere; var o = Random.insideUnitCircle.normalized * Random.Range(5f, 10f); return Map.Ground(pick.transform.position + new Vector3(o.x, 0, o.y));
        }

        void Judge()
        {
            int inside = 0, safe = 0, free = 0; foreach (var p in PlayerAvatar.Players) { if (p.State.Value == Fate.Safe) safe++; else if (p.State.Value != Fate.Out) { inside++; if (p.State.Value == Fate.Free) free++; } } if (PlayerAvatar.Players.Count == 0) return;
            byte wait = (byte)(inside == 0 && Hour < 6f ? Kept() : 0); if (Holding.Value != wait) Holding.Value = wait; if (wait > 0) return;
            if (inside == 0) { if (last.Going) return; End(safe > 0 ? Phase.Won : Phase.Lost); return; } if (Hour >= 6f) End(safe > 0 ? Phase.Won : Phase.Lost);
        }
        /// <summary>Somebody whose line broke still has a place in this night. How many seconds it is kept for them, when nobody else is left. Whoever left on purpose is not waited for.</summary>
        static int Kept()
        {
            float most = 0; foreach (var m in Crew.Me.State.mates) { if (m.kept == null || m.left || m.kept.state == Fate.Out || m.kept.state == Fate.Safe) continue; most = Mathf.Max(most, m.stay != Stay.Gone ? 1f /* on the way back in */ : Patience - (Time.realtimeSinceStartup - m.goneAt)); } return Mathf.CeilToInt(most);
        }
        void End(Phase how) { if (how == Phase.Won) last.Done.Value = true; EndedAt.Value = Now; State.Value = how; Crew.Me.Go(Together.Over); foreach (var w in workers) if (w.Up.Value) w.ServerFall(); Debug.Log("[MonsterSuit] the night ended: " + how + " at " + Hour.ToString("0.0")); }

        /// <summary>Everyone back to the break room for another night. The map is loaded fresh, so nothing is left over.</summary>
        public void ServerAgain() { if (!IsServer) return; Crew.Me.Go(Together.Loading); Arrival.Skip = true; NetworkManager.SceneManager.LoadScene(gameObject.scene.name, LoadSceneMode.Single); }

        // ---------- things that happen ----------

        /// <summary>A sound that others can react to.</summary>
        public void ServerNoise(Vector3 at, float range) { if (!IsServer || !Power.Value) return; foreach (var m in Monster.All) if (m.IsSpawned) m.ServerHear(at, range); foreach (var w in workers) if (w.Up.Value) w.ServerHear(at, range); }
        /// <summary>A worker screamed. If he is not in the building, he is on his way now.</summary>
        /// <summary>Only one of them screams at a time, and then it is quiet for a while. A scream has to stay a shock.</summary>
        public bool MayScream => Time.time > screamAt + Rules.ScreamAgain(Pressure); float screamAt = -99f;
        public void ServerAlarm(Vector3 at, PlayerAvatar who) { screamAt = Time.time; Alarms.Value++; if (!Power.Value || now == null) return; if (now.Away) { if (Time.time > calmUntil && (firstVisit <= 0 || stress < 0.8f)) { if (!hurried) { hurried = true; away = Mathf.Max(Mathf.Min(away, Rules.Alarm), away * 0.6f); } } } else now.ServerHear(at, 60f); }
        public void ServerRage(float seconds, Vector3 at) { rageUntil = Time.time + seconds; ragePoint = at; if (now == null || now.Away) away = Mathf.Min(away, 2.5f); else now.ServerHear(at, 90f); RageRpc(); }
        [Rpc(SendTo.Everyone)] void RageRpc() { Sfx.Here("rage"); Lamp.Scare(Camera.main != null ? Camera.main.transform.position : Vector3.zero, 60f, 1.4f); }
        public void ServerFlash(Vector3 at, float power) => FlashRpc(at, power);
        [Rpc(SendTo.Everyone)] void FlashRpc(Vector3 at, float power) => StartCoroutine(Spark(at, power));
        System.Collections.IEnumerator Spark(Vector3 at, float power) { if (Options.Now.calmLights || flash == null) yield break; flash.transform.position = at + Vector3.forward * 0.4f; for (float t = 0; t < 0.5f; t += Time.deltaTime) { flash.enabled = Random.value < 0.6f; flash.intensity = power * (1f - t * 2f); yield return null; } flash.enabled = false; }

        public void ServerDressed(PlayerAvatar p, bool on) { foreach (var m in Monster.All) if (m.IsSpawned) m.ServerDressed(p); }
        public void ServerSpotted(PlayerAvatar p) { }
        /// <summary>After he has taken someone, no scream brings him straight back.</summary>
        bool hurried; float here;
        /// <summary>For tests: how much of the night with power he was in the building, from 0 to 1.</summary>
        public float HereShare => Power.Value ? here / Mathf.Max(1f, (float)(Now - PowerSince.Value)) : 0f;
        float calmUntil; public void ServerCaught(PlayerAvatar p) { calmUntil = Time.time + Rules.Mercy; Caught.Value++; p.Hugs.Value++; Intercom.Me?.ServerTopic("caught", p); stress = 0.6f; rageUntil = Mathf.Min(rageUntil, Time.time + 6f); SayAllBut(p); }
        void SayAllBut(PlayerAvatar p) { if (PlayerAvatar.Players.Count > 1) SayRpc("CAUGHT|" + p.Called, 6f); }
        public void ServerLost(PlayerAvatar p) { if (PlayerAvatar.Players.Count > 1) SayRpc("LOST|" + p.Called, 7f); foreach (var w in workers) if (!w.Up.Value) { w.ServerRise(p.transform.position, (byte)(p.Number.Value % 3)); return; } }
        public void ServerTaken(Item i, PlayerAvatar who) { if (i.kind == ItemKind.Pattern) ServerRage(12f, who.transform.position); var o = Order; if (o != null && o.IsSpawned && o.Active.Value) o.Taken(i, who); }
        public void ServerCount(string what) { if (what == "fooled") Fooled.Value++; else if (what == "failed") Failed.Value++; else if (what == "trips") Trips.Value++; }
        public void ServerSay(string text) => SayRpc(text, 5f);
        [Rpc(SendTo.Everyone)] void SayRpc(FixedString128Bytes text, float seconds) => Said?.Invoke(text.ToString(), seconds);
    }
}
