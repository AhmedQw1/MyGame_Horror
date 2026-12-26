using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A door that opens away from whoever pushes it. Run into it and it bangs open, and everyone hears that.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Door : Interactable
    {
        public static readonly List<Door> All = new List<Door>();
        public Transform hinge; public Collider panel;
        /// <summary>0 shut, 1 or -1 open to that side.</summary>
        public readonly NetworkVariable<sbyte> Side = new NetworkVariable<sbyte>();
        public readonly NetworkVariable<bool> Locked = new NetworkVariable<bool>();
        float angle, pace = 200f, guessUntil; sbyte guess;

        protected override void OnEnable() { base.OnEnable(); All.Add(this); }
        protected override void OnDisable() { base.OnDisable(); All.Remove(this); }
        public bool Shut => Side.Value == 0;
        /// <summary>What you see: the server's answer, or for the short moment until it arrives what it will most likely be.</summary>
        sbyte Seen => Time.time < guessUntil ? guess : Side.Value; public bool Closed => Seen == 0;
        /// <summary>Shut, and no longer moving: nobody sees past it.</summary>
        public bool Tight => Closed && angle == 0f && !StayOpen; [System.NonSerialized] public bool StayOpen;
        /// <summary>On your own computer the door moves at once. The server still decides, and if it says no, the door swings back.</summary>
        public void Guess(PlayerAvatar who, bool run = false) { if (IsServer || Locked.Value) return; guess = Closed ? Away(who.transform.position) : (sbyte)0; guessUntil = Time.time + 0.6f; pace = run ? 520f : 170f; }
        public override void OnNetworkSpawn() { Side.OnValueChanged += (_, __) => guessUntil = 0; angle = Side.Value * 96f; hinge.localRotation = Quaternion.Euler(0, angle, 0); }

        void Update()
        {
            if (!IsSpawned) return; float want = Seen * 96f; if (Mathf.Approximately(angle, want)) { panel.enabled = Closed; if (shiver > 0) { shiver = Closed ? Mathf.MoveTowards(shiver, 0, Time.deltaTime * 1.4f) : 0; hinge.localRotation = Quaternion.Euler(0, angle + Mathf.Sin(Time.time * 41f) * shiver * 0.8f, 0); } return; }
            angle = Mathf.MoveTowards(angle, want, pace * Time.deltaTime); hinge.localRotation = Quaternion.Euler(0, angle, 0); panel.enabled = false;
            if (Mathf.Approximately(angle, 0) && want == 0) Sfx.At("door_shut", Point);
        }

        /// <summary>Something leans against the other side. The door trembles in its frame.</summary>
        public void Listen() => shiver = 1f; float shiver; public bool Trembles => shiver > 0;

        sbyte Away(Vector3 from) => (sbyte)(Vector3.Dot(transform.forward, transform.position - from) > 0 ? -1 : 1);
        public override Vector3 Point => transform.position + Vector3.up * 1.15f;
        public override bool Bare => false;
        public override string Blocked(PlayerAvatar who) => Locked.Value ? "Locked" : null;
        public override float Bias => 0.25f;
        public override string Prompt(PlayerAvatar who) => Closed ? "Open" : "Close";
        public override void ServerUse(PlayerAvatar who) { if (Shut) ServerOpen(who.transform.position, 0); else { Side.Value = 0; MoveRpc(0); GameDirector.Instance.ServerNoise(Point, 3f); } }

        /// <summary>How: 0 by hand, 1 running into it, 2 broken open by him.</summary>
        public void ServerOpen(Vector3 from, byte how)
        {
            if (!Shut || Locked.Value) return; Side.Value = Away(from); MoveRpc(how); if (how < 2) foreach (var m in Monster.All) m.ServerDoor(Point); if (how == 1) GameDirector.Instance.ServerNoise(Point, 15f); else if (how == 0) GameDirector.Instance.ServerNoise(Point, 3f);
        }
        [Rpc(SendTo.Everyone)] void MoveRpc(byte how) { pace = how == 0 ? 170f : how == 1 ? 520f : 760f; Sfx.At(how == 0 ? "door_open" : "door_bang", Point, how == 2 ? 1f : 0.85f); }
        [Rpc(SendTo.Everyone)] public void PoundRpc() => Sfx.At("door_pound", Point);
    }
}
