using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Lost property. Tickets lie on the counter in the foyer, the coats hang in the cloakroom. One of the coats breathes. There is no ticket for that one.</summary>
    public class LostOrder : WorkOrder
    {
        public Item[] coats; public Transform[] hooks; public Transform counter; public Lettering[] tickets; public static readonly string[] Names = { "RED 3", "RED 8", "BLUE 3", "BLUE 8", "GREEN 3", "GREEN 8", "GOLD 3", "GOLD 8" };
        /// <summary>One bit for each coat: has a ticket, was handed in. And the number of the one that breathes.</summary>
        public readonly NetworkVariable<int> Asked = new NetworkVariable<int>(), Given = new NetworkVariable<int>(), Alive = new NetworkVariable<int>(-1); public override Vector3 Heart => counter.position; float breath, scared; Vector3[] size;
        bool Bit(NetworkVariable<int> v, int i) => (v.Value >> i & 1) != 0; void Awake() => size = coats.Select(c => c.body.transform.GetChild(0).localScale).ToArray();
        protected override void Begin() { var bag = Enumerable.Range(0, coats.Length).OrderBy(_ => Random.value).ToArray(); int n = Rules.By(3, 4, 5, 6), a = 0; for (int i = 0; i < n; i++) a |= 1 << bag[i]; Alive.Value = bag[bag.Length - 1]; Asked.Value = a; var h = hooks.OrderBy(_ => Random.value).ToArray(); for (int i = 0; i < coats.Length; i++) coats[i].ServerPlace(h[i].position, h[i].eulerAngles.y); }
        /// <summary>The coat this one can hand in, or else any other they carry. Whoever took a wrong one as well still gets rid of the right one.</summary>
        Item CoatOf(PlayerAvatar who) { Item other = null; foreach (var c in coats) if (c.Holder.Value == who.NetworkObjectId) { if (Bit(Asked, c.variant) && !Bit(Given, c.variant)) return c; other = c; } return other; }
        void Update()
        {
            if (!IsSpawned) return; int row = 0; for (int i = 0; i < coats.Length && row < tickets.Length; i++) if (Active.Value && Bit(Asked, i)) tickets[row++].Text = Bit(Given, i) ? "" : Names[i]; for (; row < tickets.Length; row++) tickets[row].Text = "";
            if (!Active.Value || Done.Value || Alive.Value < 0) return; var c = coats[Alive.Value]; var b = c.body.transform.GetChild(0); float s = Mathf.Sin(Time.time * 2.1f); b.localScale = Vector3.Scale(size[Alive.Value], new Vector3(1f + s * 0.05f, 1f, 1f + s * 0.12f)); if (s > 0.96f && Time.time > breath) { breath = Time.time + 2f; Sfx.At("hush_breath", c.transform.position + Vector3.up, 0.35f, 1.5f); }
        }
        public override void Taken(Item i, PlayerAvatar who) { if (i.kind != ItemKind.Coat || i.variant != Alive.Value || Done.Value) return; i.ServerDrop(who.transform.position + who.transform.forward * 1.1f, who.transform.position); who.GrabbedRpc(i.transform.position); G.ServerNoise(who.transform.position, 30f); G.ServerSay("That one is still in use."); CoatRpc(i); }
        [Rpc(SendTo.Everyone)] void CoatRpc(NetworkBehaviourReference what) { if (what.TryGet(out Item i)) { Sfx.At("worker_scream", i.transform.position + Vector3.up, 0.9f, 0.85f); Speech.At(Speech.Coat, "I am cold.", i.transform, 9f); } }
        public override string Task => "Read the tickets in the foyer, fetch those coats from the cloakroom, and hand them in.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); int need = 0, done = 0; var open = new List<int>(); for (int i = 0; i < coats.Length; i++) if (Bit(Asked, i)) { need++; if (Bit(Given, i)) done++; else if (coats[i].Holder.Value == ulong.MaxValue) open.Add(i); }
            var c = CoatOf(me); if (c != null && Bit(Asked, c.variant)) { s.Do("Hand in the " + Names[c.variant] + " coat", "Hold " + use + " at the ticket counter.", "counter", "carries the " + Names[c.variant] + " coat").In("Foyer"); return; }
            if (open.Count == 0) { s.Do("Go to the ticket counter", "Your friends carry the last coats.", "counter", "goes to the counter").In("Foyer"); return; } int k = open[Todo.Rank(me) % open.Count];
            s.Do("Take the coat " + Names[k] + "  (" + (done + 1) + " of " + need + ")", (c != null ? "Nobody asked for the coat you have. " + Keys.Show(Keys.Drop) + " puts it down. " : "") + "The tag has a color and a number. One coat breathes. Leave that one alone.", "coat", "looks for the " + Names[k] + " coat").At(coats[k].transform.position);
        }
        public override void Lines(List<Line> l) { int need = 0, done = 0; string left = ""; for (int i = 0; i < coats.Length; i++) if (Bit(Asked, i)) { need++; if (Bit(Given, i)) done++; else left += (left.Length > 0 ? ", " : "") + Names[i]; } l.Add(new Line("Bring these coats to the ticket counter  " + done + " of " + need, Done.Value)); if (left.Length > 0) l.Add(new Line("Still missing:  " + left, false)); l.Add(new Line("One coat breathes. Leave it alone", false)); }
        public override void Places(List<Vector3> into) { var me = PlayerAvatar.Local; var c = me != null ? CoatOf(me) : null; if (c != null && Bit(Asked, c.variant)) { into.Add(counter.position); return; } for (int i = 0; i < coats.Length; i++) if (Bit(Asked, i) && !Bit(Given, i) && coats[i].Holder.Value == ulong.MaxValue && !coats[i].Gone.Value) into.Add(coats[i].transform.position); }
        public override string JobPrompt(int id, PlayerAvatar who) => "Hand in a coat";
        public override string JobBlocked(int id, PlayerAvatar who) { var c = CoatOf(who); return c == null ? "This needs a coat from the cloakroom (20)" : !Bit(Asked, c.variant) ? "Nobody asked for " + Names[c.variant] + ". " + Keys.Show(Keys.Drop) + " puts it down" : null; }
        public override float JobTime(int id) => 0.6f;
        public override void JobUse(int id, PlayerAvatar who) { var c = CoatOf(who); if (c == null || !Bit(Asked, c.variant)) return; c.ServerRemove(); Given.Value |= 1 << c.variant; SoundRpc("bell_desk", counter.position, 1f); G.ServerNoise(counter.position, 9f); if (Given.Value != Asked.Value) return; foreach (var left in coats) if (left.Holder.Value != ulong.MaxValue) left.ServerRemove(); /* a wrong coat does not fill a pocket for the rest of the night */ Finish(); }
    }
}
