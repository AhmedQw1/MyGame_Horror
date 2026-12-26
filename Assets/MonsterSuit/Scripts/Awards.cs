using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>What everybody remembers about the night. One line for each of you.</summary>
    public static class Awards
    {
        public static List<(string who, string what)> Make()
        {
            var all = PlayerAvatar.Players; var list = new List<(float worth, PlayerAvatar who, string what)>(); if (all.Count == 0) return new List<(string, string)>(); void Add(PlayerAvatar p, float worth, string what) => list.Add((worth, p, what)); float most = 0, least = float.MaxValue; foreach (var p in all) { most = Mathf.Max(most, p.Meters.Value); least = Mathf.Min(least, p.Meters.Value); }
            foreach (var p in all)
            {
                if (p.Hugs.Value > 0) Add(p, 40 + p.Hugs.Value * 12, p.Hugs.Value == 1 ? "Hugged by a monster, and nobody took a picture" : "Most hugged by a monster, " + p.Hugs.Value + " times"); if (p.Falls.Value > 1) Add(p, 30 + p.Falls.Value * 6, "Fell over " + p.Falls.Value + " times"); if (p.Bumps.Value > 0) Add(p, 32 + p.Bumps.Value * 8, "Argued with " + (p.Bumps.Value == 1 ? "a door frame" : p.Bumps.Value + " door frames") + " and lost"); if (p.Tall.Value > 40) Add(p, 34 + p.Tall.Value * 0.12f, "Biggest head of the crew, for " + Span(p.Tall.Value)); if (p.Hid.Value > 45) Add(p, 28 + p.Hid.Value * 0.16f, "Knows the lockers by name, " + Span(p.Hid.Value) + " inside"); if (p.Jobs.Value > 5) Add(p, 26 + p.Jobs.Value * 1.5f, "Did the work, " + p.Jobs.Value + " times, and nobody noticed"); if (p.Stain.Value > 0) Add(p, 45, "Still " + new[] { "red", "blue", "yellow", "green" }[(p.Stain.Value - 1) % 4]); if (p.Meters.Value >= most && most > 300) Add(p, 27, "Walked " + p.Meters.Value + " meters to end up here"); if (all.Count > 1 && p.Meters.Value <= least) Add(p, 29, "Did nothing, looked good"); Add(p, 1, "Was there. Probably");
            }
            list.Sort((x, y) => y.worth.CompareTo(x.worth)); var result = new List<(string, string)>(); var had = new Dictionary<PlayerAvatar, int>(); int each = all.Count == 1 ? 3 : all.Count == 2 ? 2 : 1; for (int round = 1; round <= each; round++) foreach (var (worth, who, what) in list) { had.TryGetValue(who, out int n); if (n >= round || n > 0 && worth < 2 || result.Contains((who.Called, what))) continue; had[who] = n + 1; result.Add((who.Called, what)); } return result;
        }
        static readonly string[] kinds = { "Hugged", "Most hugged", "Fell", "Argued", "Biggest", "Knows", "Did the work", "Still", "Walked", "Did nothing", "Was there" };
        /// <summary>Remembers what you got, for the collection.</summary>
        public static void Keep(string what) { for (int i = 0; i < kinds.Length; i++) if (what.StartsWith(kinds[i])) Options.Now.awards |= 1 << i; }
        static int Bits(int v, int of) { int n = 0; for (int i = 0; i < of; i++) n += v >> i & 1; return n; }
        /// <summary>Everything that stays yours from night to night, in one line.</summary>
        public static string Collection => "Golden buttons " + ButtonQuest.Count + " of 12,  reels " + Bits(Options.Now.reels, 9) + " of 9,  awards " + Bits(Options.Now.awards, kinds.Length) + " of " + kinds.Length;
        static string Span(int s) => s < 90 ? s + " seconds" : Mathf.RoundToInt(s / 60f) + " minutes";
    }
}
