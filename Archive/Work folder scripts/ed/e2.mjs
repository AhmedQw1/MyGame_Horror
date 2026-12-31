import {edit} from './rep.mjs';
edit('Scripts/GameDirector.cs',[
[`    /// <summary>Clocking in, the four orders, the escape, and how it ended.</summary>`,`    /// <summary>Clocking in, the orders, the escape, and how it ended.</summary>`],
[`    /// sends Mr. Hush to a rough area when it was quiet for too long, and calls him off when it was too much.
    /// </summary>
    [Unity`,`    /// sends the monster to a rough area when it was quiet for too long, and calls it off when it was too much.
    /// It finds the orders and monsters of a map by itself. How much of everything there is comes from the Rules, and never from here.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [Unity`],
[`        public Hush hush; public Worker[] workers; public PowerOrder first; public WorkOrder[] others; public ExitOrder last;
        public Transform[] starts, hooks, stations; public GameObject playerPrefab; public Light flash;
        public const int OrdersPerNight = 4;
`,`        /// <summary>All of these may stay empty on a new map, except for the starts and the player. Orders and monsters that are not in here are found anyway.</summary>
        public Monster hush; public Worker[] workers = new Worker[0]; public WorkOrder first; public WorkOrder[] others = new WorkOrder[0]; public WorkOrder last;
        public Transform[] starts, hooks, stations; public GameObject playerPrefab; public Light flash;
`],
[`        /// <summary>Tonight's orders, four bits each, and which one is running.</summary>
        public readonly NetworkVariable<int> Plan = new NetworkVariable<int>(), Current = new NetworkVariable<int>();`,`        /// <summary>Tonight's orders after the first one, eight bits each.</summary>
        public readonly NetworkVariable<ulong> Plan = new NetworkVariable<ulong>();
        /// <summary>Which order is running, and how many there are before the last one.</summary>
        public readonly NetworkVariable<int> Current = new NetworkVariable<int>(), Orders = new NetworkVariable<int>(4);`],
[`Vector3 ragePoint; bool shown; readonly`,`Vector3 ragePoint; Monster now; readonly`],
[`        public float Pressure => Mathf.Clamp01((Current.Value - (Alone ? 1.4f : 0.6f)) / 3.4f + (State.Value == Phase.Escape ? 0.25f : 0f));
        public bool Alone { get { int n = 0; foreach (var p in PlayerAvatar.Players) if (p.InPlay) n++; return n < 2; } }`,`        public float Pressure => Rules.Pressure(Current.Value, State.Value == Phase.Escape);
        /// <summary>How many are still in it. Somebody who drops out makes the night smaller, somebody who comes back makes it bigger again.</summary>
        public int Size { get { int n = 0; foreach (var p in PlayerAvatar.Players) if (p.InPlay) n++; return n; } }
        public Rules Rules => new Rules(Size, Crew.Me != null ? Crew.Me.State.level : Level.Normal);
        public bool Over => State.Value == Phase.Won || State.Value == Phase.Lost;`],
[`fittingRail = Map.RailNear(new Vector3(7f, 0, 13.4f));`,`fittingRail = Map.RailNear(Map.Fitting);`],
[`        public WorkOrder OrderAt(int i) => i == 0 ? first : i < OrdersPerNight ? others[Plan.Value >> ((i - 1) * 4) & 15] : last;
        public WorkOrder Order => State.Value == Phase.Lobby ? Arrival.Instance != null && Arrival.Instance.Stage.Value == Trip.Out ? Arrival.Instance : null : OrderAt(Mathf.Min(Current.Value, OrdersPerNight));

        void Awake() => Instance = this;`,`        public WorkOrder OrderAt(int i) => i == 0 ? first : i < Orders.Value ? others[(int)(Plan.Value >> ((i - 1) * 8) & 255) % others.Length] : last;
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
        int Count => 1 + Mathf.Min(Rules.Orders - 1, Fitting(Rules.players).Length);`],
[`if (on) Lamp.Scare(first.box.position, 200f, 0.6f);`,`if (on) Lamp.Scare(first.Heart, 200f, 0.6f);`],
[`            NetworkManager.SceneManager.OnSceneEvent += OnScene; together = NetworkManager.ConnectedClientsIds.Count > 1; if (!together) SpawnPlayer(NetworkManager.ServerClientId);`,`            NetworkManager.SceneManager.OnSceneEvent += OnScene; together = NetworkManager.ConnectedClientsIds.Count > 1; if (!together) Begin();`],
[`        /// <summary>On "Another night" everyone loads the map again. Nobody may appear before the last one is ready, or the slower ones never see them.</summary>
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
        }`,`        // ---------- who is in it ----------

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
        public void ServerGone(ulong id) => spawned.Remove(id);`],
[`        public Transform StartSpot(int number) { var a`,`        Transform StartSpot(int number) { var a`],
[`starts[Mathf.Clamp(number, 0, 3)]; }
        public Transform HookSpot(int number) => hooks[Mathf.Clamp(number, 0, 3)];`,`starts[number % starts.Length]; }
        public Transform HookSpot(int number) => hooks[number % hooks.Length];`],
[`var pick = Enumerable.Range(0, others.Length).OrderBy(_ => Random.value).Take(OrdersPerNight - 1).ToArray(); int plan = 0; for (int i = 0; i < pick.Length; i++) plan |= pick[i] << (i * 4); if (ForcePlan >= 0) plan = ForcePlan; Plan.Value = plan; Length.Value = Alone ? 2000f : 1700f;`,`Orders.Value = Count; var pick = ForcePlan ?? Fitting(Rules.players).OrderBy(_ => Random.value).ToArray(); ulong plan = 0; for (int i = 0; i < Orders.Value - 1; i++) plan |= (ulong)pick[i % pick.Length] << (i * 8); Plan.Value = plan; Length.Value = Rules.Night;`],
[`        public static int ForcePlan = -1;`,`        public static int[] ForcePlan;`],
[`firstVisit = Time.time + 16f; away = 999f; for (int i = 0; i < (Alone ? 3 : 4); i++) Raise(); }
            else if (Current.Value < OrdersPerNight) { Raise(); if (!Alone) Raise(); stress = Mathf.Max(0, stress - 0.3f); }`,`firstVisit = Time.time + 16f; away = 999f; for (int i = 0; i < Rules.WorkersFirst; i++) Raise(); }
            else if (Current.Value < Orders.Value) { for (int i = 0; i < Rules.WorkersMore; i++) Raise(); stress = Mathf.Max(0, stress - 0.3f); }`],
[`            Current.Value++; BellRpc(); var next = OrderAt(Current.Value); if (Current.Value >= OrdersPerNight) State.Value`,`            if (o == last) return; Current.Value++; BellRpc(); var next = OrderAt(Current.Value); if (Current.Value >= Orders.Value) State.Value`],
[`if (!IsServer || Time.deltaTime <= 0) return; if (State.Value`,`if (!IsServer || Time.deltaTime <= 0) return; if (State.Value == Phase.Lobby && !together && Orders.Value != Count) Orders.Value = Count; if (State.Value`],
[`            if (!Power.Value) return; if (firstVisit > 0)`,`            if (!Power.Value) return; if (now == null) now = Choose(); if (now == null) return; var rules = Rules; if (firstVisit > 0)`],
[`near = Mathf.Min(near, Map.Far(p.transform.position, hush.transform.position)); bool chase = hush.State.Value == Mood.Chase;
            if (hush.Away)`,`near = Mathf.Min(near, Map.Far(p.transform.position, now.transform.position)); bool chase = now.Prey.Value != ulong.MaxValue && now.Angry;
            if (now.Away)`],
[`hush.ServerCome(where,`,`now.ServerCome(where,`],
[`Debug.Log("[MonsterSuit] he comes, pressure "`,`Debug.Log("[MonsterSuit] " + now.called + " comes, pressure "`],
[`hush.ServerArea(Target()`,`now.ServerArea(Target()`],
[`visit > Mathf.Lerp(Alone ? 48f : 60f, Alone ? 85f : 110f, Pressure))) hush.ServerSendAway();`,`visit > rules.Visit(Pressure))) now.ServerSendAway();`],
[`        public void ServerHushLeft() => away = Mathf.Max(away, Rage ? 3f : Mathf.Lerp(Alone ? 46f : 36f, Alone ? 24f : 15f, Pressure) * Random.Range(0.8f, 1.25f));`,`        /// <summary>A monster has left the building. Another one may come next time, if the map has more than one.</summary>
        public void ServerLeft(Monster m) { if (m != now) return; away = Mathf.Max(away, Rage ? 3f : Rules.Rest(Pressure) * Random.Range(0.8f, 1.25f)); now = Choose(); }
        Monster Choose() { var a = Monster.All.FindAll(m => m.IsSpawned); return a.Count == 0 ? null : a[Random.Range(0, a.Count)]; }`],
[`if (pick == null) return Map.Get("Hall").Center;`,`if (pick == null) return Map.Somewhere;`],
[`if (last.Leaving && last.van.transform.position.z > -112f) return; End`,`if (last.Going) return; End`],
[`State.Value = how; foreach (var w in workers)`,`State.Value = how; Crew.Me.Go(Together.Over); foreach (var w in workers)`],
[`        public void ServerAgain() { if (!IsServer) return; Arrival.Skip = true;`,`        public void ServerAgain() { if (!IsServer) return; Crew.Me.Go(Together.Loading); Arrival.Skip = true;`],
[`if (!IsServer || !Power.Value) return; hush.ServerHear(at, range);`,`if (!IsServer || !Power.Value) return; foreach (var m in Monster.All) if (m.IsSpawned) m.ServerHear(at, range);`],
[`Time.time > screamAt + Mathf.Lerp(34f, 20f, Pressure);`,`Time.time > screamAt + Rules.ScreamAgain(Pressure);`],
[`if (!Power.Value) return; if (hush.Away) { if (Time.time > calmUntil && (firstVisit <= 0 || stress < 0.8f)) { away = Mathf.Min(away, Alone ? 11f : 6f); } } else hush.ServerHear(at, 60f); }`,`if (!Power.Value || now == null) return; if (now.Away) { if (Time.time > calmUntil && (firstVisit <= 0 || stress < 0.8f)) { away = Mathf.Min(away, Rules.Alarm); } } else now.ServerHear(at, 60f); }`],
[`ragePoint = at; if (hush.Away) away = Mathf.Min(away, 2.5f); else hush.ServerHear(at, 90f);`,`ragePoint = at; if (now == null || now.Away) away = Mathf.Min(away, 2.5f); else now.ServerHear(at, 90f);`],
[`{ if (Options.Now.calmLights) yield break;`,`{ if (Options.Now.calmLights || flash == null) yield break;`],
[`{ if (hush.IsSpawned) hush.ServerDressed(p); }`,`{ foreach (var m in Monster.All) if (m.IsSpawned) m.ServerDressed(p); }`],
[`calmUntil = Time.time + (Alone ? 48f : 22f);`,`calmUntil = Time.time + Rules.Mercy;`],
]);
edit('Scripts/PlayerAvatar.Ride.cs',[
[`GameDirector.Instance.last.Cranked.Value < 0 && Time.time`,`!(GameDirector.Instance.last is ExitOrder { Started: true }) && Time.time`],
[`void HornRpc() { if (Time.time < hornAt) return;`,`void HornRpc() { if (Time.time < hornAt || Van.Instance == null || Van.Instance.At(Van.Driver) != this) return;`],
[`lastPos = lastServerPos = transform.position; ServerSpeed = 0; if (IsServer)`,`lastPos = lastServerPos = transform.position; ServerSpeed = 0; graceUntil = Time.time + 2f; if (IsServer)`],
]);
edit('Scripts/ExitOrder.cs',[
[`        public override bool Going =>`,`        /// <summary>Somebody turned the key. From now on nobody gets out again.</summary>
        public bool Started => Cranked.Value >= 0;
        public override bool Going =>`]]);
