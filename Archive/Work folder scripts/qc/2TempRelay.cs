using System; using System.Diagnostics; using System.Net.Http; using System.Text; using System.Text.RegularExpressions; using Unity.Networking.Transport; using Unity.Networking.Transport.Relay; using Debug = UnityEngine.Debug;
namespace MonsterSuit.EditorTools
{
    public static class TempRelay
    {
        static int slow = 1000, tries = 60; static readonly HttpClient web = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        static string Post(string url, string body, string token) { var m = new HttpRequestMessage(HttpMethod.Post, url) { Content = new StringContent(body, Encoding.UTF8, "application/json") }; m.Headers.Add("ProjectId", UnityEditor.CloudProjectSettings.projectId is { Length: > 0 } p ? p : UnityEngine.Application.cloudProjectId); if (token != null) m.Headers.Add("Authorization", "Bearer " + token); return web.SendAsync(m).Result.Content.ReadAsStringAsync().Result; }
        static string Sign() => Regex.Match(Post("https://player-auth.services.api.unity.com/v1/authentication/anonymous", "{}", null), "\"idToken\":\"([^\"]+)").Groups[1].Value;
        static byte[] B(string j, string f) { var m = Regex.Match(j, "\"" + f + "\":\"([^\"]+)"); return m.Success ? Convert.FromBase64String(m.Groups[1].Value) : null; }
        static RelayServerData Data(string j, string kind) { var e = Regex.Match(j, "\\{[^{}]*\"connectionType\":\"" + kind + "\"[^{}]*\\}").Value; var c = B(j, "connectionData"); return new RelayServerData(Regex.Match(e, "\"host\":\"([^\"]+)").Groups[1].Value, ushort.Parse(Regex.Match(e, "\"port\":(\\d+)").Groups[1].Value), B(j, "allocationIdBytes"), c, B(j, "hostConnectionData") ?? c, B(j, "key"), kind != "udp", kind == "wss"); }
        static NetworkDriver Make(RelayServerData d, int beat, bool ws) { var s = new NetworkSettings(); s.WithNetworkConfigParameters(connectTimeoutMS: slow, maxConnectAttempts: tries, disconnectTimeoutMS: 12000, heartbeatTimeoutMS: beat); s.WithRelayParameters(ref d, beat); return ws ? NetworkDriver.Create(new WebSocketNetworkInterface(), s) : NetworkDriver.Create(new UDPNetworkInterface(), s); }
        public static void Go()
        {
            string a = Sign(), b = Sign(); Debug.Log("[Relay] signed in " + (a.Length > 0) + " " + (b.Length > 0));
            slow = 700; tries = 12; foreach (var (x, y, region, kind, beat) in new[] { (a, b, "asia-south1", "dtls", 500), (a, a, "asia-south1", "dtls", 500), (a, b, "asia-south1", "dtls", 500) }) try { Debug.Log("[Relay] same player: " + (x == y)); One(x, y, region, kind, beat); } catch (Exception e) { Debug.Log("[Relay] " + region + " " + kind + " " + beat + ": " + e.GetBaseException().Message); }
        }
        static void One(string a, string b, string region, string kind, int beat)
        {
            const string U = "https://relay-allocations.services.api.unity.com/v1/"; var j = Post(U + "allocate", "{\"maxConnections\":5,\"region\":\"" + region + "\"}", a); var id = Regex.Match(j, "\"allocationId\":\"([^\"]+)").Groups[1].Value; var code = Regex.Match(Post(U + "joincode", "{\"allocationId\":\"" + id + "\"}", a), "\"joinCode\":\"([^\"]+)").Groups[1].Value;
            var host = Make(Data(j, kind), beat, kind == "wss"); host.Bind(NetworkEndpoint.AnyIpv4); host.Listen(); var w = Stopwatch.StartNew(); double up = -1, cup = -1, on = -1; while (w.Elapsed.TotalSeconds < 6) { host.ScheduleUpdate().Complete(); if (up < 0 && host.GetRelayConnectionStatus() == RelayConnectionStatus.Established) { up = w.Elapsed.TotalSeconds; break; } System.Threading.Thread.Sleep(15); }
            for (int i = 0; i < 160; i++) { host.ScheduleUpdate().Complete(); System.Threading.Thread.Sleep(15); } // as in the game, friends come some seconds later
            var k = Post(U + "join", "{\"joinCode\":\"" + code + "\"}", b); var d = Data(k, kind); var friend = Make(d, beat, kind == "wss"); friend.Bind(NetworkEndpoint.AnyIpv4); var line = friend.Connect(d.Endpoint); NetworkConnection got = default; w.Restart(); string end = "";
            while (w.Elapsed.TotalSeconds < 9) { host.ScheduleUpdate().Complete(); friend.ScheduleUpdate().Complete(); var n = host.Accept(); if (n.IsCreated) got = n; if (cup < 0 && friend.GetRelayConnectionStatus() == RelayConnectionStatus.Established) cup = w.Elapsed.TotalSeconds; if (friend.PopEventForConnection(line, out _) == NetworkEvent.Type.Connect) { on = w.Elapsed.TotalSeconds; } if (on > 0 && got.IsCreated) break; System.Threading.Thread.Sleep(15); }
            end = host.GetRelayConnectionStatus() + "/" + friend.GetRelayConnectionStatus(); Debug.Log($"[Relay] RESULT {region} {kind} beat {beat}: code {code.Length} signs, host line after {up:0.0} s, friend line after {cup:0.0} s, connected after {on:0.0} s, host accepted {got.IsCreated}, now {end}"); host.Dispose(); friend.Dispose();
        }
    }
}
