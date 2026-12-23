using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Qos;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using RelayProtocol = Unity.Services.Multiplayer.RelayProtocol;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>What strangers and friends see of a room before they are in it.</summary>
    [Serializable]
    public class RoomCard
    {
        public string code = "", host = "", map = "", key = ""; public int level = 1, players = 1, cap = 4, phase; public bool open, late = true, lan; public int port;
        public bool Fits => key == Stamp.Key; public bool Full => players >= cap;
    }

    /// <summary>Something went wrong on the way, in words for the player. Gone means that trying again cannot help.</summary>
    public class RouteError : Exception { public readonly bool gone; public RouteError(string say, bool gone = false) : base(say) => this.gone = gone; }

    /// <summary>
    /// A way to reach each other. The rest of the game does not know which one is used, so another one, such as Steam, is one more class like these two.
    /// </summary>
    public interface IRoute
    {
        bool Lan { get; }
        /// <summary>Gets the line ready for a host and gives back the code that friends type in.</summary>
        Task<string> Open(UnityTransport line, RoomCard card);
        /// <summary>Gets the line ready for someone who has a code.</summary>
        Task Find(UnityTransport line, string code);
        /// <summary>The public rooms right now.</summary>
        Task<List<RoomCard>> List();
        /// <summary>Something on the card changed: players, map, or whether the room is public.</summary>
        void Tell(RoomCard card);
        void Tick(); void Close();
        /// <summary>Whether the line itself stands. That says nothing yet about the other side.</summary>
        bool Up(UnityTransport line);
    }

    // ---------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Over the internet. Both sides call a relay server of Unity, so nobody has to open a port and nobody sees the address of anybody else.
    /// A private room exists only as its code. A public one is also written into a list that everybody can ask for.
    /// </summary>
    public class NetRoute : IRoute
    {
        public bool Lan => false; public string Warning = ""; Lobby listed; RoomCard card; bool dirty, busy, closed; float next, beat;
        static Task signing;
        /// <summary>Some networks, such as those of schools and hotels, only let web pages through. Then the same relay is called like a web page, which is a little slower.</summary>
        public static bool Web = AutoTest.Arg("-msrelay") == "web";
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
                    await Sign(); var all = await QosService.Instance.GetSortedRelayQosResultsAsync(null); float sum = 0; int n = 0; foreach (var r in all) if (r.PacketLossPercent <= 1f) { sum += r.PacketLossPercent; n++; } if (n == 0) return; near = all[0].Region; float lost = sum / n; Debug.Log("[Room] this line: nearest relay " + near + ", " + all[0].AverageLatencyMs + " ms, " + (lost * 100f).ToString("0") + " % lost in " + all.Count + " places"); if (lost > 0.07f && lost < 0.95f && AutoTest.Arg("-msrelay") != "fast") Web = true;
                }
                catch (Exception e) { Debug.LogWarning("[Room] the line could not be measured: " + e.Message); }
                finally { measured = Time.realtimeSinceStartup; }
            }
        }
        static void Lay(UnityTransport line, Func<RelayProtocol, RelayServerData> data) { line.UseWebSockets = Web; line.MaxConnectAttempts = 40; line.SetRelayServerData(data(Web ? RelayProtocol.WSS : RelayProtocol.DTLS)); }
        public bool Up(UnityTransport line) { ref var d = ref line.GetNetworkDriver(); return d.IsCreated && d.GetRelayConnectionStatus() == RelayConnectionStatus.Established; }

        /// <summary>Without a name or an account: the game only gets a number, and only when somebody opens or looks for a room.</summary>
        static Task Sign()
        {
            if (signing != null && !signing.IsFaulted && !signing.IsCanceled) return signing; return signing = Go();
            async Task Go() { if (UnityServices.State != ServicesInitializationState.Initialized) { var o = new InitializationOptions(); string p = AutoTest.Arg("-msid"); if (p != null) o.SetProfile(p); await UnityServices.InitializeAsync(o); } if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync(); }
        }

        /// <summary>No step may hang forever, and no player should ever read an error of a machine.</summary>
        static async Task<T> Try<T>(Func<Task<T>> step, string gone = null)
        {
            try { var work = step(); if (await Task.WhenAny(work, Task.Delay(16000)) != work) { _ = work.ContinueWith(t => _ = t.Exception); throw new RouteError("The room service does not answer. Is this computer online?"); } return await work; }
            catch (RouteError) { throw; }
            catch (RelayServiceException e) { Debug.LogWarning("[Room] relay: " + e.Reason + " " + e.Message); if (e.Reason is RelayExceptionReason.JoinCodeNotFound or RelayExceptionReason.EntityNotFound or RelayExceptionReason.AllocationNotFound or RelayExceptionReason.InvalidRequest or RelayExceptionReason.InvalidArgument) throw new RouteError(gone ?? "There is no room with this code. It may have been closed.", true); throw new RouteError(e.Reason == RelayExceptionReason.RateLimited ? "Too many tries in a short time. Wait a moment." : "The room service does not answer. Is this computer online?"); }
            catch (LobbyServiceException e) { Debug.LogWarning("[Room] list: " + e.Reason + " " + e.Message); throw new RouteError(e.Reason == LobbyExceptionReason.RateLimited ? "Too many tries in a short time. Wait a moment." : "The list of public rooms does not answer."); }
            catch (Exception e) { Debug.LogWarning("[Room] service: " + e.GetType().Name + " " + e.Message); signing = null; throw new RouteError("The room service does not answer. Is this computer online?"); }
        }

        public async Task<string> Open(UnityTransport line, RoomCard c)
        {
            // One place more than friends fit in: someone who comes back is let in before the old line is found dead.
            await Task.WhenAny(Measure(), Task.Delay(7000)); var a = await Try(async () => { await Sign(); return await RelayService.Instance.CreateAllocationAsync(5, near); }); string code = await Try(() => RelayService.Instance.GetJoinCodeAsync(a.AllocationId)); Lay(line, a.ToRelayServerData); Debug.Log("[Room] relay in " + a.Region + (Web ? ", as a web page" : "")); Tell(c); return code;
        }
        public async Task Find(UnityTransport line, string code) { await Task.WhenAny(Measure(), Task.Delay(4000)); var j = await Try(async () => { await Sign(); return await RelayService.Instance.JoinAllocationAsync(code); }); Lay(line, j.ToRelayServerData); Debug.Log("[Room] relay in " + j.Region + (Web ? ", as a web page" : "")); }

        public async Task<List<RoomCard>> List()
        {
            var q = await Try(async () => { await Sign(); return await LobbyService.Instance.QueryLobbiesAsync(new QueryLobbiesOptions { Count = 25, Filters = new List<QueryFilter> { new QueryFilter(QueryFilter.FieldOptions.S1, Stamp.Key, QueryFilter.OpOptions.EQ), new QueryFilter(QueryFilter.FieldOptions.N1, "0", QueryFilter.OpOptions.GT) }, Order = new List<QueryOrder> { new QueryOrder(false, QueryOrder.FieldOptions.Created) } }); });
            var all = new List<RoomCard>(); foreach (var l in q.Results) if (l.Data != null && l.Data.TryGetValue("card", out var d)) try { var c = JsonUtility.FromJson<RoomCard>(d.Value); if (c != null && !string.IsNullOrEmpty(c.code) && c.code.Length < 13) { c.host = Names.Clean(c.host); all.Add(c); } } catch (Exception) { } return all;
        }

        public void Tell(RoomCard c) { card = c; dirty = true; }
        public void Tick() { if (closed || busy || card == null) return; float t = Time.realtimeSinceStartup; if (dirty && t > next && !string.IsNullOrEmpty(card.code)) { dirty = false; next = t + 2.5f; _ = Write(); } else if (listed != null && t > beat) { beat = t + 14f; _ = Beat(); } }
        async Task Beat() { try { await LobbyService.Instance.SendHeartbeatPingAsync(listed.Id); } catch (Exception e) { Debug.LogWarning("[Room] list: " + e.Message); listed = null; dirty = true; } }
        async Task Write()
        {
            busy = true; try
            {
                bool show = card.open; if (!show) { if (listed != null) { var old = listed; listed = null; await LobbyService.Instance.DeleteLobbyAsync(old.Id); } return; }
                bool room = !card.Full && (card.phase == 0 || card.late && card.phase == 2); var data = new Dictionary<string, DataObject> { ["card"] = new DataObject(DataObject.VisibilityOptions.Public, JsonUtility.ToJson(card)), ["key"] = new DataObject(DataObject.VisibilityOptions.Public, card.key, DataObject.IndexOptions.S1), ["free"] = new DataObject(DataObject.VisibilityOptions.Public, (room ? card.cap - card.players : 0).ToString(), DataObject.IndexOptions.N1) };
                if (listed == null) { listed = await LobbyService.Instance.CreateLobbyAsync("Monster Suit", 4, new CreateLobbyOptions { IsPrivate = false, Data = data }); beat = Time.realtimeSinceStartup + 14f; } else await LobbyService.Instance.UpdateLobbyAsync(listed.Id, new UpdateLobbyOptions { Data = data }); Warning = ""; if (closed) { var old = listed; listed = null; await LobbyService.Instance.DeleteLobbyAsync(old.Id); }
            }
            catch (Exception e) { Debug.LogWarning("[Room] list: " + e.Message); Warning = "The public list does not answer. Friends can still join with the code."; listed = null; dirty = !closed; next = Time.realtimeSinceStartup + 12f; }
            finally { busy = false; }
        }
        public void Close() { closed = true; if (listed == null || busy) return; var old = listed; listed = null; _ = Gone(); async Task Gone() { try { await LobbyService.Instance.DeleteLobbyAsync(old.Id); } catch (Exception) { } } }
    }

    // ---------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// In the same home network, without the internet. The code of such a room is simply the address of the host, written shorter.
    /// Public rooms answer when somebody in the network calls out for them.
    /// </summary>
    public class LanRoute : IRoute
    {
        public bool Lan => true; const string Call = "MONSTERSUIT?", Digits = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; RoomCard card; UdpClient ear;
        public static int CallPort => int.TryParse(AutoTest.Arg("-mslanport"), out int p) ? p : 47770;

        public Task<string> Open(UnityTransport line, RoomCard c)
        {
            ushort port = AutoTest.Port > 0 ? AutoTest.Port : Session.Port; bool test = AutoTest.Runs; var me = test ? IPAddress.Loopback : Address; if (me == null) throw new RouteError("This computer is in no network, so nobody could join. You can still play alone.");
            line.UseWebSockets = false; line.MaxConnectAttempts = 12; line.SetConnectionData("127.0.0.1", port, test ? "127.0.0.1" : "0.0.0.0"); card = c; c.port = port; c.lan = true; try { ear = new UdpClient { ExclusiveAddressUse = false }; ear.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true); ear.Client.Bind(new IPEndPoint(test ? IPAddress.Loopback : IPAddress.Any, CallPort)); ear.Client.Blocking = false; } catch (Exception e) { Debug.LogWarning("[Room] cannot answer in the network: " + e.Message); ear = null; }
            return Task.FromResult(Code(me, port));
        }
        public Task Find(UnityTransport line, string code) { var (ip, port) = Read(code); if (ip == null) throw new RouteError("That is not a code or an address.", true); line.UseWebSockets = false; line.MaxConnectAttempts = 12; line.SetConnectionData(ip, port); return Task.CompletedTask; }
        public bool Up(UnityTransport line) => true;

        /// <summary>Calls out into every network this computer is in and collects the answers for a moment.</summary>
        public async Task<List<RoomCard>> List()
        {
            var all = new List<RoomCard>(); var seen = new HashSet<string>(); UdpClient u = null; try
            {
                u = new UdpClient(0) { EnableBroadcast = true }; u.Client.Blocking = false; var ask = Encoding.UTF8.GetBytes(Call + Stamp.Protocol); var to = new List<IPAddress> { IPAddress.Loopback }; if (!AutoTest.Runs) { to.Add(IPAddress.Broadcast); to.AddRange(Everybody()); }
                for (int k = 0; k < 3; k++) { foreach (var a in to) try { u.Send(ask, ask.Length, new IPEndPoint(a, CallPort)); } catch (SocketException) { } for (int w = 0; w < 6; w++) { await Task.Delay(40); while (u.Available > 0) { var from = new IPEndPoint(IPAddress.Any, 0); byte[] b; try { b = u.Receive(ref from); } catch (SocketException) { break; } if (b.Length > 1200) continue; RoomCard c = null; try { c = JsonUtility.FromJson<RoomCard>(Encoding.UTF8.GetString(b)); } catch (Exception) { } if (c == null || c.port <= 0 || c.port > 65535) continue; c.lan = true; c.host = Names.Clean(c.host); c.code = Code(from.Address, (ushort)c.port); if (seen.Add(c.code)) all.Add(c); } } }
            }
            catch (Exception e) { Debug.LogWarning("[Room] cannot call into the network: " + e.Message); } finally { u?.Close(); } return all;
        }

        public void Tell(RoomCard c) => card = c;
        public void Tick()
        {
            if (ear == null || card == null) return; for (int i = 0; i < 8; i++) try { if (ear.Available <= 0) return; var from = new IPEndPoint(IPAddress.Any, 0); var b = ear.Receive(ref from); if (!card.open || b.Length > 40 || !Encoding.UTF8.GetString(b).StartsWith(Call, StringComparison.Ordinal)) continue; var c = Encoding.UTF8.GetBytes(JsonUtility.ToJson(card)); ear.Send(c, c.Length, from); } catch (SocketException) { }
        }
        public void Close() { ear?.Close(); ear = null; card = null; }

        // ---------- addresses ----------

        /// <summary>The address of this computer in the network that also leads to the internet, or in any other.</summary>
        public static IPAddress Address
        {
            get
            {
                IPAddress any = null; try { foreach (var n in NetworkInterface.GetAllNetworkInterfaces()) { if (n.OperationalStatus != OperationalStatus.Up || n.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue; var p = n.GetIPProperties(); bool way = false; foreach (var g in p.GatewayAddresses) if (g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any)) way = true; foreach (var a in p.UnicastAddresses) { if (a.Address.AddressFamily != AddressFamily.InterNetwork || a.Address.ToString().StartsWith("169.254")) continue; if (way) return a.Address; any ??= a.Address; } } } catch (Exception) { } return any;
            }
        }
        static List<IPAddress> Everybody() { var l = new List<IPAddress>(); try { foreach (var n in NetworkInterface.GetAllNetworkInterfaces()) { if (n.OperationalStatus != OperationalStatus.Up || n.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue; foreach (var a in n.GetIPProperties().UnicastAddresses) { if (a.Address.AddressFamily != AddressFamily.InterNetwork || a.IPv4Mask == null) continue; var b = a.Address.GetAddressBytes(); var m = a.IPv4Mask.GetAddressBytes(); for (int i = 0; i < 4; i++) b[i] |= (byte)~m[i]; l.Add(new IPAddress(b)); } } } catch (Exception) { } return l; }

        /// <summary>Codes of the internet have six signs. These have eight, or eleven when the port is not the usual one.</summary>
        public static string Code(IPAddress a, ushort port)
        {
            var b = a.GetAddressBytes(); ulong v = (ulong)b[0] << 24 | (ulong)b[1] << 16 | (ulong)b[2] << 8 | b[3]; int n = 7; if (port != Session.Port) { v = v << 16 | port; n = 10; } var s = new char[n + 1]; s[0] = 'L'; for (int i = n; i > 0; i--) { s[i] = Digits[(int)(v & 31)]; v >>= 5; } return new string(s);
        }
        public static (string ip, ushort port) Read(string code)
        {
            code = (code ?? "").Trim(); if (Invite.IsAddress(code)) { ushort p = Session.Port; int at = code.IndexOf(':'); if (at > 0) { if (!ushort.TryParse(code.Substring(at + 1), out p)) return (null, 0); code = code.Substring(0, at); } return IPAddress.TryParse(code, out var ip) && ip.AddressFamily == AddressFamily.InterNetwork && code.Split('.').Length == 4 ? (ip.ToString(), p) : (null, 0); }
            if (!Is(code)) return (null, 0); ulong v = 0; for (int i = 1; i < code.Length; i++) v = v << 5 | (uint)Digits.IndexOf(code[i]); ushort port = Session.Port; if (code.Length == 11) { port = (ushort)(v & 65535); v >>= 16; } return ((v >> 24 & 255) + "." + (v >> 16 & 255) + "." + (v >> 8 & 255) + "." + (v & 255), port);
        }
        public static bool Is(string code) { if (code == null) return false; if (Invite.IsAddress(code)) return true; if (code.Length != 8 && code.Length != 11 || code[0] != 'L') return false; for (int i = 1; i < code.Length; i++) if (Digits.IndexOf(code[i]) < 0) return false; return true; }
    }
}