edit('Scripts/PlayerAvatar.cs',[
[`public const float AirSeconds = 65f, DressSeconds`,`public const float DressSeconds`],
[`        const int StitchLimit = 3;
`,`        static Rules Rules => GameDirector.Instance.Rules;
        /// <summary>How often you can still be hung up before the night is over for you.</summary>
        public int Left => Mathf.Max(0, Rules.Stitches - Stitches.Value);
`],
[`        public readonly NetworkVariable<FixedString32Bytes> Name = new NetworkVariable<FixedString32Bytes>("", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
`,``],
[`        public bool InPlay =>`,`        /// <summary>Ducked, and really as slow as that. The owner says it, the server believes only what it can see.</summary>
        public bool Low => Crouched.Value && ServerSpeed < 2.6f;
        public bool InPlay =>`],
[`        public string Called => Name.Value.Length > 0 ? Name.Value.ToString() : "Worker " + (Number.Value + 1);
        public static readonly Color[] Tag = { new Color(0.95f, 0.72f, 0.25f), new Color(0.35f, 0.75f, 0.9f), new Color(0.6f, 0.85f, 0.4f), new Color(0.93f, 0.45f, 0.42f) };
`,`        public string Called => Crew.NameOf(Number.Value);
        public Color Tint => Crew.ColorOf(Number.Value);
`],
[`return Crouched.Value ? 1.2f :`,`return Low ? 1.2f :`],
[`            Players.Add(this); if (IsServer) Number.Value = FreeNumber();
`,`            Players.Add(this); if (IsServer) { if (prepared) Number.Value = number; if (kept != null) Restore(); } Crew.Changed += Repaint;
`],
[`lastPos = lastServerPos = transform.position; body.enabled = IsOwner;`,`lastPos = lastServerPos = transform.position; graceUntil = Time.time + 4f; body.enabled = IsOwner && State.Value == Fate.Free;`],
[`            Name.Value = Options.Now.name.Length > 0 ? new FixedString32Bytes(Options.Now.name.Substring(0, Mathf.Min(14, Options.Now.name.Length))) : "";
`,``],
[`            var spot = GameDirector.Instance.StartSpot(Number.Value); Teleport(spot.position, spot.eulerAngles.y);`,`            Teleport(transform.position, transform.eulerAngles.y);`],
[`            if (IsServer) { if (Van.Instance`,`            Crew.Changed -= Repaint; if (IsServer) { Keep(); if (Van.Instance`],
[`        int FreeNumber() { for (int n = 0; n < 4; n++) { bool taken = false; foreach (var p in Players) if (p != this && p.Number.Value == n) taken = true; if (!taken) return n; } return 0; }
`,`        // ---------- dropping out and coming back (server) ----------

        bool prepared; int number; Keepsake kept;
        /// <summary>Told before the player appears: which seat of the crew this is, and what they had when their line broke.</summary>
        public void ServerPrepare(int seat, Keepsake was) { prepared = true; number = seat; kept = was; }
        void Restore()
        {
            Stitches.Value = kept.stitches; Air.Value = kept.air; Suit.Value = kept.suit && kept.state == Fate.Free; SafeUntil = Time.time + 6f; var s = kept.state == Fate.Rail ? Fate.Hook : kept.state; if (s == Fate.Hook) { HungSince.Value = GameDirector.Instance.Now - 60; HungFrom.Value = GameDirector.FittingRail; Why.Value = kept.hunted ? Blame.Lost : Why.Value; } State.Value = s; kept = null;
        }
        /// <summary>The line broke. The night goes on without you, and the crew remembers what you had. Pulling the plug while he is after you does not save you.</summary>
        void Keep()
        {
            var g = GameDirector.Instance; if (g == null || Crew.Me == null || OwnerClientId == NetworkManager.ServerClientId) return; g.ServerGone(OwnerClientId); var m = Crew.Me.Of(Number.Value); if (m == null || Crew.Me.State.phase != Together.Night || NetworkManager.ShutdownInProgress) return; bool hunted = State.Value == Fate.Free && !Riding && Monster.Hunted(this);
            m.kept = new Keepsake { state = hunted ? Fate.Hook : State.Value, hunted = hunted, stitches = Stitches.Value, air = Air.Value, suit = Suit.Value, at = lastServerPos, yaw = transform.eulerAngles.y };
        }
        void Repaint() { if (IsSpawned && painted != Crew.TagOf(Number.Value)) ShowBody(); }
        int painted = -1; static readonly Material[] paints = new Material[8];
        /// <summary>One material for each color of the crew, made from the one on the prefab.</summary>
        Material Paint(int c) { if (paints[c] == null) { var k = Crew.Colors[c]; Color.RGBToHSV(k, out float h, out float s, out _); var q = Color.HSVToRGB(h, Mathf.Clamp01(s * 1.12f), 1f); paints[c] = new Material(tags[0]) { name = tags[0].name + " " + c }; paints[c].SetColor("_BaseColor", new Color(q.r * q.r, q.g * q.g, q.b * q.b) * 1.9f); } return paints[c]; }
`],
[`if (System.Array.IndexOf(tags, m[i]) >= 0) m[i] = tags[Number.Value % tags.Length]; r.sharedMaterials = m; }`,`if (m[i] != null && (System.Array.IndexOf(tags, m[i]) >= 0 || System.Array.IndexOf(paints, m[i]) >= 0)) m[i] = Paint(painted); r.sharedMaterials = m; }`],
[`            int kind = Number.Value % 3; for (int i`,`            painted = Crew.TagOf(Number.Value); int kind = Number.Value % 3; for (int i`],
[`            ShowBody(); if (IsOwner) { body.enabled = now == Fate.Free;`,`            graceUntil = Time.time + 3f; ShowBody(); if (IsOwner) { body.enabled = now == Fate.Free;`],
[`            float d = Vector3.Distance(transform.position, lastServerPos); lastServerPos = transform.position; if (d < 2f)`,`            if (!Honest(dt)) return; float d = Vector3.Distance(transform.position, lastServerPos); lastServerPos = transform.position; if (Crew.Me.Silent(OwnerClientId) && !Monster.Hunted(this)) SafeUntil = Mathf.Max(SafeUntil, Time.time + 1f); if (d < 2f)`],
[`-step / AirSeconds`,`-step / Rules.Air`],
[`g.ServerNoise(Chest, 12f); g.hush.ServerDoubt(this, 0.45f);
        }`,`g.ServerNoise(Chest, 12f); foreach (var m in Monster.All) if (m.IsSpawned) m.ServerDoubt(this, 0.45f);
        }

        /// <summary>
        /// Your own computer moves you, so you never feel the distance to the host. The host only checks that nobody is faster than legs can be.
        /// The allowance grows while you stand still, so a line that stalls for a moment does not throw anybody back.
        /// </summary>
        bool Honest(float dt)
        {
            if (IsOwner || State.Value != Fate.Free || HiddenIn != null || Time.time < graceUntil) { stride_ = 24f; return true; } var step = transform.position - lastServerPos; step.y = 0; stride_ = Mathf.Min(24f, stride_ + 6.6f * dt) - step.magnitude; if (stride_ > 0) return true;
            Debug.LogWarning("[MonsterSuit] " + Called + " was too fast and is put back"); ServerMove(lastServerPos, transform.eulerAngles.y); return false;
        }
        float stride_ = 24f, graceUntil;
        /// <summary>The server puts you somewhere else.</summary>
        public void ServerMove(Vector3 to, float facing) { graceUntil = Time.time + 2.5f; MoveRpc(to, facing); }
        /// <summary>So and so many times a second, with a small reserve. Keeps a broken or changed game from flooding the night.</summary>
        struct Bucket { float left, at; bool begun; public bool Take(float perSecond, float most) { if (!begun) { begun = true; left = most; at = Time.time; } left = Mathf.Min(most, left + (Time.time - at) * perSecond); at = Time.time; if (left < 1f) return false; left--; return true; } }
        Bucket uses, noises, suits_;`],
[`void SuitRpc(bool on) { if (Gone || Suit.Value == on || on && Big != null) return;`,`void SuitRpc(bool on) { if (Gone || Suit.Value == on || on && Big != null || !GameDirector.Instance.SuitAllowed || HiddenIn != null || !suits_.Take(1.1f, 3f)) return;`],
[`void NoiseRpc(float range) => GameDirector`,`void NoiseRpc(float range) { if (noises.Take(2f, 3f)) GameDirector`],
[`Mathf.Min(range, 16f));
`,`Mathf.Min(range, 16f)); }
`],
[`held = Target; holdFor = 0; if (held.KeepHeld) HoldRpc(held, true); }
            if (held.KeepHeld) return; float need = held.HoldTime(this); if (need <= 0) { UseRpc(held);`,`held = Target; holdFor = 0; if (held.KeepHeld) HoldRpc(held, true); else if (held.HoldTime(this) > 0) BeginRpc(held); }
            if (held.KeepHeld) return; float need = held.HoldTime(this); if (need <= 0) { if (held is Door door) door.Guess(this); UseRpc(held);`],
[`void UseRpc(NetworkBehaviourReference what) { if (what.TryGet(out Interactable it) && CanUse(it)) it.ServerUse(this); }`,`void BeginRpc(NetworkBehaviourReference what) { begun = what.TryGet(out Interactable it) ? it : null; begunAt = Time.time; }
        Interactable begun; float begunAt;
        /// <summary>The server has its own clock for things that take time. Too early is not refused, it only has to wait for the rest.</summary>
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void UseRpc(NetworkBehaviourReference what)
        {
            if (!what.TryGet(out Interactable it) || !CanUse(it) || !uses.Take(7f, 8f)) return; float wait = it.HoldTime(this) * 0.88f - (begun == it ? Time.time - begunAt : 0f); begun = null; if (wait <= 0.02f) it.ServerUse(this); else StartCoroutine(Later(it, wait));
        }
        IEnumerator Later(Interactable it, float wait) { yield return new WaitForSeconds(wait); if (it != null && IsSpawned && CanUse(it)) it.ServerUse(this); }`],
[`foreach (var d in Door.All) if (d.Shut && Vector3.Distance(d.Point, Chest) < 1.05f) { BargeRpc(d); return; }`,`foreach (var d in Door.All) if (d.Closed && Vector3.Distance(d.Point, Chest) < 1.05f) { if (!d.Locked.Value) d.Guess(this, true); BargeRpc(d); return; }`],
[`void BargeRpc(NetworkBehaviourReference what) { if (what.TryGet(out Door d) && Vector3.Distance(d.Point, Chest) < 2f)`,`void BargeRpc(NetworkBehaviourReference what) { if (what.TryGet(out Door d) && !Gone && Vector3.Distance(d.Point, Chest) < 2.6f)`],
[`        public void ServerCatch(Blame why = Blame.Seen)
        {
            if (Gone) return; Why.Value = why;`,`        public void ServerCatch(Blame why = Blame.Seen, Monster by = null)
        {
            if (Gone) return; Why.Value = why;`],
[`State.Value = Fate.Rail; CaughtRpc(); GameDirector`,`State.Value = Fate.Rail; CaughtRpc(by != null ? by : GameDirector.Instance.hush); GameDirector`],
[`[Rpc(SendTo.Owner)] void CaughtRpc() => StartCoroutine(Scare());

        IEnumerator Scare()
        {
            scared = true; OrderUp = false; Torch.Value = false; var hush = GameDirector.Instance.hush; bool soft`,`[Rpc(SendTo.Owner)] void CaughtRpc(NetworkBehaviourReference by) => StartCoroutine(Scare(by.TryGet(out Monster m) ? m : GameDirector.Instance.hush));

        IEnumerator Scare(Monster hush)
        {
            if (hush == null) yield break; scared = true; OrderUp = false; Torch.Value = false; bool soft`],
[`            if (State.Value != Fate.Hook) return; Stitches.Value++; if (Stitches.Value >= StitchLimit)`,`            if (State.Value != Fate.Hook || GameDirector.Instance.Now - HungSince.Value - RailSeconds < 1.3) return; Stitches.Value++; if (Left <= 0)`],
[`SafeUntil = Time.time + 7f; MoveRpc(to, 180f);`,`SafeUntil = Time.time + 7f; ServerMove(to, 180f);`],
[`            var h = GameDirector.Instance != null ? GameDirector.Instance.hush : null; if (h == null || h.Away || Gone) return 0f;`,`            var h = Monster.Closest(transform.position); if (h == null || Gone) return 0f;`],
[`float close = Closeness(); var h = GameDirector.Instance.hush; bool chased = h.Hunts(this);`,`float close = Closeness(); bool chased = Monster.Hunted(this);`],
[`Cam.transform.SetPositionAndRotation(new Vector3(-9f, 3.2f, -30f), Quaternion.Euler(4f, Mathf.Sin(Time.time * 0.1f) * 12f, 0));`,`var way = Map.WatchTurn; way.y += Mathf.Sin(Time.time * 0.1f) * 12f; Cam.transform.SetPositionAndRotation(Map.WatchFrom, Quaternion.Euler(way));`],
]);
edit('Scripts/Online/Crew.cs',[
[`public class Keepsake { public Fate state;`,`public class Keepsake { public Fate state; public bool hunted;`],
[`m.client = ulong.MaxValue; if (GameDirector.Instance != null) GameDirector.Instance.ServerKeep(old); net.Dis`,`net.Dis`],
[`"You came back from somewhere else."); }`,`"You came back from somewhere else."); m.client = ulong.MaxValue; }`],
[`"The night has begun, and this crew does not let anybody in late.";`,`"The night has begun, and this crew does not let anybody in late."; if (State.phase == Together.Night && GameDirector.Instance != null && GameDirector.Instance.State.Value == Phase.Escape) return "This crew is already on its way out. Try again when they are back.";`],
]);
edit('Scripts/Door.cs',[
[`float angle, pace = 200f; double shutAt;`,`float angle, pace = 200f, guessUntil; sbyte guess;`],
[`        public bool Shut => Side.Value == 0;
        public override void OnNetworkSpawn() {`,`        public bool Shut => Side.Value == 0;
        /// <summary>What you see: the server's answer, or for the short moment until it arrives what it will most likely be.</summary>
        sbyte Seen => Time.time < guessUntil ? guess : Side.Value; public bool Closed => Seen == 0;
        /// <summary>On your own computer the door moves at once. The server still decides, and if it says no, the door swings back.</summary>
        public void Guess(PlayerAvatar who, bool run = false) { if (IsServer || Locked.Value) return; guess = Closed ? Away(who.transform.position) : (sbyte)0; guessUntil = Time.time + 0.6f; pace = run ? 520f : 170f; }
        public override void OnNetworkSpawn() { Side.OnValueChanged += (_, __) => guessUntil = 0;`],
[`float want = Side.Value * 96f; if (Mathf.Approximately(angle, want)) { panel.enabled = Shut; return; }`,`float want = Seen * 96f; if (Mathf.Approximately(angle, want)) { panel.enabled = Closed; return; }`],
[`public override string Prompt(PlayerAvatar who) => Shut ?`,`public override string Prompt(PlayerAvatar who) => Closed ?`],
]);
edit('Scripts/Van.cs',[
[`            if (IsOwner) Drive(dt); else mine = false;`,`            if (IsOwner) Drive(dt); else { mine = false; if (IsServer) Honest(dt); }`],
[`        // ---------- everyone ----------

        void Update()`,`        /// <summary>The computer of the driver moves the car. The host makes sure that it never moves faster than it can.</summary>
        void Honest(float dt)
        {
            var step = transform.position - last; step.y = 0; if (Mode.Value == Gear.Parked || Time.time < graceUntil) { reserve = 70f; return; } reserve = Mathf.Min(70f, reserve + (Top + 2f) * dt) - step.magnitude; if (reserve > 0) return; Debug.LogWarning("[MonsterSuit] the car was too fast and is put back"); PlaceRpc(last, transform.eulerAngles.y, 0); graceUntil = Time.time + 2f; transform.position = last;
        }
        float reserve = 70f, graceUntil;

        // ---------- everyone ----------

        void Update()`],
[`[Rpc(SendTo.Owner)] public void PlaceRpc(`,`/// <summary>The server puts the car somewhere else.</summary>
        public void ServerPlace(Vector3 at, float facing, float speed) { graceUntil = Time.time + 2.5f; PlaceRpc(at, facing, speed); }
        [Rpc(SendTo.Owner)] void PlaceRpc(`],
[`{ if (NetworkObject.OwnerClientId != id) NetworkObject.ChangeOwnership(id); }`,`{ graceUntil = Time.time + 1.5f; if (NetworkObject.OwnerClientId != id) NetworkObject.ChangeOwnership(id); }`],
]);
edit('Scripts/Arrival.cs',[[`van.PlaceRpc(`,`van.ServerPlace(`,true]]);
