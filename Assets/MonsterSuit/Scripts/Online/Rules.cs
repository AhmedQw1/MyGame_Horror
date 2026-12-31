using UnityEngine;

namespace MonsterSuit
{
    /// <summary>How hard the night is. The host picks it in the room.</summary>
    public enum Level : byte { Calm, Normal, Hard }

    /// <summary>
    /// Everything that depends on how many people work tonight and on how hard they want it. Every number that used to say "alone or not" is here,
    /// with one value each for one, two, three and four players. Maps, orders and monsters ask here and never count players themselves.
    /// </summary>
    public readonly struct Rules
    {
        public readonly int players; public readonly Level level;
        public Rules(int players, Level level) { this.players = Mathf.Clamp(players, 1, 4); this.level = level; }

        /// <summary>One value for each size of the crew.</summary>
        public float By(float one, float two, float three, float four) => players == 1 ? one : players == 2 ? two : players == 3 ? three : four;
        public int By(int one, int two, int three, int four) => players == 1 ? one : players == 2 ? two : players == 3 ? three : four;
        float Hard(float calm, float normal, float hard) => level == Level.Calm ? calm : level == Level.Hard ? hard : normal;

        // ---------- the night ----------

        /// <summary>Seconds from midnight to six.</summary>
        public float Night => By(2000f, 1850f, 1750f, 1700f) * Hard(1.25f, 1f, 0.9f);
        /// <summary>Orders before the last one, the power included.</summary>
        public int Orders => level == Level.Calm ? 3 : level == Level.Hard ? 5 : 4;
        /// <summary>How often you can tear yourself off a hook. The last one ends your night.</summary>
        public int Stitches => level == Level.Calm ? 4 : level == Level.Hard ? 2 : 3;
        /// <summary>Seconds he needs to understand who opened the door in front of him.</summary>
        public float Startle => Hard(2.4f, 1.8f, 1.1f);
        /// <summary>Seconds of air in the suit.</summary>
        public float Air => Hard(80f, 65f, 55f);

        // ---------- the empty suits ----------

        /// <summary>How many get up when the power comes back, and with every order after that.</summary>
        public int WorkersFirst => By(3, 3, 4, 4) + (level == Level.Hard ? 1 : level == Level.Calm ? -1 : 0);
        public int WorkersMore => By(1, 1, 2, 2);
        public float ScreamAgain(float pressure) => Mathf.Lerp(34f, 20f, pressure) * Hard(1.4f, 1f, 0.8f);

        // ---------- the monster ----------

        /// <summary>From 0 to 1: how much of what the monster can do it uses by now.</summary>
        public float Pressure(int ordersDone, bool escape) => Mathf.Clamp01(((ordersDone - By(1.4f, 1f, 0.6f, 0.6f)) / 3.4f + (escape ? 0.25f : 0f)) * Hard(0.65f, 1f, 1.15f) + Hard(0f, 0f, 0.15f));
        /// <summary>How long it stays, and how long it stays away.</summary>
        public float Visit(float pressure) => Mathf.Lerp(By(40f, 42f, 44f, 45f), By(65f, 68f, 72f, 75f), pressure) * Hard(0.8f, 1f, 1.1f);
        public float Rest(float pressure) => Mathf.Lerp(By(95f, 90f, 85f, 80f), By(65f, 63f, 61f, 60f), pressure) * Hard(1.35f, 1f, 0.85f);
        /// <summary>How soon a scream brings it back, and how long nothing does after it took someone.</summary>
        public float Alarm => By(11f, 8f, 6f, 6f); public float Mercy => By(48f, 32f, 22f, 20f) * Hard(1.3f, 1f, 0.8f);
        /// <summary>How long it looks at a suit before it believes you.</summary>
        public float LookFor(float pressure) => Random.Range(Mathf.Lerp(Hard(3f, 4f, 5f), Hard(3.6f, 5f, 6.2f), pressure), Mathf.Lerp(Hard(4.2f, 5.6f, 6.6f), Hard(5f, 7f, 8f), pressure));
        /// <summary>How fast it is, and how fast it notices, compared to normal.</summary>
        public float Pace => Hard(0.92f, 1f, 1.05f); public float Eyes => Hard(0.75f, 1f, 1.25f);

        /// <summary>Easy always helps, Hard never does. On Normal everybody decides that in the settings.</summary>
        public static bool Helps(Level l, bool wanted) => l == Level.Calm || l == Level.Normal && wanted;
        /// <summary>Whether you get hints tonight: tips the second time as well, reminders, and a mark when the crew is lost. The goal, the work order, the map and the first warning of each kind are there on every level.</summary>
        public static bool Help => Helps(Crew.Me != null ? Crew.Me.State.level : Level.Normal, Options.Now.help);
        public static string Name(Level l) => l == Level.Calm ? "Easy" : l == Level.Hard ? "Hard" : "Normal";
        public static string About(Level l) => l == Level.Calm ? "Best for a first night. Three jobs, more time, four stitches. He notices you later, and hints help you." : l == Level.Hard ? "For crews who know the factory. Five jobs, less time, two stitches. He notices you sooner. Goals, but no hints." : "The way it is meant to be. Four jobs, three stitches. Hints are on. You can switch them off in the settings.";
    }
}
