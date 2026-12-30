using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The clock in the break room. Pushing a card in starts the shift, and the hands show how much of the night is left.</summary>
    public class TimeClock : Interactable
    {
        public Transform point, hour, minute; static GameDirector G => GameDirector.Instance;
        /// <summary>Who started the shift, and when somebody last tried to while a friend was still learning.</summary>
        public readonly NetworkVariable<ulong> By = new NetworkVariable<ulong>(ulong.MaxValue); public readonly NetworkVariable<double> Asked = new NetworkVariable<double>(-99);
        /// <summary>The first hold only told them who is not ready. The next one starts the shift anyway, so nobody can hold up the others.</summary>
        public bool Sure => G != null && G.Now - Asked.Value < 25;
        /// <summary>Friends who are still in the first lesson.</summary>
        public static string Learning(PlayerAvatar but) { string s = ""; foreach (var p in PlayerAvatar.Players) if (p != but && p.InPlay && p.Learning.Value) s += (s.Length > 0 ? ", " : "") + p.Called; return s; }
        public override Vector3 Point => point.position;
        public override string Prompt(PlayerAvatar who) { if (G == null || G.State.Value != Phase.Lobby) return null; string s = Learning(who); return s.Length == 0 ? "Clock in and start the shift" : (Sure ? "Start anyway. Still in the first lesson: " : "Clock in. Still in the first lesson: ") + s; }
        public override float HoldTime(PlayerAvatar who) => 1.4f;
        public override string Blocked(PlayerAvatar who) => GameDirector.Instance.SuitAllowed ? null : "Everybody has to come in first";
        public override void ServerUse(PlayerAvatar who)
        {
            if (Learning(who).Length > 0 && !Sure) { Asked.Value = G.Now; WaitRpc(); Debug.Log("[MonsterSuit] the clock waits, still in the lesson: " + Learning(who)); return; }
            By.Value = who.NetworkObjectId; StampRpc(); G.ServerClockIn();
        }
        [Unity.Netcode.Rpc(Unity.Netcode.SendTo.Everyone)] void WaitRpc() => Sfx.At("no", point.position);
        [Unity.Netcode.Rpc(Unity.Netcode.SendTo.Everyone)] void StampRpc() => Sfx.At("clock_in", point.position);
        void Update() { if (hour == null || GameDirector.Instance == null) return; float h = GameDirector.Instance.Hour; hour.localRotation = Quaternion.Euler(0, 0, h * 30f); minute.localRotation = Quaternion.Euler(0, 0, h * 360f); }
    }
}
