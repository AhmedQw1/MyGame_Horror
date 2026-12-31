using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Everything silly that can happen to a player: giant heads, falling over, being pushed, being green, and holding a pose.</summary>
    public partial class PlayerAvatar
    {
        /// <summary>0 clean, else one more than the number of the dye.</summary>
        public readonly NetworkVariable<byte> Stain = new NetworkVariable<byte>();
        /// <summary>0 none, 1 to 4 the pose you hold in the light.</summary>
        public readonly NetworkVariable<byte> Pose = new NetworkVariable<byte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        /// <summary>For the awards at the end.</summary>
        public readonly NetworkVariable<ushort> Falls = new NetworkVariable<ushort>(), Bumps = new NetworkVariable<ushort>();
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] public static readonly string[] PoseClips = { "ledge-hang", "idle-foldarms", "two-hand-blast", "kneel" }, PoseNames = { "Hands up", "Arms crossed", "Both arms forward", "On one knee" };

        /// <summary>Also for the awards: how often he had you, how far you walked, how long you hid or wore a head, and how much you got done.</summary>
        public readonly NetworkVariable<byte> Hugs = new NetworkVariable<byte>(), Jobs = new NetworkVariable<byte>(); public readonly NetworkVariable<ushort> Meters = new NetworkVariable<ushort>(), Hid = new NetworkVariable<ushort>(), Tall = new NetworkVariable<ushort>();
        /// <summary>What you bought with golden buttons and wear on your head. 0 is nothing.</summary>
        public readonly NetworkVariable<byte> Wear = new NetworkVariable<byte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner); public GameObject[] wears = new GameObject[0];
        /// <summary>Where somebody is walking to, on the server.</summary>
        public Vector3 ServerWay { get; private set; } float walked, hidden, tall, statsAt;
        /// <summary>A line that only this player reads.</summary>
        public void ServerTell(string text) => TellRpc(text); [Rpc(SendTo.Owner)] void TellRpc(string text) => GameDirector.Tell(text, 4.5f);
        /// <summary>The picture jumps once.</summary>
        public void Shake(float power) => jolt = Mathf.Max(jolt, power);
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void SqueezeRpc() { if (!astray && Load is { kind: ItemKind.Toy } t) t.ServerSqueeze(this); }

        /// <summary>A giant head on your shoulders. Your hands stay free, but you see little and you are too tall for doors.</summary>
        public Item Worn { get { var b = Big; return b != null && b.kind == ItemKind.Mask ? b : null; } }
        /// <summary>What fills both your arms.</summary>
        public Item Load { get { var b = Big; return b != null && b.kind != ItemKind.Mask ? b : null; } }
        /// <summary>Lying on the floor for a moment.</summary>
        public bool Down => Time.time < downUntil;
        float downUntil, bonkAgain, honkIn; Vector3 push, glide; MaterialPropertyBlock tinted; byte stained;

        // ---------- being pushed and falling over ----------

        /// <summary>Something throws you back, on your own computer. It never hurts.</summary>
        [Rpc(SendTo.Owner)] public void ShoveRpc(Vector3 by, bool over) { if (State.Value != Fate.Free || HiddenIn != null || Riding) return; push += by; jolt = Mathf.Max(jolt, 1.6f); if (over) Trip(); }
        /// <summary>You lose your feet. Only the owner calls this.</summary>
        public void Trip() { if (Down || !IsOwner || State.Value != Fate.Free) return; downUntil = Time.time + 1.25f; jolt = 2.5f; TripRpc(); }
        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Owner)] void TripRpc()
        {
            downUntil = Time.time + 1.25f; Sfx.At("fall", transform.position + Vector3.up * 0.3f); puppet?.Act("laytoidle", 1.6f, 1.5f, 14f); if (!IsServer) return; Falls.Value++; if (Falls.Value % 2 == 1) Intercom.Me?.ServerTopic("fell", this); GameDirector.Instance.ServerNoise(transform.position, 9f); if (Load != null) Load.ServerDrop(transform.position + transform.forward * 0.8f);
        }

        /// <summary>What your feet make of your wish to go somewhere: on foam you slide on, and a push carries you along.</summary>
        Vector3 Grip(Vector3 want, bool run, float dt)
        {
            if (Down) want = Vector3.zero; bool foam = Foam.Under(transform.position); if (!foam) glide = want;
            else { float hold = run || glide.magnitude > 3.4f ? 1.1f : 7f; if (run && glide.magnitude > 4.2f && want.sqrMagnitude > 1f && Vector3.Angle(glide, want) > 100f) { push += glide * 0.6f; Trip(); } glide = Vector3.Lerp(glide, want, 1f - Mathf.Exp(-hold * dt)); }
            var sum = glide + push + Conveyor.Carry(transform.position); push = Vector3.Lerp(push, Vector3.zero, 1f - Mathf.Exp(-3.4f * dt)); if (push.sqrMagnitude < 0.01f) push = Vector3.zero; return sum;
        }

        // ---------- a giant head ----------

        /// <summary>With a giant head on you do not fit through a door upright.</summary>
        void Bonk()
        {
            if (Worn == null || Crouched.Value || Time.time < bonkAgain) return; var p = transform.position;
            foreach (var d in Door.All)
            {
                var q = d.transform.InverseTransformPoint(p); if (Mathf.Abs(q.y) > 0.8f || Mathf.Abs(q.x) > 0.62f || Mathf.Abs(q.z) > 0.42f) continue; bonkAgain = Time.time + 0.5f; var back = d.transform.forward * Mathf.Sign(q.z == 0 ? 1 : q.z); push = back * 3.6f; jolt = 2f; BonkRpc(); return;
            }
        }
        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Owner)] void BonkRpc() { Sfx.At("bonk", transform.position + Vector3.up * 1.9f); if (Worn != null) Worn.Wobble(); if (IsServer) { Bumps.Value++; GameDirector.Instance.ServerNoise(transform.position, 6f); } }

        // ---------- poses ----------

        /// <summary>While you work on a mark on the stage, the walking keys are poses.</summary>
        void Strike(Controls c)
        {
            byte want = 0; if (Busy.Value && Target is Job j && j.order.JobPoses(j.id)) { var m = c.move; want = m.magnitude < 0.5f ? Pose.Value : Mathf.Abs(m.y) >= Mathf.Abs(m.x) ? (byte)(m.y > 0 ? 1 : 4) : (byte)(m.x < 0 ? 2 : 3); } if (Pose.Value != want) Pose.Value = want;
        }

        // ---------- clothes ----------

        /// <summary>Dye that hit you stays on you until you wash.</summary>
        void Dyed()
        {
            if (IsOwner && Wear.Value != Options.Now.wear) Wear.Value = (byte)Mathf.Clamp(Options.Now.wear, 0, wears.Length); for (int i = 0; i < wears.Length; i++) { bool on = Wear.Value == i + 1 && !IsOwner && Worn == null && !Suit.Value; if (wears[i].activeSelf != on) wears[i].SetActive(on); }
            if (stained == Stain.Value) return; stained = Stain.Value; tinted ??= new MaterialPropertyBlock(); foreach (var body in new[] { person, suits[0], suits[1], suits[2] }) foreach (var r in body.GetComponentsInChildren<Renderer>(true)) { if (stained == 0) { r.SetPropertyBlock(null); continue; } var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) { if (m[i] == null) continue; var c = DyeOrder.Colors[stained - 1]; tinted.SetColor("_BaseColor", Color.Lerp(m[i].HasProperty("_BaseColor") ? m[i].GetColor("_BaseColor") : Color.white, c * 1.6f, 0.72f)); r.SetPropertyBlock(tinted, i); } } if (IsOwner && hands != null) hands.Stain(stained == 0 ? (Color?)null : DyeOrder.Colors[stained - 1]);
        }

        /// <summary>His nose honks when somebody runs with it.</summary>
        void ServerFun(float dt)
        {
            if (GameDirector.Instance.Power.Value && !Gone) { walked += ServerSpeed * dt; if (HiddenIn != null) hidden += dt; if (Worn != null) tall += dt; if (Time.time > statsAt) { statsAt = Time.time + 3f; Meters.Value = (ushort)Mathf.Min(65000, walked); if ((ushort)hidden != Hid.Value) Hid.Value = (ushort)hidden; if ((ushort)tall != Tall.Value) { if (Tall.Value < 5) Intercom.Me?.ServerTopic("head", this); Tall.Value = (ushort)tall; } } }
            var it = Load; if (it == null || !it.Honks || ServerSpeed < 3.3f) { honkIn = 0; return; } honkIn -= dt; if (honkIn > 0) return; honkIn = 0.42f; HonkRpc(); GameDirector.Instance.ServerNoise(transform.position, 16f);
        }
        [Rpc(SendTo.Everyone)] void HonkRpc() => Sfx.At("honk", Chest, 0.8f);
    }

    /// <summary>Wet floor. Walk and nothing happens, run and you slide.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class Foam : MonoBehaviour
    {
        static readonly System.Collections.Generic.List<Foam> all = new System.Collections.Generic.List<Foam>(); public Vector2 size = new Vector2(4, 4);
        void OnEnable() => all.Add(this); void OnDisable() => all.Remove(this);
        public static bool Under(Vector3 p) { foreach (var f in all) { var d = p - f.transform.position; if (Mathf.Abs(d.y) < 0.5f && Mathf.Abs(d.x) < f.size.x / 2 && Mathf.Abs(d.z) < f.size.y / 2) return true; } return false; }
    }
}
