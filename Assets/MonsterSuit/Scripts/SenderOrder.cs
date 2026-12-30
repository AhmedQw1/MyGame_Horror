using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Return to sender. A customer complains about one head. It is somewhere on the hill outside. Bring it back the only way that leaves your hands free: on your own head. The wrong ones scream.</summary>
    public class SenderOrder : WorkOrder
    {
        public Transform counter; public readonly NetworkVariable<int> Want = new NetworkVariable<int>(); public override Vector3 Heart => counter.position; Item Head => Wardrobe.Instance.masks[Want.Value];
        protected override void Begin() { Wardrobe.Instance.ServerToHill(); int k = Random.Range(0, 8); for (int i = 0; i < 8 && Wardrobe.Instance.masks[k].Carrier != null; i++) k = (k + 1) % 8; Want.Value = k; }
        public override void Taken(Item i, PlayerAvatar who) { if (i.kind != ItemKind.Mask || Done.Value) return; if (i.variant == Want.Value) { G.ServerSay("That is the one. Back to the heads department."); return; } ScreamRpc(i, (byte)Random.Range(0, 4)); G.ServerNoise(who.transform.position, 26f); }
        static readonly string[] wrong = { "WRONG! HEEEAD!", "HANDS! STRANGE HANDS!", "NOT MEEE! THE OTHER ONE!", "HELP! IT IS WEARING ME!" };
        [Rpc(SendTo.Everyone)] void ScreamRpc(NetworkBehaviourReference what, byte line) { if (what.TryGet(out Item i)) { Sfx.At("worker_scream", i.transform.position, 0.7f, 1.5f); Speech.At(new Speech.Tone { who = "The head", pitch = 400f, small = 1.4f, pace = 1.2f, wobble = 0.12f, breath = 0.1f }, wrong[line % wrong.Length], i.transform, 18f); } }
        public override string Task => "Read the customer's letter, find that giant head outside, and wear it to the counter.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string letter = "The letter says: \"" + Wardrobe.Letters[Want.Value] + "\""; var c = Head.Carrier; if (c == me) { s.Do("Wear the head to the counter", "Hold " + Keys.Show(Keys.Use) + " at the counter. Crouch at the doors.", "counter2", "brings the head back").In("Heads"); return; }
            if (c != null) { s.Guard(c, "wears the right head", "counter2").In("Heads"); return; } if (me.Worn != null) { s.Do("Take this head off, it is the wrong one", Keys.Show(Keys.Drop) + " takes it off. " + letter, "letter", "has the wrong head").At(me.transform.position); return; }
            s.Do("Find the head from the letter", letter + " A wrong head screams.", "letter", "looks for the head from the letter").At(Head.transform.position);
        }
        public override void Lines(List<Line> l) { bool on = Head.Carrier != null; l.Add(new Line("The customer writes:  \"" + Wardrobe.Letters[Want.Value] + "\"", on || Done.Value)); l.Add(new Line("Find that head on the hill outside and put it on", on || Done.Value)); l.Add(new Line("Wear it to the counter in the heads department", Done.Value)); l.Add(new Line("The wrong ones scream", false)); }
        public override void Places(List<Vector3> into) { if (Head.Carrier != null) { into.Add(counter.position); return; } foreach (var m in Wardrobe.Instance.masks) if (m.Holder.Value == ulong.MaxValue && !m.Gone.Value) into.Add(m.transform.position); }
        public override string JobPrompt(int id, PlayerAvatar who) => "Give the head back";
        public override string JobBlocked(int id, PlayerAvatar who) => who.Worn == null ? "This needs the head from the customer's letter" : who.Worn.variant != Want.Value ? "Not this one. Read the letter again" : null;
        public override float JobTime(int id) => 1f;
        public override void JobUse(int id, PlayerAvatar who) { if (who.Worn == null || who.Worn.variant != Want.Value) return; var m = who.Worn; m.ServerPlace(counter.position + Vector3.up * 0.02f, 200f); SoundRpc("bell_desk", counter.position, 1f); G.ServerNoise(counter.position, 8f); Finish(); }
        public override int NextJob(PlayerAvatar who, int rank) => Head.Carrier == who ? 0 : Head.Carrier != null || rank > 0 ? -2 : -1;
        public override Interactable Seek(PlayerAvatar who, int rank) => rank == 0 && Head.Carrier == null ? Head : null;
    }
}
