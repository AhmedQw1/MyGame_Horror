using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit
{
    /// <summary>The camera look of every graphics quality, from Low to Ultra.</summary>
    [RequireComponent(typeof(Volume))]
    public class LookBook : MonoBehaviour
    {
        public VolumeProfile[] profiles;
    }
}
