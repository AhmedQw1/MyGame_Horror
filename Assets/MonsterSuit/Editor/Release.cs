using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>What a player gets: the game with its name and icon in Builds, and one file that installs it.</summary>
    public static class Release
    {
        const string Icon = "Assets/MonsterSuit/Icon/Icon.png";

        /// <summary>The name decides where Windows keeps the settings of the players. Changing it again means that everybody starts over, unless Options.Adopt learns the old place.</summary>
        public static void Identity()
        {
            PlayerSettings.companyName = "AhmedQw1"; PlayerSettings.productName = "Monster Suit"; var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(Icon); if (picture == null) { UnityEngine.Debug.LogError("[MonsterSuit] error: the icon is missing: " + Icon); return; }
            var all = new Texture2D[PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application).Length]; for (int i = 0; i < all.Length; i++) all[i] = picture; PlayerSettings.SetIcons(NamedBuildTarget.Standalone, all, IconKind.Application); AssetDatabase.SaveAssets(); UnityEngine.Debug.Log("[MonsterSuit] name and icon set, version " + PlayerSettings.bundleVersion);
        }

        /// <summary>Everything in one step. The version comes from the project settings (Player, Version).</summary>
        [MenuItem("Monster Suit/Make the game and its installer", priority = 60)]
        public static void Make()
        {
            string version = PlayerSettings.bundleVersion, root = Path.GetDirectoryName(Application.dataPath), to = Path.Combine(root, "Builds", "Monster Suit " + version);
            if (Directory.Exists(to)) { EditorUtility.DisplayDialog("Monster Suit " + version, "This version is already in Builds.\n\nRaise the version first: Edit > Project Settings > Player > Version. To pack the game that is already there, double-click Installer/Make installer.bat.", "OK"); return; }
            if (!Interface.Export(Path.Combine(to, "MonsterSuit.exe"))) { EditorUtility.DisplayDialog("Monster Suit " + version, "The game could not be made. The red lines in the Console say why.", "OK"); return; }
            Process.Start(new ProcessStartInfo(Path.Combine(root, "Installer", "Make installer.bat")) { UseShellExecute = true });
        }
    }
}
