// Stage 3: hooks for the show, the intercom and the nonsense in the code that is already there.
import fs from 'fs'; const D = process.argv[2] + '/Assets/MonsterSuit/Scripts/'; let bad = 0;
function edit(file, ...pairs) { let s = fs.readFileSync(D + file, 'utf8').replace(/\r\n/g, '\n'); for (const [a, b] of pairs) { const n = s.split(a).length - 1; if (n !== 1) { console.log('NOT ' + n + 'x in ' + file + ': ' + a.slice(0, 100)); bad++; continue } s = s.replace(a, () => b) } fs.writeFileSync(D + file, s) }
edit('Worker.cs',
  ['/// <summary>0 walking, 1 at a machine, 2 staring, 3 screaming.</summary>', '/// <summary>0 walking, 1 at a machine, 2 staring, 3 screaming, 5 on the way to the show, 6 in the audience, 7 dancing.</summary>'],
  ['        public void ServerFall() { agent.enabled = false;', `        Transform place; float hurry;
        /// <summary>A place in the theater until the show is over. Null sends it back to work.</summary>
        public void ServerShow(Transform at)
        {
            if (!Up.Value) return; if (at != null) { place = at; hurry = Time.time + MonsterSuit.Show.Call + 4f; Doing.Value = 5; notice = 0; Seen.Value = ulong.MaxValue; station = null; agent.isStopped = false; agent.speed = 2.7f; agent.SetDestination(at.position); return; }
            if (Doing.Value != 5 && Doing.Value != 6) return; var up = Map.Ground(place.position + place.right * (place.position.x < 0 ? 1.1f : -1.1f)); agent.enabled = true; agent.Warp(up); GetComponent<NetworkTransform>().Teleport(up, transform.rotation, transform.localScale); place = null; Doing.Value = 0; busy = Random.Range(0.5f, 3f);
        }
        void ToShow() { if (Doing.Value == 6) return; Doors(); var to = place.position - transform.position; to.y = 0; if (to.magnitude > 1.7f && Time.time < hurry) return; agent.enabled = false; GetComponent<NetworkTransform>().Teleport(place.position, place.rotation, transform.localScale); transform.SetPositionAndRotation(place.position, place.rotation); Doing.Value = 6; }
        /// <summary>Disco. When it is over, the ones that nobody sees stand somewhere else.</summary>
        public void ServerDance(bool on)
        {
            if (!Up.Value || Doing.Value == 5 || Doing.Value == 6) return; if (on) { Doing.Value = 7; notice = 0; agent.isStopped = true; Seen.Value = ulong.MaxValue; return; } if (Doing.Value != 7) return; Doing.Value = 0; agent.isStopped = false; station = null; busy = 1f; float near = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) near = Mathf.Min(near, Map.Far(p.transform.position, transform.position)); if (near < 9f) return;
            for (int i = 0; i < 10; i++) { var s = G.stations[Random.Range(0, G.stations.Length)].position; near = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) near = Mathf.Min(near, Map.Far(p.transform.position, s)); if (near > 11f) { var g = Map.Ground(s); agent.Warp(g); GetComponent<NetworkTransform>().Teleport(g, transform.rotation, transform.localScale); return; } }
        }
        public void ServerFall() { agent.enabled = false; place = null;`],
  ['            quiet -= dt; PlayerAvatar see = null; float near = 99f;\n', '            if (place != null) { ToShow(); return; } if (Doing.Value == 7) { agent.isStopped = true; return; } quiet -= dt; PlayerAvatar see = null; float near = 99f;\n'],
  ['if (shown == 1) body.Hold("interact", 0.7f); }', 'if (shown == 1) body.Hold("interact", 0.7f); if (shown == 6) body.Hold("sitting-idle", 0.7f); } if (dances == null) { dances = new Dance[suits.Length]; for (int i = 0; i < suits.Length; i++) dances[i] = suits[i].GetComponent<Dance>(); } var step_ = dances[Kind.Value % suits.Length]; if (step_ != null) { step_.power = Doing.Value == 7 ? 1f : 0f; step_.style = (int)(NetworkObjectId % 3); } body.transform.localPosition = Vector3.up * (Nonsense.Lift * 0.55f);'],
  ['body.walk = "zombie-walk"; body.walkPace = 0.9f;', 'body.walk = "zombie-walk"; body.walkPace = 0.9f; body.runFrom = 2.2f; body.run = "zombie-run"; body.runPace = 3f;'],
  ['        Vector3 turnTo;\n', '        Vector3 turnTo; Dance[] dances;\n']);
