using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Running water. Takes the dye off again.</summary>
    public class Sink : Interactable
    {
        public Transform tap; public override Vector3 Point => tap.position; public override string Prompt(PlayerAvatar who) => who.Stain.Value > 0 ? "Wash it off" : null; public override float HoldTime(PlayerAvatar who) => 2.2f; public override bool Bare => false;
        public override void ServerUse(PlayerAvatar who) { who.Stain.Value = 0; WashRpc(); GameDirector.Instance.ServerNoise(tap.position, 5f); } [Rpc(SendTo.Everyone)] void WashRpc() => Sfx.At("drain", tap.position, 0.7f, 1.3f);
    }
}
