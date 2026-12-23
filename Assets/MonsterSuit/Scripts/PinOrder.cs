using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Left behind. Four figures wear a red pin. They come closer when nobody looks.</summary>
    public class PinOrder : WorkOrder
    {
        public Dummy[] dummies; public const int Pins = 4; public readonly NetworkVariable<int> Got = new NetworkVariable<int>();
        protected override void Begin() { foreach (var d in dummies.OrderBy(_ => Random.value).Take(Pins)) d.Pin.Value = true; foreach (var d in dummies) d.ServerWake(); }
        public void ServerPulled(Dummy d) { Got.Value++; G.ServerNoise(d.transform.position, 6f); if (Got.Value < Pins) return; foreach (var q in dummies) q.ServerSleep(); Finish(); }
        public override void Lines(List<Line> l) { l.Add(new Line("Pull the red pins out of the figures  " + Got.Value + " of " + Pins, Done.Value)); l.Add(new Line("Do not turn your back on them", false)); }
        public override void Places(List<Vector3> into) { foreach (var d in dummies) if (d.Pin.Value) into.Add(d.transform.position + Vector3.up); }
    }
}
