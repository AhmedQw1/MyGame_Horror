using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The foreman's safe. Three tapes, each with knocks on it. Count them, that is the code.</summary>
    public class SafeOrder : WorkOrder
    {
        public Item[] tapes; public Transform[] places; public Transform deck, safe, lid; public Transform[] dials; public Lettering[] numbers; public GameObject reel; public Light deckLight;
        public readonly NetworkVariable<int> Code = new NetworkVariable<int>(), Dial = new NetworkVariable<int>(), Heard = new NetworkVariable<int>(), Playing = new NetworkVariable<int>();
        float playFor, open; int knocked; float nextKnock; AudioSource hiss;
        int Digit(int packed, int i) => packed >> (i * 4) & 15;
        public override void OnNetworkSpawn() => hiss = Sfx.Endless(deck.gameObject, "tape", 0f);
        protected override void Begin() { Code.Value = Random.Range(2, 10) | Random.Range(2, 10) << 4 | Random.Range(2, 10) << 8; Spread(tapes.ToList(), places.ToList()); }

        void Update()
        {
            if (!IsSpawned) return; for (int i = 0; i < 3; i++) { numbers[i].Text = Digit(Dial.Value, i).ToString(); dials[i].localRotation = Quaternion.RotateTowards(dials[i].localRotation, Quaternion.Euler(0, 0, -36f * Digit(Dial.Value, i)), Time.deltaTime * 220f); }
            open = Mathf.MoveTowards(open, Done.Value ? 1f : 0f, Time.deltaTime * 0.7f); lid.localRotation = Quaternion.Euler(0, Mathf.SmoothStep(0, 105, open), 0); bool on = Playing.Value > 0; Sfx.Fade(hiss, on ? 1f : 0f); deckLight.enabled = on; reel.SetActive(on); if (on) reel.transform.Rotate(0, 0, 140f * Time.deltaTime, Space.Self);
            if (!IsServer || !on) return; playFor += Time.deltaTime; int n = Digit(Code.Value, Playing.Value - 1); if (knocked < n && playFor > nextKnock) { knocked++; nextKnock = playFor + Random.Range(0.75f, 1.25f); KnockRpc(); G.ServerNoise(deck.position, 9f); } if (knocked >= n && playFor > nextKnock + 1.2f) { Heard.Value |= 1 << (Playing.Value - 1); Playing.Value = 0; }
        }
        [Rpc(SendTo.Everyone)] void KnockRpc() => Sfx.At("knock", deck.position);

        public override void Lines(List<Line> l)
        {
            int have = 0; var me = PlayerAvatar.Local; foreach (var t in tapes) if (t.Holder.Value != ulong.MaxValue) have++; int heard = 0; for (int i = 0; i < 3; i++) if ((Heard.Value >> i & 1) != 0) heard++;
            l.Add(new Line("Find his tapes  " + Mathf.Max(have, heard) + " of 3", have >= 3 || heard >= 3)); l.Add(new Line("Play them in the records room and count the knocks  " + heard + " of 3", heard >= 3)); l.Add(new Line("Tape 1, 2 and 3 are the code of the safe in his office", Done.Value));
        }
        public override void Places(List<Vector3> into) { if (Heard.Value == 7) { into.Add(safe.position); return; } var me = PlayerAvatar.Local; if (me != null && me.Has(ItemKind.Tape) != null && NextTape(me) != null) { into.Add(deck.position); return; } foreach (var t in tapes) if (t.Holder.Value == ulong.MaxValue && !t.Gone.Value) into.Add(t.transform.position); }
        Item NextTape(PlayerAvatar who) { Item any = null; foreach (var t in tapes) if (t.Holder.Value == who.NetworkObjectId) { if ((Heard.Value >> (t.variant - 1) & 1) == 0 && (any == null || t.variant < any.variant)) any = t; } return any; }
        // 0 to 2 the dials, 5 the handle, 10 to 12 the tape deck for each tape
        public override string JobPrompt(int id, PlayerAvatar who)
        {
            if (id < 3) return "Turn dial " + (id + 1); if (id == 5) return "Try the handle"; if (Playing.Value > 0) return null; var next = NextTape(who); if (next != null) return "Play tape " + next.variant; for (int i = 0; i < 3; i++) if (who.Has(ItemKind.Tape, i + 1) != null) return "Play tape " + Again(who) + " again"; return "Play a tape";
        }
        int again; int Again(PlayerAvatar who) { for (int k = 1; k <= 3; k++) { int v = (again + k - 1) % 3 + 1; if (who.Has(ItemKind.Tape, v) != null) return v; } return 1; }
        public override string JobBlocked(int id, PlayerAvatar who) => id >= 10 && who.Has(ItemKind.Tape) == null ? "You have no tape" : null;
        public override float JobTime(int id) => id == 5 ? 1f : id >= 10 ? 0.6f : 0f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id < 3) { int d = (Digit(Dial.Value, id) + 1) % 10; Dial.Value = Dial.Value & ~(15 << (id * 4)) | d << (id * 4); SoundRpc("dial", dials[id].position, 1f); return; }
            if (id == 5) { if (Dial.Value == Code.Value) { SoundRpc("safe_open", safe.position, 1f); Finish(); } else { SoundRpc("safe_no", safe.position, 1f); G.ServerNoise(safe.position, 20f); } return; }
            var t = NextTape(who); int v = t != null ? t.variant : Again(who); again = v; Playing.Value = v; playFor = 0; knocked = 0; nextKnock = 1.6f; SoundRpc("tape_in", deck.position, 1f);
        }
    }
}
