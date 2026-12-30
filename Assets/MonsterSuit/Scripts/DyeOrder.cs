using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The curtain. It has gone gray, and it needs its red back: three parts of dye, as the swatch says. A wrong mix bursts over everybody near the tub, and it stays on them until they wash.</summary>
    public class DyeOrder : WorkOrder
    {
        public static readonly string[] Names = { "red", "blue", "yellow", "green" }; public static readonly Color[] Colors = { new Color(0.55f, 0.03f, 0.04f), new Color(0.03f, 0.12f, 0.5f), new Color(0.72f, 0.46f, 0.03f), new Color(0.03f, 0.35f, 0.1f) };
        public Transform[] wheels; public Transform tub; public Renderer liquid; public ParticleSystem steam, burst; public Lettering[] marksNames;
        /// <summary>Two bits for each part, and how many parts there are.</summary>
        public readonly NetworkVariable<int> Recipe = new NetworkVariable<int>(), Mix = new NetworkVariable<int>(), Parts = new NetworkVariable<int>();
        readonly float[] spin = new float[4]; float level; Color shown = Color.black; MaterialPropertyBlock block;

        /// <summary>There is always red in it: one or two parts, and the rest is one other color.</summary>
        protected override void Begin() { int other = Random.Range(1, 4); Recipe.Value = Random.value < 0.5f ? other << 4 : other << 2 | other << 4; }
        static int Count(int mix, int parts, int color) { int n = 0; for (int i = 0; i < parts; i++) if ((mix >> (i * 2) & 3) == color) n++; return n; }
        bool Right { get { if (Parts.Value != 3) return false; for (int c = 0; c < 4; c++) if (Count(Recipe.Value, 3, c) != Count(Mix.Value, 3, c)) return false; return true; } }
        static Color Blend(int mix, int parts) { if (parts == 0) return new Color(0.05f, 0.06f, 0.06f); var c = Color.black; for (int i = 0; i < parts; i++) c += Colors[mix >> (i * 2) & 3]; return c / parts; }
        public Color Swatch => Blend(Recipe.Value, 3);

        void Update()
        {
            if (!IsSpawned) return; level = Mathf.MoveTowards(level, Parts.Value / 3f, Time.deltaTime * 0.6f); liquid.transform.localPosition = new Vector3(0, Mathf.Lerp(0.12f, 0.72f, level), 0); liquid.enabled = level > 0.02f; shown = Color.Lerp(shown, Blend(Mix.Value, Parts.Value), Time.deltaTime * 2f); block ??= new MaterialPropertyBlock(); block.SetColor("_BaseColor", shown); liquid.SetPropertyBlock(block);
            for (int i = 0; i < 4; i++) { spin[i] = Mathf.MoveTowards(spin[i], 0, Time.deltaTime * 260f); wheels[i].localRotation = Quaternion.Euler(0, 0, spin[i]); marksNames[i].Text = Options.Now.dyeNames ? Names[i].ToUpperInvariant() : "NO " + (i + 1); }
            if (Curtain.Instance != null) Curtain.Instance.dye = Done.Value ? Swatch : Active.Value ? Curtain.Gray : (Color?)null;
        }

        public override string Task => "The curtain needs a new color. Mix three parts of dye in the tub, as the work order says.";
        string Tub() { string t = ""; for (int c = 0; c < 4; c++) { int n = Count(Mix.Value, Parts.Value, c); if (n > 0) t += (t.Length > 0 ? ", " : "") + n + " " + Names[c]; } return t.Length > 0 ? t : "nothing"; }
        string Wanted() { string t = ""; for (int c = 0; c < 4; c++) { int n = Count(Recipe.Value, 3, c); if (n > 0) t += (t.Length > 0 ? ", " : "") + n + " " + Names[c]; } return t; }
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use), mix = "You need " + Wanted() + ". In the tub: " + Tub() + "."; if (Parts.Value >= 3) { s.Do("Check the mix, then dye the curtain", mix + " Hold " + use + " at the tub to dye, or at the drain to empty it.", "tub", "goes to the tub").At(tub.position); return; }
            var open = new List<int>(); for (int c = 0; c < 4; c++) if (Count(Mix.Value, Parts.Value, c) < Count(Recipe.Value, 3, c)) open.Add(c); if (open.Count == 0) { s.Do("Empty the tub and mix again", mix + " Hold " + use + " at the drain.", "tub", "goes to the tub").At(tub.position); return; }
            int k = open[Todo.Rank(me) % open.Count]; s.Do("Open the " + Names[k] + " valve  (" + (Parts.Value + 1) + " of 3 parts)", mix + " Follow the " + Names[k] + " pipe to its valve and hold " + use + ".", "valve", "goes to the " + Names[k] + " valve").At(wheels[k].position);
        }
        public override void Lines(List<Line> l)
        {
            for (int c = 0; c < 4; c++) { int need = Count(Recipe.Value, 3, c); if (need > 0) l.Add(new Line("Let " + need + (need == 1 ? " part " : " parts ") + Names[c] + " into the tub", Count(Mix.Value, Parts.Value, c) >= need)); }
            l.Add(new Line("Dye the curtain at the tub", Done.Value)); if (Parts.Value > 0 && !Done.Value) l.Add(new Line("In the tub now: " + Tub(), false));
        }
        public override void Places(List<Vector3> into) { if (Parts.Value >= 3) { into.Add(tub.position); return; } for (int c = 0; c < 4; c++) if (Count(Mix.Value, Parts.Value, c) < Count(Recipe.Value, 3, c)) into.Add(wheels[c].position); }
        // 0 to 3 the valves, 5 the tub, 6 the drain
        public override string JobPrompt(int id, PlayerAvatar who) => id < 4 ? "Let in " + Names[id] : id == 5 ? "Dye the curtain" : Parts.Value > 0 ? "Drain the tub" : null;
        public override string JobBlocked(int id, PlayerAvatar who) => id < 4 ? (Parts.Value >= 3 ? "The tub is full: " + Tub() : null) : id == 5 && Parts.Value < 3 ? "The tub needs three parts of dye first" : null;
        public override float JobTime(int id) => id < 4 ? 1.6f : id == 5 ? 1.4f : 1.2f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id < 4) { if (Parts.Value >= 3) return; Mix.Value |= id << (Parts.Value * 2); Parts.Value++; TurnRpc(id); SoundRpc("valve", wheels[id].position, 1f); G.ServerNoise(wheels[id].position, 8f); return; }
            if (id == 5 && Right) { SoundRpc("steam", tub.position, 1f); SteamRpc(); Finish(); return; }
            bool wrong = id == 5; int paint = Loudest(); Mix.Value = 0; Parts.Value = 0; SoundRpc(wrong ? "splash" : "drain", tub.position, 1f); G.ServerNoise(tub.position, wrong ? 30f : 14f); if (!wrong) return;
            BurstRpc(paint); G.ServerSay("Wrong mix. The tub is empty now, start again."); foreach (var p in PlayerAvatar.Players) if (!p.Gone && p.HiddenIn == null && Vector3.Distance(p.transform.position, new Vector3(tub.position.x, p.transform.position.y, tub.position.z)) < 5f && Mathf.Abs(p.transform.position.y) < 1.5f) p.Stain.Value = (byte)(paint + 1);
        }
        int Loudest() { int best = 0, most = 0; for (int c = 3; c >= 0; c--) { int n = Count(Mix.Value, Parts.Value, c); if (n > most) { most = n; best = c; } } return best; }
        [Rpc(SendTo.Everyone)] void TurnRpc(int id) => spin[id] = 360f;
        [Rpc(SendTo.Everyone)] void SteamRpc() => steam.Play();
        [Rpc(SendTo.Everyone)] void BurstRpc(int c) { var m = burst.main; var k = Colors[c] * 1.5f; k.a = 0.95f; m.startColor = k; burst.Play(); }
        public override int NextJob(PlayerAvatar who, int rank) => rank > 0 ? -2 : Parts.Value >= 3 ? 5 : -1;
    }
}
