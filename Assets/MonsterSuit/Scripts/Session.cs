using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MonsterSuit
{
    /// <summary>What keeps you waiting right now.</summary>
    public enum Step : byte { None, Opening, Joining, Returning, Loading, Leaving }

    /// <summary>How a night or a room ended for you, when it was not the night itself that ended it.</summary>
    public class Ending { public string small = "", big = "", text = ""; public readonly List<(string, string)> rows = new List<(string, string)>(); }

    /// <summary>
    /// The only door to the network: opening a room, joining one, starting the night, coming back after a dropped line, and leaving.
    /// Menus and maps talk to this and to the crew, and never to the network itself. How the computers find each other is the job of a route.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Session : MonoBehaviour
    {
        public const ushort Port = 7777; public const string Menu = "Menu"; const float Patience = 75f;
        public static Session Instance { get; private set; }
        /// <summary>What went wrong last, in words for the player.</summary>
        public static string Message = "";
        public static Step Step { get; private set; }
        public static bool Busy => Step != Step.None;
        public static bool Alone { get; private set; }
        public static event Action Changed;
        /// <summary>How far the map has loaded, from 0 to 1.</summary>
        public static float Loaded { get; private set; }
        /// <summary>One line about what is happening while you wait.</summary>
        public static string Doing { get; private set; } = "";
        /// <summary>Shown once when the host is gone. The menu clears it.</summary>
        public static Ending Ending;
        /// <summary>Something that does not stop the room but that the crew should know.</summary>
        public static string Warning => note.Length > 0 ? note : route is NetRoute r ? r.Warning : "";
        static IRoute route; static string note = "";
        NetworkManager net; UnityTransport line; Coroutine run; bool leaving, lost; string refused = ""; AsyncOperation loading; float until;

        // ---------- the beginning ----------

        /// <summary>Makes sure the network, the picture and the screens exist, no matter which scene was started.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            string scene = SceneManager.GetActiveScene().name; if (scene != Menu && !Maps.Is(scene)) return; Ensure();
            // Pressing Play right inside a map starts a night alone, which is quick for trying things out.
            if (scene != Menu && !NetworkManager.Singleton.IsListening && !AutoTest.Runs) Host(true, false); else if (scene == Menu && !AutoTest.Runs) Doorbell.Begin();
        }
        public static void Ensure()
        {
            if (Instance != null) return; var g = Instantiate(Resources.Load<GameObject>("Game")); g.name = "Game"; Instance = g.GetComponent<Session>(); Instance.net = g.GetComponent<NetworkManager>(); Instance.line = g.GetComponent<UnityTransport>(); g.AddComponent<Crew>().Listen(Instance.net); g.AddComponent<Voice>();
            var p = new GameObject("Picture").AddComponent<Picture>(); p.enabled = true; var u = new GameObject("Screens"); DontDestroyOnLoad(u); u.AddComponent<Screens>(); Instance.Listen();
        }

        void Listen()
        {
            // Different versions get a clear sentence from us instead of a silent no from the network layer.
            net.NetworkConfig.ForceSamePrefabs = false; net.ConnectionApprovalCallback = Crew.Me.Knock; net.OnClientDisconnectCallback += id => { if (net.IsServer) return; string why = net.DisconnectReason ?? ""; Dropped(why.StartsWith("[") ? "" : why); }; net.OnTransportFailure += () => { Debug.LogWarning("[Room] the line of the host broke"); if (net.IsServer && !Alone) End("THE LINE IS DEAD", "The room is closed", "This computer lost its connection, and with it the whole crew."); else Dropped(""); }; Application.wantsToQuit += Quitting;
        }
        static void Say(string message = null) { if (message != null) Message = message; Changed?.Invoke(); }
        static void To(Step s, string doing = "") { Step = s; Doing = doing; Changed?.Invoke(); }
        void Run(IEnumerator what) { if (run != null) StopCoroutine(run); run = StartCoroutine(what); }
        ushort OwnPort => AutoTest.Port > 0 ? AutoTest.Port : Port;

        // ---------- hosting ----------

        /// <summary>Starts a night right away, without a room. Alone means that nothing is opened to the network at all.</summary>
        public static bool Host(bool alone, bool load = true, string map = null)
        {
            Ensure(); var i = Instance; Alone = alone; Message = note = ""; var active = Maps.Of(SceneManager.GetActiveScene().name); var card = !load && active != null ? active : Maps.Get(map ?? Options.Now.roomMap); i.line.SetConnectionData("127.0.0.1", i.OwnPort, "127.0.0.1"); i.net.NetworkConfig.ConnectionData = Array.Empty<byte>(); Loaded = 0; if (!i.net.StartHost()) { To(Step.None); Say("Could not start. Is another night already running on this computer?"); return false; }
            Crew.Me.Open(new RoomState { alone = alone, map = card.id, level = (Level)Mathf.Clamp(Options.Now.roomLevel, 0, 2), cap = alone ? 1 : 4, lan = true }); i.net.SceneManager.OnSceneEvent += i.OnScene; if (load) i.Start_(); else { Crew.Me.Go(Together.Loading); Loaded = 1; To(Step.None); } return true;
        }

        /// <summary>Opens a room where friends gather first. If the internet does not answer, it opens for the home network instead and says so.</summary>
        public static void OpenRoom(RoomState wish) { Ensure(); if (Busy) return; Message = note = ""; Ending = null; Instance.Run(Instance.Opening(wish)); }
        IEnumerator Opening(RoomState wish)
        {
            Alone = false; To(Step.Opening, wish.lan ? "Opening a room in your home network" : "Opening a room"); Loaded = 0; yield return Quiet(); string code = null; var card = new RoomCard { key = Stamp.Key };
            net.NetworkConfig.ConnectionData = Array.Empty<byte>(); bool open = false; for (int k = 0; k < 3 && !open; k++)
            {
                route?.Close(); route = wish.lan ? new LanRoute() : new NetRoute(); Task<string> t; try { t = route.Open(line, card); } catch (Exception e) { t = Task.FromException<string>(e); } while (!t.IsCompleted) yield return null; if (!t.IsFaulted)
                {
                    code = t.Result; open = net.StartHost(); if (!open) { Fail("The room could not be opened. Is another one already running on this computer?"); yield break; } float begun = Time.realtimeSinceStartup; while (!route.Up(line) && net.IsListening && Time.realtimeSinceStartup < begun + 9f) yield return null; if (route.Up(line)) { Debug.Log("[Room] line stands after " + (Time.realtimeSinceStartup - begun).ToString("0.0") + " s"); break; }
                    bool web = line.UseWebSockets; Debug.LogWarning("[Room] the relay does not answer" + (web ? "" : ", trying it as a web page")); open = false; yield return Quiet(); if (!web) { NetRoute.Web = true; continue; }
                }
                string why = t.IsFaulted ? Words(t.Exception) : ""; if (wish.lan) { Fail(why); yield break; }
                note = "The internet room service did not answer, so this room is only open in your home network."; wish.lan = true;
            }
            if (!open) { Fail("The room could not be opened. Is this computer online?"); yield break; }
            wish.code = code; wish.alone = false; Crew.Me.Open(wish); net.SceneManager.OnSceneEvent += OnScene; Debug.Log("[Room] open, " + (wish.lan ? "home network" : "internet") + ", code " + code); To(Step.None);
        }
        static string Words(Exception e) { var b = e?.GetBaseException(); if (b is RouteError r) return r.Message; if (b != null) Debug.LogException(b); return "Something went wrong with the connection."; }
        /// <summary>The crew tells the route what strangers may see.</summary>
        public static void Listed(RoomCard c) { if (route != null && Crew.Me.Hosting) route.Tell(c); }

        /// <summary>The host starts the night for everybody in the room.</summary>
        public static void StartNight() { if (Instance == null || Busy || !Crew.Me.Hosting || Crew.Me.NotYet != null) return; Instance.Start_(); }
        void Start_() { Crew.Me.Go(Together.Loading); Loaded = 0; To(Step.Loading, Crew.Me.Map.title); net.SceneManager.LoadScene(Crew.Me.Map.scene, LoadSceneMode.Single); }
        /// <summary>The host takes everybody back to the room, to pick another map or to let somebody in.</summary>
        public static void BackToRoom() { if (Instance == null || Busy || !Crew.Me.Hosting || Alone) return; Crew.Me.Go(Together.Loading); To(Step.Loading, "Back to the room"); Instance.net.SceneManager.LoadScene(Menu, LoadSceneMode.Single); }

        // ---------- joining ----------

        /// <summary>Takes whatever a friend sent: a code, a link, the whole invitation, or an address.</summary>
        public static bool Join(string text)
        {
            Ensure(); if (Busy) return false; Message = note = ""; Ending = null; string code = Invite.Read(text); if (code.Length == 0) { Say(string.IsNullOrWhiteSpace(text) ? "Type in the code of the room first." : "That is not a room code. It looks like K7TBQX."); return false; } string ticket = ""; if (Saved is Ticket s && s.code == code) ticket = s.ticket; Instance.Run(Instance.Joining(code, ticket, false)); return true;
        }
        /// <summary>The night you dropped out of, if it may still be running.</summary>
        public static bool Return() { Ensure(); if (Busy || !(Saved is Ticket s)) return false; Message = note = ""; Ending = null; Instance.Run(Instance.Joining(s.code, s.ticket, false)); return true; }
        /// <summary>For the button on the waiting page.</summary>
        public static void Cancel() { if (Instance == null || Step == Step.Leaving || Step == Step.None) return; Leave(); }

        IEnumerator Joining(string code, string ticket, bool returning)
        {
            Alone = false; Loaded = 0; joined = code; float end = Time.realtimeSinceStartup + Patience; string why = ""; bool gone = false; int k = 0; To(returning ? Step.Returning : Step.Joining, returning ? "The line broke. Trying to get you back in" : "Looking for the room"); if (returning) { yield return Quiet(); if (SceneManager.GetActiveScene().name != Menu) yield return SceneManager.LoadSceneAsync(Menu); }
            while (true)
            {
                yield return Quiet(); until = Time.realtimeSinceStartup + 25f; route?.Close(); route = LanRoute.Is(code) ? new LanRoute() : new NetRoute(); lost = false; refused = ""; Task t; try { t = route.Find(line, code); } catch (Exception e) { t = Task.FromException(e); } while (!t.IsCompleted) yield return null;
                if (t.IsFaulted) { why = Words(t.Exception); gone = t.Exception.GetBaseException() is RouteError { gone: true }; }
                else
                {
                    var o = Options.Now; net.NetworkConfig.ConnectionData = new Hello { version = Stamp.Version, build = Stamp.Build, id = Card.Id, name = Names.Clean(o.name), color = o.color, ticket = ticket ?? "" }.Pack(); if (!net.StartClient()) why = "The connection could not be started."; else
                    {
                        Crew.Me.Enter(); net.SceneManager.OnSceneEvent += OnScene; float begun = Time.realtimeSinceStartup, up = -1; while (!Crew.Me.In && !lost && net.IsListening && Time.realtimeSinceStartup < until)
                        {
                            if (up < 0 && route.Up(line)) { up = Time.realtimeSinceStartup - begun; Debug.Log("[Room] line stands after " + up.ToString("0.0") + " s"); } if (!route.Lan && !line.UseWebSockets && !net.IsApproved && Time.realtimeSinceStartup > begun + 10f) break; yield return null;
                        }
                        if (Crew.Me.In && !lost) { Debug.Log("[Room] in, number " + Crew.Me.MyNumber); if (PlayerAvatar.Local != null || Crew.Me.State.phase == Together.Room) { To(Step.None); yield break; } yield return Ready(); yield break; }
                        why = refused; Debug.Log("[Room] not in after " + (Time.realtimeSinceStartup - begun).ToString("0.0") + " s, line " + (up < 0 ? "never stood" : "stands") + ", lost " + lost + ", listening " + net.IsListening + ", connected " + net.IsConnectedClient + " " + why); net.Shutdown(true); if (refused.Length == 0 && !line.UseWebSockets && !route.Lan) { NetRoute.Web = true; continue; }
                    }
                }
                bool later = why.StartsWith(Crew.Later); if (later) { why = why.Substring(1); Doing = why; Changed?.Invoke(); } else if (why.Length > 0 && refused.Length > 0) break; if (gone && !(returning && k == 0) || !returning && !later || Time.realtimeSinceStartup > end) break; k++; yield return new WaitForSecondsRealtime(later ? 2.5f : 1.5f);
            }
            if (returning && refused.Length == 0) { End("THE HOST IS GONE", "The night ends here", "There is nobody left to go back to. A night lives on the computer of the one who opened it.", true); yield break; } if (gone) Forget(); Fail(why.Length > 0 ? why : LanRoute.Is(code) ? "Nobody answers there. Are you in the same network, and is the room still open?" : "The room does not answer. It may have just been closed.");
        }
        /// <summary>Waits until the last connection is completely gone. Starting a new one too early breaks both.</summary>
        IEnumerator Quiet() { if (net.IsListening && !net.ShutdownInProgress) net.Shutdown(true); while (net.IsListening || net.ShutdownInProgress) yield return null; }

        /// <summary>All public rooms that fit this game: first the ones at home, then the ones on the internet.</summary>
        public static async Task<(List<RoomCard> rooms, string trouble)> Look()
        {
            var lan = new LanRoute(); var near = lan.List(); var far = new List<RoomCard>(); string trouble = ""; try { far = await new NetRoute().List(); } catch (Exception e) { trouble = Words(e); } var all = await near; all.AddRange(far); all.RemoveAll(c => !c.Fits); return (all, trouble);
        }

        // ---------- loading ----------

        void OnScene(SceneEvent e)
        {
            if (e.ClientId != net.LocalClientId) return; if (net.IsServer && e.SceneEventType == SceneEventType.LoadEventCompleted && e.SceneName == Menu) Crew.Me.Go(Together.Room); if (e.SceneEventType == SceneEventType.Synchronize) until = Time.realtimeSinceStartup + 180f; if (e.SceneEventType == SceneEventType.Load) { loading = e.AsyncOperation; Loaded = 0; until = Time.realtimeSinceStartup + 180f; var c = Maps.Of(e.SceneName); if (Step is Step.None or Step.Loading) To(Step.Loading, c != null ? c.title : "Back to the room"); }
            if (e.SceneEventType != SceneEventType.LoadComplete) return; loading = null; Loaded = 1; if (Step is Step.Joining or Step.Returning) return; if (e.SceneName == Menu) { Run(Gathered()); return; } Run(Ready());
        }
        IEnumerator Ready()
        {
            // Everybody appears at the same moment, so nobody walks around alone while others still load.
            while (PlayerAvatar.Local == null && net.IsListening && !lost) { string slow = Crew.Me.Slow; Doing = slow.Length > 0 && !Alone ? "Waiting for " + slow : Crew.Me.Map != null ? Crew.Me.Map.title : ""; yield return null; } yield return new WaitForSecondsRealtime(0.35f); if (Step != Step.Leaving) To(Step.None);
        }
        IEnumerator Gathered() { while (Crew.Me.State.phase != Together.Room && net.IsListening && !lost) yield return null; if (Step != Step.Leaving) To(Step.None); }
        void Update() { if (loading != null) Loaded = Mathf.Clamp01(loading.progress / 0.9f); if (route != null) { route.Tick(); } }

        // ---------- when it breaks ----------

        /// <summary>The line to the host is gone. With words from the host that is final. Without them you try to get back in on your own.</summary>
        void Dropped(string words)
        {
            lost = true; refused = words; if (leaving || Step is Step.Joining or Step.Returning) return; if (Crew.Me.Farewell.Length > 0) { Ended(); return; } if (words.Length > 0) { Fail(words); return; } var s = Saved; if (!Crew.Me.In || s == null) { Fail("The connection to the host was lost."); return; } Debug.Log("[Room] the line broke, trying to come back"); if (route is NetRoute) NetRoute.Web = true; remembered = Remember(); Run(Joining(s.code, s.ticket, true));
        }
        /// <summary>The host closed the room in an orderly way.</summary>
        public static void Ended() { if (Instance == null || Instance.leaving) return; bool night = GameDirector.Instance != null; Instance.End("THE HOST HAS LEFT", night ? "The night ends here" : "The room is closed", Crew.Me.Farewell); }
        void End(string small, string big, string text, bool kept = false) { var e = kept && remembered != null ? remembered : Remember(); e.small = small; e.big = big; e.text = text; Ending = e; Forget(); remembered = null; Leave(); }
        Ending remembered;
        static Ending Remember()
        {
            var e = new Ending(); var g = GameDirector.Instance; if (g == null || g.State.Value == Phase.Lobby) return e; e.rows.Add(("Orders done", Mathf.Min(g.Current.Value, g.Orders.Value) + " of " + g.Orders.Value)); e.rows.Add(("The clock said", BoardView.Clock(g))); e.rows.Add(("Fooled him", g.Fooled.Value.ToString())); e.rows.Add(("Caught", g.Caught.Value.ToString())); return e;
        }

        void Fail(string why) { if (leaving) return; Message = why; Leave(); }
        public static void Leave() { if (Instance == null || Instance.leaving) return; var i = Instance; if (i.run != null) i.StopCoroutine(i.run); i.run = null; i.StartCoroutine(i.Out()); }
        IEnumerator Out()
        {
            leaving = true; loading = null; Loaded = 0; To(Step.Leaving); Cursor.lockState = CursorLockMode.None; yield return Goodbye(); net.Shutdown(); while (net.IsListening || net.ShutdownInProgress) yield return null; route?.Close(); route = null; note = "";
            if (SceneManager.GetActiveScene().name != Menu) { var op = SceneManager.LoadSceneAsync(Menu); while (!op.isDone) { Loaded = op.progress; yield return null; } } Crew.Me.Clear(); Alone = false; leaving = false; Loaded = 0; To(Step.None);
        }
        /// <summary>A last word, and a moment for it to arrive.</summary>
        IEnumerator Goodbye()
        {
            if (Alone || !net.IsListening || net.ShutdownInProgress || !Crew.Me.In) yield break; if (net.IsServer) { if (net.ConnectedClientsIds.Count < 2) yield break; Crew.Me.SayBye(Crew.NameOf(0) + " closed the room. The night lives on their computer, so it ends for everybody."); yield return new WaitForSecondsRealtime(0.5f); }
            else { bool over = Crew.Me.State.phase is Together.Over or Together.Room; if (over) Forget(); Crew.Me.Leaving(); yield return new WaitForSecondsRealtime(0.2f); }
        }
        /// <summary>Closing the window is also a way to leave, so the others hear about it at once.</summary>
        bool Quitting() { if (leaving || Alone || net == null || !net.IsListening || !Crew.Me.In || quit) return true; quit = true; StartCoroutine(Go()); return false; IEnumerator Go() { yield return Goodbye(); route?.Close(); net.Shutdown(); yield return new WaitForSecondsRealtime(0.1f); Application.Quit(); } }
        bool quit;

        // ---------- the way back ----------

        /// <summary>What proves to the host that you are you. It is written down, so it also works after the game or the computer crashed.</summary>
        [Serializable] public class Ticket { public string code = "", room = "", ticket = "", map = ""; public long when; }
        static Ticket saved; static bool looked; static string File_ => Path.Combine(Application.persistentDataPath, AutoTest.Runs ? "room-" + Card.Id + ".json" : "room.json");
        public static Ticket Saved { get { if (!looked) { looked = true; try { if (File.Exists(File_)) saved = JsonUtility.FromJson<Ticket>(File.ReadAllText(File_)); } catch (Exception) { } } return saved != null && saved.ticket.Length > 0 && DateTimeOffset.UtcNow.ToUnixTimeSeconds() - saved.when < 3 * 3600 ? saved : null; } }
        /// <summary>The code you came in with.</summary>
        static string joined = "";
        public static void Keep(string room, string ticket) { looked = true; saved = new Ticket { code = joined, room = room, ticket = ticket, map = Crew.Me.State.map, when = DateTimeOffset.UtcNow.ToUnixTimeSeconds() }; try { File.WriteAllText(File_, JsonUtility.ToJson(saved)); } catch (Exception e) { Debug.LogWarning("[Room] " + e.Message); } }
        public static void Forget() { looked = true; saved = null; try { if (File.Exists(File_)) File.Delete(File_); } catch (Exception) { } }
    }
}
