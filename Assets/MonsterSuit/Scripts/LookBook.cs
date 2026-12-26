using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit
{
    /// <summary>The look of a map: the camera profile of every graphics quality, and on top the light of the game with a strength that belongs to this map.</summary>
    [RequireComponent(typeof(Volume))]
    public class LookBook : MonoBehaviour
    {
        public VolumeProfile[] profiles; public Volume style; [Range(0, 1), Tooltip("How strong the light of the game is on this map.")] public float intensity = 1;

        void Awake() { string s = AutoTest.Arg("-msstrength"); if (s != null) intensity = float.Parse(s, System.Globalization.CultureInfo.InvariantCulture); OnValidate(); }
        void OnValidate() { if (style != null) style.weight = intensity; }
    }
}
