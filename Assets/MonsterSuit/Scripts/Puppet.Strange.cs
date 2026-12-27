using System;
using UnityEngine;
using UnityEngine.Playables;

namespace MonsterSuit
{
    /// <summary>
    /// Movements nobody recorded, for something that only copies a person. While a gait is on, the feet belong to the floor: a foot stands where it stands until it is lifted,
    /// no matter how the body moves above it. So nothing slides, and a step is heard in the very moment the foot comes down.
    /// </summary>
    public partial class Puppet
    {
        /// <summary>How the feet work. None leaves them to the recorded movements.</summary>
        public enum Gait : byte { None, Stand, Side, Tiny, Drag, Back }
        [NonSerialized] public Gait gait;
        /// <summary>The body stays exactly as it is, in the middle of a step if need be.</summary>
        [NonSerialized] public bool frozen;
        /// <summary>Degrees the head leans to the side, degrees the back leans forward, meters the hips go down.</summary>
        [NonSerialized] public float tilt, bow, squat;
        /// <summary>How quickly the head follows what it watches, and how far it can look up.</summary>
        [NonSerialized] public float headRate = 7f, neckUp = 45f;
        /// <summary>Where the wrists go, or null for the recorded arms. The fingers point along "fingers", the palms face "palms".</summary>
        [NonSerialized] public Vector3? left, right; [NonSerialized] public Vector3 leftFingers, leftPalm, rightFingers, rightPalm;
        /// <summary>A foot comes down: where, and whether it was pulled over the floor instead of lifted. Pulled feet call when they start.</summary>
        public event Action<Vector3, bool> Trod;
        /// <summary>For the tests: how far a standing foot moved in this frame, in meters.</summary>
        public float Slip { get; private set; }
        public float GaitWeight { get; private set; }

        class Foot { public SeatPose.Limb leg; public float side, ankle, wide, out_, go = -1f, span, lift; public Vector3 plant, from, was; public float yaw, fromYaw; public bool pulled, stood; }
        class Arm_ { public SeatPose.Limb arm; public Vector3 point, palm; public float side, w; public Vector3 at, fingers, face; }
        Foot[] feet; Arm_[] arms; Transform hips, spine, chest, neckBone; int lastFoot; Vector3 gaitAt, gaitVel; float drop, sway, tiltNow, bowNow, squatNow; AnimatorCullingMode culling; static readonly RaycastHit[] floorHits = new RaycastHit[1];

        /// <summary>Has to run while the body still stands with its arms out, before the first movement.</summary>
        public void LearnStrange()
        {
            if (feet != null || !body.isHuman) return; var into = Quaternion.Inverse(transform.rotation); hips = body.GetBoneTransform(HumanBodyBones.Hips); spine = body.GetBoneTransform(HumanBodyBones.Spine); chest = body.GetBoneTransform(HumanBodyBones.Chest); neckBone = body.GetBoneTransform(HumanBodyBones.Neck); culling = body.cullingMode; feet = new Foot[2]; arms = new Arm_[2];
            for (int i = 0; i < 2; i++)
            {
                bool l = i == 0; var f = feet[i] = new Foot { side = l ? -1 : 1, leg = l ? new SeatPose.Limb(body, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, into) : new SeatPose.Limb(body, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, into) }; var at = into * (f.leg.end.position - transform.position); f.ankle = at.y; f.wide = Mathf.Clamp(Mathf.Abs(at.x), 0.09f, 0.17f);
                var a = arms[i] = new Arm_ { side = f.side, arm = l ? new SeatPose.Limb(body, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, into) : new SeatPose.Limb(body, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, into) }; var first = l ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal;
                Transform mid = body.GetBoneTransform(first + 6), index = body.GetBoneTransform(first + 3), little = body.GetBoneTransform(first + 12); a.point = mid != null ? into * (mid.position - a.arm.end.position).normalized : a.arm.lowDir; a.palm = index != null && little != null ? Vector3.Cross(a.point, into * (index.position - little.position)).normalized * a.side : Vector3.down;
            }
        }

