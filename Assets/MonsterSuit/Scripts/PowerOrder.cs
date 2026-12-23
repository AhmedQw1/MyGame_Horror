using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Order 1. Three fuses into the box, then switches that add up to exactly the needed load.</summary>
    public class PowerOrder : WorkOrder
    {
        public Item[] fuses; public Transform[] places; public GameObject[] inBox; public Transform[] levers; public Lettering[] loads; public Lettering need, now; public Transform mainLever, needle; public Transform box;
        public readonly NetworkVariable<int> In = new NetworkVariable<int>(), On = new NetworkVariable<int>(), Need = new NetworkVariable<int>();
        public readonly NetworkVariable<ulong> Values = new NetworkVariable<ulong>();
        static readonly int[] pool = { 5, 10, 15, 20, 25, 30, 35, 40, 45 }; float swing;

        public override Turn When => Turn.First; public override Vector3 Heart => box.position;
        public int Load(int i) => (int)(Values.Value >> (i * 8) & 255);
        public int Sum { get { int s = 0; for (int i = 0; i < levers.Length; i++) if ((On.Value >> i & 1) != 0) s += Load(i); return s; } }

        protected override void Begin()
        {
            Spread(fuses.ToList(), places.ToList()); var bag = pool.OrderBy(_ => Random.value).Take(levers.Length).ToArray(); ulong v = 0; for (int i = 0; i < bag.Length; i++) v |= (ulong)bag[i] << (i * 8); Values.Value = v;
            // Three switches are the answer. Other sums that fit are just as good.
            var pick = Enumerable.Range(0, bag.Length).OrderBy(_ => Random.value).Take(3); Need.Value = pick.Sum(i => bag[i]);
        }
        void Update()
        {
            if (!IsSpawned) return; for (int i = 0; i < inBox.Length; i++) if (inBox[i].activeSelf != (i < In.Value)) inBox[i].SetActive(i < In.Value);
            for (int i = 0; i < levers.Length; i++) { bool on = (On.Value >> i & 1) != 0; levers[i].localRotation = Quaternion.RotateTowards(levers[i].localRotation, Quaternion.Euler(on ? -38 : 38, 0, 0), Time.deltaTime * 500f); loads[i].Text = Active.Value ? Load(i).ToString() : ""; }
            need.Text = Active.Value ? "LOAD " + Need.Value : ""; now.Text = Active.Value ? "NOW " + Sum : ""; swing = Mathf.Lerp(swing, Need.Value > 0 ? Mathf.Clamp(Sum / (float)Need.Value, 0f, 1.6f) : 0f, Time.deltaTime * 5f); needle.localRotation = Quaternion.Euler(0, 0, 70f - swing * 70f + Mathf.Sin(Time.time * 31f) * (swing > 0.1f ? 0.8f : 0f)); mainLever.localRotation = Quaternion.RotateTowards(mainLever.localRotation, Quaternion.Euler(Done.Value ? -55 : 55, 0, 0), Time.deltaTime * 260f);
        }

        public override void Lines(List<Line> l)
        {
            l.Add(new Line("Find the fuses  " + In.Value + " of 3", In.Value >= 3)); l.Add(new Line("Put them into the fuse box in the boiler room", In.Value >= 3)); l.Add(new Line(In.Value >= 3 ? "Switch on breakers that add up to exactly " + Need.Value : "Set the breakers", Done.Value)); l.Add(new Line("Pull the main switch", Done.Value));
        }
        public override void Places(List<Vector3> into)
        {
            var me = PlayerAvatar.Local; if (In.Value >= 3 || me != null && me.Has(ItemKind.Fuse) != null) { into.Add(box.position); return; } foreach (var f in fuses) if (!f.Gone.Value && f.Holder.Value == ulong.MaxValue) into.Add(f.transform.position);
        }

        // 0 the box, 10… the switches, 20 the main switch
        public override string JobPrompt(int id, PlayerAvatar who) => id == 0 ? (In.Value < 3 ? "Put in a fuse" : null) : id == 20 ? "Pull the main switch" : (On.Value >> (id - 10) & 1) != 0 ? "Switch " + Load(id - 10) + " off" : "Switch " + Load(id - 10) + " on";
        public override string JobBlocked(int id, PlayerAvatar who) => id == 0 ? (who.Has(ItemKind.Fuse) != null ? null : "You need a fuse") : In.Value < 3 ? "The box still needs " + (3 - In.Value) + (In.Value == 2 ? " fuse" : " fuses") : null;
        public override float JobTime(int id) => id == 0 ? 0.8f : id == 20 ? 1f : 0f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id == 0) { var f = who.Has(ItemKind.Fuse); if (f == null) return; f.ServerRemove(); In.Value++; SoundRpc("fuse", box.position, 1f); G.ServerNoise(box.position, 5f); return; }
            if (id < 20) { On.Value ^= 1 << (id - 10); SoundRpc("switch", levers[id - 10].position, 1f); return; }
            if (Sum == Need.Value) { SoundRpc("power_on", box.position, 1f); Finish(); return; }
            // Too much or too little: the box trips, and everyone in the building hears it.
            On.Value = 0; SoundRpc("trip", box.position, 1f); G.ServerNoise(box.position, 45f); G.ServerFlash(box.position, 9f); G.ServerCount("trips");
        }
    }
}
