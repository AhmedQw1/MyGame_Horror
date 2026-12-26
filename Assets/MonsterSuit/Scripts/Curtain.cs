using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The two halves of the big curtain. They can be drawn, and dyed.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Curtain : MonoBehaviour
    {
        public static Curtain Instance { get; private set; } public static readonly Color Gray = new Color(0.36f, 0.34f, 0.31f);
        /// <summary>Left and right half. Each is drawn as wide as half the stage and squeezed to the side when it opens.</summary>
        public Transform[] halves; public Renderer[] cloth; [System.NonSerialized] public Color? dye; [System.NonSerialized] public float open = 1f; public float narrow = 0.36f; float now = 1f, rustle; Color? shown; MaterialPropertyBlock block; bool first = true;
        void OnEnable() => Instance = this; void OnDisable() { if (Instance == this) Instance = null; }
        void Update()
        {
            float was = now; now = Mathf.MoveTowards(now, open, Time.deltaTime * 0.4f); if (now != was && !first && Time.time > rustle) { rustle = Time.time + 0.55f; foreach (var h in halves) Sfx.At("cloth", h.position + Vector3.up * 1.5f, was == 0f || was == 1f ? 1f : 0.6f, 0.55f, 32f); }
            if (now != was || first) { first = false; float w = Mathf.Lerp(1f, narrow, Mathf.SmoothStep(0, 1, now)); foreach (var h in halves) h.localScale = new Vector3(w, 1, Mathf.Lerp(1f, 1.35f, now)); }
            if (dye == shown) return; shown = dye; block ??= new MaterialPropertyBlock(); foreach (var r in cloth) { if (!dye.HasValue) { r.SetPropertyBlock(null); continue; } block.SetColor("_BaseColor", dye.Value * 2.2f); r.SetPropertyBlock(block); }
        }
    }
}
