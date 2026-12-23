using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The simplest way to end a night, for any map: somebody opens the way out, it takes a while and he hears it, and then everybody walks out of it.
    /// Whoever stands at the exit is safe. The night ends when nobody is left inside.
    /// </summary>
    public class WalkOutOrder : WorkOrder
    {
        /// <summary>The place that is safe, and how close you have to be.</summary>
        public Transform exit; public float radius = 2.2f;
        /// <summary>Something that slides up while the way opens, how far, and how long that takes. The collider is off once you can duck through.</summary>
        public Transform gate; public Collider gateWall; public float lift = 2.8f, seconds = 25f;
        public string openLine = "Open the way out", openPrompt = "Open the way out", outLine = "Get out"; public float rage = 40f;
        public readonly NetworkVariable<double> Since = new NetworkVariable<double>(-1); float noise; Vector3 shut;
        public override Turn When => Turn.Last; public override Vector3 Heart => exit.position;
        public float Rise => Since.Value < 0 ? 0f : Mathf.Clamp01((float)(G.Now - Since.Value) / Mathf.Max(0.1f, seconds));
        void Awake() { if (gate != null) shut = gate.localPosition; }

        void Update()
        {
            if (!IsSpawned) return; float r = Rise; if (gate != null) gate.localPosition = shut + Vector3.up * (r * lift); if (gateWall != null) gateWall.enabled = r * lift < 1.05f; if (!IsServer || r <= 0) return;
            if (r < 1f && (noise -= Time.deltaTime) <= 0) { noise = 4f; G.ServerNoise(exit.position, 60f); } if (r * lift < 1.05f) return; foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Free && Vector3.Distance(p.transform.position, exit.position) < radius) p.ServerSafe();
        }
        public override void Lines(List<Line> l) { l.Add(new Line(openLine + (Rise > 0 && Rise < 1 ? "  " + Mathf.RoundToInt(Rise * 100) + "%" : ""), Rise >= 1f)); l.Add(new Line(outLine, Done.Value)); }
        public override void Places(List<Vector3> into) { if (Since.Value < 0 && marks != null && marks.Length > 0) into.Add(marks[0].position); else into.Add(exit.position); }
        public override string JobPrompt(int id, PlayerAvatar who) => Since.Value < 0 ? openPrompt : null;
        public override float JobTime(int id) => 2f;
        public override void JobUse(int id, PlayerAvatar who) { if (Since.Value >= 0) return; Since.Value = G.Now; SoundRpc("main_line", who.Chest, 1f); if (rage > 0) G.ServerRage(rage, exit.position); }
    }
}
