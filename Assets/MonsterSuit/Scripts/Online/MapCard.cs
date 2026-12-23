using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// One map, as the menu and the network see it. Put a card into Resources/Maps and the map is in the game: in the list of the room, in public lists,
    /// for friends who come in late, and in every automatic test. Nothing else has to know about it.
    /// </summary>
    [CreateAssetMenu(menuName = "Monster Suit/Map card")]
    public class MapCard : ScriptableObject
    {
        /// <summary>Never change this once players have it. It is what the computers send to each other.</summary>
        public string id = "costume-works"; public string title = "The Costume Works"; public string scene = "Map01_CostumeWorks";
        /// <summary>The line above the title when the night begins.</summary>
        public string job = "JOB ONE"; public string owner = "Hollow & Sons. Closed for years.";
        [TextArea] public string about = ""; public Texture2D picture;
        /// <summary>Where it stands in the list, and for how many people it works.</summary>
        public int place = 1; [Range(1, 4)] public int least = 1, most = 4;
        /// <summary>Only for automatic tests. Players never see it.</summary>
        public bool hidden;
    }

    [NoAutoStaticsCleanup]
    public static class Maps
    {
        static MapCard[] all;
        public static MapCard[] All => all ??= Resources.LoadAll<MapCard>("Maps").Where(c => !c.hidden || AutoTest.Runs).OrderBy(c => c.place).ToArray();
        public static MapCard First => All.Length > 0 ? All[0] : null;
        /// <summary>The map with this id. An id nobody knows gives the first map, so an old setting never breaks the menu.</summary>
        public static MapCard Get(string id) { foreach (var c in All) if (c.id == id) return c; return First; }
        public static MapCard Of(string scene) { foreach (var c in All) if (c.scene == scene) return c; return null; }
        public static MapCard Next(string id, int by) { int i = Array.FindIndex(All, c => c.id == id); return All[((i < 0 ? 0 : i) + by + All.Length) % All.Length]; }
        public static bool Is(string scene) => Of(scene) != null;
    }
}
