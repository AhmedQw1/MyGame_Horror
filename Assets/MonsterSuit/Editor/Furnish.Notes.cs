using UnityEngine;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>What people wrote before they were gone: complaints, notes to each other, name tags.</summary>
    public static partial class Furnish
    {
        static void Notes()
        {
            using var track_ = Track("note");
            void Note(string name, float x, float y, float z, float yaw, float w = 0.36f, float h = 0.36f, float tilt = 0)
            {
                var q = Quaternion.Euler(0, yaw, tilt); var p = V(x, y, z) + q * Vector3.forward * 0.0035f; Beam("paper", p, V(w, h, 0.006f), q, 0); Face(Mat(name), p + q * Vector3.forward * 0.0042f, q * Vector3.left * w, q * Vector3.up * h, p + q * Vector3.forward, 0, true); Ball("hazard red", p + q * V(0, h * 0.44f, 0.008f), V(0.022f, 0.022f, 0.014f), 8, 6, null, q, false, 0);
            }
            Note("Note_Gerald", -21.85f, 1.7f, -7.35f, 90, 0.36f, 0.36f, 3); Note("Note_Count", -20.8f, 1.65f, 2.85f, 180, 0.38f, 0.38f, -2); Note("Note_Schedule", -15.7f, 1.8f, 2.85f, 180, 0.46f, 0.46f, 1); Note("Note_Laugh", -12.15f, 1.65f, 22.6f, 270, 0.38f, 0.38f, -3);
            Note("Note_Refund", -16.6f, 5.7f, -0.15f, 180, 0.38f, 0.38f, 2); Note("Note_Rabbit", -16.05f, 5.62f, -0.15f, 180, 0.38f, 0.38f, -3); Note("Note_Bear", -15.5f, 5.72f, -0.15f, 180, 0.38f, 0.38f, 1); Note("Note_Cast", 21.85f, 1.7f, 38.7f, 270, 0.4f, 0.4f, 2);
            int k = 0; foreach (var n in new[] { "Tag_Gerald", "Tag_Trainee", "Tag_Someone", "Tag_Merry" }) { Note(n, 2.15f, 1.52f - (k % 2) * 0.2f, 20.55f + k * 0.27f, 90, 0.24f, 0.135f, (k * 5) % 7 - 3); k++; }
            Sign("Sign_Things", 3.9f, 1.25f, 28.45f, 90, 0.62f, 0.62f);
        }
    }
}
