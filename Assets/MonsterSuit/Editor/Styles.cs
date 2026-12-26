using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>
    /// "Last matinee", the art style of every map: a theater after closing. Real things, painted by colored stage lights.
    /// The palette, the colors of the lamps and the volume settings are here and nowhere else. The guide is Docs/STYLE.md.
    /// </summary>
    public static class Styles
    {
        static Color C(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }

        /// <summary>Lamps: gold where people work, pale teal in corridors, curtain red when the power is gone, stage blue from outside.</summary>
        public static readonly Color Lamp = C("FFB36B"), Strip = C("9FE0D8"), Emergency = C("FF3B4E"), Moon = C("7FA8FF");

        /// <summary>Surfaces in the colors of the palette: the color, how much of it, and how bright against the photo.</summary>
        static readonly Dictionary<string, (string color, float amount, float light)> palette = new Dictionary<string, (string, float, float)>
        {
            { "wall brick", ("8E2A32", 0.7f, 1.1f) }, { "wall red", ("8E2A32", 0.7f, 1.1f) }, { "wall green brick", ("1F5560", 0.7f, 1.1f) }, { "band green", ("1F5560", 0.6f, 1.1f) }, { "girder", ("245A66", 0.7f, 1.2f) }, { "yellow", ("D89A30", 0.6f, 1.2f) },
            { "cloth red", ("B0182A", 0.8f, 1.6f) }, { "wall peeling", ("3E7C7A", 0.5f, 1f) }, { "wall sheet", ("2C5468", 0.6f, 1.1f) }, { "door red", ("A02030", 0.7f, 1.3f) }, { "door green", ("1F5C62", 0.7f, 1.3f) },
        };
        static float Lum(Color c) => c.r * 0.21f + c.g * 0.72f + c.b * 0.07f;
        public static Color Dye(string surface, Color tint)
        {
            if (surface.EndsWith(" thin")) surface = surface.Substring(0, surface.Length - 5); if (!palette.TryGetValue(surface, out var p)) return tint;
            Color was = tint.linear, c = C(p.color).linear; float k = Lum(was) / Mathf.Max(0.001f, Lum(c)) * p.light; var to = new Color(Mathf.Min(1, c.r * k), Mathf.Min(1, c.g * k), Mathf.Min(1, c.b * k), was.a); return Color.Lerp(was, to, p.amount).gamma;
        }
        /// <summary>Nothing in this game shines like metal. Glass, water, wet dye and mirrors keep their shine.</summary>
        public static float Shine(string surface, float alpha) => alpha < 1 || surface == "mirror" || surface == "water" || surface.StartsWith("dye ") ? 1f : 0.8f;

        public static VolumeProfile Make()
        {
            string at = Art.Root + "/Settings/Last matinee.asset"; AssetDatabase.DeleteAsset(at); var p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, at);
            T Part<T>() where T : VolumeComponent { var c = p.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); c.SetAllOverridesTo(false); return c; }
            var s = Part<StyleVolume>(); s.dark.Override(C("173A5E")); s.darkAmount.Override(0.45f); s.bright.Override(C("FFB46A")); s.brightAmount.Override(0.28f); s.contrast.Override(1.12f); s.colorful.Override(1.2f); s.night.Override(0.04f);
            var b = Part<Bloom>(); b.intensity.Override(0.9f); b.scatter.Override(0.8f); b.tint.Override(C("FFD9C0"));
            EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); return p;
        }
        /// <summary>The volume that lays the style over a map.</summary>
        public static Volume Over(Transform look) { var v = new GameObject("Last matinee").AddComponent<Volume>(); v.transform.SetParent(look, false); v.isGlobal = true; v.priority = 110; v.sharedProfile = Make(); return v; }
    }
}
