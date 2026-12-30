using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The way to the job: sit and wait, the film shot, the road, the yard, out of the car, and then you are in.</summary>
    public enum Trip : byte { Wait, Intro, Road, Yard, Out, Done }

    /// <summary>
    /// How every night begins. The crew sits in its car, somebody gets the wheel by chance, and everything from the forest to the door that falls shut
    /// behind you happens in one map, so nothing has to load in between. The server decides when it goes on.
    /// </summary>
    [DefaultExecutionOrder(-30)]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Arrival : WorkOrder
    {
        public static Arrival Instance { get; private set; }
        /// <summary>For another night right after this one, and for tests: start in the break room.</summary>
        public static bool Skip;
        public Van van; public Door door; public Puppet stranger; public Transform[] gear, back, inside; public Transform clip; public Texture2D contract; public Vector3 entry;
        public const float From = 14f, Near = 868f, IntroSeconds = 9.3f, FigureAt = 436f, DoorWait = 20f; /// <summary>Where the car stands during the night, with its nose to the gate.</summary>
        public static readonly Vector3 Turned = new Vector3(-9f, 0, -29.2f);

        public readonly NetworkVariable<Trip> Stage = new NetworkVariable<Trip>();
        /// <summary>Who took a suit, one bit each.</summary>
        public readonly NetworkVariable<byte> Geared = new NetworkVariable<byte>();
        public readonly NetworkVariable<bool> Read = new NetworkVariable<bool>();

        /// <summary>Seconds since this part began, on this computer.</summary>
        public float Seconds => Time.time - since;
        /// <summary>How black the screen has to be.</summary>
        public float Dark { get; private set; } = 1f;
        public float PaperUntil { get; set; }
        /// <summary>True while you hold the job in your hands, and for a moment after you put it back. Otherwise the same press of the key would take it down again.</summary>
        public bool Reading => PaperUntil > Time.time || Time.time < PaperShut + 0.25f; public float PaperShut { get; set; } = -9f;
        /// <summary>What the paper says, in plain words.</summary>
        [TextArea] public string words;
        /// <summary>How long the host has held the key to skip the drive, from 0 to 1.</summary>
        public float SkipPart { get; private set; }
        public bool Riding => Stage.Value < Trip.Out;
        public bool Over => Stage.Value == Trip.Done;
        /// <summary>The radio, and what people read out loud: who says it, what, and for how long.</summary>
        public static event Action<string, string, float> Talk;

        float since, fadeAt = -9f, timer, firstIn, inDoor, seen = -1; int line; bool gone, turnedVan; AudioSource forest, radio;

        static readonly (float at, string text)[] lines =
        {
            (70, "Lantern, come in. Tonight it is Hollow & Sons, an old costume factory."),
            (175, "Inside you get work orders. Finish all of them. Then the big door lets you out."),
            (290, "You are not alone in there. The foreman still walks around. Mr. Hush. Do not let him catch you."),
            (515, "Say again? No. Nobody lives out there."),
            (610, "Be back at the car before six in the morning. All of you. The last crew never signed out."),
            (725, "He takes people. He does not take costumes. When he looks at you, wear your suit and stand still."),
            (825, "That is the place. The suits are in the back. And if he ever..."),
        };

        public override Turn When => Turn.Side;
        void Awake() => Instance = this;
        public override void OnDestroy() { base.OnDestroy(); if (Instance == this) Instance = null; }
        public override void OnNetworkSpawn()
        {
            since = Time.time; Stage.OnValueChanged += (_, now) => { since = Time.time; timer = 0; if (now == Trip.Out) foreach (var g in gear) Sfx.At("cloth", g.position, 0.4f); Bodies(); }; Geared.OnValueChanged += (_, __) => Bodies(); forest = Sfx.Endless(gameObject, "night_forest", 0f, 0f); radio = Sfx.Endless(van.gameObject, "radio", 0f, 5f);
            if (!IsServer) return; if (!Skip) return; Skip = false; Stage.Value = Trip.Done; Geared.Value = 15; Read.Value = true; door.Locked.Value = true;
        }
        /// <summary>What everybody has to know, for a crew that skipped the drive.</summary>
        static readonly string[] brief = { "Lantern, listen. Finish all work orders in there, and be back at the car before six.", "Do not let Mr. Hush catch you. When he looks at you, wear your suit and stand still.", "Take your suits from the back of the car and read the job." };
        int told; float tellAt = -1;
        /// <summary>The radio on your belt. It works everywhere.</summary>
        public static void Radio(string text, float seconds) { Sfx.Here("radio_talk", 0.5f); Talk?.Invoke("Radio", text, seconds); }
        static void Bodies() { foreach (var p in PlayerAvatar.Players) p.Refresh(); }

        public bool Has(PlayerAvatar p) => (Geared.Value >> p.Number.Value & 1) != 0;
        /// <summary>Who joins while the others are already in the yard gets out of the car like everybody else.</summary>
        public Transform SpotFor(int number) => IsSpawned && Stage.Value == Trip.Out ? van.exits[Mathf.Clamp(number, 0, 3)] : null;

        void Update()
        {
            if (!IsSpawned || Time.deltaTime <= 0) return; if (IsServer) Server(Time.deltaTime); Everyone(Time.deltaTime);
        }

        // ---------- the server ----------

        void Go(Trip next) { Stage.Value = next; Debug.Log("[MonsterSuit] arrival: " + next); }
        void Server(float dt)
        {
            timer += dt; var s = Stage.Value; var all = PlayerAvatar.Players; var me = PlayerAvatar.Local;
            if (s < Trip.Out) foreach (var p in all) if (van.IsSpawned && van.SeatOf(p) < 0) van.ServerSeat(p);
            if (s == Trip.Wait)
            {
                if (timer < 0.1f || van.Mode.Value != Gear.Parked) return; if (all.Count == 0 || me == null) { timer = 0.1f; return; } if (timer < (all.Count > 1 ? 3.5f : 1.2f)) return;
                van.ServerShuffle(); van.ServerLook(true, true, true); van.ServerDoors(0); var at = Road.At(From, Road.Lane, out var turn); van.ServerPlace(at, turn.eulerAngles.y, 11f); van.Mode.Value = Gear.Glide; Go(Trip.Intro);
            }
            else if (s == Trip.Intro) { if (timer > IntroSeconds) { van.ServerLook(true, true, false); van.Mode.Value = Gear.Drive; Go(Trip.Road); } }
            else if (s == Trip.Road)
            {
                SkipPart = me != null && me.Skipping ? SkipPart + dt / 1.1f : 0; if (SkipPart >= 1f && fadeAt < 0) { SkipPart = 0; FadeRpc(); Invoke(nameof(Jump), 0.55f); }
                if (van.Along > Near) { van.Mode.Value = Gear.Park; Go(Trip.Yard); }
            }
            else if (s == Trip.Yard)
            {
                if (van.transform.position.z < -31f || !van.Stopped) { if (timer > 45f) { timer = 0; van.ServerTake(); van.ServerPlace(Van.Spot, 0, 0); van.Mode.Value = Gear.Parked; } else if (van.transform.position.z >= -31f) firstIn = Time.time; return; }
                if (Time.time - firstIn < 0.9f) return; if (van.Running) { van.ServerLook(true, false, true); van.Mode.Value = Gear.Parked; timer = 0; SoundRpc("handbrake", van.transform.position + Vector3.up, 1f); return; } if (timer < 1.7f) return;
                van.ServerDoors(15); van.ServerEmpty(); van.ServerTake(); Active.Value = true; firstIn = 0; Go(Trip.Out);
            }
            else if (s == Trip.Out)
            {
                int need = 0, have = 0, inn = 0; bool clear = true; foreach (var p in all) { need++; if (Has(p)) have++; var q = p.transform.position; if (Inside(q)) inn++; if (Mathf.Abs(q.z + 21f) < 0.95f) clear = false; } if (have > 0 && firstIn == 0) firstIn = Time.time;
                // The path through the forest leads in too, and there is no way back over the bank. Without this, somebody who took it alone and without a suit stood in the factory for good.
                if (door.Locked.Value && inn == need && need > 0) { Geared.Value = 15; Read.Value = true; Active.Value = false; Done.Value = true; Go(Trip.Done); return; }
                if (door.Locked.Value) { if (Read.Value && (have == need || have > 0 && Time.time - firstIn > 45f)) { door.Locked.Value = false; door.ServerOpen(entry + Vector3.back, 0); timer = 0; } return; }
                if (door.Shut) door.ServerOpen(entry + Vector3.back, 0); if (inn == 0) { timer = 0; return; } if (inn < need && timer > 60f) { int k = 0; foreach (var p in all) if (!Inside(p.transform.position)) p.ServerMove(inside[k++ % inside.Length].position, 0); timer = 50f; }
                // Everybody is in, but somebody stands where the door has to close. They get a fair while, and then a push.
                inDoor = inn == need && !clear ? inDoor + dt : 0; if (inDoor > DoorWait) { inDoor = DoorWait - 5f; foreach (var p in all) if (Mathf.Abs(p.transform.position.z + 21f) < 0.95f) { Debug.Log("[MonsterSuit] " + p.Called + " stood in the staff door and is moved in"); p.ServerMove(inside[p.Number.Value % inside.Length].position, 0); } }
                if (inn < need || !clear) return; Geared.Value = 15; door.Side.Value = 0; door.Locked.Value = true; SlamRpc(); Active.Value = false; Done.Value = true; Go(Trip.Done);
            }
            else if (!turnedVan && van.IsSpawned && G.State.Value != Phase.Lobby) { turnedVan = true; ServerTurn(); }
        }
        /// <summary>Past the yard, in the building or on the grounds behind it. The hidden path does not count yet.</summary>
        public static bool Inside(Vector3 p) { var r = Map.At(p); return r != null && r.name != "Yard"; }
        void Jump() { if (Stage.Value != Trip.Road) return; var at = Road.At(Near - 22f, Road.Lane, out var turn); van.ServerPlace(at, turn.eulerAngles.y, 9f); van.Mode.Value = Gear.Park; Go(Trip.Yard); }
        /// <summary>While everybody is inside, somebody turns the car around.</summary>
        void ServerTurn() { van.ServerTake(); van.Mode.Value = Gear.Parked; van.ServerDoors(0); van.ServerLook(false, false, false); van.ServerPlace(Turned, 180, 0); }
        [Rpc(SendTo.Everyone)] void FadeRpc() => fadeAt = Time.time;
        [Rpc(SendTo.Everyone)] void SlamRpc() { Sfx.At("door_bang", door.Point); Sfx.At("locker_shut", door.Point, 1f, 0.7f); if (PlayerAvatar.Local != null) PlayerAvatar.Local.Jolt(0.8f); }

        // ---------- everyone ----------

        void Everyone(float dt)
        {
            var s = Stage.Value; float t = Seconds; float dark = s == Trip.Wait ? 1f - (t - 0.4f) / 1.2f : s == Trip.Intro ? Mathf.Max(1f - t / 0.8f, (t - IntroSeconds + 0.5f) / 0.4f) : s == Trip.Road ? 1f - t / 0.7f : 0f; if (fadeAt > 0) { float f = Time.time - fadeAt; dark = Mathf.Max(dark, f < 0.75f ? f / 0.45f : 1f - (f - 0.75f) / 0.7f); if (f > 3f) fadeAt = -9f; } Dark = Mathf.Clamp01(dark);
            var me = PlayerAvatar.Local; var last = G != null ? G.last as ExitOrder : null; bool open = s < Trip.Done; if (me != null && !open && last != null) { var p = me.transform.position; open = p.z < -21.15f || me.Riding || me.State.Value == Fate.Safe || Sight.Out; } OpenAir.Show(open);
            float wind = !open ? 0 : s < Trip.Out ? Mathf.Lerp(0.9f, 0.45f, Mathf.InverseLerp(Road.District - 60, Road.District + 60, van.Along)) : 0.45f; Sfx.Fade(forest, me != null && me.Riding ? wind * 0.6f : wind); Sfx.Fade(radio, s == Trip.Road || s == Trip.Wait ? 0.35f : 0f);
            for (int i = 0; i < gear.Length; i++) { bool there = (Geared.Value >> i & 1) == 0 && !Over; if (gear[i].gameObject.activeSelf != there) gear[i].gameObject.SetActive(there); if (!there) continue; var q = back[i]; gear[i].SetPositionAndRotation(q.position, q.rotation); }
            // The radio follows the road and not the clock. Whoever drives slowly hears everything in the right place.
            if (s == Trip.Road) { int now = line; while (now < lines.Length && van.Along > lines[now].at) now++; if (now > line) { Say("Radio", lines[now - 1].text, now == lines.Length ? 4.5f : 6.5f); line = now; if (now == lines.Length) Invoke(nameof(Cut), 3.6f); } }
            // Whoever skipped the drive hears the short version in the yard.
            if (s == Trip.Out && line < 5 && told < brief.Length && t > 1.2f && Time.time > tellAt && !Reading) { Radio(brief[told], 6.5f); told++; tellAt = Time.time + 7.2f; }
            Figure(s, last);
        }
        void Say(string who, string text, float seconds) { Sfx.At("radio_talk", van.transform.TransformPoint(0, 1.3f, 2f), 1f, 1f, 9f); Talk?.Invoke(who, text, seconds); }
        void Cut() => Sfx.At("radio_static", van.transform.TransformPoint(0, 1.3f, 2f));

        /// <summary>Somebody stands beside the road. When the lights come back, nobody does.</summary>
        void Figure(Trip s, ExitOrder last)
        {
            var body = stranger.gameObject; float left = FigureAt - van.Along; bool leaving = last != null && van.Mode.Value == Gear.Leave;
            if (s == Trip.Road && !gone && left < 95f && left > 20f) { if (!body.activeSelf) { body.SetActive(true); stranger.Hold("idle-subtle", 0.25f); } stranger.watch = van.transform.position + Vector3.up * 1.6f; if (left < 34f) { gone = true; van.DarkUntil = Time.time + 0.85f; Sfx.At("radio_static", van.transform.TransformPoint(0, 1.3f, 2f)); Sfx.Here("hush_breath", 0.5f, 0.8f); } }
            else if (gone && s == Trip.Road && Time.time > van.DarkUntil - 0.45f || s != Trip.Road && !leaving) { if (body.activeSelf) body.SetActive(false); }
            else if (leaving && !body.activeSelf && (G.hush == null || Vector3.Distance(G.hush.transform.position, Road.Gate) > 22f)) { body.SetActive(true); body.transform.SetPositionAndRotation(Road.Gate + new Vector3(0.4f, 0, 1.5f), Quaternion.Euler(0, 180, 0)); stranger.Hold("idle-subtle", 0.3f); stranger.watch = null; }
        }

        /// <summary>The camera of the film shot, and of the last look at the car. False while you look through your own eyes.</summary>
        public bool Film(out Vector3 at, out Quaternion turn, out float view)
        {
            at = default; turn = Quaternion.identity; view = 40; if (Stage.Value != Trip.Intro) return false; float t = Seconds;
            if (t < 4.7f) { at = Road.At(From + 45f, -4.7f, out _) + Vector3.up * 0.6f; turn = Quaternion.LookRotation(van.transform.position + Vector3.up * 1.1f - at); view = 40; return true; }
            float s = van.Along; at = Road.At(s - 12.5f - (t - 4.7f) * 0.9f, -0.6f, out _) + Vector3.up * (4.1f + (t - 4.7f) * 0.35f); turn = Quaternion.LookRotation(Road.At(s + 15f, 0.8f, out _) + Vector3.up * 1.6f - at); view = 48; return true;
        }

        // ---------- in the yard ----------

        public override void Lines(List<Line> l)
        {
            int n = PlayerAvatar.Players.Count, have = 0; foreach (var p in PlayerAvatar.Players) if (Has(p)) have++; l.Add(new Line("Take your suit from the back of the car" + (n > 1 ? "  " + have + " of " + n : ""), have >= n)); l.Add(new Line("Read the job on the back door of the car", Read.Value)); l.Add(new Line("Go in through the staff door", Done.Value));
        }
        public override string Task => "Take a suit, read the job, and go in through the staff door.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); s.In("Yard"); if (!Has(me)) { s.Do("Take your suit from the back of the car", "Hold " + use + " at the open back doors.", "suit", "takes a suit"); return; } if (!Read.Value) { s.Do("Read the job on the back door of the car", "Look at the paper and press " + use + ".", "letter", "reads the job"); return; }
            string wait = ""; foreach (var p in PlayerAvatar.Players) if (!Has(p)) wait += (wait.Length > 0 ? ", " : "") + p.Called; if (door.Locked.Value && wait.Length > 0) s.note = "No suit yet: " + wait; s.Do("Go in through the staff door", "It is on the left side of the building, with a lamp over it.", "staffdoor", "goes to the staff door");
        }
        public override void Places(List<Vector3> into) { var me = PlayerAvatar.Local; if (me == null) return; if (!Has(me)) into.Add(van.transform.TransformPoint(0, 1.2f, -2.4f)); else if (!Read.Value) into.Add(clip.position); else into.Add(door.Point); }
        public override string JobPrompt(int id, PlayerAvatar who) => Stage.Value != Trip.Out ? null : id == 0 ? Has(who) ? null : "Take your suit and tools" : Read.Value ? "Read the job again" : "Read the job";
        public override float JobTime(int id) => id == 0 ? 0.7f : 0f;
        public override void JobUse(int id, PlayerAvatar who) { if (id == 0) { Geared.Value |= (byte)(1 << who.Number.Value); SoundRpc("pick_big", who.Chest, 1f); } else { Read.Value = true; PaperRpc(who.NetworkObjectId); } }
        [Rpc(SendTo.Everyone)] void PaperRpc(ulong who) { var me = PlayerAvatar.Local; if (me != null && me.NetworkObjectId == who) { if (!Reading) { PaperUntil = Time.time + 90f; Sfx.Here("paper"); } return; } foreach (var p in PlayerAvatar.Players) if (p.NetworkObjectId == who) { Sfx.At("paper", p.Chest); Talk?.Invoke(p.Called, "Finish the orders, be out before six. Signed by... there is no name.", 6f); } }
    }
}
