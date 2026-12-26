using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Burn the pattern. The first suit he ever drew. While you carry it, no suit hides you from him. And it talks.</summary>
    public class BurnOrder : WorkOrder
    {
        public Item pattern; public Transform[] places; public Transform furnace, bellows; public Light fire; public ParticleSystem flames; public const float Seconds = 9f;
        public readonly NetworkVariable<float> Heat = new NetworkVariable<float>(); public readonly NetworkVariable<bool> Pumping = new NetworkVariable<bool>();
        static readonly string[] far = { "Please. I am only paper.", "Where are we going?", "You have warm hands.", "I can be a kite. I would like to be a kite.", "He is not angry with me. He is angry with you.", "Fold me. Do not burn me." }, close = { "It is hot in here.", "I smell coal. Why do I smell coal?", "I know where he is. Turn around and I tell you.", "Not the fire! I have edges! They burn first!" };
        PlayerAvatar at; float noise, low, beg = 3f; int said; AudioSource roar;
        public override void OnNetworkSpawn() { roar = Sfx.Endless(furnace.gameObject, "fire", 0.25f); low = fire.intensity; }
        protected override void Begin() { pattern.ServerPlace(places[Random.Range(0, places.Length)].position, places[0].eulerAngles.y); said = Random.Range(0, 6); }

        void Update()
        {
            if (!IsSpawned) return; float h = Done.Value ? 1f : Heat.Value; Sfx.Fade(roar, 0.25f + h * 0.75f); fire.intensity = low * (1f + h * 3f) * (0.85f + 0.3f * Mathf.PerlinNoise(Time.time * 7f, 0)); var e = flames.emission; e.rateOverTime = 4f + h * 46f; bellows.localScale = new Vector3(1, Pumping.Value ? 0.75f + 0.25f * Mathf.Sin(Time.time * 6f) : 1f, 1);
            if (!IsServer) return; Beg(Time.deltaTime); if (!Pumping.Value) { if (Heat.Value > 0 && !Done.Value && Heat.Value < 1f) Heat.Value = Mathf.Max(0, Heat.Value - Time.deltaTime / 60f); return; }
            if (at == null || !at.IsSpawned || at.Gone || at.Suit.Value || Vector3.Distance(at.transform.position, bellows.position) > 3f) { Pumping.Value = false; at = null; return; } Heat.Value = Mathf.Min(1f, Heat.Value + Time.deltaTime / Seconds); noise -= Time.deltaTime; if (noise <= 0) { noise = 0.8f; SoundRpc("bellows", bellows.position, 1f); G.ServerNoise(bellows.position, 12f); } if (Heat.Value >= 1f) { Pumping.Value = false; at = null; }
        }
        /// <summary>It begs, and a little louder near the fire. Never while he hunts you: then you have other worries.</summary>
        void Beg(float dt) { var who = pattern.Gone.Value ? null : pattern.Carrier; if (who == null || Monster.Hunted(who)) { beg = Mathf.Max(beg, 2f); return; } beg -= dt; if (beg > 0) return; beg = Random.Range(8f, 12f); BegRpc((byte)(said++ % 60), Vector3.Distance(who.transform.position, furnace.position) < 9f); G.ServerNoise(who.transform.position, 6f); }
        [Rpc(SendTo.Everyone)] void BegRpc(byte line, bool near) { var l = near ? close : far; Speech.At(Speech.Paper, l[line % l.Length], pattern.transform, 9f); }
        public override void Lines(List<Line> l) { bool held = pattern.Holder.Value != ulong.MaxValue; l.Add(new Line("Take the first pattern from the pattern room", held || Done.Value)); l.Add(new Line("Heat the furnace with the bellows  " + Mathf.RoundToInt(Heat.Value * 100) + "%", Heat.Value >= 1f)); l.Add(new Line("Burn it, whatever it says", Done.Value)); if (held && !Done.Value) l.Add(new Line("He knows what you are holding. The suit does not help now.", false)); }
        public override void Places(List<Vector3> into) { if (Heat.Value < 1f) into.Add(bellows.position); if (pattern.Holder.Value == ulong.MaxValue) into.Add(pattern.transform.position); else if (Heat.Value >= 1f) into.Add(furnace.position); }
        // 0 the bellows, 1 the fire
        public override string JobPrompt(int id, PlayerAvatar who) => id == 0 ? (Heat.Value < 1f ? "Pump the bellows" : null) : "Burn the pattern";
        public override string JobBlocked(int id, PlayerAvatar who) => id == 0 ? (who.Load != null ? "Your hands are full" : null) : who.Has(ItemKind.Pattern) == null ? "You do not have the pattern" : Heat.Value < 1f ? "The fire is not hot enough" : null;
        public override bool JobKeeps(int id) => id == 0;
        public override float JobProgress(int id) => Heat.Value;
        public override float JobTime(int id) => id == 1 ? 1.2f : 0f;
        public override void JobUse(int id, PlayerAvatar who) { if (id != 1) return; pattern.ServerRemove(); SoundRpc("burn", furnace.position, 1f); LastRpc(); G.ServerRage(26f, furnace.position); Finish(); }
        [Rpc(SendTo.Everyone)] void LastRpc() => Speech.At(Speech.Paper, "He will hear about thiiis!", furnace, 16f);
        public override void JobHold(int id, PlayerAvatar who, bool on) { if (id != 0) return; if (on && !Pumping.Value) { at = who; Pumping.Value = true; } else if (!on && at == who) { Pumping.Value = false; at = null; } }
        public override int NextJob(PlayerAvatar who, int rank) => rank > 0 ? -2 : Heat.Value < 1f ? 0 : who.Has(ItemKind.Pattern) != null ? 1 : -1;
    }
}