edit('Hush.cs',
  ['            if (staring != null) return; if (agent.enabled && s != Mood.Inspect && s != Mood.Grab && Doors()) return;\n', '            if (staring != null) return; if (agent.enabled && s != Mood.Inspect && s != Mood.Grab && Doors()) return; if (Watching(s)) return;\n'],
  ['        /// <summary>The director sends him somewhere. He comes along the rail', `        /// <summary>During the show he stands in the back row. He never sits.</summary>
        bool Watching(Mood s)
        {
            var seat = MonsterSuit.Show.Seat; if (seat == null || s != Mood.Patrol && s != Mood.Check && s != Mood.Search && s != Mood.Leave) return false; if (s != Mood.Patrol) Set(Mood.Patrol); area = seat.position; areaSize = 3f; if (Vector3.Distance(transform.position, seat.position) > 0.8f) { if ((goal - seat.position).sqrMagnitude > 0.01f || !agent.hasPath) { goal = seat.position; Go(goal); } return true; } if (agent.enabled) agent.isStopped = true; Face(seat.position + seat.forward * 5f, 120f); return true;
        }

        /// <summary>The director sends him somewhere. He comes along the rail`],
  ['            float d = Map.Far(at, transform.position); if (d > range) return; area = Map.Ground(at', '            if (MonsterSuit.Show.Seat != null) return; float d = Map.Far(at, transform.position); if (d > range) return; area = Map.Ground(at']);
edit('GameDirector.cs',
  ['SayRpc("ORDER|" + next.title, 6f); Debug.Log("[MonsterSuit] order done: "', 'SayRpc("ORDER|" + next.title, 6f); Show.Me?.ServerOrderDone(Current.Value, Orders.Value); if (o != first) Intercom.Me?.ServerTopic("done"); Debug.Log("[MonsterSuit] order done: "'],
  ['            visit += dt; stress =', '            if (Show.Busy) return; visit += dt; stress ='],
  ['Caught.Value++; stress = 0.6f;', 'Caught.Value++; p.Hugs.Value++; Intercom.Me?.ServerTopic("caught", p); stress = 0.6f;']);
edit('PlayerAvatar.cs',
  ['float d = Vector3.Distance(transform.position, lastServerPos); lastServerPos = transform.position;', 'var went = transform.position - lastServerPos; float d = went.magnitude; if (d > 0.002f && d < 2f) ServerWay = Vector3.Lerp(ServerWay, went / d, 1f - Mathf.Exp(-9f * dt)); lastServerPos = transform.position;'],
  ['Vector3.up * (eye - 0.05f * jolt * o.shake)', 'Vector3.up * (eye - 0.05f * jolt * o.shake + Nonsense.Lift * 0.34f)'],
  ['        void Interact(Controls c, float dt)\n        {\n', '        void Interact(Controls c, float dt)\n        {\n            if (c.use && Target == null && Load is { kind: ItemKind.Toy }) SqueezeRpc();\n']);
{ let f = D + 'PlayerAvatar.cs', s = fs.readFileSync(f, 'utf8'); const a = '(Suit.Value ? (night && !Gone ? -step / Rules.Air : 0f) : step / 16f)'; if (s.split(a).length !== 2) { console.log('air not found'); bad++ } s = s.replace(a, '(Suit.Value ? (night && !Gone && !Show.Breathes(this) ? -step / Rules.Air : 0f) : step / 16f)'); fs.writeFileSync(f, s) }
edit('PlayerAvatar.Fun.cs',
  ['        /// <summary>A giant head on your shoulders.', `        /// <summary>Also for the awards: how often he had you, how far you walked, how long you hid or wore a head, and how much you got done.</summary>
        public readonly NetworkVariable<byte> Hugs = new NetworkVariable<byte>(), Jobs = new NetworkVariable<byte>(); public readonly NetworkVariable<ushort> Meters = new NetworkVariable<ushort>(), Hid = new NetworkVariable<ushort>(), Tall = new NetworkVariable<ushort>();
        /// <summary>What you bought with golden buttons and wear on your head. 0 is nothing.</summary>
        public readonly NetworkVariable<byte> Wear = new NetworkVariable<byte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner); public GameObject[] wears = new GameObject[0];
        /// <summary>Where somebody is walking to, on the server.</summary>
        public Vector3 ServerWay { get; private set; } float walked, hidden, tall, statsAt;
        /// <summary>A line that only this player reads.</summary>
        public void ServerTell(string text) => TellRpc(text); [Rpc(SendTo.Owner)] void TellRpc(string text) => GameDirector.Tell(text, 4.5f);
        /// <summary>The picture jumps once.</summary>
        public void Shake(float power) => jolt = Mathf.Max(jolt, power);
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void SqueezeRpc() { if (!astray && Load is { kind: ItemKind.Toy } t) t.ServerSqueeze(this); }

        /// <summary>A giant head on your shoulders.`],
  ['if (!IsServer) return; Falls.Value++;', 'if (!IsServer) return; Falls.Value++; if (Falls.Value % 2 == 1) Intercom.Me?.ServerTopic("fell", this);'],
  ['var sum = glide + push;', 'var sum = glide + push + Conveyor.Carry(transform.position);'],
  ['        void Dyed()\n        {\n', '        void Dyed()\n        {\n            if (IsOwner && Wear.Value != Options.Now.wear) Wear.Value = (byte)Mathf.Clamp(Options.Now.wear, 0, wears.Length); for (int i = 0; i < wears.Length; i++) { bool on = Wear.Value == i + 1 && !IsOwner && Worn == null && !Suit.Value; if (wears[i].activeSelf != on) wears[i].SetActive(on); }\n'],
  ['        void ServerFun(float dt)\n        {\n', '        void ServerFun(float dt)\n        {\n            if (GameDirector.Instance.Power.Value && !Gone) { walked += ServerSpeed * dt; if (HiddenIn != null) hidden += dt; if (Worn != null) tall += dt; if (Time.time > statsAt) { statsAt = Time.time + 3f; Meters.Value = (ushort)Mathf.Min(65000, walked); if ((ushort)hidden != Hid.Value) Hid.Value = (ushort)hidden; if ((ushort)tall != Tall.Value) { if (Tall.Value < 5) Intercom.Me?.ServerTopic("head", this); Tall.Value = (ushort)tall; } } }\n']);
