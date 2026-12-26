using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The machine in the foyer. It sells five things, and nobody needs one of them.</summary>
    public class Vending : Interactable
    {
        public Item[] stock; public Transform slot; public Light lit; public readonly NetworkVariable<byte> Sold = new NetworkVariable<byte>(); float again; byte[] order; static readonly string[] thanks = { "", "", "", "You bought one shoe. The other one is sold separately.", "You bought a can. The label says maybe.", "You bought used air. Mostly clean.", "You bought a clockwork hen. It has no switch." };
        public override Vector3 Point => transform.position; public override string Prompt(PlayerAvatar who) => "Push a button"; public override string Blocked(PlayerAvatar who) => GameDirector.Instance.Power.Value ? null : "It needs power"; public override bool Bare => false; public override float Reach => 2.3f;
        public override void ServerUse(PlayerAvatar who)
        {
            if (Time.time < again) return; again = Time.time + 2f; SoundRpc(); if (Sold.Value >= stock.Length) { who.ServerTell("Sold out. Thank you for your trust."); return; } if (order == null) { order = new byte[stock.Length]; for (byte i = 0; i < order.Length; i++) order[i] = i; for (int i = order.Length - 1; i > 0; i--) { int k = Random.Range(0, i + 1); (order[i], order[k]) = (order[k], order[i]); } } var it = stock[order[Sold.Value]]; Sold.Value++; StartCoroutine(Drop(it, who));
        }
        System.Collections.IEnumerator Drop(Item it, PlayerAvatar who) { yield return new WaitForSeconds(0.9f); it.ServerDrop(slot.position); GameDirector.Instance.ServerNoise(slot.position, 7f); if (who != null && who.IsSpawned) who.ServerTell(it.variant < thanks.Length && thanks[it.variant].Length > 0 ? thanks[it.variant] : "You bought " + it.title + "."); }
        [Rpc(SendTo.Everyone)] void SoundRpc() => Sfx.At("vend", transform.position); void Update() { if (lit != null && GameDirector.Instance != null) lit.enabled = GameDirector.Instance.Power.Value; }
    }
}
