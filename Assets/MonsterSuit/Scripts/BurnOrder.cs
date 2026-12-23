using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Burn the pattern. The first suit he ever drew. While you carry it, no suit hides you from him.</summary>
    public class BurnOrder : WorkOrder
    {
        public Item pattern; public Transform[] places; public Transform furnace, bellows; public Light fire; public ParticleSystem flames; public const float Seconds = 9f;
        public readonly NetworkVariable<float> Heat = new NetworkVariable<float>(); public readonly NetworkVariable<bool> Pumping = new NetworkVariable<bool>();
        PlayerAvatar at; float noise, low; AudioSource roar;
        public override void OnNetworkSpawn() { roar = Sfx.Endless(furnace.gameObject, "fire", 0.25f); low = fire.intensity; }
        protected override void Begin() => pattern.ServerPlace(places[Random.Range(0, places.Length)].position, places[0].eulerAngles.y);

        void Update()
        {
            if (!IsSpawned) return; float h = Done.Value ? 1f : Heat.Value; Sfx.Fade(roar, 0.25f + h * 0.75f); fire.intensity = low * (1f + h * 3f) * (0.85f + 0.3f * Mathf.PerlinNoise(Time.time * 7f, 0)); var e = flames.emission; e.rateOverTime = 4f + h * 46f; bellows.localScale = new Vector3(1, Pumping.Value ? 0.75f + 0.25f * Mathf.Sin(Time.time * 6f) : 1f, 1);
            if (!IsServer) return; if (!Pumping.Value) { if (Heat.Value > 0 && !Done.Value && Heat.Value < 1f) Heat.Value = Mathf.Max(0, Heat.Value - Time.deltaTime / 60f); return; }
            if (at == null || !at.IsSpawned || at.Gone || at.Suit.Value || Vector3.Distance(at.transform.position, bellows.position) > 3f) { Pumping.Value = false; at = null; return; } Heat.Value = Mathf.Min(1f, Heat.Value + Time.deltaTime / Seconds); noise -= Time.deltaTime; if (noise <= 0) { noise = 0.8f; SoundRpc("bellows", bellows.position, 1f); G.ServerNoise(bellows.position, 12f); } if (Heat.Value >= 1f) { Pumping.Value = false; at = null; }
        }
        public override void Lines(List<Line> l) { bool held = pattern.Holder.Value != ulong.MaxValue; l.Add(new Line("Take the first pattern from the pattern room", held || Done.Value)); l.Add(new Line("Heat the furnace with the bellows  " + Mathf.RoundToInt(Heat.Value * 100) + "%", Heat.Value >= 1f)); l.Add(new Line("Burn it", Done.Value)); if (held && !Done.Value) l.Add(new Line("He knows what you are holding. The suit does not help now.", false)); }
        public override void Places(List<Vector3> into) { if (Heat.Value < 1f) into.Add(bellows.position); if (pattern.Holder.Value == ulong.MaxValue) into.Add(pattern.transform.position); else if (Heat.Value >= 1f) into.Add(furnace.position); }
        // 0 the bellows, 1 the fire
        public override string JobPrompt(int id, PlayerAvatar who) => id == 0 ? (Heat.Value < 1f ? "Pump the bellows" : null) : "Burn the pattern";
        public override string JobBlocked(int id, PlayerAvatar who) => id == 0 ? (who.Big != null ? "Your hands are full" : null) : who.Has(ItemKind.Pattern) == null ? "You do not have the pattern" : Heat.Value < 1f ? "The fire is not hot enough" : null;
        public override bool JobKeeps(int id) => id == 0;
        public override float JobProgress(int id) => Heat.Value;
        public override float JobTime(int id) => id == 1 ? 1.2f : 0f;
        public override void JobUse(int id, PlayerAvatar who) { if (id != 1) return; pattern.ServerRemove(); SoundRpc("burn", furnace.position, 1f); G.ServerRage(26f, furnace.position); Finish(); }
        public override void JobHold(int id, PlayerAvatar who, bool on) { if (id != 0) return; if (on && !Pumping.Value) { at = who; Pumping.Value = true; } else if (!on && at == who) { Pumping.Value = false; at = null; } }
    }
}
