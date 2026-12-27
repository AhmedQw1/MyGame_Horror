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

        public float Weight(Odd o) => o switch { Odd.Still => still, Odd.Tilt => tilt, Odd.Sideways => sideways, Odd.Tiny => tinySteps, Odd.Drag => dragFoot, Odd.Freeze => freeze, Odd.Watch => watch, Odd.Costume => costume, Odd.Stage => stage, Odd.Lamp => lamp, Odd.Sew => sew, _ => 0f };
        [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup] static HushHabits now;
        public static HushHabits Now { get { if (now == null) now = Resources.Load<HushHabits>("HushHabits"); if (now == null) now = CreateInstance<HushHabits>(); return now; } }
    }
}
