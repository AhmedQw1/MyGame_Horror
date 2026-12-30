using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace MonsterSuit
{
    /// <summary>
    /// Plays recorded body movements on a character. It looks at how the character moves and picks standing, walking or running itself,
    /// so it needs no messages over the network. Other scripts can hold a pose or play a single action.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public partial class Puppet : MonoBehaviour
    {
        public ClipBook book;
        public string idle = "idle-subtle", walk = "walk", run = "jog", crouchIdle = "crouch-idle", crouchWalk = "crouch-walk", back = "walk-backwards";
        /// <summary>How fast the walk and run clips cover ground, in meters per second.</summary>
        public float walkPace = 1.45f, runPace = 3.6f, crouchPace = 1.1f, runFrom = 3.4f;

        [System.NonSerialized] public bool crouch;
        /// <summary>Freeze everything, for things that only pretend to be dolls.</summary>
        [System.NonSerialized] public float time = 1f;
        /// <summary>The head turns to this point as far as a neck allows. Farther, if it is not quite human.</summary>
        [System.NonSerialized] public Vector3? watch;
        public float neck = 65f;
        /// <summary>From 0 to 1: a deep bow, on top of whatever the body does.</summary>
        [System.NonSerialized] public float bend; float bendNow; Transform waist, ribs;
        /// <summary>For the scare: the whole face points here, rolled to the side by "roll", no matter what the body does.</summary>
        [System.NonSerialized] public Vector3? stare; [System.NonSerialized] public float roll;
        /// <summary>0 is a mouth that is sewn shut, 1 is torn wide open. Only for bodies that have such a mouth.</summary>
        [System.NonSerialized] public float mouth; SkinnedMeshRenderer jaw; int jawShape = -1; float mouthNow = -1f; Quaternion faceRest = Quaternion.identity;

        class Slot { public AnimationClipPlayable play; public float weight, length; public bool loop; public int input; }
        readonly Dictionary<string, Slot> slots = new Dictionary<string, Slot>();
        PlayableGraph graph; AnimationMixerPlayable mix; Animator body; Transform head;
        string hold, act, now; float actUntil, holdSpeed = 1f, actSpeed = 1f, fade = 6f, speed; Vector3 last; Quaternion look = Quaternion.identity; float lookWeight;
        public Animator Body => body;
        public Transform Head => head;
        public TorchArm Arm { get; private set; }
        public SeatPose Sit { get; private set; }
        public Apron Leather { get; private set; }
        public float Speed => speed;

        void Awake()
        {
            body = GetComponent<Animator>(); body.applyRootMotion = false; body.cullingMode = AnimatorCullingMode.CullUpdateTransforms; head = body.isHuman ? body.GetBoneTransform(HumanBodyBones.Head) : null;
            if (head != null) faceRest = Quaternion.Inverse(transform.rotation) * head.rotation; foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true)) { int n = r.sharedMesh != null ? r.sharedMesh.GetBlendShapeIndex("Scream") : -1; if (n >= 0) { jaw = r; jawShape = n; } }
            Arm = GetComponent<TorchArm>(); if (Arm != null) Arm.Learn(body); Sit = GetComponent<SeatPose>(); if (Sit != null) Sit.Learn(body); if (!NoApron) Leather = Apron.Find(body); if (GetComponentInParent<Hush>() != null) LearnStrange();
            graph = PlayableGraph.Create(name); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual); mix = AnimationMixerPlayable.Create(graph, 0); AnimationPlayableOutput.Create(graph, "Body", body).SetSourcePlayable(mix); graph.Play();
        }
        /// <summary>For the tests: how it looked before.</summary>
        public static bool NoApron;
        void OnDestroy() { if (graph.IsValid()) graph.Destroy(); if (Leather != null) Leather.Drop(); }
        void OnEnable() { last = transform.position; now = null; }

        Slot Get(string name)
        {
            if (slots.TryGetValue(name, out var s)) return s;
            var clip = book != null ? book.Get(name) : null; if (clip == null) { Debug.LogWarning("No movement called " + name); return slots[name] = null; }
            s = new Slot { play = AnimationClipPlayable.Create(graph, clip), length = clip.length, loop = clip.isLooping, input = mix.GetInputCount() }; s.play.SetApplyFootIK(true);
            mix.SetInputCount(s.input + 1); graph.Connect(s.play, 0, mix, s.input); mix.SetInputWeight(s.input, 0); return slots[name] = s;
        }

        /// <summary>Stays in this movement until Release.</summary>
        public void Hold(string clip, float pace = 1f, float fadePerSecond = 5f) { hold = clip; holdSpeed = pace; fade = fadePerSecond; }
        public void Release() { hold = null; fade = 5f; }
        public string Holding => hold;
        /// <summary>Plays a movement once on top of whatever else happens.</summary>
        public void Act(string clip, float pace = 1f, float seconds = 0f, float fadePerSecond = 8f)
        {
            var s = Get(clip); if (s == null) return; act = clip; actSpeed = pace; s.play.SetTime(0); fade = fadePerSecond; actUntil = Time.time + (seconds > 0 ? seconds : s.length / Mathf.Max(0.01f, pace) - 0.12f);
        }
        public void Stop() { act = null; actUntil = 0; }

        void LateUpdate()
        {
            float dt = Time.deltaTime * time; var step = transform.position - last; step.y = 0; last = transform.position; float moved = step.magnitude; if (moved > 1.5f) moved = 0;
            if (frozen) dt = 0; else if (Time.deltaTime > 0) speed = Mathf.Lerp(speed, moved / Time.deltaTime, 1f - Mathf.Exp(-10f * Time.deltaTime));
            if (!frozen) {
            if (act != null && Time.time > actUntil) { act = null; fade = 6f; }
            string want; float pace = 1f; bool moving = speed > 0.18f;
            if (act != null) { want = act; pace = actSpeed; }
            else if (hold != null) { want = hold; pace = holdSpeed; }
            else if (crouch) { want = moving ? crouchWalk : crouchIdle; pace = moving ? speed / crouchPace : 1f; }
            else if (!moving || gait != Gait.None) want = idle;
            else if (speed > runFrom) { want = run; pace = speed / runPace; }
            else { bool backwards = Vector3.Dot(step.normalized, transform.forward) < -0.5f; want = backwards ? back : walk; pace = feet != null ? Paced(want, walkPace) : speed / walkPace; }
            if (want != now) { if (Get(want) == null) want = idle; now = want; }
            foreach (var p in slots)
            {
                var s = p.Value; if (s == null) continue; bool mine = p.Key == now; s.weight = Mathf.MoveTowards(s.weight, mine ? 1f : 0f, fade * Time.deltaTime); mix.SetInputWeight(s.input, s.weight);
                if (mine) s.play.SetSpeed(Mathf.Clamp(pace, 0.05f, 2.6f)); if (s.weight <= 0 && !mine) s.play.SetSpeed(0);
                if (!s.loop && s.play.GetTime() > s.length) s.play.SetTime(s.length);
            }
            }
            graph.Evaluate(dt);
            if (Sit != null) Sit.Hold(); Bend(Time.deltaTime); StrangeBody(Time.deltaTime); Watch(); StrangeHead(Time.deltaTime); StrangeHands(Time.deltaTime); if (Arm != null) Arm.Hold(Time.deltaTime);
            if (stare.HasValue && head != null) head.rotation = Quaternion.LookRotation(stare.Value - head.position - Vector3.up * 0.11f) * Quaternion.Euler(0, 0, roll) * faceRest;
            if (jaw != null && !Mathf.Approximately(mouthNow, mouth)) { mouthNow = mouth; jaw.SetBlendShapeWeight(jawShape, mouth * 100f); }
            if (Leather != null) Leather.Follow(dt);
        }
        void Bend(float dt)
        {
            if (bend <= 0 && bendNow <= 0 || !body.isHuman) return; bendNow = Mathf.MoveTowards(bendNow, bend, dt * 2.4f); if (waist == null) { waist = body.GetBoneTransform(HumanBodyBones.Spine); ribs = body.GetBoneTransform(HumanBodyBones.Chest); }
            float deep = bendNow * bendNow * (3f - 2f * bendNow) * 62f; foreach (var b in new[] { waist, ribs }) if (b != null) b.rotation = Quaternion.AngleAxis(ribs != null ? deep * 0.5f : deep, transform.right) * b.rotation;
        }
        /// <summary>For the tests: how far the body is bent, from 0 to 1.</summary>
        public float Bent => bendNow;
        /// <summary>The middle of the face, between eyes and mouth.</summary>
        public Vector3 Face => head == null ? transform.position + Vector3.up * 1.6f : head.position + head.rotation * Quaternion.Inverse(faceRest) * new Vector3(0, 0.1f, 0.12f);

        void Watch()
        {
            if (head == null) return;
            lookWeight = Mathf.MoveTowards(lookWeight, watch.HasValue ? 1f : 0f, Time.deltaTime * 2.2f); if (lookWeight <= 0) return;
            if (watch.HasValue)
            {
                var to = watch.Value - head.position; var flat = Quaternion.Inverse(transform.rotation) * to; float yaw = Mathf.Clamp(Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, -neck, neck), pitch = Mathf.Clamp(-Mathf.Atan2(flat.y, new Vector2(flat.x, flat.z).magnitude) * Mathf.Rad2Deg, -neckUp, 55);
                look = Quaternion.Slerp(look, Quaternion.Euler(pitch, yaw, 0), 1f - Mathf.Exp(-headRate * Time.deltaTime));
            }
            head.rotation = Quaternion.Slerp(Quaternion.identity, transform.rotation * look * Quaternion.Inverse(transform.rotation), lookWeight) * head.rotation;
        }
    }
}
