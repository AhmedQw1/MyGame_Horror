using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Golden buttons. Twelve places, three of them every night. What you found once stays yours, and it buys clothes.</summary>
    public class ButtonQuest : SideQuest
    {
        public Transform[] spots; public GameObject[] buttons; public readonly NetworkVariable<int> Here = new NetworkVariable<int>(); public override Vector3 Heart => transform.position;
        public static int Count { get { int n = 0; for (int i = 0; i < 12; i++) if ((Options.Now.buttons >> i & 1) != 0) n++; return n; } }
        /// <summary>How many pieces of clothing that buys: one for every three buttons.</summary>
        public static int Clothes => Count / 3; public static readonly string[] Names = { "Nothing", "Party hat", "Red nose", "Golden glasses", "Merry's crown" };
        protected override void Begin() { int h = 0; foreach (int k in Enumerable.Range(0, spots.Length).OrderBy(_ => Random.value).Take(3)) h |= 1 << k; Here.Value = h; }
        protected override void Update() { base.Update(); if (!IsSpawned) return; for (int i = 0; i < buttons.Length; i++) { bool on = (Here.Value >> i & 1) != 0; if (buttons[i].activeSelf != on) buttons[i].SetActive(on); if (on) buttons[i].transform.Rotate(0, 50f * Time.deltaTime, 0, Space.World); } }
        public override void Lines(List<Line> l) { int left = 0; for (int i = 0; i < 12; i++) if ((Here.Value >> i & 1) != 0) left++; l.Add(new Line("Find golden buttons. Left tonight: " + left, left == 0)); } public override void Places(List<Vector3> into) { }
        public override string JobPrompt(int id, PlayerAvatar who) => (Here.Value >> id & 1) != 0 ? "Take the golden button" : null;
        public override void JobUse(int id, PlayerAvatar who) { if ((Here.Value >> id & 1) == 0) return; Here.Value &= ~(1 << id); FoundRpc(id); }
        [Rpc(SendTo.Everyone)] void FoundRpc(int id) { Sfx.At("found", spots[id].position); int was = Clothes; bool had = (Options.Now.buttons >> id & 1) != 0; Options.Now.buttons |= 1 << id; Options.Save(); GameDirector.Tell(had ? "You already have this button. It shines anyway." : Clothes > was ? "Golden button " + Count + " of 12. New in your closet: " + Names[Clothes] : "Golden button " + Count + " of 12", 5f); if (Clothes > was) { Options.Now.wear = Clothes; Options.Touch(); } }
    }
}
