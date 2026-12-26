using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Merry on the loudspeakers. He means well, he knows your name, and nothing he says helps. When Mr. Hush is close he stops in the middle of a word.
    /// So you listen for the voice, and the silence is what frightens you.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Intercom : NetworkBehaviour
    {
        public static Intercom Me { get; private set; }
        const float Close = 13f; float tick, next, until, cutAt = -1, baitAt, topicTill; string topic, about; readonly List<int> used = new List<int>();
        static GameDirector G => GameDirector.Instance;
        void OnEnable() => Me = this; void OnDisable() { if (Me == this) Me = null; }

        // {a} somebody, {b} somebody else, {t} the time, {r} a room
        static readonly string[] calm =
        {
            "Good evening, night shift. The weather today is indoors.",
            "Reminder. Screaming is free, but it comes out of your lunch break.",
            "If you hear footsteps behind you, congratulations. You have a colleague.",
            "{a}, you dropped something. No, not there. Never mind. It has legs.",
            "Lockers are for lunch. Please do not be lunch.",
            "Safety first. Safety second. Third place goes to {a}.",
            "Would the owner of the small left shoe please stop crying.",
            "We are looking for a volunteer. Thank you, {a}.",
            "The canteen is open. It has been open since 1961. Do not look inside.",
            "This building has four exits. I am not telling you which.",
            "If you feel watched, that is the audience. They love you.",
            "The employee of the month asked for a bigger suit. Again.",
            "Running keeps you young. One of you will stay very young.",
            "If you hear breathing in the suit, that is you. If it is not you, take the suit off.",
            "Please return all heads. We counted. We have one too many.",
            "It is {t}. Time flies when you cannot leave.",
            "A customer writes, my child will not take it off. We are very proud.",
            "Please do not feed the audience.",
            "Somebody pressed a button. I felt that.",
            "Lost and found has found something. It would like to be lost again.",
            "Remember the three golden rules. One, smile. Three, never skip a rule.",
            "There is soap in the washroom. There is also somebody in the soap.",
            "{a}, your mother called. She sounded tall.",
            "The laundry floor is wet. So is the ceiling. We do not ask.",
            "If you meet yourself in the corridor, be polite. He was here first.",
            "Good news. The screaming in the dock has stopped. Bad news. The dock.",
            "I can see all of you. One of you I can see twice.",
            "The vending machine in the foyer has a new flavor. It is called maybe.",
            "Tonight's special offer. Take two arms, pay for one.",
            "I have new eyes. Who is that behind {a}?",
            "Whoever is in {r}, that was not me who touched you.",
            "Smile, {a}! No. Wider. No. Stop.",
        };
        static readonly string[] many = { "{a} and {b}, please report to each other.", "Wonderful work, {a}. I mean {b}. {a} was also there.", "One of you is doing all the work. It is not {a}.", "{a}, somebody said you are the weakest. It was {b}. I would never tell you that.", "Group hug in {r}. Bring {a}." };
        static readonly string[] alone = { "{a}, you and your friend are doing so well tonight. Oh. You came alone?", "It is only the two of us, {a}. And him. And them.", "Your whole team is doing great, {a}. All one of you." };
        static readonly string[] done = { "An order is done! {a} did it. Or somebody with the same shoes.", "Another one finished. At this speed you will be home by 1974.", "Lovely work. The customer cried.", "Well done, {a}! Your pay is on its way. It is walking. Slowly." };
        static readonly string[] caught = { "{a} has found a permanent position. We are so proud.", "{a} is hanging around in the fitting room. Typical.", "{a} was just measured. It fits." };
        static readonly string[] fell = { "Somebody fell over. I laughed. It was {a}.", "The floor would like {a} to stop hugging it.", "{a} has found the floor again. Where would we be without {a}." };
        static readonly string[] head = { "Who is that tall stranger? Oh. It is only {a} with a head on.", "That head suits you, {a}. Keep it. Keep it. Keep it." };

        /// <summary>Server: something happened that he will mention when it is quiet again.</summary>
        public void ServerTopic(string what, PlayerAvatar who = null) { if (!IsServer || !IsSpawned) return; topic = what; about = who != null ? who.Called : null; topicTill = Time.time + (what == "caught" ? 120f : 45f); }
        /// <summary>Server: he says exactly this, at once.</summary>
        public void ServerSay(string text) { if (!IsServer || !IsSpawned) return; until = Time.time + 2f + text.Length * 0.085f; next = until + Random.Range(45f, 90f); cutAt = -1; SayRpc(text); }
        public bool Talking => Time.time < until;

        /// <summary>How far the nearest player is from whatever walks around in here.</summary>
        static float Danger() { float near = 99f; foreach (var m in Monster.All) if (m.IsSpawned && !m.Away) foreach (var p in PlayerAvatar.Players) if (!p.Gone) near = Mathf.Min(near, Map.Far(p.transform.position, m.transform.position)); return near; }
        /// <summary>Nobody is hunted and he is far away. Jokes only happen now.</summary>
        public static bool Quiet(float far = 16f) { if (G == null || !G.Power.Value || G.State.Value != Phase.Night) return false; foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && m.Angry) return false; foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Rail || p.Inspected.Value) return false; return Danger() > far; }

        void Update()
        {
            if (!IsSpawned || !IsServer || G == null || !G.IsSpawned || Time.time < tick) return; tick = Time.time + 0.2f; if (!G.Power.Value || G.State.Value != Phase.Night && G.State.Value != Phase.Escape) return; if (next <= 0) next = Time.time + Random.Range(35f, 60f);
            float near = Danger(); if (Talking) { if (near < Close || cutAt > 0 && Time.time > cutAt) { CutRpc(); until = 0; cutAt = -1; next = Time.time + Random.Range(40f, 80f); } return; } if (Show.Busy) return;
            // He comes closer. Merry begins a sentence that he will not finish.
            if (near > Close && near < 25f && Time.time > baitAt) { baitAt = Time.time + Random.Range(70f, 120f); if (Random.value < 0.75f) { Say(calm); cutAt = Time.time + Random.Range(1.5f, 2.6f); return; } } if (!Quiet(22f)) return;
            if (topic != null && Time.time > topicTill) topic = null; if (topic != null && Time.time > until + 6f) { var list = topic == "done" ? done : topic == "caught" ? caught : topic == "fell" ? fell : head; topic = null; Say(list, about); return; }
            if (Time.time < next) return; next = Time.time + Random.Range(75f, 150f); Say(PlayerAvatar.Players.Count > 1 ? Random.value < 0.35f ? many : calm : Random.value < 0.12f ? alone : calm);
        }

        void Say(string[] list, string who = null)
        {
            int k = Random.Range(0, list.Length); if (list == calm) { for (int i = 0; i < 20 && used.Contains(k); i++) k = Random.Range(0, list.Length); used.Add(k); if (used.Count > 22) used.RemoveAt(0); }
            var here = PlayerAvatar.Players.FindAll(p => p.State.Value != Fate.Out); if (here.Count == 0) return; string a = who ?? here[Random.Range(0, here.Count)].Called, b = a; for (int i = 0; i < 20 && b == a; i++) b = here[Random.Range(0, here.Count)].Called; var room = Map.rooms[Random.Range(0, Mathf.Min(12, Map.rooms.Length))];
            string s = list[k].Replace("{a}", a).Replace("{b}", b).Replace("{t}", BoardView.Clock(G)).Replace("{r}", Place(room.name)); float gap = next; ServerSay(s); next = Mathf.Max(gap, until + 30f);
        }
        /// <summary>What a room is called in the middle of a sentence.</summary>
        public static string Place(string room) => names.TryGetValue(room ?? "", out var n) ? n : "a place with no name"; static readonly Dictionary<string, string> names = new Dictionary<string, string> { { "Hall", "the sewing hall" }, { "Break", "the break room" }, { "Clock", "the time clock corridor" }, { "Wash", "the washroom" }, { "Store", "the figure store" }, { "Fitting", "the fitting room" }, { "Dye", "the dye works" }, { "Boiler", "the boiler room" }, { "Pattern", "the pattern room" }, { "Dock", "the loading dock" }, { "Office", "his office" }, { "Records", "the records" }, { "Theater", "the theater" }, { "Stage", "the stage" }, { "Backstage", "the backstage" }, { "Foyer", "the foyer" }, { "Heads", "the heads department" }, { "Laundry", "the laundry" }, { "Cloak", "the cloakroom" } };

        [Rpc(SendTo.Everyone)] void SayRpc(string text) => Speech.Everywhere(Speech.Merry, text);
        [Rpc(SendTo.Everyone)] void CutRpc() => Speech.Silence();
    }
}
