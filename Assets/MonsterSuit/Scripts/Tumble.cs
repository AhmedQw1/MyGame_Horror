using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>A pile that comes down when somebody runs into it. Boxes fall over, barrels roll away and take your feet with them.</summary>
    public class Tumble : NetworkBehaviour
    {
        public Transform[] parts; public Collider[] block; public bool rolls; public Vector3 way = Vector3.forward; public float far = 6f, wide = 0.85f; public readonly NetworkVariable<bool> Fell = new NetworkVariable<bool>(); float at = -1; Vector3[] from; Quaternion[] turned; bool clean, hit;
        static GameDirector G => GameDirector.Instance;
        public override void OnNetworkSpawn() { Fell.OnValueChanged += (_, on) => { if (on) Fall(false); }; if (Fell.Value) Fall(true); }
        void Update()
        {
            if (!IsSpawned || G == null) return; if (IsServer && !Fell.Value) foreach (var p in PlayerAvatar.Players) { if (!p.InPlay || p.ServerSpeed < 3.4f) continue; var d = p.transform.position - transform.position; if (Mathf.Abs(d.y) < 1f && new Vector2(d.x, d.z).magnitude < wide) { Fell.Value = true; G.ServerNoise(transform.position, 15f); break; } } if (IsServer && !Fell.Value) foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && Vector3.Distance(m.transform.position, transform.position) < 0.8f) { Fell.Value = true; break; }
            if (at < 0 || clean) return; float t = Time.time - at; if (rolls) Roll(t); else if (t > 6f) { clean = true; foreach (var q in parts) { var b = q.GetComponent<Rigidbody>(); if (b != null) Destroy(b); foreach (var c in q.GetComponents<Collider>()) Destroy(c); } }
        }
        void Fall(bool late)
        {
            foreach (var b in block) b.enabled = false; at = late ? Time.time - 5f : Time.time; from = System.Array.ConvertAll(parts, p => p.position); turned = System.Array.ConvertAll(parts, p => p.rotation); if (!late) { Sfx.At("boxes", transform.position + Vector3.up * 0.6f, 1f, rolls ? 0.7f : 1f); if (rolls) Sfx.At("barrel", transform.position, 1f); } if (rolls) return; var r = new System.Random(parts.Length * 31 + (int)(transform.position.x * 7)); float R(float a, float b) => Mathf.Lerp(a, b, (float)r.NextDouble());
            foreach (var p in parts) { var f = p.GetComponentInChildren<MeshFilter>(); var c = p.gameObject.AddComponent<BoxCollider>(); if (f != null) { var m = f.sharedMesh.bounds; c.center = p.InverseTransformPoint(f.transform.TransformPoint(m.center)); c.size = Vector3.Scale(m.size, f.transform.lossyScale) / p.lossyScale.x; } var b = p.gameObject.AddComponent<Rigidbody>(); b.mass = 2; b.linearVelocity = new Vector3(R(-1.6f, 1.6f), R(0.2f, 1.5f), R(-1.6f, 1.6f)) + way * 1.2f; b.angularVelocity = new Vector3(R(-4, 4), R(-4, 4), R(-4, 4)); foreach (var q in PlayerAvatar.Players) foreach (var k in q.GetComponents<Collider>()) Physics.IgnoreCollision(c, k); }
        }
        void Roll(float t)
        {
            if (t > 5f) clean = true; float k = 1f - Mathf.Exp(-Mathf.Min(t, 5f) * 0.85f); for (int i = 0; i < parts.Length; i++) { float d = far * k * (1f - i * 0.17f); var side = Vector3.Cross(Vector3.up, way).normalized; parts[i].SetPositionAndRotation(from[i] + way * d + side * (Mathf.Sin(t * 0.8f + i * 2f) * 0.25f * k) + Vector3.down * Mathf.Min(from[i].y - transform.position.y - 0.3f, t * t * 4.9f) * (from[i].y - transform.position.y > 0.4f ? 1f : 0f), Quaternion.AngleAxis(d / 0.29f * Mathf.Rad2Deg, side) * turned[i]); }
            var me = PlayerAvatar.Local; if (me == null || hit || t > 2.6f || !me.InPlay) return; foreach (var p in parts) { var d = me.transform.position + Vector3.up * 0.3f - p.position; if (new Vector2(d.x, d.z).magnitude < 0.62f && Mathf.Abs(d.y) < 0.9f && t > 0.25f) { hit = true; me.Trip(); return; } }
        }
    }
}
