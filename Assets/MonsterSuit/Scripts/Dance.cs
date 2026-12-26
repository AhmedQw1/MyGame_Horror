using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Makes a body dance on top of whatever movement it plays. An empty suit has only one idea of dancing, but it means it.</summary>
    [DefaultExecutionOrder(120)]
    public class Dance : MonoBehaviour
    {
        /// <summary>0 not at all, 1 with everything it has.</summary>
        [System.NonSerialized] public float power; [System.NonSerialized] public int style; [System.NonSerialized] public float beat = 2.1f, shift;
        /// <summary>Stops in the middle of a step and stays like that.</summary>
        [System.NonSerialized] public bool still; Transform spine, chest, head, left, right, leftLow, rightLow, hips; Animator body; float now, t; Vector3 rest;

        void Awake() { body = GetComponent<Animator>(); Transform B(HumanBodyBones b) => body.isHuman ? body.GetBoneTransform(b) : null; spine = B(HumanBodyBones.Spine); chest = B(HumanBodyBones.Chest); head = B(HumanBodyBones.Head); left = B(HumanBodyBones.LeftUpperArm); right = B(HumanBodyBones.RightUpperArm); leftLow = B(HumanBodyBones.LeftLowerArm); rightLow = B(HumanBodyBones.RightLowerArm); hips = B(HumanBodyBones.Hips); }
        /// <summary>The same step on every computer: the time of the night counts the beat.</summary>
        void LateUpdate()
        {
            if (!still) { now = Mathf.MoveTowards(now, power, Time.deltaTime * 3f); var g = GameDirector.Instance; t = (g != null && g.IsSpawned ? (float)(g.Now % 1000.0) : Time.time) * beat * Mathf.PI + shift; } if (now <= 0.001f || spine == null || left == null) return; var f = transform.forward; var r = transform.right; float s = Mathf.Sin(t), c = Mathf.Cos(t), half = Mathf.Sin(t * 0.5f);
            void Turn(Transform b, float deg, Vector3 axis) { if (b != null) b.rotation = Quaternion.AngleAxis(deg * now, axis) * b.rotation; }
            if (hips != null) hips.position += (Vector3.down * (0.05f + 0.05f * Mathf.Abs(s)) + r * 0.07f * half) * now * transform.lossyScale.y;
            switch (style % 3)
            {
                case 0: Turn(spine, 26f * half, Vector3.up); Turn(head, -18f * half, Vector3.up); Turn(left, -46f - 28f * s, f); Turn(right, 46f - 28f * s, f); Turn(leftLow, -70f, r); Turn(rightLow, -70f, r); break; // the twist
                case 1: Turn(spine, 9f * half, f); Turn(head, 12f * half, f); Turn(left, -138f + 24f * s, f); Turn(right, 138f + 24f * s, f); break; // both arms up
                default: Turn(spine, 12f * half, f); Turn(head, 14f * s, r); Turn(left, -20f, f); Turn(right, 20f, f); Turn(left, -55f * Mathf.Max(0, half), r); Turn(right, -55f * Mathf.Max(0, -half), r); Turn(leftLow, -60f * Mathf.Max(0, half), r); Turn(rightLow, -60f * Mathf.Max(0, -half), r); break; // one arm after the other
            }
        }
    }
}
