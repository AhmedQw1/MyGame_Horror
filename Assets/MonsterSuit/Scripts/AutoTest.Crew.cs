using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The part of the automatic test that plays together. Every copy of the game gets a small script, such as
    /// -msdo "open lan; wait players 3; start; wait night; bot; wait 60; leave". The copies wait for each other with files in the folder -mscrew.
    /// </summary>
    public partial class AutoTest
    {
        string Shared(string name) => Path.Combine(Arg("-mscrew") ?? Application.persistentDataPath, name);
        static int Whole(string s, int or) => int.TryParse(s, out int v) ? v : or;
        static float Real(string s, float or) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : or;
        bool failed; void Check(bool ok, string what) { if (!ok) failed = true; Log((ok ? "OK " : "FAILED ") + what); }

        IEnumerator Do(string script)
        {
            if (Arg("-msfps") != null) Application.targetFrameRate = int.Parse(Arg("-msfps")); if (Arg("-mssync") != null) StartCoroutine(Sync()); Crew.Moved += (who, back) => Log("NEWS " + who + (back ? " is back" : " dropped out")); Session.Changed += () => { if (Session.Message != told) { told = Session.Message; if (told.Length > 0) Log("MESSAGE " + told); } };
            foreach (var raw in script.Split(';')) { var w = raw.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries); if (w.Length == 0) continue; Log("DO " + raw.Trim()); yield return One(w); }
            if (Arg("-msdo") != null) Log(failed ? "SCRIPT FAILED" : "SCRIPT OK");
        }
        string told = "";

        IEnumerator One(string[] w)
        {
            string A(int i) => i < w.Length ? w[i] : ""; string After(string word) { int i = Array.IndexOf(w, word); return i >= 0 && i + 1 < w.Length ? w[i + 1] : null; } bool Has(string word) => Array.IndexOf(w, word) >= 0; me = PlayerAvatar.Local; g = GameDirector.Instance;
            switch (w[0])
            {
                case "open":
                    Session.OpenRoom(new RoomState { lan = Has("lan"), open = Has("public"), late = !Has("nolate"), ears = !Has("noears"), cap = Whole(After("cap"), 4), map = Maps.Get(After("map") ?? "costume-works").id, level = (Level)Whole(After("level"), 1) }); yield return Idle(40f); Check(Crew.Me.In, "room open, code " + Crew.Me.State.code + " " + Session.Message + " " + Session.Warning); if (Crew.Me.In) { string p = Shared("code.txt"); File.WriteAllText(p + ".new", Crew.Me.State.code); if (File.Exists(p)) File.Delete(p); File.Move(p + ".new", p); } break;
                case "join": case "refused":
                    {
                        // join [address]: refused means that the host is expected to say no
                        string code = w[0] == "join" ? A(1) : After("code") ?? ""; if (code == "") { for (float t = 0; !File.Exists(Shared("code.txt")) && t < 90f; t += 0.2f) yield return new WaitForSecondsRealtime(0.2f); code = File.ReadAllText(Shared("code.txt")); } if (Arg("-msvia") != null && LanRoute.Is(code)) code = "127.0.0.1:" + Arg("-msvia"); float from = Time.realtimeSinceStartup; Session.Join(code); yield return Idle(100f); string took = " after " + N(Time.realtimeSinceStartup - from) + " s";
                        if (w[0] == "join") Check(Crew.Me.In, "joined as number " + Crew.Me.MyNumber + " in " + Crew.Me.State.phase + took + " " + Session.Message); else Check(!Crew.Me.In && Session.Message.Length > 0, "refused" + took + ": " + Session.Message); break;
                    }
                case "return": { float from = Time.realtimeSinceStartup; Check(Session.Return(), "there is a night to go back to"); yield return Idle(100f); Check(Crew.Me.In, "came back as number " + Crew.Me.MyNumber + " after " + N(Time.realtimeSinceStartup - from) + " s " + Session.Message); break; }
                case "wait": yield return Wait(w, A); break;
                case "ready": Crew.Me.Ready(A(1) != "no"); break;
                case "start": { for (float t = 0; Crew.Me.NotYet != null && t < 60f; t += Time.unscaledDeltaTime) yield return null; Check(Crew.Me.NotYet == null, "everybody is ready " + Crew.Me.NotYet); Session.StartNight(); yield return null; break; }
                case "set": Crew.Me.Set(s => { if (A(1) == "map") s.map = A(2); if (A(1) == "level") s.level = (Level)Whole(A(2), 1); if (A(1) == "cap") s.cap = Whole(A(2), 4); if (A(1) == "open") s.open = A(2) == "yes"; if (A(1) == "late") s.late = A(2) == "yes"; }); break;
                case "color": Crew.Me.Paint(Whole(A(1), 0)); break;
                case "name": Crew.Me.Rename(A(1)); break;
                case "kick": Crew.Me.Kick(Whole(A(1), 1)); break;
                case "block": { var m = Crew.Me.Of(Whole(A(1), 1)); Card.Block(m, true); Crew.Me.Kick(m.number); break; }
                case "mute": Voice.Me.Mute(Whole(A(1), 0), A(2) != "no"); break;
                case "list": { var t = Session.Look(); while (!t.IsCompleted) yield return null; string s = ""; bool mine = false; string code = File.Exists(Shared("code.txt")) ? File.ReadAllText(Shared("code.txt")) : "?"; foreach (var c in t.Result.rooms) { s += " [" + c.code + " " + c.host + " " + c.map + " " + c.players + "/" + c.cap + (c.lan ? " lan" : " net") + "]"; mine |= c.code == code; } Check(mine == (A(1) != "no"), "public list" + s + " " + t.Result.trouble); break; }
                case "bot": if (me != null) { me.Bot = Think; if (!reports) { reports = true; StartCoroutine(Report()); } } break;
                case "calm": StartCoroutine(Calm(Real(A(1), 1))); break;
                case "still": if (me != null) me.Bot = () => default; break;
                case "walk": { float yaw = Whole(A(1), 90); me.Bot = () => new Controls { move = Vector2.up, run = Has("run"), look = new Vector2(Mathf.DeltaAngle(me.transform.eulerAngles.y, yaw) * 0.2f, 0) }; break; }
                case "inside": Arrival.Skip = true; break;
                case "clockin": g.ServerClockIn(); break;
                case "skip": for (int i = 0; i < Whole(A(1), 1); i++) { g.ServerOrderDone(g.OrderAt(g.Current.Value)); yield return new WaitForSeconds(0.3f); } break;
                case "put": if (g.IsServer) foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) p.ServerMove(new Vector3(Real(A(2), 0), Real(A(3), 0), Real(A(4), 0)), Real(A(5), 0)); break;
                case "take": { foreach (var i in Item.All) if (!i.Gone.Value && i.Holder.Value == ulong.MaxValue) { foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) i.Holder.Value = p.NetworkObjectId; break; } break; }
                case "catch": foreach (var p in PlayerAvatar.Players.ToArray()) if (p.Number.Value == Whole(A(1), 0)) p.ServerCatch(Blame.Seen, g.hush); break;
                case "hunt": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) g.hush.ServerHunt(p); break;
                case "ride": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) { p.Suit.Value = true; foreach (var x in FindObjectsByType<Strap>(FindObjectsInactive.Exclude)) if (p.HiddenIn == null) x.ServerUse(p); Log("RIDE " + (p.HiddenIn is Strap)); } break;
                case "show": Show.Me.ServerStart(); break;
                case "event": Nonsense.Me.ServerNow((Nonsense.What)Whole(A(1), 1)); break;
                case "mess":
                    // Everything somebody may have left behind before a late friend comes in.
                    foreach (var x in FindObjectsByType<Tumble>(FindObjectsInactive.Include)) x.Fell.Value = true; foreach (var x in FindObjectsByType<Popcorn>(FindObjectsInactive.Include)) x.Since.Value = g.Now - 20; foreach (var x in FindObjectsByType<Cannon>(FindObjectsInactive.Include)) x.Empty.Value = true; foreach (var x in FindObjectsByType<Vending>(FindObjectsInactive.Include)) x.Sold.Value = 2; foreach (var q in SideQuest.All) { if (q is PortraitQuest o) o.Straight.Value = 5; if (q is ButtonQuest u) u.Here.Value &= u.Here.Value - 1; }
                    foreach (var p in PlayerAvatar.Players) if (p.Number.Value == 1 && Wardrobe.Instance != null) Wardrobe.Instance.masks[3].Holder.Value = p.NetworkObjectId; break;
                case "safe": foreach (var p in PlayerAvatar.Players) p.SafeUntil = Time.time + Real(A(1), 999f); break;
                case "cheat": yield return Cheat(A(1), new Vector3(Real(A(2), 0), 0.1f, Real(A(3), 0))); break;
                case "talk": { double at = 0; Options.Now.voice = 2; Voice.Me.Fake = b => { for (int i = 0; i < b.Length; i++) { at += 1.0 / Voice.Rate; b[i] = (float)(Math.Sin(at * 2 * Math.PI * 300) * 0.25); } }; break; }
                case "quiet": Voice.Me.Fake = null; break;
                case "heard": { int k = Whole(A(1), 0); var s = Voice.Me.Of(k); bool on = Voice.Me.Hears(k); Check(on == (A(2) != "no"), "hears number " + k + ": " + on + (s != null ? ", got " + s.Got + " lost " + s.Lost + " empty " + s.Dry + " loud " + s.Loud.ToString("0.000", CultureInfo.InvariantCulture) : "")); break; }
                case "mark": File.WriteAllText(Shared(A(1)), "x"); break;
                case "shot": Picture(A(1)); yield return new WaitForSecondsRealtime(0.4f); break;
                case "page": Screens.Instance.ShowForPicture(A(1)); yield return new WaitForSecondsRealtime(0.6f); break;
                case "jump": if (Arrival.Instance != null) Arrival.Instance.Invoke("Jump", 0f); break;
                case "words": Log("WORDS " + Screens.Instance.Words()); break;
                case "out": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) p.State.Value = Fate.Out; break;
                case "dump": Log("STATE " + State(true)); break;
                case "crew": { string s = ""; foreach (var m in Crew.Me.State.mates) s += " " + m.number + ":" + m.Called + "/" + m.color + "/" + m.stay + (m.ready ? "/ready" : "") + "/" + m.line + "/" + m.ping + "ms"; Log("CREW " + Crew.Me.State.phase + " cap " + Crew.Me.State.cap + s); break; }
                // 0.6.1: one small scene for each repair
                case "expect": case "until": { bool wait = w[0] == "until"; float most = wait ? Real(A(1), 30) : 0, t = 0; string key = A(wait ? 2 : 1), last = w[^1].Replace('_', ' '); int n = Whole(A(wait ? 3 : 2), 0); bool no = last.StartsWith("!"); if (no) last = last.Substring(1); bool Good() { string v = Now_(key, n); return (key == "words" ? v.Contains(last) : v == last) != no; } while (!Good() && t < most) { t += Time.unscaledDeltaTime; yield return null; } string is_ = Now_(key, n); Check(Good(), string.Join(" ", w) + " after " + N(t) + " s, it is " + (is_.Length > 400 ? is_.Substring(0, 400) : is_)); break; }
                case "newcomer": Options.Now.taught = false; Options.Now.knows = ""; break;
                case "gate": Way.Since.Value = Math.Max(0.01, g.Now - 60); while (Way.Rise < 0.6f) yield return null; break;
                case "seat": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) Way.van.ServerSeat(p, Whole(A(2), 0)); break;
                case "suit": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) p.Suit.Value = A(2) != "no"; break;
                case "duck": me.Bot = () => new Controls { crouch = true }; break;
                case "clock": foreach (var i in Interactable.Everything) if (i is TimeClock k) me.SendUseForTest(k); break;
                case "geared": Arrival.Instance.Geared.Value = 15; Arrival.Instance.Read.Value = true; break;
                case "showat": Show.Me.Since.Value = g.Now - Real(A(1), 0); break;
                case "inspect": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) { float t0 = Time.time; while (Time.time < t0 + 1f) { p.Inspected.Value = true; yield return null; } } break;
                case "stand": Him.ServerStand(new Vector3(Real(A(1), 0), 0, Real(A(2), 0)), Real(A(3), 0)); break;
                case "home": g.KeepHim = false; Him.State.Value = Mood.Away; break;
                case "again": g.ServerAgain(); yield return null; break;
                case "room": Session.BackToRoom(); yield return null; break;
                case "leave": Session.Leave(); yield return Idle(20f); Check(!Crew.Me.In, "left"); break;
                case "end": Session.Ending = null; break;
                case "crash": Log("CRASH"); System.Diagnostics.Process.GetCurrentProcess().Kill(); break;
                default: Check(false, "unknown word " + w[0]); break;
            }
        }
        string Now_(string key, int n)
        {
            PlayerAvatar who = null; foreach (var p in PlayerAvatar.Players) if (p.Number.Value == n) who = p; var s = Show.Me; if (g == null || s == null) return "nothing"; return key switch { "phase" => g.State.Value.ToString(), "gear" => Way.van.Mode.Value.ToString(), "state" => who == null ? "gone" : who.State.Value.ToString(), "words" => Screens.Instance.Words(), "taught" => Options.Now.taught ? "yes" : "no", "learning" => who != null && who.Learning.Value ? "yes" : "no", "trip" => Arrival.Instance.Stage.Value.ToString(), "show" => s.Now_.Value + (s.Stopped.Value ? " stopped" : "") + (s.Good.Value ? " good" : ""), "bent" => who != null && who.Shown.Bent > 0.95f ? "yes" : "no", "hush" => Him.State.Value.ToString(), "holding" => g.Holding.Value > 0 ? "yes" : "no", "inside" => who != null && Arrival.Inside(who.transform.position) && Mathf.Abs(who.transform.position.z + 21f) > 0.95f ? "yes" : "no", _ => "?" };
        }
        bool reports;
        /// <summary>Until nothing is loading or connecting any more.</summary>
        IEnumerator Idle(float seconds) { float t = 0; yield return null; while (Session.Busy && (t += Time.unscaledDeltaTime) < seconds) yield return null; if (Session.Busy) Check(false, "still busy: " + Session.Step + " " + Session.Doing); me = PlayerAvatar.Local; g = GameDirector.Instance; }

        IEnumerator Wait(string[] w, Func<int, string> A)
        {
            if (float.TryParse(A(1), NumberStyles.Float, CultureInfo.InvariantCulture, out float s)) { yield return new WaitForSecondsRealtime(s); me = PlayerAvatar.Local; g = GameDirector.Instance; yield break; } float most = Real(A(w.Length - 1), 90f); if (w.Length < 3 || A(1) == "players" && w.Length < 4 || A(1) == "crew" && w.Length < 4 || A(1) == "order" && w.Length < 4) most = 90f; int n = Whole(A(2), 0);
            Func<bool> ok = A(1) switch
            {
                "players" => () => { int k = 0; foreach (var m in Crew.Me.State.mates) if (m.Here) k++; return k >= n; }, "crew" => () => { int k = 0; foreach (var m in Crew.Me.State.mates) if (m.Here) k++; return k == n; }, "night" => () => PlayerAvatar.Local != null && !Session.Busy, "lobby" => () => Crew.Me.In && Crew.Me.State.phase == Together.Room && !Session.Busy, "all" => () => { if (Crew.Me.State.mates.Count == 0) return false; foreach (var m in Crew.Me.State.mates) if (m.stay != Stay.Playing && m.stay != Stay.Gone) return false; return PlayerAvatar.Players.Count > 0; },
                "file" => () => File.Exists(Shared(A(2))), "ending" => () => Session.Ending != null && !Session.Busy, "menu" => () => !Crew.Me.In && !Session.Busy, "order" => () => GameDirector.Instance != null && GameDirector.Instance.Current.Value >= n, "escape" => () => GameDirector.Instance != null && GameDirector.Instance.State.Value == Phase.Escape, "over" => () => GameDirector.Instance != null && GameDirector.Instance.Over, "hook" => () => PlayerAvatar.Local != null && PlayerAvatar.Local.State.Value == Fate.Hook, "back" => () => Session.Step == MonsterSuit.Step.Returning, "arrived" => () => Arrival.Instance == null || Arrival.Instance.Over, "yard" => () => Arrival.Instance != null && Arrival.Instance.Stage.Value == Trip.Out, _ => null
            };
            if (ok == null) { Check(false, "cannot wait for " + A(1)); yield break; } float t = 0; while (!ok() && (t += Time.unscaledDeltaTime) < most) yield return null; Check(ok(), "waited " + N(t) + " s for " + A(1) + " " + A(2)); if (Session.Ending is Ending e && A(1) == "ending") { string rows = ""; foreach (var (a, b) in e.rows) rows += " | " + a + ": " + b; Log("ENDING " + e.small + " / " + e.big + " / " + e.text + rows); } me = PlayerAvatar.Local; g = GameDirector.Instance;
        }

        /// <summary>What a changed copy of the game would try. The host has to refuse all of it.</summary>
        IEnumerator Cheat(string how, Vector3 to)
        {
            if (how == "speed") { var from = me.transform.position; var body = me.GetComponent<CharacterController>(); for (float t = 0; t < 3f; t += Time.deltaTime) { body.enabled = false; me.transform.position += me.transform.forward * Time.deltaTime * 30f; body.enabled = true; yield return null; } yield return new WaitForSeconds(1.5f); Log("CHEAT speed: from " + from.ToString("0.0") + " to " + me.transform.position.ToString("0.0")); }
            if (how == "jump") { var body = me.GetComponent<CharacterController>(); var from = me.transform.position; body.enabled = false; me.transform.position = new Vector3(20f, 0.1f, 8f); body.enabled = true; yield return new WaitForSeconds(1.5f); Log("CHEAT jump: from " + from.ToString("0.0") + " now at " + me.transform.position.ToString("0.0")); }
            if (how == "race") { var body = me.GetComponent<CharacterController>(); var from = me.transform.position; float ran = 0; for (float t = 0; t < 7f; t += Time.deltaTime) { float step = Time.deltaTime * to.x; var p = from; p.z += Mathf.PingPong(ran + step, to.z); body.enabled = false; me.transform.position = p; body.enabled = true; ran += step; yield return null; } yield return new WaitForSeconds(2f); Log("CHEAT race: ran " + ran.ToString("0") + " m in 7 s from " + from.ToString("0.0") + " now at " + me.transform.position.ToString("0.0")); }
            if (how == "wall") { var body = me.GetComponent<CharacterController>(); var from = me.transform.position; body.enabled = false; me.transform.position = to; body.enabled = true; yield return new WaitForSeconds(2f); Log("CHEAT wall: from " + from.ToString("0.0") + " through to " + to.ToString("0.0") + " now at " + me.transform.position.ToString("0.0")); }
            if (how == "far") { int n = 0; foreach (var i in Interactable.Everything.ToArray()) if (i.IsSpawned && i != me && !(i is PlayerAvatar) && Vector3.Distance(i.Point, me.Chest) > 6f && n++ < 25) me.SendUseForTest(i); yield return new WaitForSeconds(1.5f); Log("CHEAT far: asked for " + n + " things"); }
        }

        // ---------- does everybody see the same ----------

        /// <summary>Everything that has to be the same on all computers, in one line.</summary>
        string State(bool all)
        {
            var g = GameDirector.Instance; if (g == null || !g.IsSpawned) return "no night"; var b = new StringBuilder(); string V(Vector3 v) => Mathf.RoundToInt(v.x * 10) + "," + Mathf.RoundToInt(v.y * 10) + "," + Mathf.RoundToInt(v.z * 10); b.Append(g.State.Value + " order=" + g.Current.Value + "/" + g.Orders.Value + " power=" + g.Power.Value + " plan=" + g.Plan.Value.ToString("x") + " counts=" + g.Caught.Value + "," + g.Fooled.Value + "," + g.Failed.Value + "," + g.Alarms.Value);
            var line = new List<Line>(); g.Order?.Lines(line); b.Append(" lines="); foreach (var q in line) b.Append(q.done ? "x" : "-"); int doors = 17; foreach (var d in Door.All) doors = doors * 31 + d.Side.Value + (d.Locked.Value ? 5 : 0); b.Append(" doors=" + (doors & 0xffff)); int hides = 17; foreach (var h in Hide.All) hides = hides * 31 + (h.Inside != null ? h.Inside.Number.Value + 1 : 0); b.Append(" hides=" + (hides & 0xffff)); var things = new List<string>(); foreach (var i in Item.All) things.Add(i.name + (i.Gone.Value ? "gone" : i.Carrier != null ? "@" + i.Carrier.Number.Value : V(i.Rest.Value))); things.Sort(StringComparer.Ordinal); int items = 17; foreach (var t in things) foreach (char c in t) items = items * 31 + c; b.Append(" items=" + (items & 0xffff));
            var ps = new List<PlayerAvatar>(PlayerAvatar.Players); ps.Sort((x, y) => x.Number.Value.CompareTo(y.Number.Value)); foreach (var p in ps) b.Append(" p" + p.Number.Value + "=" + p.State.Value + "," + (p.Suit.Value ? "suit" : "bare") + "," + p.Stitches.Value + ";" + V(p.transform.position)); if (g.hush != null) b.Append(" hush=" + (g.hush as Hush)?.State.Value + ";" + V(g.hush.transform.position)); int up = 0; foreach (var w in g.workers) if (w.Up.Value) up++; b.Append(" workers=" + up); if (Arrival.Instance != null) b.Append(" trip=" + Arrival.Instance.Stage.Value); b.Append(News_(ps)); return b.ToString();
        }
        /// <summary>The show, the nonsense, the side quests, the audience and what everybody wears on the head.</summary>
        string News_(List<PlayerAvatar> ps)
        {
            var b = new StringBuilder(); if (Show.Me != null && Show.Me.IsSpawned) b.Append(" show=" + Show.Me.Now_.Value + "," + Show.Me.Slips.Value); var n = Nonsense.Me; if (n != null && n.IsSpawned) b.Append(" fun=" + n.Now_.Value + "," + n.Tonight.Value);
            int toys = 17; foreach (var d in Sorted<Dancer>()) toys = toys * 31 + d.Doing.Value; foreach (var d in Sorted<Vending>()) toys = toys * 31 + d.Sold.Value; foreach (var d in Sorted<Popcorn>()) toys = toys * 31 + (d.Since.Value < 0 ? 0 : 1); foreach (var d in Sorted<Cannon>()) toys = toys * 31 + (d.Empty.Value ? 1 : 0); foreach (var d in Sorted<Tumble>()) toys = toys * 31 + (d.Fell.Value ? 1 : 0); foreach (var d in Sorted<Stroller>()) toys = toys * 31 + (d.Alive.Value ? 1 : 0); b.Append(" toys=" + (toys & 0xffff));
            var side = new List<SideQuest>(SideQuest.All); side.Sort((x, y) => string.CompareOrdinal(x.name, y.name)); b.Append(" side="); foreach (var q in side) { var l = new List<Line>(); if (q.Active.Value) q.Lines(l); b.Append(q.Active.Value ? "a" : "o"); foreach (var x in l) b.Append(x.done ? "x" : "-"); }
            if (Audience.Instance != null) b.Append(" seats=" + Audience.Instance.Seated.Value.ToString("x")); b.Append(" worn="); foreach (var p in ps) b.Append((p.Worn != null ? p.Worn.variant : -1) + ":" + p.Wear.Value + ":" + p.Pose.Value + ";"); return b.ToString();
        }
        static T[] Sorted<T>() where T : Component { var a = FindObjectsByType<T>(FindObjectsInactive.Include); Array.Sort(a, (x, y) => string.CompareOrdinal(x.transform.parent?.name + x.name, y.transform.parent?.name + y.name)); return a; }
        /// <summary>One line every second of the shared clock. The runner compares them between the copies.</summary>
        IEnumerator Sync() { int last = -1; while (true) { var n = NetworkManager.Singleton; if (n != null && n.IsListening && GameDirector.Instance != null && GameDirector.Instance.IsSpawned) { int s = (int)n.ServerTime.Time; if (s != last) { last = s; Debug.Log("[Sync] " + s + " " + State(false)); } } yield return null; } }
    }
}
