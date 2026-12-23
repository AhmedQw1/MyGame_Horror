using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace MonsterSuit
{
    /// <summary>Clocking in, the four orders, the escape, and how it ended.</summary>
    public enum Phase : byte { Lobby, Night, Escape, Won, Lost }

    /// <summary>
    /// Runs the night. It also decides how much fear is healthy: it knows how long the players were under pressure,
    /// sends Mr. Hush to a rough area when it was quiet for too long, and calls him off when it was too much.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class GameDirector : NetworkBehaviour
    {
        public static GameDirector Instance { get; private set; }
        public Hush hush; public Worker[] workers; public PowerOrder first; public WorkOrder[] others; public ExitOrder last;
        public Transform[] starts, hooks, stations; public GameObject playerPrefab; public Light flash;
        public const int OrdersPerNight = 4;

        public readonly NetworkVariable<Phase> State = new NetworkVariable<Phase>();
        public readonly NetworkVariable<bool> Power = new NetworkVariable<bool>();
        public readonly NetworkVariable<double> PowerSince = new NetworkVariable<double>(), StartedAt = new NetworkVariable<double>(), EndedAt = new NetworkVariable<double>();
        public readonly NetworkVariable<float> Length = new NetworkVariable<float>(1700f);
        /// <summary>Tonight's orders, four bits each, and which one is running.</summary>
        public readonly NetworkVariable<int> Plan = new NetworkVariable<int>(), Current = new NetworkVariable<int>();
        public readonly NetworkVariable<int> Caught = new NetworkVariable<int>(), Fooled = new NetworkVariable<int>(), Failed = new NetworkVariable<int>(), Trips = new NetworkVariable<int>(), Alarms = new NetworkVariable<int>();

        // server only
        float stress, visit, away, rageUntil, firstVisit, hint; Vector3 ragePoint; bool shown; readonly HashSet<ulong> spawned = new HashSet<ulong>();
        // everyone
        float blend; bool blended; static float fittingRail = -1; AudioSource air, hum;
        /// <summary>Short messages on the screen: text and how long.</summary>
        public static event System.Action<string, float> Said;

        /// <summary>The network clock runs on while you are alone and paused, so that time is taken off again.</summary>
        double paused;
        public double Now => (NetworkManager != null && NetworkManager.IsListening ? NetworkManager.ServerTime.Time : Time.timeAsDouble) - paused;
        /// <summary>The clock on the wall, from 0 to 6.</summary>
        public float Hour => State.Value == Phase.Lobby ? 0f : Mathf.Clamp((float)((EndedAt.Value > 0 ? EndedAt.Value : Now) - StartedAt.Value) / Length.Value * 6f, 0f, 6f);
        public float Pressure => Mathf.Clamp01((Current.Value - (Alone ? 1.4f : 0.6f)) / 3.4f + (State.Value == Phase.Escape ? 0.25f : 0f));
        public bool Alone { get { int n = 0; foreach (var p in PlayerAvatar.Players) if (p.InPlay) n++; return n < 2; } }
        public bool Rage => IsServer && Time.time < rageUntil;
        /// <summary>You put it on for the first time in the break room, so nobody learns it too late.</summary>
        public bool SuitAllowed => Arrival.Instance == null || Arrival.Instance.Over;
        public static float FittingRail { get { if (fittingRail < 0) fittingRail = Map.RailNear(new Vector3(7f, 0, 13.4f)); return fittingRail; } }

        public WorkOrder OrderAt(int i) => i == 0 ? first : i < OrdersPerNight ? others[Plan.Value >> ((i - 1) * 4) & 15] : last;
        public WorkOrder Order => State.Value == Phase.Lobby ? Arrival.Instance != null && Arrival.Instance.Stage.Value == Trip.Out ? Arrival.Instance : null : OrderAt(Mathf.Min(Current.Value, OrdersPerNight));

        void Awake() => Instance = this;
        public override void OnDestroy() { base.OnDestroy(); if (Instance == this) Instance = null; }
        public override void OnNetworkSpawn()
        {
            Lamp.power = Power.Value; blend = Power.Value ? 1f : 0f; Power.OnValueChanged += (_, on) => { Lamp.power = on; if (on) Lamp.Scare(first.box.position, 200f, 0.6f); }; air = Sfx.Endless(gameObject, "factory", 1f, 0f); hum = Sfx.Endless(gameObject, "power_hum", 0f, 0f); if (!IsServer) return;
            NetworkManager.SceneManager.OnSceneEvent += OnScene; together = NetworkManager.ConnectedClientsIds.Count > 1; if (!together) SpawnPlayer(NetworkManager.ServerClientId);
        }
        public override void OnNetworkDespawn() { if (IsServer && NetworkManager != null && NetworkManager.SceneManager != null) NetworkManager.SceneManager.OnSceneEvent -= OnScene; }

        /// <summary>On "Another night" everyone loads the map again. Nobody may appear before the last one is ready, or the slower ones never see them.</summary>
        bool together;
        void OnScene(SceneEvent e)
        {
            if (e.SceneEventType == SceneEventType.SynchronizeComplete || e.SceneEventType == SceneEventType.LoadComplete && !together) SpawnPlayer(e.ClientId);
            else if (e.SceneEventType == SceneEventType.LoadEventCompleted) { together = false; foreach (var id in NetworkManager.ConnectedClientsIds) SpawnPlayer(id); }
        }
        void SpawnPlayer(ulong id)
        {
            if (!spawned.Add(id)) return; var at = starts[Mathf.Min(spawned.Count - 1, 3)]; var g = Instantiate(playerPrefab, at.position, at.rotation); g.GetComponent<NetworkObject>().SpawnAsPlayerObject(id, true);
            // Someone who joins a running night starts in the break room like everyone else.
        }
        public Transform StartSpot(int number) { var a = Arrival.Instance != null ? Arrival.Instance.SpotFor(number) : null; return a != null ? a : starts[Mathf.Clamp(number, 0, 3)]; }
        public Transform HookSpot(int number) => hooks[Mathf.Clamp(number, 0, 3)];

        // ---------- the night ----------

        /// <summary>Someone pushed a card into the clock. The shift begins.</summary>
        public void ServerClockIn()
        {
            if (State.Value != Phase.Lobby || !SuitAllowed) return; var pick = Enumerable.Range(0, others.Length).OrderBy(_ => Random.value).Take(OrdersPerNight - 1).ToArray(); int plan = 0; for (int i = 0; i < pick.Length; i++) plan |= pick[i] << (i * 4); if (ForcePlan >= 0) plan = ForcePlan; Plan.Value = plan; Length.Value = Alone ? 2000f : 1700f; StartedAt.Value = Now; State.Value = Phase.Night; first.ServerStart(); SayRpc("ORDER|" + first.title, 6f);
        }
        /// <summary>The automatic test picks its own orders.</summary>
        public static int ForcePlan = -1;

        public void ServerOrderDone(WorkOrder o)
        {
            if (o == first) { Power.Value = true; PowerSince.Value = Now; firstVisit = Time.time + 16f; away = 999f; for (int i = 0; i < (Alone ? 3 : 4); i++) Raise(); }
            else if (Current.Value < OrdersPerNight) { Raise(); if (!Alone) Raise(); stress = Mathf.Max(0, stress - 0.3f); }
            Current.Value++; BellRpc(); var next = OrderAt(Current.Value); if (Current.Value >= OrdersPerNight) State.Value = Phase.Escape; next.ServerStart(); SayRpc("ORDER|" + next.title, 6f); Debug.Log("[MonsterSuit] order done: " + o.title + ", next: " + next.title);
        }
        [Rpc(SendTo.Everyone)] void BellRpc() => Sfx.Here("order_done");

        /// <summary>One more empty suit starts to work, somewhere nobody is looking.</summary>
        void Raise()
        {
            Worker w = null; foreach (var q in workers) if (!q.Up.Value) { w = q; break; } if (w == null) return; Transform best = null; float far = 0; foreach (var s in stations.OrderBy(_ => Random.value).Take(12)) { float close = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) close = Mathf.Min(close, Map.Far(p.transform.position, s.position)); if (close > far) { far = close; best = s; } } if (best != null) w.ServerRise(best.position, (byte)Random.Range(0, 3));
        }
        public Transform FreeStation(Worker who)
        {
            for (int i = 0; i < 12; i++) { var s = stations[Random.Range(0, stations.Length)]; bool taken = false; foreach (var w in workers) if (w != who && w.Station == s) taken = true; if (!taken && Vector3.Distance(s.position, who.transform.position) > 2f && Vector3.Distance(s.position, who.transform.position) < 26f) return s; } return null;
        }

        void Update()
        {
            if (Time.timeScale == 0f && IsSpawned) { paused += Time.unscaledDeltaTime; return; }
            if (!IsSpawned) return; Light(); if (!IsServer || Time.deltaTime <= 0) return; if (State.Value == Phase.Night || State.Value == Phase.Escape) { Direct(Time.deltaTime); Judge(); }
        }

        /// <summary>The bounced light fades from the dark factory to the lit one, together with the lamps.</summary>
        void Light()
        {
            Sfx.Fade(hum, Power.Value && !OpenAir.On ? 1f : 0f); Sfx.Fade(air, Arrival.Instance != null && !Arrival.Instance.Over ? 0f : OpenAir.On ? 0.4f : 1f); float want = Power.Value ? 1f : 0f; if (blended && Mathf.Approximately(blend, want)) return; blend = Mathf.MoveTowards(blend, want, Time.deltaTime * 0.7f); blended = true; var v = ProbeReferenceVolume.instance; if (v == null || !v.isInitialized || v.currentBakingSet == null) return; if (v.lightingScenario != "Power off") v.lightingScenario = "Power off"; v.BlendLightingScenario("Power on", blend);
        }

        void Direct(float dt)
        {
            if (!Power.Value) return; if (firstVisit > 0) { if (Time.time < firstVisit) return; firstVisit = 0; away = 0; }
            float near = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) near = Mathf.Min(near, Map.Far(p.transform.position, hush.transform.position)); bool chase = hush.State.Value == Mood.Chase;
            if (hush.Away)
            {
                stress = Mathf.Max(0, stress - dt * 0.03f); away -= dt; if (Rage && away > 1f) away = 1f; if (away > 0) return; var where = Rage ? ragePoint : Target(); hush.ServerCome(where, Rage ? 4f : Mathf.Lerp(10f, 6.5f, Pressure)); visit = 0; hint = 16f; Debug.Log("[MonsterSuit] he comes, pressure " + Pressure.ToString("0.00")); return;
            }
            visit += dt; stress = Mathf.Clamp(stress + dt * (chase ? 0.028f : near < 7f ? 0.02f : near < 14f ? 0.008f : -0.004f), 0f, 1.4f); hint -= dt; if (hint <= 0 && !chase) { hint = Mathf.Lerp(22f, 13f, Pressure); hush.ServerArea(Target(), Mathf.Lerp(9f, 5.5f, Pressure)); }
            if (!Rage && !chase && (stress > 1f || visit > Mathf.Lerp(Alone ? 48f : 60f, Alone ? 85f : 110f, Pressure))) hush.ServerSendAway();
        }
        public void ServerHushLeft() => away = Mathf.Max(away, Rage ? 3f : Mathf.Lerp(Alone ? 46f : 36f, Alone ? 24f : 15f, Pressure) * Random.Range(0.8f, 1.25f));

        /// <summary>A rough place to look: near whoever is alone. Never the exact spot.</summary>
        Vector3 Target()
        {
            PlayerAvatar pick = null; float best = -1; foreach (var p in PlayerAvatar.Players) { if (p.Gone) continue; float lonely = 12f; foreach (var q in PlayerAvatar.Players) if (q != p && !q.Gone) lonely = Mathf.Min(lonely, Map.Far(p.transform.position, q.transform.position)); lonely += Random.value * 6f; if (lonely > best) { best = lonely; pick = p; } } if (pick == null) return Map.Get("Hall").Center; var o = Random.insideUnitCircle.normalized * Random.Range(5f, 10f); return Map.Ground(pick.transform.position + new Vector3(o.x, 0, o.y));
        }

        void Judge()
        {
            int inside = 0, safe = 0, free = 0; foreach (var p in PlayerAvatar.Players) { if (p.State.Value == Fate.Safe) safe++; else if (p.State.Value != Fate.Out) { inside++; if (p.State.Value == Fate.Free) free++; } } if (PlayerAvatar.Players.Count == 0) return;
            if (inside == 0) { if (last.Leaving && last.van.transform.position.z > -112f) return; End(safe > 0 ? Phase.Won : Phase.Lost); return; } if (Hour >= 6f) End(safe > 0 ? Phase.Won : Phase.Lost);
        }
        void End(Phase how) { if (how == Phase.Won) last.Done.Value = true; EndedAt.Value = Now; State.Value = how; foreach (var w in workers) if (w.Up.Value) w.ServerFall(); Debug.Log("[MonsterSuit] the night ended: " + how + " at " + Hour.ToString("0.0")); }

        /// <summary>Everyone back to the break room for another night. The map is loaded fresh, so nothing is left over.</summary>
        public void ServerAgain() { if (!IsServer) return; Arrival.Skip = true; NetworkManager.SceneManager.LoadScene(gameObject.scene.name, LoadSceneMode.Single); }

        // ---------- things that happen ----------

        /// <summary>A sound that others can react to.</summary>
        public void ServerNoise(Vector3 at, float range) { if (!IsServer || !Power.Value) return; hush.ServerHear(at, range); foreach (var w in workers) if (w.Up.Value) w.ServerHear(at, range); }
        /// <summary>A worker screamed. If he is not in the building, he is on his way now.</summary>
        /// <summary>Only one of them screams at a time, and then it is quiet for a while. A scream has to stay a shock.</summary>
        public bool MayScream => Time.time > screamAt + Mathf.Lerp(34f, 20f, Pressure); float screamAt = -99f;
        public void ServerAlarm(Vector3 at, PlayerAvatar who) { screamAt = Time.time; Alarms.Value++; if (!Power.Value) return; if (hush.Away) { if (Time.time > calmUntil && (firstVisit <= 0 || stress < 0.8f)) { away = Mathf.Min(away, Alone ? 11f : 6f); } } else hush.ServerHear(at, 60f); }
        public void ServerRage(float seconds, Vector3 at) { rageUntil = Time.time + seconds; ragePoint = at; if (hush.Away) away = Mathf.Min(away, 2.5f); else hush.ServerHear(at, 90f); RageRpc(); }
        [Rpc(SendTo.Everyone)] void RageRpc() { Sfx.Here("rage"); Lamp.Scare(Camera.main != null ? Camera.main.transform.position : Vector3.zero, 60f, 1.4f); }
        public void ServerFlash(Vector3 at, float power) => FlashRpc(at, power);
        [Rpc(SendTo.Everyone)] void FlashRpc(Vector3 at, float power) => StartCoroutine(Spark(at, power));
        System.Collections.IEnumerator Spark(Vector3 at, float power) { if (Options.Now.calmLights) yield break; flash.transform.position = at + Vector3.forward * 0.4f; for (float t = 0; t < 0.5f; t += Time.deltaTime) { flash.enabled = Random.value < 0.6f; flash.intensity = power * (1f - t * 2f); yield return null; } flash.enabled = false; }

        public void ServerDressed(PlayerAvatar p, bool on) { if (hush.IsSpawned) hush.ServerDressed(p); }
        public void ServerSpotted(PlayerAvatar p) { }
        /// <summary>After he has taken someone, no scream brings him straight back.</summary>
        float calmUntil; public void ServerCaught(PlayerAvatar p) { calmUntil = Time.time + (Alone ? 48f : 22f); Caught.Value++; stress = 0.6f; rageUntil = Mathf.Min(rageUntil, Time.time + 6f); SayAllBut(p); }
        void SayAllBut(PlayerAvatar p) { if (PlayerAvatar.Players.Count > 1) SayRpc("CAUGHT|" + p.Called, 6f); }
        public void ServerLost(PlayerAvatar p) { if (PlayerAvatar.Players.Count > 1) SayRpc("LOST|" + p.Called, 7f); foreach (var w in workers) if (!w.Up.Value) { w.ServerRise(p.transform.position, (byte)(p.Number.Value % 3)); return; } }
        public void ServerTaken(Item i, PlayerAvatar who) { if (i.kind == ItemKind.Pattern) ServerRage(12f, who.transform.position); }
        public void ServerCount(string what) { if (what == "fooled") Fooled.Value++; else if (what == "failed") Failed.Value++; else if (what == "trips") Trips.Value++; }
        public void ServerSay(string text) => SayRpc(text, 5f);
        [Rpc(SendTo.Everyone)] void SayRpc(FixedString128Bytes text, float seconds) => Said?.Invoke(text.ToString(), seconds);
    }
}
