import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');const crlf=t.includes('\r\n');t=t.replaceAll('\r\n','\n');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);t=t.replace(a,()=>b);fs.writeFileSync(R+f,crlf?t.replaceAll('\n','\r\n'):t);};
// red lamps: a color that still lights green and blue things a little, and soft shadows like every other lamp
rep('Editor/Shell.cs','red = new Color(1f, 0.16f, 0.08f);','red = new Color(1f, 0.30f, 0.15f);');
rep('Editor/Shell.cs','Lamp.Kind.Emergency, red, power, 11f, 160, false, 0,','Lamp.Kind.Emergency, red, power, 11f, 160, true, 0,');
rep('Editor/Shell.cs','        public static Lamp Glow(',`        /// <summary>
        /// Soft light that only exists while the bounced light is worked out: the night sky that leaks in everywhere, and the light of the lamps that comes back from everything.
        /// It ends up in the probes, so walls, doors, suits and people all get it, and the game pays nothing. The objects themselves are left out of the built game.
        /// </summary>
        public static void Fill(bool lampsOn, Color c, float power)
        {
            var all = Body(lampsOn ? "Fill power on" : "Fill power off", null); all.tag = "EditorOnly";
            foreach (var r in Map.rooms)
            {
                if (r.name == "Yard") continue; var l = Body(r.name, all).gameObject.AddComponent<Light>(); l.type = LightType.Rectangle; l.lightmapBakeType = LightmapBakeType.Baked; l.areaSize = new Vector2((r.x1 - r.x0) * 0.8f, (r.z1 - r.z0) * 0.8f);
                l.transform.SetPositionAndRotation(r.Center + Vector3.up * (r.h - 0.35f), Quaternion.Euler(90, 0, 0)); l.color = c; l.intensity = power; l.bounceIntensity = 1; l.range = 30; l.shadows = LightShadows.Soft; l.gameObject.tag = "EditorOnly";
            }
        }

        public static Lamp Glow(`);
