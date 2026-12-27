using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace MonsterSuit
{
    /// <summary>
    /// What is wrong with him. He is patient, curious and silent, like something that copies a person and gets it slightly wrong. All of it lies on top of his normal patrol:
    /// the server decides what he does and when it began, every computer shows it from the same clock, and the moment he hunts somebody nothing of it is left.
    /// How often it happens is in HushHabits.
    /// </summary>
    public partial class Hush
    {
        public struct Moment : INetworkSerializeByMemcpy, IEquatable<Moment>
        {
            /// <summary>When this part began, on the clock of the server.</summary>
            public double from; public Vector3 at, sound; public float length; public Odd what; public byte part; public sbyte side; public bool heard;
            public bool Equals(Moment o) => from == o.from && at == o.at && sound == o.sound && length == o.length && what == o.what && part == o.part && side == o.side && heard == o.heard;
        }
        /// <summary>What he does right now. The parts: 0 gets ready, 1 does it, and for a walk 2 is the end. Watching: 2 was noticed, 3 walks backwards, 4 out of sight. Rituals: 9 somebody is there.</summary>
        public readonly NetworkVariable<Moment> Doing = new NetworkVariable<Moment>();
        public Odd Strange => Doing.Value.what;
        static HushHabits Habits => HushHabits.Now;
        const byte Noticed = 9;
        static bool IsRitual(Odd o) => o >= Odd.Costume; static bool IsWalk(Odd o) => o == Odd.Sideways || o == Odd.Tiny || o == Odd.Drag;
        /// <summary>How fast he goes in each walk, in meters per second.</summary>
        static float WalkPace(Odd o) => o == Odd.Sideways ? 0.8f : o == Odd.Tiny ? 0.62f : o == Odd.Drag ? 0.72f : 1.7f;

        // ---------- server ----------

        Odd next, lastOdd; Vector3 oddSpot, oddAt, oddBack, stuckAt; float oddUntil, oddAfter, listenAfter, truce, stuck, seenFor, lostFor, pauseAt, walked; Vector3 speedWas, walkLast; int pauses; PlayerAvatar other; readonly List<Odd> bag = new List<Odd>(); static readonly List<BoxCollider> costumes = new List<BoxCollider>(); static NavMeshPath trip;
        /// <summary>For the tests and the log: how often each came, and how long he was strange and on patrol at all.</summary>
        [NonSerialized] public readonly int[] counted = new int[16]; [NonSerialized] public float oddTime, patrolTime; [NonSerialized] public string oddNote = "";

        void Tell(Odd what, byte part, float length, Vector3 at, sbyte side = 0, Vector3 sound = default, bool heard = false) { Doing.Value = new Moment { from = G.Now, at = at, sound = sound, length = length, what = what, part = part, side = side, heard = heard }; }
        void Part(byte part, float length = 0) { var m = Doing.Value; m.part = part; m.length = length; m.from = G.Now; Doing.Value = m; }
        float Since => (float)(G.Now - Doing.Value.from);

        /// <summary>Back to being a foreman. Always safe to call.</summary>
        void EndOdd(bool rest = true)
        {
            next = Odd.None; var o = Doing.Value.what; if (o == Odd.None) return; Doing.Value = default; other = null; if (staring == null && Stare.Value != ulong.MaxValue) Stare.Value = ulong.MaxValue; if (agent.enabled) { agent.updateRotation = true; agent.isStopped = false; }
            if (o != Odd.Listen) { lastOdd = o; if (rest) oddAfter = Time.time + Random.Range(Habits.restMin, Habits.restMax); }
        }

        /// <summary>Whatever takes him away from his patrol also ends this.</summary>
        void GuardOdd(float dt)
        {
            var s = State.Value; if (s == Mood.Patrol || s == Mood.Check) { patrolTime += dt; if (Strange != Odd.None) oddTime += dt; } if (s == Mood.Chase || s == Mood.Grab) oddAfter = Mathf.Max(oddAfter, Time.time + Habits.restAfterChase);
            if (next == Odd.None && Strange == Odd.None) return; bool fine = true; if (next != Odd.None && s != Mood.Patrol) oddNote = "became " + s; fine = staring == null && MonsterSuit.Show.Seat == null && (s == Mood.Patrol || s == Mood.Check && Strange == Odd.Listen); if (!fine) EndOdd();
        }

        /// <summary>True while he is so deep in something that his normal way of noticing people does not count.</summary>
        bool Absorbed(float dt)
        {
            var m = Doing.Value; bool ritual = IsRitual(m.what), watching = m.what == Odd.Watch || next == Odd.Watch || Time.time < truce; if (!ritual && !watching || State.Value != Mood.Patrol) return false;
            foreach (var p in PlayerAvatar.Players)
            {
                var k = Of(p); if (p.Gone || Time.time < p.SafeUntil && !forced) { k.notice = k.doubt = 0; continue; } float d = Map.Far(p.transform.position, transform.position); bool see = Sees(p, d); if (see) { k.lastSeen = Time.time; k.at = p.transform.position; } k.notice = Mathf.Min(k.notice, 0.15f); k.doubt = Mathf.Min(k.doubt, 0.8f);
                if (watching && see && d < Habits.tooClose) { oddNote = "too close"; truce = 0; EndOdd(); return false; }
                if (!ritual || m.part == 0) continue; if (m.part == Noticed) { if (see && d < 2.2f) { EndOdd(); return false; } continue; }
                // A suit that does not move is only a suit.
                if (p.Suit.Value && p.ServerSpeed < 0.3f || p.HiddenIn != null) continue; bool close = d < 3.2f && Map.Clear(transform.position + Vector3.up * (m.what == Odd.Costume ? 1.5f : EyeHeight), p.Chest); if (close || see && d < 15f && Since > 0.8f) { NoticeInRitual(p, default); break; }
            }
            return true;
        }
        void NoticeInRitual(PlayerAvatar p, Vector3 sound) { var m = Doing.Value; other = p; Tell(m.what, Noticed, 4.6f, m.at, m.side, p != null ? p.Chest : sound, p == null); }

        /// <summary>Somebody made a noise. Returns true if he takes his time with it.</summary>
        bool HeardOdd(Vector3 at, float d)
        {
            var m = Doing.Value; if (m.what == Odd.Watch) return true; if (m.what == Odd.Listen) { if (Since < 0.5f) { m.at = at; Doing.Value = m; } return false; } if (IsRitual(m.what) && m.part != 0) { if (m.part == Noticed) return true; NoticeInRitual(null, at); return true; }
            if (State.Value != Mood.Patrol || d < 4f || Time.time < listenAfter || Random.value > Habits.listen && !forced) { EndOdd(); return false; } EndOdd(); listenAfter = Time.time + Habits.listenAgain; Stop(); Tell(Odd.Listen, 1, 3f, at + Vector3.up * 0.6f); counted[(int)Odd.Listen]++; return false;
        }

        void Stop() { if (!agent.enabled) return; agent.isStopped = true; agent.velocity = Vector3.zero; }
        void Still() { if (!agent.enabled) return; Stop(); if (agent.isOnNavMesh) agent.ResetPath(); }

        /// <summary>One step of whatever he is doing. False means: patrol as always.</summary>
        bool RunOdd(float dt)
        {
            if (next != Odd.None && Strange == Odd.None) { if (Time.time > oddUntil) { oddNote = "too long"; next = Odd.None; return false; } if (next == Odd.Watch && (other == null || other.Gone || other.HiddenIn != null)) { next = Odd.None; Again(); return false; } if (!There(next == Odd.Watch ? 0.13f : 0.3f)) { if (Stuck(dt)) { oddNote = "stuck on the way"; next = Odd.None; } return next != Odd.None; } var o = next; next = Odd.None; if ((transform.position - oddSpot).sqrMagnitude > 0.5f) { oddNote = "did not get there"; return false; } if (o == Odd.Watch && !SeesHalf(transform.position, other) && !Map.Clear(other.transform.position + Vector3.up * EyeOf(other), transform.position + Vector3.up * 2.1f)) { oddNote = "no longer half hidden"; Again(); return false; } Still(); Tell(o, 0, 0, oddAt, (sbyte)(Random.value < 0.5f ? -1 : 1)); counted[(int)o]++; Log(o); }
            var m = Doing.Value; float t = Since; switch (m.what)
            {
                case Odd.None: return false;
                case Odd.Still: case Odd.Tilt: if (t > m.length) EndOdd(); return true;
                case Odd.Listen:
                    { var to = m.at - transform.position; to.y = 0; float off = Vector3.Angle(transform.forward, to); if (t > 0.9f) Face(m.at, Mathf.Lerp(20f, 75f, (t - 0.9f) / 0.6f)); if (t > 1.5f && off < 14f || t > m.length) { EndOdd(false); boost = Time.time + 6f; Go(goal); } return true; }
                case Odd.Sideways: case Odd.Tiny: case Odd.Drag: return WalkOdd(m, t, dt);
                case Odd.Freeze: return FreezeOdd(m, t, dt);
                case Odd.Watch: return WatchOdd(m, t, dt);
                default: return Ritual(m, t, dt);
            }
        }
        void Log(Odd o) => Debug.Log("[MonsterSuit] he does " + o + " at " + transform.position.ToString("0.0"));

        bool WalkOdd(Moment m, float t, float dt)
        {
            if (m.part == 0)
            {
                // He turns first and then he goes, so his feet never have to catch up.
                var first = agent.path != null && agent.path.corners.Length > 1 ? agent.path.corners[1] : goal; var dir = first - transform.position; dir.y = 0; if (m.what == Odd.Sideways) dir = Vector3.Cross(Vector3.up, dir) * m.side; agent.isStopped = true; if (dir.sqrMagnitude > 0.01f) Face(transform.position + dir, 95f); if (t < 3f && (agent.pathPending || Vector3.Angle(transform.forward, dir) > 6f)) return true; agent.isStopped = false; agent.updateRotation = false; stuck = 0; Part(1, m.length); return true;
            }
            if (m.part == 1)
            {
                var v = agent.desiredVelocity; v.y = 0; if (v.sqrMagnitude > 0.02f) { if (m.what == Odd.Sideways) v = Vector3.Cross(Vector3.up, v) * m.side; Face(transform.position + v, 80f); } if (There(0.25f) || t > m.length || Stuck(dt)) { Still(); Part(2, 0.6f); } return true;
            }
            if (t > m.length) EndOdd(); return true;
        }

        bool FreezeOdd(Moment m, float t, float dt)
        {
            if (m.part == 1) { if (t < m.length) return true; agent.isStopped = false; agent.velocity = speedWas; pauses--; pauseAt = Random.Range(1.6f, 3.4f); walked = 0; walkLast = transform.position; stuck = 0; Part(0); return true; }
            walked += Vector3.Distance(transform.position, walkLast); walkLast = transform.position; if (There(0.5f) || Stuck(dt)) { EndOdd(); return false; }
            if (pauses > 0 && walked > pauseAt && agent.velocity.magnitude > 1.2f && agent.remainingDistance > 0.8f && !Tight(transform.position)) { speedWas = agent.velocity; Stop(); Part(1, Random.Range(Habits.freezeFor.x, Habits.freezeFor.y)); } return true;
        }

        bool WatchOdd(Moment m, float t, float dt)
        {
            if (other == null || other.Gone) { EndOdd(); truce = Time.time + 3f; return false; } var eyes = other.transform.position + Vector3.up * EyeOf(other); if (m.part != 4 && Stare.Value != other.NetworkObjectId) Stare.Value = other.NetworkObjectId;
            switch (m.part)
            {
                case 0: Face(other.transform.position, 90f); seenFor = lostFor = 0; if (t > 0.5f && Vector3.Angle(transform.forward, Flat(other.transform.position - transform.position)) < 8f || t > 2.5f) Part(1, Random.Range(Habits.watchFor.x, Habits.watchFor.y)); return true;
                case 1:
                    Face(other.transform.position, 30f); bool looked = false; foreach (var p in PlayerAvatar.Players) if (!p.Gone && p.HiddenIn == null && LooksAtHim(p)) looked = true; seenFor = looked ? seenFor + dt : Mathf.Max(0, seenFor - dt); if (seenFor > 0.35f) { oddNote = "noticed"; Part(2, Random.Range(1.2f, 2f)); return true; }
                    lostFor = other.HiddenIn != null || !Map.Clear(transform.position + Vector3.up * EyeHeight, eyes) ? lostFor + dt : 0; if (t > m.length || lostFor > 2.5f) { oddNote = "bored"; Leave_(); } return true;
                case 2: if (t > m.length) Leave_(); return true;
                case 3: Face(other.transform.position, 40f); if (There(0.12f) || t > 7f || Stuck(dt)) { Still(); agent.updateRotation = true; Stare.Value = ulong.MaxValue; Part(4, Random.Range(1.5f, 3.5f)); } return true;
                default: if (t < m.length) return true; truce = Time.time + 5f; bool gone = !InView(transform.position) && Random.value < Habits.elsewhere && Elsewhere(out var spot) && Appear(spot); EndOdd(); if (!gone) { area = Map.Somewhere; areaSize = 6f; } points = 1; wait = 9f; return false;
            }
        }
        void Leave_() { agent.updateRotation = false; stuck = 0; Go(oddBack); Part(3); }
        bool Appear(Vector3 spot) { var turn = Quaternion.Euler(0, Random.value * 360f, 0); agent.ResetPath(); agent.Warp(spot); transform.SetPositionAndRotation(spot, turn); net.Teleport(spot, turn, transform.localScale); area = goal = spot; areaSize = 6f; stuck = 0; lastAppeared = spot; appeared++; Debug.Log("[MonsterSuit] he is somewhere else: " + spot.ToString("0.0")); return true; }
        [NonSerialized] public int appeared; [NonSerialized] public Vector3 lastAppeared;

        bool Ritual(Moment m, float t, float dt)
        {
            if (m.part == 0) { Face(m.at, 85f); if (t > 0.4f && Vector3.Angle(transform.forward, Flat(m.at - transform.position)) < 4f || t > 3f) Part(1, Random.Range(Habits.ritualFor.x, Habits.ritualFor.y)); return true; }
            if (m.part == 1) { if (m.what == Odd.Stage && Show_.OnStage) { EndOdd(); return true; } if (t > m.length) EndOdd(); return true; }
            // Somebody is there. First nothing at all moves, then only his head.
            if (t > 1.3f && other != null && Stare.Value != other.NetworkObjectId) Stare.Value = other.NetworkObjectId; if (t < m.length) return true;
            var p = other; var sound = m.sound; EndOdd(); if (p == null) { area = Map.Ground(sound); areaSize = 5f; goal = area; Set(Mood.Check); Go(goal); return true; }
            if (p.Gone || p.HiddenIn != null) return true; var k = Of(p); if (!p.Suit.Value || k.dressedInSight) k.notice = 0.7f; else k.doubt += 0.25f; if (!Sees(p, Map.Far(p.transform.position, transform.position))) { area = Map.Ground(k.at); areaSize = 5f; goal = area; Set(Mood.Check); Go(goal); } return true;
        }
        static class Show_ { public static bool OnStage { get { var r = Map.Get("Stage"); if (r == null) return true; foreach (var p in PlayerAvatar.Players) if (!p.Gone && r.Has(p.transform.position)) return true; return false; } } }

        bool Stuck(float dt) { if (door != null) { stuck = 0; return false; } if ((transform.position - stuckAt).sqrMagnitude > 0.02f) { stuckAt = transform.position; stuck = 0; return false; } stuck += dt; return stuck > 2f; }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        // ---------- choosing ----------

        /// <summary>He has stopped on his patrol. Does something strange follow?</summary>
        bool StartOdd()
        {
            if (Time.time < oddAfter || seekUntil > 0 || Random.value > Habits.chance || !Calm()) return false;
            bag.Clear(); for (var o = Odd.Still; o <= Odd.Sew; o++) if (o != lastOdd && Habits.Weight(o) > 0 && (o != Odd.Watch || Time.time > noWatch)) bag.Add(o);
            while (bag.Count > 0) { float all = 0; foreach (var o in bag) all += Habits.Weight(o); float pick = Random.value * all; int i = 0; while (i < bag.Count - 1 && (pick -= Habits.Weight(bag[i])) > 0) i++; var what = bag[i]; bag.RemoveAt(i); if (what == Odd.Watch) { wanted++; again = 2; seekUntil = Time.time + 18f; return false; } if (TryOdd(what)) return true; }
            oddAfter = Time.time + 5f; return false;
        }
        /// <summary>Nobody has his attention, so he has time for himself.</summary>
        bool Calm()
        {
            if (Time.time - landed < 5f || G.Rage) return false; foreach (var p in PlayerAvatar.Players) if (!p.Gone && Time.time - Of(p).lastSeen < 5f && Of(p).notice > 0.05f) return false; return true;
        }
        /// <summary>He wants to watch somebody. A good place is hard to find, so he looks for it a little at a time while he walks on.</summary>
        bool SeekWatch()
        {
            if (seekUntil <= 0 || Time.time < seekNext) return false; seekNext = Time.time + 0.1f; if (Time.time > seekUntil) { seekUntil = 0; noWatch = Time.time + 30f; return false; } if (!Calm() || !agent.enabled || !agent.isOnNavMesh) return false;
            if (!FindWatch(12, out other, out oddSpot, out oddBack)) return false; seekUntil = 0; found++; oddAt = other.Chest; return Walk(Odd.Watch, 30f);
        }
        /// <summary>The one he wanted to watch went on. He does not give up at once.</summary>
        void Again() { if (again-- > 0 && !forced) seekUntil = Time.time + 12f; }
        float seekUntil, seekNext, noWatch, tryNext; int again, wanted, found;
        /// <summary>Strange things do not wait until he has arrived somewhere.</summary>
        bool OnTheWay() { if (Time.time < oddAfter || Time.time < tryNext || There()) return false; tryNext = Time.time + 3f; return StartOdd(); }

        /// <summary>Starts this one if the place allows it.</summary>
        public bool TryOdd(Odd what)
        {
            if (!agent.enabled || !agent.isOnNavMesh) return false; var here = transform.position; sbyte side = (sbyte)(Random.value < 0.5f ? -1 : 1); float Long(Vector2 r) => Random.Range(r.x, r.y);
            switch (what)
            {
                case Odd.Still: case Odd.Tilt: if (Tight(here) || InTheWay(here)) return false; Still(); Tell(what, 1, Long(what == Odd.Still ? Habits.stillFor : Habits.tiltFor), here, side); break;
                case Odd.Sideways: case Odd.Tiny: case Odd.Drag: { if (!Way(3f, what == Odd.Drag ? 7f : 5.5f, out var to, out float far)) return false; goal = to; Go(goal); stuck = 0; Tell(what, 0, far / WalkPace(what) + 3f, to, side); break; }
                case Odd.Freeze: { if (!Way(5f, 14f, out var to, out _)) return false; goal = to; Go(goal); pauses = Random.value < 0.4f ? 2 : 1; pauseAt = Random.Range(1.4f, 3f); walked = 0; walkLast = here; stuck = 0; Tell(what, 0, 0, to); break; }
                case Odd.Watch: { if (!FindWatch(160, out other, out oddSpot, out oddBack)) return false; oddAt = other.Chest; return Walk(what, 30f); }
                case Odd.Costume: { if (!Costume(out oddSpot, out oddAt)) return false; return Walk(what, 24f); }
                case Odd.Stage: { if (!StageSpot(out oddSpot, out oddAt)) return false; return Walk(what, 30f); }
                case Odd.Lamp: { if (!LampSpot(out oddSpot, out oddAt)) return false; return Walk(what, 24f); }
                case Odd.Sew: { if (Tight(here) || InTheWay(here)) return false; Still(); Tell(what, 0, 0, here + transform.forward * 0.6f + Vector3.up * 1.4f, side); break; }
                default: return false;
            }
            counted[(int)what]++; Log(what); return true;
        }
        bool Walk(Odd what, float seconds) { next = what; oddUntil = Time.time + seconds; goal = oddSpot; stuck = 0; Go(goal); return true; }

        /// <summary>A door, or so little room between two things that nobody gets past him.</summary>
        static bool Tight(Vector3 at)
        {
            foreach (var d in Door.All) if (Map.Far(d.transform.position, at) < 1.9f) return true; var from = at + Vector3.up * 1f; for (int i = 0; i < 4; i++) { var dir = Quaternion.Euler(0, i * 45f, 0) * Vector3.forward; if (Physics.Raycast(from, dir, out var a, 1.25f, 1, QueryTriggerInteraction.Ignore) && Physics.Raycast(from, -dir, out var b, 1.25f, 1, QueryTriggerInteraction.Ignore) && a.distance + b.distance < 1.75f) return true; } return false;
        }
        /// <summary>Somebody has to work here, or wants to hide.</summary>
        static bool InTheWay(Vector3 at) { foreach (var i in Interactable.Everything) if (i != null && i.isActiveAndEnabled && i is not Door && i is not PlayerAvatar && Map.Far(i.Point, at) < 1.3f) return true; return false; }
        /// <summary>Room for his whole body, nothing in his chest or his head.</summary>
        static bool Fits(Vector3 at) => !Physics.CheckCapsule(at + Vector3.up * 0.62f, at + Vector3.up * 2.05f, 0.27f, 1, QueryTriggerInteraction.Ignore);
        static bool Floor_(Vector3 near, float r, out Vector3 at) { at = default; if (!NavMesh.SamplePosition(near, out var hit, r, NavMesh.AllAreas)) return false; at = hit.position; return true; }

        /// <summary>The way to there in meters, or a huge number. Doors that are locked end it, and if asked every door that is shut.</summary>
        float Trip(Vector3 from, Vector3 to, bool anyDoor, out int corners)
        {
            corners = 0; trip ??= new NavMeshPath(); if (!NavMesh.CalculatePath(from, to, NavMesh.AllAreas, trip) || trip.status != NavMeshPathStatus.PathComplete) return 999f; var c = trip.corners; corners = c.Length; float sum = 0;
            for (int i = 1; i < c.Length; i++) { sum += Vector3.Distance(c[i - 1], c[i]); foreach (var d in Door.All) { if (!d.Shut || !anyDoor && !d.Locked.Value) continue; var ab = Flat(c[i] - c[i - 1]); var ap = Flat(d.transform.position - c[i - 1]); float u = Mathf.Clamp01(Vector3.Dot(ap, ab) / Mathf.Max(0.001f, ab.sqrMagnitude)); if ((ap - ab * u).sqrMagnitude < 0.8f && Mathf.Abs(d.transform.position.y - Mathf.Lerp(c[i - 1].y, c[i].y, u)) < 1.5f) return 999f; } } return sum;
        }

        /// <summary>A walk on one floor, without doors, that ends where he is in nobody's way.</summary>
        bool Way(float least, float most, out Vector3 to, out float far)
        {
            for (int i = 0; i < 14; i++) { var o = Random.insideUnitCircle.normalized * Random.Range(least, most); if (!Floor_(transform.position + new Vector3(o.x, 0, o.y), 0.8f, out to) || Mathf.Abs(to.y - transform.position.y) > 0.25f || Tight(to) || !Fits(to)) continue; far = Trip(transform.position, to, true, out int corners); if (far >= least && far <= most * 1.3f && corners <= 4 && Roomy()) return true; } to = default; far = 0; return false;
        }

        /// <summary>Nothing hangs into the way that he just measured. The walkable floor does not know about shelves above his hips.</summary>
        static bool Roomy() { var c = trip.corners; for (int i = 1; i < c.Length; i++) for (float d = 0, all = Vector3.Distance(c[i - 1], c[i]); d < all; d += 0.35f) if (!Fits(Vector3.Lerp(c[i - 1], c[i], d / all))) return false; return true; }

        // ---------- watching from afar ----------

        static float EyeOf(PlayerAvatar p) => p.Crouched.Value ? 0.95f : 1.62f;
        bool LooksAtHim(PlayerAvatar p)
        {
            var eye = p.transform.position + Vector3.up * EyeOf(p); var head = transform.position + Vector3.up * (EyeHeight - 0.1f); if (Vector3.Distance(eye, head) > 30f) return false; var look = Quaternion.Euler(p.Pitch.Value, p.transform.eulerAngles.y, 0) * Vector3.forward; return Vector3.Angle(look, head - eye) < 17f && Map.Clear(eye, head);
        }
        /// <summary>Can this player see any part of somebody who stands there? Where they look does not matter, they could turn around.</summary>
        static bool Shows(PlayerAvatar p, Vector3 at, float wide = 0.34f)
        {
            var eye = p.transform.position + Vector3.up * EyeOf(p); var side = Vector3.Cross(Vector3.up, Flat(at - eye).normalized) * wide; foreach (float h in new[] { 2.2f, 1.5f, 0.7f, 0.15f }) { var q = at + Vector3.up * h; if (Map.Clear(eye, q) || Map.Clear(eye, q + side) || Map.Clear(eye, q - side)) return true; } return false;
        }
        static bool InView(Vector3 at) { foreach (var p in PlayerAvatar.Players) if (p.InPlay && Shows(p, at)) return true; return false; }
        /// <summary>His head and one shoulder show, the other shoulder is behind something.</summary>
        static bool SeesHalf(Vector3 at, PlayerAvatar p)
        {
            var eye = p.transform.position + Vector3.up * EyeOf(p); var top = at + Vector3.up * 1.95f; var line = top - eye; if (Physics.SphereCast(eye + line.normalized * 0.6f, 0.3f, line.normalized, out _, line.magnitude - 0.9f, 1, QueryTriggerInteraction.Ignore)) return false;
            // A display figure in between has nothing solid for a ray to hit.
            foreach (var d in Dummy.All) { var ab = Flat(line); var ap = Flat(d.transform.position - eye); float u = Mathf.Clamp01(Vector3.Dot(ap, ab) / Mathf.Max(0.01f, ab.sqrMagnitude)); if ((ap - ab * u).sqrMagnitude < 0.3f) return false; } var side = Vector3.Cross(Vector3.up, Flat(at - eye).normalized) * 0.3f; int open = 0, all = 0; foreach (float h in new[] { 1.55f, 1f, 0.5f }) foreach (int s in new[] { -1, 1 }) { all++; if (Map.Clear(eye, at + Vector3.up * h + side * s)) open++; } return open >= 2 && open <= all - 2 && Map.Clear(eye, at + Vector3.up * 2.1f + side * 0.35f) && Map.Clear(eye, at + Vector3.up * 2.1f - side * 0.35f);
        }
        bool FindWatch(int tries, out PlayerAvatar who, out Vector3 spot, out Vector3 back)
        {
            who = null; spot = back = default; float best = 0; foreach (var p in PlayerAvatar.Players) { if (p.Gone || p.HiddenIn != null || Mathf.Abs(p.transform.position.y - transform.position.y) > 1f) continue; float v = Random.value + (p.ServerSpeed < 0.6f ? 1f : 0) + (p.Busy.Value ? 1f : 0); if (v > best) { best = v; who = p; } } if (who == null) return false; foreach (var p in PlayerAvatar.Players) if (!p.Gone && Map.Far(p.transform.position, transform.position) < Habits.tooClose + 1f) return false;
            for (int i = 0; i < tries; i++)
            {
                float a = Random.value * Mathf.PI * 2, d = Random.Range(Habits.watchFrom.x, Habits.watchFrom.y); if (!Floor_(who.transform.position + new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d), 0.7f, out var at) || Mathf.Abs(at.y - who.transform.position.y) > 0.5f || !SeesHalf(at, who) || Tight(at) || !Fits(at)) continue; bool near = false; foreach (var p in PlayerAvatar.Players) if (!p.Gone && Map.Far(p.transform.position, at) < Habits.watchFrom.x - 1f) near = true; if (near || Trip(transform.position, at, false, out _) > 32f || PassesBy()) continue; if (Behind_(at, who, out back)) { spot = at; return true; }
            }
            return false;
        }
        /// <summary>The way he just measured leads right past somebody. Then it would not be watching from afar.</summary>
        bool PassesBy() { var c = trip.corners; foreach (var p in PlayerAvatar.Players) { if (p.Gone) continue; for (int i = 1; i < c.Length; i++) { var ab = Flat(c[i] - c[i - 1]); var ap = Flat(p.transform.position - c[i - 1]); float u = Mathf.Clamp01(Vector3.Dot(ap, ab) / Mathf.Max(0.001f, ab.sqrMagnitude)); if ((ap - ab * u).magnitude < Habits.tooClose + 0.8f && Mathf.Abs(p.transform.position.y - c[i].y) < 2f) return true; } } return false; }
        /// <summary>One or two steps back, and he is gone behind it.</summary>
        static bool Behind_(Vector3 from, PlayerAvatar who, out Vector3 back)
        {
            var away = Flat(from - who.transform.position).normalized; foreach (float d in new[] { 0.8f, 1.2f, 1.7f, 2.3f, 3f }) foreach (float turn in new[] { 0f, 30f, -30f, 60f, -60f, 90f, -90f }) { if (!Floor_(from + Quaternion.Euler(0, turn, 0) * away * d, 0.15f, out var q) || Mathf.Abs(q.y - from.y) > 0.3f || NavMesh.Raycast(from, q, out _, NavMesh.AllAreas) || !Fits(q) || !Fits(Vector3.Lerp(from, q, 0.33f)) || !Fits(Vector3.Lerp(from, q, 0.67f)) || Tight(q) || Shows(who, q)) continue; back = q; return true; } back = default; return false;
        }
        /// <summary>A place nobody can see, far from everybody, that he could also have walked to.</summary>
        public bool Elsewhere(out Vector3 spot)
        {
            for (int i = 0; i < 60; i++)
            {
                var r = Map.rooms[Random.Range(0, Map.rooms.Length)]; if (r.y > 1.5f || r.open || r.secret || r.name == "Yard" || r.name == "Entry") continue; if (!Floor_(new Vector3(Random.Range(r.x0 + 0.6f, r.x1 - 0.6f), r.y + 0.05f, Random.Range(r.z0 + 0.6f, r.z1 - 0.6f)), 0.5f, out spot)) continue; var at = Map.At(spot); if (at == null || at.secret || at.open || Mathf.Abs(spot.y - r.y) > 0.4f) continue;
                bool near = false; foreach (var p in PlayerAvatar.Players) if (p.InPlay && Map.Far(p.transform.position, spot) < Habits.elsewhereFrom) near = true; if (near || Tight(spot) || InTheWay(spot) || !Fits(spot) || Trip(transform.position, spot, false, out _) > 900f || InView(spot)) continue; return true;
            }
            spot = default; return false;
        }

        // ---------- places for his rituals ----------

        /// <summary>Not beside a player, and not at the other end of the building where nobody ever sees it.</summary>
        bool Private(Vector3 at) { if (Tight(at) || !Fits(at) || Trip(transform.position, at, false, out _) > 26f) return false; float near = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) near = Mathf.Min(near, Map.Far(p.transform.position, at)); return near > 5f && near < 30f; }
        bool Costume(out Vector3 spot, out Vector3 touch)
        {
            costumes.RemoveAll(c => c == null); if (costumes.Count == 0) foreach (var c in FindObjectsByType<BoxCollider>(FindObjectsInactive.Exclude)) if (c.name == "Suit") costumes.Add(c); spot = touch = default; if (costumes.Count == 0) return false;
            int from = Random.Range(0, costumes.Count); for (int i = 0; i < costumes.Count; i++) { var c = costumes[(from + i) % costumes.Count]; var b = c.bounds; foreach (int s in new[] { 1, -1 }) { var dir = Vector3.forward * s; var want = b.center + dir * (b.extents.z + 0.7f); if (!Floor_(new Vector3(want.x, b.min.y - 0.15f, want.z), 0.5f, out spot) || Flat(spot - want).magnitude > 0.16f || b.min.y - spot.y > 0.8f || !Private(spot)) continue; touch = new Vector3(b.center.x, spot.y + 1.08f, b.center.z) + dir * (b.extents.z - 0.05f); if (Map.Clear(spot + Vector3.up * 1.4f, touch + dir * 0.12f)) return true; } } return false;
        }
        bool StageSpot(out Vector3 spot, out Vector3 look)
        {
            spot = look = default; Map.Room stage = Map.Get("Stage"), hall = Map.Get("Theater"); if (stage == null || hall == null || Show_.OnStage) return false; look = stage.Center + Vector3.up * 1.7f; for (int i = 0; i < 24; i++) { var want = new Vector3(Random.Range(-5f, 5f) + hall.Center.x, hall.y, hall.z1 - Random.Range(1.5f, 7f)); if (Floor_(want, 0.5f, out spot) && Mathf.Abs(spot.y - hall.y) < 0.4f && !InTheWay(spot) && Private(spot) && Map.Clear(spot + Vector3.up * EyeHeight, look)) return true; } return false;
        }
        bool LampSpot(out Vector3 spot, out Vector3 look)
        {
            spot = look = default; int n = Lamp.all.Count, from = Random.Range(0, Mathf.Max(1, n)); for (int i = 0; i < n; i++) { var l = Lamp.all[(from + i) % n]; if (l.name != "Hanging lamp" || l.kind == Lamp.Kind.Emergency || l.broken > 0.9f) continue; look = l.transform.position; if (!Floor_(new Vector3(look.x, look.y - 3.1f, look.z), 1.6f, out spot) || Flat(spot - look).magnitude > 0.7f) continue; float high = look.y - spot.y; if (high < 2.55f || high > 5.5f || InTheWay(spot) || !Private(spot)) continue; return true; } return false;
        }

        // ---------- for the tests ----------

        bool forced;
        /// <summary>For tests: only this, from here, now. Returns false if the place does not allow it.</summary>
        public bool ServerOdd(Odd what) { forced = true; EndOdd(false); oddNote = ""; truce = 0; if (State.Value != Mood.Patrol) Set(Mood.Patrol); return TryOdd(what); }
        public void ServerPlain() { forced = false; EndOdd(false); truce = 0; }
        /// <summary>For tests: how long he was on patrol, and how much of it was strange.</summary>
        public string OddShare => counted.Skip(1).Sum() + " strange moments in " + patrolTime.ToString("0") + " s of patrol, " + oddTime.ToString("0") + " s long; wanted to watch " + wanted + " times, found a place " + found + " times, watched " + counted[(int)Odd.Watch] + " times";
        /// <summary>For tests: nothing strange by itself for this long.</summary>
        public void ServerNormal(float seconds) { EndOdd(false); oddAfter = Time.time + seconds; seekUntil = 0; }
        public PlayerAvatar Other => other; public Vector3 OddSpot => oddSpot; public bool Coming => next != Odd.None; public bool Unseen(Vector3 at) => !InView(at);

        // ---------- what everyone sees and hears ----------

        bool wasOdd; float handClock; int pulls, stillFrames; byte partShown; Odd oddShown; bool heardTrod; void Hear() { if (heardTrod) return; heardTrod = true; puppet.Trod += Trod; }
        static float Ease(float t, float from, float to) { float u = Mathf.Clamp01((t - from) / Mathf.Max(0.01f, to - from)); return u * u * (3f - 2f * u); }
        /// <summary>No breath, no scissors: he only looks, or is not supposed to be noticed.</summary>
        bool Hushed { get { var m = Doing.Value; return m.what == Odd.Still || m.what == Odd.Watch || m.what == Odd.Freeze && m.part == 1 || m.part == Noticed; } }

        /// <summary>Puts the body into what he does now. Returns where he looks, or null.</summary>
        Vector3? ShowOdd(PlayerAvatar face)
        {
            var m = Doing.Value; if (m.what == Odd.None) { if (wasOdd) { wasOdd = false; oddShown = Odd.None; puppet.Plain(); } return null; }
            wasOdd = true; float t = Mathf.Max(0, Since); bool fresh = oddShown != m.what; if (fresh) { oddShown = m.what; handClock = 0; pulls = 0; } bool turned = partShown != m.part || fresh; partShown = m.part; if (turned && AutoTest.Runs) Debug.Log("[Odd] " + m.what + " " + m.part + " began " + m.from.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " seen after " + (G.Now - m.from).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); puppet.Plain(); Vector3? see = face != null ? face.Chest + Vector3.up * 0.35f : null; var body = transform;
            switch (m.what)
            {
                case Odd.Still: puppet.gait = Puppet.Gait.Stand; puppet.time = 1f - Ease(t, 0, 0.7f) + Ease(t, m.length - 0.4f, m.length); break;
                case Odd.Tilt: puppet.gait = Puppet.Gait.Stand; puppet.time = 0.25f; puppet.tilt = m.side * 56f * (Ease(t, 0.4f, 2.8f) - Ease(t, m.length - 1.1f, m.length)); break;
                case Odd.Listen: puppet.gait = Puppet.Gait.Stand; puppet.time = 0.2f; puppet.headRate = 3f; puppet.neck = 92f; return m.at;
                case Odd.Sideways: puppet.gait = Puppet.Gait.Side; puppet.time = 0.35f; break;
                case Odd.Tiny: puppet.gait = Puppet.Gait.Tiny; puppet.time = 0.15f; puppet.bow = 5f; break;
                case Odd.Drag: puppet.gait = Puppet.Gait.Drag; puppet.time = 0.5f; puppet.bow = 13f; puppet.tilt = 13f; break;
                case Odd.Freeze: { var step = transform.position - lastPos; stillFrames = m.part == 1 && step.sqrMagnitude < 1e-6f ? stillFrames + 1 : 0; puppet.frozen = m.part == 1 && (stillFrames > 0 || t > 0.4f); break; }
                case Odd.Watch: puppet.gait = m.part == 3 ? Puppet.Gait.Back : Puppet.Gait.Stand; puppet.headRate = 2.5f; puppet.time = m.part == 2 ? 0f : 0.15f; puppet.tilt = m.part == 1 ? m.side * 16f * Ease(t, 3f, 6f) : m.part == 2 ? m.side * 16f : 0; if (turned && m.part == 1) Sfx.At("hush_thread", Head.position, 0.8f, 0.85f); return see;
                default: return ShowRitual(m, t, see);
            }
            return null;
        }

        Vector3? ShowRitual(Moment m, float t, Vector3? see)
        {
            bool caught = m.part == Noticed; if (m.part == 1) handClock = t; puppet.gait = Puppet.Gait.Stand; puppet.time = caught ? 0f : 0.3f; puppet.headRate = 2f; Vector3? look = m.at; var q = transform.rotation; float c = handClock; bool doing = m.part != 0; if (caught) { puppet.neck = 105f; puppet.headRate = 1.7f; }
            switch (m.what)
            {
                case Odd.Costume:
                    if (!doing) break; puppet.squat = 0.52f; puppet.bow = 15f; look = m.at + Vector3.up * 0.42f; if (c > 1.8f) { float w = Mathf.Sin((c - 1.8f) * 1.15f); puppet.right = m.at + Vector3.up * (0.09f * w) + q * new Vector3(0.07f + 0.05f * Mathf.Sin((c - 1.8f) * 0.7f), 0, -0.17f); puppet.rightFingers = q * new Vector3(-0.15f, 0.75f, 0.75f).normalized; puppet.rightPalm = q * new Vector3(0, -0.6f, 0.8f).normalized; } break;
                case Odd.Stage: if (doing) puppet.tilt = m.side * 20f * Ease(c, 4f, 8f); puppet.time = caught ? 0 : 0.15f; break;
                case Odd.Lamp: puppet.neckUp = 80f; if (doing) puppet.bow = -9f; puppet.time = caught ? 0 : 0.15f; break;
                case Odd.Sew:
                    {
                        if (!doing) return null; puppet.bow = 7f; const float beat = 2.8f; float u = Mathf.Repeat(c, beat) / beat; int n = Mathf.FloorToInt(c / beat); var cloth = new Vector3(-0.07f, 1.42f, 0.36f); var needle = Vector3.Lerp(cloth + new Vector3(0.13f, 0.03f, 0), cloth + new Vector3(0.36f, 0.27f, -0.02f), Ease(u, 0.28f, 0.66f) - Ease(u, 0.76f, 0.98f)) + new Vector3(-0.05f, -0.03f, 0.02f) * (Ease(u, 0.04f, 0.2f) - Ease(u, 0.24f, 0.34f));
                        puppet.left = transform.position + q * cloth; puppet.leftFingers = q * new Vector3(0.75f, 0.15f, 0.6f).normalized; puppet.leftPalm = q * new Vector3(0.5f, 0.3f, -0.8f).normalized; puppet.right = transform.position + q * needle; puppet.rightFingers = q * new Vector3(-0.8f, 0.1f, 0.5f).normalized; puppet.rightPalm = q * new Vector3(-0.3f, -0.8f, -0.4f).normalized; look = transform.position + q * (cloth + new Vector3(0.1f, 0.02f, 0.05f)); if (!caught && u > 0.28f && pulls <= n) { pulls = n + 1; Sfx.At("hush_thread", transform.position + Vector3.up * 1.4f, 0.75f); } break;
                    }
            }
            if (caught) { if (t < 1.3f) return look; look = m.heard ? m.sound + Vector3.up * 0.6f : see ?? m.sound; puppet.tilt = m.side * 14f * Ease(t, 3f, 4.4f); } return look;
        }

        /// <summary>A foot came down, or starts to be pulled. Every walk has its own sound.</summary>
        void Trod(Vector3 at, bool pulled)
        {
            if (Away) return; var me = PlayerAvatar.Local; float way = me != null ? me.Path : 99f, straight = me != null ? Vector3.Distance(me.transform.position, transform.position) : 99f, around = way > straight * 1.6f + 4f ? 0.5f : 1f; trodden++; at += Vector3.up * 0.1f;
            if (pulled) { Sfx.At("hush_drag", at, around); return; } var g = puppet.gait; if (g == Puppet.Gait.None) { footfall = true; trodden--; return; } if (g == Puppet.Gait.Tiny) Sfx.At("hush_patter", at, 0.8f * around); else if (g == Puppet.Gait.Drag) { Sfx.At("hush_step", at, around, 0.88f); if (me != null) me.FeelStep(at, false); } else Sfx.At("hush_shuffle", at, (g == Puppet.Gait.Side ? 0.9f : 0.5f) * around);
        }
        [NonSerialized] public int trodden; bool footfall;
    }
}
