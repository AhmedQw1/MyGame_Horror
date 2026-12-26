using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// A red strap on the overhead rail. Hang on like one of the costumes and the rail takes you around the house, faster than you walk in a suit.
    /// When he is close, do what costumes do: nothing. Whoever kicks or stares falls off.
    /// </summary>
    public class Strap : Hide
    {
        public const float Pace = 3.2f, Below = 2.35f; public GameObject grip;
        public readonly NetworkVariable<double> Since = new NetworkVariable<double>(-1); float from = -1f;
        float Way { get { float t = Since.Value < 0 ? 0f : Mathf.Max(0f, (float)(GameDirector.Instance.Now - Since.Value)); return (t < 1f ? t * t * 0.5f : t - 0.5f) * Pace; } }
        /// <summary>How far along the rail the rider is now. Everybody works it out from the same clock.</summary>
        public float At { get { if (from < 0) from = Map.RailNear(inside.position); return from + Way; } }
        public Vector3 Rider(out Vector3 dir) => Map.Rail(At, out dir) + Vector3.down * Below;

        void Update()
        {
            if (!IsSpawned) return; bool away = Who.Value != ulong.MaxValue && Since.Value >= 0; if (grip.activeSelf == away) grip.SetActive(!away); if (!IsServer || !away) return;
            if (Inside == null) ServerClear(); else if (!GameDirector.Instance.Power.Value || Way > Map.RailLength - 1.5f) ServerOut();
        }

        public override Vector3 Point { get { var p = Inside; return p != null ? p.Chest : outside.position + Vector3.up * 1.6f; } }
        public override string Prompt(PlayerAvatar who) => who.HiddenIn == this ? "Let go" : Who.Value != ulong.MaxValue ? null : "Hang on, the rail takes you along";
        public override string Blocked(PlayerAvatar who) => who.HiddenIn == this ? null : !GameDirector.Instance.Power.Value ? "The rail stands still" : !who.Suit.Value ? "Costumes only. Put on your suit" : who.Big != null ? "Not with your hands full" : Monster.Hunted(who) ? "Not now. He would only have to pick you" : null;
        public override void ServerUse(PlayerAvatar who) { if (who.HiddenIn == this) { ServerOut(); return; } if (Who.Value != ulong.MaxValue || Blocked(who) != null) return; Since.Value = GameDirector.Instance.Now; Who.Value = who.NetworkObjectId; GameDirector.Instance.ServerNoise(outside.position, 5f); }
        public override void ServerOut() { var p = Inside; var at = Map.Ground(Rider(out var dir)); ServerClear(); if (p != null) p.ServerMove(at + Vector3.up * 0.05f, Quaternion.LookRotation(dir).eulerAngles.y); }
        public override void ServerClear() { Who.Value = ulong.MaxValue; Since.Value = -1; }
    }
}
