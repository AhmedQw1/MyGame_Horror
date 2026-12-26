using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The show was a success. While the big door rises, five of the audience come to the loading dock and want an autograph.
    /// They are only air and good manners: nobody bumps into them, and the moment Mr. Hush is close they are costumes again.
    /// </summary>
    public class Fans : MonoBehaviour
    {
        public Puppet[] fans; public GameObject[] books; public Transform from; public Transform[] spots; public ExitOrder exit; float talk; int said; bool on;
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] static readonly string[] Words = { "Autograph? Please?", "You were so lifelike.", "My son is a big fan. He is empty too.", "Could you sign the glove?", "Is it true that you breathe?", "We clapped the loudest. I think.", "To Gerald, please. With one L.", "Will you be here tomorrow? We will.", "I have your picture above my hook." };
        Transform[] hands;
        void Start() { hands = new Transform[fans.Length]; for (int i = 0; i < fans.Length; i++) { hands[i] = fans[i].GetComponent<Animator>().GetBoneTransform(HumanBodyBones.RightHand); fans[i].gameObject.SetActive(false); } }
        void LateUpdate() { if (!on) return; for (int i = 0; i < fans.Length; i++) if (hands[i] != null && fans[i].gameObject.activeSelf) books[i].transform.SetPositionAndRotation(hands[i].position + fans[i].transform.rotation * new Vector3(0, 0.05f, 0.05f), fans[i].transform.rotation * Quaternion.Euler(-28f, 0, 0)); }

        void Update()
        {
            var g = GameDirector.Instance; var me = PlayerAvatar.Local; bool now = g != null && g.IsSpawned && exit.IsSpawned && me != null && exit.Since.Value >= 0 && g.State.Value == Phase.Escape; if (!now) { if (on) { on = false; foreach (var f in fans) f.gameObject.SetActive(false); } return; }
            on = true; float t = (float)(g.Now - exit.Since.Value); var cam = Camera.main; if (cam == null) return; var h = Monster.Closest(spots[0].position); bool scared = h != null && Vector3.Distance(h.transform.position, spots[0].position) < 15f;
            for (int i = 0; i < fans.Length; i++)
            {
                var f = fans[i]; var at = f.transform.position;
                if (!f.gameObject.activeSelf)
                {
                    // They come around the corner, never out of thin air.
                    if (t < 5f + i * 2.4f || scared) continue; var eyes = cam.transform.position; if (Vector3.Distance(eyes, from.position) < 4f || Map.Clear(eyes, from.position + Vector3.up * 1.4f) && Vector3.Angle(cam.transform.forward, from.position + Vector3.up - eyes) < 60f) continue;
                    f.transform.SetPositionAndRotation(from.position, from.rotation); f.gameObject.SetActive(true); f.Release(); continue;
                }
                var goal = spots[i].position; var way = goal - at; way.y = 0; PlayerAvatar who = null; float near = 12f; foreach (var p in PlayerAvatar.Players) { if (p.Gone || p.Riding) continue; float d = Vector3.Distance(p.transform.position, at); if (d < near) { near = d; who = p; } }
                f.time = scared ? 0f : 1f; if (books[i].activeSelf == scared) books[i].SetActive(!scared); if (scared) { f.watch = null; continue; }
                if (way.magnitude > 0.08f) { f.transform.position = Vector3.MoveTowards(at, goal, 1.25f * Time.deltaTime); f.transform.rotation = Quaternion.Slerp(f.transform.rotation, Quaternion.LookRotation(way), 1f - Mathf.Exp(-6f * Time.deltaTime)); f.watch = null; f.Release(); }
                else { f.Hold("idle-lantern"); if (who != null) { var to = who.transform.position - at; to.y = 0; if (to.sqrMagnitude > 0.04f) f.transform.rotation = Quaternion.Slerp(f.transform.rotation, Quaternion.LookRotation(to), 1f - Mathf.Exp(-4f * Time.deltaTime)); f.watch = who.Chest + Vector3.up * 0.3f; if (Time.time > talk && who == me && near < 7f) { talk = Time.time + Random.Range(3.2f, 5.5f); Speech.At(Speech.Fan, Words[(said++ * 4 + i) % Words.Length], f.transform, 9f); } } }
            }
        }
    }
}
