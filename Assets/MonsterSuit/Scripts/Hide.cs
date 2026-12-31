using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A place to disappear: inside a locker, or on a hook between the empty suits if you wear yours.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Hide : Interactable
    {
        public static readonly List<Hide> All = new List<Hide>();
        public bool hook; public Transform inside, outside, lid; float open, shownUntil;
        /// <summary>He opens it and looks in.</summary>
        public void ServerShown() => ShownRpc();
        [Rpc(SendTo.Everyone)] void ShownRpc() { shownUntil = Time.time + 1.6f; Sfx.At("locker_open", inside.position, 1f, 0.8f); }
        public readonly NetworkVariable<ulong> Who = new NetworkVariable<ulong>(ulong.MaxValue);
        protected override void OnEnable() { base.OnEnable(); All.Add(this); }
        protected override void OnDisable() { base.OnDisable(); All.Remove(this); }
        public override void OnNetworkSpawn() => Who.OnValueChanged += (_, w) => { open = 1f; Sfx.At(hook ? "hook" : w == ulong.MaxValue ? "locker_open" : "locker_shut", inside.position); };
        void Update() { if (lid == null) return; bool shown = Time.time < shownUntil || Who.Value != ulong.MaxValue && GameDirector.Instance != null && GameDirector.Instance.hush is Hush h && Inside is { } p && h.Examines(p); open = shown ? Mathf.MoveTowards(open < 0.5f ? open : 1f - open, 0.5f, Time.deltaTime * 0.8f) : Mathf.MoveTowards(open, 0f, Time.deltaTime * 1.6f); lid.localRotation = Quaternion.Euler(0, Mathf.Sin(open * Mathf.PI) * -95f, 0); }

        public PlayerAvatar Inside { get { if (Who.Value == ulong.MaxValue) return null; foreach (var p in PlayerAvatar.Players) if (p.NetworkObjectId == Who.Value) return p; return null; } }
        public override Vector3 Point => inside.position + Vector3.up * (hook ? 0.9f : 1.1f);
        public override bool Bare => false;
        public override float Bias => 0.3f;
        public override string Prompt(PlayerAvatar who) => who.HiddenIn == this ? (hook ? "Get off the hook" : "Get out") : Who.Value != ulong.MaxValue ? null : hook ? "Hang between the suits" : "Hide";
        public override string Blocked(PlayerAvatar who) => who.HiddenIn == this ? null : hook && !who.Suit.Value ? "Only with your suit on" : who.Big != null ? "Not with your hands full" : null;
        public override void ServerUse(PlayerAvatar who)
        {
            if (who.HiddenIn == this) { ServerOut(); return; }
            if (Who.Value != ulong.MaxValue || Blocked(who) != null) return; Who.Value = who.NetworkObjectId; who.ServerMove(inside.position, inside.eulerAngles.y); GameDirector.Instance.ServerNoise(Point, 4f); foreach (var m in Monster.All) if (m.IsSpawned) m.ServerWatchedHiding(who);
        }
        public virtual void ServerOut() { var p = Inside; Who.Value = ulong.MaxValue; if (p != null) p.ServerMove(outside.position, outside.eulerAngles.y); }
        public virtual void ServerClear() => Who.Value = ulong.MaxValue;
    }
}