        /// <summary>Everything back to normal. What still has to fade away fades by itself.</summary>
        public void Plain() { gait = Gait.None; frozen = false; tilt = bow = squat = 0; headRate = 7f; neckUp = 45f; left = right = null; time = 1f; }

        float Floor(Vector3 at) => Physics.RaycastNonAlloc(at + Vector3.up * 0.5f, Vector3.down, floorHits, 1.1f, 1, QueryTriggerInteraction.Ignore) > 0 ? floorHits[0].point.y : transform.position.y;
        static float Smooth(float u) => u * u * (3f - 2f * u);
        static float Stride(Gait g) => g == Gait.Side ? 0.36f : g == Gait.Tiny ? 0.15f : g == Gait.Drag ? 0.56f : 0.34f;

        /// <summary>After the recorded movement is on the body, before the head looks anywhere.</summary>
        void StrangeBody(float dt)
        {
            if (feet == null) return; float want = gait != Gait.None ? 1f : 0f; if (GaitWeight <= 0 && want > 0) { gaitAt = transform.position; gaitVel = Vector3.zero; drop = 0; foreach (var f in feet) { f.go = -1; f.stood = false; var p = f.leg.end.position; f.plant = new Vector3(p.x, Floor(p), p.z); f.yaw = transform.eulerAngles.y; } }
            GaitWeight = Mathf.MoveTowards(GaitWeight, want, dt * (want > 0 ? 7f : 5f)); var mode = heard ? AnimatorCullingMode.AlwaysAnimate : culling; if (body.cullingMode != mode) { body.cullingMode = mode; return; } float calm = 1f - Mathf.Exp(-5f * dt); bowNow = Mathf.Lerp(bowNow, bow, calm * 0.6f); squatNow = Mathf.MoveTowards(Mathf.Lerp(squatNow, squat, calm * 0.5f), squat, dt * 0.02f);
            bool on = GaitWeight > 0 || Mathf.Abs(tiltNow) > 0.05f || Mathf.Abs(bowNow) > 0.05f || arms[0].w > 0 || arms[1].w > 0 || left.HasValue || right.HasValue || tilt != 0 || bow != 0; if (!on) { Slip = 0; Stretch(dt); return; }
            if (GaitWeight > 0) Legs(dt); else Stretch(dt);
            if (Mathf.Abs(bowNow) > 0.05f) { var side = transform.right; foreach (var b in new[] { spine, chest }) if (b != null) b.rotation = Quaternion.AngleAxis(bowNow * 0.5f, side) * b.rotation; }
        }

        /// <summary>His body moves even when no camera sees it, because his steps are heard from where his feet really come down.</summary>
        [NonSerialized] public bool heard;

        // ---------- the recorded walks, without sliding ----------

