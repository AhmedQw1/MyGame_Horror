using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A head on the hill that blinks. Not often, and only while somebody looks at it, so that one of you saw it and nobody believes it.</summary>
    public class Wink : MonoBehaviour
    {
        public Transform[] lids; float next, shut = -1f;
        void Start() { next = Random.Range(2.5f, 7f); Lids(0f); }
        void Lids(float k) { foreach (var l in lids) { bool on = k > 0.02f; if (l.gameObject.activeSelf != on) l.gameObject.SetActive(on); if (on) l.localScale = new Vector3(1f, k, 1f); } }
        void Update()
        {
            if (shut >= 0f) { shut += Time.deltaTime / 0.3f; Lids(shut >= 1f ? 0f : Mathf.Sin(shut * Mathf.PI)); if (shut >= 1f) shut = -1f; return; }
            var cam = Camera.main; if (cam == null) return; var to = transform.position - cam.transform.position; if (to.sqrMagnitude > 900f || Vector3.Angle(cam.transform.forward, to) > 14f) return;
            next -= Time.deltaTime; if (next > 0f) return; next = Random.Range(11f, 26f); shut = 0f;
        }
    }
}
