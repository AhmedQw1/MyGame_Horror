using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Toys lie somewhere else every night. Most of them exactly where you put your foot.</summary>
    public class Toybox : NetworkBehaviour
    {
        public Item[] toys; public Transform[] spots; bool done;
        void Update() { if (done || !IsSpawned || !IsServer || GameDirector.Instance == null || !GameDirector.Instance.IsSpawned) return; done = true; var bag = new List<Transform>(spots); foreach (var t in toys) { int k = Random.Range(0, bag.Count); t.ServerPlace(bag[k].position, Random.value * 360f); bag.RemoveAt(k); } }
    }
}
