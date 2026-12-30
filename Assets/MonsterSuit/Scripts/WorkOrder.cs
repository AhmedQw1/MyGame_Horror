using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    public struct Line { public string text; public bool done; public Line(string text, bool done) { this.text = text; this.done = done; } }

    /// <summary>When an order comes: always as the first one, some nights in the middle, always at the end, or on its own next to the list.</summary>
    public enum Turn : byte { First, Middle, Last, Side }

    /// <summary>
    /// One job of the night. It says what is written on the clipboard, where to go, and when it is finished.
    /// Put one into a map and the night finds it by itself. What everybody has to see goes into network variables, and only the server changes them.
    /// That is all it takes to work online, also for people who come in late.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public abstract class WorkOrder : NetworkBehaviour
    {
        public string title, reason, tip; public Transform[] marks;
        /// <summary>For how many people this order makes sense. It is never picked for other crews.</summary>
        [Range(1, 4)] public int least = 1, most = 4;
        public virtual Turn When => Turn.Middle;
        /// <summary>The place that stands for it: the box, the machine, the door.</summary>
        public virtual Vector3 Heart => transform.position;
        /// <summary>For the last order: nobody is left inside, but the night is not over yet, because everybody is still on the way out.</summary>
        public virtual bool Going => false;
        /// <summary>Everything that depends on the size of the crew and on how hard the night is. Never count players yourself.</summary>
        protected static Rules Rules => GameDirector.Instance.Rules;
        public readonly NetworkVariable<bool> Active = new NetworkVariable<bool>(), Done = new NetworkVariable<bool>();
        protected static GameDirector G => GameDirector.Instance;

        /// <summary>The whole job in one plain sentence, for the moment it begins. The title may be strange, this may not.</summary>
        public virtual string Task => "";
        /// <summary>
        /// What this player should do now, where, and how. With friends everybody gets their own part when there is enough to do.
        /// An order that does not answer this itself shows its first open line and the room of its first place.
        /// </summary>
        public virtual void Next(PlayerAvatar me, Todo s)
        {
            lines.Clear(); Lines(lines); foreach (var l in lines) if (!l.done) { s.Do(l.text, tip ?? "", "", ""); break; } spots.Clear(); Places(spots); if (spots.Count > 0) s.At(spots[0]);
        }
        static readonly List<Line> lines = new List<Line>(); static readonly List<Vector3> spots = new List<Vector3>();

        /// <summary>What is still to do and what is done, as on a real order sheet.</summary>
        public abstract void Lines(List<Line> into);
        /// <summary>The places that matter right now, for players who are lost.</summary>
        public virtual void Places(List<Vector3> into) { foreach (var m in marks) into.Add(m.position); }
        public void ServerStart() { Active.Value = true; Begin(); }
        protected virtual void Begin() { }
        /// <summary>For the automatic test: true when this needs nothing else to be finished.</summary>
        public void ServerFinishForTest() { if (IsServer) Finish(); }
        protected void Finish() { if (Done.Value) return; Done.Value = true; G.ServerOrderDone(this); }

        public virtual string JobPrompt(int id, PlayerAvatar who) => null;
        public virtual string JobBlocked(int id, PlayerAvatar who) => null;
        public virtual float JobTime(int id) => 0f;
        public virtual bool JobKeeps(int id) => false;
        public virtual float JobProgress(int id) => 0f;
        public virtual void JobUse(int id, PlayerAvatar who) { }
        public virtual void JobHold(int id, PlayerAvatar who, bool on) { }
        /// <summary>While you hold this job, your walking keys are poses.</summary>
        public virtual bool JobPoses(int id) => false;
        /// <summary>Somebody picked something up while this order runs. Only on the server.</summary>
        public virtual void Taken(Item what, PlayerAvatar who) { }
        /// <summary>For the automatic player: which job is next. Minus 1: go to the places. Minus 2: somebody else does it. Minus 3: stand and wait.</summary>
        public virtual int NextJob(PlayerAvatar who, int rank) => -1;
        /// <summary>For the automatic player: a thing it should take first, because a person would know which one it is.</summary>
        public virtual Interactable Seek(PlayerAvatar who, int rank) => null;

        /// <summary>Puts items on places that were picked at random, one per place.</summary>
        protected static void Spread(List<Item> items, List<Transform> places)
        {
            for (int i = places.Count - 1; i > 0; i--) { int k = Random.Range(0, i + 1); (places[i], places[k]) = (places[k], places[i]); }
            // Not all in one room: a place in a room that is already used comes last.
            var rooms = new HashSet<int>(); var order = new List<Transform>(); foreach (var p in places) { var r = Map.At(p.position + Vector3.up * 0.3f); if (rooms.Add(r != null ? r.index : 0)) order.Add(p); } foreach (var p in places) if (!order.Contains(p)) order.Add(p);
            for (int i = 0; i < items.Count && i < order.Count; i++) items[i].ServerPlace(order[i].position, order[i].eulerAngles.y + Random.Range(-40f, 40f));
        }
        [Rpc(SendTo.Everyone)] protected void SoundRpc(Unity.Collections.FixedString32Bytes name, Vector3 at, float volume) => Sfx.At(name.ToString(), at, volume);
    }
}