        readonly System.Collections.Generic.Dictionary<string, float> real = new System.Collections.Generic.Dictionary<string, float>();
        /// <summary>How fast a clip really covers ground at normal speed, in meters per second, measured on this body: what a foot does while it is on the floor.</summary>
        public float Real(string name, float guess)
        {
            if (real.TryGetValue(name, out var known)) return known; var s = Get(name); if (s == null) return real[name] = guess; var weights = new float[mix.GetInputCount()]; for (int i = 0; i < weights.Length; i++) { weights[i] = mix.GetInputWeight(i); mix.SetInputWeight(i, i == s.input ? 1f : 0f); } double at = s.play.GetTime(); const int n = 48; var spots = new Vector3[2, n]; var low = new[] { 9f, 9f };
            for (int i = 0; i < n; i++) { s.play.SetTime(s.length * i / n); graph.Evaluate(0); for (int f = 0; f < 2; f++) { spots[f, i] = transform.InverseTransformPoint(feet[f].leg.end.position); low[f] = Mathf.Min(low[f], spots[f, i].y); } }
            float sum = 0; int count = 0; for (int f = 0; f < 2; f++) for (int i = 0; i < n; i++) { var a = spots[f, i]; var b = spots[f, (i + 1) % n]; if (a.y > low[f] + 0.03f || b.y > low[f] + 0.03f) continue; sum += Mathf.Abs(a.z - b.z) * transform.lossyScale.z / (s.length / n); count++; }
            for (int i = 0; i < weights.Length; i++) mix.SetInputWeight(i, weights[i]); s.play.SetTime(at); return real[name] = count > 3 ? Mathf.Max(0.3f, sum / count) : guess;
        }
        float longer = 1f, wantLonger = 1f; readonly float[] footZ = new float[2]; readonly bool[] airborne = new bool[2];
        /// <summary>The clips take short steps for somebody of his size. Playing them faster looks hurried, so the steps get longer as well.</summary>
        float Paced(string clip, float guess) { float ratio = speed / Real(clip, guess), pace = Mathf.Min(ratio, Mathf.Min(1.5f, Mathf.Pow(ratio, 0.8f) * 0.78f)); pace = Mathf.Clamp(pace, 0.05f, 2.6f); wantLonger = Mathf.Clamp(ratio / pace, 0.8f, 1.9f); return pace; }
        void Stretch(float dt)
        {
            bool goes = now == walk || now == run || now == back; if (!frozen) longer = Mathf.Lerp(longer, goes && now != run ? wantLonger : 1f, 1f - Mathf.Exp(-8f * dt)); float deep = 0; for (int i = 0; i < 2; i++)
            {
                var f = feet[i]; var at = transform.InverseTransformPoint(f.leg.end.position); at.z *= longer; bool forward = at.z > footZ[i] + 1e-4f;
                // The foot swings forward, turns round and comes back: that is the moment it stands on the floor.
                if (!frozen && goes && speed > 0.4f) { if (forward && at.z > 0) airborne[i] = true; else if (airborne[i] && at.z > 0 && at.z < footZ[i]) { airborne[i] = false; Trod?.Invoke(transform.TransformPoint(new Vector3(at.x, 0, at.z)), false); } } footZ[i] = at.z; f.was = transform.TransformPoint(at); deep = Mathf.Max(deep, Vector3.Distance(f.leg.top.position, f.was) - (f.leg.a + f.leg.b) * 0.985f);
            }
            if (Mathf.Abs(longer - 1f) < 0.02f) { drop = 0; return; } drop = Mathf.Lerp(drop, Mathf.Clamp(deep, 0, 0.3f), frozen ? 0f : 1f - Mathf.Exp(-14f * dt)); hips.position += Vector3.down * drop;
            foreach (var f in feet) { var turn = f.leg.end.rotation; var knee = f.leg.low.position - (f.leg.top.position + f.leg.end.position) * 0.5f; if (knee.sqrMagnitude < 0.0004f || Vector3.Dot(knee, transform.forward) < 0) knee = transform.forward * 0.2f; knee += transform.forward * 0.1f; f.leg.Reach(f.was, knee.normalized, transform.rotation); f.leg.end.rotation = turn; }
        }

