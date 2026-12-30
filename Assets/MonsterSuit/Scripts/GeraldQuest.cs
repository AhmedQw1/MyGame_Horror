using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Gerald is a scarecrow. He wants his hat back. Whoever brings it gets a friend who always knows where Mr. Hush is.</summary>
    public class GeraldQuest : SideQuest
    {
        public Item hat; public Transform[] places; public Transform head, arm; public GameObject worn; float again; public override Vector3 Heart => head.position;
        static readonly Dictionary<string, string> rooms = new Dictionary<string, string> { { "Hall", "the sewing hall" }, { "Clock", "the break room" }, { "Wash", "the washroom" }, { "Store", "the figure store" }, { "Fitting", "the fitting room" }, { "Dye", "the dye works" }, { "Boiler", "the boiler room" }, { "Pattern", "the pattern room" }, { "Dock", "the loading dock" }, { "Office", "his office" }, { "Heads", "the heads department" }, { "Cloak", "the cloakroom" }, { "Film", "the film corridor" }, { "Booth", "the projection booth" }, { "Machines", "the machines under the stage" }, { "Floats", "the float graveyard" }, { "Scrap", "here. Behind you" } };
        protected override void Begin() => hat.ServerPlace(places[Random.Range(0, places.Length)].position, Random.value * 360f);
        protected override void Update()
        {
            base.Update(); if (!IsSpawned) return; if (worn.activeSelf != Done.Value) worn.SetActive(Done.Value); if (!Done.Value) return; var h = Monster.Closest(arm.position); var to = h != null ? h.transform.position - arm.position : new Vector3(0, -1f, 0.1f); to.y = h != null ? 0 : to.y; if (h != null) to = Quaternion.Euler(0, Mathf.Sin(Time.time * 0.7f) * 7f, 0) * to; arm.rotation = Quaternion.Slerp(arm.rotation, Quaternion.LookRotation(to), 1f - Mathf.Exp(-1.2f * Time.deltaTime));
        }
        public override void Lines(List<Line> l) => l.Add(new Line("Find a top hat for Gerald, the scarecrow on the hill", Done.Value)); public override void Places(List<Vector3> into) { if (Done.Value) return; if (hat.Carrier != null) into.Add(head.position); else if (!hat.Gone.Value) into.Add(hat.transform.position); }
        public override string JobPrompt(int id, PlayerAvatar who) => who.Has(ItemKind.Hat) != null ? "Give Gerald his hat" : "Say hello to Gerald";
        public override void JobUse(int id, PlayerAvatar who) { var i = who.Has(ItemKind.Hat); if (i == null) { if (Time.time < again) return; again = Time.time + 6f; SayRpc("My hat. Somebody took it backstage. My head is cold."); return; } i.ServerRemove(); Solved(); SayRpc("My hat! You are kind. I will point at him for you."); }
        /// <summary>Once he has his hat you can always ask him.</summary>
        public void ServerAsk() { if (Time.time < again) return; again = Time.time + 8f; var h = Monster.Closest(arm.position); var r = h != null ? Map.At(h.transform.position + Vector3.up) : null; SayRpc(h == null ? "He is not here. Enjoy it." : "He is in " + (r != null && rooms.TryGetValue(r.name, out var n) ? n : r != null ? "the " + r.name.ToLowerInvariant() : "a place I cannot see") + "."); }
        [Rpc(SendTo.Everyone)] void SayRpc(string text) => Speech.At(Speech.Gerald, text, head, 14f);
    }
}
