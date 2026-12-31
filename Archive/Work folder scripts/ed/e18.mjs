import {edit} from './rep.mjs';
edit('Scripts/Online/Route.cs',[
[`        void Tick(); void Close();`,`        void Tick(); void Close();
        /// <summary>Whether the line itself stands. That says nothing yet about the other side.</summary>
        bool Up(UnityTransport line);`],
[`Lobby listed; RoomCard card; bool dirty, busy, closed; float next, beat;
        static Task signing;`,`Lobby listed; RoomCard card; bool dirty, busy, closed; float next, beat;
        static Task signing;
        /// <summary>Some networks, such as those of schools and hotels, only let web pages through. Then the same relay is called like a web page, which is a little slower.</summary>
        public static bool Web = AutoTest.Arg("-msrelay") == "web";
        static void Lay(UnityTransport line, Func<RelayProtocol, RelayServerData> data) { line.UseWebSockets = Web; line.SetRelayServerData(data(Web ? RelayProtocol.WSS : RelayProtocol.DTLS)); }
        public bool Up(UnityTransport line) { ref var d = ref line.GetNetworkDriver(); return d.IsCreated && d.GetRelayConnectionStatus() == RelayConnectionStatus.Established; }`],
[`line.SetRelayServerData(a.ToRelayServerData(RelayProtocol.DTLS)); Debug.Log("[Room] relay in " + a.Region);`,`Lay(line, a.ToRelayServerData); Debug.Log("[Room] relay in " + a.Region + (Web ? ", as a web page" : ""));`],
[`line.SetRelayServerData(j.ToRelayServerData(RelayProtocol.DTLS)); }`,`Lay(line, j.ToRelayServerData); Debug.Log("[Room] relay in " + j.Region + (Web ? ", as a web page" : "")); }`],
[`line.SetConnectionData("127.0.0.1", port, test`,`line.UseWebSockets = false; line.SetConnectionData("127.0.0.1", port, test`],
[`line.SetConnectionData(ip, port); return Task.CompletedTask; }`,`line.UseWebSockets = false; line.SetConnectionData(ip, port); return Task.CompletedTask; }
        public bool Up(UnityTransport line) => true;`],
]);
edit('Scripts/Session.cs',[
[`            for (int k = 0; k < 2 && code == null; k++)
            {`,`            net.NetworkConfig.ConnectionData = Array.Empty<byte>(); bool open = false; for (int k = 0; k < 3 && !open; k++)
            {`],
[`if (!t.IsFaulted) { code = t.Result; break; } string why = Words(t.Exception); if (wish.lan) { Fail(why); yield break; }
                note =`,`if (!t.IsFaulted)
                {
                    code = t.Result; open = net.StartHost(); if (!open) { Fail("The room could not be opened. Is another one already running on this computer?"); yield break; } float begun = Time.realtimeSinceStartup; while (!route.Up(line) && net.IsListening && Time.realtimeSinceStartup < begun + 9f) yield return null; if (route.Up(line)) { Debug.Log("[Room] line stands after " + (Time.realtimeSinceStartup - begun).ToString("0.0") + " s"); break; }
                    Debug.LogWarning("[Room] the relay does not answer" + (NetRoute.Web ? "" : ", trying it as a web page")); open = false; yield return Quiet(); if (!NetRoute.Web) { NetRoute.Web = true; continue; }
                }
                string why = t.IsFaulted ? Words(t.Exception) : ""; if (wish.lan) { Fail(why); yield break; }
                note =`],
[`            net.NetworkConfig.ConnectionData = Array.Empty<byte>(); if (code == null || !net.StartHost()) { Fail("The room could not be opened. Is another one already running on this computer?"); yield break; }
`,`            if (!open) { Fail("The room could not be opened. Is this computer online?"); yield break; }
`],
[`Crew.Me.Enter(); net.SceneManager.OnSceneEvent += OnScene; while (!Crew.Me.In && !lost && net.IsListening && Time.realtimeSinceStartup < until) yield return null; if`,`Crew.Me.Enter(); net.SceneManager.OnSceneEvent += OnScene; float begun = Time.realtimeSinceStartup, up = -1; while (!Crew.Me.In && !lost && net.IsListening && Time.realtimeSinceStartup < until)
                        {
                            if (up < 0 && route.Up(line)) { up = Time.realtimeSinceStartup - begun; Debug.Log("[Room] line stands after " + up.ToString("0.0") + " s"); } if (up < 0 && !NetRoute.Web && Time.realtimeSinceStartup > begun + 9f) break; yield return null;
                        }
                        if`],
[`                        why = refused; net.Shutdown(true);`,`                        why = refused; Debug.Log("[Room] not in after " + (Time.realtimeSinceStartup - begun).ToString("0.0") + " s, line " + (up < 0 ? "never stood" : "stands") + ", lost " + lost + ", listening " + net.IsListening + ", connected " + net.IsConnectedClient + " " + why); net.Shutdown(true); if (up < 0 && refused.Length == 0 && !NetRoute.Web && !route.Lan) { NetRoute.Web = true; continue; }`],
]);
edit('Scripts/Online/Crew.cs',[[`answer.Approved = why == null; answer.Reason = why ?? ""; if (why != null) Debug.Log("[Room] refused: " + why);`,`answer.Approved = why == null; answer.Reason = why ?? ""; Debug.Log(why != null ? "[Room] refused: " + why : "[Room] somebody may come in");`]]);