        void Legs(float dt)
        {
            var step = transform.position - gaitAt; step.y = 0; gaitAt = transform.position; if (step.magnitude > 1f) { foreach (var f in feet) { f.go = -1; f.stood = false; f.yaw = transform.eulerAngles.y; f.plant = Home(f); f.plant.y = Floor(f.plant); } step = Vector3.zero; } if (dt > 0) gaitVel = Vector3.Lerp(gaitVel, step / dt, 1f - Mathf.Exp(-9f * dt));
            float v = gaitVel.magnitude, stride = Stride(gait); bool goes = v > 0.09f; var dir = goes ? gaitVel / v : Vector3.zero; float rate = goes ? Mathf.Clamp(stride / v, 0.12f, 1.1f) : 0.6f; float yaw = transform.eulerAngles.y;
            // Which foot has to go next? Never both at once.
            if (feet[0].go < 0 && feet[1].go < 0 && dt > 0)
            {
                Foot next = null; float most = 1f; for (int i = 0; i < 2; i++) { var f = feet[i]; var off = Home(f) - f.plant; off.y = 0; float need = goes ? Mathf.Max(Vector3.Dot(off, dir) / (stride * 0.42f), off.magnitude / (stride * 0.95f)) : off.magnitude / 0.075f; need = Mathf.Max(need, Mathf.Abs(Mathf.DeltaAngle(f.yaw, yaw + f.out_)) / 17f); if (i != lastFoot) need *= 1.25f; if (need > most) { most = need; next = f; } }
                if (next != null) { lastFoot = next == feet[0] ? 0 : 1; next.go = 0; next.from = next.plant; next.fromYaw = next.yaw; next.pulled = gait == Gait.Drag && next.side > 0; next.span = next.pulled ? Mathf.Clamp(rate * 0.95f, 0.4f, 0.9f) : gait == Gait.Drag ? Mathf.Clamp(rate * 0.55f, 0.25f, 0.5f) : Mathf.Clamp(rate * (goes ? 0.7f : 0.75f), 0.11f, 0.5f); next.lift = next.pulled ? 0f : gait == Gait.Tiny ? 0.03f : gait == Gait.Drag ? 0.085f : gait == Gait.Side ? 0.06f : 0.05f; if (next.pulled) Trod?.Invoke(next.plant, true); }
            }
            Slip = 0; float deep = 0; for (int i = 0; i < 2; i++)
            {
                var f = feet[i]; f.out_ = gait == Gait.Drag && f.side > 0 ? 26f : gait == Gait.Stand && squatNow > 0.2f ? f.side * 9f : f.side * 6f; float heel = 0, up = 0; Vector3 at;
                if (f.go >= 0) { f.go += dt / f.span; float u = Mathf.Clamp01(f.go); var to = Home(f) + dir * stride * 0.5f + gaitVel * (1f - u) * f.span; float s = f.pulled ? Mathf.Clamp01(Smooth(u) + 0.035f * Mathf.Sin(u * 19f) * (1f - u)) : Smooth(u); at = Vector3.Lerp(f.from, to, s); at.y = Mathf.Lerp(f.from.y, Floor(to), s); f.yaw = Mathf.LerpAngle(f.fromYaw, yaw + f.out_, s); up = Mathf.Sin(u * Mathf.PI) * f.lift; heel = f.pulled ? 0 : Mathf.Sin(u * Mathf.PI) * (gait == Gait.Tiny ? 6f : 16f); f.plant = at; if (f.go >= 1f) { f.go = -1; f.stood = false; if (!f.pulled) Trod?.Invoke(at, false); } }
                else at = f.plant; if (gait == Gait.Drag && f.side > 0) heel = 24f; if (squatNow > 0.2f && f.side < 0) heel = 38f * Mathf.InverseLerp(0.2f, 0.5f, squatNow);
                // The dead foot rests on its toes, so the ankle is higher.
                var ankle = at + Vector3.up * (f.ankle + up + Mathf.Max(0, Mathf.Sin(heel * Mathf.Deg2Rad)) * 0.15f); deep = Mathf.Max(deep, Vector3.Distance(f.leg.top.position + Vector3.down * squatNow, ankle) - (f.leg.a + f.leg.b) * 0.985f); f.was = ankle; f.lift = f.go >= 0 ? f.lift : 0; heels[i] = heel;
            }
            drop = Mathf.Lerp(drop, Mathf.Clamp(deep, 0f, 0.35f), 1f - Mathf.Exp(-14f * dt)); if (deep > drop) drop = Mathf.Min(0.4f, deep); float lean = gait == Gait.Drag ? (feet[1].go >= 0 ? -0.055f : 0.03f) : 0; sway = Mathf.Lerp(sway, lean, 1f - Mathf.Exp(-6f * dt)); hips.position += (Vector3.down * (drop + squatNow + (gait == Gait.Drag ? 0.05f : 0.03f)) + transform.right * sway) * GaitWeight;
            if (gait == Gait.Drag) hips.rotation = Quaternion.AngleAxis(-sway * 110f, transform.forward) * hips.rotation;
            for (int i = 0; i < 2; i++)
            {
                var f = feet[i]; Quaternion t0 = f.leg.top.rotation, l0 = f.leg.low.rotation, e0 = f.leg.end.rotation; var turn = Quaternion.Euler(0, f.yaw, 0); f.leg.Reach(f.was, turn * new Vector3(f.side * (squatNow > 0.2f ? 0.22f : 0.05f), 0.15f, 1f), transform.rotation); f.leg.end.rotation = turn * Quaternion.Euler(heels[i], 0, 0) * f.leg.endRest;
                if (GaitWeight < 1f) { var e1 = f.leg.end.rotation; f.leg.top.rotation = Quaternion.Slerp(t0, f.leg.top.rotation, GaitWeight); f.leg.low.rotation = Quaternion.Slerp(l0, f.leg.low.rotation, GaitWeight); f.leg.end.rotation = Quaternion.Slerp(e0, e1, GaitWeight); }
                var p = f.leg.end.position; if (f.go < 0 && GaitWeight >= 1f) { if (f.stood) Slip = Mathf.Max(Slip, new Vector2(p.x - f.from.x, p.z - f.from.z).magnitude); f.stood = true; f.from = p; } else f.stood = false;
            }
        }
        readonly float[] heels = new float[2];
        Vector3 Home(Foot f) => transform.position + transform.rotation * new Vector3(f.side * f.wide, 0, gait == Gait.Drag && f.side > 0 ? -0.2f : squatNow > 0.2f ? f.side * 0.17f : 0f);

