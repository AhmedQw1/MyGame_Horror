using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The last float. A battery for the cake, then its four lamps in the order it shows you. When it works, it plays its organ, and everybody knows where you are.</summary>
    public class FloatOrder : WorkOrder
    {
        public Item battery; public Transform[] places, buttons; public Transform slot, organ; public GameObject inSlot; public Renderer[] lamps; public Light[] glow; public Material[] on; public Material off;
        public readonly NetworkVariable<bool> Power = new NetworkVariable<bool>(); public readonly NetworkVariable<int> Song = new NetworkVariable<int>(), Step = new NetworkVariable<int>(); public readonly NetworkVariable<double> Since = new NetworkVariable<double>(), Ended = new NetworkVariable<double>(-1);
        const int Notes = 4; float[] press = new float[4]; float wrong, noise, played = -1; AudioSource music; int shown = -1; static readonly float[] pitch = { 0.75f, 0.94f, 1.12f, 1.5f }; public override Vector3 Heart => slot.position;
        int Note(int i) => Song.Value >> (i * 2) & 3;
        public override void OnNetworkSpawn() { music = Sfx.Endless(organ.gameObject, "organ", 0f); }
        protected override void Begin() { battery.ServerPlace(places[Random.Range(0, places.Length)].position, Random.value * 360f); int s = 0, last = -1; for (int i = 0; i < Notes; i++) { int k = Random.Range(0, 4); if (k == last) k = (k + 1) % 4; s |= k << (i * 2); last = k; } Song.Value = s; }
        /// <summary>Which lamp the cake shows now. It plays the whole row, rests, and starts again, until somebody presses the first right button.</summary>
        int Showing(out int note) { note = -1; if (!Power.Value || Done.Value || Step.Value > 0 || Time.time < wrong) return -1; float t = (float)((G.Now - Since.Value) % 6.2) - 0.7f; if (t < 0) return -1; int i = (int)(t / 0.85f); if (i >= Notes || t - i * 0.85f > 0.6f) return -1; note = i; return Note(i); }

        void Update()
        {
            if (!IsSpawned) return; if (inSlot.activeSelf != Power.Value) inSlot.SetActive(Power.Value); int now = Showing(out int note); bool party = Done.Value && Ended.Value >= 0 && G.Now - Ended.Value < 16; Sfx.Fade(music, party ? 1f : 0f); if (note != shown) { shown = note; if (note >= 0) Sfx.At("tooth", lamps[now].transform.position, 0.8f, pitch[now]); }
            for (int i = 0; i < 4; i++) { press[i] = Mathf.Max(0, press[i] - Time.deltaTime); bool lit = i == now || press[i] > 0 || Time.time < wrong && Mathf.Repeat(Time.time, 0.3f) < 0.15f && !Options.Now.calmLights || Done.Value && (!party || (int)(Time.time * 5f) % 4 != i); if (glow[i].enabled != lit) { glow[i].enabled = lit; lamps[i].sharedMaterial = lit ? on[i] : off; } buttons[i].localPosition = Vector3.MoveTowards(buttons[i].localPosition, new Vector3(buttons[i].localPosition.x, buttons[i].localPosition.y, press[i] > 0 ? -0.03f : 0), Time.deltaTime * 0.6f); }
            if (!IsServer || !party) return; noise -= Time.deltaTime; if (noise <= 0) { noise = 2.5f; G.ServerNoise(organ.position, 70f); }
        }
        public override string Task => "Find a battery, carry it to the cake float outside, and press its buttons in the right order.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); if (Power.Value) { s.Do("Watch the lamps, then press the same order  (" + (Step.Value + 1) + " of 4)", "Four lamps light up one after another. Press their buttons in that order. A wrong one starts it again.", "cake", "presses the buttons").In("Floats"); return; }
            if (battery.Carrier == me) { s.Do("Carry the battery to the cake float", "The cake is the biggest float, with a candle on top. Hold " + use + " at its battery box.", "cake", "carries the battery").In("Floats"); return; }
            if (battery.Carrier is { } who) { s.Guard(who, "carries the battery to the cake float", "cake").In("Floats"); return; } s.Do("Find the battery", "It is heavy and fills both hands.", "battery", "looks for the battery").Search(battery.transform.position, places, 11);
        }
        public override void Lines(List<Line> l) { l.Add(new Line("Find the battery", battery.Carrier != null || Power.Value)); l.Add(new Line("Carry it to the cake float outside", Power.Value)); l.Add(new Line("Press the buttons in the order of the lamps" + (Power.Value ? "  " + Step.Value + " of 4" : ""), Done.Value)); l.Add(new Line("Then hide. It plays loud music", false)); }
        public override void Places(List<Vector3> into) { if (Power.Value) { into.Add(slot.position); return; } if (battery.Carrier != null) into.Add(slot.position); else into.Add(battery.transform.position); }
        // 0 the battery box, 1 to 4 the buttons
        static readonly string[] color = { "red", "gold", "blue", "green" };
        public override string JobPrompt(int id, PlayerAvatar who) => id == 0 ? Power.Value ? null : "Connect the battery" : Power.Value ? "Press " + color[id - 1] : null;
        public override string JobBlocked(int id, PlayerAvatar who) => id == 0 && who.Has(ItemKind.Battery) == null ? "This needs the battery from your work order" : null;
        public override float JobTime(int id) => id == 0 ? 1.2f : 0f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id == 0) { var b = who.Has(ItemKind.Battery); if (b == null || Power.Value) return; b.ServerRemove(); Power.Value = true; Since.Value = G.Now; SoundRpc("switch", slot.position, 1f); G.ServerNoise(slot.position, 8f); return; }
            if (!Power.Value) return; int k = id - 1; if (Note(Step.Value) == k) { PressRpc(k); Step.Value++; G.ServerNoise(slot.position, 6f); if (Step.Value < Notes) return; Ended.Value = G.Now; G.ServerSay("It works! It works very loudly. Hide."); Finish(); return; }
            Step.Value = 0; Since.Value = G.Now + 1.6; WrongRpc(); G.ServerSay("Wrong button. Watch the lamps and start again."); G.ServerNoise(slot.position, 24f);
        }
        [Rpc(SendTo.Everyone)] void PressRpc(int k) { press[k] = 0.5f; Sfx.At("tooth", lamps[k].transform.position, 1f, pitch[k]); }
        [Rpc(SendTo.Everyone)] void WrongRpc() { wrong = Time.time + 1.3f; Sfx.At("honk", organ.position, 1f, 0.6f); }
        public override int NextJob(PlayerAvatar who, int rank) => rank > 0 ? -2 : Power.Value ? 1 + Note(Step.Value & 3) : who.Has(ItemKind.Battery) != null ? 0 : -1;
    }
}
