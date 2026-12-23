using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>One line of a chore order: something that has to be done at a few places, more of them the more people there are.</summary>
    [Serializable]
    public class Chore
    {
        /// <summary>What stands on the clipboard, and what you see when you look at the place.</summary>
        public string text = "Oil the machines", prompt = "Oil it";
        /// <summary>How long the key is held, and how far away it can be heard when it is done.</summary>
        public float seconds = 2f, noise = 8f; public string sound = "machine_part";
        /// <summary>At how many places, for one, two, three and four players. They are picked by chance out of all the places.</summary>
        [Range(1, 16)] public int one = 2, two = 3, three = 4, four = 4;
        /// <summary>Every place where it could be. Put a Job on each.</summary>
        public Job[] places = new Job[0];
        /// <summary>Things that appear, or go away, when all of it is done. Also right for people who come in late.</summary>
        public GameObject[] appear = new GameObject[0], vanish = new GameObject[0];
    }

    /// <summary>
    /// An order without a line of code: go to these places and do this there. Fill in the list in the inspector and it is finished,
    /// for one to four players, online, for people who come in late or come back, and for the automatic test.
    /// </summary>
    public class ChoreOrder : WorkOrder
    {
        /// <summary>First, in the middle, or last.</summary>
        public Turn turn = Turn.Middle;
        /// <summary>One line after the other, or everything at once.</summary>
        public bool inOrder = true; public Chore[] chores = new Chore[0];
        /// <summary>One bit for each place, counted through all lines: which ones were picked tonight, and which ones are done.</summary>
        public readonly NetworkVariable<ulong> Picked = new NetworkVariable<ulong>(), Ready = new NetworkVariable<ulong>();
        readonly List<(Job job, int line)> all = new List<(Job, int)>();
        public override Turn When => turn;

        void Awake() { for (int i = 0; i < chores.Length; i++) foreach (var j in chores[i].places) { if (j == null) continue; j.order = this; j.id = all.Count; all.Add((j, i)); } if (all.Count > 64) Debug.LogError("[MonsterSuit] " + title + " has more than 64 places"); }
        public override void OnNetworkSpawn() { Ready.OnValueChanged += (_, _) => Show(); Done.OnValueChanged += (_, _) => Show(); Show(); }
        void Show() { for (int i = 0; i < chores.Length; i++) { bool on = Picked.Value != 0 && Finished(i); foreach (var g in chores[i].appear) if (g != null) g.SetActive(on); foreach (var g in chores[i].vanish) if (g != null) g.SetActive(!on); } }

        protected override void Begin()
        {
            ulong pick = 0; for (int i = 0; i < chores.Length; i++) { var c = chores[i]; int want = Rules.By(c.one, c.two, c.three, c.four); foreach (int k in Enumerable.Range(0, all.Count).Where(k => all[k].line == i).OrderBy(_ => UnityEngine.Random.value).Take(want)) pick |= 1ul << k; } Picked.Value = pick; if (pick == 0) { Debug.LogError("[MonsterSuit] " + title + " has no places"); Finish(); }
        }
        bool Bit(NetworkVariable<ulong> v, int k) => (v.Value >> k & 1) != 0;
        int Count(int line, bool done) { int n = 0; for (int k = 0; k < all.Count; k++) if (all[k].line == line && Bit(Picked, k) && (!done || Bit(Ready, k))) n++; return n; }
        bool Finished(int line) => Count(line, true) >= Count(line, false);
        /// <summary>May somebody work on this place now?</summary>
        bool Wanted(int k) { if (k < 0 || k >= all.Count || !Bit(Picked, k) || Bit(Ready, k)) return false; if (inOrder) for (int i = 0; i < all[k].line; i++) if (!Finished(i)) return false; return true; }

        public override void Lines(List<Line> l) { for (int i = 0; i < chores.Length; i++) { int all = Count(i, false), done = Count(i, true); l.Add(new Line(chores[i].text + (all > 1 ? "  " + done + " of " + all : ""), all > 0 && done >= all)); } }
        public override void Places(List<Vector3> into) { for (int k = 0; k < all.Count; k++) if (Wanted(k)) into.Add(all[k].job.Point); }
        public override string JobPrompt(int id, PlayerAvatar who) => Wanted(id) ? chores[all[id].line].prompt : null;
        public override float JobTime(int id) => id < all.Count ? chores[all[id].line].seconds : 0f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (!Wanted(id)) return; var c = chores[all[id].line]; Ready.Value |= 1ul << id; if (c.sound.Length > 0) SoundRpc(c.sound, all[id].job.Point, 1f); if (c.noise > 0) G.ServerNoise(all[id].job.Point, c.noise); for (int i = 0; i < chores.Length; i++) if (!Finished(i)) return; Finish();
        }
    }
}
