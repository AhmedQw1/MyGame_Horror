using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Where somebody of the crew is right now.</summary>
    public enum Stay : byte { Coming, Room, Loading, Playing, Gone }
    /// <summary>What the whole crew is doing.</summary>
    public enum Together : byte { Room, Loading, Night, Over }

    /// <summary>What the host keeps of a player who drops out, so that they come back as the same person and never better off than before.</summary>
    public class Keepsake { public Fate state; public bool hunted; public int stitches; public float air, yaw; public bool suit; public Vector3 at; }

    /// <summary>One member of the crew, as everybody knows them.</summary>
    [Serializable]
    public class Mate
    {
        public int number, color, ping, line = 3; public string name = "", id = ""; public bool ready, host; public Stay stay;
        /// <summary>Only the host knows these.</summary>
        [NonSerialized] public ulong client; [NonSerialized] public string ticket; [NonSerialized] public float heard, goneAt; [NonSerialized] public bool left; [NonSerialized] public Keepsake kept;
        public bool Here => stay != Stay.Gone && stay != Stay.Coming; public string Called => string.IsNullOrEmpty(name) ? "Worker " + (number + 1) : name;
    }

    /// <summary>The room as the host set it up, and everybody in it.</summary>
    [Serializable]
    public class RoomState
    {
        public string room = "", code = "", map = "", version = "", warning = ""; public Level level = Level.Normal; public int cap = 4, night; public bool open, late = true, ears = true, lan, alone; public Together phase; public List<Mate> mates = new List<Mate>();
    }

    /// <summary>
    /// The crew: who is here, in which color, who is ready, and what they are going to play. It lives next to the network and not in a map, so it is the same
    /// in the room, while loading, during the night and afterwards. The host decides everything. The others only ask.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Crew : MonoBehaviour
    {
        public static Crew Me { get; private set; }
        /// <summary>Something about the room changed.</summary>
        public static event Action Changed;
        /// <summary>Somebody came back or dropped out: their name, and true for back.</summary>
        public static event Action<string, bool> Moved;
        public static readonly Color[] Colors = { new Color(0.95f, 0.72f, 0.25f), new Color(0.35f, 0.75f, 0.9f), new Color(0.6f, 0.85f, 0.4f), new Color(0.93f, 0.45f, 0.42f), new Color(0.78f, 0.6f, 0.95f), new Color(0.98f, 0.62f, 0.8f), new Color(0.55f, 0.92f, 0.82f), new Color(0.92f, 0.9f, 0.84f) };
        public static readonly string[] ColorNames = { "Lamp yellow", "Sky blue", "Green", "Red", "Violet", "Pink", "Mint", "Bone" };

        public RoomState State { get; private set; } = new RoomState();
        /// <summary>True while you are in a room or a night with a host, also when you are the host or alone.</summary>
        public bool In { get; private set; }
        public int MyNumber { get; private set; } = -1;
        public Mate Mine => Of(MyNumber);
        public bool Hosting => net != null && net.IsServer;
        public bool Several => !State.alone && State.mates.Count > 1;
        /// <summary>Seconds since the host was last heard. Only for those who joined.</summary>
        public float Silence => In && !Hosting ? Time.realtimeSinceStartup - hostHeard : 0f;
        /// <summary>The host said goodbye with these words.</summary>
        public string Farewell { get; private set; } = "";

        NetworkManager net; readonly HashSet<string> kicked = new HashSet<string>(); bool dirty; float nextSend, nextBeat, hostHeard, nextPing; string heardWarning = "";
        const string Room = "ms.room", Hi = "ms.hello", Ask = "ms.ask", BeatMsg = "ms.beat", Bye = "ms.bye";
        [Serializable] class Welcome { public string room, ticket; public int number; }
        [Serializable] class Wish { public string what = "", text = ""; public int number; }

        void Awake() => Me = this;
        public void Listen(NetworkManager n) { net = n; net.OnClientConnectedCallback += Came; net.OnClientDisconnectCallback += Went; }

        // ---------- questions ----------

        public Mate Of(int number) { foreach (var m in State.mates) if (m.number == number) return m; return null; }
        public Mate By(ulong client) { foreach (var m in State.mates) if (m.client == client && m.stay != Stay.Gone) return m; return null; }
        public static string NameOf(int number) => Me != null && Me.Of(number) is Mate m ? m.Called : "Worker " + (number + 1);
        public static Color ColorOf(int number) => Colors[Mathf.Clamp(Me != null && Me.Of(number) is Mate m ? m.color : number, 0, Colors.Length - 1)];
        public static int TagOf(int number) => Mathf.Clamp(Me != null && Me.Of(number) is Mate m ? m.color : number, 0, Colors.Length - 1);
        public MapCard Map => Maps.Get(State.map);
        /// <summary>Everybody except the host has said yes, and nobody is still on the way in.</summary>
        public bool AllReady { get { foreach (var m in State.mates) if (m.stay == Stay.Coming || !m.host && !m.ready) return false; return true; } }
        /// <summary>Why the host cannot start yet, or null.</summary>
        public string NotYet { get { var c = Map; if (c != null && State.mates.Count < c.least) return c.title + " needs at least " + c.least + " players."; foreach (var m in State.mates) if (m.stay == Stay.Coming) return m.Called + " is still coming in."; int n = 0; string who = ""; foreach (var m in State.mates) if (!m.host && !m.ready) { n++; who = m.Called; } return n == 0 ? null : n == 1 ? who + " is not ready yet." : n + " are not ready yet."; } }
        /// <summary>Those the others are waiting for.</summary>
        public string Slow { get { string s = ""; foreach (var m in State.mates) if (m.stay == Stay.Loading || m.stay == Stay.Coming) s += (s.Length > 0 ? ", " : "") + m.Called; return s; } }

        // ---------- opening and closing ----------

        /// <summary>The host has a new room. Called right after the network started.</summary>
        public void Open(RoomState wish)
        {
            kicked.Clear(); State = wish; State.room = Guid.NewGuid().ToString("N"); State.version = Stamp.Shown; State.phase = Together.Room; State.mates.Clear(); MyNumber = 0; In = true; Farewell = ""; var o = Options.Now;
            State.mates.Add(new Mate { number = 0, client = NetworkManager.ServerClientId, host = true, ready = true, stay = Stay.Room, name = Names.Clean(o.name), color = Mathf.Clamp(o.color, 0, Colors.Length - 1), id = Card.Id, ticket = "" }); Register(); Dirty();
        }
        /// <summary>You are on the way into somebody else's room.</summary>
        public void Enter() { State = new RoomState(); MyNumber = -1; In = false; Farewell = ""; hostHeard = Time.realtimeSinceStartup; Register(); }
        public void Clear() { In = false; MyNumber = -1; State = new RoomState(); dirty = false; Changed?.Invoke(); }

        void Register()
        {
            var c = net.CustomMessagingManager; if (c == null) return; c.RegisterNamedMessageHandler(Room, OnRoom); c.RegisterNamedMessageHandler(Hi, OnWelcome); c.RegisterNamedMessageHandler(Ask, OnAsk); c.RegisterNamedMessageHandler(BeatMsg, OnBeat); c.RegisterNamedMessageHandler(Bye, OnBye); Voice.Me?.Register(net);
        }

        // ---------- the door ----------

        /// <summary>Somebody knocks. Every check is made here, by the host, before they see anything of the room.</summary>
        public void Knock(NetworkManager.ConnectionApprovalRequest ask, NetworkManager.ConnectionApprovalResponse answer)
        {
            answer.CreatePlayerObject = false; answer.Approved = false; if (ask.ClientNetworkId == NetworkManager.ServerClientId) { answer.Approved = true; return; } string why = Check(Hello.Read(ask.Payload), ask.ClientNetworkId); answer.Approved = why == null; answer.Reason = why ?? ""; Debug.Log(why != null ? "[Room] refused: " + why : "[Room] somebody may come in");
        }
        /// <summary>A reason that starts with this means: try again in a moment, on your own.</summary>
        public const string Later = "~"; public const string Closed = "This room is not open to you.";

        string Check(Hello h, ulong client)
        {
            if (!In || State.alone) return "Nobody can join this night."; if (h == null) return "The host could not read your game. Everybody needs the same download."; string differs = Stamp.Differs(h.protocol, h.version, h.build); if (differs != null) return differs; if (kicked.Contains(h.id)) return "The host removed you from this room."; if (Card.Blocked(h.id)) return Closed;
            Mate m = null; if (h.ticket.Length > 0) foreach (var q in State.mates) if (!q.host && q.ticket == h.ticket) m = q;
            if (m != null)
            {
                // The same person again. The old line may not even know yet that it is dead.
                if (m.stay != Stay.Gone && m.client != client) { ulong old = m.client; net.DisconnectClient(old, "You came back from somewhere else."); m.client = ulong.MaxValue; } if (State.phase == Together.Loading) return Later + "The night is just starting."; m.client = client; m.stay = Stay.Coming; m.left = false; m.heard = Time.realtimeSinceStartup; Dirty(); return null;
            }
            if (State.phase == Together.Loading) return Later + "The night is just starting."; if (State.phase == Together.Over) return Later + "The night has just ended. The crew is on its way back."; if (State.phase == Together.Night && !State.late) return "The night has begun, and this crew does not let anybody in late."; if (State.phase == Together.Night && GameDirector.Instance != null && GameDirector.Instance.State.Value == Phase.Escape) return "This crew is already on its way out. Try again when they are back.";
            if (State.mates.Count >= State.cap)
            {
                // A free place is one nobody will come back to: somebody who chose to leave, or who has been gone for minutes.
                foreach (var q in State.mates) if (q.stay == Stay.Gone && (q.left || Time.realtimeSinceStartup - q.goneAt > 180f)) { m = q; break; } if (m == null) return "This room is full."; State.mates.Remove(m);
            }
            int n = 0; while (Of(n) != null) n++; State.mates.Add(new Mate { number = n, client = client, id = h.id, name = Names.Clean(h.name), color = Free(h.color, -1), stay = Stay.Coming, ticket = Guid.NewGuid().ToString("N"), heard = Time.realtimeSinceStartup }); State.mates.Sort((a, b) => a.number.CompareTo(b.number)); Dirty(); return null;
        }
        int Free(int want, int me) { want = Mathf.Clamp(want, 0, Colors.Length - 1); for (int i = 0; i < Colors.Length; i++) { int c = (want + i) % Colors.Length; bool taken = false; foreach (var m in State.mates) if (m.number != me && m.color == c) taken = true; if (!taken) return c; } return want; }

        void Came(ulong client)
        {
            if (!net.IsServer || client == NetworkManager.ServerClientId) return; var m = By(client); if (m == null) { net.DisconnectClient(client, Closed); return; } bool back = m.kept != null || m.goneAt > 0; m.stay = State.phase == Together.Room ? Stay.Room : m.stay == Stay.Playing ? Stay.Playing : Stay.Loading; /* somebody who comes in late already stands in the night when this is called */ m.heard = Time.realtimeSinceStartup; m.goneAt = 0; if (State.phase == Together.Room) { m.ready = false; m.kept = null; }
            Send(Hi, client, new Welcome { room = State.room, ticket = m.ticket, number = m.number }); SendRoom(client); Dirty(); Debug.Log("[Room] " + m.Called + (back ? " is back" : " came in") + " as number " + m.number); if (back && State.phase == Together.Night) Moved?.Invoke(m.Called, true);
        }
        void Went(ulong client)
        {
            if (!net.IsServer || net.ShutdownInProgress || client == NetworkManager.ServerClientId) return; var m = By(client); if (m == null) return; Debug.Log("[Room] " + m.Called + (m.left ? " left" : " dropped out")); if (State.phase == Together.Room || m.stay == Stay.Coming && m.kept == null) State.mates.Remove(m); else { m.stay = Stay.Gone; m.client = ulong.MaxValue; m.goneAt = Time.realtimeSinceStartup; Moved?.Invoke(m.Called, false); } Dirty();
        }

        // ---------- what the host does ----------

        void Dirty() { dirty = true; Changed?.Invoke(); }
        /// <summary>The host changed the room. Whoever said yes to another map or level is asked again.</summary>
        public void Set(Action<RoomState> change) { if (!Hosting) return; string map = State.map; var level = State.level; change(State); State.cap = Mathf.Clamp(State.cap, Mathf.Max(1, State.mates.Count), Map != null ? Map.most : 4); if (State.map != map || State.level != level) foreach (var m in State.mates) if (!m.host) m.ready = false; Dirty(); }
        public void Go(Together phase) { if (!Hosting) return; State.phase = phase; if (phase == Together.Loading) { State.night++; foreach (var m in State.mates) { m.kept = null; if (m.Here) m.stay = Stay.Loading; } } if (phase == Together.Room) { State.mates.RemoveAll(m => m.stay == Stay.Gone); foreach (var m in State.mates) { m.ready = m.host; m.kept = null; m.goneAt = 0; m.stay = Stay.Room; } } Dirty(); }
        public void Arrived(ulong client) { var m = By(client); if (m == null || m.stay == Stay.Playing) return; m.stay = Stay.Playing; Dirty(); }
        /// <summary>Out, and not back in for as long as this room is open.</summary>
        public void Kick(int number)
        {
            if (!Hosting) return; var m = Of(number); if (m == null || m.host) return; kicked.Add(m.id); State.mates.Remove(m); if (m.stay != Stay.Gone && m.client != ulong.MaxValue) net.DisconnectClient(m.client, "The host removed you from this room."); Debug.Log("[Room] " + m.Called + " was removed"); Dirty();
        }
        /// <summary>The host closes the room for everybody, in words and not by simply falling silent.</summary>
        public void SayBye(string words) { if (!Hosting || net.CustomMessagingManager == null) return; foreach (var id in new List<ulong>(net.ConnectedClientsIds)) if (id != NetworkManager.ServerClientId) Send(Bye, id, new Wish { what = "end", text = words }); }

        /// <summary>What a stranger may see.</summary>
        public RoomCard Shown => new RoomCard { code = State.code, host = Of(0)?.Called ?? "", map = State.map, level = (int)State.level, players = State.mates.Count, cap = State.cap, phase = (int)State.phase, open = State.open, late = State.late, key = Stamp.Key, lan = State.lan };

        // ---------- what everybody can ask for ----------

        public void Ready(bool on) => Tell(new Wish { what = "ready", number = on ? 1 : 0 });
        public void Paint(int color) => Tell(new Wish { what = "color", number = color });
        public void Rename(string name) => Tell(new Wish { what = "name", text = Names.Clean(name) });
        public void Loaded() => Tell(new Wish { what = "loaded" });
        /// <summary>You go on purpose, so nobody has to wait for you.</summary>
        public void Leaving() { if (In && !Hosting) Tell(new Wish { what = "leave" }); }
        void Tell(Wish w) { if (!In) return; if (Hosting) Heard(Mine, w); else if (net.IsConnectedClient) Send(Ask, NetworkManager.ServerClientId, w); }
        void OnAsk(ulong from, FastBufferReader r) { if (!Hosting) return; var m = By(from); var w = Read<Wish>(r, 512); if (m != null && w != null) { m.heard = Time.realtimeSinceStartup; Heard(m, w); } }
        void Heard(Mate m, Wish w)
        {
            if (m == null) return; switch (w.what) { case "ready": if (State.phase == Together.Room && !m.host) m.ready = w.number == 1; break; case "color": if (State.phase == Together.Room) m.color = Free(w.number, m.number); break; case "name": m.name = Names.Clean(w.text); break; case "leave": m.left = true; return; default: return; } Dirty();
        }

        // ---------- messages ----------

        static byte[] Pack(object o) => Encoding.UTF8.GetBytes(JsonUtility.ToJson(o));
        static T Read<T>(FastBufferReader r, int most) where T : class { try { r.ReadValueSafe(out int n); if (n <= 0 || n > most || r.Length - r.Position < n) return null; var b = new byte[n]; r.ReadBytesSafe(ref b, n); return JsonUtility.FromJson<T>(Encoding.UTF8.GetString(b)); } catch (Exception) { return null; } }
        void Send(string kind, ulong to, object o) { var c = net.CustomMessagingManager; if (c == null) return; var b = Pack(o); using var w = new FastBufferWriter(b.Length + 8, Allocator.Temp); w.WriteValueSafe(b.Length); w.WriteBytesSafe(b); c.SendNamedMessage(kind, to, w, NetworkDelivery.ReliableFragmentedSequenced); }
        void SendRoom(ulong to) => Send(Room, to, State);

        void OnRoom(ulong from, FastBufferReader r)
        {
            if (Hosting || from != NetworkManager.ServerClientId) return; var s = Read<RoomState>(r, 8192); if (s == null || s.mates == null || s.mates.Count > 4) return; hostHeard = Time.realtimeSinceStartup; foreach (var m in s.mates) m.name = Names.Clean(m.name);
            foreach (var old in State.mates) { var now = s.mates.Find(q => q.number == old.number && q.id == old.id); if (now == null || State.phase != Together.Night || s.phase != Together.Night) continue; if (old.stay != Stay.Gone && now.stay == Stay.Gone) Moved?.Invoke(now.Called, false); if (old.stay == Stay.Gone && now.stay != Stay.Gone) Moved?.Invoke(now.Called, true); } State = s; if (MyNumber >= 0) In = true; Changed?.Invoke();
        }
        void OnWelcome(ulong from, FastBufferReader r) { if (Hosting || from != NetworkManager.ServerClientId) return; var w = Read<Welcome>(r, 512); if (w == null) return; MyNumber = w.number; hostHeard = Time.realtimeSinceStartup; if (State.mates.Count > 0) In = true; Session.Keep(w.room, w.ticket); Changed?.Invoke(); }
        void OnBye(ulong from, FastBufferReader r) { if (Hosting || from != NetworkManager.ServerClientId) return; var w = Read<Wish>(r, 512); if (w == null) return; Farewell = w.text; Session.Ended(); }

        // ---------- the pulse ----------

        void OnBeat(ulong from, FastBufferReader r) { if (Hosting) { var m = By(from); if (m != null) m.heard = Time.realtimeSinceStartup; } else hostHeard = Time.realtimeSinceStartup; }
        void Beat(ulong to) { using var w = new FastBufferWriter(1, Allocator.Temp); w.WriteValueSafe((byte)1); net.CustomMessagingManager.SendNamedMessage(BeatMsg, to, w, NetworkDelivery.Unreliable); }

        void Update()
        {
            if (net == null || !net.IsListening || net.ShutdownInProgress || net.CustomMessagingManager == null) return; float t = Time.realtimeSinceStartup;
            if (t > nextBeat) { nextBeat = t + 0.5f; if (Hosting) { foreach (var m in State.mates) if (!m.host && m.stay != Stay.Gone && m.stay != Stay.Coming) Beat(m.client); } else if (net.IsConnectedClient) Beat(NetworkManager.ServerClientId); }
            if (!Hosting || State.alone) { if (dirty) dirty = false; return; }
            if (t > nextPing)
            {
                nextPing = t + 1f; var line = net.NetworkConfig.NetworkTransport as UnityTransport; foreach (var m in State.mates)
                {
                    int ping = 0, bars = 3; if (!m.host) { float quiet = t - m.heard; if (m.stay == Stay.Gone) { bars = 0; ping = m.ping; } else { try { ping = (int)line.GetCurrentRtt(m.client); } catch (Exception) { ping = m.ping; } bars = quiet > 2.5f ? 0 : quiet > 1.4f || ping > 260 ? 1 : ping > 130 ? 2 : 3; } } if (m.line != bars) { m.line = bars; dirty = true; } if (Mathf.Abs(m.ping - ping) > 6 + m.ping / 8) { m.ping = ping; dirty = true; }
                }
                string warn = Session.Warning; if (warn != heardWarning) { heardWarning = State.warning = warn; dirty = true; } if (dirty) Changed?.Invoke();
            }
            if (!dirty && t < nextSend + 2f || t < nextSend) return; dirty = false; nextSend = t + 0.1f; foreach (var m in State.mates) if (!m.host && m.Here) SendRoom(m.client); Session.Listed(Shown);
        }

        /// <summary>The host has not heard from this player for a moment. Nobody should be taken because of a bad line.</summary>
        public bool Silent(ulong client) { if (!Hosting || client == NetworkManager.ServerClientId) return false; var m = By(client); return m != null && Time.realtimeSinceStartup - m.heard > 2.5f; }
    }

    /// <summary>Who you are to others: a number made up on the first start. It says nothing about you, and it is what blocking goes by.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Card
    {
        static string test; public static string Id { get { string t = AutoTest.Arg("-msid"); if (AutoTest.Runs) return test ??= "test-" + (t ?? Guid.NewGuid().ToString("N").Substring(0, 8)); var o = Options.Now; if (string.IsNullOrEmpty(o.id)) { o.id = Guid.NewGuid().ToString("N"); Options.Save(); } return o.id; } }
        public static bool Blocked(string id) => !string.IsNullOrEmpty(id) && Options.Now.blocked.Exists(b => b.id == id);
        public static void Block(Mate m, bool on) { var l = Options.Now.blocked; l.RemoveAll(b => b.id == m.id); if (on) { l.Add(new Blocked_ { id = m.id, name = m.Called }); if (l.Count > 200) l.RemoveAt(0); } Options.Touch(); }
    }
}