rep('Editor/Factory.cs','Moon(); Probes(); Volumes();','Moon(); Fills(); Probes(); Volumes();');
rep('Editor/Factory.cs','        static void Probes()\n',`        static void Fills() { Shell.Fill(false, new Color(0.42f, 0.62f, 0.86f), 0.05f); Shell.Fill(true, new Color(1f, 0.84f, 0.66f), 0.035f); }

        static void Probes()
`);
rep('Editor/Factory.cs','            foreach (var p in Object.FindObjectsByType<Mirror>','            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) if (l.lightmapBakeType == LightmapBakeType.Baked && l.transform.parent != null && l.transform.parent.name.StartsWith("Fill power")) l.enabled = l.transform.parent.name.EndsWith("on") == on;\n            foreach (var p in Object.FindObjectsByType<Mirror>');
rep('Editor/Factory.cs','            Power(false); EditorSceneManager.MarkSceneDirty(scene);','            // Left on "power off", the state a night starts in. It was left on "power on" before, so the editor showed the light of lamps that were off.\n            Power(false); ProbeReferenceVolume.instance.lightingScenario = PowerOff; EditorUtility.SetDirty(set); EditorSceneManager.MarkSceneDirty(scene);');
// pictures in the editor: wait until the light of the wanted state has really arrived
rep('Editor/Factory.cs','for (int i = 0; i < 14; i++) cam.Render();','for (int i = 0; i < (settle ? 90 : 14); i++) cam.Render(); settle = false;');
rep('Editor/Factory.cs','                Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff;\n                foreach (var (name','                Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff; bool settle = true;\n                foreach (var (name');
rep('Editor/Factory.cs','v.gameObject.AddComponent<LookBook>().profiles = looks;','var book = v.gameObject.AddComponent<LookBook>(); book.profiles = looks; book.styles = Styles.Make(); book.style = -1;');
rep('Editor/Setup.cs','Add<ScreenSpaceAmbientOcclusion>(r); ','Add<ScreenSpaceAmbientOcclusion>(r); Add<StyleFeature>(r).shader = AssetDatabase.LoadAssetAtPath<Shader>(Art.Root + "/Shaders/Style.shader");');
rep('Editor/Setup.cs','EditorUtility.SetDirty(r); AssetDatabase.SaveAssets(); return r;','foreach (var f in r.rendererFeatures) EditorUtility.SetDirty(f); EditorUtility.SetDirty(r); AssetDatabase.SaveAssets(); return r;');
fs.writeFileSync(R+'Editor/Styles.cs',`using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit.EditorTools
{
    /// <summary>The style sheets. Change numbers here and choose "Remake the styles" from the menu.</summary>
    public static class Styles
    {
        const string Dir = Art.Root + "/Settings/Style";
        static Color C(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }

        [MenuItem("Monster Suit/Remake the styles")]
        public static void Remake() => Make();
        public static StyleSheet[] Make()
        {
            Art.Folder(Dir);
            var sheets = new[]
            {
                // Everything is a hand-sewn stage set: felt, cardboard and thread.
                Sheet("Hand-sewn", C("FFC98A"), C("CFE9E0"), C("FF6A3D"), C("9CC4E8"), 0.55f, 0.45f, 1.6f, (s, p) =>
                {
                    s.paint.Override(0.75f); s.brush.Override(2.6f); s.weave.Override(0.34f); s.weaveCount.Override(180); s.weaveFar.Override(6); s.thread.Override(0.9f); s.stitch.Override(0.075f); s.inset.Override(0.02f); s.threadFar.Override(9); s.threadColor.Override(C("F2E3C2"));
                    s.dark.Override(C("2F5D66")); s.darkAmount.Override(0.42f); s.bright.Override(C("F0C98C")); s.brightAmount.Override(0.16f); s.contrast.Override(1.06f); s.colorful.Override(1.16f);
                    var b = Part<Bloom>(p); b.intensity.Override(0.55f); b.scatter.Override(0.74f); b.tint.Override(C("FFE8C8"));
                }),
                // A children's show from old television, drawn with ink, in the wrong colors.
                Sheet("Saturday morning", C("FFD07A"), C("B8F0E6"), C("FF4F5E"), C("A9A4FF"), 0.35f, 0.35f, 2.4f, (s, p) =>
                {
                    s.paint.Override(1f); s.brush.Override(3f); s.steps.Override(0.7f); s.stepsPerStop.Override(0.8f); s.ink.Override(0.9f); s.inkWidth.Override(0.009f); s.inkColor.Override(C("1B0F26")); s.inkEdge.Override(new Vector2(0.01f, 0.03f)); s.dots.Override(0.22f); s.dotSize.Override(6);
                    s.dark.Override(C("4B2F6E")); s.darkAmount.Override(0.5f); s.bright.Override(C("FFD36B")); s.brightAmount.Override(0.2f); s.contrast.Override(1.04f); s.colorful.Override(1.35f);
                    var b = Part<Bloom>(p); b.intensity.Override(0.35f); b.scatter.Override(0.6f);
                }),
                // A theater after closing: real things, painted by colored stage lights.
                Sheet("Last matinee", C("FFB36B"), C("9FE0D8"), C("FF3B4E"), C("7FA8FF"), 1f, 0.8f, 0f, (s, p) =>
                {
                    s.dark.Override(C("173A5E")); s.darkAmount.Override(0.45f); s.bright.Override(C("FFB46A")); s.brightAmount.Override(0.28f); s.contrast.Override(1.2f); s.colorful.Override(1.2f);
                    var b = Part<Bloom>(p); b.intensity.Override(0.9f); b.scatter.Override(0.8f); b.tint.Override(C("FFD9C0"));
#if VOLUMETRIC_FOG
                    var f = Part<FogVolumeComponent>(p); f.volumetricFogDensity.Override(0.06f); f.anisotropy.Override(0.6f);
#endif
                }),
            };
            AssetDatabase.SaveAssets(); return sheets;
        }

        static T Part<T>(VolumeProfile p) where T : VolumeComponent { if (p.TryGet(out T c)) return c; c = p.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, p); c.SetAllOverridesTo(false); return c; }
        static StyleSheet Sheet(string name, Color hanging, Color strip, Color emergency, Color moon, float bumps, float shine, float soften, Action<StyleVolume, VolumeProfile> set)
        {
            string at = Dir + "/" + name + " volume.asset", sheet = Dir + "/" + name + ".asset"; AssetDatabase.DeleteAsset(at); var p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, at); set(Part<StyleVolume>(p), p); EditorUtility.SetDirty(p);
            var s = AssetDatabase.LoadAssetAtPath<StyleSheet>(sheet); if (s == null) { s = ScriptableObject.CreateInstance<StyleSheet>(); AssetDatabase.CreateAsset(s, sheet); }
            s.title = name; s.profile = p; s.hanging = hanging; s.strip = strip; s.emergency = emergency; s.moon = moon; s.bumps = bumps; s.shine = shine; s.soften = soften; EditorUtility.SetDirty(s); return s;
        }
    }
}
`);
