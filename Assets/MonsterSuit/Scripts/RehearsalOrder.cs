using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Dress rehearsal. The right giant head, the mark on the stage, and three poses. They only count while the spotlight is on you. A friend in the booth can hold it there, alone you wait until it comes by.</summary>
    public class RehearsalOrder : WorkOrder
    {
        public Transform mark, desk; public Light spot; public Lettering[] cue; public GameObject[] marks_;
        public readonly NetworkVariable<int> Want = new NetworkVariable<int>(), Cues = new NetworkVariable<int>(), Step = new NetworkVariable<int>();
        public readonly NetworkVariable<float> Held = new NetworkVariable<float>();
        public readonly NetworkVariable<ulong> Actor = new NetworkVariable<ulong>(ulong.MaxValue), Helper = new NetworkVariable<ulong>(ulong.MaxValue);
        Vector3 aim; float wrong, actorAt, helperAt; public override Vector3 Heart => mark.position;
        /// <summary>The pose that is wanted now, 1 to 4.</summary>
        public int Cue => Step.Value > 2 ? 0 : (Cues.Value >> (Step.Value * 2) & 3) + 1;
        static PlayerAvatar Who(ulong id) { if (id == ulong.MaxValue) return null; foreach (var p in PlayerAvatar.Players) if (p.NetworkObjectId == id) return p; return null; }

        protected override void Begin() { Want.Value = Random.Range(0, 8); int a = Random.Range(0, 4), b = (a + Random.Range(1, 4)) % 4, c = (b + Random.Range(1, 4)) % 4; Cues.Value = a | b << 2 | c << 4; Wardrobe.Instance.ServerInside(Want.Value); }

        /// <summary>Where the light points. Everybody works it out from the same clock, so it needs no messages.</summary>
        Vector3 Beam() { var p = Who(Actor.Value); if (Who(Helper.Value) != null) return p != null ? p.transform.position : mark.position; float t = (float)(G.Now % 600.0); return mark.position + new Vector3(Mathf.Sin(t * 0.55f) * 3.4f, 0, Mathf.Sin(t * 0.37f + 1f) * 0.9f); }
        /// <summary>Is this spot in the light?</summary>
        public bool Lit(Vector3 at) => Vector3.Distance(new Vector3(aim.x, at.y, aim.z), at) < 1.25f;

        void Update()
        {
            if (!IsSpawned) return; bool on = Active.Value && !Done.Value; if (spot.enabled != on) spot.enabled = on; foreach (var m in marks_) if (m.activeSelf != on) m.SetActive(on); if (!on) { foreach (var c in cue) c.Text = ""; return; }
            aim = aim == default ? Beam() : Vector3.Lerp(aim, Beam(), 1f - Mathf.Exp(-3f * Time.deltaTime)); spot.transform.rotation = Quaternion.LookRotation(aim + Vector3.up * 0.9f - spot.transform.position); foreach (var c in cue) c.Text = PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)];
            if (!IsServer) return; var h = Who(Helper.Value); if (h != null && (h.Gone || !h.Busy.Value && Time.time > helperAt + 1.5f || Vector3.Distance(h.transform.position, desk.position) > 3.5f)) Helper.Value = ulong.MaxValue; var p = Who(Actor.Value); if (p == null) { Actor.Value = ulong.MaxValue; return; }
            // The hands follow a moment after the key, online even later.
            if (p.Gone || !p.Busy.Value && Time.time > actorAt + 1.5f || p.Worn == null || p.Worn.variant != Want.Value || Vector3.Distance(p.transform.position, mark.position) > 2.2f) { Actor.Value = ulong.MaxValue; return; }
            if (!Lit(p.transform.position)) return; if (p.Pose.Value == Cue) { wrong = 0; Held.Value = Mathf.Min(1f, Held.Value + Time.deltaTime / 2.6f); }
            else { Held.Value = Mathf.Max(0, Held.Value - Time.deltaTime / 3f); if (p.Pose.Value > 0 && (wrong += Time.deltaTime) > 1.1f) { wrong = -4f; SoundRpc("boo", mark.position + Vector3.back * 7f, 0.9f); G.ServerSay("Wrong pose. The board shows: " + PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)]); G.ServerNoise(mark.position, 15f); } } if (Held.Value < 1f) return;
            Held.Value = 0; Step.Value++; SoundRpc("applause", mark.position + Vector3.back * 7f, 0.8f); G.ServerNoise(mark.position, 14f); if (Step.Value > 2) Finish();
        }
        Item Head => Wardrobe.Instance.masks[Want.Value];
        public override string Task => "Put on the right giant head, stand on the stage, and copy three poses in the spotlight.";
        /// <summary>The key for the pose that is wanted now, the player's own one.</summary>
        string PoseKey => Keys.Pad ? "the left stick " + new[] { "up", "left", "right", "down" }[Mathf.Clamp(Cue - 1, 0, 3)] : Keys.Show(Keys.Move, new[] { 1, 3, 4, 2 }[Mathf.Clamp(Cue - 1, 0, 3)]);
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use), head = Wardrobe.Names[Want.Value], pose = PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)], count = "  (" + Mathf.Min(3, Step.Value + 1) + " of 3)"; var c = Head.Carrier;
            if (c == null) { s.Do("Find the giant head of " + head + " and put it on", (me.Worn != null ? "Yours is the wrong one. " + Keys.Show(Keys.Drop) + " takes it off. " : "") + "You see little with it, and you have to crouch at doors.", "mask" + Want.Value, "looks for the head of " + head).Search(Head.transform.position, Wardrobe.Instance.inside, 13); return; }
            if (c != me) { if (Helper.Value == me.NetworkObjectId || Helper.Value == ulong.MaxValue && PlayerAvatar.Players.Count > 1) s.Do("Hold the spotlight on " + c.Called, "Hold " + use + " at the lamp in the projection room. Alone they have to wait for the light.", "lamp", "holds the spotlight").In("Booth"); else s.Guard(c, "is on the stage", "mark").In("Stage"); return; }
            if (Actor.Value == me.NetworkObjectId) { s.Do("Pose: " + pose + count, "Keep holding " + use + " and press " + PoseKey + ". It counts while the light is on you.", "mark", "poses on the stage").In("Stage"); return; }
            s.Do("Stand on the mark on the stage and hold " + use + count, "The board on the balcony shows the pose. Your walking keys are the poses.", "mark", "goes to the stage").In("Stage");
        }
        public override void Lines(List<Line> l)
        {
            var c = Head.Carrier; l.Add(new Line("Find the giant head of " + Wardrobe.Names[Want.Value] + " and put it on", c != null || Done.Value)); l.Add(new Line("Stand on the mark on the stage and hold " + Keys.Show(Keys.Use), Step.Value > 0 || Actor.Value != ulong.MaxValue)); l.Add(new Line("Copy the poses on the board while the light is on you  " + Mathf.Min(3, Step.Value) + " of 3", Done.Value)); if (!Done.Value) l.Add(new Line(PlayerAvatar.Players.Count > 1 ? "A friend can hold the light, in the projection room" : "Wait for the light. It comes by on its own", false)); 
        }
        public override void Places(List<Vector3> into) { var c = Head.Carrier; if (c == null) into.Add(Head.transform.position); else into.Add(mark.position); }
        // 0 the mark, 1 the light in the booth
        public override string JobPrompt(int id, PlayerAvatar who) => id == 1 ? "Hold the light on them" : Actor.Value == ulong.MaxValue || Actor.Value == who.NetworkObjectId ? "Pose: " + PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)] + ". Press " + PoseKey : null;
        public override string JobBlocked(int id, PlayerAvatar who) => id == 1 ? null : who.Worn == null ? "This needs the giant head of " + Wardrobe.Names[Want.Value] : who.Worn.variant != Want.Value ? "Wrong head. It has to be " + Wardrobe.Names[Want.Value] : Vector3.Distance(who.transform.position, mark.position) > 1.4f ? "Step onto the mark" : null;
        public override bool JobKeeps(int id) => true; public override float JobProgress(int id) => id == 0 ? Held.Value : Helper.Value != ulong.MaxValue ? Held.Value : 0; public override bool JobPoses(int id) => id == 0;
        public override void JobHold(int id, PlayerAvatar who, bool on) { var v = id == 0 ? Actor : Helper; if (on && v.Value == ulong.MaxValue) { v.Value = who.NetworkObjectId; if (id == 0) actorAt = Time.time; else helperAt = Time.time; } else if (!on && v.Value == who.NetworkObjectId) v.Value = ulong.MaxValue; }
        public override int NextJob(PlayerAvatar who, int rank) { var c = Head.Carrier; return c == who ? 0 : c == null ? rank > 0 ? -2 : -1 : rank < 2 && Helper.Value == ulong.MaxValue || Helper.Value == who.NetworkObjectId ? 1 : -2; }
        public override Interactable Seek(PlayerAvatar who, int rank) => rank == 0 && Head.Carrier == null ? Head : null;
        /// <summary>For the automatic test: the walking keys for the pose on the board.</summary>
        public Vector2 Keys_ => Cue switch { 1 => Vector2.up, 2 => Vector2.left, 3 => Vector2.right, 4 => Vector2.down, _ => Vector2.zero };
    }
}
