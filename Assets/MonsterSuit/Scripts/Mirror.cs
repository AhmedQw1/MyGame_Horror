using UnityEngine;

namespace MonsterSuit
{
    /// <summary>What shiny things in a room reflect, once for the dark factory and once with the lamps on.</summary>
    [RequireComponent(typeof(ReflectionProbe))]
    public class Mirror : MonoBehaviour
    {
        public Cubemap off, on;
        ReflectionProbe probe; bool last;
        void Awake() => probe = GetComponent<ReflectionProbe>();
        void Update()
        {
            if (last == Lamp.power) return;
            last = Lamp.power; var c = last ? on : off; if (c != null) probe.customBakedTexture = c;
        }
    }
}
