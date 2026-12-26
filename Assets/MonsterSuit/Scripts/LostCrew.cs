using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>If nobody came home, the last picture of the night is your crew. They have good seats.</summary>
    [DefaultExecutionOrder(9000)]
    public class LostCrew : MonoBehaviour
    {
        public Puppet[] bodies; public Transform eye; public Light follow; float since = -1, clap; void Start() { foreach (var b in bodies) b.gameObject.SetActive(false); if (follow != null) follow.enabled = false; }
        void LateUpdate()
        {
            var g = GameDirector.Instance; bool on = g != null && g.IsSpawned && g.State.Value == Phase.Lost; if (follow != null && follow.enabled != on) follow.enabled = on; if (!on) { since = -1; return; } if (since < 0) { since = Time.time; for (int i = 0; i < bodies.Length; i++) { bool here = i < Mathf.Max(1, PlayerAvatar.Players.Count); bodies[i].gameObject.SetActive(here); if (here) bodies[i].Hold("sitting-idle", 0.8f); } if (Audience.Instance != null && g.IsServer) Audience.Instance.ServerSeat(52, Audience.Instance.Seated.Value, 1ul << 48 | 1ul << 49 | 1ul << 54 | 1ul << 55); clap = Time.time + 1.2f; } if (Time.time > clap) { clap = Time.time + 5f; Sfx.At("applause", eye.position + eye.forward * 6f, 0.7f); }
            var cam = Camera.main; if (cam == null) return; float t = Time.time - since; cam.transform.SetPositionAndRotation(eye.position + eye.right * Mathf.Sin(t * 0.13f) * 0.5f + eye.forward * Mathf.Min(t * 0.06f, 1.6f), eye.rotation); cam.fieldOfView = 46f;
        }
    }
}
