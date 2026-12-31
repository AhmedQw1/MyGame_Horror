using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace MonsterSuit
{
    /// <summary>
    /// Less of him, more fear. How a visit begins, how far he goes in it, and how he hunts. The first visit of a night is only heard, with one outline far away. In the second he watches and checks.
    /// From the third on he hunts. Whoever runs into him learns it earlier.
    /// </summary>
    public partial class Hush
    {
        public enum Way_ : byte { Rail, Foot, Hanging }
        /// <summary>The number of this visit tonight. 0 for tests that put him somewhere themselves.</summary>
        [NonSerialized] public int visitNo; [NonSerialized] public int forceWay = -1, forceHunt = -1; Way_ lastWay = (Way_)255; public Way_ Came => lastWay;
        /// <summary>He walks after you and never stops, instead of running.</summary>
        public readonly NetworkVariable<bool> Stalks = new NetworkVariable<bool>(); bool lastStalk, huntedOnce, outline, sated;
        /// <summary>1 only heard, 2 watches and checks, 3 hunts.</summary>
        int Stage => visitNo == 0 || G.KeepHim || G.Rage || G.State.Value == Phase.Escape || MonsterSuit.Show.Busy ? 3 : Mathf.Min(visitNo, 3);
        /// <summary>In the first two visits he only takes somebody who runs right into him.</summary>
        bool Mild(float d) => Stage < 3 && d > Habits.intoHim;

        /// <summary>Picks a way in that is not the one from last time. If the place has no room for it, he takes the rail.</summary>
        bool ArriveOther(Vector3 near, float radius)
        {
            visitNo++; pulledAway = false; outline = false; seekUntil = 0; var ways = new List<Way_> { Way_.Rail, Way_.Foot, Way_.Hanging }; ways.Remove(lastWay); if (visitNo < 2) ways.Remove(Way_.Hanging); if (ways.Count > 1 && Random.value < 0.5f) ways.Reverse(); if (forceWay >= 0) { ways.Clear(); ways.Add((Way_)forceWay); }
            foreach (var way in ways) { if (way == Way_.Rail) break; if (way == Way_.Foot ? !OnFoot(near) : !Hang(near)) continue; lastWay = way; Debug.Log("[MonsterSuit] he comes " + (way == Way_.Foot ? "on foot" : "hanging between the suits") + ", visit " + visitNo); return true; }
            lastWay = Way_.Rail; Debug.Log("[MonsterSuit] he comes on the rail, visit " + visitNo); return false;
        }

        static float Nearest(Vector3 at) { float near = 99f; foreach (var p in PlayerAvatar.Players) if (!p.Gone) near = Mathf.Min(near, Map.Far(p.transform.position, at)); return near; }
        void Begin(Vector3 near, float radius) { area = near; areaSize = radius; minds.Clear(); staring = null; }

        /// <summary>He stands behind a door at the far end and comes through it, bent. Nobody saw him get there.</summary>
        bool OnFoot(Vector3 near)
        {
            Vector3 best = default; float least = 999f; Door by = null; foreach (var d in Door.All)
            {
                if (d.Locked.Value || !d.Shut || Mathf.Abs(d.transform.position.y - near.y) > 1.5f) continue; foreach (int s in new[] { 1, -1 })
                {
                    if (!Floor_(d.transform.position + d.transform.forward * (s * 1.7f), 0.5f, out var at)) continue; var r = Map.At(at + Vector3.up * 0.2f); if (r == null || r.secret || r.open || Nearest(at) < Habits.elsewhereFrom || !Fits(at) || InView(at)) continue; float way = Trip(at, near, false, out _), through = Trip(at, d.transform.position - d.transform.forward * (s * 1.2f), false, out _); if (way > 60f || through > 5f) continue; way += Random.value * 12f; if (way < least) { least = way; best = at; by = d; }
                }
            }
            if (by == null) return false; Begin(near, 7f); agent.enabled = false; var turn = Quaternion.LookRotation(Flat(by.transform.position - best)); net.Teleport(best, turn, transform.localScale); transform.SetPositionAndRotation(best, turn); agent.enabled = true; agent.Warp(best); landed = Time.time; oddAfter = Time.time + Random.Range(8f, 18f); points = 0; lookIn = 0.6f; Set(Mood.Patrol); var on = by.transform.position + Flat(by.transform.position - best).normalized * 1.6f; goal = Floor_(on, 0.8f, out var past) ? past : Map.Ground(near); Go(goal); lastAppeared = best; return true;
        }

        /// <summary>He is already there: one more thing on a hook in the row of empty suits. They sway. He does not.</summary>
        bool Hang(Vector3 near)
        {
            var rail = MonsterSuit.Rail.Instance; if (rail == null || !G.Power.Value) return false; float gap = Map.RailLength / rail.suits.Length, best = 0, least = 999f; for (int i = 0; i < rail.suits.Length; i++) { float d = rail.At(i) + gap * 0.5f; var at = Map.Rail(d, out _) + Vector3.down * 2.95f; float n = Nearest(at); if (n < Habits.hangFrom || InView(at)) continue; float w = Map.Far(at, near) + Random.value * 6f; if (w < least) { least = w; best = d; } }
            if (least > 60f) return false; Begin(near, 7f); railAt = best; hangSince = Time.time; closest = 99f; agent.enabled = false; Hold(0, true); Set(Mood.Hang); lastAppeared = transform.position; return true;
        }
        float hangSince, closest, keepAway;
        void Hold(float dt, bool jump = false) { railAt += MonsterSuit.Rail.Pace * dt; var at = Map.Rail(railAt, out var dir) + Vector3.down * 2.95f; var turn = Quaternion.LookRotation(dir); if (jump) net.Teleport(at, turn, transform.localScale); transform.SetPositionAndRotation(at, turn); }
        void Hanging(float dt)
        {
            Hold(dt); float t = Time.time - hangSince; if (G.Rage && Nearest(transform.position) > 3f) { Land(); Set(Mood.Patrol); area = goal = Map.Ground(area); Go(goal); return; } PlayerAvatar who = null; float near = 99f; bool looked = G.Rage; foreach (var p in PlayerAvatar.Players) { if (p.Gone) continue; float d = Map.Far(p.transform.position, transform.position); if (d < near) { near = d; who = p; } if (d < 12f && LooksAtHim(p)) looked = true; } closest = Mathf.Min(closest, near);
            // Somebody went past, has their back to him and is a few steps away. Or nobody came at all.
            bool passed = closest < 6f && near > Mathf.Max(3.6f, closest + 1.6f) && !looked, bored = t > Habits.hangFor && near > 6f && !looked; if (!passed && !bored && t < Habits.hangFor * 2.2f || near < 3f) return; if (passed && who != null) area = Map.Ground(who.transform.position); Debug.Log("[MonsterSuit] he steps down, " + (passed ? "somebody passed" : "nobody came")); Land(); oddAfter = Time.time + 12f; goal = Map.Ground(area + Fuzz(4f)); points = 0; wait = 0; Set(Mood.Patrol); Go(goal);
        }

        /// <summary>In the first visit he keeps away and shows himself once, far off and half hidden.</summary>
        void FirstVisit(float dt)
        {
            if (Stage != 1 || State.Value != Mood.Patrol || Strange != Odd.None) return; if (!outline && Time.time - landed > 9f) { outline = true; again = 3; seekUntil = Time.time + 45f; noWatch = 0; } if (next != Odd.None || seekUntil > 0) return;
            if (Time.time > keepAway && Nearest(goal) < 11f) { keepAway = Time.time + 1f; for (int i = 0; i < 8; i++) { var to = Map.Ground(Map.Somewhere + Fuzz(3f)); if (Nearest(to) > 12f) { goal = to; Go(goal); break; } } }
        }

        /// <summary>Runs or walks, never the same twice. Walking he never stops and never hurries.</summary>
        void PickHunt() { Stalks.Value = forceHunt >= 0 ? forceHunt == 1 : huntedOnce ? !lastStalk : Random.value < 0.4f; lastStalk = Stalks.Value; huntedOnce = true; Debug.Log("[MonsterSuit] he hunts, " + (Stalks.Value ? "walking" : "running")); }

        // ---------- lockers ----------

        Hide lockerNow; int lockersOpened, lockerPart; float lockerAt; [NonSerialized] public bool forceLocker;
        /// <summary>He lost somebody. Now and then he opens one locker close to that place. You always hear it coming.</summary>
        bool WantsLocker(Vector3 at)
        {
            var l = G.Rules.level; if (!forceLocker && (l == Level.Calm || Stage < 3 || visitNo > 0 && visitNo < 3 || lockersOpened >= Habits.lockersNight || Random.value > Habits.lockerChance)) return false; var list = new List<Hide>(); Hide with = null; foreach (var h in Hide.All) { if (h is Strap || h.hook || h.lid == null || Map.Far(h.outside.position, at) > Habits.lockerNear || Mathf.Abs(h.outside.position.y - at.y) > 1.5f) continue; list.Add(h); if (h.Inside != null) with = h; }
            if (list.Count == 0) return false; lockerNow = with != null && (forceLocker || Random.value < Habits.lockerRight) ? with : list[Random.Range(0, list.Count)]; lockersOpened++; lockerPart = 0; lockerAt = Time.time; Debug.Log("[MonsterSuit] he goes to a locker" + (lockerNow.Inside != null ? " with somebody in it" : "")); Set(Mood.Locker); Go(lockerNow.outside.position); return true;
        }
        /// <summary>Fingers along the doors, then he smells, then nothing for three seconds, then the door opens.</summary>
        void LockerTurn()
        {
            var h = lockerNow; if (h == null) { Set(Mood.Search); return; } float t = Time.time - lockerAt;
            if (lockerPart == 0) { if (Map.Far(h.outside.position, transform.position) < 2.6f || There(0.5f)) { lockerPart = 1; lockerAt = Time.time; ScrapeRpc(h.Point); if (h.Inside != null) h.Inside.LockerRpc(); } else if (t > 12f) { Set(Mood.Search); } return; }
            if (There(0.25f)) { Stop(); Face(h.inside.position, 200f); } if (lockerPart == 1) { if (t > 1.5f) { lockerPart = 2; lockerAt = Time.time; SniffRpc(); foreach (var p in PlayerAvatar.Players) if (p.HiddenIn == h) p.LockerRpc(); } return; }
            if (lockerPart == 2)
            {
                if (t < Habits.lockerWarn) return; lockerPart = 3; lockerAt = Time.time; h.ServerShown(); var p = h.Inside; if (p == null) return; if (!p.Suit.Value) { prey = p; Grab(p, Blame.Locker); return; } prey = p; p.Inspected.Value = true; BeginCheck(true); return;
            }
            if (t > 1.4f) { points = 3; lockerNow = null; Set(Mood.Search); }
        }
        [Rpc(SendTo.Everyone)] void ScrapeRpc(Vector3 at) => Sfx.At("hush_scrape", at);
    }
}
