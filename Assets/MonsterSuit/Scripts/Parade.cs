using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The midnight parade: seven empty suits march through the float graveyard to a band that is not there. Stand still, or march along in step.
    /// Whoever runs past them is out of line, and that they do not forgive.
    /// </summary>
    public class Parade : NetworkBehaviour
    {
        public Puppet[] band; public Transform[] path; public Dance[] steps; public const float Long = 52f, Pace = 1.25f, Gap = 1.7f; float length; float[] along; AudioSource drum, organ; float angry = -1, tick; public readonly NetworkVariable<bool> Broken = new NetworkVariable<bool>(); static GameDirector G => GameDirector.Instance;
        void Awake() { along = new float[path.Length]; for (int i = 1; i < path.Length; i++) along[i] = along[i - 1] + Vector3.Distance(path[i].position, path[i - 1].position); length = along[path.Length - 1]; }
        public override void OnNetworkSpawn() { music = new GameObject("Band music").transform; music.SetParent(transform, false); drum = Sfx.Endless(music.gameObject, "drum", 0f, 40f); organ = Sfx.Endless(music.gameObject, "organ", 0f, 46f); Hide(); } Transform music;
        public bool Near(Vector3 p) { if (p.y > 3f) return false; foreach (var q in path) if (Vector3.Distance(q.position, p) < 13f) return true; return false; }
        void Hide() { foreach (var b in band) b.gameObject.SetActive(false); shown = false; } bool shown;
        Vector3 On(float d, out Vector3 dir) { d = Mathf.Clamp(d, 0, length); int i = 1; while (i < path.Length - 1 && along[i] < d) i++; var a = path[i - 1].position; var b = path[i].position; dir = b - a; dir.y = 0; dir.Normalize(); return Vector3.Lerp(a, b, (d - along[i - 1]) / Mathf.Max(0.01f, along[i] - along[i - 1])); }

        void Update()
        {
            var n = Nonsense.Me; if (!IsSpawned || n == null || !n.IsSpawned) return; bool on = n.Now_.Value == Nonsense.What.Parade; float t = on ? n.Time_ : 0; if (on != shown) { if (on) { shown = true; angry = -1; if (IsServer) Broken.Value = false; } else Hide(); } Sfx.Fade(drum, on ? 0.8f : 0f); Sfx.Fade(organ, on && !Broken.Value ? 1f : 0f); if (!on) return; if (Broken.Value && angry < 0) { angry = t; foreach (var b in band) b.Act("zombie-yell", 1f, 2.2f); Sfx.At("worker_scream", band[2].transform.position + Vector3.up * 1.6f); }
            float d0 = angry < 0 ? t * Pace : angry * Pace + Mathf.Max(0, t - angry - 2.4f) * 3.4f; for (int i = 0; i < band.Length; i++) { float d = d0 - i * Gap + 1f; bool here = d > 0 && d < length; if (band[i].gameObject.activeSelf != here) band[i].gameObject.SetActive(here); if (!here) continue; var p = On(d, out var dir); band[i].transform.position = p; if (i == 0 || i == 3 && !band[0].gameObject.activeSelf) music.position = p + Vector3.up * 1.4f; if (dir != Vector3.zero) band[i].transform.rotation = Quaternion.Slerp(band[i].transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 6f); steps[i].power = angry < 0 ? 0.55f : 0f; steps[i].style = 2; steps[i].shift = i * Mathf.PI; band[i].walk = angry < 0 ? "walk-formal" : "zombie-run"; band[i].walkPace = angry < 0 ? 1.25f : 3f; band[i].run = "zombie-run"; }
            if (!IsServer || Broken.Value || Time.time < tick) return; tick = Time.time + 0.25f; foreach (var p in PlayerAvatar.Players)
            {
                if (p.Gone || p.Suit.Value || p.HiddenIn != null || p.ServerSpeed < 0.5f) continue; float near = 99; int k = 0; for (int i = 0; i < band.Length; i++) { if (!band[i].gameObject.activeSelf) continue; float d = Vector3.Distance(band[i].transform.position, p.transform.position); if (d < near) { near = d; k = i; } } if (near > 8f || !Map.Clear(band[k].transform.position + Vector3.up * 1.6f, p.Chest)) continue; if (near < 3.6f && p.ServerSpeed < 2.4f && Vector3.Dot(p.ServerWay, band[k].transform.forward) > 0.6f) continue; Broken.Value = true; G.ServerAlarm(p.transform.position, p); return;
            }
        }
    }
}
