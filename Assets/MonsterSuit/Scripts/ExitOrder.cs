using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The last job: start the main line, wait for the big door, get to the car and drive. The car waits for nobody who is not in it.</summary>
    public class ExitOrder : WorkOrder
    {
        public Transform lever, gate; public Collider gateWall; public Light warning; public Van van; public const float Seconds = 38f, Lift = 2.95f, Crank = 3f, Free = -47f;
        public readonly NetworkVariable<double> Since = new NetworkVariable<double>(-1), Cranked = new NetworkVariable<double>(-1); AudioSource motor; float noise, bang; int bangs; bool asked;
        public float Rise => Since.Value < 0 ? 0f : Mathf.Clamp01((float)(G.Now - Since.Value) / Seconds);
        /// <summary>The car is out of the gate and on its way.</summary>
        public bool Leaving => van.IsSpawned && van.Mode.Value == Gear.Leave;
        public override Turn When => Turn.Last; public override Vector3 Heart => gate.position;
        /// <summary>Somebody turned the key. From now on nobody gets out again.</summary>
        public bool Started => Cranked.Value >= 0;
        public override bool Going => Leaving && van.transform.position.z > -112f;
        public override void OnNetworkSpawn() { motor = Sfx.Endless(gate.gameObject, "gate", 0f); }
        void Update()
        {
            if (!IsSpawned) return; float r = Rise; gate.localPosition = new Vector3(0, r * Lift + (r > 0 && r < 1 ? Mathf.Sin(Time.time * 23f) * 0.006f : 0), 0); gateWall.enabled = r * Lift < 1.05f; lever.localRotation = Quaternion.RotateTowards(lever.localRotation, Quaternion.Euler(Since.Value >= 0 ? -50 : 50, 0, 0), Time.deltaTime * 160f); Sfx.Fade(motor, r > 0 && r < 1 ? 1f : 0f);
            warning.enabled = r > 0 && (Options.Now.calmLights || Mathf.Repeat(Time.time, 1.1f) < 0.6f); if (r <= 0) return; var me = PlayerAvatar.Local;
            if (me != null && me.Seat == Van.Driver && Cranked.Value < 0 && !asked && Mathf.Abs(me.Pedals.y) > 0.4f) { asked = true; CrankRpc(); } if (Cranked.Value < 0 && (me == null || me.Seat != Van.Driver)) asked = false;
            if (!IsServer) return; noise -= Time.deltaTime; if (noise <= 0 && r < 1) { noise = 4f; G.ServerNoise(gate.position + Vector3.forward * 2f, 60f); } Car(Time.deltaTime);
        }

        void Car(float dt)
        {
            // On foot only counts when the car is gone. Before that it is the way out.
            if (Leaving) foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Free && p.Seat < 0 && p.transform.position.z < Free) p.ServerSafe();
            if (Cranked.Value >= 0 && van.Riders == 0 && van.Mode.Value != Gear.Leave) { ParkAgain(); return; }
            if (van.Mode.Value == Gear.Parked)
            {
                if (Cranked.Value >= 0 && G.Now - Cranked.Value > Crank) { van.ServerDoors(0); van.ServerLook(true, true, false); van.Mode.Value = Gear.Drive; G.ServerNoise(van.transform.position, 90f); }
                // A locked car door buys you some time. Not much.
                var h = Monster.Closest(van.transform.position); bool here = van.Riders > 0 && h != null && Vector3.Distance(h.transform.position, van.transform.position) < 4.2f; if (!here) { bang = 0.7f; bangs = 0; return; } bang -= dt; if (bang > 0) return; bang = 1.45f; van.BangRpc(h.transform.position); if (++bangs < 8 || Cranked.Value >= 0) return;
                PlayerAvatar who = null; float near = 99f; for (int i = 0; i < 4; i++) { var p = van.At(i); if (p == null) continue; float d = Vector3.Distance(p.transform.position, h.transform.position); if (d < near) { near = d; who = p; } } if (who == null) return; bangs = 3; van.ServerEmpty(who); h.ServerPull(who); return;
            }
            if (van.transform.position.z > Free) return; if (van.Mode.Value != Gear.Leave) { van.Mode.Value = Gear.Leave; for (int i = 0; i < 4; i++) van.At(i)?.ServerSafe(); }
        }
        /// <summary>The only one in the car lost the line. It stands in its place again, and somebody else can take the wheel.</summary>
        void ParkAgain()
        {
            Cranked.Value = -1; bangs = 0; van.ServerTake(); van.Mode.Value = Gear.Parked; van.ServerDoors(0); van.ServerLook(false, false, false); var at = Arrival.Turned; van.ServerPlace(at, 180, 0); Debug.Log("[MonsterSuit] nobody is in the car any more, it is parked again");
            foreach (var p in PlayerAvatar.Players) { var d = p.transform.position - at; d.y = 0; if (p.State.Value == Fate.Free && p.HiddenIn == null && Mathf.Abs(d.x) < 1.5f && Mathf.Abs(d.z) < 3f) p.ServerMove(Map.Ground(at + new Vector3(3f, 0, d.z)), 270); }
        }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)] void CrankRpc(RpcParams from = default) { var who = van.At(Van.Driver); if (Cranked.Value >= 0 || who == null || who.OwnerClientId != from.Receive.SenderClientId || Rise <= 0.2f) return; Cranked.Value = G.Now; SoundRpc("van_crank", van.transform.position + van.transform.forward * 1.5f + Vector3.up, 1f); G.ServerNoise(van.transform.position, 90f); }

        public override string Task => "Pull the lever at the big door, hide while it opens, get to the car and drive out of the gate.";
        /// <summary>Everybody who still has to get to the car.</summary>
        static string Missing(PlayerAvatar me) { string s = ""; foreach (var p in PlayerAvatar.Players) if (p != me && p.InPlay && !p.Riding) s += (s.Length > 0 ? ", " : "") + p.Called; return s; }
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use), miss = Missing(me); bool parked = van.Mode.Value == Gear.Parked; if (miss.Length > 0 && parked) s.note = "Not in the car yet: " + miss;
            if (me.Riding) { if (Started) { s.Do(me.Seat == Van.Driver ? "Drive out of the gate" : "Hold on", me.Seat == Van.Driver ? Keys.Show(Keys.Move) + ": gas, brake and steering." : "The car drives out of the gate.", "car", me.Seat == Van.Driver ? "drives" : "sits in the car").In("Yard"); return; }
                if (me.Seat == Van.Driver) s.Do("Start the engine", "Hold " + Keys.Show(Keys.Move, 1) + ". Whoever is not in the car stays here.", "car", "starts the car"); else if (van.At(Van.Driver) == null) s.Do("Somebody has to drive", "The wheel is free. " + use + " gets you out again, then take the front left door.", "car", "sits in the car"); else s.Do("Wait for the driver", "The car starts when the driver steps on the gas.", "car", "sits in the car"); s.In("Yard"); return; }
            if (!parked) { s.Do("Run out of the gate", Leaving ? "The car has left without you. On foot you are out as soon as you are past the gate." : "The car is leaving. Follow it out of the gate.", "door", "runs to the gate").In("Yard"); return; }
            if (Since.Value < 0) { s.Do("Pull the big lever next to the door", "Hold " + use + ". The big door then opens slowly and very loudly, and he comes.", "lever", "goes to the lever").In("Dock"); return; }
            if (Rise < 0.5f) { s.Do("Hide until the big door is open", "Stand still in your suit or get into a locker. Your car is right behind the door.", "door", "hides").In("Dock"); s.live = "(" + Mathf.RoundToInt(Rise * 200) + "%)"; return; }
            s.Do("Get into the car", "Out through the big door. Hold " + use + " at a car door.", "car", "runs to the car").In("Yard");
        }
        public override void Lines(List<Line> l) { l.Add(new Line("Pull the big lever at the loading dock", Since.Value >= 0)); l.Add(new Line("Hide while the big door opens", Rise >= 0.5f)); var me = PlayerAvatar.Local; bool sits = me != null && me.Riding, late = !sits && van.Mode.Value != Gear.Parked; l.Add(new Line(late ? "Run out of the gate" : "Get into the car", sits || Done.Value || late && me != null && me.State.Value == Fate.Safe)); l.Add(new Line(late ? "Be outside before 6 AM" : sits && me.Seat != Van.Driver ? van.At(Van.Driver) == null ? "Somebody has to drive" : "Hold on" : "Drive out of the gate before 6 AM", Done.Value)); }
        public override void Places(List<Vector3> into) => into.Add(van.Mode.Value != Gear.Parked ? new Vector3(Road.Gate.x, 1.4f, PlayerAvatar.Local != null && PlayerAvatar.Local.transform.position.z < Road.Gate.z + 1.5f ? Free - 2f : Road.Gate.z) : Since.Value < 0 ? lever.position : Rise < 0.5f ? gate.position + new Vector3(0, 1.2f, -2f) : van.transform.position + Vector3.up * 1.4f);
        public override string JobPrompt(int id, PlayerAvatar who)
        {
            if (id == 0) return Since.Value < 0 ? "Pull the lever: open the big door" : null; if (Rise <= 0.2f || van.Mode.Value != Gear.Parked || who.Riding) return null;
            return id == 1 ? van.At(0) == null ? "Take the wheel" : null : id == 2 ? van.At(1) == null ? "Get in" : null : van.At(2) == null || van.At(3) == null ? "Get in" : null;
        }
        public override float JobTime(int id) => id == 0 ? 2f : 0.35f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id == 0) { Since.Value = G.Now; SoundRpc("main_line", lever.position, 1f); G.ServerRage(Seconds + 60f, gate.position + Vector3.forward * 6f); return; }
            int seat = id < 3 ? id - 1 : van.At(2) == null ? 2 : 3; if (van.At(seat) != null) return; SoundRpc("van_open", who.Chest, 0.8f); who.ServerDropAll(); van.ServerSeat(who, seat);
        }
    }
}
