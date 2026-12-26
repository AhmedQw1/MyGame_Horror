using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The way down Merry's throat: in at his mouth in the sewing hall, under half the factory, and out below the stage. The fastest way north, and a loud one.
    /// The builder draws the pipe along the same line that players slide on.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Slide : WorkOrder
    {
        public static Slide Instance { get; private set; }
        public override Turn When => Turn.Side;

        /// <summary>Where the feet go. The first point is his lower lip, the last one is the floor under the stage.</summary>
        static readonly Vector3[] way = { new Vector3(0, 0.55f, 3.1f), new Vector3(0, 0.38f, 3.95f), new Vector3(0, -1.9f, 5.6f), new Vector3(0.25f, -2.42f, 7.6f), new Vector3(1.6f, -2.52f, 13f), new Vector3(-1.4f, -2.62f, 19f), new Vector3(1.5f, -2.74f, 25f), new Vector3(-0.7f, -2.84f, 31.4f), new Vector3(0, -2.88f, 35.6f), new Vector3(0, -2.9f, 38.2f), new Vector3(0, -2.98f, 40.2f) };
        public const float Radius = 0.86f, Mouth = 38.1f; const float Top = 10f, Start = 1.3f;
        static List<Vector3> path; static float[] along;
        static void Make()
        {
            path = new List<Vector3>(); for (int i = 0; i + 1 < way.Length; i++) { Vector3 a = way[Mathf.Max(i - 1, 0)], b = way[i], c = way[i + 1], d = way[Mathf.Min(i + 2, way.Length - 1)]; for (int k = 0; k < 10; k++) { float t = k / 10f; path.Add(0.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t)); } } path.Add(way[way.Length - 1]);
            along = new float[path.Count]; for (int i = 1; i < path.Count; i++) along[i] = along[i - 1] + Vector3.Distance(path[i - 1], path[i]);
        }
        public static float Length { get { if (path == null) Make(); return along[along.Length - 1]; } }
        /// <summary>The place after so many meters, and which way it goes from there.</summary>
        public static Vector3 At(float d, out Vector3 dir)
        {
            if (path == null) Make(); int i = 0; while (i < path.Count - 2 && along[i + 1] < d) i++; dir = (path[i + 1] - path[i]).normalized; return Vector3.Lerp(path[i], path[i + 1], (d - along[i]) / Mathf.Max(along[i + 1] - along[i], 0.001f));
        }
        /// <summary>How far somebody is after so many seconds: a slow start on the tongue, then faster and faster.</summary>
        static float Gone(float t) => Top * (t - Start * (1 - Mathf.Exp(-t / Start)));
        public static float Seconds { get { float t = 0; while (Gone(t) < Length) t += 0.02f; return t; } }

        void Awake() => Instance = this;
        public override void OnDestroy() { base.OnDestroy(); if (Instance == this) Instance = null; }
        public override void OnNetworkSpawn() { if (IsServer) Active.Value = true; }
        public override void Lines(List<Line> into) { }
        public override void Places(List<Vector3> into) { }
        public override string JobPrompt(int id, PlayerAvatar who) => G != null && G.Power.Value ? "Climb into his mouth" : null;
        public override void JobUse(int id, PlayerAvatar who) { who.ServerCarry(Seconds); GoRpc(who); }
        [Rpc(SendTo.Everyone)] void GoRpc(NetworkBehaviourReference who) { if (!who.TryGet(out PlayerAvatar p)) return; Sfx.At("cloth", p.Chest, 1f, 0.7f); if (p.IsOwner) p.Carry(t => (At(Gone(t), out var dir), dir), Seconds, Landed); }
        /// <summary>Whoever comes out makes a noise, and it is a long way from where they went in.</summary>
        void Landed() { var me = PlayerAvatar.Local; if (me == null) return; LandedRpc(me.transform.position); }
        [Rpc(SendTo.Everyone)] void LandedRpc(Vector3 at) { Sfx.At("land", at); Sfx.At("locker_shut", at, 0.6f, 0.7f); if (IsServer) G.ServerNoise(Map.Get("Machines").Center, 10f); }
    }
}
