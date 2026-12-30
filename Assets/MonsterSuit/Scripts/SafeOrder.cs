using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Bloopers. Three old reels from the show. On each one the quiet host says "hush". How often he says it, that is the code of the safe.</summary>
    public class SafeOrder : WorkOrder
    {
        public Item[] tapes; public Transform[] places; public Transform deck, safe, lid, screen, talk; public Transform[] dials; public Lettering[] numbers; public GameObject reel; public Light deckLight, beam; public Renderer picture; public Lettering card; public Camera eye; public Texture2D[] frames;
        public readonly NetworkVariable<int> Code = new NetworkVariable<int>(), Dial = new NetworkVariable<int>(), Heard = new NetworkVariable<int>(), Playing = new NetworkVariable<int>(), Which = new NetworkVariable<int>();
        /// <summary>What they say at the beginning. The first is one of the early years, the second a late one, and the third is always tonight.</summary>
        static readonly string[] Reels = { "Good evening children! Who wants to be a monster?", "1938. A thousand bears sold, and nobody came back to complain!", "1946. My friend in the corner does not like noise. Wave to him. Quietly!", "1953. Today we learn how to put it on! Taking it off is next week.", "Good evening children. Please do not leave.", "1957. Eleven children today. One of them clapped.", "1960. Nobody came. The show went on.", "1961. The seats are full again. I made them myself.", "Tonight. Four new faces." };
        float playFor, open; int knocked; float nextKnock, cardUntil, roll, nextFrame, beamPower; AudioSource hiss; MaterialPropertyBlock block; RenderTexture live; int frame, shown;
        int Digit(int packed, int i) => packed >> (i * 4) & 15;
        public override void OnNetworkSpawn() { hiss = Sfx.Endless(deck.gameObject, "projector", 0f); beamPower = beam.intensity; beam.enabled = false; eye.enabled = false; Playing.OnValueChanged += (_, now) => Started(now); }
        public override void OnNetworkDespawn() { if (live != null) { eye.targetTexture = null; live.Release(); Destroy(live); live = null; } }
        protected override void Begin() { Code.Value = Random.Range(2, 8) | Random.Range(2, 8) << 4 | Random.Range(2, 8) << 8; Which.Value = Random.Range(0, 4) | Random.Range(4, 8) << 4 | 8 << 8; Spread(tapes.ToList(), places.ToList()); }

        void Update()
        {
            if (!IsSpawned) return; for (int i = 0; i < 3; i++) { numbers[i].Text = Digit(Dial.Value, i).ToString(); dials[i].localRotation = Quaternion.RotateTowards(dials[i].localRotation, Quaternion.Euler(0, 0, -36f * Digit(Dial.Value, i)), Time.deltaTime * 220f); }
            open = Mathf.MoveTowards(open, Done.Value ? 1f : 0f, Time.deltaTime * 0.7f); lid.localRotation = Quaternion.Euler(0, Mathf.SmoothStep(0, 105, open), 0); bool on = Playing.Value > 0; Sfx.Fade(hiss, on ? 1f : 0f); deckLight.enabled = on; if (reel.activeSelf != on) reel.SetActive(on); if (on) reel.transform.Rotate(0, 0, 140f * Time.deltaTime, Space.Self); Film(on);
            if (!IsServer || !on) return; playFor += Time.deltaTime; int n = Digit(Code.Value, Playing.Value - 1); if (knocked < n && playFor > nextKnock) { knocked++; nextKnock = playFor + Random.Range(1f, 1.7f); HushRpc(); G.ServerNoise(deck.position, 11f); } if (knocked >= n && playFor > nextKnock + 1.4f) { Heard.Value |= 1 << (Playing.Value - 1); Playing.Value = 0; }
        }

        /// <summary>The screen comes down while a reel runs, and the light of the film flickers over the whole theater.</summary>
        void Film(bool on)
        {
            roll = Mathf.MoveTowards(roll, on ? 1f : 0f, Time.deltaTime * 0.9f); if (screen.gameObject.activeSelf != roll > 0.01f) screen.gameObject.SetActive(roll > 0.01f); screen.localScale = new Vector3(1, Mathf.Max(0.02f, Mathf.SmoothStep(0, 1, roll)), 1); beam.enabled = on; if (!on) { card.Text = ""; return; }
            bool calm = Options.Now.calmLights; float f = calm ? 0.9f : 0.75f + 0.25f * Mathf.PerlinNoise(Time.time * 18f, 3f); beam.intensity = beamPower * f; bool words = Time.time < cardUntil; card.Text = words ? "HUSH" : "";
            if (Time.time > nextFrame) { nextFrame = Time.time + (Playing.Value == 3 ? 0.12f : Random.Range(1.6f, 3.2f)); frame++; if (Playing.Value == 3) { if (live == null) { live = new RenderTexture(320, 240, 24) { name = "Reel 3" }; eye.targetTexture = live; } var me = PlayerAvatar.Local; eye.enabled = me != null && Vector3.Distance(me.transform.position, screen.position) < 26f; } }
            else if (eye.enabled) eye.enabled = false;
            block ??= new MaterialPropertyBlock(); Texture tex = Playing.Value == 3 && live != null ? live : frames[(frame + Playing.Value * 2) % frames.Length]; block.SetTexture("_BaseMap", tex); block.SetTexture("_EmissionMap", tex); var tone = new Color(1f, 0.86f, 0.62f) * (words ? 0.06f : 0.75f * f); block.SetColor("_BaseColor", words ? Color.black : new Color(0.6f, 0.52f, 0.4f)); block.SetColor("_EmissionColor", tone); block.SetVector("_BaseMap_ST", new Vector4(1, 1, 0, calm ? 0 : Random.value < 0.04f ? 0.06f : 0)); picture.SetPropertyBlock(block);
        }
        void Started(int now)
        {
            if (now == 0 || now == shown) { shown = now; if (now == 0) eye.enabled = false; return; } shown = now; Sfx.At("film_roll", screen.position, 0.8f);
            int id = Mathf.Clamp(Digit(Which.Value, now - 1), 0, Reels.Length - 1); Speech.At(id < 4 ? Speech.Merry : Speech.Weak, Reels[id], talk, 24f); if ((Options.Now.reels >> id & 1) == 0) { Options.Now.reels |= 1 << id; Options.Save(); }
        }
        [Rpc(SendTo.Everyone)] void HushRpc() { cardUntil = Time.time + 0.7f; Sfx.At("hush_film", talk.position); Sfx.At("hush_film", deck.position, 0.8f); }

        public override string Task => "Find three film reels and show them. Count how often he says HUSH: that is the code of the safe.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); const string code = "First number: reel 1. Second: reel 2. Third: reel 3."; if (Heard.Value == 7) { s.Do("Open the safe with the three numbers", code + " Each one is how often he said HUSH. Not sure? Show the reel again.", "safe", "opens the safe").In("Office"); return; }
            if (Playing.Value > 0) { s.Do("Count how often he says HUSH", "This is reel " + Playing.Value + ", so it is number " + Playing.Value + " of the code. Remember it.", "projector", "watches reel " + Playing.Value).In("Booth"); return; }
            var next = NextTape(me); if (next != null) { s.Do("Show reel " + next.variant + " in the projector", "Hold " + use + " at the projector. Then count how often he says HUSH.", "projector", "carries reel " + next.variant).In("Booth"); return; }
            var open = new List<int>(); int have = 0; for (int i = 0; i < 3; i++) if ((Heard.Value >> i & 1) != 0) have++; else foreach (var t in tapes) if (t.variant == i + 1) { if (t.Holder.Value == ulong.MaxValue && !t.Gone.Value) open.Add(i); else have++; } int k = Todo.Share(open, me);
            if (k < 0) { s.Do("Meet your friends at the projector", "They carry the last reels. Count how often he says HUSH.", "projector", "goes to the projector").In("Booth"); return; } Item tape = null; foreach (var t in tapes) if (t.variant == k + 1) tape = t;
            s.Do("Find film reel " + (k + 1) + "  (" + Mathf.Min(3, have + 1) + " of 3)", "A flat, round metal reel. It glows a little.", "reel", "looks for reel " + (k + 1)).Search(tape.transform.position, places, k + 17);
        }
        public override void Lines(List<Line> l)
        {
            int have = 0; foreach (var t in tapes) if (t.Holder.Value != ulong.MaxValue) have++; int heard = 0; for (int i = 0; i < 3; i++) if ((Heard.Value >> i & 1) != 0) heard++;
            l.Add(new Line("Find the film reels  " + Mathf.Max(have, heard) + " of 3", have >= 3 || heard >= 3)); l.Add(new Line("Show them in the projector and count how often he says HUSH  " + heard + " of 3", heard >= 3)); l.Add(new Line("Open the safe. Reel 1, 2 and 3 are its three numbers", Done.Value));
        }
        public override void Places(List<Vector3> into) { if (Heard.Value == 7) { into.Add(safe.position); return; } var me = PlayerAvatar.Local; if (me != null && me.Has(ItemKind.Tape) != null && NextTape(me) != null) { into.Add(deck.position); return; } foreach (var t in tapes) if (t.Holder.Value == ulong.MaxValue && !t.Gone.Value) into.Add(t.transform.position); }
        Item NextTape(PlayerAvatar who) { Item any = null; foreach (var t in tapes) if (t.Holder.Value == who.NetworkObjectId) { if ((Heard.Value >> (t.variant - 1) & 1) == 0 && (any == null || t.variant < any.variant)) any = t; } return any; }
        // 0 to 2 the dials, 5 the handle, 10 the projector
        public override string JobPrompt(int id, PlayerAvatar who)
        {
            if (id < 3) return "Turn dial " + (id + 1); if (id == 5) return "Try the handle"; if (Playing.Value > 0) return null; var next = NextTape(who); if (next != null) return "Show reel " + next.variant; for (int i = 0; i < 3; i++) if (who.Has(ItemKind.Tape, i + 1) != null) return "Show reel " + Again(who) + " again"; return "Show a film";
        }
        int again; int Again(PlayerAvatar who) { for (int k = 1; k <= 3; k++) { int v = (again + k - 1) % 3 + 1; if (who.Has(ItemKind.Tape, v) != null) return v; } return 1; }
        public override string JobBlocked(int id, PlayerAvatar who) => id >= 10 && who.Has(ItemKind.Tape) == null ? "This needs one of the three film reels" : null;
        public override float JobTime(int id) => id == 5 ? 1f : id >= 10 ? 0.6f : 0f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id < 3) { int d = (Digit(Dial.Value, id) + 1) % 10; Dial.Value = Dial.Value & ~(15 << (id * 4)) | d << (id * 4); SoundRpc("dial", dials[id].position, 1f); return; }
            if (id == 5) { if (Dial.Value == Code.Value) { SoundRpc("safe_open", safe.position, 1f); Finish(); } else { SoundRpc("safe_no", safe.position, 1f); G.ServerNoise(safe.position, 20f); G.ServerSay("Wrong code. Show a reel again if you are not sure."); } return; }
            var t = NextTape(who); int v = t != null ? t.variant : Again(who); again = v; Playing.Value = v; playFor = 0; knocked = 0; nextKnock = 4.2f; SoundRpc("tape_in", deck.position, 1f);
        }
        public override int NextJob(PlayerAvatar who, int rank)
        {
            if (Playing.Value > 0) return -3; if (Heard.Value != 7) return -1; if (rank > 0) return -2; for (int i = 0; i < 3; i++) if (Digit(Dial.Value, i) != Digit(Code.Value, i)) return i; return 5;
        }
    }
}
