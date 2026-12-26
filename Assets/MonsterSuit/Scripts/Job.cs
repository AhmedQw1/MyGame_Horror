using UnityEngine;

namespace MonsterSuit
{
    /// <summary>One spot where work is done: a valve, a switch, a machine. What it does is decided by its work order.</summary>
    public class Job : Interactable
    {
        public WorkOrder order; public int id; public Transform spot; public float reach = Range, bias;
        public override Vector3 Point => spot != null ? spot.position : transform.position;
        public override float Reach => reach;
        public override float Bias => bias;
        public override string Prompt(PlayerAvatar who) => order.IsSpawned && order.Active.Value && !order.Done.Value ? order.JobPrompt(id, who) : null;
        public override string Blocked(PlayerAvatar who) => order.JobBlocked(id, who);
        public override float HoldTime(PlayerAvatar who) => order.JobTime(id);
        public override bool KeepHeld => order.JobKeeps(id);
        public override float Progress => KeepHeld ? order.JobProgress(id) : -1f;
        public override void ServerUse(PlayerAvatar who) { if (who.Jobs.Value < 250) who.Jobs.Value++; order.JobUse(id, who); }
        public override void ServerHold(PlayerAvatar who, bool on) => order.JobHold(id, who, on);
    }
}
