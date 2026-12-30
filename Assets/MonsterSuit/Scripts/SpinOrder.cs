using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Spin cycle. A key went into the wash. Three drums run, one of them rattles. Tear the door open, which is quick and very loud, or lean on the brake until it stands still.</summary>
    public class SpinOrder : WorkOrder
    {
        public Transform[] drums, doors; public Transform crate, lid; public Item key; public GameObject chain, inside; public const float Brake = 8f;
        /// <summary>One bit for each drum: stands still, and was searched.</summary>
        public readonly NetworkVariable<int> Still = new NetworkVariable<int>(), Empty = new NetworkVariable<int>(), KeyIn = new NetworkVariable<int>(), On = new NetworkVariable<int>(-1);
        public readonly NetworkVariable<float> Slow = new NetworkVariable<float>();
        readonly float[] speed = new float[3]; AudioSource[] sound; PlayerAvatar at; float open, rattle, squeal; public override Vector3 Heart => drums[1].position;
        bool Stands(int i) => (Still.Value >> i & 1) != 0; bool Searched(int i) => (Empty.Value >> i & 1) != 0;
        public override void OnNetworkSpawn() { sound = new AudioSource[3]; for (int i = 0; i < 3; i++) sound[i] = Sfx.Endless(drums[i].gameObject, "drum", 0f); open = Done.Value ? 1 : 0; }
        protected override void Begin() => KeyIn.Value = Random.Range(0, 3);

        void Update()
        {
            if (!IsSpawned) return; bool night = Active.Value && !Done.Value; for (int i = 0; i < 3; i++) { float want = !night || Stands(i) ? 0f : On.Value == i ? 1f - Slow.Value * 0.85f : 1f; speed[i] = Mathf.MoveTowards(speed[i], want, Time.deltaTime * (want == 0 ? 2.5f : 0.6f)); drums[i].Rotate(0, 0, speed[i] * 420f * Time.deltaTime, Space.Self); Sfx.Fade(sound[i], speed[i] * 0.8f, 0.6f + speed[i] * 0.4f); bool gap = Stands(i); doors[i].localRotation = Quaternion.RotateTowards(doors[i].localRotation, Quaternion.Euler(0, gap ? 112 : 0, 0), Time.deltaTime * 300f); }
            open = Mathf.MoveTowards(open, Done.Value ? 1 : 0, Time.deltaTime * 0.8f); lid.localRotation = Quaternion.Euler(-Mathf.SmoothStep(0, 98, open), 0, 0); if (chain.activeSelf == Done.Value) chain.SetActive(!Done.Value); if (inside.activeSelf != Done.Value) inside.SetActive(Done.Value);
            if (night && !Stands(KeyIn.Value) && Time.time > rattle) { rattle = Time.time + Random.Range(0.9f, 2.3f); Sfx.At("pick_small", drums[KeyIn.Value].position, 1f, 1.5f); }
            if (!IsServer || On.Value < 0) return; if (at == null || !at.IsSpawned || at.Gone || at.Suit.Value || Vector3.Distance(at.transform.position, drums[On.Value].position) > 3.4f) { On.Value = -1; at = null; return; }
            Slow.Value = Mathf.Min(1f, Slow.Value + Time.deltaTime / Brake); squeal -= Time.deltaTime; if (squeal <= 0) { squeal = 1.6f; G.ServerNoise(drums[On.Value].position, 7f); } if (Slow.Value < 1f) return; Still.Value |= 1 << On.Value; Slow.Value = 0; On.Value = -1; at = null;
        }
        public override string Task => "Stop the washing drums, find the key inside, and open the crate at the loading dock.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); var c = key.Carrier; if (c == me) { s.Do("Open the crate with the key", "The crate has a chain and a padlock. Hold " + use + ".", "crate", "carries the key").In("Dock"); return; }
            if (c != null) { s.Guard(c, "carries the key to the crate", "crate").In("Dock"); return; } if (!key.Gone.Value) { s.Do("Pick up the key", "Somebody has put it down here.", "key", "fetches the key").At(key.transform.position); return; }
            int seen = 0; for (int i = 0; i < 3; i++) if (Searched(i)) seen++; for (int i = 0; i < 3; i++) if (Stands(i) && !Searched(i)) { s.Do("Reach into the open drum", "Hold " + use + " at the drum that stands still.", "drum", "reaches into a drum").In("Laundry"); return; }
            if (On.Value >= 0 && !me.Busy.Value && Todo.Rank(me) > 0) { s.Do("Keep watch at the drums", "A friend holds the brake.", "drum", "keeps watch").In("Laundry"); return; }
            s.Do("Stop a drum and look for the key  (" + (seen + 1) + " of 3)", "Listen: the drum with the key rattles. Hold " + use + " on the brake, slow and quiet. Or tear the door open, fast and loud.", "drum", "stops the drums").In("Laundry");
        }
        public override void Lines(List<Line> l) { bool have = key.Carrier != null || Done.Value; l.Add(new Line("Stop the drums and find the key. One of them rattles", have)); l.Add(new Line("Brake: slow and quiet. Tear open: fast and loud", have)); l.Add(new Line("Open the crate at the loading dock", Done.Value)); }
        public override void Places(List<Vector3> into) { if (key.Carrier != null) { into.Add(crate.position); return; } if (!key.Gone.Value) { into.Add(key.transform.position); return; } for (int i = 0; i < 3; i++) if (!Searched(i)) into.Add(drums[i].position); }
        // 0 to 2 the brakes, 10 to 12 tearing the doors open, 20 to 22 reaching in, 30 the crate
        public override string JobPrompt(int id, PlayerAvatar who) => id == 30 ? "Unlock the crate" : id >= 20 ? Stands(id - 20) && !Searched(id - 20) ? "Reach in" : null : id >= 10 ? Stands(id - 10) ? null : "Tear it open (loud)" : Stands(id) ? null : "Hold the brake (quiet)";
        public override string JobBlocked(int id, PlayerAvatar who) => id == 30 ? who.Has(ItemKind.Key) != null ? null : "The padlock needs the key from the laundry (18)" : who.Load != null ? "Your hands are full" : null;
        public override bool JobKeeps(int id) => id < 3; public override float JobProgress(int id) => On.Value == id ? Slow.Value : 0; public override float JobTime(int id) => id == 30 ? 1.4f : id >= 20 ? 1.1f : 0.5f;
        public override void JobHold(int id, PlayerAvatar who, bool on) { if (id > 2) return; if (on && On.Value < 0 && !Stands(id)) { at = who; Slow.Value = 0; On.Value = id; } else if (!on && at == who) { at = null; On.Value = -1; Slow.Value = 0; } }
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id == 30) { var k = who.Has(ItemKind.Key); if (k == null) return; k.ServerRemove(); SoundRpc("safe_open", crate.position, 1f); G.ServerNoise(crate.position, 8f); G.ServerSay("Thirty one time cards. All stamped in. None stamped out."); Finish(); return; }
            if (id >= 20) { int i = id - 20; if (!Stands(i) || Searched(i)) return; Empty.Value |= 1 << i; if (i == KeyIn.Value) { key.ServerPlace(drums[i].position, 0); if (who.CanTake(key)) key.Holder.Value = who.NetworkObjectId; else key.ServerDrop(who.transform.position); return; } if (Random.value < 0.55f) { SoundRpc("dummy_grab", drums[i].position, 1f); who.GrabbedRpc(drums[i].position); G.ServerSay("A wet glove shook your hand."); G.ServerNoise(drums[i].position, 14f); } else G.ServerSay(Random.value < 0.5f ? "One sock. The other one is still at work." : "Only foam. It tastes of roses."); return; }
            if (id >= 10) { int i = id - 10; if (Stands(i)) return; Still.Value |= 1 << i; if (On.Value == i) { On.Value = -1; at = null; } SoundRpc("drum_stop", drums[i].position, 1f); G.ServerNoise(drums[i].position, 38f); who.ShoveRpc((who.transform.position - drums[i].position).normalized * 5f, false); }
        }
        public override int NextJob(PlayerAvatar who, int rank) { if (who.Has(ItemKind.Key) != null) return 30; if (key.Carrier != null || rank > 0) return -2; if (!key.Gone.Value) return -1; for (int i = 0; i < 3; i++) if (Stands(i) && !Searched(i)) return 20 + i; for (int i = 0; i < 3; i++) { int k = (KeyIn.Value + 1 + i) % 3; if (!Stands(k)) return who.NetworkObjectId % 2 == 0 ? k : 10 + k; } return -2; }
    }
}
