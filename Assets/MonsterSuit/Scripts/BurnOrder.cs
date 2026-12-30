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
        public override string Task => "Heat the furnace, then burn the first pattern in it. He comes for whoever carries it.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); int hot = Mathf.RoundToInt(Heat.Value * 100); bool ready = Heat.Value >= 1f; var who = pattern.Carrier;
            if (who == me && ready) { s.Do("Burn the pattern in the furnace", "Hold " + use + " at the fire. Your suit does not fool him now, so stay out of his sight.", "furnace", "carries the pattern").At(furnace.position); return; }
            if (!ready && (Todo.Rank(me) == 0 || who != null)) { s.Do(who == me ? "Put the pattern down and heat the furnace" : "Pump the bellows to heat the furnace", (who == me ? Keys.Show(Keys.Drop) + " puts it down. " : "") + "Hold " + use + " at the bellows next to the fire. It is loud.", "bellows", "heats the furnace").At(bellows.position); s.live = "(" + hot + "%)"; return; }
            if (who != null) { s.Guard(who, "carries the pattern to the furnace, and he can see through their suit", "furnace").At(furnace.position); return; }
            if (!ready) { s.Do("Wait next to the first pattern", "Do not take it before the furnace is hot. A friend is heating it. The suit does not help whoever carries it.", "pattern", "waits for the fire").At(pattern.transform.position); s.live = "(" + hot + "%)"; return; }
            s.Do("Take the first pattern", "It is a large sheet of paper. While you carry it, your suit does not fool him.", "pattern", "fetches the pattern").At(pattern.transform.position);
        }
        public override void Lines(List<Line> l) { bool held = pattern.Holder.Value != ulong.MaxValue; l.Add(new Line("Pump the bellows until the furnace is hot  " + Mathf.RoundToInt(Heat.Value * 100) + "%", Heat.Value >= 1f)); l.Add(new Line("Take the first pattern from the pattern room", held || Done.Value)); l.Add(new Line("Burn it in the furnace, whatever it says", Done.Value)); if (held && !Done.Value) l.Add(new Line("The suit does not help whoever carries it", false)); }
        public override void Places(List<Vector3> into) { if (Heat.Value < 1f) into.Add(bellows.position); if (pattern.Holder.Value == ulong.MaxValue) into.Add(pattern.transform.position); else if (Heat.Value >= 1f) into.Add(furnace.position); }
        // 0 the bellows, 1 the fire
        public override string JobPrompt(int id, PlayerAvatar who) => id == 0 ? (Heat.Value < 1f ? "Pump the bellows" : null) : "Burn the pattern";
        public override string JobBlocked(int id, PlayerAvatar who) => id == 0 ? (who.Load != null ? "Your hands are full" : null) : who.Has(ItemKind.Pattern) == null ? "This needs the first pattern from the pattern room (8)" : Heat.Value < 1f ? "The fire is not hot enough. Pump the bellows first" : null;
        public override bool JobKeeps(int id) => id == 0;
        public override float JobProgress(int id) => Heat.Value;
        public override float JobTime(int id) => id == 1 ? 1.2f : 0f;
        public override void JobUse(int id, PlayerAvatar who) { if (id != 1) return; pattern.ServerRemove(); SoundRpc("burn", furnace.position, 1f); LastRpc(); G.ServerRage(26f, furnace.position); Finish(); }
        [Rpc(SendTo.Everyone)] void LastRpc() => Speech.At(Speech.Paper, "He will hear about thiiis!", furnace, 16f);
        public override void JobHold(int id, PlayerAvatar who, bool on) { if (id != 0) return; if (on && !Pumping.Value) { at = who; Pumping.Value = true; } else if (!on && at == who) { Pumping.Value = false; at = null; } }
        public override int NextJob(PlayerAvatar who, int rank) => rank > 0 ? -2 : Heat.Value < 1f ? 0 : who.Has(ItemKind.Pattern) != null ? 1 : -1;
    }
}
