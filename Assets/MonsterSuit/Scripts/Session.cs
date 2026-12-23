using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MonsterSuit
{
    /// <summary>Starting, joining and leaving a night. The menu talks to this and to nothing else of the network.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Session : MonoBehaviour
    {
        public const ushort Port = 7777; public const string Menu = "Menu", Map01 = "Map01_CostumeWorks";
        public static Session Instance { get; private set; }
        /// <summary>What went wrong last, in words for the player.</summary>
        public static string Message = "";
        public static bool Busy { get; private set; }
        public static bool Alone { get; private set; }
        public static event Action Changed;
        /// <summary>How far the map has loaded, from 0 to 1.</summary>
        public static float Loaded { get; private set; }
        NetworkManager net; bool leaving;

        /// <summary>Makes sure the network, the picture and the screens exist, no matter which scene was started.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            string scene = SceneManager.GetActiveScene().name; if (scene != Menu && scene != Map01) return; Ensure();
            // Pressing Play right inside the map starts a night alone, which is quick for trying things out.
            if (scene == Map01 && !NetworkManager.Singleton.IsListening && !AutoTest.Runs) Host(true, false);
        }
        public static void Ensure()
        {
            if (Instance != null) return; var g = Instantiate(Resources.Load<GameObject>("Game")); g.name = "Game"; Instance = g.GetComponent<Session>(); Instance.net = g.GetComponent<NetworkManager>();
            var p = new GameObject("Picture").AddComponent<Picture>(); p.enabled = true; var u = new GameObject("Screens"); DontDestroyOnLoad(u); u.AddComponent<Screens>(); Instance.Listen();
        }

        void Listen()
        {
            net.ConnectionApprovalCallback = (ask, answer) => { bool room = net.ConnectedClientsIds.Count < (Alone ? 1 : 4) || ask.ClientNetworkId == NetworkManager.ServerClientId; answer.Approved = room; answer.CreatePlayerObject = false; answer.Reason = room ? "" : "This night already has four workers."; };
            net.OnClientDisconnectCallback += id => { if (leaving || net.IsServer) return; Fail(net.DisconnectReason is { Length: > 0 } r ? r : Loaded > 0 || Busy ? "The connection to the host was lost." : "No answer from that address."); }; net.OnTransportFailure += () => Fail("The network stopped working.");
        }

        static void Say(string message = null) { if (message != null) Message = message; Changed?.Invoke(); }

        /// <summary>Starts a night. Alone means nobody else can come in, and nothing is opened to the network.</summary>
        public static bool Host(bool alone, bool load = true)
        {
            Ensure(); Alone = alone; Message = ""; var t = Instance.net.GetComponent<UnityTransport>(); ushort port = AutoTest.Port > 0 ? AutoTest.Port : Port; t.SetConnectionData("127.0.0.1", port, alone || AutoTest.Runs ? "127.0.0.1" : "0.0.0.0"); Busy = true; Loaded = 0; if (!Instance.net.StartHost()) { Busy = false; Say("Could not start. Is another night already running on this computer?"); return false; }
            if (load) { Instance.net.SceneManager.OnSceneEvent += Instance.OnScene; Instance.net.SceneManager.LoadScene(Map01, LoadSceneMode.Single); } else { Busy = false; Loaded = 1; } Say(); return true;
        }

        public static bool Join(string address)
        {
            Ensure(); Alone = false; Message = ""; address = address.Trim(); ushort port = AutoTest.Port > 0 ? AutoTest.Port : Port; int colon = address.IndexOf(':'); if (colon > 0 && ushort.TryParse(address.Substring(colon + 1), out ushort p)) { port = p; address = address.Substring(0, colon); }
            if (address.Length == 0) address = "127.0.0.1"; if (!IPAddress.TryParse(address, out _)) { Say("That is not an address. It looks like 192.168.1.20"); return false; }
            Instance.net.GetComponent<UnityTransport>().SetConnectionData(address, port); Busy = true; Loaded = 0; if (!Instance.net.StartClient()) { Busy = false; Say("Could not connect."); return false; } Instance.net.SceneManager.OnSceneEvent += Instance.OnScene; Say(); return true;
        }

        AsyncOperation loading;
        void OnScene(SceneEvent e)
        {
            if (e.SceneEventType == SceneEventType.Load && e.ClientId == net.LocalClientId) { loading = e.AsyncOperation; Busy = true; Loaded = 0; Say(); }
            if (e.SceneEventType == SceneEventType.LoadComplete && e.ClientId == net.LocalClientId) { loading = null; Loaded = 1; StartCoroutine(Ready()); }
        }
        IEnumerator Ready() { float until = Time.unscaledTime + 8f; while (PlayerAvatar.Local == null && Time.unscaledTime < until) yield return null; yield return new WaitForSecondsRealtime(0.35f); Busy = false; Say(); }
        void Update() { if (loading != null) Loaded = Mathf.Clamp01(loading.progress / 0.9f); }

        void Fail(string why) { if (leaving) return; Message = why; Leave(); }
        public static void Leave() { if (Instance != null && !Instance.leaving) Instance.StartCoroutine(Instance.Out()); }
        IEnumerator Out()
        {
            leaving = true; Busy = true; Loaded = 0; Say(); Cursor.lockState = CursorLockMode.None; yield return null; if (net != null) net.Shutdown(); while (net != null && net.ShutdownInProgress) yield return null; if (SceneManager.GetActiveScene().name != Menu) { var op = SceneManager.LoadSceneAsync(Menu); while (!op.isDone) { Loaded = op.progress; yield return null; } } Busy = false; leaving = false; Loaded = 0; Say();
        }

        /// <summary>The address friends in the same network type in.</summary>
        public static string Address { get { try { foreach (var a in Dns.GetHostEntry(Dns.GetHostName()).AddressList) if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)) return a.ToString(); } catch (Exception) { } return "127.0.0.1"; } }
    }
}
