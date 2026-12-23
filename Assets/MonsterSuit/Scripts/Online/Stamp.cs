using System;
using System.Text;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Which game this is. Two players can only meet when both have exactly the same one.</summary>
    public static class Stamp
    {
        /// <summary>Raise this whenever the messages between the computers change.</summary>
        public const int Protocol = 2;
        public static string Version => AutoTest.Arg("-msversion") ?? Application.version;
        /// <summary>Different for every export. Empty in the editor, which may join everything of the same version.</summary>
        public static string Build { get { string b = AutoTest.Arg("-msbuild"); if (b != null) return b; b = Application.isEditor ? "" : Application.buildGUID; return b != null && b.Length > 6 ? b.Substring(0, 6) : ""; } }
        /// <summary>For the menu, so that friends can compare it.</summary>
        public static string Shown => "Version " + Version + (Build.Length > 0 ? " (" + Build + ")" : "");
        /// <summary>What public lists are searched by.</summary>
        public static string Key => Protocol + "/" + Version + "/" + Build;

        /// <summary>Why this player cannot come in, or null when the games are the same.</summary>
        public static string Differs(int protocol, string version, string build)
        {
            if (protocol == Protocol && version == Version && (build == Build || string.IsNullOrEmpty(build) || Build.Length == 0)) return null;
            return "Your game is not the same as the one of the host. You have version " + version + (string.IsNullOrEmpty(build) ? "" : " (" + build + ")") + ", the host has " + Version + (Build.Length > 0 ? " (" + Build + ")" : "") + ". Everybody needs the same download.";
        }
    }

    /// <summary>What a computer says about itself before it is let in.</summary>
    [Serializable]
    public class Hello
    {
        public int protocol = Stamp.Protocol; public string version = "", build = "", id = "", name = "", ticket = ""; public int color;
        public byte[] Pack() => Encoding.UTF8.GetBytes(JsonUtility.ToJson(this));
        /// <summary>Null when it is not readable. Whoever sends rubbish does not get in.</summary>
        public static Hello Read(byte[] data)
        {
            if (data == null || data.Length == 0 || data.Length > 1024) return null; try { var h = JsonUtility.FromJson<Hello>(Encoding.UTF8.GetString(data)); if (h == null || string.IsNullOrEmpty(h.id) || h.id.Length > 40 || (h.ticket ?? "").Length > 40 || (h.name ?? "").Length > 64) return null; h.version ??= ""; h.build ??= ""; h.name ??= ""; h.ticket ??= ""; return h; } catch (Exception) { return null; }
        }
    }

    /// <summary>Codes and links. A link is just the code with a word in front, so it also works when it is pasted as text.</summary>
    public static class Invite
    {
        public const string Scheme = "monstersuit";
        public static string Link(string code) => Scheme + "://join/" + code;
        public static string Text(string code, string map) => "Come and work the night shift with me in Monster Suit: " + map + ".\nRoom code: " + code + "\n" + Link(code) + "\nStart the game, choose \"Play with friends\", and paste this.";
        public static bool IsAddress(string s) => s != null && (s.IndexOf('.') >= 0 || s.IndexOf(':') >= 0);

        /// <summary>Finds the code in whatever was typed or pasted: a code, a link, an address, or the whole invitation.</summary>
        public static string Read(string s)
        {
            s = (s ?? "").Trim(); if (s.Length == 0 || s.Length > 600) return ""; int at = s.IndexOf(Scheme + "://", StringComparison.OrdinalIgnoreCase);
            if (at >= 0) { s = s.Substring(at + Scheme.Length + 3); if (s.StartsWith("join/", StringComparison.OrdinalIgnoreCase)) s = s.Substring(5); int end = s.IndexOfAny(new[] { ' ', '\n', '\r', '\t', '/', '?', '"' }); if (end >= 0) s = s.Substring(0, end); }
            else { at = s.IndexOf("code:", StringComparison.OrdinalIgnoreCase); if (at >= 0) { s = s.Substring(at + 5).Trim(); int end = s.IndexOfAny(new[] { ' ', '\n', '\r', '\t' }); if (end >= 0) s = s.Substring(0, end); } }
            if (IsAddress(s)) { foreach (char c in s) if (!char.IsDigit(c) && c != '.' && c != ':') return ""; return s; } var b = new StringBuilder(); foreach (char c in s.ToUpperInvariant()) if (c >= 'A' && c <= 'Z' || c >= '0' && c <= '9') b.Append(c); else if (c != ' ' && c != '-') return ""; return b.Length >= 5 && b.Length <= 12 ? b.ToString() : "";
        }
    }
}
