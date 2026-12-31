using UnityEngine;

namespace MonsterSuit
{
    /// <summary>What is wrong with Mr. Hush. Everything he does although nobody told him to.</summary>
    public enum Odd : byte { None, Still, Tilt, Listen, Sideways, Tiny, Drag, Freeze, Watch, Costume, Stage, Lamp, Sew }

    /// <summary>
    /// How often Mr. Hush behaves strangely, and for how long. This is the only place for it: open Resources/HushHabits in Unity, change a number and press Play.
    /// Normal patrol is what players should see most of the time. The same behaviour never comes twice in a row, whatever the numbers say.
    /// </summary>
    [CreateAssetMenu(menuName = "Monster Suit/Hush habits")]
    public partial class HushHabits : ScriptableObject
    {
        [Header("How often at all")]
        [Tooltip("Every few seconds of his patrol, and whenever he stops: the chance that something strange follows. 0 never, 1 always.")] [Range(0, 1)] public float chance = 0.7f;
        [Tooltip("Seconds of normal patrol after each strange moment: at least this many ...")] public float restMin = 14f;
        [Tooltip("... and at most this many.")] public float restMax = 34f;
        [Tooltip("Seconds without anything strange after a chase.")] public float restAfterChase = 20f;

        [Header("Which one. A behaviour with 10 comes twice as often as one with 5, and 0 switches it off.")]
        [Range(0, 40)] public float still = 9f; [Range(0, 40)] public float tilt = 9f;
        [Range(0, 40)] public float sideways = 8f, tinySteps = 8f, dragFoot = 10f, freeze = 9f;
        [Range(0, 40)] public float watch = 28f;
        [Range(0, 40)] public float costume = 8f, stage = 6f, lamp = 7f, sew = 7f;

        [Header("Hearing: his head turns first, then his body")]
        [Tooltip("Chance that he does it when a sound calls him away from his patrol. Otherwise he walks there at once.")] [Range(0, 1)] public float listen = 0.75f;
        [Tooltip("Not again for this many seconds.")] public float listenAgain = 12f;

        [Header("Seconds: shortest and longest")]
        public Vector2 stillFor = new Vector2(4f, 8f); public Vector2 tiltFor = new Vector2(5f, 8f); public Vector2 freezeFor = new Vector2(1.6f, 3.8f);
        public Vector2 watchFor = new Vector2(8f, 15f); public Vector2 ritualFor = new Vector2(9f, 14f);

        [Header("Watching from afar")]
        [Tooltip("Meters between him and the one he watches.")] public Vector2 watchFrom = new Vector2(9f, 19f);
        [Tooltip("Closer than this he does not play any more.")] public float tooClose = 5.5f;
        [Tooltip("After he slipped out of sight: the chance that he is somewhere else next.")] [Range(0, 1)] public float elsewhere = 0.6f;
        [Tooltip("He never appears closer to anybody than this.")] public float elsewhereFrom = 14f;

        [Header("The check")]
        [Tooltip("How much quicker a suit that he sees makes him doubtful than in version 0.6.")] public float doubtQuick = 2.5f;
        [Tooltip("Meters between you and him while he bends to your mask.")] public float measureAt = 1.05f;
        [Tooltip("Degrees his back bends, and meters his knees go down.")] public float bendDown = 62f, kneesDown = 0.34f;
        [Tooltip("Meters between you and him when he walks around you.")] public float aroundAt = 1.15f;
        [Tooltip("Meters he walks away before he looks back once.")] public float backFar = 2.5f;
        [Tooltip("How often he may hear you in one check, and how much longer he looks each time, in seconds.")] public int shushes = 2; public float shushLonger = 1f;
        [Tooltip("After this many checks you may bow to him, as the empty suits do. Then he leaves you alone for so many seconds.")] public int bowAfter = 2; public float bowRest = 60f;

        [Header("How he comes and goes")]
        [Tooltip("He never starts to hang between the suits closer to anybody than this.")] public float hangFrom = 13f;
        [Tooltip("Seconds he hangs there if nobody comes past.")] public float hangFor = 24f;
        [Tooltip("In his first two visits he only takes you if you run into him: closer than this, in meters.")] public float intoHim = 2.5f;

        [Header("Lamps")]
        [Tooltip("Lamps closer than this sink to so much of their light. In a hunt they go out behind him for so many seconds.")] public float sinkFar = 6f, sinkTo = 0.3f, lampsGone = 9f;

        [Header("The hunt")]
        [Tooltip("Meters per second when he walks after you, early and late in the night.")] public Vector2 stalkPace = new Vector2(2.85f, 3.2f);
        [Tooltip("Seconds he keeps walking after you although he does not see you.")] public float stalkOn = 7f;

        [Header("Lockers")]
        [Tooltip("The chance that he opens a locker after he lost somebody, and that it is yours if you are in one close by.")] [Range(0, 1)] public float lockerChance = 0.5f, lockerRight = 0.5f;
        [Tooltip("At most so often in one night, and only this close to where he lost you, in meters.")] public int lockersNight = 2; public float lockerNear = 6f;
        [Tooltip("Seconds between his nose at the door and the door opening.")] public float lockerWarn = 3.2f;

        public float Weight(Odd o) => o switch { Odd.Still => still, Odd.Tilt => tilt, Odd.Sideways => sideways, Odd.Tiny => tinySteps, Odd.Drag => dragFoot, Odd.Freeze => freeze, Odd.Watch => watch, Odd.Costume => costume, Odd.Stage => stage, Odd.Lamp => lamp, Odd.Sew => sew, _ => 0f };
        [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup] static HushHabits now;
        public static HushHabits Now { get { if (now == null) now = Resources.Load<HushHabits>("HushHabits"); if (now == null) now = CreateInstance<HushHabits>(); return now; } }
    }
}
