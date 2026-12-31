import {edit} from './rep.mjs';
edit('Scripts/Online/Route.cs',[
[`using Unity.Services.Lobbies.Models;
`,`using Unity.Services.Lobbies.Models;
using Unity.Services.Qos;
`],
[`        public static bool Web = AutoTest.Arg("-msrelay") == "web";
        static void Lay(UnityTransport line, Func<RelayProtocol, RelayServerData> data) { line.UseWebSockets = Web;`,`        public static bool Web = AutoTest.Arg("-msrelay") == "web";
        static Task measuring; static float measured = -9999f; static string near;
        /// <summary>
        /// Looks how good this internet line is before anybody waits for it: about a hundred tiny questions to all relays. The fast way of sending loses what the line loses.
        /// On a line that drops much, the way of web pages is better, because it asks again for everything that is missing.
        /// </summary>
        public static Task Measure()
        {
            if (measuring != null && (!measuring.IsCompleted || Time.realtimeSinceStartup - measured < 600f)) return measuring; return measuring = Go();
            async Task Go()
            {
                try
                {
                    await Sign(); var all = await QosService.Instance.GetSortedRelayQosResultsAsync(null); float sum = 0; foreach (var r in all) sum += Mathf.Clamp01(r.PacketLossPercent); if (all.Count == 0) return; near = all[0].Region; float lost = sum / all.Count; Debug.Log("[Room] this line: nearest relay " + near + ", " + all[0].AverageLatencyMs + " ms, " + (lost * 100f).ToString("0") + " % lost in " + all.Count + " places"); if (lost > 0.07f && lost < 0.95f && AutoTest.Arg("-msrelay") != "fast") Web = true;
                }
                catch (Exception e) { Debug.LogWarning("[Room] the line could not be measured: " + e.Message); }
                finally { measured = Time.realtimeSinceStartup; }
            }
        }
        static void Lay(UnityTransport line, Func<RelayProtocol, RelayServerData> data) { line.UseWebSockets = Web; line.MaxConnectAttempts = 40;`],
[`            var a = await Try(async () => { await Sign(); return await RelayService.Instance.CreateAllocationAsync(5); });`,`            await Task.WhenAny(Measure(), Task.Delay(7000)); var a = await Try(async () => { await Sign(); return await RelayService.Instance.CreateAllocationAsync(5, near); });`],
[`public async Task Find(UnityTransport line, string code) { var j`,`public async Task Find(UnityTransport line, string code) { await Task.WhenAny(Measure(), Task.Delay(4000)); var j`],
[`line.UseWebSockets = false; line.SetConnectionData("127.0.0.1", port, test`,`line.UseWebSockets = false; line.MaxConnectAttempts = 12; line.SetConnectionData("127.0.0.1", port, test`],
[`line.UseWebSockets = false; line.SetConnectionData(ip, port);`,`line.UseWebSockets = false; line.MaxConnectAttempts = 12; line.SetConnectionData(ip, port);`],
]);
edit('Scripts/Session.cs',[
[`if (up < 0 && !NetRoute.Web && Time.realtimeSinceStartup > begun + 9f) break; yield return null;`,`if (!route.Lan && !NetRoute.Web && !net.IsApproved && Time.realtimeSinceStartup > begun + 10f) break; yield return null;`],
[`if (up < 0 && refused.Length == 0 && !NetRoute.Web && !route.Lan) { NetRoute.Web = true; continue; }`,`if (refused.Length == 0 && !NetRoute.Web && !route.Lan) { NetRoute.Web = true; continue; }`],
[`Debug.Log("[Room] the line broke, trying to come back"); remembered`,`Debug.Log("[Room] the line broke, trying to come back"); if (route is NetRoute) NetRoute.Web = true; remembered`],
]);
