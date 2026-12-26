using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A lever, a barrel and four kilos of confetti. It has no use at all.</summary>
    public class Cannon : Interactable
    {
        public ParticleSystem blast; public Transform barrel; public readonly NetworkVariable<bool> Empty = new NetworkVariable<bool>(); float again, kick; Vector3 at; void Awake() => at = barrel.localPosition;
        public override Vector3 Point => transform.position; public override string Prompt(PlayerAvatar who) => "Pull the lever"; public override string Blocked(PlayerAvatar who) => Empty.Value ? "It is thinking about it" : null; public override bool Bare => false;
        public override void ServerUse(PlayerAvatar who) { if (Empty.Value) return; Empty.Value = true; again = Time.time + 30f; BoomRpc(); GameDirector.Instance.ServerNoise(transform.position, 34f); who.ShoveRpc((who.transform.position - transform.position).normalized * 2.6f, false); }
        [Rpc(SendTo.Everyone)] void BoomRpc() { kick = 1f; blast.Play(); Sfx.At("bonk", transform.position, 1f, 0.5f, 60f); Sfx.At("fanfare", transform.position, 1f, 1f, 60f); }
        void Update() { if (IsSpawned && IsServer && Empty.Value && Time.time > again) Empty.Value = false; if (kick > 0) { kick = Mathf.Max(0, kick - Time.deltaTime * 1.6f); barrel.localPosition = at - barrel.localRotation * Vector3.forward * (0.3f * kick); } }
    }
}
