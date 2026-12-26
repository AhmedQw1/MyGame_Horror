using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Switch it on and it makes popcorn. It has no plan for stopping.</summary>
    public class Popcorn : Interactable
    {
        public ParticleSystem pops; public Transform heap; public readonly NetworkVariable<double> Since = new NetworkVariable<double>(-1); float next; public const float Full = 110f; float Part => Since.Value < 0 ? 0 : Mathf.Clamp01((float)(GameDirector.Instance.Now - Since.Value) / Full);
        public override Vector3 Point => transform.position; public override string Prompt(PlayerAvatar who) => Since.Value < 0 ? "Make popcorn" : "Switch it off"; public override string Blocked(PlayerAvatar who) => !GameDirector.Instance.Power.Value ? "It needs power" : Since.Value >= 0 ? "The switch came off" : null; public override bool Bare => false;
        public override void ServerUse(PlayerAvatar who) { if (Since.Value >= 0) return; Since.Value = GameDirector.Instance.Now; GameDirector.Instance.ServerNoise(transform.position, 6f); }
        void Update() { if (!IsSpawned || GameDirector.Instance == null) return; float p = Part; bool on = p > 0 && p < 1; if (pops.isEmitting != on) { if (on) pops.Play(); else pops.Stop(); } if (heap.gameObject.activeSelf != p > 0) heap.gameObject.SetActive(p > 0); if (p > 0) { float s = Mathf.Pow(p, 0.45f); heap.localScale = new Vector3(s, Mathf.Pow(p, 0.7f), s); } if (on && Time.time > next) { next = Time.time + Random.Range(0.09f, 0.5f); Sfx.At("pop", transform.position, 0.22f, Random.Range(1.5f, 2.1f), 13f); } }
    }
}
