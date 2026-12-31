import {edit} from './rep.mjs';
edit('Scripts/Session.cs',[
[`Debug.LogWarning("[Room] the relay does not answer" + (NetRoute.Web ? "" : ", trying it as a web page")); open = false; yield return Quiet(); if (!NetRoute.Web) { NetRoute.Web = true; continue; }`,`bool web = line.UseWebSockets; Debug.LogWarning("[Room] the relay does not answer" + (web ? "" : ", trying it as a web page")); open = false; yield return Quiet(); if (!web) { NetRoute.Web = true; continue; }`],
[`if (!route.Lan && !NetRoute.Web && !net.IsApproved &&`,`if (!route.Lan && !line.UseWebSockets && !net.IsApproved &&`],
[`if (refused.Length == 0 && !NetRoute.Web && !route.Lan) { NetRoute.Web = true; continue; }`,`if (refused.Length == 0 && !line.UseWebSockets && !route.Lan) { NetRoute.Web = true; continue; }`],
]);
edit('Scripts/AutoTest.Crew.cs',[
[`case "cheat": yield return Cheat(A(1)); break;`,`case "cheat": yield return Cheat(A(1), new Vector3(Real(A(2), 0), 0.1f, Real(A(3), 0))); break;`],
[`IEnumerator Cheat(string how)`,`IEnumerator Cheat(string how, Vector3 to)`],
[`me.transform.position = new Vector3(20f, 0.1f, 8f); body.enabled = true; yield return new WaitForSeconds(1.5f); Log("CHEAT jump: from " + from.ToString("0.0") + " now at " + me.transform.position.ToString("0.0")); }`,`me.transform.position = new Vector3(20f, 0.1f, 8f); body.enabled = true; yield return new WaitForSeconds(1.5f); Log("CHEAT jump: from " + from.ToString("0.0") + " now at " + me.transform.position.ToString("0.0")); }
            if (how == "wall") { var body = me.GetComponent<CharacterController>(); var from = me.transform.position; body.enabled = false; me.transform.position = to; body.enabled = true; yield return new WaitForSeconds(2f); Log("CHEAT wall: from " + from.ToString("0.0") + " through to " + to.ToString("0.0") + " now at " + me.transform.position.ToString("0.0")); }`],
]);
