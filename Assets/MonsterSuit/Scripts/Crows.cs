using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A few crows that sit somewhere and fly off when a car or a person comes close. They come back only when everybody has been gone for minutes. Everybody sees it, because it depends on all players and not on the picture.</summary>
    public class Crows : MonoBehaviour
    {
        /// <summary>One bird: its body, and a wing on each side.</summary>
        public Transform[] birds, left, right; public float near = 12f, back = 240f; public Vector3 away = new Vector3(0.6f, 0.5f, 0.6f); float gone = -1f, alone, look; Vector3[] home; Quaternion[] turn; bool shown = true;

        void Awake() { home = new Vector3[birds.Length]; turn = new Quaternion[birds.Length]; for (int i = 0; i < birds.Length; i++) { home[i] = birds[i].position; turn[i] = birds[i].rotation; } Fold(); }
        void Fold() { for (int i = 0; i < birds.Length; i++) { birds[i].SetPositionAndRotation(home[i], turn[i]); left[i].localRotation = Quaternion.Euler(0, 0, 66f); right[i].localRotation = Quaternion.Euler(0, 0, -66f); } }
        void Show(bool on) { if (shown == on) return; shown = on; foreach (var b in birds) b.gameObject.SetActive(on); }
        float Nearest()
        {
            float d = 9999f; var mid = transform.position; foreach (var p in PlayerAvatar.Players) if (p != null && p.InPlay) d = Mathf.Min(d, Vector3.Distance(p.transform.position, mid)); if (Van.Instance != null && Van.Instance.IsSpawned) d = Mathf.Min(d, Vector3.Distance(Van.Instance.transform.position, mid)); return d;
        }
        void Update()
        {
            float dt = Time.deltaTime; if (gone < 0f)
            {
                if ((look -= dt) > 0) return; look = 0.12f; float d = Nearest(); if (d < near) { gone = 0f; Sfx.At("wings", transform.position, 0.8f, 1f, 34f); Sfx.At("crow", transform.position + Vector3.up * 2f, 0.7f, 1f, 60f); return; }
                // While they sit, one of them turns its head now and then.
                if (d < 60f) { int i = Random.Range(0, birds.Length * 9); if (i < birds.Length) birds[i].rotation = turn[i] * Quaternion.Euler(0, Random.Range(-28f, 28f), 0); } return;
            }
            gone += dt; if (gone < 9f)
            {
                for (int i = 0; i < birds.Length; i++)
                {
                    float t = gone - i * 0.13f; if (t < 0) continue; var side = Quaternion.Euler(0, (i - birds.Length / 2f) * 17f, 0) * away.normalized; var at = home[i] + side * (t * 3.2f + t * t * 0.75f) + Vector3.up * (0.9f * Mathf.Sin(Mathf.Min(t * 3f, 1.57f)) + 0.12f * Mathf.Sin(t * 9f + i)); var way = at - birds[i].position; birds[i].position = at; if (way.sqrMagnitude > 1e-6f) birds[i].rotation = Quaternion.Slerp(birds[i].rotation, Quaternion.LookRotation(way), 1f - Mathf.Exp(-8f * dt));
                    float beat = Mathf.Sin(t * (27f - Mathf.Min(t, 3f) * 3f) + i) * 52f + 8f; left[i].localRotation = Quaternion.Euler(0, 0, -beat); right[i].localRotation = Quaternion.Euler(0, 0, beat);
                }
                return;
            }
            Show(false); alone = Nearest() > 70f ? alone + dt : 0f; if (alone > back) { alone = 0f; gone = -1f; Fold(); Show(true); }
        }
    }
}
