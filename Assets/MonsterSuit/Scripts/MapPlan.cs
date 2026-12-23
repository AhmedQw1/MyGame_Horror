using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The rooms and the rail of a map, for every map after the first one. Put it on the object with the night's director and fill it in.
    /// Without one the plan of the Costume Works is used.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class MapPlan : MonoBehaviour
    {
        public Map.Room[] rooms = new Map.Room[0];
        /// <summary>The corners of the overhead rail, once around, seen from above. Leave it empty if there is none.</summary>
        public Vector2[] rail = new Vector2[0];
        /// <summary>Where the rail lets go of people it carries.</summary>
        public Vector3 fitting;
        /// <summary>What you look at when you are out and nobody is left to watch: a place and where the camera points.</summary>
        public Vector3 watchFrom = new Vector3(0, 3, 0), watchTurn = new Vector3(8, 0, 0);
        void Awake() => Map.Use(this);
        void OnDestroy() => Map.Use(null, this);
        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.3f); foreach (var r in rooms) Gizmos.DrawWireCube(r.Center + Vector3.up * r.h / 2, new Vector3(r.x1 - r.x0, r.h, r.z1 - r.z0)); Gizmos.color = Color.cyan; for (int i = 0; i < rail.Length; i++) { var a = rail[i]; var b = rail[(i + 1) % rail.Length]; Gizmos.DrawLine(new Vector3(a.x, Map.RailHeight, a.y), new Vector3(b.x, Map.RailHeight, b.y)); }
        }
    }
}