edit('Job.cs', ['=> order.JobUse(id, who);', '{ if (who.Jobs.Value < 250) who.Jobs.Value++; order.JobUse(id, who); }']);
edit('BoardView.cs', ['if (q.IsSpawned && q.Active.Value) q.Lines(side); }', 'if (q.IsSpawned && q.Active.Value) q.Lines(side); if (Show.Busy) { Show.Me.Lines(show); side.InsertRange(0, show); show.Clear(); } }'], ['side = new List<Line>();', 'side = new List<Line>(), show = new List<Line>();']);
edit('Lamp.cs',
  ['            if (!Mathf.Approximately(want, last))\n', `            float party = kind == Kind.Main && burns ? Nonsense.Disco : 0f; if (party > 0 && bulb != null)
            {
                // Two changes a second at most, and soft ones. That is slower than what is dangerous for people with epilepsy.
                if (!colored) { colored = true; tone = bulb.color; } float beat = Time.time * (Options.Now.calmLights ? 0.5f : 1.05f) + seed; int n = Mathf.FloorToInt(beat); var c = Color.Lerp(Hue(n), Hue(n + 1), Mathf.SmoothStep(0, 1, Mathf.Clamp01((beat - n) * 2.2f - 0.6f))); bulb.color = Color.Lerp(tone, c, party); want *= Mathf.Lerp(1f, 1.35f, party);
            }
            else if (colored) { colored = false; bulb.color = tone; }
            if (!Mathf.Approximately(want, last))
`], ['        float full, seed, darkUntil, nextFail, last = -1;\n', '        float full, seed, darkUntil, nextFail, last = -1; bool colored; Color tone; Color Hue(int n) => Color.HSVToRGB(Mathf.Repeat(n * 0.382f + seed * 0.13f, 1f), 0.86f, 1f);\n']);
edit('Item.cs',
  ['Coat, Hat }', 'Coat, Hat, Toy }'],
  ['size = body.transform.localScale.x; }', 'size = body.transform.localScale.x; bodyAt = body.transform.localPosition; }'],
  ['        void Settle() { if (Holder.Value != ulong.MaxValue) return;', '        void Settle() { if (Holder.Value != ulong.MaxValue || Hen && (transform.position - Rest.Value).sqrMagnitude < 1f && settled) return; settled = true;'],
  ['            if (who == null) return;\n', '            if (who == null) { if (show) Loose(); return; } if (body.transform.localPosition != bodyAt) body.transform.localPosition = bodyAt;\n'],
  ['float size, wobble; bool shadowOnly;', 'float size, wobble; bool shadowOnly, settled;'],
  ['size * inHandSize; }', 'size * inHandSize; if (squash > 0) { squash = Mathf.MoveTowards(squash, 0, Time.deltaTime * 4f); var s = body.transform.localScale; s.y *= 1f - 0.45f * squash; body.transform.localScale = s; } }']);
