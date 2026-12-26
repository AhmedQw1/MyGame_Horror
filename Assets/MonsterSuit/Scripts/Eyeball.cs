using UnityEngine;

namespace MonsterSuit
{
    /// <summary>One of Merry's glass eyes. On the floor or in your arms it looks around. In his face it watches you, and now and then somebody behind you.</summary>
    public class Eyeball : MonoBehaviour
    {
        /// <summary>It looks along its own forward axis. This is how far it can turn away from straight ahead.</summary>
        public float most = 34f; public bool watches; float next, seed; Quaternion want = Quaternion.identity; static float pastUntil, pastNext;
        void OnEnable() { seed = transform.position.x > 0 ? 0.4f : 0; next = 0; }
        void LateUpdate()
        {
            var up = transform.parent; if (watches)
            {
                var who = Nearest(); if (who == null) return; var at = who.transform.position + Vector3.up * 1.5f; if (Time.time > pastNext) { if (pastNext > 0) pastUntil = Time.time + 2.6f; pastNext = Time.time + Random.Range(26f, 70f); } var to = at - transform.position; if (Time.time < pastUntil) to = Quaternion.Euler(0, 14f, 0) * to * 1.6f + Vector3.up * 0.5f;
                want = Quaternion.RotateTowards(Quaternion.identity, Quaternion.LookRotation(up.InverseTransformDirection(to)), most);
            }
            else if (Time.time > next) { next = Time.time + Random.Range(0.35f, 1.7f); want = Quaternion.Euler(Random.Range(-most, most), Random.Range(-most, most), 0); }
            transform.localRotation = Quaternion.Slerp(transform.localRotation, want, 1f - Mathf.Exp(-(watches ? 6f : 14f) * Time.deltaTime));
        }
        PlayerAvatar Nearest() { PlayerAvatar best = null; float near = 26f; foreach (var p in PlayerAvatar.Players) { if (!p.InPlay) continue; float d = Vector3.Distance(p.transform.position, transform.position); if (d < near) { near = d; best = p; } } return best; }
    }
}
