using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Order 1. Merry gets his eyes and his nose back. Then his teeth are pushed in until they add up to exactly what he wants. He laughs, and the light comes on.</summary>
    public class PowerOrder : WorkOrder
    {
        /// <summary>His left eye, his right eye and his nose: the ones you carry, and the ones in his face.</summary>
        public Item[] fuses; public GameObject[] inFace; public Transform[] places;
        public Transform[] levers; public Lettering[] loads; public Lettering need, now; public Transform box, lid, voice; public ParticleSystem sneeze;
        public readonly NetworkVariable<int> Face = new NetworkVariable<int>(), On = new NetworkVariable<int>(), Need = new NetworkVariable<int>();
        public readonly NetworkVariable<ulong> Values = new NetworkVariable<ulong>();
        static readonly int[] pool = { 5, 10, 15, 20, 25, 30, 35, 40, 45 }; static readonly string[] names = { "his left eye", "his right eye", "his nose" }; Vector3[] rest; float jaw; Vector3 shut;

        public override Turn When => Turn.First; public override Vector3 Heart => box.position;
        /// <summary>How many of the three parts he has back.</summary>
        public int In { get { int n = 0; for (int i = 0; i < 3; i++) if ((Face.Value >> i & 1) != 0) n++; return n; } }
        public int Load(int i) => (int)(Values.Value >> (i * 8) & 255);
        public int Sum { get { int s = 0; for (int i = 0; i < levers.Length; i++) if ((On.Value >> i & 1) != 0) s += Load(i); return s; } }

        void Awake() { rest = levers.Select(l => l.localPosition).ToArray(); shut = lid.localPosition; }
        public override void OnNetworkSpawn() { jaw = Done.Value ? 1 : 0; }
        protected override void Begin()
        {
            Spread(fuses.ToList(), places.ToList()); var bag = pool.OrderBy(_ => Random.value).Take(levers.Length).ToArray(); ulong v = 0; for (int i = 0; i < bag.Length; i++) v |= (ulong)bag[i] << (i * 8); Values.Value = v;
            // Three teeth are the answer. Other sums that fit are just as good.
            Need.Value = Enumerable.Range(0, bag.Length).OrderBy(_ => Random.value).Take(3).Sum(i => bag[i]);
        }
        void Update()
        {
            if (!IsSpawned) return; for (int i = 0; i < 3; i++) { bool on = Done.Value || (Face.Value >> i & 1) != 0; if (inFace[i].activeSelf != on) inFace[i].SetActive(on); }
            for (int i = 0; i < levers.Length; i++) { bool on = (On.Value >> i & 1) != 0; levers[i].localPosition = Vector3.MoveTowards(levers[i].localPosition, rest[i] + (on ? new Vector3(0, 0.02f, 0.1f) : Vector3.zero), Time.deltaTime * 0.9f); loads[i].Text = Active.Value ? Load(i).ToString() : ""; }
            need.Text = Done.Value ? "THANK YOU" : Active.Value && In >= 3 ? "HE WANTS " + Need.Value : Active.Value ? "HE WANTS HIS FACE" : ""; now.Text = Done.Value ? "NOW SMILE" : Active.Value && In >= 3 ? "HE HAS " + Sum : "";
            jaw = Mathf.MoveTowards(jaw, Done.Value ? 1f : 0f, Time.deltaTime * 0.45f); bool closed = jaw < 1f; if (lid.gameObject.activeSelf != closed) lid.gameObject.SetActive(closed); lid.localPosition = shut + new Vector3(0, -1.55f * Mathf.SmoothStep(0, 1, jaw) + (Done.Value && closed ? Mathf.Sin(Time.time * 21f) * 0.03f : 0), 0);
        }

        public override void Lines(List<Line> l)
        {
            for (int i = 0; i < 3; i++) l.Add(new Line("Find " + names[i] + " and put it in", (Face.Value >> i & 1) != 0)); l.Add(new Line(In >= 3 ? "Push in teeth that add up to exactly " + Need.Value : "Set his teeth to the right number", Done.Value)); l.Add(new Line("Press his nose", Done.Value));
        }
        public override string Task => "Find Merry's two eyes and his nose, put them back, and the lights come on.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); if (In >= 3) { if (Sum == Need.Value) s.Do("Press Merry's nose", "Hold " + use + " on his big nose.", "nose", "presses Merry's nose"); else s.Do("Push in teeth until they add up to " + Need.Value, "Press " + use + " on a tooth to push it in or pull it out. Some teeth stay out. A wrong sum makes him sneeze.", "teeth", "counts Merry's teeth"); if (Sum != Need.Value) s.live = "(now " + Sum + ")"; s.In("Hall"); return; }
            var have = me.Has(ItemKind.Fuse); if (have != null) { s.Do("Bring " + names[have.variant] + " to Merry", "Merry is the giant head. Hold " + use + " at his face.", "merry", "carries " + names[have.variant]).In("Hall"); return; }
            var open = new List<int>(); for (int i = 0; i < 3; i++) if ((Face.Value >> i & 1) == 0 && fuses[i].Holder.Value == ulong.MaxValue && !fuses[i].Gone.Value) open.Add(i); int k = Todo.Share(open, me);
            if (k < 0) { s.Do("Meet your friends at Merry", "They carry the last parts of his face. Merry is the giant head.", "merry", "goes to Merry").In("Hall"); return; }
            s.Do("Find Merry's " + (k == 0 ? "left eye" : k == 1 ? "right eye" : "nose") + "  (" + (In + 1) + " of 3)", "It lies in the open and glows a little. It is dark, so use your flashlight: " + Keys.Show(Keys.Light) + ".", k == 2 ? "nose" : "eye", "looks for " + names[k]).Search(fuses[k].transform.position, places, k + 1);
        }
        public override void Places(List<Vector3> into)
        {
            var me = PlayerAvatar.Local; if (In >= 3 || me != null && me.Has(ItemKind.Fuse) != null) { into.Add(box.position); return; } foreach (var f in fuses) if (!f.Gone.Value && f.Holder.Value == ulong.MaxValue) into.Add(f.transform.position);
        }

        // 0 his face, 10… the teeth, 20 the nose
        public override string JobPrompt(int id, PlayerAvatar who)
        {
            if (id == 0) { if (In >= 3) return null; var f = who.Has(ItemKind.Fuse); return f != null ? "Give him " + names[f.variant] : "Look at Merry"; }
            if (In < 3) return null; return id == 20 ? "Press his nose" : (On.Value >> (id - 10) & 1) != 0 ? "Pull tooth " + Load(id - 10) + " out" : "Push tooth " + Load(id - 10) + " in";
        }
        public override string JobBlocked(int id, PlayerAvatar who) => id == 0 && who.Has(ItemKind.Fuse) == null ? "He wants his eyes and his nose" : null;
        public override float JobTime(int id) => id == 0 ? 0.8f : id == 20 ? 0.5f : 0f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id == 0) { var f = who.Has(ItemKind.Fuse); if (f == null) return; int part = f.variant; f.ServerRemove(); Face.Value |= 1 << part; SoundRpc("pop", box.position + Vector3.up * 2f, 1f); G.ServerNoise(box.position, 5f); PartRpc(part, In); return; }
            if (id < 20) { On.Value ^= 1 << (id - 10); ToothRpc(id - 10); return; }
            SoundRpc("honk", box.position + Vector3.up, 1f); if (Sum == Need.Value) { SoundRpc("power_on", box.position, 1f); LaughRpc(); Finish(); return; }
            // Too much or too little tickles. He sneezes, everybody in front of him flies, and everyone in the building hears it.
            On.Value = 0; SneezeRpc(); G.ServerNoise(box.position, 45f); G.ServerFlash(box.position, 9f); G.ServerCount("trips");
            foreach (var p in PlayerAvatar.Players) { var to = p.transform.position - box.position; to.y = 0; if (p.Gone || p.HiddenIn != null || to.magnitude > 6f || p.transform.position.z > box.position.z + 0.6f || p.transform.position.y > 2f) continue; p.ShoveRpc(new Vector3(to.x * 0.5f, 0, Mathf.Min(to.z, -1f)).normalized * Mathf.Lerp(9f, 4f, to.magnitude / 6f), to.magnitude < 3.4f); }
        }
        [Rpc(SendTo.Everyone)] void ToothRpc(int i) => Sfx.At("tooth", levers[i].position, 1f, 0.8f + i * 0.12f);
        [Rpc(SendTo.Everyone)] void SneezeRpc() { Sfx.At("sneeze", box.position + Vector3.up * 0.4f); Sfx.At("trip", box.position, 0.5f); sneeze.Play(); }
        [Rpc(SendTo.Everyone)] void PartRpc(int part, int count) => Speech.At(Speech.Merry, count >= 3 ? "Oh! There you are. Now my teeth." : part == 2 ? "I smell people." : "I see half of you.", voice, 18f);
        [Rpc(SendTo.Everyone)] void LaughRpc() => Speech.At(Speech.Merry, "Ha ha ha ha! Good evening! The show is on!", voice, 40f);

        public override int NextJob(PlayerAvatar who, int rank)
        {
            if (In < 3) return -1; if (rank > 0) return -2; int set = 0; for (int m = 1; m < 1 << levers.Length && set == 0; m++) { int s = 0; for (int i = 0; i < levers.Length; i++) if ((m >> i & 1) != 0) s += Load(i); if (s == Need.Value) set = m; }
            for (int i = 0; i < levers.Length; i++) if (((On.Value ^ set) >> i & 1) != 0) return 10 + i; return 20;
        }
    }
}
