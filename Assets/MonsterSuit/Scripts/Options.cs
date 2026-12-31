using System;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Somebody you never want to play with again.</summary>
    [Serializable] public class Blocked_ { public string id = "", name = ""; }

    /// <summary>Everything the player can change in the settings. Saved as one small text file next to the game's other data.</summary>
    [Serializable]
    public class OptionData
    {
        // graphics
        public int preset = 2, window = 0, width, height, frames = 0, scaler = 1, smooth = 2, textures = 2, shadows = 2, fog = 2, mirrors = 1, contact = 1, bounce = 1;
        public bool vsync = true;
        public float scale = 1f, brightness = 0.5f, view = 75f, blur = 0f, grain = 0.5f;
        // audio
        public float master = 0.9f, effects = 1f, monsters = 1f, ambience = 0.8f, music = 0.8f;
        public bool quietAway = true, hushHears = true;
        // controls
        public float mouse = 0.5f, stick = 0.5f; public bool invert, holdCrouch = true, holdRun = true, rumble = true; public string keys = "";
        // gameplay and comfort
        public float bob = 0.7f, shake = 1f, textSize = 0.5f; public bool help = true, marks = true, marksKnown = false, captions = true, soundCaptions = false, calmLights = false, softScares = false, dot = true, dyeNames = true;
        public string name = "";
        /// <summary>Golden buttons that were found, one bit for each, and what you wear on your head because of them.</summary>
        public int buttons, wear;
        /// <summary>The old reels you have seen and the awards you got, one bit for each.</summary>
        public int reels, awards;
        public bool taught;
        /// <summary>How often each short explanation was shown, like "steps:1;hook:2". So nobody is taught the same thing again and again.</summary>
        public string knows = "";
        public int Knows(string id) { foreach (var s in knows.Split(';')) if (s.StartsWith(id + ":", StringComparison.Ordinal)) return int.TryParse(s.Substring(id.Length + 1), out int n) ? n : 0; return 0; }
        public void Learnt(string id) { int n = Knows(id); var all = new List<string>(knows.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)); all.RemoveAll(s => s.StartsWith(id + ":", StringComparison.Ordinal)); all.Add(id + ":" + (n + 1)); knows = string.Join(";", all); }
        /// <summary>The first lesson and all short explanations from the beginning.</summary>
        public void Forget() { taught = false; marksKnown = false; knows = ""; }
        /// <summary>For which version these settings were written. 0 is everything before 0.6.0.</summary>
        public int written;
        // playing together
        /// <summary>How others know you: a number made up on the first start. See Card.</summary>
        public string id = ""; public int color; public List<Blocked_> blocked = new List<Blocked_>(); public bool links;
        /// <summary>The last room you opened, so the next one starts the same.</summary>
        public string roomMap = ""; public int roomLevel = 1, roomCap = 4; public bool roomOpen, roomLan, roomLate = true, roomEars = true;
        /// <summary>0 off, 1 while you hold the key, 2 always open.</summary>
        public int voice = 1; public float voices = 1f, mic = 0.5f, gate = 0.35f; public string micName = "";

        public OptionData Copy() => (OptionData)MemberwiseClone();
    }

    [NoAutoStaticsCleanup]
    public static class Options
    {
        static OptionData now;
        /// <summary>Automatic tests never read or write the player's own settings.</summary>
        public static bool Untouched;
        public static event Action Changed;
        static string File => Path.Combine(Application.persistentDataPath, "settings.json");

        public static OptionData Now
        {
            get
            {
                if (now != null) return now;
                now = new OptionData(); if (!Untouched) Adopt();
                try { if (!Untouched && System.IO.File.Exists(File)) JsonUtility.FromJsonOverwrite(System.IO.File.ReadAllText(File), now); else Preset(now, Guess()); }
                catch (Exception e) { Debug.LogWarning("Settings could not be read, starting fresh. " + e.Message); now = new OptionData(); }
                // Until 0.6.0 hints were off on Normal, and most people never found the switch. They are switched on once. Whoever switches them off after that keeps it that way.
                // In 0.6.1 captions became two switches. What people say is on for everybody, the sounds are off once: they told you where he is, through every wall.
                if (now.written < 61) { if (now.written < 60) { now.help = true; now.dyeNames = true; } now.captions = true; now.soundCaptions = false; now.written = 61; if (!Untouched) Save(); }
                return now;
            }
        }

        /// <summary>Up to 0.4.0 the game had no name of its own, and Windows kept the settings in another folder. They are copied once.</summary>
        static void Adopt()
        {
            try { string old = Path.Combine(Application.persistentDataPath, "..", "..", "DefaultCompany", "My project", "settings.json"); if (!System.IO.File.Exists(File) && System.IO.File.Exists(old)) System.IO.File.Copy(old, File); } catch (Exception e) { Debug.LogWarning("The old settings could not be copied. " + e.Message); }
        }

        public static void Save()
        {
            if (Untouched) return;
            try { System.IO.File.WriteAllText(File, JsonUtility.ToJson(Now, true)); } catch (Exception e) { Debug.LogWarning("Settings could not be saved. " + e.Message); }
        }

        /// <summary>Call after changing something: applies it at once and writes it down.</summary>
        public static void Touch() { Changed?.Invoke(); Save(); }

        /// <summary>A first guess from the graphics card, so nobody starts with a slide show.</summary>
        static int Guess()
        {
            int mb = SystemInfo.graphicsMemorySize;
            return mb < 3000 ? 0 : mb < 5500 ? 1 : mb < 9000 ? 2 : 3;
        }

        /// <summary>Fills in the single graphics choices that belong to a preset.</summary>
        public static void Preset(OptionData o, int p)
        {
            o.preset = p; if (p > 3) return;
            o.scale = new[] { 0.67f, 0.77f, 1f, 1f }[p]; o.scaler = p < 2 ? 1 : 0; o.smooth = p == 0 ? 1 : p == 3 ? 3 : 2; o.textures = p == 0 ? 0 : p == 1 ? 1 : 2;
            o.shadows = p; o.fog = p; o.mirrors = p < 2 ? 0 : p - 1; o.contact = p == 0 ? 0 : p == 3 ? 2 : 1; o.bounce = 1;
        }

        /// <summary>Which part of the settings goes back to how it was: 0 graphics, 1 audio, 2 controls, 3 gameplay, 4 friends.</summary>
        public static void Reset(int page)
        {
            var o = Now; var d = new OptionData();
            if (page == 0) { Preset(o, Guess()); o.window = d.window; o.width = o.height = 0; o.frames = d.frames; o.vsync = d.vsync; o.brightness = d.brightness; o.view = d.view; o.blur = d.blur; o.grain = d.grain; }
            if (page == 1) { o.master = d.master; o.effects = d.effects; o.monsters = d.monsters; o.ambience = d.ambience; o.music = d.music; o.captions = d.captions; o.soundCaptions = d.soundCaptions; o.quietAway = d.quietAway; o.hushHears = d.hushHears; }
            if (page == 2) { o.mouse = d.mouse; o.stick = d.stick; o.invert = d.invert; o.holdCrouch = d.holdCrouch; o.holdRun = d.holdRun; o.rumble = d.rumble; o.keys = ""; Keys.Load(); }
            if (page == 3) { o.bob = d.bob; o.shake = d.shake; o.textSize = d.textSize; o.help = d.help; o.marks = d.marks; o.calmLights = d.calmLights; o.softScares = d.softScares; o.dot = d.dot; o.dyeNames = d.dyeNames; }
            if (page == 4) { o.voice = d.voice; o.voices = d.voices; o.mic = d.mic; o.gate = d.gate; o.micName = d.micName; if (o.links) { o.links = false; Doorbell.Register(false); } }
            Touch();
        }
    }
}
