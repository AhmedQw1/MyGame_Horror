using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    public enum ItemKind { Fuse, Head, Hide, Claws, Tape, Pattern, Pin, Mask, Battery, Key, Coat, Hat, Toy }

    /// <summary>Something you can pick up. Small things go into a pocket, big ones fill both hands.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Item : Interactable
    {
        public static readonly List<Item> All = new List<Item>();
        public ItemKind kind; public int variant; public string title = "Fuse"; public bool big;
        /// <summary>Where it sits in front of your eyes while you carry it.</summary>
        public Vector3 inHand = new Vector3(0.24f, -0.3f, 0.55f); public Vector3 inHandTurn; public float inHandSize = 1f;
        public GameObject body; public Light glint;

        public readonly NetworkVariable<ulong> Holder = new NetworkVariable<ulong>(ulong.MaxValue);
        public readonly NetworkVariable<bool> Gone = new NetworkVariable<bool>(true);
        public readonly NetworkVariable<Vector3> Rest = new NetworkVariable<Vector3>();
        public readonly NetworkVariable<float> Yaw = new NetworkVariable<float>();
        Collider[] solid; Renderer[] looks; float size, wobble; bool shadowOnly, settled;
        /// <summary>A giant head that hit a door frame shakes for a moment.</summary>
        public void Wobble() => wobble = 1f;

        void Awake() { solid = GetComponentsInChildren<Collider>(true); looks = body.GetComponentsInChildren<Renderer>(true); size = body.transform.localScale.x; bodyAt = body.transform.localPosition; }
        protected override void OnEnable() { base.OnEnable(); All.Add(this); }
        protected override void OnDisable() { base.OnDisable(); All.Remove(this); }
        public override void OnNetworkSpawn() { Rest.OnValueChanged += (_, __) => Settle(); Holder.OnValueChanged += (_, h) => { if (h != ulong.MaxValue) Sfx.At(big ? "pick_big" : "pick_small", transform.position); Settle(); }; Settle(); }

        /// <summary>His nose: soft enough to run with, but everybody hears it.</summary>
        public bool Honks => kind == ItemKind.Fuse && variant == 2;
        public PlayerAvatar Carrier { get { if (Holder.Value == ulong.MaxValue) return null; foreach (var p in PlayerAvatar.Players) if (p.NetworkObjectId == Holder.Value) return p; return null; } }
        void Settle() { if (Holder.Value != ulong.MaxValue || Hen && (transform.position - Rest.Value).sqrMagnitude < 1f && settled) return; settled = true; transform.SetPositionAndRotation(Rest.Value, Quaternion.Euler(0, Yaw.Value, 0)); body.transform.localScale = Vector3.one * size; }

        public void ServerPlace(Vector3 at, float yaw) { Yaw.Value = yaw; Rest.Value = at; Holder.Value = ulong.MaxValue; Gone.Value = false; }
        public void ServerDrop(Vector3 near)
        {
            if (Physics.Raycast(near + Vector3.up * 0.9f, Vector3.down, out var hit, 6f, 1, QueryTriggerInteraction.Ignore)) near = hit.point; ServerPlace(near, Random.value * 360f);
        }
        public void ServerRemove() { Holder.Value = ulong.MaxValue; Gone.Value = true; }

        void LateUpdate()
        {
            if (!IsSpawned) return; var who = Carrier; bool mine = who != null && who.IsOwner, worn = kind == ItemKind.Mask, show = !Gone.Value && (who == null || (worn ? !who.Suit.Value && who.InPlay : mine ? who.InHand == this : big));
            if (body.activeSelf != show) body.SetActive(show); foreach (var c in solid) c.enabled = !Gone.Value && who == null; if (glint != null) glint.enabled = show && who == null;
            if (worn && shadowOnly != mine) { shadowOnly = mine; foreach (var r in looks) r.shadowCastingMode = mine ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On; }
            if (who == null) { if (show) Loose(); return; } if (body.transform.localPosition != bodyAt) body.transform.localPosition = bodyAt;
            if (worn)
            {
                // On the shoulders: it goes where the head goes, and wobbles when it hits something.
                var h = who.Shown != null ? who.Shown.Head : null; wobble = Mathf.MoveTowards(wobble, 0, Time.deltaTime * 1.4f); var turn = who.transform.rotation * Quaternion.Euler(Mathf.Clamp(who.Pitch.Value, -30, 35) * 0.6f, 0, Mathf.Sin(Time.time * 34f) * 16f * wobble); transform.SetPositionAndRotation((h != null ? h.position : who.transform.position + Vector3.up * 1.5f) - turn * Vector3.up * 0.1f, turn); body.transform.localScale = Vector3.one * size; return;
            }
            if (mine && who.Cam != null) { var cam = who.Cam.transform; transform.SetPositionAndRotation(cam.TransformPoint(inHand + who.HandSway), cam.rotation * Quaternion.Euler(inHandTurn)); body.transform.localScale = Vector3.one * size * inHandSize; if (squash > 0) { squash = Mathf.MoveTowards(squash, 0, Time.deltaTime * 4f); var s = body.transform.localScale; s.y *= 1f - 0.45f * squash; body.transform.localScale = s; } }
            else { transform.SetPositionAndRotation(who.transform.TransformPoint(new Vector3(0, who.Crouched.Value ? 0.7f : 1.08f, 0.42f)), who.transform.rotation); body.transform.localScale = Vector3.one * size; }
        }

        public override Vector3 Point => transform.position + Vector3.up * 0.1f;
        public override string Prompt(PlayerAvatar who) => Gone.Value || Holder.Value != ulong.MaxValue ? null : (kind == ItemKind.Mask ? "Put on " : "Take ") + title;
        public override string Blocked(PlayerAvatar who) => who.CanTake(this) ? null : kind == ItemKind.Mask ? "One head is enough" : big ? "Your hands are full" : "Your pockets are full";
        public override void ServerUse(PlayerAvatar who) { if (!who.CanTake(this)) return; Holder.Value = who.NetworkObjectId; GameDirector.Instance.ServerTaken(this, who); }
    }
}
