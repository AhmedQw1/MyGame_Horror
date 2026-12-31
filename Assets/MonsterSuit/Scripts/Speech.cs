using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The voices of the factory. Nobody recorded them: a small machine turns letters into sound, like the voice box of an old toy.
    /// So it can say anything, also the name of a player, and every word stands on the screen while it is said.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Speech : MonoBehaviour
    {
        /// <summary>How somebody sounds: pitch, size of the head, pace, how much the voice wobbles, and how much of it is only breath.</summary>
        public class Tone { public string who = "Merry"; public float pitch = 220f, small = 1.2f, pace = 1f, wobble = 0.05f, breath = 0.05f, loud = 1f; }
        public static readonly Tone Merry = new Tone { who = "Merry", pitch = 232f, small = 1.22f, pace = 1.02f, wobble = 0.06f }, Weak = new Tone { who = "Merry", pitch = 118f, small = 1.12f, pace = 0.66f, wobble = 0.14f, breath = 0.2f }, Paper = new Tone { who = "The drawing", pitch = 355f, small = 1.5f, pace = 1.12f, wobble = 0.09f, breath = 0.5f, loud = 0.7f }, Gerald = new Tone { who = "Gerald", pitch = 92f, small = 0.86f, pace = 0.8f, wobble = 0.03f, breath = 0.15f }, Fan = new Tone { who = "A fan", pitch = 268f, small = 1.32f, pace = 0.92f, wobble = 0.05f, breath = 0.35f, loud = 0.75f }, Coat = new Tone { who = "A coat", pitch = 150f, small = 1f, pace = 0.9f, wobble = 0.02f, breath = 0.9f, loud = 0.6f };

        /// <summary>One sentence on its way. The screen shows as much of it as was said.</summary>
        public class Line
        {
            public string who, text; public float from, seconds, cut = -1; public bool Over => Time.time > from + seconds; public bool Cut => cut >= 0;
            public string Now { get { float t = Mathf.Clamp01(((cut >= 0 ? cut : Time.time) - from) / Mathf.Max(0.1f, seconds)); int n = Mathf.CeilToInt(t * text.Length); return n >= text.Length ? text : text.Substring(0, n) + (cut >= 0 ? "-" : ""); } }
        }
        public static event Action<Line> Said;

        class Play { public Line line; public AudioSource source; public Task<float[]> work; public bool speaker, begun; public Transform on; public float loud; }
        static Speech me; readonly List<Play> live = new List<Play>(); const int Rate = 22050;
        static Speech Me { get { if (me == null) { var g = new GameObject("Voices"); DontDestroyOnLoad(g); me = g.AddComponent<Speech>(); } return me; } }

        /// <summary>Somebody at a place in the world says something.</summary>
        public static Line At(Tone tone, string text, Transform on, float range = 14f) => Me.Begin(tone, text, on, range, false);
        /// <summary>It comes out of every loudspeaker in the building.</summary>
        public static Line Everywhere(Tone tone, string text) => Me.Begin(tone, text, null, 0, true);
        /// <summary>The loudspeakers go dead in the middle of a word.</summary>
        public static void Silence() { if (me == null) return; foreach (var p in me.live) if (p.speaker && !p.line.Over && !p.line.Cut) { p.line.cut = Time.time; if (p.source != null) p.source.Stop(); Sfx.Here("speaker_off", 0.7f); } }
        public static bool Busy { get { if (me == null) return false; foreach (var p in me.live) if (p.speaker && !p.line.Over && !p.line.Cut) return true; return false; } }

        Line Begin(Tone tone, string text, Transform on, float range, bool speaker)
        {
            if (speaker) Silence(); var parts = Parts(text); float ms = 0; foreach (var s in parts) ms += s.ms / tone.pace; var line = new Line { who = tone.who, text = text, from = Time.time, seconds = ms / 1000f + 0.1f }; Said?.Invoke(line);
            var g = new GameObject("Voice of " + tone.who); g.transform.SetParent(transform); if (on != null) g.transform.position = on.position; var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.dopplerLevel = 0; a.spatialBlend = speaker ? 0f : 1f; if (!speaker) { a.minDistance = 1f; a.maxDistance = range; a.rolloffMode = AudioRolloffMode.Linear; }
            if (speaker) { g.AddComponent<AudioHighPassFilter>().cutoffFrequency = 520; g.AddComponent<AudioLowPassFilter>().cutoffFrequency = 3600; g.AddComponent<AudioDistortionFilter>().distortionLevel = 0.32f; var e = g.AddComponent<AudioEchoFilter>(); e.delay = 85; e.decayRatio = 0.22f; e.wetMix = 0.3f; }
            int seed = Environment.TickCount; var t = tone; live.Add(new Play { line = line, source = a, speaker = speaker, on = on, loud = tone.loud, work = Task.Run(() => Make(parts, t, seed, text.EndsWith("?"))) }); return line;
        }

        void Update()
        {
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var p = live[i]; if (p.on != null && p.source != null) p.source.transform.position = p.on.position;
                if (!p.begun && p.work.IsCompleted) { p.begun = true; p.line.from += p.line.Cut ? 0 : Time.time - p.line.from; if (!p.work.IsFaulted && !p.line.Cut) { var data = p.work.Result; var c = AudioClip.Create("Words", data.Length, 1, Rate, false); c.SetData(data, 0); p.source.clip = c; p.source.Play(); } }
                if (p.source != null) p.source.volume = (p.speaker ? 0.34f : 0.75f) * p.loud * Sfx.Level(p.speaker ? Bus.Ambience : Bus.Monsters) * Sfx.Others;
                if (p.begun && (p.line.Over || p.line.Cut) && Time.time > p.line.from + p.line.seconds + 0.6f) { if (p.source != null) { if (p.source.clip != null) Destroy(p.source.clip); Destroy(p.source.gameObject); } live.RemoveAt(i); }
            }
        }

        // ---------- from letters to sounds ----------

        /// <summary>One sound of a word: where the mouth rings, how much voice and how much hiss is in it.</summary>
        struct Bit { public float a, b, c, voice, hiss, at, ms; }
        static Bit V(float a, float b, float c, float ms = 92) => new Bit { a = a, b = b, c = c, voice = 1, ms = ms };
        static Bit S(float hiss, float at, float ms, float voice = 0) => new Bit { a = 300, b = 1500, c = 2500, hiss = hiss, at = at, ms = ms, voice = voice };
        static readonly Bit Gap = new Bit { a = 400, b = 1400, c = 2500, ms = 34 };
        static readonly Dictionary<string, Bit[]> sounds = new Dictionary<string, Bit[]>
        {
            { "a", new[] { V(690, 1660, 2490) } }, { "e", new[] { V(530, 1840, 2480) } }, { "i", new[] { V(390, 1990, 2550) } }, { "o", new[] { V(570, 840, 2410) } }, { "u", new[] { V(640, 1190, 2390) } }, { "EE", new[] { V(270, 2290, 3010, 115) } }, { "OO", new[] { V(300, 870, 2240, 115) } }, { "AY", new[] { V(530, 1840, 2480, 70), V(290, 2250, 2900, 70) } }, { "EYE", new[] { V(730, 1090, 2440, 80), V(300, 2200, 2900, 70) } }, { "OW", new[] { V(730, 1090, 2440, 80), V(320, 900, 2300, 65) } }, { "OH", new[] { V(520, 880, 2400, 80), V(330, 850, 2300, 55) } }, { "ER", new[] { V(490, 1350, 1690, 110) } }, { "AH", new[] { V(730, 1090, 2440, 120) } }, { "OR", new[] { V(520, 860, 2300, 95), V(440, 1200, 1700, 45) } },
            { "l", new[] { V(360, 1300, 2700, 62) } }, { "r", new[] { V(420, 1250, 1600, 62) } }, { "m", new[] { new Bit { a = 250, b = 1000, c = 2200, voice = 0.55f, ms = 72 } } }, { "n", new[] { new Bit { a = 280, b = 1700, c = 2600, voice = 0.55f, ms = 64 } } }, { "w", new[] { V(300, 650, 2200, 58) } }, { "y", new[] { V(280, 2250, 2950, 50) } },
            { "b", new[] { Gap, V(300, 900, 2300, 26) } }, { "d", new[] { Gap, S(0.25f, 3200, 24, 0.8f) } }, { "g", new[] { Gap, S(0.3f, 1700, 28, 0.8f) } }, { "p", new[] { Gap, S(0.7f, 1000, 28) } }, { "t", new[] { Gap, S(0.9f, 4200, 30) } }, { "k", new[] { Gap, S(0.8f, 1900, 36) } }, { "s", new[] { S(0.75f, 5600, 92) } }, { "z", new[] { S(0.45f, 5200, 74, 0.5f) } }, { "f", new[] { S(0.4f, 4200, 78) } }, { "v", new[] { S(0.22f, 3600, 58, 0.6f) } }, { "h", new[] { S(0.4f, 1500, 52) } }, { "SH", new[] { S(0.8f, 2700, 100) } }, { "TH", new[] { S(0.3f, 4800, 56, 0.35f) } }, { "CH", new[] { Gap, S(0.85f, 2900, 72) } }, { "j", new[] { Gap, S(0.5f, 2700, 56, 0.6f) } },
        };
        static readonly (string from, string to)[] rules = { ("tion", "SH u n"), ("ough", "OH"), ("augh", "AH f"), ("igh", "EYE"), ("eigh", "AY"), ("qu", "k w"), ("ee", "EE"), ("ea", "EE"), ("oo", "OO"), ("ou", "OW"), ("ow", "OH"), ("ay", "AY"), ("ai", "AY"), ("oa", "OH"), ("ey", "EE"), ("th", "TH"), ("sh", "SH"), ("ch", "CH"), ("ck", "k"), ("ph", "f"), ("wh", "w"), ("er", "ER"), ("ir", "ER"), ("ur", "ER"), ("ar", "AH r"), ("or", "OR"), ("al", "OH l"), ("au", "OH"), ("aw", "OH"), ("kn", "n"), ("wr", "r"), ("ll", "l"), ("ss", "s"), ("tt", "t"), ("pp", "p"), ("nn", "n"), ("mm", "m"), ("rr", "r"), ("dd", "d"), ("bb", "b"), ("gg", "g"), ("ff", "f"), ("zz", "z") };
        static readonly string[] digits = { "zeero", "wun", "too", "three", "for", "five", "six", "seven", "ayt", "nine" }; static readonly Dictionary<string, string> odd = new Dictionary<string, string> { { "the", "TH u" }, { "you", "y OO" }, { "your", "y OR" }, { "one", "w u n" }, { "two", "t OO" }, { "are", "AH r" }, { "is", "i z" }, { "was", "w o z" }, { "of", "o v" }, { "to", "t OO" }, { "do", "d OO" }, { "eye", "EYE" }, { "eyes", "EYE z" }, { "nose", "n OH z" }, { "me", "m EE" }, { "he", "h EE" }, { "we", "w EE" }, { "be", "b EE" }, { "she", "SH EE" }, { "i", "EYE" }, { "a", "u" }, { "my", "m EYE" }, { "by", "b EYE" }, { "no", "n OH" }, { "go", "g OH" }, { "so", "s OH" }, { "who", "h OO" }, { "have", "h a v" }, { "some", "s u m" }, { "come", "k u m" }, { "what", "w o t" }, { "there", "TH AY r" }, { "please", "p l EE z" }, { "people", "p EE p l" }, { "said", "s e d" }, { "door", "d OR" }, { "mister", "m i s t ER" }, { "mr", "m i s t ER" } };

        static List<Bit> Parts(string text)
        {
            var list = new List<Bit>(); void Rest(float ms) => list.Add(new Bit { a = 500, b = 1500, c = 2500, ms = ms }); string word = ""; int n = 0;
            void End()
            {
                if (word.Length == 0) return; n++; string sound; if (!odd.TryGetValue(word, out sound))
                {
                    sound = ""; int i = 0; bool mute = word.Length > 3 && word.EndsWith("e") && "aeiou".IndexOf(word[word.Length - 2]) < 0; string w = mute ? word.Substring(0, word.Length - 1) : word;
                    while (i < w.Length) { bool hit = false; foreach (var (from, to) in rules) if (string.CompareOrdinal(w, i, from, 0, from.Length) == 0) { sound += to + " "; i += from.Length; hit = true; break; } if (hit) continue; char c = w[i]; char next = i + 1 < w.Length ? w[i + 1] : ' '; if (mute && i == w.Length - 2 && "aiou".IndexOf(c) >= 0) sound += c == 'a' ? "AY " : c == 'i' ? "EYE " : c == 'o' ? "OH " : "OO "; else if (c == 'c') sound += "ei".IndexOf(next) >= 0 ? "s " : "k "; else if (c == 'x') sound += "k s "; else if (c == 'y') sound += i == w.Length - 1 ? "EE " : i == 0 ? "y " : "i "; else if (c >= 'a' && c <= 'z') sound += c + " "; i++; }
                }
                foreach (var s in sound.Split(' ')) if (s.Length > 0 && sounds.TryGetValue(s, out var bits)) list.AddRange(bits); word = "";
            }
            foreach (char raw in text.ToLowerInvariant()) { char c = raw; if (c >= 'a' && c <= 'z') word += c; else if (c == '\'') continue; else if (c >= '0' && c <= '9') { End(); word = digits[c - '0']; End(); Rest(30); } else { End(); Rest(c == ' ' ? 30 : c == ',' || c == ':' ? 170 : c == '.' || c == '!' || c == '?' ? 260 : 60); } } End(); Rest(80); return list;
        }

        /// <summary>A throat that buzzes, a mouth with three resonances, and some hiss. Runs on another core, so nothing stutters.</summary>
        static float[] Make(List<Bit> parts, Tone tone, int seed, bool asks)
        {
            float total = 0; foreach (var p in parts) total += p.ms; var result = new float[(int)(total / tone.pace / 1000f * Rate) + Rate / 10]; var rnd = new System.Random(seed); float phase = 0, last = 0, voice = 0, hiss = 0, at = 3000, f1 = 500, f2 = 1500, f3 = 2500, pitch = tone.pitch, lift = 1f; var y = new float[8]; var k = new float[12]; int n = 0; double time = 0; float peak = 0.001f, done = 0;
            void Res(int i, float f, float width) { float r = Mathf.Exp(-Mathf.PI * width / Rate); k[i * 3] = 1 - r; k[i * 3 + 1] = 2 * r * Mathf.Cos(2 * Mathf.PI * Mathf.Min(f, 10000f) / Rate); k[i * 3 + 2] = -r * r; } float Ring(int i, float x) { float v = k[i * 3] * x + k[i * 3 + 1] * y[i * 2] + k[i * 3 + 2] * y[i * 2 + 1]; y[i * 2 + 1] = y[i * 2]; y[i * 2] = v; return v; }
            foreach (var p in parts)
            {
                int count = (int)(p.ms / tone.pace / 1000f * Rate); if (p.voice > 0.9f && rnd.NextDouble() < 0.3) lift = 0.9f + (float)rnd.NextDouble() * 0.36f; done += p.ms; float part = done / total, melody = asks ? Mathf.Lerp(0.95f, 1.28f, Mathf.Pow(part, 4)) : Mathf.Lerp(1.08f, 0.86f, part);
                for (int i = 0; i < count && n < result.Length; i++, n++)
                {
                    if ((i & 31) == 0) { f1 = Mathf.Lerp(f1, p.a * tone.small, 0.13f); f2 = Mathf.Lerp(f2, p.b * tone.small, 0.13f); f3 = Mathf.Lerp(f3, p.c * tone.small, 0.13f); at = Mathf.Lerp(at, p.at > 0 ? p.at : at, 0.4f); Res(0, f1, 90); Res(1, f2, 120); Res(2, f3, 190); Res(3, at, 1100); }
                    voice = Mathf.Lerp(voice, p.voice, 0.006f); hiss = Mathf.Lerp(hiss, p.hiss, 0.01f); time += 1.0 / Rate; pitch = Mathf.Lerp(pitch, tone.pitch * lift * melody, 0.0009f); float f = pitch * (1f + tone.wobble * Mathf.Sin((float)(time * 2 * Math.PI * 5.6)) + tone.wobble * 0.5f * Mathf.Sin((float)(time * 2 * Math.PI * 13.1)));
                    phase += f / Rate; if (phase >= 1) phase -= 1; float pulse = phase < 0.62f ? Mathf.Sin(Mathf.PI * phase / 0.62f) : 0; pulse *= pulse; float buzz = (pulse - last) * 9f; last = pulse; float noise = (float)rnd.NextDouble() * 2 - 1; float x = (buzz * (1 - tone.breath * 0.8f) + noise * tone.breath * 0.55f) * voice;
                    float v = Ring(0, x) * 1.0f - Ring(1, x) * 0.75f + Ring(2, x) * 0.5f + Ring(3, noise * hiss) * 0.85f; result[n] = v; peak = Mathf.Max(peak, Mathf.Abs(v));
                }
            }
            for (int i = 0; i < result.Length; i++) result[i] = (float)Math.Tanh(result[i] / peak * 2.1f) * 0.8f; return result;
        }
    }
}
