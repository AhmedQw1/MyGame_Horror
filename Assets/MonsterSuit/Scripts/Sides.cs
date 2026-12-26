using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Something that runs next to the list of the night. Nobody has to do it.</summary>
    public abstract class SideQuest : WorkOrder
    {
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] public static readonly List<SideQuest> All = new List<SideQuest>(); void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        public override Turn When => Turn.Side; bool begun;
        /// <summary>They begin when the light comes on.</summary>
        protected virtual void Update() { if (!IsSpawned || !IsServer || begun || GameDirector.Instance == null || !G.IsSpawned || !G.Power.Value) return; begun = true; if (Active.Value) return; Active.Value = true; Begin(); }
        protected void Solved() { if (Done.Value) return; Done.Value = true; SoundRpc("found", Heart, 1f); }
    }
}
