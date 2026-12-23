using System;
using System.Collections.Generic;
using System.Text;

namespace MonsterSuit
{
    /// <summary>
    /// Makes sure that a name is short, readable and not an insult. The host cleans every name before anyone sees it, and every player cleans it again,
    /// so a changed copy of the game cannot push anything onto your screen.
    /// </summary>
    public static class Names
    {
        public const int Most = 14;
        // The words are turned by thirteen letters, so nobody has to read them here. Add your own the same way.
        static readonly string[] anywhere = Turn("shpx avttre avttn snttbg juber ovgpu chffl uvgyre nffubyr cravf intvan cbea jrgonpx genaal"), first = Turn("fuvg phag fyhg anmv ergneq xvxr wvmm qvyqb"), alone = Turn("nff qvpx pbpx phz snt fcvp pbba encr encvfg gvg gvgf nany puvax cnxv tbbx urvy");
        static readonly Dictionary<string, string> known = new Dictionary<string, string>();

        static string[] Turn(string s) { var b = new StringBuilder(); foreach (char c in s) b.Append(c >= 'a' && c <= 'z' ? (char)((c - 'a' + 13) % 26 + 'a') : c); return b.ToString().Split(' '); }

        /// <summary>The name as it may be shown, or nothing when there is nothing left of it.</summary>
        public static string Clean(string raw)
        {
            raw ??= ""; if (known.TryGetValue(raw, out var done)) return done; var b = new StringBuilder(); bool gap = false;
            foreach (char c in raw)
            {
                // No line breaks, no text commands of the engine, no signs that turn the writing around.
                if (char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == '\'') { if (gap && b.Length > 0) b.Append(' '); gap = false; b.Append(c); } else if (char.IsWhiteSpace(c)) gap = true; if (b.Length >= Most) break;
            }
            string s = b.Length > Most ? b.ToString(0, Most) : b.ToString(); if (Rude(s)) s = ""; if (known.Count > 200) known.Clear(); known[raw] = s; return s;
        }

        /// <summary>Looks through numbers and signs that stand for letters, and through repeated letters.</summary>
        public static bool Rude(string s)
        {
            string plain = Plain(s, false), one = Plain(s, true); foreach (var w in anywhere) if (plain.Replace(" ", "").Contains(w) || one.Replace(" ", "").Contains(Once(w))) return true;
            foreach (var word in (plain + " " + one).Split(' ')) { foreach (var w in first) if (word.StartsWith(w, StringComparison.Ordinal)) return true; foreach (var w in alone) if (word == w) return true; } return false;
        }
        static string Once(string w) { var b = new StringBuilder(); foreach (char c in w) if (b.Length == 0 || b[b.Length - 1] != c) b.Append(c); return b.ToString(); }
        static string Plain(string s, bool once)
        {
            const string from = "0134578@$!", to = "oieastbasi"; var b = new StringBuilder(); foreach (char q in s.ToLowerInvariant().Normalize(NormalizationForm.FormD)) { char c = q; int k = from.IndexOf(c); if (k >= 0) c = to[k]; if (c == ' ') { b.Append(' '); continue; } if (c < 'a' || c > 'z') continue; if (once && b.Length > 0 && b[b.Length - 1] == c) continue; b.Append(c); } return b.ToString();
        }
    }
}
