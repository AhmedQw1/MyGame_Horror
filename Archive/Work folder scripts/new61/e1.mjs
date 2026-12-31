import {edit} from './edit.mjs';
edit('GameDirector.cs',[
[`        // server only
        /// <summary>For tests: his visit never ends.</summary>`,`        /// <summary>Everybody else is out or safe, but a friend dropped out and may come back: so many seconds the night still waits for them. 0 is not waiting.</summary>
        public readonly NetworkVariable<byte> Holding = new NetworkVariable<byte>(); public const float Patience = 75f;

        // server only
        /// <summary>For tests: his visit never ends.</summary>`],
[`if (inside == 0) { if (last.Going) return; End(safe > 0 ? Phase.Won : Phase.Lost); return; } if (Hour >= 6f)`,`byte wait = (byte)(inside == 0 && Hour < 6f ? Kept() : 0); if (Holding.Value != wait) Holding.Value = wait; if (wait > 0) return;
            if (inside == 0) { if (last.Going) return; End(safe > 0 ? Phase.Won : Phase.Lost); return; } if (Hour >= 6f)`],
[`        void End(Phase how) {`,`        /// <summary>Somebody whose line broke still has a place in this night. How many seconds it is kept for them, when nobody else is left. Whoever left on purpose is not waited for.</summary>
        static int Kept()
        {
            float most = 0; foreach (var m in Crew.Me.State.mates) { if (m.kept == null || m.left || m.kept.state == Fate.Out || m.kept.state == Fate.Safe) continue; most = Mathf.Max(most, m.stay != Stay.Gone ? 1f /* on the way back in */ : Patience - (Time.realtimeSinceStartup - m.goneAt)); } return Mathf.CeilToInt(most);
        }
        void End(Phase how) {`],
]);
edit('ExitOrder.cs',[
[`foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Free && p.Seat < 0 && p.transform.position.z < Free) p.ServerSafe();`,`// On foot only counts when the car is gone. Before that it is the way out.
            if (Leaving) foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Free && p.Seat < 0 && p.transform.position.z < Free) p.ServerSafe();
            if (Cranked.Value >= 0 && van.Riders == 0 && van.Mode.Value != Gear.Leave) { ParkAgain(); return; }`],
[`        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)] void CrankRpc`,`        /// <summary>The only one in the car lost the line. It stands in its place again, and somebody else can take the wheel.</summary>
        void ParkAgain()
        {
            Cranked.Value = -1; bangs = 0; van.ServerTake(); van.Mode.Value = Gear.Parked; van.ServerDoors(0); van.ServerLook(false, false, false); var at = Arrival.Turned; van.ServerPlace(at, 180, 0); Debug.Log("[MonsterSuit] nobody is in the car any more, it is parked again");
            foreach (var p in PlayerAvatar.Players) { var d = p.transform.position - at; d.y = 0; if (p.State.Value == Fate.Free && p.HiddenIn == null && Mathf.Abs(d.x) < 1.5f && Mathf.Abs(d.z) < 3f) p.ServerMove(Map.Ground(at + new Vector3(3f, 0, d.z)), 270); }
        }
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)] void CrankRpc`],
[`miss = Missing(me); if (miss.Length > 0)`,`miss = Missing(me); bool parked = van.Mode.Value == Gear.Parked; if (miss.Length > 0 && parked)`],
[`            if (Since.Value < 0) { s.Do("Pull the big lever`,`            if (!parked) { s.Do("Run out of the gate", Leaving ? "The car has left without you. On foot you are out as soon as you are past the gate." : "The car is leaving. Follow it out of the gate.", "door", "runs to the gate").In("Yard"); return; }
            if (Since.Value < 0) { s.Do("Pull the big lever`],
[`bool sits = me != null && me.Riding; l.Add(new Line("Get into the car", sits || Done.Value)); l.Add(new Line(sits && `,`bool sits = me != null && me.Riding, late = !sits && van.Mode.Value != Gear.Parked; l.Add(new Line(late ? "Run out of the gate" : "Get into the car", sits || Done.Value || late && me != null && me.State.Value == Fate.Safe)); l.Add(new Line(late ? "Be outside before 6 AM" : sits && `],
[`into.Add(Since.Value < 0 ? lever.position :`,`into.Add(van.Mode.Value != Gear.Parked ? new Vector3(Road.Gate.x, 1.4f, PlayerAvatar.Local != null && PlayerAvatar.Local.transform.position.z < Road.Gate.z + 1.5f ? Free - 2f : Road.Gate.z) : Since.Value < 0 ? lever.position :`],
]);
edit('Arrival.cs',[
[`FigureAt = 436f; static readonly Vector3 turned = new Vector3(-9f, 0, -29.2f);`,`FigureAt = 436f, DoorWait = 20f; /// <summary>Where the car stands during the night, with its nose to the gate.</summary>
        public static readonly Vector3 Turned = new Vector3(-9f, 0, -29.2f);`],
[`ServerPlace(turned, 180, 0)`,`ServerPlace(Turned, 180, 0)`],
[`float since, fadeAt = -9f, timer, firstIn,`,`float since, fadeAt = -9f, timer, firstIn, inDoor,`],
[`                if (inn < need || !clear) return; Geared.Value = 15;`,`                // Everybody is in, but somebody stands where the door has to close. They get a fair while, and then a push.
                inDoor = inn == need && !clear ? inDoor + dt : 0; if (inDoor > DoorWait) { inDoor = DoorWait - 5f; foreach (var p in all) if (Mathf.Abs(p.transform.position.z + 21f) < 0.95f) { Debug.Log("[MonsterSuit] " + p.Called + " stood in the staff door and is moved in"); p.ServerMove(inside[p.Number.Value % inside.Length].position, 0); } }
                if (inn < need || !clear) return; Geared.Value = 15;`],
]);
edit('TimeClock.cs',[
[`        public Transform point, hour, minute;`,`        public Transform point, hour, minute; static GameDirector G => GameDirector.Instance;
        /// <summary>Who started the shift, and when somebody last tried to while a friend was still learning.</summary>
        public readonly NetworkVariable<ulong> By = new NetworkVariable<ulong>(ulong.MaxValue); public readonly NetworkVariable<double> Asked = new NetworkVariable<double>(-99);
        /// <summary>The first hold only told them who is not ready. The next one starts the shift anyway, so nobody can hold up the others.</summary>
        public bool Sure => G != null && G.Now - Asked.Value < 25;
        /// <summary>Friends who are still in the first lesson.</summary>
        public static string Learning(PlayerAvatar but) { string s = ""; foreach (var p in PlayerAvatar.Players) if (p != but && p.InPlay && p.Learning.Value) s += (s.Length > 0 ? ", " : "") + p.Called; return s; }`],
[`public override string Prompt(PlayerAvatar who) => GameDirector.Instance != null && GameDirector.Instance.State.Value == Phase.Lobby ? "Clock in and start the shift" : null;`,`public override string Prompt(PlayerAvatar who) { if (G == null || G.State.Value != Phase.Lobby) return null; string s = Learning(who); return s.Length == 0 ? "Clock in and start the shift" : (Sure ? "Start anyway. Still in the first lesson: " : "Clock in. Still in the first lesson: ") + s; }`],
[`public override void ServerUse(PlayerAvatar who) { StampRpc(); GameDirector.Instance.ServerClockIn(); }`,`public override void ServerUse(PlayerAvatar who)
        {
            if (Learning(who).Length > 0 && !Sure) { Asked.Value = G.Now; WaitRpc(); Debug.Log("[MonsterSuit] the clock waits, still in the lesson: " + Learning(who)); return; }
            By.Value = who.NetworkObjectId; StampRpc(); G.ServerClockIn();
        }
        [Unity.Netcode.Rpc(Unity.Netcode.SendTo.Everyone)] void WaitRpc() => Sfx.At("no", point.position);`],
[`using UnityEngine;`,`using Unity.Netcode;
using UnityEngine;`],
]);
edit('Show.cs',[
[`public readonly NetworkVariable<Part> Now_ =`,`/* these two come first, so that everybody knows them when the part changes */ public readonly NetworkVariable<bool> Stopped = new NetworkVariable<bool>(), Again = new NetworkVariable<bool>(), Good = new NetworkVariable<bool>(); public readonly NetworkVariable<Part> Now_ =`],
[`Limit = new NetworkVariable<byte>(3); public readonly NetworkVariable<bool> Good = new NetworkVariable<bool>();`,`Limit = new NetworkVariable<byte>(3);`],
[`byte bowed, missing; float wanted;`,`byte bowed, missing; bool retried; float wanted;`],
[`        /// <summary>While you play, the suit`,`        /// <summary>The last seconds, when a performer can bow.</summary>
        public static bool Bows(PlayerAvatar p) => Me != null && Me.IsSpawned && Me.Performs(p) && Me.Time_ > Bow;
        static bool Hunting { get { foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && m.Prey.Value != ulong.MaxValue && m.Angry) return true; return false; } }
        /// <summary>While you play, the suit`],
[`Seed.Value = (byte)Random.Range(0, 200); Slips.Value = 0;`,`Seed.Value = (byte)Random.Range(0, 200); Stopped.Value = Again.Value = false; Slips.Value = 0;`],
[`Time.time > wanted && Intercom.Quiet(9f))`,`Time.time > wanted && !Hunting && Intercom.Quiet(9f))`],
[`foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && m.Prey.Value != ulong.MaxValue && m.Angry) { Close(false); return; } // he has something better to do`,`if (Hunting) { Stop(); return; } // he has something better to do`],
[`else if (here && p.Crouched.Value) bowed |= bit;`,`else if (here && p.Bowing.Value) bowed |= bit;`],
[`        void Close(bool good)
        {`,`        /// <summary>He went after somebody, so there is no show without him. Nobody did anything wrong, and Merry tries it once more tonight.</summary>
        void Stop()
        {
            Good.Value = false; Stopped.Value = true; Again.Value = !retried; Set(Part.End); Debug.Log("[MonsterSuit] he stopped the show" + (Again.Value ? ", it comes once more" : "")); Intercom.Me?.ServerSay(Again.Value ? "Stop the music! Mr. Hush has left his place. We will try that again later." : "Stop the music! Mr. Hush has left his place again. No show tonight.");
        }
        void Close(bool good)
        {`],
[`void Finish() { Set(Part.Over);`,`void Finish() { if (Stopped.Value && Again.Value && G.State.Value == Phase.Night) { retried = true; Set(Part.Waiting); wanted = Time.time + 40f; } else Set(Part.Over);`],
[`else if (p == Part.End) { if (Good.Value)`,`else if (p == Part.End && Stopped.Value) { GameDirector.Tell(Again.Value ? "Mr. Hush stopped the show. It starts once more later tonight." : "Mr. Hush stopped the show.", 6f); Sfx.At("speaker_off", voice.position); Lamp.Scare(voice.position, 22f, 1.5f); }
            else if (p == Part.End) { if (Good.Value)`],
[`"Bow! Crouch in your light."`,`"Bow! Hold " + Keys.Show(Keys.Crouch) + "."`],
]);
edit('Puppet.cs',[
[`        public float neck = 65f;`,`        public float neck = 65f;
        /// <summary>From 0 to 1: a deep bow, on top of whatever the body does.</summary>
        [System.NonSerialized] public float bend; float bendNow; Transform waist, ribs;`],
[`if (Sit != null) Sit.Hold(); StrangeBody(Time.deltaTime);`,`if (Sit != null) Sit.Hold(); Bend(Time.deltaTime); StrangeBody(Time.deltaTime);`],
[`        /// <summary>The middle of the face, between eyes and mouth.</summary>`,`        void Bend(float dt)
        {
            if (bend <= 0 && bendNow <= 0 || !body.isHuman) return; bendNow = Mathf.MoveTowards(bendNow, bend, dt * 2.4f); if (waist == null) { waist = body.GetBoneTransform(HumanBodyBones.Spine); ribs = body.GetBoneTransform(HumanBodyBones.Chest); }
            float deep = bendNow * bendNow * (3f - 2f * bendNow) * 62f; foreach (var b in new[] { waist, ribs }) if (b != null) b.rotation = Quaternion.AngleAxis(ribs != null ? deep * 0.5f : deep, transform.right) * b.rotation;
        }
        /// <summary>For the tests: how far the body is bent, from 0 to 1.</summary>
        public float Bent => bendNow;
        /// <summary>The middle of the face, between eyes and mouth.</summary>`],
]);
edit('PlayerAvatar.cs',[
[`        public readonly NetworkVariable<bool> Torch = new`,`        /// <summary>Bends down at the end of the show, in the suit. And: still in the first lesson, so the others know why the clock waits.</summary>
        public readonly NetworkVariable<bool> Bowing = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner), Learning = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public readonly NetworkVariable<bool> Torch = new`],
[`        /// <summary>How far away you can be heard right now.</summary>`,`        /// <summary>How far running carries. Tests can try another number.</summary>
        public static readonly float RunNoise = float.TryParse(AutoTest.Arg("-msrunnoise"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var loud) ? loud : 14f;
        /// <summary>You run right now. Only known on your own computer.</summary>
        public bool Running { get; private set; }
        /// <summary>How far away you can be heard right now.</summary>`],
[`ServerSpeed < 3.7f ? 5f : 14f;`,`ServerSpeed < 3.7f ? 5f : RunNoise;`],
[`            var g = GameDirector.Instance; if (State.Value == Fate.Rail && g.Now`,`            var g = GameDirector.Instance; stepIn -= dt; if (stepIn <= 0) { stepIn = 0.6f; float loud = NoiseRange; if (loud > 0 && Time.time > SafeUntil) g.ServerNoise(transform.position, loud); }
            if (State.Value == Fate.Rail && g.Now`],
[`beatIn, shake, jolt,`,`beatIn, stepIn, nod, shake, jolt,`],
[`suit = kept.suit`,`suit = kept.suit`],
].slice(0,5));
edit('PlayerAvatar.cs',[
[`at = lastServerPos, yaw`,`at = Riding && Seat >= 0 ? Van.Instance.exits[Seat].position : lastServerPos, yaw`],
[`puppet.crouch = Crouched.Value; var g`,`puppet.crouch = Crouched.Value; puppet.bend = Bowing.Value && Suit.Value && State.Value == Fate.Free ? 1f : 0f; var g`],
[`puppet.watch = State.Value == Fate.Free && !IsOwner ?`,`puppet.watch = State.Value == Fate.Free && !IsOwner && !Bowing.Value ?`],
[`if (scared) c = default; if (Cam == null)`,`if (scared) c = default; bool bows = c.crouch && Suit.Value && State.Value == Fate.Free && HiddenIn == null && Show.Bows(this); if (Bowing.Value != bows) Bowing.Value = bows; nod = Mathf.MoveTowards(nod, bows ? 1f : 0f, dt * 2.4f); Running = false; if (Cam == null)`],
[`if (Busy.Value) speed = 0; if (Load`,`if (Busy.Value || bows) speed = 0; Running = run && speed > 0; if (Load`],
[`eye = Mathf.MoveTowards(eye, Down ? 0.32f : Crouched.Value ? 0.88f : Suit.Value ? 1.7f : 1.62f,`,`eye = Mathf.MoveTowards(eye, Down ? 0.32f : Crouched.Value ? 0.88f : nod > 0.1f ? 1.3f : Suit.Value ? 1.7f : 1.62f,`],
[`Quaternion.Euler(pitch + jitter.y + jolt`,`Quaternion.Euler(Mathf.Min(86f, pitch + Mathf.SmoothStep(0, 48f, nod)) + jitter.y + jolt`],
]);