        /// <summary>The head leans over after it has turned to what it watches.</summary>
        void StrangeHead(float dt)
        {
            if (feet == null || head == null) return; tiltNow = Mathf.MoveTowards(tiltNow, tilt, dt * Mathf.Lerp(14f, 60f, Mathf.Abs(tilt - tiltNow) / 50f)); if (Mathf.Abs(tiltNow) < 0.05f) return; var face = head.rotation * Quaternion.Inverse(faceRest) * Vector3.forward;
            if (neckBone != null) neckBone.rotation = Quaternion.AngleAxis(-tiltNow * 0.35f, face) * neckBone.rotation; head.rotation = Quaternion.AngleAxis(-tiltNow * 0.65f, face) * head.rotation;
        }
        void StrangeHands(float dt)
        {
            if (arms == null) return; for (int i = 0; i < 2; i++)
            {
                var a = arms[i]; var to = i == 0 ? left : right; a.w = Mathf.MoveTowards(a.w, to.HasValue ? 1f : 0f, dt * 1.3f); if (to.HasValue) { bool first = a.w <= dt * 1.4f; float k = first ? 1f : 1f - Mathf.Exp(-9f * dt); a.at = Vector3.Lerp(a.at, to.Value, k); a.fingers = Vector3.Slerp(a.fingers, i == 0 ? leftFingers : rightFingers, k); a.face = Vector3.Slerp(a.face, i == 0 ? leftPalm : rightPalm, k); } if (a.w <= 0) continue;
                float w = Smooth(a.w); Quaternion t0 = a.arm.top.rotation, l0 = a.arm.low.rotation, e0 = a.arm.end.rotation; a.arm.Reach(a.at, transform.rotation * new Vector3(a.side * 0.8f, -0.9f, -0.3f), transform.rotation); a.arm.end.rotation = Quaternion.LookRotation(a.fingers, a.face) * Quaternion.Inverse(Quaternion.LookRotation(a.point, a.palm)) * a.arm.endRest; var e1 = a.arm.end.rotation;
                a.arm.top.rotation = Quaternion.Slerp(t0, a.arm.top.rotation, w); a.arm.low.rotation = Quaternion.Slerp(l0, a.arm.low.rotation, w); a.arm.end.rotation = Quaternion.Slerp(e0, e1, w);
            }
        }
    }
}
