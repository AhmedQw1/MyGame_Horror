using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Left behind. Some figures wear a red pin, one more for each of you. They come closer when nobody looks.</summary>
    public class PinOrder : WorkOrder
    {
        public Dummy[] dummies; public readonly NetworkVariable<int> Got = new NetworkVariable<int>(), Pins = new NetworkVariable<int>(4);
        protected override void Begin() { Pins.Value = Mathf.Min(Rules.By(3, 4, 5, 6), dummies.Length); foreach (var d in dummies.OrderBy(_ => Random.value).Take(Pins.Value)) d.Pin.Value = true; foreach (var d in dummies) d.ServerWake(); }
        public void ServerPulled(Dummy d) { Got.Value++; G.ServerNoise(d.transform.position, 6f); if (Got.Value < Pins.Value) return; foreach (var q in dummies) q.ServerSleep(); Finish(); }
        public override void Lines(List<Line> l) { l.Add(new Line("Pull the red pins out of the figures  " + Got.Value + " of " + Pins.Value, Done.Value)); l.Add(new Line("Do not turn your back on them", false)); }
        public override void Places(List<Vector3> into) { foreach (var d in dummies) if (d.Pin.Value) into.Add(d.transform.position + Vector3.up); }
    }
}
