using UnityEditor;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Import settings for everything in the Art folder, so nobody has to set them by hand.</summary>
    class ArtImport : AssetPostprocessor
    {
        const string Root = "Assets/MonsterSuit/Art/";
        bool Mine => assetPath.StartsWith(Root);
        string Name => System.IO.Path.GetFileNameWithoutExtension(assetPath);

        public override uint GetVersion() => 13;

        void OnPreprocessModel()
        {
            if (!Mine) return;
            var m = (ModelImporter)assetImporter;
            bool person = assetPath.Contains("/Characters/") && !Name.StartsWith("Mannequin");
            m.importCameras = m.importLights = m.addCollider = false;
            m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            m.meshCompression = ModelImporterMeshCompression.Off;
            m.isReadable = true; // The builder joins the things of a room into one mesh, so it has to read them.
            m.importAnimation = Name == "Moves";
            if (!person) { m.animationType = ModelImporterAnimationType.None; return; }
            if (Name == "Arms") { m.animationType = ModelImporterAnimationType.Generic; m.avatarSetup = ModelImporterAvatarSetup.NoAvatar; return; }
            // One human skeleton for everybody, so every character can use every movement.
            m.animationType = ModelImporterAnimationType.Human;
            m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            m.humanDescription = Human(m.humanDescription);
            m.optimizeGameObjects = false;
            m.animationCompression = ModelImporterAnimationCompression.Optimal;
        }

        static HumanDescription Human(HumanDescription d)
        {
            var list = new System.Collections.Generic.List<HumanBone>();
            void B(string human, string bone) => list.Add(new HumanBone { humanName = human, boneName = bone, limit = new HumanLimit { useDefaultValues = true } });
            B("Hips", "pelvis"); B("Spine", "spine_01"); B("Chest", "spine_02"); B("UpperChest", "spine_03"); B("Neck", "neck_01"); B("Head", "head");
            foreach (var (h, s) in new[] { ("Left", "l"), ("Right", "r") })
            {
                B(h + "Shoulder", "clavicle_" + s); B(h + "UpperArm", "upperarm_" + s); B(h + "LowerArm", "lowerarm_" + s); B(h + "Hand", "hand_" + s);
                B(h + "UpperLeg", "thigh_" + s); B(h + "LowerLeg", "calf_" + s); B(h + "Foot", "foot_" + s); B(h + "Toes", "ball_" + s);
            }
            d.human = list.ToArray(); d.skeleton = new SkeletonBone[0];
            d.upperArmTwist = d.lowerArmTwist = d.upperLegTwist = d.lowerLegTwist = 0.5f; d.armStretch = d.legStretch = 0.05f; d.hasTranslationDoF = false;
            return d;
        }

        void OnPreprocessAnimation()
        {
            if (!Mine || Name != "Moves") return;
            var m = (ModelImporter)assetImporter;
            var clips = m.defaultClipAnimations;
            foreach (var c in clips)
            {
                c.name = c.takeName.Substring(c.takeName.LastIndexOf('|') + 1);
                string n = c.name;
                bool once = n.StartsWith("turn") || n == "interact" || n == "pick-up" || n == "open-door" || n.StartsWith("hit") || n == "zombie-yell" || n == "zombie-rise" || n == "laytoidle" || n == "kneel" || n == "zombie-scratch" || n.StartsWith("jump");
                c.loopTime = c.loopPose = !once;
                // The game moves the characters, the movements only move the limbs.
                c.lockRootRotation = c.lockRootHeightY = c.lockRootPositionXZ = true;
                c.keepOriginalOrientation = c.keepOriginalPositionY = c.keepOriginalPositionXZ = true;
            }
            m.clipAnimations = clips;
        }

        void OnPreprocessTexture()
        {
            if (!Mine) return;
            var t = (TextureImporter)assetImporter;
            bool data = Name.EndsWith("_mask") || Name.EndsWith("_detail") || Name.EndsWith("_arm") || Name.EndsWith("_height") || Name.EndsWith("_fur");
            if (Name.EndsWith("_normal")) t.textureType = TextureImporterType.NormalMap;
            else if (data) t.sRGBTexture = false;
            else if (assetPath.EndsWith(".png")) t.alphaIsTransparency = true;
            // A roughness picture has no see-through part, but Unity keeps smoothness there, so ask for one.
            if (Name.EndsWith("_arm")) t.alphaSource = TextureImporterAlphaSource.FromGrayScale;
            bool big = assetPath.Contains("/Surfaces/") || assetPath.Contains("/Characters/") || assetPath.Contains("/Signs/");
            bool sheet = Name.StartsWith("Mascots_"), half = Name.StartsWith("Merry_") || Name.StartsWith("Containers_"); // eight heads share the first one
            t.maxTextureSize = sheet ? data ? 2048 : 4096 : data ? 1024 : big || half ? 2048 : 1024;
            if (Name.EndsWith("_height")) t.maxTextureSize = 512;
            t.anisoLevel = assetPath.Contains("/Surfaces/") ? 8 : 4;
            t.mipmapEnabled = true; t.streamingMipmaps = true;
            // A bough seen from its tip is a very flat picture. With less than this it falls apart into a lace of holes.
            // Blades of grass are thinner than a point of the picture a few steps away. Without this they thin out to nothing.
            if (Name.StartsWith("grass_") || Name.StartsWith("fern_") || Name.StartsWith("shrub_") || Name.StartsWith("Twigs")) { t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = 0.4f; }
            if (Name.StartsWith("Ivy")) { t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = 0.4f; t.anisoLevel = 8; }
            if (Name.StartsWith("Fir_") || Name.StartsWith("FirFar_") || Name.StartsWith("Bush_")) { t.anisoLevel = 16; t.streamingMipmaps = false; }
            // The job is read on the screen, as large as the screen. There it has to be sharp at every setting, and keep its shape.
            if (Name.StartsWith("Contract_")) { t.npotScale = TextureImporterNPOTScale.None; t.streamingMipmaps = false; t.ignoreMipmapLimit = true; }
            if (assetPath.Contains("/Decals/") || assetPath.Contains("/Signs/")) t.wrapMode = TextureWrapMode.Clamp;
        }

        /// <summary>Pictures that were made for this game. They are right as they are.</summary>
        static bool Own(string name) => name.StartsWith("Mascots_") || name.StartsWith("Merry_") || name.StartsWith("Containers_") || name.StartsWith("Float_") || name.StartsWith("Foam_");

        /// <summary>Unity wants metal in red, shade in green and smoothness in alpha. A worn factory is not a car showroom, so shine is held back.</summary>
        void OnPostprocessTexture(Texture2D t)
        {
            if (!Mine) return;
            if (Name.EndsWith("_arm"))
            {
                var c = t.GetPixels32();
                for (int i = 0; i < c.Length; i++) c[i] = new Color32((byte)(c[i].b * 0.75f), c[i].r, 0, (byte)((255 - c[i].g) * 0.85f));
                t.SetPixels32(c); t.Apply(true);
            }
            else if (Name.EndsWith("_mask") && !assetPath.Contains("/Decals/") && !Own(Name))
            {
                var c = t.GetPixels32();
                // Some packs only have the roughness in here. Read as metal and shade it turns wood into steel and cloth into soot.
                long metal = 0, shade = 0, apart = 0; int n = 0;
                for (int i = 0; i < c.Length; i += 31) { metal += c[i].r; shade += c[i].g; apart += Mathf.Abs(c[i].r - c[i].g); n++; }
                bool gray = apart < n * 3 && metal > n * 8, noShade = gray || shade < n * 20;
                for (int i = 0; i < c.Length; i++) { c[i].r = gray ? (byte)0 : (byte)(c[i].r * 0.7f); if (noShade) c[i].g = 255; c[i].a = (byte)(c[i].a * 0.72f); }
                t.SetPixels32(c); t.Apply(true);
            }
        }
    }
}
