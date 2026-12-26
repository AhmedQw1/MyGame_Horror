using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>Suit 13, sewn a minute ago. It does not know where it belongs. Take it by the hand and it comes along, but it does not run.</summary>
    public class Understudy : Interactable
    {
        public SewOrder order; public Puppet puppet; public Transform mark;
        /// <summary>0 not there, 1 waits, 2 holds somebody's hand, 3 bows, 4 stands on its mark.</summary>
        public readonly NetworkVariable<byte> Doing = new NetworkVariable<byte>(); public readonly NetworkVariable<ulong> Leader = new NetworkVariable<ulong>(ulong.MaxValue);
        NavMeshAgent agent; float since; byte shown = 255; static GameDirector G => GameDirector.Instance;
        void Awake() => agent = GetComponent<NavMeshAgent>();
        public override void OnNetworkSpawn() { agent.enabled = false; Show(); }
        public PlayerAvatar Led { get { foreach (var p in PlayerAvatar.Players) if (p.NetworkObjectId == Leader.Value) return p; return null; } }
        /// <summary>Does this player hold its hand?</summary>
        public static bool With(PlayerAvatar p) { foreach (var i in Everything) if (i is Understudy u && u.Doing.Value == 2 && u.Leader.Value == p.NetworkObjectId) return true; return false; }

        public void ServerRise(Vector3 at) { var g = Map.Ground(at); GetComponent<NetworkTransform>().Teleport(g, Quaternion.Euler(0, 180, 0), transform.localScale); transform.position = g; agent.enabled = true; agent.Warp(g); Doing.Value = 1; }
        void Update()
        {
            if (!IsSpawned) return; Show(); if (!IsServer || Doing.Value == 0 || Time.deltaTime <= 0) return; since += Time.deltaTime;
            if (Doing.Value == 3) { transform.rotation = Quaternion.RotateTowards(transform.rotation, mark.rotation, 160f * Time.deltaTime); if (since < 4f) return; Doing.Value = 4; order.ServerBowed(); return; } if (Doing.Value != 2) return;
            var p = Led; float d = p != null ? Map.Far(p.transform.position, transform.position) : 99f; if (p == null || p.Gone || p.HiddenIn != null || d > 7.5f || p.ServerSpeed > 4.1f) { ServerLet(); return; }
            foreach (var q in Door.All) if (q.Shut && Vector3.Distance(q.transform.position, transform.position) < 1.25f) q.ServerOpen(transform.position, 0);
            if (Vector3.Distance(transform.position, mark.position) < 1.7f) { agent.isStopped = true; agent.enabled = false; Leader.Value = ulong.MaxValue; since = 0; Doing.Value = 3; BowRpc(); G.ServerNoise(transform.position, 14f); return; }
            bool close = Vector3.Distance(p.transform.position, mark.position) < 1.6f; agent.speed = Mathf.Clamp(d * 1.5f, 1.2f, 3.3f); agent.isStopped = d < 1.25f && !close; if (!agent.isStopped) agent.SetDestination(close ? mark.position : p.transform.position);
        }
        void ServerLet() { Leader.Value = ulong.MaxValue; Doing.Value = 1; if (agent.enabled) agent.isStopped = true; LetRpc(); }
        [Rpc(SendTo.Everyone)] void LetRpc() => Sfx.At("cloth", transform.position + Vector3.up);
        [Rpc(SendTo.Everyone)] void BowRpc() { puppet.Act("pick-up", 0.55f, 3.6f); Sfx.At("applause", mark.position + Vector3.back * 7f, 0.8f); }

        void Show()
        {
            byte d = Doing.Value; if (puppet.gameObject.activeSelf != d > 0) puppet.gameObject.SetActive(d > 0); if (d == 0) return; PlayerAvatar near = d == 2 ? Led : null; if (near == null && d != 3) { float best = 7f; foreach (var p in PlayerAvatar.Players) { if (!p.InPlay) continue; float q = Vector3.Distance(p.transform.position, transform.position); if (q < best) { best = q; near = p; } } } puppet.watch = near != null ? near.transform.position + Vector3.up * 1.6f : null;
            if (shown != d) { shown = d; puppet.idle = "idle-subtle"; puppet.walk = "walk-stealth"; puppet.walkPace = 1.1f; puppet.runFrom = 9f; if (d == 2) Sfx.At("cloth", transform.position + Vector3.up, 0.7f); }
        }
        public override Vector3 Point => transform.position + Vector3.up * 1.05f; public override float Bias => 0.4f;
        public override string Prompt(PlayerAvatar who) => Doing.Value == 1 ? "Take its hand" : Doing.Value == 2 && Leader.Value == who.NetworkObjectId ? "Let go of its hand" : null;
        public override string Blocked(PlayerAvatar who) => Doing.Value == 1 && who.Load != null ? "Your hands are full" : null;
        public override float HoldTime(PlayerAvatar who) => Doing.Value == 1 ? 0.6f : 0f;
        public override void ServerUse(PlayerAvatar who) { if (Doing.Value == 2) { if (Leader.Value == who.NetworkObjectId) ServerLet(); return; } if (Doing.Value != 1) return; Leader.Value = who.NetworkObjectId; since = 0; Doing.Value = 2; }
    }
}
