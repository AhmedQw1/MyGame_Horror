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
            foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Free && p.Seat < 0 && p.transform.position.z < Free) p.ServerSafe();
            if (van.Mode.Value == Gear.Parked)
            {
                if (Cranked.Value >= 0 && G.Now - Cranked.Value > Crank) { van.ServerDoors(0); van.ServerLook(true, true, false); van.Mode.Value = Gear.Drive; G.ServerNoise(van.transform.position, 90f); }
                // A locked car door buys you some time. Not much.
                var h = Monster.Closest(van.transform.position); bool here = van.Riders > 0 && h != null && Vector3.Distance(h.transform.position, van.transform.position) < 4.2f; if (!here) { bang = 0.7f; bangs = 0; return; } bang -= dt; if (bang > 0) return; bang = 1.45f; van.BangRpc(h.transform.position); if (++bangs < 8 || Cranked.Value >= 0) return;
                PlayerAvatar who = null; float near = 99f; for (int i = 0; i < 4; i++) { var p = van.At(i); if (p == null) continue; float d = Vector3.Distance(p.transform.position, h.transform.position); if (d < near) { near = d; who = p; } } if (who == null) return; bangs = 3; van.ServerEmpty(who); h.ServerPull(who); return;
            }
            if (van.transform.position.z > Free) return; if (van.Mode.Value != Gear.Leave) { van.Mode.Value = Gear.Leave; for (int i = 0; i < 4; i++) van.At(i)?.ServerSafe(); }
        }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)] void CrankRpc(RpcParams from = default) { var who = van.At(Van.Driver); if (Cranked.Value >= 0 || who == null || who.OwnerClientId != from.Receive.SenderClientId || Rise <= 0.2f) return; Cranked.Value = G.Now; SoundRpc("van_crank", van.transform.position + van.transform.forward * 1.5f + Vector3.up, 1f); G.ServerNoise(van.transform.position, 90f); }

        public override void Lines(List<Line> l) { l.Add(new Line("Start the main line at the loading dock", Since.Value >= 0)); l.Add(new Line("Wait for the big door" + (Rise > 0 && Rise < 1 ? "  " + Mathf.RoundToInt(Rise * 100) + "%" : ""), Rise >= 0.5f)); var me = PlayerAvatar.Local; bool sits = me != null && me.Riding; l.Add(new Line("Get to the car", sits || Done.Value)); l.Add(new Line(sits && me.Seat != Van.Driver ? van.At(Van.Driver) == null ? "Somebody has to drive" : "Hold on" : "Drive", Done.Value)); }
        public override void Places(List<Vector3> into) => into.Add(Since.Value < 0 ? lever.position : Rise < 0.5f ? gate.position + new Vector3(0, 1.2f, -2f) : van.transform.position + Vector3.up * 1.4f);
        public override string JobPrompt(int id, PlayerAvatar who)
        {
            if (id == 0) return Since.Value < 0 ? "Start the main line" : null; if (Rise <= 0.2f || van.Mode.Value != Gear.Parked || who.Riding) return null;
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
