using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Wet floor. Walk and nothing happens, run and you slide.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Foam : MonoBehaviour
    {
        static readonly System.Collections.Generic.List<Foam> all = new System.Collections.Generic.List<Foam>(); public Vector2 size = new Vector2(4, 4);
        void OnEnable() => all.Add(this); void OnDisable() => all.Remove(this);
        public static bool Under(Vector3 p) { foreach (var f in all) { var d = p - f.transform.position; if (Mathf.Abs(d.y) < 0.5f && Mathf.Abs(d.x) < f.size.x / 2 && Mathf.Abs(d.z) < f.size.y / 2) return true; } return false; }
    }
}
