using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// How a body sits in the car. Nothing is recorded: the hips go onto the seat, the feet onto the floor, and the hands onto the wheel or the knees,
    /// so everybody leans, ducks and steers with the car and not on top of it.
    /// </summary>
    [RequireComponent(typeof(Puppet))]
    public class SeatPose : MonoBehaviour
    {
        [System.NonSerialized] public bool on, drives; [System.NonSerialized] public Transform seat, column; [System.NonSerialized] public Vector2 lean; [System.NonSerialized] public Vector3 back; [System.NonSerialized] public float twist, turn, gas, floor = -0.34f, rim = 0.214f, reach = 0.56f;
        /// <summary>The hips above the seat.</summary>
        public const float Up = 0.11f;
        /// <summary>How far the steering wheel turns for each degree of the front wheels. The hands go the whole way with it.</summary>
        public const float Wheel = 2.6f;
        /// <summary>How far the worse of the two hands is from where it should hold, in meters. For the tests.</summary>
        public float Gap { get; private set; }

        internal class Limb
        {
            public Transform top, low, end; public Quaternion topRest, lowRest, endRest; public Vector3 topDir, lowDir; public float a, b;
            public Limb(Animator body, HumanBodyBones t, HumanBodyBones l, HumanBodyBones e, Quaternion into) { top = body.GetBoneTransform(t); low = body.GetBoneTransform(l); end = body.GetBoneTransform(e); a = Vector3.Distance(top.position, low.position); b = Vector3.Distance(low.position, end.position); topRest = into * top.rotation; lowRest = into * low.rotation; endRest = into * end.rotation; topDir = into * (low.position - top.position).normalized; lowDir = into * (end.position - low.position).normalized; }
            /// <summary>Puts the end of the limb at a place. The middle joint bends toward the pole.</summary>
            public void Reach(Vector3 to, Vector3 pole, Quaternion q)
            {
                var d3 = to - top.position; float d = Mathf.Clamp(d3.magnitude, 0.1f, (a + b) * 0.992f); var dir = d3.normalized; float bend = Mathf.Acos(Mathf.Clamp((a * a + d * d - b * b) / (2 * a * d), -1f, 1f)) * Mathf.Rad2Deg; var up = Quaternion.AngleAxis(bend, Vector3.Cross(dir, pole).normalized) * dir; var down = (dir * d - up * a).normalized;
                top.rotation = Quaternion.FromToRotation(q * topDir, up) * q * topRest; low.rotation = Quaternion.FromToRotation(q * lowDir, down) * q * lowRest;
            }
        }
        class Hand { public Limb arm; public Vector3 point, palm; public float side; public readonly List<(Transform t, Quaternion rest, bool thumb, int joint)> fingers = new List<(Transform, Quaternion, bool, int)>(); }
        Limb[] legs; Hand[] hands; Transform hips, spine, chest; Quaternion hipsRest; bool ready; Quaternion spineIn, chestIn, spineOut, chestOut;

        /// <summary>Has to run while the body still stands with its arms out, before the first movement.</summary>
        public void Learn(Animator body)
        {
            if (!body.isHuman) return; var into = Quaternion.Inverse(transform.rotation); hips = body.GetBoneTransform(HumanBodyBones.Hips); spine = body.GetBoneTransform(HumanBodyBones.Spine); chest = body.GetBoneTransform(HumanBodyBones.Chest); hipsRest = into * hips.rotation;
            legs = new[] { new Limb(body, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, into), new Limb(body, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, into) }; hands = new Hand[2];
            for (int i = 0; i < 2; i++)
            {
                bool left = i == 0; var h = hands[i] = new Hand { side = left ? -1 : 1, arm = left ? new Limb(body, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, into) : new Limb(body, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, into) }; var first = left ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal;
                Transform mid = body.GetBoneTransform(first + 6), index = body.GetBoneTransform(first + 3), little = body.GetBoneTransform(first + 12); h.point = mid != null ? into * (mid.position - h.arm.end.position).normalized : h.arm.lowDir; h.palm = index != null && little != null ? Vector3.Cross(h.point, into * (index.position - little.position)).normalized * h.side : Vector3.down; for (int f = 0; f < 15; f++) { var t = body.GetBoneTransform(first + f); if (t != null) h.fingers.Add((t, t.localRotation, f < 3, f % 3)); }
            }
            ready = true;
        }

        /// <summary>Where the wrist belongs when this hand holds the wheel. In a sharp turn the hands let the rim slide through, so the arms never cross.</summary>
        Vector3 Grip(Hand h, out Vector3 point, out Vector3 palm)
        {
            float with = turn * Wheel, a = (h.side * 66f + 52f * (float)System.Math.Tanh(with / 52f)) * Mathf.Deg2Rad; var r = column.rotation * new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); var ax = column.rotation * Vector3.up;
            point = (-ax * 0.75f + Vector3.Cross(ax, r) * -h.side * 0.5f - r * 0.1f).normalized; palm = (-r + ax * -0.15f).normalized; return column.position + r * (rim + 0.036f) - point * 0.082f;
        }

        /// <summary>Runs right after the recorded movement has been put on the body. The head and the flashlight come later.</summary>
        public void Hold()
        {
            if (!on || !ready || seat == null) return; // Nobody moves a body that no camera sees. Then the turns from the frame before are still in the back, and must not be added again.
            if (spine.localRotation == spineOut) spine.localRotation = spineIn; else spineIn = spine.localRotation; if (chest.localRotation == chestOut) chest.localRotation = chestIn; else chestIn = chest.localRotation;
            var s = seat.rotation; var q = s * Quaternion.Euler(lean.y * 24f - 5f, 0, -lean.x * 24f); hips.position = seat.position + s * (new Vector3(lean.x * 0.05f, Up, lean.y * 0.05f) + back); hips.rotation = q * hipsRest; spine.rotation = Quaternion.AngleAxis(twist * 0.5f, q * Vector3.up) * spine.rotation; chest.rotation = Quaternion.AngleAxis(twist * 0.5f, q * Vector3.up) * chest.rotation;
            for (int i = 0; i < 2; i++) { float side = i == 0 ? -1 : 1; bool pedal = drives && i == 1; var foot = seat.position + s * new Vector3(side * (drives ? 0.17f : 0.13f), floor + 0.1f + (pedal ? 0.03f : 0), reach + (pedal ? 0.06f : i * 0.05f)); legs[i].Reach(foot, s * new Vector3(side * (drives ? 0.7f : 0.28f), 1f, 0.3f), s); legs[i].end.rotation = s * Quaternion.Euler(pedal ? -24f + gas * 16f : -4f, side * 9f, 0) * legs[i].endRest; }
            Gap = 0; if (drives && column != null)
            {
                // Arms that are too short for the wheel ended in the air in front of it. So the driver leans in as far as the farther hand needs.
                for (int step = 0; step < 6; step++)
                {
                    float need = 0; foreach (var h in hands) { need = Mathf.Max(need, Vector3.Distance(h.arm.top.position, Grip(h, out _, out _)) - (h.arm.a + h.arm.b) * 0.97f); }
                    if (need < 0.004f) break; float high = Mathf.Max(0.25f, Vector3.Dot(hands[0].arm.top.position - spine.position, q * Vector3.up)); spine.rotation = Quaternion.AngleAxis(Mathf.Min(16f, need * 1.3f / high * Mathf.Rad2Deg), q * Vector3.right) * spine.rotation;
                }
            }
            spineOut = spine.localRotation; chestOut = chest.localRotation;
            foreach (var h in hands)
            {
                Vector3 at, point, palm; float curl;
                if (drives && column != null) { at = Grip(h, out point, out palm); curl = 1f; }
                else { var knee = legs[h.side < 0 ? 0 : 1].low.position; var hip = legs[h.side < 0 ? 0 : 1].top.position; var along = (knee - hip).normalized; var up = s * Vector3.up; at = Vector3.Lerp(hip, knee, 0.56f) + up * 0.105f + s * new Vector3(h.side * 0.015f, 0, 0); point = (along * 0.94f - up * 0.12f - s * Vector3.right * h.side * 0.22f).normalized; palm = -up; curl = 0.22f; }
                h.arm.Reach(at, s * new Vector3(h.side * 0.85f, -0.9f, -0.35f), q); if (drives && column != null) Gap = Mathf.Max(Gap, Vector3.Distance(h.arm.end.position, at)); h.arm.end.rotation = Quaternion.LookRotation(point, palm) * Quaternion.Inverse(Quaternion.LookRotation(h.point, h.palm)) * h.arm.endRest; var across = h.arm.end.rotation * Quaternion.Inverse(h.arm.endRest) * Vector3.Cross(h.palm, h.point);
                foreach (var (t, rest, thumb, joint) in h.fingers) { t.localRotation = rest; t.rotation = Quaternion.AngleAxis((thumb ? (joint == 0 ? 16f : 34f) : joint == 0 ? 52f : 62f) * curl, -across) * t.rotation; }
            }
        }
    }
}
