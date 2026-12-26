using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Your own arms in front of the camera. Nothing here is a recorded movement: the hands reach for a place in front of your eyes
    /// and the elbows follow, so they always fit what you hold.
    /// </summary>
    public class Hands : MonoBehaviour
    {
        public PlayerAvatar owner; public Transform rig, torch, board; public Renderer paper; public Material[] furs;

        class Arm
        {
            public Transform upper, fore, hand; public readonly List<(Transform t, Quaternion rest, bool thumb, int joint)> fingers = new List<(Transform, Quaternion, bool, int)>();
            public Quaternion upperRest, foreRest, handRest; public Vector3 upperDir, foreDir, fingerDir, palm; public float a, b, side; public Vector3 at, thumb; public Quaternion turn = Quaternion.identity; public float curl; public Vector3 Palm => turn * Vector3.up;
        }
        Arm left, right; Light spill; Renderer skin; Material bare; float shown, walk; bool wasSuit;

        void Start()
        {
            left = Build("L", -1); right = Build("R", 1); foreach (var r in rig.GetComponentsInChildren<Renderer>()) skin = r; bare = skin.sharedMaterial; spill = new GameObject("Spill").AddComponent<Light>(); spill.transform.SetParent(torch, false); spill.transform.localPosition = new Vector3(-0.05f, 0.16f, 0.05f); spill.type = LightType.Point; spill.range = 0.75f; spill.intensity = 0.018f; spill.color = new Color(1f, 0.93f, 0.82f); spill.shadows = LightShadows.None; left.at = Rest(left); right.at = Rest(right); rig.gameObject.SetActive(false); torch.gameObject.SetActive(false); board.gameObject.SetActive(false);
        }

        Transform Bone(string name) { foreach (var t in rig.GetComponentsInChildren<Transform>()) if (t.name == name) return t; return null; }
        Arm Build(string s, float side)
        {
            var a = new Arm { side = side, upper = Bone("upper_arm_" + s), fore = Bone("forearm_" + s), hand = Bone("hand_" + s) }; var into = Quaternion.Inverse(transform.rotation); a.a = Vector3.Distance(a.upper.position, a.fore.position); a.b = Vector3.Distance(a.fore.position, a.hand.position);
            a.upperRest = into * a.upper.rotation; a.foreRest = into * a.fore.rotation; a.handRest = into * a.hand.rotation; a.upperDir = into * (a.fore.position - a.upper.position).normalized; a.foreDir = into * (a.hand.position - a.fore.position).normalized;
            Transform mid = Bone("f_middle_01_" + s), index = Bone("f_index_01_" + s), little = Bone("f_pinky_01_" + s); a.fingerDir = into * (mid.position - a.hand.position).normalized; a.palm = Vector3.Cross(a.fingerDir, into * (index.position - little.position)).normalized * side;
            foreach (var n in new[] { "f_index", "f_middle", "f_ring", "f_pinky", "thumb" }) for (int j = 1; j < 4; j++) { var t = Bone(n + "_0" + j + "_" + s); if (t != null) a.fingers.Add((t, t.localRotation, n == "thumb", j)); }
            return a;
        }
        static Vector3 Rest(Arm a) => new Vector3(a.side * 0.26f, -0.62f, 0.18f);

        /// <summary>One arm to a place in front of the eyes. Fingers point along "point", the palm looks along "palm".</summary>
        void Solve(Arm a, Vector3 at, Vector3 point, Vector3 palm, float curl, float dt, float quick = 11f, Vector3 lie = default)
        {
            float k = 1f - Mathf.Exp(-quick * dt); a.at = Vector3.Lerp(a.at, at, k); a.turn = Quaternion.Slerp(a.turn, Quaternion.LookRotation(point, palm), k); a.curl = Mathf.Lerp(a.curl, curl, k); a.thumb = Vector3.Lerp(a.thumb, lie, k); var q = transform.rotation;
            var shoulder = new Vector3(a.side * 0.19f, -0.26f, -0.12f); var to = a.at - shoulder; float d = Mathf.Clamp(to.magnitude, 0.08f, (a.a + a.b) * 0.995f); to = to.normalized * d; float bend = Mathf.Acos(Mathf.Clamp((a.a * a.a + d * d - a.b * a.b) / (2 * a.a * d), -1f, 1f)); var pole = new Vector3(a.side * 0.75f, -1f, -0.15f); var axis = Vector3.Cross(to, pole).normalized; var up = Quaternion.AngleAxis(bend * Mathf.Rad2Deg, axis) * to.normalized; var elbow = shoulder + up * a.a; var end = shoulder + to; var low = (end - elbow).normalized;
            a.upper.position = transform.TransformPoint(shoulder); a.upper.rotation = q * Quaternion.FromToRotation(a.upperDir, up) * a.upperRest; a.fore.position = transform.TransformPoint(elbow); a.fore.rotation = q * Quaternion.FromToRotation(a.foreDir, low) * a.foreRest; a.hand.position = transform.TransformPoint(end);
            a.hand.rotation = q * a.turn * Quaternion.Inverse(Quaternion.LookRotation(a.fingerDir, a.palm)) * a.handRest;
            foreach (var (t, rest, thumb, joint) in a.fingers) { t.localRotation = rest; if (a.curl <= 0.01f) continue; var across = a.hand.rotation * Quaternion.Inverse(a.handRest) * Vector3.Cross(a.palm, a.fingerDir); t.rotation = Quaternion.AngleAxis(a.curl * (thumb ? 22f : joint == 1 ? 58f : 72f), -across) * t.rotation; }
            // A thumb can also lie along something, like the back of a flashlight or the edge of a board.
            if (a.thumb.sqrMagnitude > 0.02f && a.fingers.Count >= 3) { var t1 = a.fingers[a.fingers.Count - 3].t; var t3 = a.fingers[a.fingers.Count - 1].t; t1.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(t3.position - t1.position, q * a.thumb.normalized), Mathf.Clamp01(a.thumb.magnitude)) * t1.rotation; }
        }

        bool? under;
        /// <summary>Under a roof the light comes from the points of bounced light in the building, outside from the sky.</summary>
        void Air() { bool roof = Sight.Roof(transform.position); if (under == roof) return; under = roof; foreach (var r in GetComponentsInChildren<Renderer>(true)) r.lightProbeUsage = roof ? UnityEngine.Rendering.LightProbeUsage.BlendProbes : UnityEngine.Rendering.LightProbeUsage.Off; }

        void LateUpdate()
        {
            Air();
            if (owner == null || left == null) return; if (BoardView.Page != null && paper != null && paper.sharedMaterial.mainTexture != BoardView.Page) { var pm = paper.material; pm.mainTexture = BoardView.Page; pm.SetTexture("_EmissionMap", BoardView.Page); pm.SetColor("_EmissionColor", Color.white * 0.16f); } float dt = Time.deltaTime; bool suit = owner.Suit.Value; if (suit != wasSuit) { wasSuit = suit; skin.sharedMaterial = suit && furs.Length > 0 ? furs[owner.Number.Value % 3 % furs.Length] : bare; }
            var item = owner.InHand; bool light = owner.Torch.Value && !owner.Gone, dress = owner.DressPart > 0, order = owner.OrderUp && !owner.Gone && !owner.Scared, work = owner.Busy.Value && owner.Target != null, both = item != null, hang = owner.State.Value == Fate.Hook; bool any = light || dress || order || work || both || hang;
            shown = Mathf.MoveTowards(shown, any ? 1f : 0f, dt * 4f); bool on = shown > 0.01f && !owner.Scared && !owner.Riding && owner.InPlay && (owner.HiddenIn == null || owner.HiddenIn.hook); if (rig.gameObject.activeSelf != on) rig.gameObject.SetActive(on); torch.gameObject.SetActive(on && light && !both); board.gameObject.SetActive(on && (order || left.at.y > -0.5f && boardUp)); boardUp = order || boardUp && left.at.y > -0.5f;
            if (!on) { left.at = Rest(left); right.at = Rest(right); return; }
            float pace = owner.ServerSpeed > 0 ? owner.ServerSpeed : 0; walk += dt * (2f + pace * 2f); var bob = new Vector3(Mathf.Sin(walk) * 0.006f, Mathf.Abs(Mathf.Cos(walk)) * -0.008f, 0) * Mathf.Clamp01(pace) * Options.Now.bob + owner.HandSway; float breath = Mathf.Sin(Time.time * 1.5f) * 0.003f; bob.y += breath;
            // right hand
            Vector3 fw = Vector3.forward;
            if (both) Solve(right, item.inHand + new Vector3(0.2f, 0.06f, 0.02f) + bob, new Vector3(-0.35f, 0.1f, 1f), new Vector3(-1f, 0.4f, 0), 0.35f, dt);
            else if (dress) { float u = Mathf.PingPong(owner.DressPart * 2.2f, 1f); Solve(right, new Vector3(0.07f, Mathf.Lerp(-0.42f, -0.12f, u), 0.3f), new Vector3(-0.8f, 0.5f, 0.2f), new Vector3(0, 0.3f, -1f), 0.75f, dt, 16f); }
            else if (work) { var aim = transform.InverseTransformPoint(owner.Target.Point); aim = Vector3.ClampMagnitude(aim, 0.56f); aim.x = Mathf.Clamp(aim.x + 0.05f, -0.05f, 0.3f); aim.y = Mathf.Clamp(aim.y, -0.3f, 0.12f); aim.z = Mathf.Max(aim.z, 0.36f); aim += new Vector3(Mathf.Sin(Time.time * 7f) * 0.018f, Mathf.Cos(Time.time * 6f) * 0.014f, Mathf.Sin(Time.time * 5f) * 0.012f); Solve(right, aim, new Vector3(-0.15f, 0.15f, 1f), Vector3.down, 0.45f, dt); }
            else if (light) Solve(right, new Vector3(0.21f, -0.205f, 0.42f) + bob, new Vector3(-0.2f, -0.56f, 0.7f), new Vector3(-1f, 0.2f, 0f), 0.97f, dt, 11f, new Vector3(-0.03f, 0.06f, 1f));
            else if (hang) Solve(right, new Vector3(0.12f, 0.24f, 0.24f) + Random.insideUnitSphere * owner.Struggle * 0.012f, Vector3.up, -fw, 0.8f, dt); else Solve(right, Rest(right), fw, Vector3.left, 0.2f, dt);
            // left hand
            if (both) Solve(left, item.inHand + new Vector3(-0.2f, 0.06f, 0.02f) + bob, new Vector3(0.35f, 0.1f, 1f), new Vector3(1f, 0.4f, 0), 0.35f, dt);
            else if (order) Solve(left, new Vector3(-0.2f, -0.175f, 0.37f) + bob, new Vector3(0.7f, 0.65f, 0.15f), new Vector3(0.25f, 0.1f, -1f), 0.02f, dt, 11f, new Vector3(0.45f, 0.6f, -0.65f));
            else if (dress) { float u = Mathf.PingPong(owner.DressPart * 2.2f, 1f); Solve(left, new Vector3(-0.1f, Mathf.Lerp(-0.45f, -0.3f, u), 0.3f), new Vector3(0.8f, 0.4f, 0.2f), new Vector3(0, 0.3f, -1f), 0.7f, dt, 16f); }
            else if (hang) Solve(left, new Vector3(-0.1f, 0.26f, 0.22f) + Random.insideUnitSphere * owner.Struggle * 0.012f, Vector3.up, -fw, 0.8f, dt); else Solve(left, Rest(left), fw, Vector3.right, 0.2f, dt);
            if (light) { PlaceTorch(); torch.rotation = transform.rotation * Quaternion.Euler(-owner.HandSway.y * 120f, owner.HandSway.x * 120f, 0); }
            if (boardUp) PlaceBoard(BoardAt, BoardTurn);
        }
        static readonly Vector3 BoardAt = new Vector3(0.165f, 0.115f, -0.054f), BoardTurn = new Vector3(8f, 176f, 1.5f);
        public void PlaceTorch() { var grip = (right.hand.position + right.fingers[3].t.position) * 0.5f; torch.SetPositionAndRotation(grip + transform.rotation * right.Palm * 0.032f, transform.rotation); }
        public void PlaceBoard(Vector3 at, Vector3 turn) { board.SetPositionAndRotation(left.hand.position + transform.TransformVector(at), transform.rotation * Quaternion.Euler(turn)); }
        bool boardUp;
        /// <summary>Dye on your own hands, or none.</summary>
        public void Stain(Color? c) { if (skin == null) return; if (!c.HasValue) { skin.SetPropertyBlock(null); return; } var b = new MaterialPropertyBlock(); b.SetColor("_BaseColor", c.Value * 1.9f); skin.SetPropertyBlock(b); }
    }
}
