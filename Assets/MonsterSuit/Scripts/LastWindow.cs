using UnityEngine;

namespace MonsterSuit
{
    /// <summary>One window of the factory is lit when you come. Somebody stands behind it. When you look, the light goes out.</summary>
    public class LastWindow : MonoBehaviour
    {
        public Transform somebody; public float near = 120f; float seen = -1; Vector3 stood; void Awake() => stood = somebody.localPosition;
        void Update()
        {
            var cam = Camera.main; if (cam == null) return; var to = transform.position - cam.transform.position; if (seen < 0) { if (to.magnitude < near && to.magnitude > 20f && Vector3.Angle(cam.transform.forward, to) < 24f) seen = 0; return; }
            seen += Time.deltaTime; somebody.localPosition = stood + Vector3.right * Mathf.SmoothStep(0, 0.35f, (seen - 0.8f) / 1.2f); if (seen > 2.4f) gameObject.SetActive(false);
        }
    }
}
