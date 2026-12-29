using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A head that looks another way than before. It never moves while you see it. Which way it looks follows the clock of the night, so everybody finds it the same, only not at the same second.</summary>
    public class Turned : MonoBehaviour
    {
        public float[] ways = { 0f, 38f, -52f, 96f }; public float every = 70f; Renderer[] parts; Quaternion start; int now; float unseen;
        void Awake() { start = transform.rotation; parts = GetComponentsInChildren<Renderer>(); }
        void Update()
        {
            foreach (var r in parts) if (r.isVisible) { unseen = 0f; return; } unseen += Time.deltaTime; if (unseen < 1.5f) return; var g = GameDirector.Instance; if (g == null || !g.IsSpawned) return;
            int want = (int)(g.Now / every) % ways.Length; if (want < 0) want = 0; if (want == now) return; now = want; transform.rotation = Quaternion.Euler(0, ways[now], 0) * start;
        }
    }
}
