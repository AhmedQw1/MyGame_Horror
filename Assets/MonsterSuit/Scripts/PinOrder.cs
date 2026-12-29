using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Left behind. Somebody sits in the audience who does not belong there, and wears a red pin. The others turn their heads when nobody looks, and the figures in the aisles come closer.</summary>
    public class PinOrder : WorkOrder
    {
        public Audience audience; public Dummy[] dummies; public Transform[] aisles, spots; public GameObject[] pins; public int[] good;
        public readonly NetworkVariable<int> Got = new NetworkVariable<int>(), Pins = new NetworkVariable<int>(4), Left = new NetworkVariable<int>();
        /// <summary>Six bits for the seat of each pin.</summary>
        public readonly NetworkVariable<ulong> Where = new NetworkVariable<ulong>();
        int Seat(int i) => (int)(Where.Value >> (i * 6) & 63); bool Has(int i) => (Left.Value >> i & 1) != 0;

        protected override void Begin()
        {
            Pins.Value = Mathf.Min(Rules.By(3, 4, 5, 6), pins.Length); var pick = good.OrderBy(_ => Random.value).Take(Pins.Value).ToArray(); ulong w = 0, must = 0; for (int i = 0; i < pick.Length; i++) { w |= (ulong)pick[i] << (i * 6); must |= 1ul << pick[i]; } Where.Value = w; Left.Value = (1 << Pins.Value) - 1; audience.ServerSeat(34, must);
            int n = 0; foreach (var d in dummies.OrderBy(_ => Random.value).Take(Mathf.Min(aisles.Length, 3 + PlayerAvatar.Players.Count))) { d.ServerHome(aisles[n].position, aisles[n].eulerAngles.y); d.ServerWake(); n++; }
        }
        void Update() { if (!IsSpawned) return; for (int i = 0; i < pins.Length; i++) { bool on = Active.Value && Has(i); if (pins[i].activeSelf != on) pins[i].SetActive(on); if (!on) continue; var seat = audience.guests[Seat(i)].transform; spots[i].SetPositionAndRotation(seat.TransformPoint(0.1f, 0.98f, 0.13f), seat.rotation); } }

        public override string Task => "Some guests in the theater wear a red pin. Pull out all of them.";
        public override void Next(PlayerAvatar me, Todo s) => s.Do("Pull out the red pins  (" + Mathf.Min(Pins.Value, Got.Value + 1) + " of " + Pins.Value + ")", "Look for a red pin on the chest of a guest and hold " + Keys.Show(Keys.Use) + ". Keep your eyes on the figures in the aisles: they come closer when nobody looks.", "pin", "looks for red pins").In("Theater");
        public override void Lines(List<Line> l) { l.Add(new Line("Pull the red pins out of the audience  " + Got.Value + " of " + Pins.Value, Done.Value)); l.Add(new Line("Watch the figures in the aisles. They move when nobody looks", false)); }
        public override void Places(List<Vector3> into) { for (int i = 0; i < pins.Length; i++) if (Has(i)) into.Add(spots[i].position); }
        public override string JobPrompt(int id, PlayerAvatar who) => Has(id) ? "Pull out the pin" : null;
        public override float JobTime(int id) => 1.3f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (!Has(id)) return; Left.Value &= ~(1 << id); Got.Value++; G.ServerNoise(spots[id].position, 6f); LookRpc(Seat(id), Left.Value == 0); if (Left.Value != 0) return; foreach (var q in dummies) q.ServerSleep(); G.ServerNoise(spots[id].position, 20f); Finish();
        }
        [Rpc(SendTo.Everyone)] void LookRpc(int seat, bool last) { Sfx.At("stitch", audience.guests[seat].transform.position + Vector3.up, 0.8f); if (last) { audience.AlarmAll(6f); Sfx.At("applause", audience.guests[seat].transform.position + Vector3.up, 1f); } else audience.Alarm(seat, 5f); }
    }
}
