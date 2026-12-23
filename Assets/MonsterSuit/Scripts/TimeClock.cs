using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The clock in the break room. Pushing a card in starts the shift, and the hands show how much of the night is left.</summary>
    public class TimeClock : Interactable
    {
        public Transform point, hour, minute;
        public override Vector3 Point => point.position;
        public override string Prompt(PlayerAvatar who) => GameDirector.Instance != null && GameDirector.Instance.State.Value == Phase.Lobby ? "Clock in and start the shift" : null;
        public override float HoldTime(PlayerAvatar who) => 1.4f;
        public override string Blocked(PlayerAvatar who) => GameDirector.Instance.SuitAllowed ? null : "Everybody has to come in first";
        public override void ServerUse(PlayerAvatar who) { StampRpc(); GameDirector.Instance.ServerClockIn(); }
        [Unity.Netcode.Rpc(Unity.Netcode.SendTo.Everyone)] void StampRpc() => Sfx.At("clock_in", point.position);
        void Update() { if (hour == null || GameDirector.Instance == null) return; float h = GameDirector.Instance.Hour; hour.localRotation = Quaternion.Euler(0, 0, h * 30f); minute.localRotation = Quaternion.Euler(0, 0, h * 360f); }
    }
}
