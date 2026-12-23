using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>All body movements by name. Filled by the map builder.</summary>
    public class ClipBook : ScriptableObject
    {
        public AnimationClip[] clips;
        Dictionary<string, AnimationClip> map;
        public AnimationClip Get(string name)
        {
            if (map == null) { map = new Dictionary<string, AnimationClip>(); foreach (var c in clips) if (c != null) map[c.name] = c; }
            return map.TryGetValue(name, out var clip) ? clip : null;
        }
    }
}
