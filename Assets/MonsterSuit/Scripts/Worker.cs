using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>An empty suit that still goes to work. It does not touch you. But if it sees a person without a suit, it screams for the foreman.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Worker : NetworkBehaviour
    {
        public static readonly List<Worker> All = new List<Worker>();
        public Puppet[] suits;
        public readonly NetworkVariable<bool> Up = new NetworkVariable<bool>();
        public readonly NetworkVariable<byte> Kind = new NetworkVariable<byte>();
        /// <summary>0 walking, 1 at a machine, 2 staring, 3 screaming.</summary>
        public readonly NetworkVariable<byte> Doing = new NetworkVariable<byte>();
        public readonly NetworkVariable<ulong> Seen = new NetworkVariable<ulong>(ulong.MaxValue);
        NavMeshAgent agent; Transform station; float busy, notice, stare, quiet, stride; PlayerAvatar who; Vector3 lastPos; AudioSource rustle; byte shown = 255;
        GameDirector G => GameDirector.Instance;
        public Puppet Body => suits[Kind.Value % suits.Length];

        void Awake() => agent = GetComponent<NavMeshAgent>();
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);
        public override void OnNetworkSpawn() { agent.enabled = false; rustle = Sfx.Endless(gameObject, "worker", 0f, 9f); Up.OnValueChanged += (_, __) => Dress(); Kind.OnValueChanged += (_, __) => Dress(); Dress(); }
        void Dress() { for (int i = 0; i < suits.Length; i++) suits[i].gameObject.SetActive(Up.Value && i == Kind.Value % suits.Length); shown = 255; }

        public void ServerRise(Vector3 at, byte kind)
        {
            Kind.Value = kind; var g = Map.Ground(at); transform.position = g; GetComponent<NetworkTransform>().Teleport(g, Quaternion.Euler(0, Random.value * 360, 0), transform.localScale); agent.enabled = true; agent.Warp(g); Up.Value = true; Doing.Value = 0; station = null; busy = Random.Range(0f, 2f);
        }
        public void ServerFall() { agent.enabled = false; Up.Value = false; Doing.Value = 0; }

        void Update()
        {
            if (!IsSpawned || !Up.Value) return; if (IsServer && Time.deltaTime > 0) Think(Time.deltaTime); Show();
        }

        void Think(float dt)
        {
            quiet -= dt; PlayerAvatar see = null; float near = 99f;
            foreach (var p in PlayerAvatar.Players)
            {
                if (p.Gone || p.Suit.Value || p.HiddenIn != null || Time.time < p.SafeUntil) continue; float d = Map.Far(p.transform.position, transform.position); float range = p.Crouched.Value ? 6f : p.Torch.Value ? 15f : 11f; if (d > range || d > near) continue;
                var eyes = transform.position + Vector3.up * 1.65f; var to = p.Chest - eyes; to.y = 0; if (d > 1.3f && Vector3.Angle(transform.forward, to) > 58f || !Map.Clear(eyes, p.Chest)) continue; near = d; see = p;
            }
            if (Doing.Value == 3) { agent.isStopped = true; if (who != null) Face(who.transform.position, 260f); stare -= dt; if (stare > 0) return; Doing.Value = 2; stare = 6f; return; }
            if (see != null) { notice += dt * Mathf.Lerp(2.4f, 0.5f, near / 13f); who = see; Seen.Value = see.NetworkObjectId; } else notice = Mathf.Max(0, notice - dt * 0.4f);
            if (notice > 0.35f && Doing.Value < 2) { Doing.Value = 2; stare = 1.5f; }
            if (notice >= 1f && quiet <= 0 && who != null && G.MayScream) { notice = 0; quiet = Mathf.Lerp(30f, 15f, G.Pressure); Doing.Value = 3; stare = 2.6f; ScreamRpc(); G.ServerAlarm(who.transform.position, who); return; }
            if (Doing.Value == 2)
            {
                // It stands and looks, then takes a few slow steps after you. The body has no hurry.
                if (see != null) { stare = 3f; Face(see.transform.position, 120f); agent.isStopped = near < 2.6f; agent.speed = 1.1f; if (!agent.isStopped) agent.SetDestination(see.transform.position); } else { agent.isStopped = true; stare -= dt; if (stare <= 0) { Doing.Value = 0; Seen.Value = ulong.MaxValue; agent.isStopped = false; station = null; } } return;
            }
            Work(dt);
        }

        void Work(float dt)
        {
            agent.speed = 1.25f; if (Doing.Value == 1) { if (station != null) transform.rotation = Quaternion.RotateTowards(transform.rotation, station.rotation, 140f * dt); busy -= dt; if (busy > 0) return; Doing.Value = 0; station = null; }
            Doors(); if (station == null) { busy -= dt; if (busy > 0) return; station = G.FreeStation(this); if (station == null) { busy = 2f; return; } agent.isStopped = false; agent.SetDestination(station.position); return; }
            if (agent.pathPending || agent.remainingDistance > 0.45f) return; Doing.Value = 1; busy = Random.Range(9f, 24f);
        }
        public Transform Station => station;
        void Face(Vector3 at, float speed) { var to = at - transform.position; to.y = 0; if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), speed * Time.deltaTime); }
        void Doors() { foreach (var d in Door.All) if (d.Shut && Vector3.Distance(d.transform.position, transform.position) < 1.25f && Vector3.Dot((d.transform.position - transform.position).normalized, transform.forward) > 0.3f) d.ServerOpen(transform.position, 0); }

        /// <summary>A noise close by: it stops and turns its head.</summary>
        public void ServerHear(Vector3 at, float range) { if (!Up.Value || Doing.Value > 1 || Map.Far(at, transform.position) > range * 0.7f || !IsServer) return; Doing.Value = 2; stare = 2.4f; var to = at - transform.position; to.y = 0; if (to.sqrMagnitude > 0.1f) turnTo = at; }
        Vector3 turnTo;

        [Rpc(SendTo.Everyone)] void ScreamRpc() { Sfx.At("worker_scream", transform.position + Vector3.up * 1.6f); Body.Act("zombie-yell", 1f, 2.4f); }

        void Show()
        {
            var body = Body; if (IsServer && Doing.Value == 2 && Seen.Value == ulong.MaxValue && turnTo != Vector3.zero) Face(turnTo, 90f); if (shown != Doing.Value) { shown = Doing.Value; if (shown == 1) body.Hold(NetworkObjectId % 3 == 0 ? "sitting-writing" : NetworkObjectId % 3 == 1 ? "fixing-kneeling" : "interact", 0.8f); else if (shown == 2) body.Hold("idle-subtle", 0.15f); else body.Release(); if (shown == 1) body.Hold("interact", 0.7f); }
            body.walk = "zombie-walk"; body.walkPace = 0.9f; body.idle = "zombie-idle"; PlayerAvatar p = null; if (Doing.Value >= 2) foreach (var q in PlayerAvatar.Players) if (q.NetworkObjectId == Seen.Value) p = q; body.watch = p != null ? p.Chest + Vector3.up * 0.3f : null; Sfx.Fade(rustle, Doing.Value == 1 ? 1f : 0.35f);
            var step = transform.position - lastPos; step.y = 0; lastPos = transform.position; if (step.magnitude > 1f) return; stride += step.magnitude; if (stride > 0.8f) { stride = 0; Sfx.At("step_suit", transform.position + Vector3.up * 0.1f, 0.6f, 0.85f); }
        }
    }
}
