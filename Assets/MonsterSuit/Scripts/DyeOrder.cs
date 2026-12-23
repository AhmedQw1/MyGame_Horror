using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The right color. Three parts of dye into the tub, as the swatch says. A wrong mix has to be drained, and that is loud.</summary>
    public class DyeOrder : WorkOrder
    {
        public static readonly string[] Names = { "red", "blue", "yellow", "green" }; public static readonly Color[] Colors = { new Color(0.55f, 0.03f, 0.04f), new Color(0.03f, 0.12f, 0.5f), new Color(0.72f, 0.46f, 0.03f), new Color(0.03f, 0.35f, 0.1f) };
        public Transform[] wheels; public Transform tub; public Renderer liquid; public ParticleSystem steam; public Lettering[] marksNames;
        /// <summary>Two bits for each part, and how many parts there are.</summary>
        public readonly NetworkVariable<int> Recipe = new NetworkVariable<int>(), Mix = new NetworkVariable<int>(), Parts = new NetworkVariable<int>();
        readonly float[] spin = new float[4]; float level; Color shown = Color.black; MaterialPropertyBlock block;

        protected override void Begin() { int a = Random.Range(0, 4), b = (a + Random.Range(1, 4)) % 4; Recipe.Value = a | a << 2 | b << 4; }
        static int Count(int mix, int parts, int color) { int n = 0; for (int i = 0; i < parts; i++) if ((mix >> (i * 2) & 3) == color) n++; return n; }
        bool Right { get { if (Parts.Value != 3) return false; for (int c = 0; c < 4; c++) if (Count(Recipe.Value, 3, c) != Count(Mix.Value, 3, c)) return false; return true; } }
        static Color Blend(int mix, int parts) { if (parts == 0) return new Color(0.05f, 0.06f, 0.06f); var c = Color.black; for (int i = 0; i < parts; i++) c += Colors[mix >> (i * 2) & 3]; return c / parts; }
        public Color Swatch => Blend(Recipe.Value, 3);

        void Update()
        {
            if (!IsSpawned) return; level = Mathf.MoveTowards(level, Parts.Value / 3f, Time.deltaTime * 0.6f); liquid.transform.localPosition = new Vector3(0, Mathf.Lerp(0.12f, 0.72f, level), 0); liquid.enabled = level > 0.02f; shown = Color.Lerp(shown, Blend(Mix.Value, Parts.Value), Time.deltaTime * 2f); block ??= new MaterialPropertyBlock(); block.SetColor("_BaseColor", shown); liquid.SetPropertyBlock(block);
            for (int i = 0; i < 4; i++) { spin[i] = Mathf.MoveTowards(spin[i], 0, Time.deltaTime * 260f); wheels[i].localRotation = Quaternion.Euler(0, 0, spin[i]); marksNames[i].Text = Options.Now.dyeNames ? Names[i] : "NO " + (i + 1); }
        }

        public override void Lines(List<Line> l)
        {
            for (int c = 0; c < 4; c++) { int need = Count(Recipe.Value, 3, c); if (need > 0) l.Add(new Line(need + (need == 1 ? " part " : " parts ") + Names[c] + "  (follow the " + Names[c] + " pipe)", Count(Mix.Value, Parts.Value, c) >= need)); }
            l.Add(new Line("Dip the cloth in the tub", Done.Value)); if (Parts.Value > 0 && !Done.Value) l.Add(new Line("In the tub now: " + Parts.Value + " of 3 parts", false));
        }
        public override void Places(List<Vector3> into) { if (Parts.Value >= 3) { into.Add(tub.position); return; } for (int c = 0; c < 4; c++) if (Count(Mix.Value, Parts.Value, c) < Count(Recipe.Value, 3, c)) into.Add(wheels[c].position); }
        // 0 to 3 the valves, 5 the tub, 6 the drain
        public override string JobPrompt(int id, PlayerAvatar who) => id < 4 ? "Let in " + Names[id] : id == 5 ? "Dip the cloth" : Parts.Value > 0 ? "Drain the tub" : null;
        public override string JobBlocked(int id, PlayerAvatar who) => id < 4 ? (Parts.Value >= 3 ? "The tub is full" : null) : id == 5 && Parts.Value < 3 ? "It needs three parts of dye" : null;
        public override float JobTime(int id) => id < 4 ? 1.6f : id == 5 ? 1.4f : 1.2f;
        public override void JobUse(int id, PlayerAvatar who)
        {
            if (id < 4) { if (Parts.Value >= 3) return; Mix.Value |= id << (Parts.Value * 2); Parts.Value++; TurnRpc(id); SoundRpc("valve", wheels[id].position, 1f); G.ServerNoise(wheels[id].position, 8f); return; }
            if (id == 5 && Right) { SoundRpc("steam", tub.position, 1f); SteamRpc(); Finish(); return; }
            bool wrong = id == 5; Mix.Value = 0; Parts.Value = 0; SoundRpc("drain", tub.position, 1f); G.ServerNoise(tub.position, wrong ? 30f : 14f); if (wrong) G.ServerSay("Wrong color. It has to be drained and mixed again.");
        }
        [Rpc(SendTo.Everyone)] void TurnRpc(int id) => spin[id] = 360f;
        [Rpc(SendTo.Everyone)] void SteamRpc() => steam.Play();
    }
}
