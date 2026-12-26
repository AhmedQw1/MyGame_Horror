using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A thing that is alive for ten seconds. It hops after you, and then it is a thing again.</summary>
    public class Stroller : NetworkBehaviour
    {
        public Transform body; public readonly NetworkVariable<bool> Alive = new NetworkVariable<bool>(); UnityEngine.AI.NavMeshAgent agent; PlayerAvatar who; float until, hop; Vector3 home; Quaternion turned;
        void Awake() { agent = GetComponent<UnityEngine.AI.NavMeshAgent>(); agent.enabled = false; home = transform.position; turned = transform.rotation; }
        public void ServerGo(PlayerAvatar p, float seconds) { who = p; until = Time.time + seconds; agent.enabled = true; agent.Warp(Map.Ground(transform.position)); Alive.Value = true; }
        public void ServerStop() { if (!Alive.Value) return; Alive.Value = false; agent.enabled = false; }
        void Update()
        {
            if (!IsSpawned) return; if (IsServer) { if (Alive.Value) { if (who == null || who.Gone || Time.time > until) ServerStop(); else { float d = Vector3.Distance(transform.position, who.transform.position); agent.speed = Mathf.Clamp(d * 0.9f, 1.2f, 3f); agent.isStopped = d < 1.5f; if (!agent.isStopped) agent.SetDestination(who.transform.position); } } else if (Time.time > until + 40f && (transform.position - home).sqrMagnitude > 1f) { bool seen = false; foreach (var p in PlayerAvatar.Players) if (p.InPlay && (Vector3.Distance(p.transform.position, transform.position) < 16f || Vector3.Distance(p.transform.position, home) < 12f)) seen = true; if (!seen) GetComponent<Unity.Netcode.Components.NetworkTransform>().Teleport(home, turned, transform.localScale); else until = Time.time - 30f; } }
            if (Alive.Value || hop > 0) { float was = hop; hop += Time.deltaTime * 2.6f; if (Mathf.Floor(hop) > Mathf.Floor(was)) { Sfx.At("bonk", transform.position, 0.45f, 1.5f, 12f); if (!Alive.Value) hop = 0; } float k = hop % 1f; body.localPosition = Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.16f; body.localRotation = Quaternion.Euler(Mathf.Sin(k * Mathf.PI * 2) * 9f, 0, Mathf.Sin(hop * Mathf.PI) * 8f); }
        }
    }
}
