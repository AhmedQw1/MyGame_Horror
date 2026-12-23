using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>A display figure made of paper and glue. It never moves while anyone looks at it.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Dummy : Interactable
    {
        public static readonly List<Dummy> All = new List<Dummy>();
        /// <summary>stand, reach, twist, bow, cover, step, grab.</summary>
        public GameObject[] poses; public GameObject pin;
        public PinOrder order;
        public readonly NetworkVariable<bool> Pin = new NetworkVariable<bool>(), Awake_ = new NetworkVariable<bool>();
        public readonly NetworkVariable<byte> Pose = new NetworkVariable<byte>();
        public readonly NetworkVariable<Vector3> Spot = new NetworkVariable<Vector3>(); public readonly NetworkVariable<float> Yaw = new NetworkVariable<float>();
        Vector3 home; float homeYaw, wait, ready; NavMeshPath path; byte homePose; int shown = -1; bool set;

        void Awake() => path = new NavMeshPath();
        protected override void OnEnable() { base.OnEnable(); All.Add(this); }
        protected override void OnDisable() { base.OnDisable(); All.Remove(this); }
        public override void OnNetworkSpawn()
        {
            home = transform.position; homeYaw = transform.eulerAngles.y; if (IsServer) { homePose = Pose.Value = (byte)Random.Range(0, 6); Spot.Value = home; Yaw.Value = homeYaw; } Spot.OnValueChanged += (a, b) => { if (set && (a - b).sqrMagnitude < 9f) Sfx.At("dummy", b + Vector3.up, 0.8f); }; set = true;
        }

        void Update()
        {
            if (!IsSpawned) return; if (shown != Pose.Value) { shown = Pose.Value; for (int i = 0; i < poses.Length; i++) poses[i].SetActive(i == shown); } transform.SetPositionAndRotation(Spot.Value, Quaternion.Euler(0, Yaw.Value, 0)); if (pin.activeSelf != Pin.Value) pin.SetActive(Pin.Value); if (IsServer) Think(Time.deltaTime);
        }

        public void ServerWake() { Awake_.Value = true; wait = Random.Range(3f, 9f); }
        public void ServerSleep() => Awake_.Value = false;

        /// <summary>Someone's eyes are on it. Being almost seen counts as seen.</summary>
        bool Watched()
        {
            foreach (var p in PlayerAvatar.Players)
            {
                if (!p.InPlay) continue; var eyes = p.transform.position + Vector3.up * (p.Crouched.Value ? 0.9f : 1.62f); var look = Quaternion.Euler(p.Pitch.Value, p.transform.eulerAngles.y, 0) * Vector3.forward; var to = transform.position + Vector3.up * 1.1f - eyes; float d = to.magnitude; if (d > 24f) continue; if (Vector3.Angle(look, to) > 62f && d > 0.7f) continue;
                if (Map.Clear(eyes, transform.position + Vector3.up * 1.5f) || Map.Clear(eyes, transform.position + Vector3.up * 0.7f) || Map.Clear(eyes, transform.position + Vector3.up * 1.1f + transform.right * 0.35f) || Map.Clear(eyes, transform.position + Vector3.up * 1.1f - transform.right * 0.35f)) return true;
            }
            return false;
        }

        void Think(float dt)
        {
            wait -= dt; if (wait > 0) return; wait = 0.15f; if (Watched()) { ready = Mathf.Max(ready, 0.35f); return; } ready -= 0.15f; if (ready > 0) return;
            if (!Awake_.Value) { if (Random.value < 0.0025f && G.State.Value == Phase.Night) { Pose.Value = (byte)Random.Range(0, 6); Yaw.Value += Random.Range(-60f, 60f); } return; }
            PlayerAvatar who = null; float near = 10f; foreach (var p in PlayerAvatar.Players) { if (p.Gone || p.Suit.Value || p.HiddenIn != null || Time.time < p.SafeUntil) continue; float d = Map.Far(p.transform.position, transform.position); if (d < near) { near = d; who = p; } }
            if (who == null) { if (Random.value < 0.02f && Vector3.Distance(Spot.Value, home) > 3f) { Spot.Value = home; Yaw.Value = homeYaw; Pose.Value = homePose; } return; }
            var to = who.transform.position - transform.position; to.y = 0; if (near < 1.25f) { Yaw.Value = Quaternion.LookRotation(to).eulerAngles.y; Pose.Value = 6; ready = 5f; wait = 4f; GrabRpc(); who.GrabbedRpc(transform.position); G.ServerAlarm(transform.position, who); return; }
            // One quick step per moment you do not look, with a new pose every time.
            if (!NavMesh.CalculatePath(transform.position, who.transform.position, NavMesh.AllAreas, path) || path.corners.Length < 2) { wait = 1f; return; } var dir = path.corners[1] - transform.position; dir.y = 0; float step = Mathf.Min(Random.Range(0.55f, 1.15f) * Mathf.Lerp(0.8f, 1.25f, G.Pressure), dir.magnitude, near - 0.95f); var at = transform.position + dir.normalized * step; foreach (var d in All) if (d != this && Vector3.Distance(d.Spot.Value, at) < 0.65f) { wait = 0.6f; return; }
            Spot.Value = Map.Ground(at); Yaw.Value = Quaternion.LookRotation(to).eulerAngles.y + Random.Range(-7f, 7f); Pose.Value = (byte)(near < 3f ? 1 : near < 5f ? (Random.value < 0.5f ? 5 : 1) : Random.Range(0, 6)); ready = Random.Range(0.5f, 1.1f);
        }
        [Rpc(SendTo.Everyone)] void GrabRpc() => Sfx.At("dummy_grab", transform.position + Vector3.up * 1.4f);
        static GameDirector G => GameDirector.Instance;

        public override Vector3 Point => transform.position + Vector3.up * 1.25f;
        public override float Bias => 0.2f;
        public override string Prompt(PlayerAvatar who) => Pin.Value && order.Active.Value ? "Pull out the pin" : null;
        public override float HoldTime(PlayerAvatar who) => 1.3f;
        public override void ServerUse(PlayerAvatar who) { if (!Pin.Value) return; Pin.Value = false; order.ServerPulled(this); }
    }
}
