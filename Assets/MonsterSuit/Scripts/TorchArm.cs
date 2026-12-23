using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The flashlight on a body that others see, and that throws your own shadow. The right arm leaves the recorded movement and holds
    /// the light in front of the chest, no matter if the body stands, walks, crouches or runs. With both hands full it hangs on the chest.
    /// </summary>
    [RequireComponent(typeof(Puppet))]
    public class TorchArm : MonoBehaviour
    {
        /// <summary>How thick the hand is. 1 is a work glove, the paws of a suit are bigger.</summary>
        public float hand = 1f;
        [System.NonSerialized] public bool lit, free = true; [System.NonSerialized] public float pitch, yaw;
        public Vector3 Tip { get; private set; } public Quaternion Aim { get; private set; } = Quaternion.identity;

        Transform upper, fore, wrist, mid, chest; readonly List<(Transform t, Quaternion rest, bool thumb, int joint)> fingers = new List<(Transform, Quaternion, bool, int)>();
        Quaternion upperRest, foreRest, wristRest, chestRest; Vector3 upperDir, foreDir, fingerDir, palm, chestAt; float a, b, weight, aimed; bool ready;

        /// <summary>Has to run while the body still stands with its arms out, before the first movement.</summary>
        public void Learn(Animator body)
        {
            if (!body.isHuman) return; upper = body.GetBoneTransform(HumanBodyBones.RightUpperArm); fore = body.GetBoneTransform(HumanBodyBones.RightLowerArm); wrist = body.GetBoneTransform(HumanBodyBones.RightHand); mid = body.GetBoneTransform(HumanBodyBones.RightMiddleProximal); chest = body.GetBoneTransform(HumanBodyBones.UpperChest) ?? body.GetBoneTransform(HumanBodyBones.Chest) ?? body.GetBoneTransform(HumanBodyBones.Spine);
            var into = Quaternion.Inverse(transform.rotation); a = Vector3.Distance(upper.position, fore.position); b = Vector3.Distance(fore.position, wrist.position); upperRest = into * upper.rotation; foreRest = into * fore.rotation; wristRest = into * wrist.rotation; upperDir = into * (fore.position - upper.position).normalized; foreDir = into * (wrist.position - fore.position).normalized;
            Transform index = body.GetBoneTransform(HumanBodyBones.RightIndexProximal), little = body.GetBoneTransform(HumanBodyBones.RightLittleProximal); fingerDir = mid != null ? into * (mid.position - wrist.position).normalized : foreDir; palm = index != null && little != null ? Vector3.Cross(fingerDir, into * (index.position - little.position)).normalized : Vector3.down;
            for (var f = HumanBodyBones.RightThumbProximal; f <= HumanBodyBones.RightLittleDistal; f++) { var t = body.GetBoneTransform(f); if (t != null) fingers.Add((t, t.localRotation, f <= HumanBodyBones.RightThumbDistal, (f - HumanBodyBones.RightThumbProximal) % 3)); }
            chestRest = into * chest.rotation; chestAt = Quaternion.Inverse(chest.rotation) * (transform.TransformPoint(-0.085f, 1.3f, 0.2f) - chest.position); ready = true;
        }

        /// <summary>After the movement has been put on the body.</summary>
        public void Hold(float dt)
        {
            if (!ready) return; weight = Mathf.MoveTowards(weight, lit && free ? 1f : 0f, dt * 5f); aimed = Mathf.Lerp(aimed, pitch, 1f - Mathf.Exp(-12f * dt)); var q = transform.rotation;
            if (!lit && weight <= 0) return;
            // Hanging on the strap of the overalls
            var strapAim = chest.rotation * Quaternion.Inverse(chestRest); var strap = chest.position + chest.rotation * chestAt; if (weight <= 0) { Aim = strapAim; Tip = strap; return; }
            Aim = q * Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(Mathf.Clamp(aimed, -60f, 55f), 0, 0); float w = weight * weight * (3 - 2 * weight);
            // The place moves with the shoulder, so the light swings with every step.
            var point = Aim * new Vector3(-0.2f, -0.56f, 0.7f).normalized; var inside = Aim * new Vector3(-1f, 0.2f, 0f).normalized;
            var to = q * new Vector3(0.015f, -0.2f, 0.06f) + Aim * new Vector3(0, 0, 0.3f * Mathf.Min(1.15f, (a + b) / 0.5f)); float d = Mathf.Clamp(to.magnitude, 0.12f, (a + b) * 0.985f); to = to.normalized; float bend = Mathf.Acos(Mathf.Clamp((a * a + d * d - b * b) / (2 * a * d), -1f, 1f)) * Mathf.Rad2Deg; var up = Quaternion.AngleAxis(bend, Vector3.Cross(to, q * new Vector3(0.55f, -1f, -0.35f)).normalized) * to; var low = (to * d - up * a).normalized;
            var u = Quaternion.FromToRotation(q * upperDir, up) * q * upperRest; var f = Quaternion.FromToRotation(q * foreDir, low) * q * foreRest; var h = Quaternion.LookRotation(point, inside) * Quaternion.Inverse(Quaternion.LookRotation(fingerDir, palm)) * wristRest;
            var u0 = upper.rotation; var f0 = fore.rotation; var h0 = wrist.rotation; upper.rotation = Quaternion.Slerp(u0, u, w); fore.rotation = Quaternion.Slerp(f0, f, w); wrist.rotation = Quaternion.Slerp(h0, h, w);
            var across = wrist.rotation * Quaternion.Inverse(wristRest) * Vector3.Cross(palm, fingerDir); foreach (var (t, rest, thumb, joint) in fingers) { var was = t.localRotation; t.localRotation = rest; t.rotation = Quaternion.AngleAxis(thumb ? (joint == 0 ? 20f : 42f) : (joint == 0 ? 56f : 70f) / Mathf.Max(1f, hand), -across) * t.rotation; t.localRotation = Quaternion.Slerp(was, t.localRotation, w); }
            var grip = mid != null ? (wrist.position + mid.position) * 0.5f : wrist.position + wrist.rotation * Quaternion.Inverse(wristRest) * fingerDir * 0.08f; Tip = grip + wrist.rotation * Quaternion.Inverse(wristRest) * palm * 0.034f * hand; if (hand > 1f) Tip += Aim * new Vector3(0.02f, 0.045f, 0.1f);
        }
    }
}
