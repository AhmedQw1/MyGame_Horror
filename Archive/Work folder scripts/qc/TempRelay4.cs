using System; using System.Diagnostics; using System.Net.Http; using System.Text; using System.Text.RegularExpressions; using Unity.Networking.Transport; using Unity.Networking.Transport.Relay; using Debug = UnityEngine.Debug;
namespace MonsterSuit.EditorTools
{
    public static class TempRelay
    {
        static readonly HttpClient web = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        static string Post(string url, string body, string token) { var m = new HttpRequestMessage(HttpMethod.Post, url) { Content = new StringContent(body, Encoding.UTF8, "application/json") }; m.Headers.Add("ProjectId", UnityEditor.CloudProjectSettings.projectId is { Length: > 0 } p ? p : UnityEngine.Application.cloudProjectId); if (token != null) m.Headers.Add("Authorization", "Bearer " + token); return web.SendAsync(m).Result.Content.ReadAsStringAsync().Result; }
        static string Sign() => Regex.Match(Post("https://player-auth.services.api.unity.com/v1/authentication/anonymous", "{}", null), "\"idToken\":\"([^\"]+)").Groups[1].Value;
        static byte[] B(string j, string f) { var m = Regex.Match(j, "\"" + f + "\":\"([^\"]+)"); return m.Success ? Convert.FromBase64String(m.Groups[1].Value) : null; }
        static RelayServerData Data(string j, string kind) { var e = Regex.Match(j, "\\{[^{}]*\"connectionType\":\"" + kind + "\"[^{}]*\\}").Value; var c = B(j, "connectionData"); return new RelayServerData(Regex.Match(e, "\"host\":\"([^\"]+)").Groups[1].Value, ushort.Parse(Regex.Match(e, "\"port\":(\\d+)").Groups[1].Value), B(j, "allocationIdBytes"), c, B(j, "hostConnectionData") ?? c, B(j, "key"), kind != "udp", kind == "wss"); }
        static NetworkDriver Make(RelayServerData d, int beat, bool ws) { var s = new NetworkSettings(); s.WithNetworkConfigParameters(connectTimeoutMS: 700, maxConnectAttempts: 30, disconnectTimeoutMS: 12000, heartbeatTimeoutMS: beat); s.WithRelayParameters(ref d, beat); return ws ? NetworkDriver.Create(new WebSocketNetworkInterface(), s) : NetworkDriver.Create(new UDPNetworkInterface(), s); }
        class Pair { public string kind; public NetworkDriver host, friend; public NetworkConnection line, got; public double hostUp = -1, up = -1, on = -1, broke = -1, gap; public int sent, back; public System.Collections.Generic.List<double> trip = new System.Collections.Generic.List<double>(); public double next, last; public string from; }
        public static void Go()
        {
            string a = Sign(), b = Sign(); const string U = "https://relay-allocations.services.api.unity.com/v1/"; var all = new System.Collections.Generic.List<Pair>(); var w = Stopwatch.StartNew();
            for (int k = 0; k < 24; k++) try
            {
                string kind = k % 3 == 0 ? "dtls" : k % 3 == 1 ? "udp" : "wss"; var j = Post(U + "allocate", "{\"maxConnections\":5,\"region\":\"asia-south1\"}", a); var id = Regex.Match(j, "\"allocationId\":\"([^\"]+)").Groups[1].Value; var code = Regex.Match(Post(U + "joincode", "{\"allocationId\":\"" + id + "\"}", a), "\"joinCode\":\"([^\"]+)").Groups[1].Value;
                var h = Data(j, kind); var p = new Pair { kind = kind, from = h.Endpoint.ToString(), host = Make(h, 500, kind == "wss") }; p.host.Bind(NetworkEndpoint.AnyIpv4); p.host.Listen(); var f = Data(Post(U + "join", "{\"joinCode\":\"" + code + "\"}", b), kind); p.friend = Make(f, 500, kind == "wss"); p.friend.Bind(NetworkEndpoint.AnyIpv4); all.Add(p); foreach (var q in all) Step(q, w.Elapsed.TotalSeconds, false); p.gap = w.Elapsed.TotalSeconds; p.line = p.friend.Connect(f.Endpoint);
            } catch (Exception e) { Debug.Log("[Relay] " + k + " " + e.GetBaseException().Message); }
            Debug.Log("[Relay] " + all.Count + " pairs after " + w.Elapsed.TotalSeconds.ToString("0") + " s"); double end = w.Elapsed.TotalSeconds + 50; while (w.Elapsed.TotalSeconds < end) { foreach (var p in all) Step(p, w.Elapsed.TotalSeconds, true); System.Threading.Thread.Sleep(8); }
            foreach (var p in all) { p.trip.Sort(); double Q(double q) => p.trip.Count == 0 ? -1 : p.trip[(int)(q * (p.trip.Count - 1))]; Debug.Log("[Relay] RESULT " + p.kind + " at " + p.from + ": host line " + (p.hostUp < 0 ? "never" : "up") + ", friend line " + (p.up < 0 ? "never" : "up") + ", met after " + (p.on < 0 ? "never" : (p.on - p.gap).ToString("0.0")) + (p.broke > 0 ? ", BROKE after " + (p.broke - p.gap).ToString("0") : "") + ", trip " + (Q(0.5) * 1000).ToString("0") + " ms, slow " + (Q(0.95) * 1000).ToString("0") + " ms, lost " + (p.sent == 0 ? 0 : 100f * (p.sent - p.back) / p.sent).ToString("0.0") + " % of " + p.sent); p.host.Dispose(); p.friend.Dispose(); }
        }
        static void Step(Pair p, double t, bool talk)
        {
            p.host.ScheduleUpdate().Complete(); p.friend.ScheduleUpdate().Complete(); if (p.hostUp < 0 && p.host.GetRelayConnectionStatus() == RelayConnectionStatus.Established) p.hostUp = t; if (p.up < 0 && p.friend.GetRelayConnectionStatus() == RelayConnectionStatus.Established) p.up = t; var n = p.host.Accept(); if (n.IsCreated) p.got = n;
            NetworkEvent.Type e; while (p.got.IsCreated && (e = p.host.PopEventForConnection(p.got, out var r)) != NetworkEvent.Type.Empty) { if (e == NetworkEvent.Type.Data) { double v = r.ReadDouble(); p.host.BeginSend(p.got, out var s); s.WriteDouble(v); p.host.EndSend(s); } else if (e == NetworkEvent.Type.Disconnect) { if (p.broke < 0) p.broke = t; p.got = default; } }
            while (p.line.IsCreated && (e = p.friend.PopEventForConnection(p.line, out var r)) != NetworkEvent.Type.Empty) { if (e == NetworkEvent.Type.Connect) p.on = t; else if (e == NetworkEvent.Type.Data) { p.back++; p.trip.Add(t - r.ReadDouble()); } else if (e == NetworkEvent.Type.Disconnect) { if (p.broke < 0) p.broke = t; p.line = default; } }
            if (talk && p.on > 0 && p.broke < 0 && t > p.next) { p.next = t + 0.05; p.sent++; p.friend.BeginSend(p.line, out var s); s.WriteDouble(t); for (int i = 0; i < 20; i++) s.WriteInt(i); p.friend.EndSend(s); }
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
