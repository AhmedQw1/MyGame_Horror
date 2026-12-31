import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8').replaceAll('\r\n','\n');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
// ---- the effect: only what Last matinee uses
fs.writeFileSync(R+'Shaders/Style.shader',`// The light of the game, "Last matinee": the dark leans to stage blue, the light to lamp gold. Drawn over the picture before glow and grain.
Shader "Hidden/Monster Suit/Style"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Blend Off Cull Off
        Pass
        {
            Name "Style"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _Dark, _Bright; // tints, w = amount
            float4 _Tone;          // contrast, color strength

            float Lum(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 c = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, i.texcoord, 0).rgb; float l = Lum(c), t = saturate(l / (l + 0.06));
                float3 tint = lerp(_Dark.rgb, _Bright.rgb, smoothstep(0.1, 0.8, t)); c = lerp(c, l * tint / max(Lum(tint), 1e-3), lerp(_Dark.w, _Bright.w, t));
                c = max(0, lerp(Lum(c).xxx, c, _Tone.y));
                c *= pow(max(Lum(c), 0.02) / 0.02, _Tone.x - 1); // only from the half dark up, so the night is never crushed to black
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
`);
fs.writeFileSync(R+'Scripts/StyleVolume.cs',`using System;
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

        public bool Any => darkAmount.value > 0 || brightAmount.value > 0 || contrast.value != 1 || colorful.value != 1;

        static readonly int Dark = Shader.PropertyToID("_Dark"), Bright = Shader.PropertyToID("_Bright"), Tone = Shader.PropertyToID("_Tone");
        static Vector4 V(Color c, float w) { c = c.linear; return new Vector4(c.r, c.g, c.b, w); }
        public void Fill(Material m) { m.SetVector(Dark, V(dark.value, darkAmount.value)); m.SetVector(Bright, V(bright.value, brightAmount.value)); m.SetVector(Tone, new Vector4(contrast.value, colorful.value)); }
    }
}
`);
rep('Scripts/StyleFeature.cs','pass.material = material; pass.ConfigureInput(ScriptableRenderPassInput.Depth); pass.requires','pass.material = material; pass.requires');
fs.writeFileSync(R+'Scripts/LookBook.cs',`using UnityEngine;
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
`);
for(const f of ['Scripts/ArtStyle.cs','Scripts/ArtStyle.cs.meta'])fs.rmSync(R+f);
fs.rmSync(R+'Settings/Style',{recursive:true});fs.rmSync(R+'Settings/Style.meta');
fs.writeFileSync(R+'Editor/Styles.cs',`using System.Collections.Generic;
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
            var s = Part<StyleVolume>(); s.dark.Override(C("173A5E")); s.darkAmount.Override(0.45f); s.bright.Override(C("FFB46A")); s.brightAmount.Override(0.28f); s.contrast.Override(1.12f); s.colorful.Override(1.2f);
            var b = Part<Bloom>(); b.intensity.Override(0.9f); b.scatter.Override(0.8f); b.tint.Override(C("FFD9C0"));
            EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); return p;
        }
        /// <summary>The volume that lays the style over a map.</summary>
        public static Volume Over(Transform look) { var v = new GameObject("Last matinee").AddComponent<Volume>(); v.transform.SetParent(look, false); v.isGlobal = true; v.priority = 110; v.sharedProfile = Make(); return v; }
    }
}
`);
rep('Editor/Art.cs','tint = Balance(set, look.tint);\n','tint = Balance(set, look.tint);\n            tint = Styles.Dye(key, tint);\n');
rep('Editor/Art.cs','            if (key == "Chainlink") m.SetTextureScale','            m.SetFloat("_Smoothness", m.GetFloat("_Smoothness") * Styles.Shine(key, look != null ? look.alpha : 1f));\n            if (key == "Chainlink") m.SetTextureScale');
rep('Editor/Shell.cs','public static readonly Color warm = new Color(1f, 0.80f, 0.56f), cold = new Color(0.78f, 0.90f, 1f), red = new Color(1f, 0.36f, 0.20f);','static Color warm => Styles.Lamp; static Color cold => Styles.Strip; static Color red => Styles.Emergency;');
rep('Editor/Factory.cs','l.color = new Color(0.66f, 0.76f, 0.93f);','l.color = Styles.Moon;');
rep('Editor/Factory.cs',' foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include)) if (l.name == "Emergency lamp") l.bulb.color = Shell.red; Object.FindAnyObjectByType<LookBook>().styles = Styles.Make();',' foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include)) if (l.name == "Emergency lamp") l.bulb.color = Styles.Emergency;');
rep('Editor/Factory.cs',"            foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include)) if (l.name","            Styles.Make(); foreach (var l in Object.FindObjectsByType<Lamp>(FindObjectsInactive.Include)) if (l.name".replace('Styles.Make(); ',''));
rep('Editor/Factory.cs','book.profiles = looks; book.styles = Styles.Make(); book.style = -1;','book.profiles = looks; book.style = Styles.Over(v.transform);');
rep('Editor/Setup.cs','fog.volumetricFogDensity.Override(0.035f);','fog.volumetricFogDensity.Override(0.045f);');
rep('Editor/Setup.cs','fog.anisotropy.Override(0.45f);','fog.anisotropy.Override(0.6f);');
