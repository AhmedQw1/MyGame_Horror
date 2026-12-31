import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const H=`using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
`;
const w=(n,b)=>fs.writeFileSync(M+'Scripts/'+n+'.cs',H+b.trim().split('\n').map(l=>l?'    '+l:l).join('\n')+'\n}\n');
fs.writeFileSync(M+'Scripts/Map.cs',`using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Small helpers for a palace with a cellar and two floors.</summary>
    public static class Map
    {
        /// <summary>Distance as sound and sight feel it: another floor counts as much farther away.</summary>
        public static float Far(Vector3 a, Vector3 b)
        {
            float up = Mathf.Abs(a.y - b.y);
            a.y = b.y = 0;
            return Vector3.Distance(a, b) + Mathf.Max(0, up - 1f) * 2.5f;
        }

        /// <summary>The floor right under a point.</summary>
        public static Vector3 Ground(Vector3 p)
        {
            float best = float.MaxValue;
            var level = GameDirector.Instance.level;
            foreach (var hit in Physics.RaycastAll(p + Vector3.up * 0.8f, Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore))
                if (hit.distance < best && hit.collider.transform.IsChildOf(level)) best = hit.distance;
            if (best < 13f) p.y += 0.8f - best;
            return p;
        }

        /// <summary>True when nothing but people stands between two points.</summary>
        public static bool Clear(Vector3 eye, Vector3 aim)
        {
            foreach (var hit in Physics.RaycastAll(eye, aim - eye, Vector3.Distance(eye, aim), ~0, QueryTriggerInteraction.Ignore))
                if (!hit.collider.GetComponentInParent<PlayerAvatar>()) return false;
            return true;
        }

        /// <summary>-1 is the cellar, 0 the ground floor, 1 upstairs.</summary>
        public static int Floor(float y) => y < -0.9f ? -1 : y > 5.5f ? 1 : 0;
    }
}
`);
w('VanKey',`/// <summary>The coat check takes the van key when the crew arrives. Someone has to get it back.</summary>
public class VanKey : Interactable
{
    public GameObject visual;
    public readonly NetworkVariable<bool> Taken = new NetworkVariable<bool>();

    void Update() { if (IsSpawned && visual.activeSelf == Taken.Value) visual.SetActive(!Taken.Value); }
    public override Vector3 Point => transform.position;
    public override string Prompt(PlayerAvatar who) => Taken.Value ? null : "Take back the van key";
    public override float HoldTime(PlayerAvatar who) => who.Role.Value == 1 ? 1.2f : 4f;
    public override void ServerUse(PlayerAvatar who) => Taken.Value = true;
}`);
w('TreatPlate',`/// <summary>Cakes for Little Moss.</summary>
public class TreatPlate : Interactable
{
    public override Vector3 Point => transform.position;
    public override string Prompt(PlayerAvatar who) => who.HasTreat.Value ? null : "Pocket a cake for Little Moss";
    public override float HoldTime(PlayerAvatar who) => who.Role.Value == 1 ? 0f : 1f;
    public override void ServerUse(PlayerAvatar who) => who.HasTreat.Value = true;
}`);
w('Crawlway',`/// <summary>A servants' passage. A person fits, a monster suit does not.</summary>
public class Crawlway : Interactable
{
    public Crawlway other;
    public Transform outside;
    AudioSource sound;

    void Awake() => sound = Synth.Source(gameObject, 8f, 0.6f);

    static string Why(PlayerAvatar who) => who.SuitNow != SuitState.Off ? "Too tight for a monster suit" : who.CarriedJar != null ? "The jar does not fit" : null;
    public override Vector3 Point => transform.position + Vector3.up * 0.6f;
    public override string Prompt(PlayerAvatar who) => Why(who) ?? "Crawl through the servants' passage";
    public override float HoldTime(PlayerAvatar who) => Why(who) != null ? Blocked : 1f;
    public override void ServerUse(PlayerAvatar who)
    {
        if (Why(who) != null) return;
        who.TeleportRpc(other.outside.position, other.outside.eulerAngles.y);
        SoundRpc();
        other.SoundRpc();
    }

    [Rpc(SendTo.Everyone)] void SoundRpc() => sound.PlayOneShot(Synth.Creak);
}`);
w('Wardrobe',`/// <summary>A place to hide. It works only if he did not see you climb in.</summary>
public class Wardrobe : Interactable
{
    public Transform inside, outside;
    public readonly NetworkVariable<bool> Used = new NetworkVariable<bool>();
    PlayerAvatar who;
    AudioSource sound;

    void Awake() => sound = Synth.Source(gameObject, 10f, 0.6f);
    public override void OnNetworkSpawn() => Used.OnValueChanged += (_, __) => sound.PlayOneShot(Synth.Creak);

    void Update()
    {
        if (!IsSpawned || !IsServer || !Used.Value) return;
        if (who != null && who.IsSpawned && !who.Caught.Value && who.Hiding.Value) return;
        if (who != null && who.IsSpawned) who.Hiding.Value = false;
        Used.Value = false;
        who = null;
    }

    public override Vector3 Point => transform.position + Vector3.up * 1.2f;
    public override string Prompt(PlayerAvatar p) => p.Hiding.Value ? "Climb out" : Used.Value ? null : p.CarriedJar != null ? "The jar glows too much to hide with" : "Hide inside";
    public override float HoldTime(PlayerAvatar p) => !p.Hiding.Value && p.CarriedJar != null ? Blocked : 0f;

    public override void ServerUse(PlayerAvatar p)
    {
        if (p == who)
        {
            p.Hiding.Value = false;
            Used.Value = false;
            who = null;
            p.TeleportRpc(outside.position, outside.eulerAngles.y);
            return;
        }
        if (Used.Value || p.Hiding.Value || p.CarriedJar != null) return;
        who = p;
        Used.Value = true;
        p.Hiding.Value = true;
        p.TeleportRpc(inside.position, inside.eulerAngles.y);
    }
}`);
w('ExitDoor',`public enum ExitKind { Front, Chute, Gate }

/// <summary>One of three ways out. Each has its own price.</summary>
public class ExitDoor : Interactable
{
    public ExitKind kind;
    public readonly NetworkVariable<bool> Forced = new NetworkVariable<bool>();

    string Why(PlayerAvatar who)
    {
        var gd = GameDirector.Instance;
        int more = GameDirector.JarsNeeded - gd.Delivered.Value;
        if (more > 0) return "Not yet. The crew needs " + more + " more jar" + (more == 1 ? "" : "s");
        if (!gd.key.Taken.Value) return "The van key is still in the cloakroom";
        if (who.CarriedJar != null) return "Leave the jar on the green mat first";
        if (kind == ExitKind.Front && who.SuitNow != SuitState.Tight) return "Knuckles will not let you out in a suit like that";
        if (kind == ExitKind.Chute && who.SuitNow != SuitState.Off) return "Take your suit off to fit in the chute";
        return null;
    }

    bool NeedsForce => kind == ExitKind.Gate && !Forced.Value;
    public override Vector3 Point => transform.position;
    public override string Prompt(PlayerAvatar who) => Why(who) ?? (NeedsForce ? "Force the rusty gate. It will be loud" : "Leave the palace");
    public override float HoldTime(PlayerAvatar who) => Why(who) != null ? Blocked : NeedsForce ? 6f : 1.5f;

    public override void ServerUse(PlayerAvatar who)
    {
        if (Why(who) != null) return;
        var gd = GameDirector.Instance;
        if (NeedsForce)
        {
            Forced.Value = true;
            gd.ServerAlarm(transform.position);
            gd.hush.ServerAlert(transform.position, 0.6f);
            return;
        }
        who.Escaped.Value = true;
        who.TeleportRpc(gd.van.position + new Vector3(who.Role.Value * 0.9f - 1.3f, 0.05f, 0), 0f);
    }
}`);
const ed=(p,rs)=>{p=M+p;let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');for(const[a,b,all]of rs){if(!s.includes(a))throw p+': '+a;s=all?s.split(a).join(b):s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Scripts/Interactable.cs',[["public const float Range = 2.3f;","public const float Range = 2.3f;\n        /// <summary>A hold time for things that show a reason instead of working.</summary>\n        public const float Blocked = 9999f;"]]);
ed('Scripts/JarCase.cs',[["TwoPlayers ? 9999f","TwoPlayers ? Blocked"]]);
ed('Scripts/Dummy.cs',[["            at.y = 0;\n","            at = Map.Ground(at);\n"]]);
ed('Scripts/Door.cs',[
["new NetworkVariable<bool>(true);","new NetworkVariable<bool>(true);\n        public readonly NetworkVariable<bool> Locked = new NetworkVariable<bool>();"],
["Open.Value ? \"Close door\" : \"Open door\";","Open.Value ? \"Close door\" : !Locked.Value ? \"Open door\" : who.Role.Value == 1 ? \"Pick the lock\" : \"Force the door\";\n        public override float HoldTime(PlayerAvatar who) => Open.Value || !Locked.Value ? 0f : who.Role.Value == 1 ? 1.5f : 5f;"],
["=> Open.Value = !Open.Value;",`
        {
            if (Locked.Value && who.Role.Value != 1) GameDirector.Instance.hush.ServerAlert(transform.position, 0.2f);
            Locked.Value = false;
            Open.Value = !Open.Value;
        }

        /// <summary>From 11:45 the house shuts itself, one door at a time.</summary>
        public void ServerLock() { Open.Value = false; Locked.Value = true; SlamRpc(); }

        [Rpc(SendTo.Everyone)] void SlamRpc() => sound.PlayOneShot(Synth.Clunk, 1f);`]]);
