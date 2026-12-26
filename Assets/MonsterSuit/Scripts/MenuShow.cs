using UnityEngine;

namespace MonsterSuit
{
    /// <summary>What moves behind the main menu: the rail with its suits, one tired lamp, and someone who is never where he was before the lamp went out.</summary>
    public class MenuShow : MonoBehaviour
    {
        public Transform[] suits; public Lamp lamp; public Puppet hush; public Transform eye; public const float Gap = 3.1f, Pace = 0.34f;
        static readonly Vector3[] spots = { new Vector3(-1.2f, 0, 5.7f), new Vector3(4.6f, 0, 4.6f), new Vector3(1.9f, 0, 3.4f), new Vector3(6.4f, 0, 5.4f), new Vector3(-3.4f, 0, 5.2f) }; float next = 9f, seed; int at; Vector3 home; Quaternion homeTurn; MenuAir air; float[] was;

        void Start() { home = eye.position; homeTurn = eye.rotation; seed = Random.value * 50f; was = new float[suits.Length]; air = gameObject.AddComponent<MenuAir>(); air.lamp = lamp.transform; Time.timeScale = 1; }
        void Update()
        {
            Place(Time.time * Pace / Gap + seed); for (int i = 0; i < suits.Length; i++) { float x = suits[i].localPosition.x; if (was[i] < 2.6f && x >= 2.6f && x - was[i] < 0.5f) air.Pass(suits[i].position); was[i] = x; } eye.SetPositionAndRotation(home + new Vector3(Mathf.Sin(Time.time * 0.11f) * 0.12f, Mathf.Sin(Time.time * 0.17f) * 0.05f, 0), homeTurn * Quaternion.Euler(Mathf.Sin(Time.time * 0.13f) * 0.5f, Mathf.Sin(Time.time * 0.09f) * 1.1f, 0));
            hush.watch = eye.position; next -= Time.deltaTime; if (next > 0) return; next = Random.Range(11f, 24f); Lamp.Scare(lamp.transform.position, 12f, 1.6f); Sfx.Here("lamp_fail", 0.6f); air.Dark(1.6f); Invoke(nameof(Move), 0.5f);
        }
        void Move() { int k = Random.Range(0, spots.Length + 1); hush.gameObject.SetActive(k < spots.Length); if (k == at && k < spots.Length) k = (k + 1) % spots.Length; at = k; air.Moved(hush.transform, k < spots.Length); if (k >= spots.Length) return; hush.transform.localPosition = spots[k]; var to = eye.position - hush.transform.position; to.y = 0; hush.transform.rotation = Quaternion.LookRotation(to); }

        /// <summary>All suits in a row, moved along by this many gaps.</summary>
        public void Place(float shift)
        {
            for (int i = 0; i < suits.Length; i++) { float x = Mathf.Repeat(i + shift, suits.Length) * Gap - suits.Length * Gap / 2f; float a = (Application.isPlaying ? Time.time : 1f) * 1.6f + i * 2.1f; suits[i].localPosition = new Vector3(x + 1.5f, 3.08f, 2.2f); suits[i].localRotation = Quaternion.Euler(0, 90 + Mathf.Sin(a * 0.3f + i) * 34f - 60f * ((i * 7 % 3) - 1), 0) * Quaternion.Euler(Mathf.Sin(a) * 3f + 2f, 0, Mathf.Cos(a * 0.8f) * 2f); }
        }
    }
}
