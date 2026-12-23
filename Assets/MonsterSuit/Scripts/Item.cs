using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    public enum ItemKind { Fuse, Head, Hide, Claws, Tape, Pattern, Pin }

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
        Collider[] solid; float size;

        void Awake() { solid = GetComponentsInChildren<Collider>(true); size = body.transform.localScale.x; }
        protected override void OnEnable() { base.OnEnable(); All.Add(this); }
        protected override void OnDisable() { base.OnDisable(); All.Remove(this); }
        public override void OnNetworkSpawn() { Rest.OnValueChanged += (_, __) => Settle(); Holder.OnValueChanged += (_, h) => { if (h != ulong.MaxValue) Sfx.At(big ? "pick_big" : "pick_small", transform.position); Settle(); }; Settle(); }

        public PlayerAvatar Carrier { get { if (Holder.Value == ulong.MaxValue) return null; foreach (var p in PlayerAvatar.Players) if (p.NetworkObjectId == Holder.Value) return p; return null; } }
        void Settle() { if (Holder.Value != ulong.MaxValue) return; transform.SetPositionAndRotation(Rest.Value, Quaternion.Euler(0, Yaw.Value, 0)); body.transform.localScale = Vector3.one * size; }

        public void ServerPlace(Vector3 at, float yaw) { Yaw.Value = yaw; Rest.Value = at; Holder.Value = ulong.MaxValue; Gone.Value = false; }
        public void ServerDrop(Vector3 near)
        {
            if (Physics.Raycast(near + Vector3.up * 0.9f, Vector3.down, out var hit, 6f, 1, QueryTriggerInteraction.Ignore)) near = hit.point; ServerPlace(near, Random.value * 360f);
        }
        public void ServerRemove() { Holder.Value = ulong.MaxValue; Gone.Value = true; }

        void LateUpdate()
        {
            if (!IsSpawned) return; var who = Carrier; bool mine = who != null && who.IsOwner, show = !Gone.Value && (who == null || (mine ? who.InHand == this : big));
            if (body.activeSelf != show) body.SetActive(show); foreach (var c in solid) c.enabled = !Gone.Value && who == null; if (glint != null) glint.enabled = show && who == null;
            if (who == null) return;
            if (mine && who.Cam != null) { var cam = who.Cam.transform; transform.SetPositionAndRotation(cam.TransformPoint(inHand + who.HandSway), cam.rotation * Quaternion.Euler(inHandTurn)); body.transform.localScale = Vector3.one * size * inHandSize; }
            else { transform.SetPositionAndRotation(who.transform.TransformPoint(new Vector3(0, who.Crouched.Value ? 0.7f : 1.08f, 0.42f)), who.transform.rotation); body.transform.localScale = Vector3.one * size; }
        }

        public override Vector3 Point => transform.position + Vector3.up * 0.1f;
        public override string Prompt(PlayerAvatar who) => Gone.Value || Holder.Value != ulong.MaxValue ? null : "Take " + title;
        public override string Blocked(PlayerAvatar who) => who.CanTake(this) ? null : big ? "Your hands are full" : "Your pockets are full";
        public override void ServerUse(PlayerAvatar who) { if (!who.CanTake(this)) return; Holder.Value = who.NetworkObjectId; GameDirector.Instance.ServerTaken(this, who); }
    }
}
