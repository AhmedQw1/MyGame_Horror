using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>The square of the stage floor that goes down to the machines. The host moves it, everybody rides it, and it waits when somebody stands under it.</summary>
    public class Lift : WorkOrder
    {
        public override Turn When => Turn.Side;
        public Transform deck, post; public NavMeshObstacle hole; public float low = -3f, high = 1f, half = 1.18f; public Transform[] buttons;
        public readonly NetworkVariable<bool> Up = new NetworkVariable<bool>(true); readonly NetworkVariable<float> height = new NetworkVariable<float>(1f);
        const float Pace = 1.15f; float shown = 1f; AudioSource hum; bool moved;
        /// <summary>The deck closes the hole in the stage.</summary>
        public bool Flush => deck.localPosition.y > high - 0.02f;
        public bool Moves => Mathf.Abs(height.Value - (Up.Value ? high : low)) > 0.001f;

        public override void OnNetworkSpawn() { if (IsServer) { Active.Value = true; height.Value = high; } shown = height.Value; Show(); hum = Sfx.Endless(deck.gameObject, "gate", 0f, 14f); }
        public override void Lines(List<Line> into) { }
        public override void Places(List<Vector3> into) { }
        public override string JobPrompt(int id, PlayerAvatar who) => Moves ? "Turn the lift around" : (id == 1) == Up.Value ? "Call the lift" : Up.Value ? "Lift down" : "Lift up";
        public override void JobUse(int id, PlayerAvatar who) { Up.Value = !Up.Value; SoundRpc("click", who.Chest, 1f); G.ServerNoise(deck.position, 7f); }

        bool Over(Vector3 p, float more = 0) { var d = p - deck.position; return Mathf.Abs(d.x) < half + more && Mathf.Abs(d.z) < half + more; }
        void Update()
        {
            if (!IsSpawned) return; float dt = Time.deltaTime;
            if (IsServer && Moves)
            {
                bool stop = false; if (!Up.Value) foreach (var p in PlayerAvatar.Players) { var q = p.transform.position; if (!p.Gone && Over(q, 0.3f) && q.y < height.Value - 0.6f && q.y + 1.9f > height.Value) stop = true; }
                if (!stop) height.Value = Mathf.MoveTowards(height.Value, Up.Value ? high : low, Pace * dt);
            }
            float was = shown; shown = Mathf.Abs(shown - height.Value) > 1.5f ? height.Value : Mathf.MoveTowards(shown, height.Value, Pace * 1.3f * dt); float step = shown - was; Sfx.Fade(hum, Mathf.Abs(step) > 0.0001f ? 0.8f : 0f, 1.5f); bool carve = shown < high - 0.06f; if (hole.enabled != carve) hole.enabled = carve;
            if (step == 0) { if (IsServer && moved && !Moves) { moved = false; foreach (var i in Item.All) if (Lies(i, shown)) i.Rest.Value = i.transform.position; } return; }
            var me = PlayerAvatar.Local; bool rides = me != null && !me.Gone && Over(me.transform.position, 0.2f) && Mathf.Abs(me.transform.position.y - was) < 0.4f; if (rides && step > 0) me.Shift(Vector3.up * step); Show(); if (rides && step < 0) me.Shift(Vector3.up * step);
            foreach (var i in Item.All) if (Lies(i, was)) i.transform.position += Vector3.up * step; moved = true;
        }
        /// <summary>Things that were dropped on the lift ride along. The host writes down where they are when it stops.</summary>
        bool Lies(Item i, float y) => i.IsSpawned && !i.Gone.Value && i.Holder.Value == ulong.MaxValue && Over(i.transform.position) && Mathf.Abs(i.transform.position.y - y) < 0.25f;
        void Show() { var p = deck.position; p.y = shown; deck.position = p; if (post != null) post.localScale = new Vector3(1, Mathf.Max(0.02f, shown - 0.16f - low), 1); }
    }
}
