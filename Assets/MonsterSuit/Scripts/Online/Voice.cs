using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Talking to each other, as far as a voice carries. It travels over the same line as the game, so it needs no second service and also works at home
    /// without the internet. The host passes on a voice only to those who are close enough, and Mr. Hush hears it as well.
    /// Your microphone is only open while you are with others and voice is switched on.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Voice : MonoBehaviour
    {
        public static Voice Me { get; private set; }
        public const int Rate = 16000, Block = 640; /* 40 ms */ public const float Range = 24f; const string Msg = "ms.voice"; const int Bytes = Block / 2 + 4;
        /// <summary>True while your own voice goes out.</summary>
        public bool Talking { get; private set; }
        /// <summary>How loud your microphone is right now, from 0 to 1.</summary>
        public float Level { get; private set; }
        public bool Open => clip != null || Fake != null;
        /// <summary>Set by the automatic test instead of a microphone: fills one block of sound.</summary>
        public Action<float[]> Fake;
        public string Trouble { get; private set; } = "";

        NetworkManager net; AudioClip clip; string device; int read; readonly float[] block = new float[Block]; readonly byte[] packed = new byte[Bytes]; float hang, retry, fakeAt; byte seq; ushort life; readonly Speaker[] speakers = new Speaker[4]; readonly float[] noisy = new float[4]; readonly HashSet<int> muted = new HashSet<int>(); readonly float[] flood = new float[4];
        static OptionData O => Options.Now;

        void Awake() => Me = this;
        public void Register(NetworkManager n) { net = n; net.CustomMessagingManager.RegisterNamedMessageHandler(Msg, OnVoice); muted.Clear(); }

        // ---------- who you want to hear ----------

        public bool Muted(int number) => muted.Contains(number) || Crew.Me.Of(number) is Mate m && Card.Blocked(m.id);
        public void Mute(int number, bool on) { if (on) muted.Add(number); else muted.Remove(number); }
        /// <summary>Somebody's voice came in just now.</summary>
        public bool Hears(int number) => number >= 0 && number < 4 && (number == Crew.Me.MyNumber ? Talking : speakers[number] != null && speakers[number].Active);
        public Speaker Of(int number) => speakers[number];

        // ---------- your microphone ----------

        bool Wanted => O.voice > 0 && net != null && net.IsListening && !net.ShutdownInProgress && Crew.Me != null && Crew.Me.In && Crew.Me.Several && Session.Step != Step.Leaving;
        void Update()
        {
            foreach (var s in speakers) s?.Tick(); if (!Wanted) { Shut(); return; } if (Fake != null) { if (Time.realtimeSinceStartup < fakeAt) return; if (fakeAt == 0 || Time.realtimeSinceStartup - fakeAt > 0.5f) fakeAt = Time.realtimeSinceStartup; fakeAt += Block / (float)Rate; Fake(block); Out(true); return; }
            if (clip == null || device != O.micName) { if (Time.realtimeSinceStartup < retry) return; retry = Time.realtimeSinceStartup + 5f; OpenMic(); if (clip == null) return; }
            int at = Microphone.GetPosition(Name); if (at < 0 || !Microphone.IsRecording(Name)) { Shut(); return; } int have = (at - read + clip.samples) % clip.samples; if (have > Rate / 2) { read = (at - Block + clip.samples) % clip.samples; have = Block; }
            bool key = O.voice == 2 || Keys.Talk.IsPressed() && !Typing; for (int k = 0; have >= Block && k < 6; k++, have -= Block) { clip.GetData(block, read); read = (read + Block) % clip.samples; Out(key); }
        }
        /// <summary>Somebody types into a text field, so the talk key is just a letter.</summary>
        public static bool Typing { get; private set; }
        public static void Watch(UnityEngine.UIElements.TextField f) { f.RegisterCallback<UnityEngine.UIElements.FocusInEvent>(_ => Typing = true); f.RegisterCallback<UnityEngine.UIElements.FocusOutEvent>(_ => Typing = false); f.RegisterCallback<UnityEngine.UIElements.DetachFromPanelEvent>(_ => Typing = false); }
        string Name => string.IsNullOrEmpty(device) ? null : device;
        void OpenMic()
        {
            Shut(); device = O.micName; if (Microphone.devices.Length == 0) { Trouble = "No microphone found"; return; } if (!string.IsNullOrEmpty(device) && Array.IndexOf(Microphone.devices, device) < 0) device = O.micName = ""; try { clip = Microphone.Start(Name, true, 2, Rate); } catch (Exception e) { Debug.LogWarning("[Voice] " + e.Message); clip = null; } Trouble = clip == null ? "The microphone does not open. Windows may not allow it for games." : ""; read = 0;
        }
        void Shut() { if (clip != null) { Microphone.End(Name); Destroy(clip); clip = null; } Talking = false; Level = 0; fakeAt = 0; }
        void OnDestroy() => Shut();

        /// <summary>One block of 40 ms: louder or softer as you set it, silence left out, then a quarter of the size.</summary>
        void Out(bool key)
        {
            float gain = Mathf.Lerp(0.3f, 4f, O.mic * O.mic + O.mic * 0.35f), sum = 0; for (int i = 0; i < Block; i++) { float v = block[i] * gain; v = v > 1f ? 1f : v < -1f ? -1f : v; block[i] = v; sum += v * v; } float loud = Mathf.Sqrt(sum / Block); Level = Mathf.Max(Mathf.Clamp01(loud * 4f), Level - 0.08f);
            bool speaks = loud > (O.voice == 2 ? Mathf.Lerp(0.004f, 0.07f, O.gate) : 0.0025f); if (speaks) hang = 0.35f; else hang -= Block / (float)Rate; bool send = key && hang > 0; if (!send) { if (Talking) { Talking = false; life++; } return; } Talking = true; Codec.Pack(block, packed);
            using var w = new FastBufferWriter(Bytes + 8, Allocator.Temp); w.WriteValueSafe((byte)Mathf.Max(0, Crew.Me.MyNumber)); w.WriteValueSafe(seq++); w.WriteValueSafe((byte)Mathf.Clamp(loud * 600f, 0, 255)); w.WriteBytesSafe(packed); if (net.IsServer) Pass(Crew.Me.MyNumber, w, (byte)Mathf.Clamp(loud * 600f, 0, 255)); else if (net.IsConnectedClient) net.CustomMessagingManager.SendNamedMessage(Msg, NetworkManager.ServerClientId, w, NetworkDelivery.Unreliable);
        }

        // ---------- the way there ----------

        void OnVoice(ulong from, FastBufferReader r)
        {
            if (r.Length - r.Position < Bytes + 3) return; r.ReadValueSafe(out byte who); r.ReadValueSafe(out byte n); r.ReadValueSafe(out byte loud); var b = new byte[Bytes]; r.ReadBytesSafe(ref b, Bytes);
            if (net.IsServer)
            {
                // Nobody can speak with somebody else's voice, and nobody can flood the others.
                var m = Crew.Me.By(from); if (m == null) return; who = (byte)m.number; float t = Time.realtimeSinceStartup; flood[who] = Mathf.Max(flood[who], t - 0.5f) + Block / (float)Rate; if (flood[who] > t + 0.6f) return; using var w = new FastBufferWriter(Bytes + 8, Allocator.Temp); w.WriteValueSafe(who); w.WriteValueSafe(n); w.WriteValueSafe(loud); w.WriteBytesSafe(b); Pass(who, w, loud); if (Carries(who, Crew.Me.MyNumber)) Play(who, n, b);
            }
            else if (from == NetworkManager.ServerClientId && who < 4) Play(who, n, b);
        }
        /// <summary>The host sends it on, but only to those who can hear it.</summary>
        void Pass(int who, FastBufferWriter w, byte loud)
        {
            foreach (var m in Crew.Me.State.mates) if (!m.host && m.number != who && m.Here && Carries(who, m.number)) net.CustomMessagingManager.SendNamedMessage(Msg, m.client, w, NetworkDelivery.Unreliable);
            var g = GameDirector.Instance; var p = Avatar(who); if (g == null || p == null || p.Gone || !Crew.Me.State.ears || Time.time < noisy[who]) return; float l = loud / 600f; if (l < 0.02f) return; noisy[who] = Time.time + 0.7f; g.ServerNoise(p.Chest, Mathf.Lerp(3f, 15f, Mathf.InverseLerp(0.02f, 0.2f, l)) * (p.Suit.Value ? 0.6f : p.HiddenIn != null ? 0.7f : 1f));
        }
        static PlayerAvatar Avatar(int number) { foreach (var p in PlayerAvatar.Players) if (p.Number.Value == number) return p; return null; }
        /// <summary>In the room everybody hears everybody. In the night distance counts. Who is out of the night is only heard by others who are out.</summary>
        public static bool Carries(int from, int to)
        {
            if (from == to) return false; var a = Avatar(from); var b = Avatar(to); if (a == null || b == null) return GameDirector.Instance == null || GameDirector.Instance.State.Value is Phase.Won or Phase.Lost; var g = GameDirector.Instance; if (g != null && g.State.Value is Phase.Won or Phase.Lost) return true; if (!a.InPlay) return !b.InPlay; if (a.State.Value == Fate.Rail) return false; /* he has them: the voice stops in the middle of a word */ var ear = b.transform.position; if (!b.InPlay) return true; return Vector3.Distance(a.transform.position, ear) < Range + 3f;
        }

        void Play(int who, byte n, byte[] b) { if (who < 0 || who > 3 || Muted(who) || O.voice == 0 && O.voices <= 0) return; var s = speakers[who]; if (s == null) { var g = new GameObject("Speaker " + who); g.transform.SetParent(transform, false); s = speakers[who] = g.AddComponent<Speaker>(); s.number = who; } s.Push(n, b); }
    }

    /// <summary>A voice coming out of a friend. It smooths out what the network does to it and puts the sound where the head is.</summary>
    public class Speaker : MonoBehaviour
    {
        public int number; AudioSource source; AudioLowPassFilter wall; static AudioClip flat; readonly float[] ring = new float[Voice.Rate * 2]; volatile int write, read; volatile bool flowing; readonly float[] part = new float[Voice.Block]; int last = -1; float heardAt = -9f, volume, wallAt, cut = 22000f; double at; int outRate; float before; volatile bool silly; readonly float[] mouth = new float[2400]; int lip; float glide;
        /// <summary>For the test: how much arrived, how much was missing, and how often there was nothing left to play.</summary>
        public int Got, Lost, Dry; public float Loud;
        const int Early = Voice.Rate * 12 / 100, Late = Voice.Rate * 45 / 100;
        public bool Active => Time.realtimeSinceStartup - heardAt < 0.25f;

        void Awake()
        {
            outRate = AudioSettings.outputSampleRate; source = gameObject.AddComponent<AudioSource>(); if (flat == null) { flat = AudioClip.Create("Flat", 4800, 1, 48000, false); var one = new float[4800]; for (int i = 0; i < one.Length; i++) one[i] = 1f; flat.SetData(one, 0); } source.clip = flat; source.loop = true; source.playOnAwake = false; source.dopplerLevel = 0; source.minDistance = 1.2f; source.maxDistance = Voice.Range; source.rolloffMode = AudioRolloffMode.Custom; source.priority = 20; source.spread = 30;
            source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.1f, 0.85f), new Keyframe(0.35f, 0.4f), new Keyframe(0.7f, 0.12f), new Keyframe(1f, 0f))); wall = gameObject.AddComponent<AudioLowPassFilter>(); wall.cutoffFrequency = 22000f; source.Play();
        }
        int Have => (write - read + ring.Length) % ring.Length;

        public void Push(byte n, byte[] b)
        {
            int gap = last < 0 || Time.realtimeSinceStartup - heardAt > 0.5f ? 1 : (byte)(n - last); if (gap == 0 || gap > 200) return; Got++; last = n; heardAt = Time.realtimeSinceStartup; if (Have > Late) return;
            // A lost piece is covered by the one before it, played softer. Two in a row are left silent.
            for (int k = 1; k < gap && k < 4; k++) { Lost++; for (int i = 0; i < part.Length; i++) part[i] *= k == 1 ? 0.5f : 0f; Put(part); } Codec.Unpack(b, part); float s = 0; foreach (var v in part) s += v * v; Loud = Mathf.Sqrt(s / part.Length); Put(part); if (!flowing && Have >= Early) flowing = true;
        }
        void Put(float[] p) { int w = write; for (int i = 0; i < p.Length; i++) { ring[w] = p[i]; w = w + 1 == ring.Length ? 0 : w + 1; } write = w; }

        public void Tick()
        {
            // A short last word must also be heard, even if it never filled the buffer.
            if (!flowing && Have > 0 && Time.realtimeSinceStartup - heardAt > 0.15f) flowing = true; if (AudioSettings.outputSampleRate != outRate) { outRate = AudioSettings.outputSampleRate; } if (!source.isPlaying) source.Play();
            PlayerAvatar p = null; foreach (var q in PlayerAvatar.Players) if (q.Number.Value == number) p = q; var me = PlayerAvatar.Local; bool world = p != null && me != null && p.InPlay && !p.IsOwner; source.spatialBlend = world ? 1f : 0f; var cam = Camera.main; if (world) transform.position = p.Chest + Vector3.up * 0.35f;
            if (Time.unscaledTime > wallAt) { wallAt = Time.unscaledTime + 0.2f; cut = world && cam != null ? Sfx.Wall(transform.position) : 22000f; if (world && p.Suit.Value) cut = Mathf.Min(cut, 2600f); if (world && p.HiddenIn is Hide h && !h.hook) cut = Mathf.Min(cut, 1900f); } silly = world && p.Worn != null; wall.cutoffFrequency = Mathf.Lerp(wall.cutoffFrequency, cut, Time.unscaledDeltaTime * 8f); float want = Voice.Me.Muted(number) ? 0f : Options.Now.voices * 1.6f * Mathf.Lerp(0.35f, 1f, Sfx.Others) * (world && cut < 5000f ? 0.75f : 1f); volume = want; source.volume = 1f;
        }

        /// <summary>Runs on the sound thread. The clip is a flat line of ones that Unity already placed in the room, so multiplying it by the voice keeps the direction.</summary>
        void OnAudioFilterRead(float[] data, int channels)
        {
            int frames = data.Length / channels; double step = Voice.Rate / (double)outRate; float vol = volume; for (int f = 0; f < frames; f++)
            {
                float v = 0; if (flowing) { int have = (write - read + ring.Length) % ring.Length; if (have < 2) { flowing = false; Dry++; at = 0; } else { int r = read; float a = ring[r], b = ring[r + 1 == ring.Length ? 0 : r + 1]; v = a + (b - a) * (float)at; at += have > Early * 2 ? step * 1.03 : step; while (at >= 1.0) { at -= 1.0; r = r + 1 == ring.Length ? 0 : r + 1; } read = r; } }
                v = before += (v - before) * 0.72f; if (silly)
                {
                    // Inside a giant head everybody sounds like a cartoon: two readers run through a short memory a third too fast and take turns.
                    mouth[lip] = v; glide += 0.36f; if (glide >= mouth.Length) glide -= mouth.Length; float Read(float back) { float at_ = lip - back; while (at_ < 0) at_ += mouth.Length; int i0 = (int)at_ % mouth.Length; return mouth[i0]; } float d0 = mouth.Length - 1 - glide, d1 = (d0 + mouth.Length / 2f) % mouth.Length, w = Mathf.Sin(Mathf.PI * d0 / mouth.Length); w *= w; v = Read(d0) * w + Read(d1) * (1f - w); lip = lip + 1 == mouth.Length ? 0 : lip + 1;
                }
                v *= vol; for (int c = 0; c < channels; c++) data[f * channels + c] *= v;
            }
        }
    }

    /// <summary>Four bits for each step of the sound instead of sixteen. Old, simple, fast, and good enough for a voice in a dark factory.</summary>
    public static class Codec
    {
        static readonly int[] move = { -1, -1, -1, -1, 2, 4, 6, 8 }, steps = { 7, 8, 9, 10, 11, 12, 13, 14, 16, 17, 19, 21, 23, 25, 28, 31, 34, 37, 41, 45, 50, 55, 60, 66, 73, 80, 88, 97, 107, 118, 130, 143, 157, 173, 190, 209, 230, 253, 279, 307, 337, 371, 408, 449, 494, 544, 598, 658, 724, 796, 876, 963, 1060, 1166, 1282, 1411, 1552, 1707, 1878, 2066, 2272, 2499, 2749, 3024, 3327, 3660, 4026, 4428, 4871, 5358, 5894, 6484, 7132, 7845, 8630, 9493, 10442, 11487, 12635, 13899, 15289, 16818, 18500, 20350, 22385, 24623, 27086, 29794, 32767 }; static int startIndex;
        /// <summary>Every block carries its own beginning, so a lost one does not spoil the next.</summary>
        public static void Pack(float[] from, byte[] to)
        {
            int guess = (int)(from[0] * 32767f), index = startIndex; to[0] = (byte)(guess & 255); to[1] = (byte)(guess >> 8 & 255); to[2] = (byte)index; to[3] = 0; for (int i = 0; i < from.Length; i++)
            {
                int d = (int)(from[i] * 32767f) - guess, code = 0, step = steps[index]; if (d < 0) { code = 8; d = -d; } int diff = step >> 3; if (d >= step) { code |= 4; d -= step; diff += step; } step >>= 1; if (d >= step) { code |= 2; d -= step; diff += step; } step >>= 1; if (d >= step) { code |= 1; diff += step; }
                guess = Mathf.Clamp(guess + ((code & 8) != 0 ? -diff : diff), -32768, 32767); index = Mathf.Clamp(index + move[code & 7], 0, 88); int k = 4 + (i >> 1); if ((i & 1) == 0) to[k] = (byte)code; else to[k] |= (byte)(code << 4);
            }
            startIndex = index;
        }
        public static void Unpack(byte[] from, float[] to)
        {
            int guess = (short)(from[0] | from[1] << 8), index = Mathf.Clamp(from[2], 0, 88); for (int i = 0; i < to.Length; i++) { int code = from[4 + (i >> 1)] >> ((i & 1) * 4) & 15, step = steps[index], diff = step >> 3; if ((code & 4) != 0) diff += step; if ((code & 2) != 0) diff += step >> 1; if ((code & 1) != 0) diff += step >> 2; guess = Mathf.Clamp(guess + ((code & 8) != 0 ? -diff : diff), -32768, 32767); index = Mathf.Clamp(index + move[code & 7], 0, 88); to[i] = guess / 32768f; }
        }
    }
}
