using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>
    /// One suit does not want to scream or to work. It wants to dance, behind the last one in the group. When somebody looks, it stands still and pretends.
    /// It never touches anybody. Walk up to it and it falls into pieces of confetti.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Dancer : NetworkBehaviour
    {
        public static Dancer Me { get; private set; }
        public Puppet puppet; public Dance dance; public ParticleSystem pop;
        /// <summary>0 not there, 1 dancing, 2 caught looking.</summary>
        public readonly NetworkVariable<byte> Doing = new NetworkVariable<byte>(); public readonly NetworkVariable<byte> Style = new NetworkVariable<byte>(); public readonly NetworkVariable<bool> Low = new NetworkVariable<bool>();
        NavMeshAgent agent; NetworkTransform net; float next, tick, left, seen, stride; PlayerAvatar who; Vector3 last; static GameDirector G => GameDirector.Instance;
        void Awake() { agent = GetComponent<NavMeshAgent>(); net = GetComponent<NetworkTransform>(); } void OnEnable() => Me = this; void OnDisable() { if (Me == this) Me = null; }
        public override void OnNetworkSpawn() { agent.enabled = false; puppet.gameObject.SetActive(Doing.Value != 0); Doing.OnValueChanged += (a, b) => { puppet.gameObject.SetActive(b != 0); if (b == 0 && a != 0) { pop.transform.position = last + Vector3.up; pop.Play(); Sfx.At("pop", last + Vector3.up); } }; next = Time.time + Random.Range(100f, 200f); }

        void Update()
        {
            if (!IsSpawned || G == null || !G.IsSpawned) return; if (IsServer && Time.deltaTime > 0) Think(Time.deltaTime); if (Doing.Value == 0) return; last = transform.position; bool on = Doing.Value == 1; dance.style = Style.Value; dance.still = !on; dance.power = on ? 1f : dance.power; puppet.time = on ? 1f : 0f; puppet.crouch = Low.Value; puppet.walk = "strafe-left"; puppet.walkPace = 1.2f; puppet.watch = null;
        }

        void Think(float dt)
        {
            if (Doing.Value == 0) { if (Time.time < next) return; next = Time.time + 8f; if (!Intercom.Quiet(20f) || Show.Busy) return; Appear(); return; }
            left -= dt; if (left <= 0 || who == null || who.Gone || who.HiddenIn != null || !Intercom.Quiet(14f)) { if (Doing.Value == 2 && left > -12f && who != null && !who.Gone) { } else { Leave(); return; } }
            tick -= dt; if (tick > 0) return; tick = 0.12f; bool watched = Watched(out var close); if (close != null) { close.ServerTell("It is only a suit. It was a very good dancer."); Leave(); return; } if (watched) { seen = 0.7f; if (Doing.Value != 2) { Doing.Value = 2; agent.isStopped = true; agent.velocity = Vector3.zero; } return; } seen -= 0.12f; if (seen > 0) return; if (Doing.Value != 1) Doing.Value = 1;
            // Behind the back of the one it likes, always a few steps away.
            float d = Map.Far(transform.position, who.transform.position); Low.Value = who.Crouched.Value; agent.isStopped = d < 3.4f; agent.speed = Mathf.Clamp(who.ServerSpeed + 0.6f, 1.2f, 4f); if (!agent.isStopped) agent.SetDestination(who.transform.position); var to = who.transform.position - transform.position; to.y = 0; if (to.sqrMagnitude > 0.1f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), 40f);
        }

        void Appear()
        {
            PlayerAvatar pick = null; float lonely = -1f; foreach (var p in PlayerAvatar.Players) { if (p.Gone || p.HiddenIn != null || OpenAir.At(p.transform.position)) continue; float d = 6f; foreach (var q in PlayerAvatar.Players) if (q != p && !q.Gone) d = Mathf.Min(d, Map.Far(p.transform.position, q.transform.position)); d += Random.value * 3f; if (d > lonely) { lonely = d; pick = p; } } if (pick == null) return;
            for (int i = 0; i < 10; i++)
            {
                var dir = Quaternion.Euler(0, Random.Range(-55f, 55f), 0) * -pick.transform.forward; var at = Map.Ground(pick.transform.position + dir * Random.Range(4.5f, 7f)); if (Mathf.Abs(at.y - pick.transform.position.y) > 0.6f || Map.Far(at, pick.transform.position) > 10f) continue; transform.position = at; if (Watched(out _)) continue; who = pick; Style.Value = (byte)Random.Range(0, 3); agent.enabled = true; agent.Warp(at); net.Teleport(at, Quaternion.LookRotation(-dir), transform.localScale); left = Random.Range(28f, 45f); seen = 0; Doing.Value = 1; Debug.Log("[MonsterSuit] the dancer behind " + pick.Called); return;
            }
        }
        void Leave() { Doing.Value = 0; agent.enabled = false; next = Time.time + Random.Range(150f, 300f); who = null; }
        /// <summary>For tests and rare nights.</summary>
        public void ServerNow() => next = 0;

        bool Watched(out PlayerAvatar close)
        {
            close = null; foreach (var p in PlayerAvatar.Players) { if (!p.InPlay) continue; var eyes = p.transform.position + Vector3.up * (p.Crouched.Value ? 0.9f : 1.62f); var look = Quaternion.Euler(p.Pitch.Value, p.transform.eulerAngles.y, 0) * Vector3.forward; var to = transform.position + Vector3.up * 1.1f - eyes; float d = to.magnitude; if (d > 26f || Vector3.Angle(look, to) > 58f) continue; if (!Map.Clear(eyes, transform.position + Vector3.up * 1.4f) && !Map.Clear(eyes, transform.position + Vector3.up * 0.7f)) continue; if (d < 1.7f) close = p; return true; } return false;
        }
    }
}
