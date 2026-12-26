using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The bar across the street, behind everybody who came in. It goes up for the van, on the way in and on the way home, and for nobody on foot.</summary>
    public class Boom : MonoBehaviour
    {
        public float high = -80f, seconds = 1.7f; float part; bool up, ready;

        void Update()
        {
            var a = Arrival.Instance; var van = Van.Instance; if (a == null || van == null || !a.IsSpawned || !van.IsSpawned) return;
            float z = van.transform.position.z; bool open = a.Stage.Value < Trip.Out ? z > -112f && z < -44.6f : van.Mode.Value == Gear.Leave && z > -64f;
            if (open != up) { up = open; if (ready) Sfx.At("door_open", transform.position, 0.5f, 0.62f, 22f); } ready = true;
            float to = up ? 1f : 0f; if (part == to) return; part = Mathf.MoveTowards(part, to, Time.deltaTime / seconds); if (part == 0f) Sfx.At("locker_shut", transform.position, 0.5f, 0.8f, 22f);
            transform.localRotation = Quaternion.Euler(0, 0, high * Mathf.SmoothStep(0, 1, part));
        }
    }
}
