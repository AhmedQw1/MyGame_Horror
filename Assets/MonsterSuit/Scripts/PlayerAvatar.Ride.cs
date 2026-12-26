using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The part of a player that sits in the car: free head, a body that leans, and the pedals for whoever has the wheel.</summary>
    public partial class PlayerAvatar
    {
        /// <summary>Where the head looks, compared to the seat, and how far the body leans. In steps of three degrees and of a hundredth.</summary>
        readonly NetworkVariable<sbyte> rideYaw = new NetworkVariable<sbyte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner), leanX = new NetworkVariable<sbyte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner), leanY = new NetworkVariable<sbyte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        /// <summary>The seat you are in, or -1.</summary>
        public int Seat => Van.Instance != null ? Van.Instance.SeatOf(this) : -1;
        /// <summary>How far the worse hand is from its place on the steering wheel. For the tests.</summary>
        public float HandGap => pose != null ? pose.Gap : 0;
        public bool Riding => sat >= 0;
        /// <summary>What the driver does with wheel and pedals.</summary>
        public Vector2 Pedals { get; private set; }
        public bool Asked { get; private set; } public bool Skipping { get; private set; }
        int sat = -1; SeatPose pose; float look, turnedBy; Vector2 leanNow; Vector3 headSize = Vector3.one; LightShadows torchShadow;

        public void Jolt(float hard) => jolt = Mathf.Max(jolt, hard);

        /// <summary>True while the car decides where you are, so nothing else of the player runs.</summary>
        bool Ride(float dt)
        {
            int seat = State.Value == Fate.Free || State.Value == Fate.Safe ? Seat : -1; if (seat != sat) { int was = sat; sat = seat; if (was >= 0 && seat < 0) Leave(was); else if (was < 0) Enter(); ShowBody(); } if (seat < 0) { Asked = Skipping = false; return false; }
            bool safe = State.Value == Fate.Safe;
            var van = Van.Instance; var at = van.seats[seat]; var c = default(Controls); if (IsOwner) { if (Cam == null) Cam = Camera.main; c = Read(); Asked = c.use; Skipping = c.order; }
            if (IsOwner && !safe)
            {
                look = Mathf.Clamp(look + c.look.x, -138f, 138f); pitch = Mathf.Clamp(pitch - c.look.y, -62f, 66f); bool drives = seat == Van.Driver; Pedals = drives ? new Vector2(c.move.x, c.move.y) : Vector2.zero; var want = drives ? new Vector2(Mathf.Clamp(van.Pull.x * 0.02f, -0.2f, 0.2f), Mathf.Clamp(van.Pull.y * 0.02f, -0.1f, 0.25f)) : new Vector2(c.move.x, c.crouch ? 1.5f : c.move.y * (c.move.y < 0 ? 0.35f : 1f)); want += Vector2.ClampMagnitude(van.Pull * 0.022f, 0.35f) * (drives ? 0 : 1); leanNow = Vector2.Lerp(leanNow, want, 1f - Mathf.Exp(-6f * dt));
                sbyte y = (sbyte)Mathf.RoundToInt(look / 3f), lx = (sbyte)Mathf.RoundToInt(leanNow.x * 50), ly = (sbyte)Mathf.RoundToInt(leanNow.y * 50); if (rideYaw.Value != y) rideYaw.Value = y; if (Mathf.Abs(leanX.Value - lx) > 1) leanX.Value = lx; if (Mathf.Abs(leanY.Value - ly) > 1) leanY.Value = ly; sbyte p = (sbyte)Mathf.RoundToInt(pitch); if (Mathf.Abs(p - Pitch.Value) > 3) Pitch.Value = p; if (c.light) { Torch.Value = !Torch.Value; Sfx.Here("click", 0.7f); }
                if (drives && c.use && van.Mode.Value == Gear.Drive && van.Running) HornRpc();
            }
            else if (!IsOwner) { look = Mathf.Lerp(look, rideYaw.Value * 3f, 1f - Mathf.Exp(-12f * dt)); leanNow = Vector2.Lerp(leanNow, new Vector2(leanX.Value, leanY.Value) / 50f, 1f - Mathf.Exp(-9f * dt)); }
            // You are part of the car now. The feet are below the seat, so that whoever measures from your feet is still right.
            transform.SetPositionAndRotation(at.position - at.up * 0.95f, at.rotation * Quaternion.Euler(0, look, 0)); person.transform.SetPositionAndRotation(at.position - at.up * 0.95f, at.rotation); lastPos = lastServerPos = transform.position; ServerSpeed = 0; graceUntil = Time.time + 2f; if (IsServer) SafeUntil = Mathf.Max(SafeUntil, Time.time + 0.5f);
            if (puppet.Holding != "idle-subtle") puppet.Hold("idle-subtle"); puppet.neck = 78f; puppet.watch = IsOwner ? null : person.transform.position + at.up * 1.6f + transform.rotation * Quaternion.Euler(Pitch.Value, 0, 0) * Vector3.forward * 4f; var arm = puppet.Arm; float yawArm = Mathf.Clamp(look, -75f, 75f); if (arm != null) { arm.lit = Torch.Value; arm.free = true; arm.pitch = Mathf.Clamp(IsOwner ? pitch : Pitch.Value, -40f, 40f); arm.yaw = yawArm; }
            pose.on = true; pose.seat = at; pose.drives = seat == Van.Driver; pose.column = van.column; pose.turn = van.SteerAngle; pose.gas = van.Braking ? 0 : 1; pose.lean = leanNow; pose.twist = Mathf.Clamp(look * 0.35f, -40f, 40f); pose.reach = seat < 2 ? 0.6f : 0.5f; pose.floor = -0.34f; InHand = null; Target = null;
            torch.enabled = Torch.Value; if (torch.enabled) TorchLight(dt); if (IsOwner) { if (safe) { torch.enabled = false; Watch(c, dt); } else Eyes(at, dt); } if (IsServer && dt > 0) ServerUpdate(dt); Sfx.Fade(breath, 0);
            if (IsOwner && !safe && c.use && van.Mode.Value == Gear.Parked && (Arrival.Instance == null || Arrival.Instance.Over) && !(GameDirector.Instance.last is ExitOrder { Started: true }) && Time.time > satAt + 0.6f) OutRpc(); return true;
        }

        /// <summary>Everything from the neck up is folded away while you look out of it. Folding only the head would leave a long thin neck in front of your eyes.</summary>
        Transform throat;

        /// <summary>How far the flashlight reaches from the seat: to the wall of the car or a friend, or out through a window.</summary>
        float CabinReach(float outside)
        {
            var van = Van.Instance; if (sat < 0 || van == null) return outside; Vector3 p = van.transform.InverseTransformPoint(torchPivot.position), d = van.transform.InverseTransformDirection(torchPivot.forward); float Side(float at, float way, float low, float high) => way > 0.001f ? (high - at) / way : way < -0.001f ? (low - at) / way : 99f;
            float x = Side(p.x, d.x, -0.95f, 0.95f), y = Side(p.y, d.y, 0.66f, 1.95f), z = Side(p.z, d.z, -2.1f, 1.9f), t = Mathf.Max(0.05f, Mathf.Min(x, Mathf.Min(y, z))); float high = p.y + d.y * t; float far = high > 1.36f && high < 1.86f ? outside : t;
            for (int i = 0; i < 4; i++) { var q = van.At(i); if (q == null || q == this) continue; var c = van.transform.InverseTransformPoint(van.seats[i].position) + Vector3.up * 0.5f - p; float along = Vector3.Dot(c, d); if (along > 0 && (c - d * along).magnitude < 0.34f) far = Mathf.Min(far, along); } return far;
        }

        void Enter()
        {
            if (throat == null) { var a = puppets[3].Head != null ? puppets[3].Head.GetComponentInParent<Animator>() : null; throat = a != null && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Neck) : null; if (throat == null) throat = puppets[3].Head; if (throat != null) headSize = throat.localScale; }
            satAt = Time.time; if (pose == null) pose = person.GetComponent<SeatPose>(); look = 0; pitch = 9; leanNow = Vector2.zero; body.enabled = false; Target = null; OrderUp = false; HandSway = default; if (!IsOwner) return; if (Dressing.Value) Dressing.Value = false; if (Busy.Value) Busy.Value = false; if (Crouched.Value) Crouched.Value = false;
            torchShadow = torch.shadows; torch.shadows = LightShadows.None;
        }
        float satAt;
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void OutRpc() => Van.Instance.ServerEmpty(this);

        /// <summary>From the seat you see your own arms and legs. Only the head has to go, you are looking out of it.</summary>
        void OwnBody()
        {
            foreach (var r in person.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.renderingLayerMask = Map.Outdoors; } foreach (var r in torchModel.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.renderingLayerMask = Map.Outdoors; }
        }

        void Leave(int seat)
        {
            pose.on = false; puppet.Release(); puppet.neck = 65f; puppet.watch = null; var arm = puppet.Arm; if (arm != null) arm.yaw = 0; person.transform.localPosition = Vector3.zero; person.transform.localRotation = Quaternion.identity; Pedals = default; if (!IsOwner) return;
            if (throat != null) throat.localScale = headSize; pose.back = Vector3.zero; torch.shadows = torchShadow; tilt = 0; if (State.Value != Fate.Free) return; var way = Van.Instance != null ? Van.Instance.exits[seat] : null; if (way == null) return; var to = way.position; to.y = 0.05f; Teleport(to, way.eulerAngles.y); body.enabled = State.Value == Fate.Free;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void HornRpc() { if (Time.time < hornAt || Van.Instance == null || Van.Instance.At(Van.Driver) != this) return; hornAt = Time.time + 0.5f; Van.Instance.HornRpc(); GameDirector.Instance.ServerNoise(transform.position, 60f); } float hornAt;

        /// <summary>The view from the seat. The film camera takes over when there is one.</summary>
        void Eyes(Transform at, float dt)
        {
            var o = Options.Now; if (Cam == null) return; jolt = Mathf.MoveTowards(jolt, 0, dt * 4f); var van = Van.Instance; Black = Mathf.MoveTowards(Black, 0, dt * 2f); var a = Arrival.Instance; if (Picture.Instance != null) { Picture.Instance.fear = Mathf.Lerp(Picture.Instance.fear, 0, dt * 2f); Picture.Instance.choke = 0; } Sfx.Fade(dread, 0); Sfx.Fade(heart, 0);
            var q = at.rotation; var up = q * Quaternion.Euler(leanNow.y * 24f - 5f, 0, -leanNow.x * 24f); turnedBy = Mathf.Lerp(turnedBy, look, 1f - Mathf.Exp(-20f * dt)); float over = Mathf.Clamp((Mathf.Abs(look) - 70f) / 70f, 0, 1) * Mathf.Sign(look); var eyeAt = at.position + q * new Vector3(leanNow.x * 0.05f, SeatPose.Up, leanNow.y * 0.05f) + up * new Vector3(over * 0.1f, 0.69f, 0.0f) + q * Quaternion.Euler(0, look, 0) * new Vector3(0, 0.02f, 0.05f);
            var turn = q * Quaternion.Euler(0, 0, -leanNow.x * 9f) * Quaternion.Euler(0, look, 0) * Quaternion.Euler(pitch + jolt * 2.4f * o.shake, 0, jolt * o.shake * Mathf.Sin(Time.time * 40f) * 1.5f); view = Mathf.Lerp(view, o.view + Mathf.Clamp(Mathf.Abs(van.Speed) - 8f, 0, 8) * 0.5f, dt * 4f);
            Vector3 fp = default; Quaternion fr = default; float fv = 0; bool film = a != null && a.Film(out fp, out fr, out fv); if (throat != null) throat.localScale = film ? headSize : Vector3.one * 0.0001f; pose.back = film ? Vector3.zero : new Vector3(0, -0.03f, -0.1f); if (film) { Cam.transform.SetPositionAndRotation(fp, fr); Cam.fieldOfView = fv; } else { Cam.transform.SetPositionAndRotation(eyeAt, turn); Cam.fieldOfView = view; }
            torchPivot.SetPositionAndRotation(eyeAt + turn * new Vector3(0.2f, -0.16f, 0.28f), Quaternion.Slerp(torchPivot.rotation, turn, 1f - Mathf.Exp(-16f * dt))); yaw = (at.rotation * Quaternion.Euler(0, look, 0)).eulerAngles.y;
        }
    }
}
