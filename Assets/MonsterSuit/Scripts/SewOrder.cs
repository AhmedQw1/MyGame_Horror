using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The understudy. The right head, fur and claws, sewn on a machine that he can hear. Then the suit gets up, and somebody has to show it to its place on the stage.</summary>
    public class SewOrder : WorkOrder
    {
        public Item[] parts; public Transform[] places; public Transform table; public GameObject[] onTable; public Transform wheel; public Understudy suit; public const float Seconds = 16f;
        public static readonly string[] Heads = { "the grinning head", "the rabbit head", "the goat head" }, Furs = { "brown fur", "gray fur", "black fur" }, Claws = { "long white claws", "short black claws", "red claws" };
        public readonly NetworkVariable<int> Want = new NetworkVariable<int>(), Laid = new NetworkVariable<int>();
        public readonly NetworkVariable<float> Sewn = new NetworkVariable<float>();
        public readonly NetworkVariable<bool> Running = new NetworkVariable<bool>(), Up = new NetworkVariable<bool>();
        PlayerAvatar at; float noise; AudioSource machine;
        int WantOf(int kind) => Want.Value >> (kind * 2) & 3;
        static int KindOf(Item i) => i.kind == ItemKind.Head ? 0 : i.kind == ItemKind.Hide ? 1 : 2;
        string NameOf(int kind) => kind == 0 ? Heads[WantOf(0)] : kind == 1 ? Furs[WantOf(1)] : Claws[WantOf(2)];

        public override void OnNetworkSpawn() => machine = Sfx.Endless(table.gameObject, "sewing", 0f);
        protected override void Begin() { Want.Value = Random.Range(0, 3) | Random.Range(0, 3) << 2 | Random.Range(0, 3) << 4; Spread(parts.OrderBy(_ => Random.value).ToList(), places.ToList()); }

        void Update()
        {
            if (!IsSpawned) return; for (int i = 0; i < 3; i++) for (int v = 0; v < 3; v++) { var o = onTable[i * 3 + v]; bool show = !Up.Value && !Done.Value && (Laid.Value >> i & 1) != 0 && WantOf(i) == v; if (o.activeSelf != show) o.SetActive(show); }
            Sfx.Fade(machine, Running.Value ? 1f : 0f); if (Running.Value) wheel.Rotate(0, 0, 900f * Time.deltaTime, Space.Self);
            if (!IsServer || !Running.Value) return; if (at == null || !at.IsSpawned || at.Gone || at.Suit.Value || Vector3.Distance(at.transform.position, table.position) > 3f) { Running.Value = false; at = null; return; }
            Sewn.Value = Mathf.Min(1f, Sewn.Value + Time.deltaTime / Seconds); noise -= Time.deltaTime; if (noise <= 0) { noise = 0.6f; G.ServerNoise(table.position, 17f); } if (Sewn.Value >= 1f) { Running.Value = false; at = null; Up.Value = true; suit.ServerRise(table.position + new Vector3(0, -0.9f, 2f)); G.ServerSay("It got up. Take it by the hand."); }
        }
        public void ServerBowed() => Finish();

        public override string Task => "Find the head, fur and claws of one suit, sew them together, and lead it to the stage.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); if (Up.Value)
            {
                if (suit.Doing.Value > 2) { s.Do("Watch it bow", "It has found its place.", "suit", "watches").In("Stage"); return; } var led = suit.Doing.Value == 2 ? suit.Led : null;
                if (led == me) s.Do("Lead the suit to its mark on the stage", "Walk. When you run, it stops.", "mark", "leads the new suit").In("Stage"); else if (led != null) { s.Guard(led, "leads the new suit by the hand", "suit").In("Stage"); } else s.Do("Take the new suit by the hand", "It stands and waits. Hold " + use + " at it. Your own suit has to be off.", "suit", "goes to the new suit").At(suit.transform.position); return;
            }
            if (Laid.Value == 7) { if (Running.Value && !me.Busy.Value && Todo.Rank(me) > 0) s.Do("Keep watch at the sewing table", "The machine is loud and he can hear it.", "sewing", "keeps watch"); else s.Do("Sew the parts together", "Hold " + use + " at the table. It is loud. You can stop and go on later.", "sewing", "sews"); if (Sewn.Value > 0) s.live = "(" + Mathf.RoundToInt(Sewn.Value * 100) + "%)"; s.In("Fitting"); return; }
            for (int i = 0; i < 3; i++) if ((Laid.Value >> i & 1) == 0 && me.Has((ItemKind)(i + 1), WantOf(i)) != null) { s.Do("Lay " + NameOf(i) + " on the sewing table", "Hold " + use + " at the table with the machine.", "sewing", "carries " + NameOf(i)).In("Fitting"); return; }
            var open = new List<int>(); for (int i = 0; i < 3; i++) if ((Laid.Value >> i & 1) == 0 && Part(i) is { } p && p.Holder.Value == ulong.MaxValue) open.Add(i); int k = Todo.Share(open, me); if (k < 0) { s.Do("Meet your friends at the sewing table", "They carry the last parts.", "sewing", "goes to the sewing table").In("Fitting"); return; }
            int laid = 0; for (int i = 0; i < 3; i++) laid += Laid.Value >> i & 1; s.Do("Find " + NameOf(k) + "  (" + (laid + 1) + " of 3)", "There are wrong ones too. Look at it and read its name before you take it.", (k == 0 ? "head" : k == 1 ? "fur" : "claws") + WantOf(k), "looks for " + NameOf(k)).Search(Part(k).transform.position, places, k + 5);
        }
        Item Part(int kind) { foreach (var p in parts) if (KindOf(p) == kind && p.variant == WantOf(kind)) return p; return null; }
        public override void Lines(List<Line> l) { for (int i = 0; i < 3; i++) l.Add(new Line("Find " + NameOf(i) + " and lay it on the sewing table", (Laid.Value >> i & 1) != 0)); l.Add(new Line("Sew the parts together" + (Sewn.Value > 0 && !Up.Value ? "  " + Mathf.RoundToInt(Sewn.Value * 100) + "%" : ""), Up.Value)); l.Add(new Line("Lead it by the hand to its mark on the stage", Done.Value)); if (Up.Value && !Done.Value) l.Add(new Line("Do not run, or it stops", false)); }
        public override void Places(List<Vector3> into)
        {
            var me = PlayerAvatar.Local; if (Up.Value) { if (suit.Doing.Value == 2) into.Add(suit.mark.position); else if (suit.Doing.Value == 1) into.Add(suit.Point); return; }
            bool have = false; for (int i = 0; i < 3; i++) if (me != null && me.Has((ItemKind)(i + 1), WantOf(i)) != null) have = true; if (have || Laid.Value == 7) { into.Add(table.position); return; }
            foreach (var p in parts) { int k = KindOf(p); if ((Laid.Value >> k & 1) == 0 && p.variant == WantOf(k) && p.Holder.Value == ulong.MaxValue && !p.Gone.Value) into.Add(p.transform.position); }
        }
        public override string JobPrompt(int id, PlayerAvatar who) => Up.Value ? null : Laid.Value == 7 ? "Sew" : "Lay a part on the table";
        public override bool JobKeeps(int id) => Laid.Value == 7;
        public override float JobProgress(int id) => Sewn.Value;
        public override float JobTime(int id) => 0.7f;
        Item Fits(PlayerAvatar who) { for (int i = 0; i < 3; i++) if ((Laid.Value >> i & 1) == 0) { var p = who.Has((ItemKind)(i + 1), WantOf(i)); if (p != null) return p; } return null; }
        public override string JobBlocked(int id, PlayerAvatar who) => Laid.Value == 7 ? (Running.Value && at != who && IsServer ? "Someone is sewing" : null) : Fits(who) != null ? null : who.Has(ItemKind.Head) != null || who.Has(ItemKind.Hide) != null || who.Has(ItemKind.Claws) != null ? "This part is not on your work order. " + Keys.Show(Keys.Drop) + " puts it down" : "This needs the head, fur and claws from your work order";
        public override void JobUse(int id, PlayerAvatar who) { var p = Fits(who); if (p == null) return; Laid.Value |= 1 << KindOf(p); p.ServerRemove(); SoundRpc("cloth", table.position, 1f); }
        public override void JobHold(int id, PlayerAvatar who, bool on) { if (Laid.Value != 7 || Up.Value) return; if (on && !Running.Value) { at = who; Running.Value = true; noise = 0.3f; } else if (!on && at == who) { Running.Value = false; at = null; } }
        public override int NextJob(PlayerAvatar who, int rank) => Laid.Value != 7 ? -1 : rank > 0 ? -2 : Up.Value ? suit.Doing.Value > 2 ? -3 : -1 : 0;
    }
}
