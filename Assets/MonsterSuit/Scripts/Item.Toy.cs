using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Toys: they lie around, they squeak when you squeeze them, and they squeak just as loud when somebody steps on them. Also when he does.</summary>
    public partial class Item
    {
        public static readonly string[] Toys = { "a whoopee cushion", "a rubber duck", "a bicycle horn", "one shoe", "a can labeled maybe", "a jar of used air", "a clockwork hen" };
        static readonly string[] toySound = { "cushion", "squeak", "honk", "step", "pop", "cough", "squeak" }; static readonly float[] toyNoise = { 10f, 8f, 14f, 5f, 8f, 4f, 7f };
        float toyAgain, henStep, henCluck, seenAt; bool pressed; Vector3 bodyAt; bool Hen => kind == ItemKind.Toy && variant == 6;

        void Update()
        {
            if (kind != ItemKind.Toy || !IsSpawned || !IsServer || Gone.Value || Time.deltaTime <= 0) return; if (Hen) Peck(Time.deltaTime); if (Holder.Value != ulong.MaxValue) { pressed = true; return; }
            bool on = false; foreach (var p in PlayerAvatar.Players) if (p.InPlay && p.HiddenIn == null && Under(p.transform.position)) on = true; foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && Under(m.transform.position)) on = true; foreach (var w in Worker.All) if (w.IsSpawned && w.Up.Value && Under(w.transform.position)) on = true;
            if (on && !pressed && Time.time > toyAgain && variant != 5) Sound(); pressed = on;
        }
        bool Under(Vector3 p) { var d = p - transform.position; return Mathf.Abs(d.y) < 0.6f && d.x * d.x + d.z * d.z < 0.14f; }
        void Sound() { toyAgain = Time.time + 0.7f; ToyRpc(Random.Range(0.9f, 1.12f)); GameDirector.Instance.ServerNoise(transform.position, toyNoise[variant]); }
        [Rpc(SendTo.Everyone)] void ToyRpc(float pitch) { Sfx.At(toySound[variant], transform.position + Vector3.up * 0.1f, 1f, Hen ? pitch * 1.5f : pitch); squash = 1f; } float squash;

        /// <summary>Use, with a toy in your hands and nothing else in front of you.</summary>
        public void ServerSqueeze(PlayerAvatar who)
        {
            if (Time.time < toyAgain) return; Sound(); if (variant == 5) { who.Air.Value = Mathf.Min(1f, who.Air.Value + 0.45f); who.ServerTell("Used air. It was a Tuesday once."); ServerRemove(); return; }
            if (variant == 4) { toyAgain = Time.time + 2.5f; int k = Random.Range(0, 5); if (k == 0) { who.Stain.Value = (byte)Random.Range(1, 5); who.ServerTell("Maybe it was paint."); } else if (k == 1) { who.ShoveRpc(-who.transform.forward * 3.5f, true); who.ServerTell("Maybe it was full of snakes. It was not. It was a spring."); } else who.ServerTell(k == 2 ? "Maybe not today." : k == 3 ? "Maybe later." : "Maybe."); }
        }

        /// <summary>The hen walks where it likes, and nobody has the key to switch it off.</summary>
        void Peck(float dt)
        {
            henCluck -= dt; if (henCluck <= 0) { henCluck = Random.Range(2.4f, 5f); Sound(); } if (Holder.Value != ulong.MaxValue) return; henStep -= dt; if (henStep > 0) return; henStep = 0.42f; if (Random.value < 0.3f) return; float yaw = Yaw.Value + Random.Range(-50f, 50f); var dir = Quaternion.Euler(0, yaw, 0) * Vector3.forward; var at = Rest.Value + Vector3.up * 0.15f; if (Physics.Raycast(at, dir, 0.55f, 1, QueryTriggerInteraction.Ignore)) { Yaw.Value = yaw + 120f; return; } if (!Physics.Raycast(at + dir * 0.28f, Vector3.down, out var hit, 0.4f, 1, QueryTriggerInteraction.Ignore)) { Yaw.Value = yaw + 170f; return; } Yaw.Value = yaw; Rest.Value = hit.point;
        }
        /// <summary>What a loose thing does by itself: it is squeezed, it waddles, or it floats because the floor let go.</summary>
        void Loose()
        {
            squash = Mathf.MoveTowards(squash, 0, Time.deltaTime * 4f); if (Hen) { var to = Rest.Value; transform.position = (transform.position - to).sqrMagnitude > 1f ? to : Vector3.Lerp(transform.position, to, 1f - Mathf.Exp(-9f * Time.deltaTime)); transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, Yaw.Value, Mathf.Sin(Time.time * 15f) * 7f), 0.3f); }
            float h = Nonsense.Lift; body.transform.localPosition = bodyAt + Vector3.up * (h * (0.45f + (NetworkObjectId * 37 % 50) / 60f) + (h > 0 ? Mathf.Sin(Time.time * 1.4f + NetworkObjectId) * 0.05f * h : 0)); var s = Vector3.one * size; s.y *= 1f - 0.45f * squash; body.transform.localScale = s;
        }
    }
}
