import {edit} from './edit.mjs';
edit('AutoTest.Crew.cs',[
[`                case "again": g.ServerAgain();`,`                // 0.6.1: one small scene for each repair
                case "expect": case "until": { bool wait = w[0] == "until"; float most = wait ? Real(A(1), 30) : 0, t = 0; string key = A(wait ? 2 : 1), last = w[^1].Replace('_', ' '); int n = Whole(A(wait ? 3 : 2), 0); bool no = last.StartsWith("!"); if (no) last = last.Substring(1); bool Good() { string v = Now_(key, n); return (key == "words" ? v.Contains(last) : v == last) != no; } while (!Good() && t < most) { t += Time.unscaledDeltaTime; yield return null; } string is_ = Now_(key, n); Check(Good(), string.Join(" ", w) + " after " + N(t) + " s, it is " + (is_.Length > 400 ? is_.Substring(0, 400) : is_)); break; }
                case "newcomer": Options.Now.taught = false; Options.Now.knows = ""; break;
                case "gate": Way.Since.Value = g.Now - 60; break;
                case "seat": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) Way.van.ServerSeat(p, Whole(A(2), 0)); break;
                case "suit": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) p.Suit.Value = A(2) != "no"; break;
                case "duck": me.Bot = () => new Controls { crouch = true }; break;
                case "clock": foreach (var i in Interactable.Everything) if (i is TimeClock k) me.SendUseForTest(k); break;
                case "geared": Arrival.Instance.Geared.Value = 15; Arrival.Instance.Read.Value = true; break;
                case "showat": Show.Me.Since.Value = g.Now - Real(A(1), 0); break;
                case "inspect": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) { float t0 = Time.time; while (Time.time < t0 + 1f) { p.Inspected.Value = true; yield return null; } } break;
                case "stand": Him.ServerStand(new Vector3(Real(A(1), 0), 0, Real(A(2), 0)), Real(A(3), 0)); break;
                case "home": g.KeepHim = false; Him.State.Value = Mood.Away; break;
                case "again": g.ServerAgain();`],
[`        bool reports;
        /// <summary>Until nothing`,`        string Now_(string key, int n)
        {
            PlayerAvatar who = null; foreach (var p in PlayerAvatar.Players) if (p.Number.Value == n) who = p; var s = Show.Me; return key switch { "phase" => g.State.Value.ToString(), "gear" => Way.van.Mode.Value.ToString(), "state" => who == null ? "gone" : who.State.Value.ToString(), "words" => Screens.Instance.Words(), "taught" => Options.Now.taught ? "yes" : "no", "learning" => who != null && who.Learning.Value ? "yes" : "no", "trip" => Arrival.Instance.Stage.Value.ToString(), "show" => s.Now_.Value + (s.Stopped.Value ? " stopped" : "") + (s.Good.Value ? " good" : ""), "bent" => who != null && who.Shown.Bent > 0.95f ? "yes" : "no", "hush" => Him.State.Value.ToString(), "holding" => g.Holding.Value > 0 ? "yes" : "no", "inside" => who != null && Arrival.Inside(who.transform.position) && Mathf.Abs(who.transform.position.z + 21f) > 0.95f ? "yes" : "no", _ => "?" };
        }
        bool reports;
        /// <summary>Until nothing`],
]);
