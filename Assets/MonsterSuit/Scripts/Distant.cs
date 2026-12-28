using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Small things far away: a bolt, a bottle, a notice on a wall. From two streets away each of them is a few points on the screen but costs as much as a house.
    /// Every joined piece knows how big the biggest thing in it is, and is only drawn from where you could see that. Pieces behind the factory are left out as well.
    /// </summary>
    [DefaultExecutionOrder(910)]
    public class Distant : MonoBehaviour
    {
        public MeshRenderer[] what; public Vector3[] middle, half; public float[] until;
        bool[] gone; int turn; Vector3 was = Vector3.one * 9999f; bool all, blocked;

        void LateUpdate()
        {
            var cam = Camera.main; if (cam == null || what == null) return; if (gone == null) gone = new bool[what.Length]; var eye = cam.transform.position; bool jump = (eye - was).sqrMagnitude > 9f || all != Sight.All || blocked != Behind.On; all = Sight.All; blocked = Behind.On; was = eye; turn = (turn + 1) % 4;
            for (int i = jump ? 0 : turn; i < what.Length; i += jump ? 1 : 4)
            {
                var d = eye - middle[i]; var h = half[i]; float x = Mathf.Max(0, Mathf.Abs(d.x) - h.x), y = Mathf.Max(0, Mathf.Abs(d.y) - h.y), z = Mathf.Max(0, Mathf.Abs(d.z) - h.z), lim = until[i]; if (gone[i]) lim *= 0.95f;
                bool hide = !all && (x * x + y * y + z * z > lim * lim || Behind.Hides(middle[i], h, 2f)); if (hide == gone[i]) continue; gone[i] = hide; if (what[i] != null) what[i].forceRenderingOff = hide;
            }
        }
    }
}