ed('Scripts/Jar.cs',[
["            at.y = 0.25f;\n","            at = Map.Ground(at) + Vector3.up * 0.25f;\n"],
["        public void ServerReset()","        /// <summary>Moves a loose jar to tonight's spot.</summary>\n        public void ServerPlace(Vector3 at) { home = at; rest.Value = at; }\n\n        public void ServerReset()"],
["if (IsServer) rest.Value = home;","if (IsServer) rest.Value = home; transform.position = rest.Value;"]]);
ed('Scripts/PlayerSuit.cs',[
["        void SuitSpawn()",`        /// <summary>How much the guests doubt this player. They never see the number themselves.</summary>
        public readonly NetworkVariable<float> Doubt = new NetworkVariable<float>();
        public readonly NetworkVariable<bool> Escaped = new NetworkVariable<bool>();
        public readonly NetworkVariable<bool> Hiding = new NetworkVariable<bool>();
        public readonly NetworkVariable<bool> HasTreat = new NetworkVariable<bool>();
        /// <summary>Out of play for now: in a cabinet or safe in the van.</summary>
        public bool Gone => Caught.Value || Escaped.Value;
        float seen, doubt;

        /// <summary>A guest is looking at this player. Only the most worried guest counts.</summary>
        public void Seen(float rate) => seen = Mathf.Max(seen, rate);
        public void ServerDoubt(float change) { doubt = Mathf.Clamp(doubt + change, 0f, 1.05f); Doubt.Value = doubt; }

        void ServerSuspicion(float dt)
        {
            doubt = Mathf.Clamp(doubt + (seen > 0 ? seen : -0.05f) * dt, 0f, 1.05f);
            seen = 0;
            // Sent in small steps to keep the network quiet.
            if (Mathf.Abs(doubt - Doubt.Value) > 0.02f || (doubt <= 0 && Doubt.Value > 0)) Doubt.Value = doubt;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void FallRpc() { if (!Gone && Suit.Value > 0f) Suit.Value = Mathf.Max(0.05f, Suit.Value - 0.4f); }

        [Rpc(SendTo.Everyone)] public void MumbleRpc() { feet.pitch = 1.1f; feet.PlayOneShot(Synth.Mumble, 0.8f); }

        void SuitSpawn()`],
["if (Caught.Value || Suit.Value <= 0f) return;","if (Gone || Suit.Value <= 0f) return;"],
["strain += 0.022f","strain += 0.013f"],["strain += 0.008f","strain += 0.005f"],
["void SuitOffRpc() { if (!Caught.Value)","void SuitOffRpc() { if (!Gone)"]]);
ed('Scripts/PlayerPowers.cs',[["if (Caught.Value || PowerCooldown > 0)","if (Gone || Hiding.Value || PowerCooldown > 0)"]]);
ed('Scripts/PlayerAvatar.cs',[
["                if (ServerSpeed < 0.4f) return 0f;","                if (ServerSpeed < 0.4f || Hiding.Value) return 0f;"],
["(ServerSpeed < 4.4f ? 4f : 10f)","(ServerSpeed < 4.4f ? 4.5f : 13f)"],
["                ServerSuit(dt);","                ServerSuit(dt);\n                ServerSuspicion(dt);"],
["            bool crouch = c.crouch && !Caught.Value;","            if (Hiding.Value) { c.move = Vector2.zero; c.jump = false; }\n            bool crouch = c.crouch && !Caught.Value && !Hiding.Value;"],
["-dt / 6.5f : dt / 8f","-dt / 9f : dt / 8f"],
["            if (body.isGrounded) fall = c.jump","            // Dropping from the gallery into the ballroom is quick, but it rips the suit.\n            if (body.isGrounded && fall < -9f) { FallRpc(); jolt = 1.5f; }\n            if (body.isGrounded) fall = c.jump"],
["            if (body.enabled) body.Move","            if (body.enabled && !Hiding.Value) body.Move"],
["if (c.power && !Caught.Value","if (c.power && !Gone && !Hiding.Value"],
["if (c.suitOff && !Caught.Value","if (c.suitOff && !Gone"],
["            if (Caught.Value) return;\n            float best = Range;","            if (Gone) return;\n            float best = Range;"],
["                if (it == this || !it.IsSpawned) continue;","                if (it == this || !it.IsSpawned) continue;\n                // From inside a wardrobe the only thing you can do is climb out.\n                if (Hiding.Value && !(it is Wardrobe)) continue;"],
["(to.magnitude > 0.5f && Vector3","(to.magnitude > 0.5f && !Hiding.Value && Vector3"],
["|| Caught.Value || it == this ||","|| Gone || it == this ||"],
["on && (Caught.Value ||","on && (Gone ||"],
["        public override string Prompt(PlayerAvatar who) => Caught.Value","        public override string Prompt(PlayerAvatar who) => Escaped.Value || Hiding.Value ? null : Caught.Value"],
["|| h.Hidden.Value || Caught.Value) return 0f;\n            return Mathf.Clamp01(1f - Vector3.Distance(","|| h.Hidden.Value || Gone) return 0f;\n            return Mathf.Clamp01(1f - Map.Far("],
["            float d = Vector3.Distance(from, transform.position);\n            if (d < 9f)","            float d = Map.Far(from, transform.position);\n            if (d < 9f)"],
["!h.Hidden.Value && !Caught.Value;","!h.Hidden.Value && !Gone;"],
["Mathf.Clamp01(1f - Vector3.Distance(h.transform.position, transform.position) / 15f) : 0;","Closeness() : 0;"],
["            if (CarriedJar != null) CarriedJar.ServerDrop(transform.position);\n            Caught.Value = true;","            if (CarriedJar != null) CarriedJar.ServerDrop(transform.position);\n            Hiding.Value = false;\n            Caught.Value = true;"]]);
ed('Scripts/Hush.cs',[
["WalkSpeed = 2.5f, RunSpeed = 5.3f","WalkSpeed = 2.9f, RunSpeed = 5.5f"],
["        bool staring;","        bool staring;\n        Vector3 checkAt;\n        float checkFor;"],
["staring = false;\n            Unease","staring = false; checkFor = 0;\n            Unease"],
["Hidden.Value = now == Phase.Quiet;","Hidden.Value = now == Phase.Quiet || now == Phase.Ended;"],
["FaceOpen.Value = now == Phase.Hunt;","FaceOpen.Value = now == Phase.Hunt || now == Phase.Unmasking;"],
["{ center = transform.position; searchRadius = 10f; hintIn = 3f; }","{ center = GameDirector.Instance.Trouble.Value; searchRadius = 10f; hintIn = 12f; agent.SetDestination(center); }"],
["        void Hear(Vector3 where)",`        /// <summary>A guest screamed. He walks over to see for himself.</summary>
        public void ServerInvestigate(Vector3 where) { checkAt = where; checkFor = 25f; suspicion = Mathf.Max(suspicion, 0.25f); }

        void Hear(Vector3 where)`],
["                else if (gd.State.Value == Phase.Blackout","                else if (gd.State.Value == Phase.Unmasking) Unmasking();\n                else if (gd.State.Value == Phase.Blackout"],
["        void Party(GameDirector gd)",`        /// <summary>At midnight he walks straight at the nearest player still inside.</summary>
        void Unmasking()
        {
            PlayerAvatar near = null;
            float best = 999f;
            foreach (var p in PlayerAvatar.Players)
            {
                float d = Map.Far(p.transform.position, transform.position);
                if (!p.Gone && d < best) { best = d; near = p; }
            }
            agent.speed = WalkSpeed;
            agent.isStopped = near == null;
            if (near != null) agent.SetDestination(near.transform.position);
        }

        /// <summary>He stays near the throne room early on, and walks the whole palace after ten.</summary>
        void Rounds(GameDirector gd)
        {
            if (checkFor > 0)
            {
                checkFor -= Time.deltaTime;
                agent.speed = 2.4f;
                if (!agent.pathPending && (agent.destination - checkAt).sqrMagnitude > 9f) agent.SetDestination(checkAt);
                else if (!agent.pathPending && agent.remainingDistance < 0.6f) Wander(checkAt, 3f);
                return;
            }
            agent.speed = 1.5f;
            if (agent.pathPending || agent.remainingDistance > 0.5f) return;
            if (gd.Hour < 10f) Wander(home, 9f);
            else Wander(gd.haunts[Random.Range(0, gd.haunts.Length)].position, 3f);
        }

        void Party(GameDirector gd)`],
["            agent.speed = 1.3f;\n            if (!agent.pathPending && agent.remainingDistance < 0.4f) Wander(Vector3.zero, 6f);\n","            Rounds(gd);\n            HandleDoor();\n"],
["                if (p.Caught.Value) continue;\n                float d = Vector3.Distance(p.transform.position, transform.position), add = 0;","                if (p.Gone || p.Hiding.Value) continue;\n                float d = Map.Far(p.transform.position, transform.position), add = 0;"],
["if (suspicion >= 1f) gd.StartHunt();","if (suspicion >= 1f) gd.StartHunt(suspect != null ? suspect.transform.position : transform.position);"],
["                if (p.Caught.Value) continue;\n                float d = Vector3.Distance(p.transform.position, transform.position);\n                near","                if (p.Gone) continue;\n                float d = Map.Far(p.transform.position, transform.position);\n                near"],
["if (prey != null && prey.Caught.Value) prey = null;","if (prey != null && prey.Gone) prey = null;"],
["menace > 38f || huntTime > 95f","menace > 38f || huntTime > 130f"],
["Vector3.Distance(where, transform.position) < 16f) Hear","Map.Far(where, transform.position) < 22f) Hear"],
["            where.y = 0;\n","            where = Map.Ground(where);\n"],
["if (!p.Caught.Value) free.Add(p);","if (!p.Gone) free.Add(p);"],
["            var o = Random.insideUnitCircle * 8f;\n            center = free","            var o = Random.insideUnitCircle * 11f;\n            center = free"],
["            float range = p.Crouched.Value ? 8f : 14f;","            // He looks right past a wardrobe, unless he was on your heels when you climbed in.\n            if (p.Hiding.Value && (p != prey || lostFor > 1.3f)) return false;\n            if (p.Hiding.Value) return true;\n            float range = p.Crouched.Value ? 9f : 18f;"],
["        bool Clear(Vector3 aim)\n        {\n            var eye = transform.position + Vector3.up * 2f;\n            foreach (var hit in Physics.RaycastAll(eye, aim - eye, Vector3.Distance(eye, aim), ~0, QueryTriggerInteraction.Ignore))\n                if (!hit.collider.GetComponentInParent<PlayerAvatar>() && !hit.collider.GetComponentInParent<Hush>()) return false;\n            return true;\n        }","        bool Clear(Vector3 aim) => Map.Clear(transform.position + Vector3.up * 2f, aim);"],
["blockedBy.Open.Value = true;","blockedBy.Locked.Value = false;\n                blockedBy.Open.Value = true;"],
["                    && Vector3.Distance(Flat(door","                    && Mathf.Abs(door.transform.position.y - transform.position.y) < 2f\n                    && Vector3.Distance(Flat(door"],
["{ blockedBy = door; doorTimer","{\n                    // At the party he simply opens it.\n                    if (GameDirector.Instance.State.Value == Phase.Party) { door.Locked.Value = false; door.Open.Value = true; return false; }\n                    blockedBy = door; doorTimer"]]);
ed('Scripts/Synth.cs',[
["static AudioClip waltz, thud","static readonly AudioClip[] band = new AudioClip[4];\n        static AudioClip gasp, bell, thud"],
["        public static AudioClip Waltz => waltz ? waltz : waltz = Make(\"Waltz\", 9.6f, WaltzFill);",`        /// <summary>The band in four layers: music box, strings, bass and drum. All have the same length, so they stay together.</summary>
        public static AudioClip Band(int layer) => band[layer] ? band[layer] : band[layer] = Make("Band " + layer, 9.6f, (d, r) => WaltzFill(d, r, layer));

        public static AudioClip Gasp => gasp ? gasp : gasp = Make("Gasp", 1.1f, (d, r) =>
        {
            // A shocked breath in, then a wobbling shriek.
            float p = 0, low = 0;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                low = Mathf.Lerp(low, Noise(r), 0.4f);
                if (t < 0.25f) { d[i] = low * t * 3f; continue; }
                float u = t - 0.25f;
                p += (520f + 380f * Mathf.Exp(-u * 3f) + 40f * Mathf.Sin(u * 45f)) / Rate;
                d[i] = (Mathf.Sin(2 * Mathf.PI * p) + 0.4f * Mathf.Sin(4 * Mathf.PI * p) + low * 0.3f) * 0.5f * Mathf.Exp(-u * 3.5f);
            }
        });

        public static AudioClip Bell => bell ? bell : bell = Make("Bell", 4.5f, (d, r) =>
        {
            float[] f = { 98f, 196.5f, 235f, 294f, 392.7f, 523f };
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate, s = 0;
                for (int k = 0; k < f.Length; k++) s += Mathf.Sin(2 * Mathf.PI * f[k] * t) * Mathf.Exp(-t * (0.7f + k * 0.45f)) / (k + 1.5f);
                d[i] = s * 0.55f * Mathf.Min(1f, t * 300f);
            }
        });`],
["_ = Waltz; _ = Thud","for (int i = 0; i < 4; i++) _ = Band(i);\n            _ = Gasp; _ = Bell; _ = Thud"],
["static void WaltzFill(float[] d, System.Random r)","static void WaltzFill(float[] d, System.Random r, int layer)"],
["                Pluck(d, n * beat, tune[n], 0.2f, 1f + (float)(r.NextDouble() - 0.5) * 0.008f);\n                if (n % 3 == 0) Pluck(d, n * beat, bass[n / 3], 0.26f, 1f);\n                else Pluck(d, n * beat, bass[n / 3] + 12, 0.1f, 1.004f);",`                if (layer == 0) Pluck(d, n * beat, tune[n], 0.2f, 1f + (float)(r.NextDouble() - 0.5) * 0.008f);
                if (layer == 1 && n % 3 != 0) { Pluck(d, n * beat, bass[n / 3] + 12, 0.1f, 1.004f); Pluck(d, n * beat, bass[n / 3] + 19, 0.07f, 0.997f); }
                if (layer == 2 && n % 3 == 0) Pluck(d, n * beat, bass[n / 3], 0.26f, 1f);
                if (layer == 3) Drum(d, r, n * beat, n % 3 == 0);`],
["        static void Pluck(",`        static void Drum(float[] d, System.Random r, float at, bool low)
        {
            int start = (int)(at * Rate), len = (int)(0.3f * Rate);
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)Rate;
                d[(start + i) % d.Length] += low ? Mathf.Sin(2 * Mathf.PI * (70f + 60f * Mathf.Exp(-t * 30f)) * t) * Mathf.Exp(-t * 14f) * 0.4f : Noise(r) * Mathf.Exp(-t * 60f) * 0.07f;
            }
        }

        static void Pluck(`]]);
