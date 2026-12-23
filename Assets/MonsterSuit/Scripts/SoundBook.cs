using System;
using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit
{
    public enum Bus { Effects, Monsters, Ambience, Music }

    /// <summary>Every sound of the game by name, with a few recordings each so nothing repeats itself.</summary>
    public class SoundBook : ScriptableObject
    {
        [Serializable] public class Entry { public string name; public AudioClip[] clips; public Bus bus; public float volume = 1f, range = 18f, wobble = 0.05f; public string caption = ""; }
        public Entry[] entries;
        Dictionary<string, Entry> map;
        public Entry Get(string name)
        {
            if (map == null) { map = new Dictionary<string, Entry>(); foreach (var e in entries) map[e.name] = e; }
            return map.TryGetValue(name, out var found) ? found : null;
        }
    }
}
