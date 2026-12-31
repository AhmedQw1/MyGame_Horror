using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace MonsterSuit
{
    /// <summary>
    /// The check. He bends down to your mask and you are not allowed to move. The rule never changes: suit on, stand still, some air left, and he believes you.
    /// How he does it changes every time. Every number is in HushHabits, under "The check".
    /// </summary>
    public partial class Hush
    {
        /// <summary>Bends to your mask and measures you, walks once around you, or goes and looks back once more.</summary>
        public enum Form : byte { Measure, Around, LookBack }
        public struct Exam : INetworkSerializeByMemcpy, IEquatable<Exam>
        {
            /// <summary>When it began on the clock of the server, how long it lasts in seconds, and how often he heard you so far.</summary>
            public double from; public float length; public Form form; public byte heard, part; public ulong who;
            public bool Equals(Exam o) => from == o.from && length == o.length && form == o.form && heard == o.heard && part == o.part && who == o.who;
        }
        public readonly NetworkVariable<Exam> Checking = new NetworkVariable<Exam>();
        /// <summary>He stands in front of this one and looks. Everything else is silent for them.</summary>
        public bool Examines(PlayerAvatar p) => State.Value == Mood.Inspect && Checking.Value.who == p.NetworkObjectId;
        public float ExamTime => (float)(G.Now - Checking.Value.from);

        // ---------- server ----------

        Form lastForm = (Form)255; [NonSerialized] public int forceForm = -1; float loudAfter, turned; bool pulledAway, backStarted; Vector3 around, awayTo; float airless;
        /// <summary>For the tests: how long the shortest check was that somebody lost, and how often a noise pulled him away.</summary>
        [NonSerialized] public int pulls_;

        /// <summary>Seconds of air that are left in this suit.</summary>
        static float AirLeft(PlayerAvatar p) => MonsterSuit.Show.Breathes(p) ? 99f : p.Air.Value * G.Rules.Air;

        void BeginCheck(bool locker = false)
        {
            agent.isStopped = true; agent.ResetPath(); var m = Of(prey); m.still = m.moved = 0; float look = G.Rules.LookFor(G.Pressure), air = AirLeft(prey); airless = air; if (air > 0.2f) look = Mathf.Min(look, Mathf.Max(0.8f, air - 1f));
            var form = locker ? Form.Measure : PickForm(); if (!locker) lastForm = form; loudAfter = Time.time + 0.6f; turned = 0; backStarted = false; around = transform.position - prey.transform.position; around.y = 0; around = around.sqrMagnitude < 0.01f ? -prey.transform.forward : around.normalized; Set(Mood.Inspect); wait = look;
            Checking.Value = new Exam { from = G.Now, length = look, form = form, who = prey.NetworkObjectId }; Debug.Log("[MonsterSuit] check " + form + " for " + look.ToString("0.0") + " s");
        }

        Form PickForm()
        {
            if (forceForm >= 0) return (Form)forceForm; int from = Random.Range(0, 3); for (int i = 0; i < 3; i++) { var f = (Form)((from + i) % 3); if (f == lastForm || f == Form.Around && !Circle(prey.transform.position) || f == Form.LookBack && !WayBack(out _)) continue; return f; }
            return lastForm == Form.Measure ? Form.LookBack : Form.Measure;
        }
        /// <summary>Is there room to walk around somebody who stands here?</summary>
        static bool Circle(Vector3 at)
        {
            float r = Habits.aroundAt; if (!NavMesh.SamplePosition(at, out var mid, 0.6f, NavMesh.AllAreas)) return false; for (int i = 0; i < 12; i++) { var q = at + Quaternion.Euler(0, i * 30f, 0) * Vector3.forward * r; if (!NavMesh.SamplePosition(q, out var hit, 0.18f, NavMesh.AllAreas) || Mathf.Abs(hit.position.y - mid.position.y) > 0.15f || !Fits(hit.position)) return false; } return true;
        }
        bool WayBack(out Vector3 to)
        {
            var dir = Flat(transform.position - prey.transform.position).normalized; foreach (float turn in new[] { 0f, 25f, -25f, 50f, -50f, 75f, -75f }) { var q = transform.position + Quaternion.Euler(0, turn, 0) * dir * Habits.backFar; if (!NavMesh.SamplePosition(q, out var hit, 0.3f, NavMesh.AllAreas) || NavMesh.Raycast(transform.position, hit.position, out _, NavMesh.AllAreas) || !Fits(hit.position)) continue; to = hit.position; return true; } to = default; return false;
        }

        /// <summary>Face to face. Stand completely still, and he believes you.</summary>
        void Inspect(float dt)
        {
            if (prey == null || prey.Gone) { Set(Mood.Patrol); return; }
            var m = Of(prey); m.still += dt; if (m.still > 0.35f && prey.ServerSpeed > 0.45f) m.moved += dt; bool empty = prey.Air.Value <= 0f && airless <= 0.2f && m.still > 0.6f;
            bool left = prey.HiddenIn == null && Map.Far(prey.transform.position, transform.position) > Habits.backFar + 3f;
            if (m.moved > 0.32f || !prey.Suit.Value || empty || left) { G.ServerCount("failed"); if (Map.Far(prey.transform.position, transform.position) > 2.1f) { var p = prey; Of(p).dressedInSight = true; Spot(p); } else Grab(prey, empty && m.moved <= 0.32f ? Blame.NoAir : Blame.Moved); return; }
            var x = Checking.Value; if (m.still < wait) { Pose(x, m.still); return; }
            bool bowed = prey.Believed.Value >= Habits.bowAfter && Time.time - bowedAt < wait + 1f; if (prey.Believed.Value < 200) prey.Believed.Value++; m.doubt = bowed ? -1.6f : -0.6f; prey.Inspected.Value = false; nextInspect = Time.time + (bowed ? Habits.bowRest : Mathf.Lerp(28f, 15f, G.Pressure)); G.ServerCount("fooled"); FooledRpc(); agent.updateRotation = true; goal = Map.Ground(area + Fuzz(areaSize)); Set(Mood.Patrol); Go(goal);
        }
        float bowedAt = -99f;
        /// <summary>Where he stands and walks while he looks.</summary>
        void Pose(Exam x, float t)
        {
            var at = prey.transform.position; if (prey.Bowing.Value) bowedAt = Time.time; if (prey.HiddenIn != null) { Face(at, 160f); return; }
            if (x.form == Form.Around)
            {
                // Once around, no matter how long he takes. He looks at you all the way, you only hear him.
                float u = Mathf.Clamp01((t - 0.5f) / Mathf.Max(1f, wait - 0.9f)); turned = 360f * u; var want = at + Quaternion.Euler(0, turned, 0) * around * Habits.aroundAt; var step = Flat(want - transform.position); float most = 2.4f * Time.deltaTime; if (step.magnitude > most) step = step.normalized * most; agent.updateRotation = false; agent.Move(step); if (step.sqrMagnitude > 1e-7f) Face(transform.position + step, 260f); else Face(at, 160f); return;
            }
            if (x.form == Form.LookBack && t > wait * 0.42f)
            {
                if (!backStarted) { backStarted = true; if (WayBack(out awayTo)) { agent.updateRotation = true; Go(awayTo); } x.part = 1; Checking.Value = x; if (awayTo == default) awayTo = transform.position; } else if (x.part == 1 && (There(0.15f) || t > wait * 0.7f)) { Still(); x.part = 2; Checking.Value = x; } return;
            }
            // Close enough that his face fills the picture when he bends down.
            Face(at, 160f); if (x.form == Form.Measure) { var to = Flat(transform.position - at); float d = to.magnitude; if (d > 0.05f) agent.Move(to / d * Mathf.Clamp(Habits.measureAt - d, -1.1f * Time.deltaTime, 1.1f * Time.deltaTime)); }
        }

        /// <summary>The one he checks made a sound into the microphone. He comes closer and looks a little longer, never more than that.</summary>
        public void ServerLoud(PlayerAvatar p)
        {
            var x = Checking.Value; if (State.Value != Mood.Inspect || prey != p || x.heard >= Habits.shushes || Time.time < loudAfter) return; loudAfter = Time.time + 1.6f; float more = Mathf.Min(Habits.shushLonger, AirLeft(p) - 1f - (wait - Of(p).still)); if (more > 0) wait += more; x.heard++; x.length = wait; Checking.Value = x; ShushRpc();
        }
        [Rpc(SendTo.Everyone)] void ShushRpc() => Sfx.At("hush_shh", Head.position);

        /// <summary>A friend makes a noise while he looks at somebody. He goes there instead. Once in each visit.</summary>
        bool PulledBy(Vector3 at, float d)
        {
            if (pulledAway || prey == null || Map.Far(at, prey.transform.position) < 1.6f || d < 2.5f) return true; pulledAway = true; pulls_++; ClearInspected(); Of(prey).doubt = -0.3f; nextInspect = Time.time + 12f; prey = null; agent.updateRotation = true; area = Map.Ground(at + Fuzz(d * 0.08f)); areaSize = 4f; goal = area; Set(Mood.Check); Still(); Tell(Odd.Listen, 1, 2.4f, at + Vector3.up * 0.6f); PulledRpc(); Debug.Log("[MonsterSuit] a noise pulls him away"); return true;
        }
        [Rpc(SendTo.Everyone)] void PulledRpc() => Sfx.At("hush_notice", Head.position);
        [Rpc(SendTo.Everyone)] void FooledRpc() { snip = Random.Range(4, 7); Sfx.At("hush_snip", transform.position + Vector3.up * 1.3f + transform.right * 0.4f); }

        // ---------- what everybody sees ----------

        LineRenderer band; float pull, lean; int bandHeard;
        /// <summary>The bright yellow tape between his hands. It is the only bright thing about him.</summary>
        void Tape(bool on, Vector3 a, Vector3 b)
        {
            if (band == null)
            {
                if (!on) return; Material m = null; foreach (var r in skin) foreach (var q in r.sharedMaterials) if (q != null && q.name.StartsWith("HushTape")) m = q; var g = new GameObject("Tape"); g.transform.SetParent(transform, false); band = g.AddComponent<LineRenderer>(); band.sharedMaterial = m; band.widthMultiplier = 0.02f; band.positionCount = 9; band.alignment = LineAlignment.View; band.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; band.renderingLayerMask = Map.Outdoors; band.numCapVertices = 0;
            }
            if (band.enabled != on) band.enabled = on; if (!on) return; float sag = 0.02f + 0.05f * Mathf.Clamp01(1f - Vector3.Distance(a, b)); for (int i = 0; i < 9; i++) { float u = i / 8f; band.SetPosition(i, Vector3.Lerp(a, b, u) + Vector3.down * (sag * 4f * u * (1f - u))); }
        }

        /// <summary>His body during a check. Returns where he looks.</summary>
        Vector3? ShowCheck()
        {
            var x = Checking.Value; PlayerAvatar p = null; foreach (var q in PlayerAvatar.Players) if (q.NetworkObjectId == x.who) p = q; if (p == null || State.Value != Mood.Inspect) { EndShowCheck(); return null; }
            checking = true; float t = ExamTime, end = x.length; var eye = p.IsOwner && p.Eye != null ? p.Eye.position : p.transform.position + Vector3.up * 1.7f; bool inside = p.HiddenIn != null; puppet.headRate = 5f; puppet.neck = 95f; puppet.neckUp = 60f; float down = Ease(t, 0.15f, 1.1f) * (1f - Ease(t, end - 0.25f, end)); lean = Mathf.MoveTowards(lean, x.heard, Time.deltaTime * 2.2f); bool tape = false; Vector3 l = default, r = default; var q_ = transform.rotation;
            if (x.form == Form.Measure)
            {
                puppet.gait = Puppet.Gait.Stand; puppet.time = 0.25f; puppet.bow = (Habits.bendDown + 5f * lean) * down; puppet.squat = Habits.kneesDown * down; puppet.tilt = (x.who % 2 == 0 ? 1f : -1f) * 26f * Ease(t, end * 0.35f, end * 0.75f) * down;
                // One hand at your shoulder, the other pulls the tape across to the far side, then up to the top of the mask.
                if (t > 1.0f && t < end - 0.3f) { var side = q_ * Vector3.right; float o = Ease(t, 1f, 1.5f), w = Ease(t, 1.4f, Mathf.Max(2.1f, end * 0.55f)), up = Ease(t, end * 0.6f, end * 0.8f); var mid = p.transform.position + Vector3.up * 1.42f - q_ * Vector3.forward * 0.24f; l = mid - side * Mathf.Lerp(0.12f, 0.33f, o); r = Vector3.Lerp(mid - side * 0.2f, mid + side * 0.36f, w) + Vector3.up * (0.34f * up); puppet.left = l - q_ * Vector3.forward * 0.13f; puppet.right = r - q_ * Vector3.forward * 0.13f; puppet.leftFingers = puppet.rightFingers = q_ * new Vector3(0, 0.25f, 1f).normalized; puppet.leftPalm = side; puppet.rightPalm = -side; tape = t > 1.4f; int n = t > end * 0.6f ? 2 : t > 1.4f ? 1 : 0; if (n > bandHeard) { bandHeard = n; Sfx.At("hush_tape", r); } }
                else { puppet.left = puppet.right = null; }
            }
            else if (x.form == Form.Around) { puppet.gait = Puppet.Gait.None; puppet.time = 1f; puppet.bow = 16f * down; puppet.neck = 110f; }
            else if (x.part == 0) { puppet.gait = Puppet.Gait.Stand; puppet.time = 0.25f; puppet.bow = Habits.bendDown * 0.7f * down; puppet.squat = Habits.kneesDown * 0.6f * down; }
            else { puppet.gait = x.part == 2 ? Puppet.Gait.Stand : Puppet.Gait.None; puppet.time = x.part == 2 ? 0f : 1f; puppet.bow = 6f; puppet.neck = x.part == 2 ? 165f : 30f; puppet.headRate = 2.6f; Tape(false, l, r); return x.part == 2 ? eye : transform.position + transform.forward * 4f + Vector3.up * 1.7f; }
            Tape(tape, l, r); return inside ? eye + Vector3.up * 0.05f : eye;
        }
        bool checking; void EndShowCheck() { if (!checking) return; checking = false; bandHeard = 0; lean = 0; puppet.Plain(); Tape(false, default, default); }
    }
}