ed('Scripts/GameHud.cs',[
["\"   |   Jars out \" + gd.Delivered.Value + \"/\" + gd.jars.Length, small);",`"   |   Jars out " + gd.Delivered.Value + "/" + GameDirector.JarsNeeded + " needed" + (me.HasTreat.Value ? "   |   Cake in pocket" : ""), small);
            GUI.Label(new Rect(w / 2 - 100, 10, 200, 32), gd.ClockText, mid);
            GUI.Label(new Rect(w - 520, 14, 500, 24), Goal(gd, me), right);
            Moods(me, s, w);`],
["(me.Target.KeepHeld || me.Target.HoldTime(me) > 0 ?","(me.Target.HoldTime(me) >= Interactable.Blocked ? \"\" : me.Target.KeepHeld || me.Target.HoldTime(me) > 0 ?"],
["\"Bring the jar to the green mat at the front door\"","\"Bring the jar to a green mat: the front door or the greenhouse\""],
["            if (gd.Delivered.Value == gd.jars.Length) GUI.Label(new Rect(0, h * 0.2f, w, 60), \"All jars are out!\", big);","            if (me.Escaped.Value && gd.State.Value != Phase.Ended) GUI.Label(new Rect(0, h * 0.7f, w, 30), \"You are safe in the van. Waiting for your friends\", mid);\n            if (gd.State.Value == Phase.Unmasking && !me.Gone) GUI.Label(new Rect(0, h * 0.2f, w, 60), \"MIDNIGHT. GET OUT\", big);\n            if (gd.State.Value == Phase.Ended) Ending(gd, w, h);"],
["        static void Fill(",`        static string Goal(GameDirector gd, PlayerAvatar me)
        {
            if (gd.State.Value == Phase.Ended || me.Gone) return "";
            int more = GameDirector.JarsNeeded - gd.Delivered.Value;
            if (more > 0) return "Find glowing jars: " + more + " more" + (gd.key.Taken.Value ? "" : ", and the van key");
            if (!gd.key.Taken.Value) return "Get the van key from the cloakroom";
            return "Leave: front door, kitchen chute or greenhouse gate";
        }

        /// <summary>A small sign over worried guests. Talker reads them from farther away.</summary>
        void Moods(PlayerAvatar me, float s, float w)
        {
            if (me.Cam == null || me.Black > 0) return;
            foreach (var it in Interactable.Everything)
            {
                if (!(it is Guest g) || g.Feeling.Value == Mood.Calm) continue;
                var at = g.transform.position + Vector3.up * (g.kind == GuestKind.Moss ? 1.5f : 2.35f);
                var p = me.Cam.WorldToScreenPoint(at);
                if (p.z < 0.5f || p.z > (me.Role.Value == 2 ? 30f : 14f) || !Map.Clear(me.Cam.transform.position, at)) continue;
                string sign = g.Feeling.Value == Mood.Curious ? "?" : g.Feeling.Value == Mood.Asking ? "? ?" : g.Feeling.Value == Mood.Gossip ? ". . ." : "!";
                GUI.color = g.Feeling.Value == Mood.Curious ? Color.white : g.Feeling.Value == Mood.Alarmed ? new Color(1f, 0.35f, 0.3f) : new Color(1f, 0.8f, 0.35f);
                GUI.Label(new Rect(p.x / s - 60, (Screen.height - p.y) / s - 25, 120, 50), sign, big);
                GUI.color = Color.white;
            }
        }

        void Ending(GameDirector gd, float w, float h)
        {
            Fill(new Rect(0, 0, w, h), dark, 0.75f);
            int all = PlayerAvatar.Players.Count, saved = gd.Saved.Value;
            GUI.Label(new Rect(0, h * 0.34f, w, 60), saved == 0 ? "NOBODY GOT OUT" : saved == all ? "EVERYONE GOT OUT" : saved + " OF " + all + " GOT OUT", big);
            GUI.Label(new Rect(0, h * 0.46f, w, 30), "Jars saved: " + gd.Delivered.Value + " of " + gd.jars.Length + (saved > 0 && saved < all ? ". The others are still in the cellar" : ""), mid);
            GUI.Label(new Rect(0, h * 0.54f, w, 30), "A new night starts in a moment", mid);
        }

        static void Fill(`]]);
