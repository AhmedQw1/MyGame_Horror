using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    public enum Mood : byte { Away, Ride, Patrol, Approach, Inspect, Check, Chase, Search, Leave, Grab, Hang, Locker }

    /// <summary>
    /// The last foreman. He knows roughly where trouble is, never exactly: he has to find people with his eyes and ears.
    /// He travels on the overhead rail, checks everyone who wears a suit and takes everyone who does not.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Hush : Monster
    {
        public Light lantern;
        public readonly NetworkVariable<Mood> State = new NetworkVariable<Mood>();

        const float EyeHeight = 2.25f, Reach = 1.3f, RidePace = 3.6f;
        NavMeshAgent agent; NetworkTransform net; Renderer[] skin; AudioSource hooks, breath;
        // server
        class Mind { public float notice, doubt, lastSeen = -99f, still, moved; public bool dressedInSight, bare; public Vector3 at; }
        readonly Dictionary<PlayerAvatar, Mind> minds = new Dictionary<PlayerAvatar, Mind>();
        PlayerAvatar prey; Vector3 goal, area; float since, wait, railAt, railTo, doorWait, areaSize = 9f, lookIn, nextInspect, ridden, boost; int points; Door door; Hide watched; bool raged; Blame reason; Hide sniffed; PlayerAvatar staring; float stareFor;
        // everyone
        float stride; Vector3 lastPos; Mood shown = (Mood)255;

        public Transform Head => puppet.Head;
        public override bool Away => State.Value == Mood.Away;
        public override bool Angry => State.Value == Mood.Chase || State.Value == Mood.Search || State.Value == Mood.Grab;
        public override bool Hunts(PlayerAvatar p) => State.Value == Mood.Chase && Prey.Value == p.NetworkObjectId;

        void Awake() { agent = GetComponent<NavMeshAgent>(); net = GetComponent<NetworkTransform>(); skin = GetComponentsInChildren<Renderer>(true); }
        public override void OnNetworkSpawn()
        {
            agent.enabled = false; hooks = Sfx.Endless(gameObject, "hooks", 0f, 34f); breath = Sfx.Endless(puppet.Head != null ? puppet.Head.gameObject : gameObject, "hush_breath", 0f, 11f); lastPos = transform.position;
        }

        Mind Of(PlayerAvatar p) { if (!minds.TryGetValue(p, out var m)) minds[p] = m = new Mind(); return m; }
        void Set(Mood m) { if (State.Value == m && since > 0) return; State.Value = m; since = 0; wait = 0; }

        void Update()
        {
            if (!IsSpawned) return; if (IsServer && Time.deltaTime > 0) Think(Time.deltaTime); Show();
        }

        // ---------- senses ----------

        /// <summary>He looks at everyone. Being seen without a suit takes him a moment to believe, less the closer you are.</summary>
        void Sense(float dt)
        {
            if (sated || State.Value == Mood.Hang || Absorbed(dt)) return; PlayerAvatar odd = null; float most = 0.22f;
            foreach (var p in PlayerAvatar.Players)
            {
                var m = Of(p); if (p.Gone || Time.time < p.SafeUntil) { m.notice = m.doubt = 0; m.dressedInSight = false; continue; }
                bool guilty = !p.Suit.Value || p.Marked || m.dressedInSight; float d = Map.Far(p.transform.position, transform.position); bool see = Sees(p, d);
                if (see) { m.lastSeen = Time.time; m.at = p.transform.position; m.bare = guilty; }
                if (guilty)
                {
                    float quick = (d < 3f ? 5f : Mathf.Lerp(1.5f, 0.4f, Mathf.InverseLerp(3f, 17f, d))) * (p.Low ? 0.6f : 1f) * Mathf.Lerp(0.8f, 1.35f, G.Pressure) * G.Rules.Eyes * (Time.time < startled ? 0.12f : 1f); m.notice = Mathf.Clamp01(m.notice + (see ? quick : -0.35f) * dt); m.doubt = 0; if (Mild(d)) m.notice = Mathf.Min(m.notice, 0.95f);
                    if (m.notice >= 1f && State.Value != Mood.Chase && State.Value != Mood.Grab) Spot(p); if (see && m.notice > most) { most = m.notice; odd = p; } if (!see && Time.time - m.lastSeen > 3f) m.dressedInSight = false;
                }
                else
                {
                    m.notice = Mathf.Max(0, m.notice - dt); if (!see || d > 9f || p.HiddenIn != null) { m.doubt = Mathf.Max(0, m.doubt - 0.03f * dt); continue; }
                    // In a suit you are one of them, as long as you do not draw attention.
                    m.doubt += dt * (d < 3.5f ? 0.2f : 0.1f) * (p.ServerSpeed > 0.4f ? 1f : 0.6f) * (State.Value == Mood.Search ? 3f : 1f) * Mathf.Lerp(0.7f, 1.3f, G.Pressure) * G.Rules.Eyes * Habits.doubtQuick;
                    if (m.doubt > 1f && Stage > 1 && Time.time > nextInspect && (State.Value == Mood.Patrol || State.Value == Mood.Check || State.Value == Mood.Search)) { prey = p; Set(Mood.Approach); }
                }
            }
            // He stops and stares for a moment. If you are gone when he has made up his mind, he comes over to look.
            bool calm = State.Value == Mood.Patrol || State.Value == Mood.Check || State.Value == Mood.Search || State.Value == Mood.Leave; if (!calm) odd = null;
            if (odd != null) { if (staring == null) NoticeRpc(); staring = odd; stareFor = Stage < 3 ? 2.2f : 1.1f; } else if (!calm) staring = null; if (staring == null) { if (Stare.Value != ulong.MaxValue) Stare.Value = ulong.MaxValue; return; }
            if (Stare.Value != staring.NetworkObjectId) Stare.Value = staring.NetworkObjectId; var last = Of(staring).at; Face(last, 200f); if (agent.enabled) agent.isStopped = true; stareFor -= dt; if (stareFor > 0) return;
            staring = null; if (agent.enabled) agent.isStopped = false; if (Stage < 3 && State.Value != Mood.Leave) { area = Map.Somewhere; areaSize = 6f; goal = Map.Ground(area); points = 1; Set(Mood.Patrol); Go(goal); } else if (State.Value != Mood.Leave) { area = Map.Ground(last); areaSize = 5f; goal = area; Set(Mood.Check); Go(goal); }
        }

        bool Sees(PlayerAvatar p, float d)
        {
            if (Away || State.Value == Mood.Hang || State.Value == Mood.Ride && d > 7f) return false; if (p.HiddenIn != null) return false; float range = p.Low ? 11f : 20f; if (p.Torch.Value) range += 8f; if (d > range) return false;
            var eyes = transform.position + Vector3.up * EyeHeight; var to = p.Chest - eyes; to.y = 0; if (d > 1.7f && Vector3.Angle(transform.forward, to) > (Angry ? 75f : 60f)) return false;
            return Map.Clear(eyes, p.Chest) || Map.Clear(eyes, p.transform.position + Vector3.up * (p.Low ? 0.95f : 1.6f));
        }

        /// <summary>He hangs on the rail and goes where it goes.</summary>
        public bool Rides => State.Value == Mood.Ride || State.Value == Mood.Hang;
        float startled; bool held, opening; Vector3 opened; int snip = 2;
        /// <summary>The door in front of him flies open. For a moment he only looks, and that moment belongs to whoever opened it.</summary>
        public override void ServerDoor(Vector3 at) { if (opening || Away || Angry || Rides || State.Value == Mood.Inspect || State.Value == Mood.Locker || (at - transform.position).sqrMagnitude > 16f) return; EndOdd(); startled = Time.time + G.Rules.Startle; opened = at; }
        /// <summary>He never waits right behind a door. Whoever opens it should have a chance.</summary>
        static bool Behind(Vector3 at) { foreach (var d in Door.All) { var to = d.transform.position - at; if (d.Shut && Mathf.Abs(to.y) < 1.6f && new Vector2(to.x, to.z).sqrMagnitude < 5.3f) return true; } return false; }
        /// <summary>For tests: stand here and look around, and do not go home.</summary>
        public void ServerStand(Vector3 at, float yaw) { G.KeepHim = true; transform.rotation = Quaternion.Euler(0, yaw, 0); transform.position = at; Land(); minds.Clear(); staring = null; EndOdd(); area = goal = transform.position; areaSize = 0.1f; lookIn = 99f; points = 0; Set(Mood.Patrol); }

        /// <summary>A sound somewhere. Walls and floors are already counted in the distance.</summary>
        public override void ServerHear(Vector3 at, float range)
        {
            if (opening || State.Value == Mood.Away || State.Value == Mood.Ride || State.Value == Mood.Leave || State.Value == Mood.Chase || State.Value == Mood.Grab || State.Value == Mood.Hang || State.Value == Mood.Locker) return;
            if (MonsterSuit.Show.Seat != null) return; float d = Map.Far(at, transform.position); if (d > range) return; if (State.Value == Mood.Inspect || State.Value == Mood.Approach) { PulledBy(at, d); return; } if (Stage == 1 && Nearest(at) < 9f || HeardOdd(at, d)) return; area = Map.Ground(at + Fuzz(d * 0.12f)); areaSize = 5f; goal = area; boost = Time.time + 6f; Set(Mood.Check); if (Strange != Odd.Listen) Go(goal);
        }
        static Vector3 Fuzz(float r) { var o = Random.insideUnitCircle * r; return new Vector3(o.x, 0, o.y); }

        public override void ServerDoubt(PlayerAvatar p, float amount) { if (!Away && Vector3.Distance(p.transform.position, transform.position) < 12f) Of(p).doubt += amount; }
        /// <summary>He watched you climb into or out of the suit. Now he knows.</summary>
        public override void ServerDressed(PlayerAvatar p) { var m = Of(p); if (Time.time - m.lastSeen < 1.4f && !Away) m.dressedInSight = true; }
        public override void ServerWatchedHiding(PlayerAvatar p) { bool saw = State.Value == Mood.Chase && prey == p && Time.time - Of(p).lastSeen < 1.6f; if (saw) watched = p.HiddenIn; if (!Away && Map.Far(p.transform.position, transform.position) < 28f) p.HidRpc(saw); }

        [Rpc(SendTo.Everyone)] void NoticeRpc() => Sfx.At("hush_notice", Head.position);
        void Spot(PlayerAvatar p) { staring = null; EndOdd(); truce = 0; Stare.Value = ulong.MaxValue; reason = p.Suit.Value ? (Of(p).dressedInSight ? Blame.Dressed : Blame.Pattern) : Blame.Seen; prey = p; Prey.Value = p.NetworkObjectId; watched = null; if (Rides) Land(); sated = false; lockerNow = null; PickHunt(); Set(Mood.Chase); SpotRpc(); G.ServerSpotted(p); }
        [Rpc(SendTo.Everyone)] void SpotRpc() => Sfx.At("hush_tear", Head.position); // the threads tear, then nothing, then his feet

        // ---------- choices ----------

        void Go(Vector3 to) { if (agent.enabled && agent.isOnNavMesh) { agent.isStopped = false; agent.SetDestination(to); } }
        bool There(float near = 0.6f) => !agent.enabled || !agent.pathPending && agent.remainingDistance < near;
        void Face(Vector3 at, float speed) { var to = at - transform.position; to.y = 0; if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), speed * Time.deltaTime); }

        void Think(float dt)
        {
            since += dt; var s = State.Value; if (G.State.Value != Phase.Night && G.State.Value != Phase.Escape) { if (s != Mood.Away) Vanish(); return; }
            if (s != Mood.Away && s != Mood.Grab) Sense(dt); GuardOdd(dt); s = State.Value; if (s != Mood.Inspect && s != Mood.Approach) ClearInspected();
            if (agent.enabled) agent.speed = s == Mood.Chase && Stalks.Value ? Mathf.Lerp(Habits.stalkPace.x, Habits.stalkPace.y, G.Pressure) : s == Mood.Chase ? Mathf.Lerp(4.35f, 4.95f, G.Pressure) + (raged ? 0.3f : 0f) : s == Mood.Search ? 2.7f : s == Mood.Check ? (Time.time < boost ? 3.1f : 2.3f) : s == Mood.Approach || s == Mood.Locker || s == Mood.Inspect ? 1.9f : s == Mood.Leave ? 2.4f : Strange == Odd.Watch ? 0.7f : IsWalk(Strange) ? WalkPace(Strange) : 1.7f; if (agent.enabled && Strange == Odd.None) agent.speed *= G.Rules.Pace;
            bool wait_ = Time.time < startled && s != Mood.Chase && s != Mood.Grab && !Rides; if (wait_ != held) { held = wait_; if (agent.enabled) agent.isStopped = held; } if (held) { Face(opened, 120f); return; }
            if (staring != null && s != Mood.Locker) return; if (agent.enabled && s != Mood.Inspect && s != Mood.Grab && Doors()) return; if (Watching(s)) return; if (RunOdd(dt)) return; s = State.Value;
            switch (s)
            {
                case Mood.Ride: Riding(dt); break;
                case Mood.Hang: Hanging(dt); break;
                case Mood.Locker: LockerTurn(); break;
                case Mood.Patrol: Patrol(dt); break;
                case Mood.Approach: Approach(); break;
                case Mood.Inspect: Inspect(dt); break;
                case Mood.Check: if (There(0.8f)) { wait += dt; if (wait > 1.6f) { points = 2; Set(Mood.Search); } } break;
                case Mood.Chase: Chase(); break;
                case Mood.Search: Search(dt); break;
                case Mood.Leave: Leave(dt); break;
                case Mood.Grab: if (since > (Fast.Value ? 1.7f : 2.9f)) Carry(); break;
            }
        }

        /// <summary>During the show he stands in the back row. He never sits.</summary>
        bool Watching(Mood s)
        {
            var seat = MonsterSuit.Show.Seat; if (seat == null || s != Mood.Patrol && s != Mood.Check && s != Mood.Search && s != Mood.Leave) return false; if (s != Mood.Patrol) Set(Mood.Patrol); area = seat.position; areaSize = 3f; if (Vector3.Distance(transform.position, seat.position) > 0.8f) { if ((goal - seat.position).sqrMagnitude > 0.01f || !agent.hasPath) { goal = seat.position; Go(goal); } return true; } if (agent.enabled) agent.isStopped = true; Face(seat.position + seat.forward * 5f, 120f); return true;
        }

        /// <summary>The director sends him somewhere. He comes along the rail, so you hear the hooks before you see him.</summary>
        public override void ServerCome(Vector3 near, float radius)
        {
            if (!Away) return; if (!G.Rage && ArriveOther(near, radius)) return; area = near; areaSize = radius; railTo = Map.RailNear(near); float best = -1, from = 0;
            for (int i = 0; i < 24; i++) { float d = i * Map.RailLength / 24f, close = 99f; var at = Map.Rail(d, out _); foreach (var p in PlayerAvatar.Players) if (!p.Gone) close = Mathf.Min(close, Vector3.Distance(p.transform.position, at)); float gap = Mathf.Repeat(railTo - d, Map.RailLength); if (close > 13f && gap > 12f && gap < 60f && close > best) { best = close; from = d; } }
            if (best < 0) from = railTo - 22f; railAt = from; ridden = 0; minds.Clear(); agent.enabled = false; var start = Map.Rail(railAt, out var dir) + Vector3.down * 2.95f; net.Teleport(start, Quaternion.LookRotation(dir), transform.localScale); transform.SetPositionAndRotation(start, Quaternion.LookRotation(dir)); Set(Mood.Ride);
        }

        void Riding(float dt)
        {
            float gap = Mathf.Repeat(railTo - railAt, Map.RailLength); bool leaving = railTo < -900f; float pace = RidePace * Mathf.Clamp01(since * 1.2f) * (leaving ? 1f : Mathf.Clamp(gap * 0.5f, 0.25f, 1f)); railAt += pace * dt; ridden += pace * dt;
            var p = Map.Rail(railAt, out var dir); float drop = !leaving && gap < 0.35f ? 1f : 0f; transform.SetPositionAndRotation(p + Vector3.down * 2.95f, Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), dt * 5f));
            if (leaving) { float close = 99f; foreach (var q in PlayerAvatar.Players) if (!q.Gone) close = Mathf.Min(close, Vector3.Distance(q.transform.position, transform.position)); if (ridden > 9f && close > 11f && !InView(transform.position) || ridden > 110f) Vanish(); return; }
            if (drop > 0) { Land(); goal = Map.Ground(area + Fuzz(areaSize * 0.5f)); points = 0; Set(Mood.Patrol); Go(goal); }
        }
        /// <summary>Off the rail and onto his feet. Without this he cannot walk.</summary>
        void Land() { var g = Map.Ground(transform.position); transform.position = g; net.Teleport(g, transform.rotation, transform.localScale); agent.enabled = true; agent.Warp(g); landed = Time.time; oddAfter = Mathf.Max(oddAfter, landed + Random.Range(6f, 18f)); LandRpc(); }
        float landed = -9;
        [Rpc(SendTo.Everyone)] void LandRpc() { Sfx.At("hush_land", transform.position); if (PlayerAvatar.Local != null) PlayerAvatar.Local.FeelStep(transform.position, true); }

        void Vanish() { EndOdd(); sated = false; lockerNow = null; truce = 0; agent.enabled = false; prey = null; Prey.Value = ulong.MaxValue; raged = false; ClearInspected(); Set(Mood.Away); G.ServerLeft(this); }
        /// <summary>A new rough area to walk around in.</summary>
        public override void ServerArea(Vector3 at, float size) { if (State.Value == Mood.Patrol || State.Value == Mood.Search) { area = at; areaSize = size; } }
        /// <summary>The director has had enough of him, or the players have.</summary>
        public override void ServerSendAway() { if (Strange != Odd.None) return; if (State.Value == Mood.Patrol || State.Value == Mood.Check || State.Value == Mood.Search) { goal = Map.Ground(Map.Rail(Map.RailNear(transform.position), out _)); Set(Mood.Leave); Go(goal); } }
        void Leave(float dt) { if (!There(0.9f) && since < 25f) return; wait += dt; if (wait < 0.7f) return; railAt = Map.RailNear(transform.position); railTo = -999f; ridden = 0; agent.enabled = false; Set(Mood.Ride); }

        void Patrol(float dt)
        {
            FirstVisit(dt); if (SeekWatch() || OnTheWay()) return; if (!There()) return; wait += dt; if (wait < lookIn) return; wait = 0; lookIn = Random.Range(0.6f, 3f); points++; if (StartOdd()) return;
            // Mostly around the area he was told about, now and then a look into the next room.
            var to = points % 4 == 3 ? Map.Somewhere + Fuzz(3f) : area + Fuzz(areaSize); goal = Map.Ground(to); for (int k = 0; k < 6 && Behind(goal); k++) goal = Map.Ground(area + Fuzz(areaSize)); Go(goal);
        }

        void Chase()
        {
            raged = G.Rage; if (prey == null || !prey.IsSpawned || prey.Gone) { prey = null; Prey.Value = ulong.MaxValue; points = 0; Set(Mood.Search); return; } var m = Of(prey); float unseen = Time.time - m.lastSeen, d = Map.Far(prey.transform.position, transform.position); var hide = prey.HiddenIn;
            // Someone else without a suit right in front of him is just as good.
            foreach (var p in PlayerAvatar.Players) if (p != prey && Of(p).notice >= 1f && Map.Far(p.transform.position, transform.position) < d - 3f) { prey = p; Prey.Value = p.NetworkObjectId; break; }
            // Jumping off the rail costs him a moment, even when he is furious.
            if (Time.time - landed < 1f) { agent.isStopped = true; Face(prey.transform.position, 300f); return; }
            // He screams first. That second is your head start.
            if (since < 1.15f && d > 2.5f && !raged) { agent.isStopped = true; Face(prey.transform.position, 300f); return; }
            if (unseen < 0.8f && hide == null) m.at = prey.transform.position; if (hide != null && watched == hide) m.at = hide.outside.position; Go(Map.Ground(m.at));
            if (d < Reach + (hide != null ? 0.5f : 0f) && (unseen < 0.5f || hide != null && watched == hide) && Time.time > prey.SafeUntil) { Grab(prey, hide != null ? Blame.Locker : reason); return; }
            // Walking he never stops: he goes on to where he thinks you are.
            if (Stalks.Value && hide == null && unseen > 0.8f && unseen < Habits.stalkOn && There(1.2f)) { m.at = Map.Ground(prey.transform.position + Fuzz(5f)); Go(m.at); return; }
            if (unseen > 1.3f && There(0.9f) || unseen > (Stalks.Value ? 14f : 9f)) { area = m.at; areaSize = 6f; points = 0; prey = null; Prey.Value = ulong.MaxValue; sniffed = null; LostRpc(); if (!WantsLocker(m.at)) Set(Mood.Search); }
        }
        [Rpc(SendTo.Everyone)] void LostRpc() => Sfx.At("hush_lost", Head.position);

        void Search(float dt)
        {
            if (!There()) return; wait += dt; if (wait < 1.1f) return; wait = 0; points++;
            // He stops in front of your locker and smells at the door. Now and then, right after a hunt, he opens one: see WantsLocker.
            foreach (var h in Hide.All) if (h is not Strap && h.Inside != null && h != sniffed && Map.Far(h.outside.position, transform.position) < 2.2f) { sniffed = h; agent.isStopped = true; transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(h.inside.position - transform.position, Vector3.up)); wait = -2.6f; SniffRpc(); return; }
            if (points > 6 || since > 26f) { points = 0; Set(Mood.Patrol); return; }
            Vector3 to = area + Fuzz(areaSize); if (points % 3 == 1) foreach (var h in Hide.All) if (h is not Strap && Map.Far(h.outside.position, area) < areaSize + 2f && Random.value < 0.5f) to = h.outside.position; goal = Map.Ground(to); Go(goal);
        }

        void Approach()
        {
            if (prey == null || prey.Gone || !prey.Suit.Value) { Set(Mood.Patrol); return; } float d = Map.Far(prey.transform.position, transform.position); prey.Inspected.Value = d < 5.5f; if (since > 14f || d > 14f || prey.HiddenIn is { } box && !box.hook) { nextInspect = Time.time + 12f; Of(prey).doubt = 0.4f; Set(Mood.Patrol); return; }
            Go(prey.transform.position); if (d < 1.55f) { SniffRpc(); BeginCheck(); }
        }
        [Rpc(SendTo.Everyone)] void SniffRpc() => Sfx.At("hush_sniff", Head.position);

        void ClearInspected() { foreach (var p in PlayerAvatar.Players) if (p.Inspected.Value) p.Inspected.Value = false; }
        public override void ServerHunt(PlayerAvatar p) { if (Away) { transform.position = Map.Ground(p.transform.position - p.transform.forward * 9f); Land(); } Of(p).lastSeen = Time.time; Of(p).at = p.transform.position; Spot(p); }
        public override void ServerPull(PlayerAvatar p) { p.SafeUntil = 0; Grab(p, Blame.Car); }

        void Grab(PlayerAvatar p, Blame why)
        {
            Set(Mood.Grab); if (agent.enabled) { agent.isStopped = true; agent.ResetPath(); } var to = p.transform.position - transform.position; to.y = 0; if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to); Seize(p); p.ServerCatch(why, this); prey = null; Prey.Value = ulong.MaxValue;
        }

        /// <summary>A shut door holds him for a moment. In a chase he pounds on it, then it flies open.</summary>
        bool Doors()
        {
            if (door != null)
            {
                doorWait -= Time.deltaTime; agent.isStopped = true; Face(door.transform.position, 240f); if (door.Shut && doorWait > 0) return true; if (door.Shut) { opening = true; door.ServerOpen(transform.position, (byte)(State.Value == Mood.Chase && !Stalks.Value ? 2 : 0)); opening = false; } door = null; agent.isStopped = false; return false;
            }
            if (!agent.hasPath) return false; var v = agent.desiredVelocity; v.y = 0; if (v.sqrMagnitude < 0.04f) return false; v.Normalize();
            foreach (var d in Door.All) { if (!d.Shut) continue; var to = d.transform.position - transform.position; to.y = 0; if (Mathf.Abs(d.transform.position.y - transform.position.y) < 1.5f && to.magnitude < 1.35f && Vector3.Dot(to.normalized, v) > 0.45f) { door = d; bool chase = State.Value == Mood.Chase; doorWait = chase && !Stalks.Value ? 1.05f : 0.5f; if (chase && !Stalks.Value) d.PoundRpc(); return true; } }
            return false;
        }

        // ---------- what everyone sees and hears ----------

        void Show()
        {
            var s = State.Value; bool visible = s != Mood.Away; if (skin[0].enabled != visible) { foreach (var r in skin) r.enabled = visible; puppet.heard = visible; } if (lantern != null) lantern.enabled = visible && s != Mood.Hang;
            if (s != shown)
            {
                shown = s; if (s == Mood.Ride || s == Mood.Hang) puppet.Hold("rope-hang", 0.7f); else if (s == Mood.Grab) { puppet.Hold("zombie-idle"); } else puppet.Release();
                puppet.walk = Angry ? "walk-large" : "walk-formal"; puppet.run = "sprint";
            }
            puppet.idle = (s == Mood.Search || s == Mood.Check) && Strange == Odd.None && puppet.GaitWeight <= 0 ? "idle-listening" : "idle-subtle";
            // The threads hold until he has somebody in his hands.
            if (visible && !puppet.stare.HasValue) puppet.mouth = Mathf.MoveTowards(puppet.mouth, s == Mood.Grab ? puppet.mouth : 0f, Time.deltaTime * 4f);
            Sfx.Fade(hooks, s == Mood.Ride ? 1f : 0f); Sfx.Fade(breath, visible && !Hushed && s != Mood.Hang ? (s == Mood.Inspect ? 1f : 0.55f) : 0f);
            var me = PlayerAvatar.Local; PlayerAvatar face = null; float best = 7f; foreach (var p in PlayerAvatar.Players) { if (p.Gone || p.HiddenIn != null) continue; float d = Vector3.Distance(p.transform.position, transform.position); if (d < best && (Angry || s == Mood.Inspect || s == Mood.Approach)) { best = d; face = p; } } if (Stare.Value != ulong.MaxValue) foreach (var p in PlayerAvatar.Players) if (p.NetworkObjectId == Stare.Value) face = p; puppet.neck = 65f; Hear(); var see = ShowOdd(face); var eye = ShowCheck(); puppet.watch = eye ?? (Strange != Odd.None ? see : face != null ? face.Chest + Vector3.up * 0.35f : null); ShowMore(s);
            var step = transform.position - lastPos; step.y = 0; lastPos = transform.position; if (s == Mood.Ride || s == Mood.Hang || !visible || step.magnitude > 1f) return; stride += step.magnitude; bool runs = puppet.Speed > 3.4f; if (footfall && stride > 0.4f || stride > 2.2f) stride = 0; else { footfall = false; return; } footfall = false;
            // Loud means near. A step right above you, with a long way around, sounds like what it is.
            float way = me != null ? me.Path : 99f, straight = me != null ? Vector3.Distance(me.transform.position, transform.position) : 99f; float around = way > straight * 1.6f + 4f ? 0.5f : 1f; bool own = puppet.gait == Puppet.Gait.None; if (own) Sfx.At("hush_step", transform.position + Vector3.up * 0.1f, (runs ? 1f : 0.85f) * around, runs ? 1.08f : 0.94f);
            if (!Angry && s != Mood.Inspect && Strange != Odd.Watch && way < 14f && --snip <= 0) { snip = Random.Range(2, 5); Sfx.At("hush_snip", transform.position + Vector3.up * 1.2f + transform.right * 0.4f, Mathf.InverseLerp(16f, 5f, way)); } if (own && me != null) me.FeelStep(transform.position, runs);
        }
    }
}
