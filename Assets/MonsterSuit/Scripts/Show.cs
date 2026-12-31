using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Once a night the factory puts on a show. The empty suits sit down, Mr. Hush stands at the back and watches, and somebody has to be on stage.
    /// Go up in your suit, stay in your light, freeze when the music stops and bow at the end, and a torn stitch is mended. Or use the empty building.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Show : NetworkBehaviour
    {
        public enum Part : byte { Waiting, Call, On, End, Over }
        public static Show Me { get; private set; }
        /// <summary>One light for each player, and the round spot it makes on the floor.</summary>
        public Light[] lamps; public Transform[] rings; public Light[] wash; public Transform voice, back; public Transform[] seats; public ParticleSystem confetti; public Curtain curtain;
        /* these two come first, so that everybody knows them when the part changes */ public readonly NetworkVariable<bool> Cut = new NetworkVariable<bool>(), Stopped = new NetworkVariable<bool>(), Again = new NetworkVariable<bool>(), Good = new NetworkVariable<bool>(); public readonly NetworkVariable<Part> Now_ = new NetworkVariable<Part>(); public readonly NetworkVariable<double> Since = new NetworkVariable<double>(); public readonly NetworkVariable<byte> Slips = new NetworkVariable<byte>(), Seed = new NetworkVariable<byte>(), On = new NetworkVariable<byte>(), Limit = new NetworkVariable<byte>(3);
        public const float Call = 22f, Long = 75f, Bow = 69.5f, After = 9f; const float Hold = 3.4f, Wide = 1.75f;
        static GameDirector G => GameDirector.Instance; AudioSource organ, drum; readonly float[] outside = new float[4], frozenSlip = new float[4]; byte bowed, missing; bool retried; float wanted; int cue = -1; Vector3[] was = new Vector3[4]; ulong seatsBefore; float[] beam;

        void OnEnable() => Me = this; void OnDisable() { if (Me == this) Me = null; }
        public static bool Busy => Me != null && Me.IsSpawned && (Me.Now_.Value == Part.Call || Me.Now_.Value == Part.On);
        /// <summary>He has his place in the back row until the show is over.</summary>
        public static Transform Seat => Busy && !Me.Failed ? Me.back : null;
        bool Failed => Slips.Value >= Limit.Value;
        public float Time_ => (float)(G.Now - Since.Value);
        public bool Performs(PlayerAvatar p) => Now_.Value == Part.On && (On.Value >> p.Number.Value & 1) != 0;
        /// <summary>The last seconds, when a performer can bow.</summary>
        public static bool Bows(PlayerAvatar p) => Me != null && Me.IsSpawned && Me.Performs(p) && Me.Time_ > Bow;
        static bool Hunting { get { foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && m.Prey.Value != ulong.MaxValue && m.Angry) return true; return false; } }
        /// <summary>While you play, the suit does not run out of air. You are where you belong.</summary>
        public static bool Breathes(PlayerAvatar p) => Me != null && Me.IsSpawned && Me.Now_.Value == Part.On && Me.Performs(p) && !Me.Failed;

        public override void OnNetworkSpawn() { organ = Sfx.Endless(voice.gameObject, "organ", 0f, 52f); drum = Sfx.Endless(voice.gameObject, "drum", 0f, 40f); Now_.OnValueChanged += (_, p) => Turned(p); beam = new float[lamps.Length]; for (int i = 0; i < lamps.Length; i++) { beam[i] = lamps[i].intensity; lamps[i].enabled = false; rings[i].gameObject.SetActive(false); } foreach (var w in wash) w.enabled = false; }

        // ---------- the music ----------

        float Stop(int i) => 16f + i * 17f + (Seed.Value * (i + 3) * 7 % 50) / 10f;
        /// <summary>The music has stopped. Nobody moves.</summary>
        public bool Frozen(float t) { for (int i = 0; i < 3; i++) { float s = Stop(i); if (t >= s && t < s + Hold) return true; } return false; }
        float Into(float t) { for (int i = 0; i < 3; i++) { float s = Stop(i); if (t >= s && t < s + Hold) return t - s; } return -1; }
        /// <summary>The time without the pauses. The lights stand still when the music does.</summary>
        float Music(float t) { float m = t; for (int i = 0; i < 3; i++) m -= Mathf.Clamp(t - Stop(i), 0f, Hold); return m; }
        /// <summary>Where the light of a player is on the stage.</summary>
        public Vector3 Spot(int number, float t)
        {
            float m = Music(t), w = PlayerAvatar.Players.Count > 1 ? 0.25f : 0.2f, turn = number * 1.7f + Seed.Value * 0.37f, soft = Mathf.Clamp01(t / 6f); return new Vector3(Mathf.Sin(m * w + turn) * 6.3f * Mathf.Lerp(0.5f, 1f, soft), 1.004f, 43f + Mathf.Sin(m * 0.31f + turn * 2.1f) * 0.65f + (number % 2) * 0.35f);
        }

        // ---------- the server ----------

        /// <summary>Two orders of chance are done, or one if there are only two. Then the bell rings.</summary>
        public void ServerOrderDone(int current, int orders) { if (IsServer && Now_.Value == Part.Waiting && current == Mathf.Min(3, orders - 1) && current > 1) wanted = Time.time + 9f; }
        public void ServerStart() { if (!IsServer || Now_.Value != Part.Waiting) return; wanted = 0; Begin(); }
        void Set(Part p) { Since.Value = G.Now; Now_.Value = p; }
        void Begin()
        {
            Seed.Value = (byte)Random.Range(0, 200); Stopped.Value = Again.Value = false; Slips.Value = 0; On.Value = 0; bowed = 0; Limit.Value = (byte)(3 + (PlayerAvatar.Players.Count - 1) / 2); for (int i = 0; i < 4; i++) { outside[i] = 0; frozenSlip[i] = -1; } Set(Part.Call); var a = Audience.Instance; if (a != null) { seatsBefore = a.Seated.Value; a.ServerSeat(44, seatsBefore); a.Mood_.Value = 1; }
            int k = 0; foreach (var w in G.workers) if (w.Up.Value && k < seats.Length) w.ServerShow(seats[k++]); foreach (var m in Monster.All) if (m.IsSpawned && m.Away) m.ServerCome(back.position, 2f); G.ServerSay("SHOW|"); Intercom.Me?.ServerSay("Places, everybody! Places! Tonight on this stage, " + Cast() + "!");
        }
        static string Cast() { string s = ""; var l = PlayerAvatar.Players.FindAll(p => p.InPlay); for (int i = 0; i < l.Count; i++) s += (i == 0 ? "" : i == l.Count - 1 ? " and " : ", ") + l[i].Called; return s.Length > 0 ? s : "nobody"; }
        static bool OnStage(Vector3 p) => p.y > 0.6f && p.y < 2.5f && p.z > 40.9f && p.z < 48.6f && Mathf.Abs(p.x) < 11.8f;

        void Think()
        {
            if (G.State.Value != Phase.Night) { if (Now_.Value == Part.Call || Now_.Value == Part.On) Cut_(); wanted = 0; if (Now_.Value == Part.End && Time_ > After) Finish(); return; }
            if (Now_.Value == Part.Waiting) { if (wanted > 0 && Time.time > wanted && !Hunting && Intercom.Quiet(9f)) { wanted = 0; Begin(); } return; } float t = Time_;
            if (Now_.Value == Part.Call) { if (t > Call) Set(Part.On); return; } if (Now_.Value == Part.End) { if (t > After) Finish(); return; } if (Now_.Value != Part.On) return;
            if (Hunting) { Stop(); return; } // he has something better to do
            bool stop = Frozen(t); float into = Into(t); foreach (var p in PlayerAvatar.Players)
            {
                int n = p.Number.Value & 3; byte bit = (byte)(1 << n); bool here = p.InPlay && p.Suit.Value && OnStage(p.transform.position); if ((On.Value & bit) == 0) { if (here && t < 50f) { On.Value |= bit; outside[n] = -4f; } continue; } if (!p.InPlay || Failed) continue; var spot = Spot(n, t); var d = p.transform.position - spot; d.y = 0;
                if (stop) { if (into > 0.9f && into < Hold - 0.2f && frozenSlip[n] < t - Hold && (p.ServerSpeed > 0.5f || !here)) { frozenSlip[n] = t; Slip(p, "moved"); } outside[n] = Mathf.Min(outside[n], 0f); }
                else if (t < Bow) { if (d.magnitude > Wide || !here) outside[n] += Time.deltaTime; else outside[n] = Mathf.Max(0, outside[n] - Time.deltaTime * 2f); if (outside[n] > 2.6f) { outside[n] = -2.5f; Slip(p, here ? "light" : "left"); } } else if (here && p.Bowing.Value) bowed |= bit;
            }
            if (Failed) { Close(false); return; } if (t > Long) Close(On.Value != 0);
        }
        void Slip(PlayerAvatar p, string why) { Slips.Value++; SlipRpc(p.Number.Value, why); }

        /// <summary>He went after somebody, so there is no show without him. Nobody did anything wrong, and Merry tries it once more tonight.</summary>
        void Stop()
        {
            Good.Value = false; Stopped.Value = true; Again.Value = !retried; Set(Part.End); Debug.Log("[MonsterSuit] he stopped the show" + (Again.Value ? ", it comes once more" : "")); Intercom.Me?.ServerSay(Again.Value ? "Stop the music! Mr. Hush has left his place. We will try that again later." : "Stop the music! Mr. Hush has left his place again. No show tonight.");
        }
        /// <summary>The last job is done and the way out is open. Nobody failed, the show is simply over.</summary>
        void Cut_() { Good.Value = false; Cut.Value = true; Set(Part.End); }
        void Close(bool good)
        {
            bool failed = Failed && On.Value != 0; Good.Value = good; var a = Audience.Instance; missing = 0; foreach (var p in PlayerAvatar.Players) if ((On.Value >> p.Number.Value & 1) == 0) missing |= (byte)(1 << p.Number.Value); Set(Part.End);
            if (good) { foreach (var p in PlayerAvatar.Players) if ((On.Value >> p.Number.Value & 1) != 0 && p.InPlay && p.Stitches.Value > 0) p.Stitches.Value--; Intercom.Me?.ServerSay((bowed & On.Value) == On.Value ? "Bravo! Bravo! I would cry, but my eyes are new." : "Bravo! Nobody bowed, but who needs manners."); }
            else if (failed) { Intercom.Me?.ServerSay("Oh no. Oh no, no, no. Lights, please."); G.ServerRage(12f, voice.position); } else if (G.State.Value == Phase.Night && On.Value == 0) Intercom.Me?.ServerSay("And that was nobody! A brave show about nothing.");
            // He counts the ones who did not come. After that everything is as it was.
            if (!failed) foreach (var p in PlayerAvatar.Players) if (On.Value != 0 && (missing >> p.Number.Value & 1) != 0 && !p.Gone) { foreach (var m in Monster.All) if (m.IsSpawned && !m.Away) m.ServerArea(p.transform.position, 7f); break; }
        }
        void Finish() { if (Stopped.Value && Again.Value && G.State.Value == Phase.Night) { retried = true; Set(Part.Waiting); wanted = Time.time + 40f; } else Set(Part.Over); var a = Audience.Instance; if (a != null) { a.Mood_.Value = 0; } foreach (var w in G.workers) if (w.Up.Value) w.ServerShow(null); }

        // ---------- what everybody sees ----------

        [Rpc(SendTo.Everyone)] void SlipRpc(int number, string why)
        {
            Sfx.At("boo", voice.position + Vector3.back * 8f, 0.7f); var me = PlayerAvatar.Local; if (me == null || me.Number.Value != number) { Sfx.At("no", voice.position); return; } Sfx.Here("no", 0.8f); GameDirector.Tell(why == "moved" ? "You moved. They saw it." : why == "left" ? "You left the stage. They noticed." : "You lost your light.", 3f);
        }
        void Turned(Part p)
        {
            if (p == Part.Call) { Sfx.Here("chime"); if (curtain != null) curtain.open = 0f; } else if (p == Part.On) { Sfx.At("fanfare", voice.position); if (curtain != null) curtain.open = 1f; cue = -1; }
            else if (p == Part.End && Cut.Value) { if (G.State.Value == Phase.Escape) GameDirector.Tell("The show is over. The way out is open.", 5f); Sfx.At("speaker_off", voice.position); }
            else if (p == Part.End && Stopped.Value) { GameDirector.Tell(Again.Value ? "Mr. Hush stopped the show. It starts once more later tonight." : "Mr. Hush stopped the show.", 6f); Sfx.At("speaker_off", voice.position); Lamp.Scare(voice.position, 22f, 1.5f); }
            else if (p == Part.End) { if (Good.Value) { Sfx.At("applause", voice.position + Vector3.back * 9f, 1f, 1f, 60f); if (confetti != null) confetti.Play(); var me = PlayerAvatar.Local; if (me != null && (On.Value >> me.Number.Value & 1) != 0) GameDirector.Tell("A good show. One stitch is mended.", 6f); } else if (On.Value != 0) { if (PlayerAvatar.Local is { } who && (On.Value >> who.Number.Value & 1) != 0) GameDirector.Tell("The show failed. No stitch this time.", 5f); Sfx.At("speaker_off", voice.position); Sfx.At("boo", voice.position + Vector3.back * 8f); Lamp.Scare(voice.position, 22f, 2.5f); } if (Audience.Instance != null && !Good.Value && On.Value != 0) Audience.Instance.AlarmAll(4f); }
        }

        /// <summary>For the paper in your hand.</summary>
        public void Lines(List<Line> l)
        {
            var me = PlayerAvatar.Local; if (me == null) return; float t = Time_; if (Now_.Value == Part.Call) l.Add(new Line("The show starts in " + Mathf.Max(0, Mathf.CeilToInt(Call - t)) + " seconds, on the stage (16). A good show mends one stitch", false)); else if (Now_.Value == Part.On) { l.Add(new Line("The show on the stage (16)  " + Mathf.Max(0, Mathf.CeilToInt(Long - t)) + " seconds left", false)); if (Performs(me)) l.Add(new Line("Mistakes  " + Slips.Value + " of " + Limit.Value, false)); }
        }

        void Update()
        {
            if (!IsSpawned || G == null || !G.IsSpawned) return; if (IsServer && Time.deltaTime > 0) Think(); bool on = Now_.Value == Part.On; float t = Time_; bool stop = on && Frozen(t); Sfx.Fade(organ, on && !stop ? 1f : 0f); Sfx.Fade(drum, stop ? 0.5f : 0f); var me = PlayerAvatar.Local; var cam = Camera.main; bool near = cam != null && Vector3.Distance(cam.transform.position, voice.position) < 42f;
            for (int i = 0; i < lamps.Length; i++) { PlayerAvatar who = null; foreach (var p in PlayerAvatar.Players) if (p.Number.Value == i && p.InPlay) who = p; bool lit = on && near && who != null; if (lamps[i].enabled != lit) { lamps[i].enabled = lit; rings[i].gameObject.SetActive(lit); } if (!lit) continue; var at = Spot(i, t); rings[i].position = at; lamps[i].transform.rotation = Quaternion.LookRotation(at + Vector3.up * 0.3f - lamps[i].transform.position); lamps[i].intensity = beam[i] * (t > Bow ? 1.4f : 1f); }
            for (int i = 0; i < wash.Length; i++) { bool lit = on && near; if (wash[i].enabled != lit) wash[i].enabled = lit; if (lit) { float m = Music(t); wash[i].color = Color.HSVToRGB(Mathf.Repeat(m * 0.045f + i * 0.37f, 1f), 0.75f, 1f); } }
            if (!on || me == null) return; bool mine = Performs(me); int c = t > Bow ? 9 : stop ? 1 + Mathf.FloorToInt(Music(t)) % 2 + 2 : 0; if (c == cue) return; bool first = cue <= 0 || c == 9; cue = c; if (!mine) return; if (c == 9) GameDirector.Tell("Bow! Hold " + Keys.Show(Keys.Crouch) + ".", 4.5f); else if (c > 0 && first) GameDirector.Tell("The music stopped. Do not move.", 2.6f); else if (c == 0) GameDirector.Tell("Stay in your light.", 2f);
        }
    }
}
