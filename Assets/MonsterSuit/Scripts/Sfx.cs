using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Plays sounds: with their own volume group, muffled when a wall is in between, and as text for players who want captions.</summary>
    [NoAutoStaticsCleanup]
    public class Sfx : MonoBehaviour
    {
        class Loop { public AudioSource source; public SoundBook.Entry entry; public float want, now; public AudioLowPassFilter wall; public float next; }
        static Sfx me; static SoundBook book;
        readonly List<AudioSource> pool = new List<AudioSource>(); readonly List<Loop> loops = new List<Loop>(); int turn; readonly Dictionary<AudioSource, (float volume, bool his)> played = new Dictionary<AudioSource, (float, bool)>(); static float duckUntil = -1f, duckTo; 
        /// <summary>How loud everything is that is neither your breath nor him: 1 as always, 0 silent.</summary>
        public static float Others { get; private set; } = 1f;
        /// <summary>The world goes silent as long as somebody keeps calling this. Only your breath, the air and he are left.</summary>
        public static void Hush_(float to = 0f) { duckUntil = Time.unscaledTime + 0.25f; duckTo = to; _ = Me; }
        static bool His(string name) => name.StartsWith("hush_") || name == "breath_suit" || name == "cough" || name == "locker_open" || name == "hooks" || name == "scare";
        /// <summary>Text, where it comes from, and whether it is a monster.</summary>
        public static event Action<string, Vector3?, bool> Caption;

        static Sfx Me { get { if (me == null) { var g = new GameObject("Sounds"); DontDestroyOnLoad(g); me = g.AddComponent<Sfx>(); } return me; } }
        public static SoundBook Book { get { if (book == null) book = Resources.Load<SoundBook>("SoundBook"); return book; } }

        void Awake()
        {
            for (int i = 0; i < 28; i++) { var g = new GameObject("Voice " + i); g.transform.SetParent(transform); var s = g.AddComponent<AudioSource>(); s.playOnAwake = false; s.dopplerLevel = 0; g.AddComponent<AudioLowPassFilter>().cutoffFrequency = 22000; pool.Add(s); }
            Options.Changed += Volumes; Volumes();
        }
        void OnDestroy() => Options.Changed -= Volumes;
        void Volumes() => AudioListener.volume = Options.Now.master;
        void OnApplicationFocus(bool on) => AudioListener.volume = on || !Options.Now.quietAway ? Options.Now.master : 0f;

        public static float Level(Bus b) { var o = Options.Now; return b == Bus.Effects ? o.effects : b == Bus.Monsters ? o.monsters : b == Bus.Ambience ? o.ambience : o.music; }

        /// <summary>A wall takes the bright part of a sound away. Far-off steps next door sound like steps next door.</summary>
        public static float Wall(Vector3 at) => Muffle(at);
        static float Muffle(Vector3 at)
        {
            var cam = Camera.main; if (cam == null) return 22000f; var ear = cam.transform.position; float d = Vector3.Distance(at, ear); if (d < 1.5f) return 22000f;
            return Physics.Linecast(ear, at + (ear - at).normalized * 0.4f, 1, QueryTriggerInteraction.Ignore) ? Mathf.Lerp(1500f, 650f, d / 25f) : 22000f;
        }

        /// <summary>One sound at a place in the world.</summary>
        public static AudioSource At(string name, Vector3 at, float volume = 1f, float pitch = 1f, float range = 0f) => Me.Play(name, at, volume, pitch, range);
        /// <summary>A sound only you hear, inside your head or in the menu.</summary>
        public static AudioSource Here(string name, float volume = 1f, float pitch = 1f) => Me.Play(name, null, volume, pitch, 0);

        /// <summary>Tests listen here.</summary>
        public static event Action<string> Played;

        AudioSource Play(string name, Vector3? at, float volume, float pitch, float range)
        {
            Played?.Invoke(name);
            var e = Book != null ? Book.Get(name) : null; if (e == null || e.clips == null || e.clips.Length == 0) { if (Application.isEditor) Debug.LogWarning("No sound called " + name); return null; }
            AudioSource s = null; for (int i = 0; i < pool.Count; i++) { var q = pool[(turn + i) % pool.Count]; if (!q.isPlaying) { s = q; turn = (turn + i + 1) % pool.Count; break; } } if (s == null) { s = pool[turn]; turn = (turn + 1) % pool.Count; }
            float r = range > 0 ? range : e.range; s.clip = e.clips[UnityEngine.Random.Range(0, e.clips.Length)]; s.volume = e.volume * volume * Level(e.bus); s.pitch = pitch * UnityEngine.Random.Range(1f - e.wobble, 1f + e.wobble); s.loop = false; Shape(s, at.HasValue ? r : 0f);
            var f = s.GetComponent<AudioLowPassFilter>(); f.cutoffFrequency = 22000f; if (at.HasValue) { s.transform.position = at.Value; f.cutoffFrequency = Muffle(at.Value); if (f.cutoffFrequency < 9000f) s.volume *= 0.75f; }
            played[s] = (s.volume, His(name)); if (!played[s].his) s.volume *= Others; s.Play();
            if (e.caption.Length > 0 && (!at.HasValue || Camera.main == null || Vector3.Distance(at.Value, Camera.main.transform.position) < r * 0.75f)) Caption?.Invoke(e.caption, at, e.bus == Bus.Monsters);
            return s;
        }

        static readonly AnimationCurve fall = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.08f, 0.8f), new Keyframe(0.25f, 0.36f), new Keyframe(0.55f, 0.1f), new Keyframe(1f, 0f));
        static void Shape(AudioSource s, float range)
        {
            s.spatialBlend = range > 0 ? 1f : 0f; if (range <= 0) return; s.minDistance = 0.6f; s.maxDistance = range; s.rolloffMode = AudioRolloffMode.Custom; s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, fall); s.spread = 40f;
        }

        /// <summary>A sound that keeps going on this object. Set its volume with Fade.</summary>
        public static AudioSource Endless(GameObject on, string name, float volume = 0f, float range = -1f)
        {
            var e = Book != null ? Book.Get(name) : null; var g = new GameObject("Loop " + name); g.transform.SetParent(on.transform, false); var s = g.AddComponent<AudioSource>(); s.dopplerLevel = 0; s.playOnAwake = false; if (e == null || e.clips.Length == 0) return s;
            s.clip = e.clips[0]; s.loop = true; s.volume = 0; Shape(s, range < 0 ? e.range : range); s.time = UnityEngine.Random.value * s.clip.length * 0.9f; s.Play();
            Me.loops.Add(new Loop { source = s, entry = e, want = volume, now = 0, wall = s.spatialBlend > 0 ? g.AddComponent<AudioLowPassFilter>() : null }); return s;
        }
        public static void Fade(AudioSource s, float volume, float pitch = 0f) { if (s == null) return; foreach (var l in Me.loops) if (l.source == s) { l.want = volume; if (pitch > 0) s.pitch = Mathf.MoveTowards(s.pitch, pitch, Time.deltaTime * 1.5f); return; } }

        void Update()
        {
            float others = Time.unscaledTime < duckUntil ? duckTo : 1f; if (!Mathf.Approximately(others, Others)) { Others = Mathf.MoveTowards(Others, others, Time.unscaledDeltaTime * (others < Others ? 2.2f : 0.8f)); foreach (var s in pool) if (s.isPlaying && played.TryGetValue(s, out var q) && !q.his) s.volume = q.volume * Others; }
            for (int i = loops.Count - 1; i >= 0; i--)
            {
                var l = loops[i]; if (l.source == null) { loops.RemoveAt(i); continue; }
                l.now = Mathf.MoveTowards(l.now, l.want, Time.unscaledDeltaTime * 1.3f); l.source.volume = l.now * l.entry.volume * Level(l.entry.bus) * (His(l.entry.name) ? 1f : Others);
                if (l.wall == null) continue; if (Time.unscaledTime > l.next) { l.next = Time.unscaledTime + 0.35f + UnityEngine.Random.value * 0.1f; l.source.priority = l.now > 0.02f ? 110 : 250; target[l.source] = Muffle(l.source.transform.position); }
                if (target.TryGetValue(l.source, out float to)) l.wall.cutoffFrequency = Mathf.Lerp(l.wall.cutoffFrequency, to, Time.unscaledDeltaTime * 6f);
            }
        }
        readonly Dictionary<AudioSource, float> target = new Dictionary<AudioSource, float>();
    }
}
