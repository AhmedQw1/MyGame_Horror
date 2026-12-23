using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Anything a player can press Use on. The server always has the last word.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public abstract partial class Interactable : NetworkBehaviour
    {
        public static readonly List<Interactable> Everything = new List<Interactable>();
        public const float Range = 2.1f;

        protected virtual void OnEnable() => Everything.Add(this);
        protected virtual void OnDisable() => Everything.Remove(this);

        public abstract Vector3 Point { get; }
        /// <summary>Text shown to this player, or null when there is nothing to do here now.</summary>
        public abstract string Prompt(PlayerAvatar who);
        public abstract void ServerUse(PlayerAvatar who);

        /// <summary>A short reason why it does not work right now. The hint is shown, the key does nothing.</summary>
        public virtual string Blocked(PlayerAvatar who) => null;
        /// <summary>Work needs bare hands. Doors and hiding places do not.</summary>
        public virtual bool Bare => true;
        /// <summary>Seconds this player must hold the key. Zero means a single press.</summary>
        public virtual float HoldTime(PlayerAvatar who) => 0f;
        /// <summary>True for things that work only while the key stays down.</summary>
        public virtual bool KeepHeld => false;
        /// <summary>How far along a job is that keeps its progress, from 0 to 1. Below zero means it has none.</summary>
        public virtual float Progress => -1f;
        public virtual void ServerHold(PlayerAvatar who, bool on) { }
        /// <summary>How close you must be.</summary>
        public virtual float Reach => Range;
        /// <summary>Smaller wins when two things are close to each other.</summary>
        public virtual float Bias => 0f;
    }
}