edit('OpenAir.cs', ['        public static OpenAir Instance { get; private set; }\n', '        public static OpenAir Instance { get; private set; }\n        /// <summary>Under the sky, not in a room.</summary>\n        public static bool At(Vector3 p) => Map.At(p + Vector3.up) is not { open: false };\n']);
edit('Screens.cs', ['again.Show(g.IsServer); toRoom.Show(', 'var best = Awards.Make(); if (best.Count > 0) { var h = Ui.Text(score, "Awards of the night", "dim"); h.style.marginTop = 16; foreach (var (who, what) in best) Row(who, what); } again.Show(g.IsServer); toRoom.Show(']);
edit('Online/Voice.cs',
  ['float before;\n', 'float before; volatile bool silly; readonly float[] mouth = new float[2400]; int lip; float glide;\n'],
  ['wall.cutoffFrequency = Mathf.Lerp(', 'silly = world && p.Worn != null; wall.cutoffFrequency = Mathf.Lerp('],
  ['v = before += (v - before) * 0.72f; v *= vol;', `v = before += (v - before) * 0.72f; if (silly)
                {
                    // Inside a giant head everybody sounds like a cartoon: two readers run through a short memory a third too fast and take turns.
                    mouth[lip] = v; glide += 0.36f; if (glide >= mouth.Length) glide -= mouth.Length; float Read(float back) { float at_ = lip - back; while (at_ < 0) at_ += mouth.Length; int i0 = (int)at_ % mouth.Length; return mouth[i0]; } float d0 = mouth.Length - 1 - glide, d1 = (d0 + mouth.Length / 2f) % mouth.Length, w = Mathf.Sin(Mathf.PI * d0 / mouth.Length); w *= w; v = Read(d0) * w + Read(d1) * (1f - w); lip = lip + 1 == mouth.Length ? 0 : lip + 1;
                }
                v *= vol;`]);
edit('SettingsView.cs', ['            Section("Help"); ', '            Section("Your look"); Choice("On your head", "One new thing for every three golden buttons you find. The others see it.", () => Mathf.Clamp(O.wear, 0, 4), i => O.wear = Mathf.Min(i, ButtonQuest.Clothes), "Nothing", "Party hat", "Red nose", "Golden glasses", "Merry\'s crown");\n            Section("Help"); ']);
edit('AutoTest.cs',
  ['        public static bool Runs =>', '        /// <summary>No screen and no graphics card, so there is no reason to look for places for things nobody sees.</summary>\n        public static bool Silent => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;\n        public static bool Runs =>'],
  ['            bool worry = here && (d < 16f', '            if (OnStage()) return c;\n            bool worry = here && (d < 16f'],
  ['        /// <summary>Only the closest free player goes to help.</summary>', `        /// <summary>-msshow 1: goes on stage and plays along. -msshow 8: the same, and the show starts eight seconds after the light.</summary>
        bool OnStage()
        {
            string how = Arg("-msshow"); var s = Show.Me; if (how == null || s == null || !s.IsSpawned) return false; if (g.IsServer && s.Now_.Value == Show.Part.Waiting && g.Power.Value && g.Now - g.PowerSince.Value > int.Parse(how) && int.Parse(how) > 1) s.ServerStart(); if (!Show.Busy) return false; doing = "show"; int n = me.Number.Value & 3; float t = s.Time_; bool on = s.Now_.Value == Show.Part.On; var to = s.Spot(n, on ? t + 0.35f : 0f); var p = me.transform.position; if (me.Load != null) { c.drop = Time.frameCount % 20 == 0; return true; }
            if (p.y < 0.8f || p.z < 40.8f || p.z > 48.8f || Mathf.Abs(p.x) > 11.8f) { if (me.Suit.Value) { c.suit = true; return true; } Go(to, 1f, true); return true; } if (!me.Suit.Value) { c.suit = true; return true; } if (on && s.Frozen(t)) return true; if (on && t > Show.Bow + 0.4f) { c.crouch = true; return true; } to.y = p.y; if (Vector3.Distance(p, to) > 0.4f) Straight(to); return true;
        }

        /// <summary>Only the closest free player goes to help.</summary>`]);
{ let f = D + 'PlayerAvatar.cs'; }
console.log(bad ? bad + ' PROBLEMS' : 'all changes made');
