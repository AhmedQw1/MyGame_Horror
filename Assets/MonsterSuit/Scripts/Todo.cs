using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// What one player should do right now: what, where, and how. Everything that explains a job reads it: the line on the screen, the work order,
    /// the factory map, the list of friends and the reminders. So they can never say different things.
    /// </summary>
    public class Todo
    {
        /// <summary>Starts with a verb and uses simple words. How to do it is one or two short sentences.</summary>
        public string text = "", how = "";
        /// <summary>Something that changes all the time, like a percentage. The line on the screen does not come back for it.</summary>
        public string live = "";
        /// <summary>The same step as others see it, after the name: "looks for the battery".</summary>
        public string brief = "";
        /// <summary>The small picture on the work order. The files are in Resources/Pictures/Things.</summary>
        public string pic = "";
        /// <summary>One more line that matters now, like who is still missing.</summary>
        public string note = "";
        /// <summary>The names of the rooms. More than one means: one of these.</summary>
        public readonly List<string> rooms = new List<string>();
        public string Text => live.Length > 0 ? text + "  " + live : text;
        public string Where { get { string s = ""; foreach (var r in rooms) s += (s.Length > 0 ? "  or  " : "") + Map.Label(r); return s; } }
        /// <summary>How to get there, for rooms that you do not find on the ground floor.</summary>
        public string Way => rooms.Count == 1 ? Map.Way(rooms[0]) : "";
        public bool Empty => text.Length == 0;
        /// <summary>Without the count at the end, to be said out loud.</summary>
        public string Said => Regex.Replace(text, @"\s*\([^)]*\)", "").Trim();

        public Todo Clear() { text = how = live = brief = pic = note = ""; rooms.Clear(); return this; }
        public Todo Do(string text, string how, string pic, string brief) { this.text = text; this.how = how; this.pic = pic; this.brief = brief; return this; }
        public Todo In(params string[] names) { rooms.Clear(); rooms.AddRange(names); return this; }
        /// <summary>The room in which this place is.</summary>
        public Todo At(Vector3 p) { rooms.Clear(); var r = Map.At(p + Vector3.up * 0.3f); if (r == null) return this; rooms.Add(r.secret && r.name != "Entry" ? "Machines" : r.name); return this; }
        /// <summary>
        /// Something that lies in one of many places. It names the room and never the exact spot, so there is still something to search.
        /// On Hard it names three rooms, and one of them is right. What somebody has put down is where they put it.
        /// </summary>
        public Todo Search(Vector3 at, IEnumerable<Transform> places, int salt)
        {
            At(at); if (rooms.Count == 0 || Crew.Me == null || Crew.Me.State.level != Level.Hard || places == null) return this; bool dropped = true; var others = new List<string>();
            foreach (var p in places) { if (p == null) continue; if ((p.position - at).sqrMagnitude < 0.3f) dropped = false; var r = Map.At(p.position + Vector3.up * 0.3f); if (r != null && !r.secret && r.name != rooms[0] && !others.Contains(r.name)) others.Add(r.name); }
            if (dropped) return this; int seed = salt * 7919 + (int)(GameDirector.Instance.StartedAt.Value * 7.0) % 9973; int Mix(string n) { int h = seed; foreach (char c in n) h = (h * 31 + c) % 100003; return Mathf.Abs(h); }
            others.Sort((a, b) => Mix(a).CompareTo(Mix(b))); for (int i = 0; i < 2 && i < others.Count; i++) rooms.Add(others[i]); rooms.Sort((a, b) => Map.No(a).CompareTo(Map.No(b))); return this;
        }

        /// <summary>
        /// Which of the things that are still open belongs to this player, so that friends do not all look for the same one. Everybody first gets the one
        /// with their own number, then the rest is shared out. When somebody finishes theirs, the others keep what they were doing.
        /// </summary>
        public static int Share(List<int> open, PlayerAvatar me)
        {
            if (open.Count == 0) return -1; var crew = PlayerAvatar.Players.FindAll(p => p.State.Value == Fate.Free || p == me); crew.Sort((a, b) => a.Number.Value.CompareTo(b.Number.Value)); var left = new List<int>(open); var got = new int[crew.Count];
            for (int i = 0; i < crew.Count; i++) { got[i] = -1; if (left.Remove(i)) got[i] = i; } for (int i = 0; i < crew.Count; i++) if (got[i] < 0) { if (left.Count > 0) { got[i] = left[0]; left.RemoveAt(0); } else got[i] = open[i % open.Count]; if (crew[i] == me) return got[i]; }
            int mine = crew.IndexOf(me); return mine >= 0 ? got[mine] : open[0];
        }
        /// <summary>The place of this player among those who are free: 0 for the first.</summary>
        public static int Rank(PlayerAvatar me) { int n = 0; foreach (var p in PlayerAvatar.Players) if (p != me && p.State.Value == Fate.Free && p.Number.Value < me.Number.Value) n++; return n; }
        /// <summary>A friend has the important thing. There is always something useful left to do.</summary>
        public Todo Guard(PlayerAvatar who, string what, string pic) => Do("Go with " + who.Called + " and keep watch", who.Called + " " + what + ". Warn them when he comes, and open the doors.", pic, "keeps watch");
    }
}
