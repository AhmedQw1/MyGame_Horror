using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A belt that carries heads past you, all night. Sometimes one of them is somebody you know.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Conveyor : MonoBehaviour
    {
        static readonly List<Conveyor> all = new List<Conveyor>(); public Transform[] heads; public Vector3 a, b; public float pace = 0.42f, wide = 0.74f, spin = 5f; float run; AudioSource hum; Vector3 dir; float length; Quaternion[] face;
        void Awake() { dir = (b - a).normalized; length = Vector3.Distance(a, b); face = System.Array.ConvertAll(heads, h => h.rotation); } void OnEnable() => all.Add(this); void OnDisable() => all.Remove(this);
        void Update()
        {
            var g = GameDirector.Instance; bool runs = g != null && g.IsSpawned && g.Power.Value; if (hum == null && runs) { hum = Sfx.Endless(gameObject, "rail", 0f, 15f); hum.transform.position = (a + b) / 2; } if (hum != null) Sfx.Fade(hum, runs ? 0.5f : 0f, 0.8f); if (!runs) return; float t = (float)((g.Now - g.PowerSince.Value) * pace); float gap = length / heads.Length; for (int i = 0; i < heads.Length; i++) { float d = Mathf.Repeat(t + i * gap, length); heads[i].position = a + dir * d; heads[i].rotation = Quaternion.Euler(0, Mathf.Sin((t + i * 9.1f) * 0.9f) * spin * 3f, 0) * face[i]; }
        }
        /// <summary>Whoever stands on it goes where the heads go.</summary>
        public static Vector3 Carry(Vector3 p) { var g = GameDirector.Instance; if (g == null || !g.IsSpawned || !g.Power.Value) return Vector3.zero; foreach (var c in all) { var d = p - c.a; float along = Vector3.Dot(d, c.dir); var off = d - c.dir * along; if (along > -0.1f && along < c.length + 0.1f && Mathf.Abs(off.y) < 0.3f && new Vector2(off.x, off.z).magnitude < c.wide / 2 + 0.1f) return c.dir * c.pace * 1.6f; } return Vector3.zero; }
    }
}
