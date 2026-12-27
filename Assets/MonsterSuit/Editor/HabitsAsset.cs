using System.IO;
using UnityEditor;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Opens the one place where Mr. Hush's strange behaviour is tuned.</summary>
    public static class HabitsAsset
    {
        const string Path_ = "Assets/MonsterSuit/Resources/HushHabits.asset";
        [MenuItem("Monster Suit/Mr. Hush's habits", priority = 40)]
        public static void Open() { Make(); Selection.activeObject = AssetDatabase.LoadAssetAtPath<HushHabits>(Path_); EditorGUIUtility.PingObject(Selection.activeObject); }
        /// <summary>Makes it if it is not there. Never changes numbers somebody has set.</summary>
        public static void Make() { if (File.Exists(Path_)) return; AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<HushHabits>(), Path_); AssetDatabase.SaveAssets(); Debug.Log("[MonsterSuit] habits made"); }
    }
}
