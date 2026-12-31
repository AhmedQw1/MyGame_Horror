import {edit} from './rep.mjs';
edit('Scripts/Map.cs',[
[`        public class Room
        {
            public int index;`,`        [System.Serializable]
        public class Room
        {
            /// <summary>From 1 on. Lamps with this number only light this room.</summary>
            public int index;`],
[`    /// <summary>The plan of the factory in numbers. The builder and the game both read it, so they always agree.</summary>`,`    /// <summary>The plan of the map in numbers. The builder and the game both read it, so they always agree. The first map is written here, others bring a MapPlan.</summary>`],
[`        public static readonly Room[] rooms =
`,`        static MapPlan plan;
        /// <summary>A map brings its own plan when it wakes up, and takes it away again when it goes.</summary>
        public static void Use(MapPlan p, MapPlan only = null) { if (only != null && plan != only) return; plan = p; path = null; }
        public static Room[] rooms => plan != null ? plan.rooms : works;
        public static Vector3 Fitting => plan != null ? plan.fitting : new Vector3(7f, 0, 13.4f);
        public static Vector3 WatchFrom => plan != null ? plan.watchFrom : new Vector3(-9f, 3.2f, -30f); public static Vector3 WatchTurn => plan != null ? plan.watchTurn : new Vector3(4f, 0, 0);
        /// <summary>A room with a floor on the level of the street, picked by chance. Good enough as a goal for someone who walks around.</summary>
        public static Vector3 Somewhere { get { var a = rooms; if (a.Length == 0) return Vector3.zero; for (int i = 0; i < 12; i++) { var r = a[Random.Range(0, a.Length)]; if (r.y < 0.5f && r.name != "Yard" && r.name != "Entry") return r.Center; } return a[0].Center; } }
        static readonly Room[] works =
`],
[`        static readonly Vector2[] corners = {`,`        static Vector2[] corners => plan != null ? plan.rail : track; static readonly Vector2[] track = {`],
[`                if (path != null) return path;
`,`                if (path != null) return path; if (corners.Length < 3) { path = new List<Vector3> { Vector3.up * RailHeight, new Vector3(1, RailHeight, 0) }; along = new[] { 0f, 1f, 2f }; length = 2f; return path; }
`],
]);
edit('Scripts/WorkOrder.cs',[
[`    /// <summary>One job of the night. It says what is written on the clipboard, where to go, and when it is finished.</summary>
    public abstract class WorkOrder : NetworkBehaviour
    {
        public string title, reason, tip; public Transform[] marks;
`,`    /// <summary>When an order comes: always as the first one, some nights in the middle, always at the end, or on its own next to the list.</summary>
    public enum Turn : byte { First, Middle, Last, Side }

    /// <summary>
    /// One job of the night. It says what is written on the clipboard, where to go, and when it is finished.
    /// Put one into a map and the night finds it by itself. What everybody has to see goes into network variables, and only the server changes them.
    /// That is all it takes to work online, also for people who come in late.
    /// </summary>
    public abstract class WorkOrder : NetworkBehaviour
    {
        public string title, reason, tip; public Transform[] marks;
        /// <summary>For how many people this order makes sense. It is never picked for other crews.</summary>
        [Range(1, 4)] public int least = 1, most = 4;
        public virtual Turn When => Turn.Middle;
        /// <summary>The place that stands for it: the box, the machine, the door.</summary>
        public virtual Vector3 Heart => transform.position;
        /// <summary>For the last order: nobody is left inside, but the night is not over yet, because everybody is still on the way out.</summary>
        public virtual bool Going => false;
        /// <summary>Everything that depends on the size of the crew and on how hard the night is. Never count players yourself.</summary>
        protected static Rules Rules => GameDirector.Instance.Rules;
`],
]);
edit('Scripts/PinOrder.cs',[
[`public const int Pins = 4; public readonly NetworkVariable<int> Got = new NetworkVariable<int>();`,`public readonly NetworkVariable<int> Got = new NetworkVariable<int>(), Pins = new NetworkVariable<int>(4);`],
[`foreach (var d in dummies.OrderBy(_ => Random.value).Take(Pins))`,`Pins.Value = Mathf.Min(Rules.By(3, 4, 5, 6), dummies.Length); foreach (var d in dummies.OrderBy(_ => Random.value).Take(Pins.Value))`],
[`if (Got.Value < Pins) return;`,`if (Got.Value < Pins.Value) return;`],
[`+ " of " + Pins, Done.Value)`,`+ " of " + Pins.Value, Done.Value)`],
[`/// <summary>Left behind. Four figures wear a red pin.`,`/// <summary>Left behind. Some figures wear a red pin, one more for each of you.`],
]);
edit('Scripts/PowerOrder.cs',[
[`        public int Load(int i) =>`,`        public override Turn When => Turn.First; public override Vector3 Heart => box.position;
        public int Load(int i) =>`],
]);
edit('Scripts/ExitOrder.cs',[
[`        public override void OnNetworkSpawn() { motor`,`        public override Turn When => Turn.Last; public override Vector3 Heart => gate.position;
        public override bool Going => Leaving && van.transform.position.z > -112f;
        public override void OnNetworkSpawn() { motor`],
[`var h = G.hush; bool here = van.Riders > 0 && !h.Away && Vector3`,`var h = Monster.Closest(van.transform.position); bool here = van.Riders > 0 && h != null && Vector3`],
[`InvokePermission = RpcInvokePermission.Everyone)] void CrankRpc() { if (Cranked.Value >= 0 || van.At(Van.Driver) == null) return;`,`InvokePermission = RpcInvokePermission.Everyone)] void CrankRpc(RpcParams from = default) { var who = van.At(Van.Driver); if (Cranked.Value >= 0 || who == null || who.OwnerClientId != from.Receive.SenderClientId || Rise <= 0.2f) return;`],
]);
edit('Scripts/Arrival.cs',[
[`        void Awake() => Instance = this;
        public override void OnDestroy()`,`        public override Turn When => Turn.Side;
        void Awake() => Instance = this;
        public override void OnDestroy()`],
[`var last = G != null ? G.last : null;`,`var last = G != null ? G.last as ExitOrder : null;`],
[`Vector3.Distance(G.hush.transform.position, Road.Gate) > 22f`,`(G.hush == null || Vector3.Distance(G.hush.transform.position, Road.Gate) > 22f)`],
[`if (Session.Alone ? timer < 1.2f : !me.Asked) return;`,`if (timer < (all.Count > 1 ? 3.5f : 1.2f)) return;`],
[`p.MoveRpc(inside[k++ % inside.Length].position, 0); timer = 50f;`,`p.ServerMove(inside[k++ % inside.Length].position, 0); timer = 50f;`],
]);
edit('Scripts/BoardView.cs',[
[`GameDirector.OrdersPerNight`,`g.Orders.Value`],
[`new Line("Finish three more orders", false)`,`new Line("Finish " + (g.Orders.Value - 1) + " more orders", false)`],
[`o is Arrival ? "JOB ONE"`,`o is Arrival ? Crew.Me.Map.job`],
[`lines.Add(new Line("Bring back the power", false));`,`lines.Add(new Line(g.first.title, false));`],
]);
edit('Scripts/Hide.cs',[
[`who.MoveRpc(inside.position, inside.eulerAngles.y); GameDirector.Instance.ServerNoise(Point, 4f); GameDirector.Instance.hush.ServerWatchedHiding(who);`,`who.ServerMove(inside.position, inside.eulerAngles.y); GameDirector.Instance.ServerNoise(Point, 4f); foreach (var m in Monster.All) if (m.IsSpawned) m.ServerWatchedHiding(who);`],
[`p.MoveRpc(outside.position, outside.eulerAngles.y);`,`p.ServerMove(outside.position, outside.eulerAngles.y);`],
]);
edit('Scripts/Hush.cs',[
[`    public enum Blame : byte { Seen, Locker, Moved, NoAir, Dressed, Pattern, Car }

`,``],
[`public partial class Hush : NetworkBehaviour
    {
        public Puppet puppet; public Light lantern;`,`public partial class Hush : Monster
    {
        public Light lantern;`],
[`        public readonly NetworkVariable<ulong> Prey = new NetworkVariable<ulong>(ulong.MaxValue);
        /// <summary>Who he is staring at, not sure yet. The last moment to get out of sight.</summary>
        public readonly NetworkVariable<ulong> Stare = new NetworkVariable<ulong>(ulong.MaxValue);
`,``],
[`        public Puppet Puppet => puppet;
        public Transform Head => puppet.Head;
        public bool Away => State.Value == Mood.Away;
        public bool Angry => State.Value`,`        public Transform Head => puppet.Head;
        public override bool Away => State.Value == Mood.Away;
        public override bool Angry => State.Value`],
[`        public bool Hunts(PlayerAvatar p) => State.Value == Mood.Chase && Prey.Value == p.NetworkObjectId;
        public bool Near(Vector3 at, float d) => !Away && Vector3.Distance(at, transform.position) < d;
`,`        public override bool Hunts(PlayerAvatar p) => State.Value == Mood.Chase && Prey.Value == p.NetworkObjectId;
`],
[`        GameDirector G => GameDirector.Instance;
`,``],
[`* (p.Crouched.Value ? 0.6f : 1f) * Mathf.Lerp(0.8f, 1.35f, G.Pressure);`,`* (p.Low ? 0.6f : 1f) * Mathf.Lerp(0.8f, 1.35f, G.Pressure) * G.Rules.Eyes;`],
[`* Mathf.Lerp(0.7f, 1.3f, G.Pressure);
`,`* Mathf.Lerp(0.7f, 1.3f, G.Pressure) * G.Rules.Eyes;
`],
[`float range = p.Crouched.Value ? 11f : 20f;`,`float range = p.Low ? 11f : 20f;`],
[`(p.Crouched.Value ? 0.95f : 1.6f)`,`(p.Low ? 0.95f : 1.6f)`],
[`public void ServerHear(`,`public override void ServerHear(`],
[`public void ServerDoubt(`,`public override void ServerDoubt(`],
[`public void ServerDressed(`,`public override void ServerDressed(`],
[`public void ServerWatchedHiding(`,`public override void ServerWatchedHiding(`],
[`public void ServerCome(`,`public override void ServerCome(`],
[`public void ServerArea(`,`public override void ServerArea(`],
[`public void ServerSendAway(`,`public override void ServerSendAway(`],
[`public void ServerPull(PlayerAvatar p) {`,`public override void ServerHunt(PlayerAvatar p) { if (Away) { transform.position = Map.Ground(p.transform.position - p.transform.forward * 9f); Land(); } Of(p).lastSeen = Time.time; Of(p).at = p.transform.position; Spot(p); }
        public override void ServerPull(PlayerAvatar p) {`],
[`(raged ? 0.3f : 0f) : s == Mood.Search ? 2.7f : s == Mood.Check ? (Time.time < boost ? 3.1f : 2.3f) : s == Mood.Approach ? 1.9f : s == Mood.Leave ? 2.4f : 1.7f;`,`(raged ? 0.3f : 0f) : s == Mood.Search ? 2.7f : s == Mood.Check ? (Time.time < boost ? 3.1f : 2.3f) : s == Mood.Approach ? 1.9f : s == Mood.Leave ? 2.4f : 1.7f; if (agent.enabled) agent.speed *= G.Rules.Pace;`],
[`Set(Mood.Away); G.ServerHushLeft(); }`,`Set(Mood.Away); G.ServerLeft(this); }`],
[`Map.rooms[Random.Range(0, 10)].Center + Fuzz(3f)`,`Map.Somewhere + Fuzz(3f)`],
[`wait = G.Alone ? Random.Range(2.6f, 3.6f) : Random.Range(3.2f, 5f);`,`wait = G.Rules.Look;`],
[`p.ServerCatch(why);`,`p.ServerCatch(why, this);`],
]);
edit('Scripts/Worker.cs',[
[`float range = p.Crouched.Value ? 6f`,`float range = p.Low ? 6f`],
]);
edit('Editor/Works.Van.cs',[[`var o = director.last; o.van = van;`,`var o = (ExitOrder)director.last; o.van = van;`]]);
