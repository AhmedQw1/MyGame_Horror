using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Employee of the month: five times the same man. Put his pictures straight in the order of the years, and something opens far below.</summary>
    public class PortraitQuest : SideQuest
    {
        public Transform[] pictures; public int[] years; public Transform cabinet, door; public GameObject secret; public readonly NetworkVariable<int> Straight = new NetworkVariable<int>(); float open; readonly float[] tilt = { 14, -17, 11, -13, 19 }; public override Vector3 Heart => cabinet.position;
        protected override void Update() { base.Update(); if (!IsSpawned) return; for (int i = 0; i < pictures.Length; i++) { bool on = (Straight.Value >> i & 1) != 0; pictures[i].localRotation = Quaternion.RotateTowards(pictures[i].localRotation, Quaternion.Euler(0, 0, on ? 0 : tilt[i]), Time.deltaTime * 60f); } open = Mathf.MoveTowards(open, Done.Value ? 1 : 0, Time.deltaTime * 0.5f); door.localRotation = Quaternion.Euler(0, -Mathf.SmoothStep(0, 116, open), 0); if (secret.activeSelf != Done.Value) secret.SetActive(Done.Value); }
        public override void Lines(List<Line> l) => l.Add(new Line("Employee of the month: straighten his five pictures, oldest year first", Done.Value)); public override void Places(List<Vector3> into) { }
        public override string JobPrompt(int id, PlayerAvatar who) => (Straight.Value >> id & 1) != 0 ? null : "Straighten the picture of " + years[id]; public override float JobTime(int id) => 0.5f; public override string JobBlocked(int id, PlayerAvatar who) => null;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if ((Straight.Value >> id & 1) != 0) return; bool early = false; for (int i = 0; i < years.Length; i++) if (years[i] < years[id] && (Straight.Value >> i & 1) == 0) early = true; if (early) { Straight.Value = 0; SoundRpc("no", pictures[id].position, 1f); G.ServerSay("All five hang crooked again. He was hired before that."); return; }
            Straight.Value |= 1 << id; SoundRpc("dial", pictures[id].position, 1f); if (Straight.Value == (1 << years.Length) - 1) { Solved(); SoundRpc("safe_open", cabinet.position, 1f); G.ServerSay("Far below you, a cabinet opens."); }
        }
    }
}
