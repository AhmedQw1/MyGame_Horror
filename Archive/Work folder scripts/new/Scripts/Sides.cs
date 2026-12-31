using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Something that runs next to the list of the night. Nobody has to do it.</summary>
    public abstract class SideQuest : WorkOrder
    {
        public override Turn When => Turn.Side; bool begun;
        /// <summary>They begin when the light comes on.</summary>
        protected virtual void Update() { if (!IsSpawned || !IsServer || begun || GameDirector.Instance == null || !G.IsSpawned || !G.Power.Value) return; begun = true; if (Active.Value) return; Active.Value = true; Begin(); }
        protected void Solved() { if (Done.Value) return; Done.Value = true; SoundRpc("found", Heart, 1f); }
    }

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
        public override void Lines(List<Line> l) => l.Add(new Line("Gerald wants his hat", Done.Value)); public override void Places(List<Vector3> into) { if (Done.Value) return; if (hat.Carrier != null) into.Add(head.position); else if (!hat.Gone.Value) into.Add(hat.transform.position); }
        public override string JobPrompt(int id, PlayerAvatar who) => who.Has(ItemKind.Hat) != null ? "Give Gerald his hat" : "Say hello to Gerald";
        public override void JobUse(int id, PlayerAvatar who) { var i = who.Has(ItemKind.Hat); if (i == null) { if (Time.time < again) return; again = Time.time + 6f; SayRpc("My hat. Somebody took it backstage. My head is cold."); return; } i.ServerRemove(); Solved(); SayRpc("My hat! You are kind. I will point at him for you."); }
        /// <summary>Once he has his hat you can always ask him.</summary>
        public void ServerAsk() { if (Time.time < again) return; again = Time.time + 8f; var h = Monster.Closest(arm.position); var r = h != null ? Map.At(h.transform.position + Vector3.up) : null; SayRpc(h == null ? "He is not here. Enjoy it." : "He is in " + (r != null && rooms.TryGetValue(r.name, out var n) ? n : r != null ? "the " + r.name.ToLowerInvariant() : "a place I cannot see") + "."); }
        [Rpc(SendTo.Everyone)] void SayRpc(string text) => Speech.At(Speech.Gerald, text, head, 14f);
    }
    /// <summary>Asking Gerald, after he has his hat.</summary>
    public class GeraldTalk : Interactable { public GeraldQuest quest; public Transform spot; public override Vector3 Point => spot.position; public override bool Bare => false; public override string Prompt(PlayerAvatar who) => quest.IsSpawned && quest.Done.Value ? "Ask Gerald where he is" : null; public override void ServerUse(PlayerAvatar who) => quest.ServerAsk(); }

    /// <summary>Employee of the month: five times the same man. Put his pictures straight in the order of the years, and something opens far below.</summary>
    public class PortraitQuest : SideQuest
    {
        public Transform[] pictures; public int[] years; public Transform cabinet, door; public GameObject secret; public readonly NetworkVariable<int> Straight = new NetworkVariable<int>(); float open; readonly float[] tilt = { 14, -17, 11, -13, 19 }; public override Vector3 Heart => cabinet.position;
        protected override void Update() { base.Update(); if (!IsSpawned) return; for (int i = 0; i < pictures.Length; i++) { bool on = (Straight.Value >> i & 1) != 0; pictures[i].localRotation = Quaternion.RotateTowards(pictures[i].localRotation, Quaternion.Euler(0, 0, on ? 0 : tilt[i]), Time.deltaTime * 60f); } open = Mathf.MoveTowards(open, Done.Value ? 1 : 0, Time.deltaTime * 0.5f); door.localRotation = Quaternion.Euler(0, -Mathf.SmoothStep(0, 116, open), 0); if (secret.activeSelf != Done.Value) secret.SetActive(Done.Value); }
        public override void Lines(List<Line> l) => l.Add(new Line("Employee of the month: five pictures, oldest first", Done.Value)); public override void Places(List<Vector3> into) { }
        public override string JobPrompt(int id, PlayerAvatar who) => (Straight.Value >> id & 1) != 0 ? null : "Straighten the picture of " + years[id]; public override float JobTime(int id) => 0.5f; public override string JobBlocked(int id, PlayerAvatar who) => null;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if ((Straight.Value >> id & 1) != 0) return; bool early = false; for (int i = 0; i < years.Length; i++) if (years[i] < years[id] && (Straight.Value >> i & 1) == 0) early = true; if (early) { Straight.Value = 0; SoundRpc("no", pictures[id].position, 1f); G.ServerSay("All five hang crooked again. He was hired before that."); return; }
            Straight.Value |= 1 << id; SoundRpc("dial", pictures[id].position, 1f); if (Straight.Value == (1 << years.Length) - 1) { Solved(); SoundRpc("safe_open", cabinet.position, 1f); G.ServerSay("Far below you, a cabinet opens."); }
        }
    }

    /// <summary>Golden buttons. Twelve places, three of them every night. What you found once stays yours, and it buys clothes.</summary>
    public class ButtonQuest : SideQuest
    {
        public Transform[] spots; public GameObject[] buttons; public readonly NetworkVariable<int> Here = new NetworkVariable<int>(); public override Vector3 Heart => transform.position;
        public static int Count { get { int n = 0; for (int i = 0; i < 12; i++) if ((Options.Now.buttons >> i & 1) != 0) n++; return n; } }
        /// <summary>How many pieces of clothing that buys: one for every three buttons.</summary>
        public static int Clothes => Count / 3; public static readonly string[] Names = { "Nothing", "Party hat", "Red nose", "Golden glasses", "Merry's crown" };
        protected override void Begin() { int h = 0; foreach (int k in Enumerable.Range(0, spots.Length).OrderBy(_ => Random.value).Take(3)) h |= 1 << k; Here.Value = h; }
        protected override void Update() { base.Update(); if (!IsSpawned) return; for (int i = 0; i < buttons.Length; i++) { bool on = (Here.Value >> i & 1) != 0; if (buttons[i].activeSelf != on) buttons[i].SetActive(on); if (on) buttons[i].transform.Rotate(0, 50f * Time.deltaTime, 0, Space.World); } }
        public override void Lines(List<Line> l) { int left = 0; for (int i = 0; i < 12; i++) if ((Here.Value >> i & 1) != 0) left++; l.Add(new Line("Golden buttons left tonight: " + left, left == 0)); } public override void Places(List<Vector3> into) { }
        public override string JobPrompt(int id, PlayerAvatar who) => (Here.Value >> id & 1) != 0 ? "Take the golden button" : null;
        public override void JobUse(int id, PlayerAvatar who) { if ((Here.Value >> id & 1) == 0) return; Here.Value &= ~(1 << id); FoundRpc(id); }
        [Rpc(SendTo.Everyone)] void FoundRpc(int id) { Sfx.At("found", spots[id].position); int was = Clothes; bool had = (Options.Now.buttons >> id & 1) != 0; Options.Now.buttons |= 1 << id; Options.Save(); GameDirector.Tell(had ? "You already have this button. It shines anyway." : Clothes > was ? "Golden button " + Count + " of 12. New in your closet: " + Names[Clothes] : "Golden button " + Count + " of 12", 5f); if (Clothes > was) { Options.Now.wear = Clothes; Options.Touch(); } }
    }
}
