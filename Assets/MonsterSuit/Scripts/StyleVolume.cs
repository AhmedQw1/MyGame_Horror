using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit
{
    /// <summary>The light of the game as volume settings. How much of it a map shows is the weight of its volume, see LookBook.</summary>
    [Serializable, VolumeComponentMenu("Monster Suit/Style")]
    public class StyleVolume : VolumeComponent
    {
        public ColorParameter dark = new ColorParameter(Color.gray, false, false, true); public ClampedFloatParameter darkAmount = new ClampedFloatParameter(0, 0, 1);
        public ColorParameter bright = new ColorParameter(Color.gray, false, false, true); public ClampedFloatParameter brightAmount = new ClampedFloatParameter(0, 0, 1);
        public ClampedFloatParameter contrast = new ClampedFloatParameter(1, 0.5f, 2), colorful = new ClampedFloatParameter(1, 0, 2);
        /// <summary>How much night blue is left where there is no light at all.</summary>
        public ClampedFloatParameter night = new ClampedFloatParameter(0, 0, 0.3f);

        public bool Any => darkAmount.value > 0 || brightAmount.value > 0 || contrast.value != 1 || colorful.value != 1 || night.value > 0;

        static readonly int Dark = Shader.PropertyToID("_Dark"), Bright = Shader.PropertyToID("_Bright"), Tone = Shader.PropertyToID("_Tone");
        static Vector4 V(Color c, float w) { c = c.linear; return new Vector4(c.r, c.g, c.b, w); }
        public void Fill(Material m) { m.SetVector(Dark, V(dark.value, darkAmount.value)); m.SetVector(Bright, V(bright.value, brightAmount.value)); m.SetVector(Tone, new Vector4(contrast.value, colorful.value, night.value)); }
    }
}
