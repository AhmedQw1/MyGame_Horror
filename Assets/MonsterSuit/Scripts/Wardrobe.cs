using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The eight giant heads you can wear. A few lie around inside every night, the others are out on the hill.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Wardrobe : NetworkBehaviour
    {
        public static Wardrobe Instance { get; private set; } public static readonly string[] Names = { "the bear", "the rabbit", "the pig", "the cat", "the duck", "the clown", "the frog", "the wolf" };
        /// <summary>What the customer wrote. Every line fits only one of the eight.</summary>
        public static readonly string[] Letters = { "Golden fur and a red nose. My son says it stares at the fridge.", "Ears longer than my patience. White, or it was.", "Pink, with ears like folded napkins. It snorts at night.", "Black, pointed ears. It knocked my lamp off the shelf. Slowly.", "Yellow, no ears at all, and a beak. It will not stop smiling.", "A blue face and green hair. The nose honks by itself.", "Green, with its eyes on top of its head. It licked the mirror.", "Gray, round ears. It howls when my husband comes home." };
        public Item[] masks; public Transform[] inside, hill; bool placed;
        void OnEnable() => Instance = this; void OnDisable() { if (Instance == this) Instance = null; }
        void Update() { if (!IsSpawned || !IsServer || placed || GameDirector.Instance == null || !GameDirector.Instance.IsSpawned) return; placed = true; var bag = Enumerable.Range(0, masks.Length).OrderBy(_ => Random.value).ToArray(); var a = inside.OrderBy(_ => Random.value).ToArray(); var b = hill.OrderBy(_ => Random.value).ToArray(); for (int i = 0; i < bag.Length; i++) Put(masks[bag[i]], i < 4 ? a[i] : b[i]); }
        static void Put(Item m, Transform at) => m.ServerPlace(at.position, at.eulerAngles.y);
        /// <summary>Everything nobody wears lies on the hill now.</summary>
        public void ServerToHill() { placed = true; var b = hill.OrderBy(_ => Random.value).ToArray(); int n = 0; foreach (var m in masks) if (m.Carrier == null) Put(m, b[n++ % b.Length]); }
        /// <summary>Somewhere inside, for a job that needs this one.</summary>
        public void ServerInside(int kind) { placed = true; var m = masks[kind]; if (m.Carrier != null || !m.Gone.Value && Map.At(m.transform.position + Vector3.up) is { open: false }) return; var free = inside.Where(q => masks.All(o => o == m || o.Gone.Value || Vector3.Distance(o.transform.position, q.position) > 0.9f)).ToArray(); if (free.Length == 0) free = inside; Put(m, free[Random.Range(0, free.Length)]); }
    }
}
