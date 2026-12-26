using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>Pictures of everything that only happens now and then: hats, giant heads, the dancer, the four events, the show, the bus stop and the night nobody got out.</summary>
    public partial class AutoTest
    {
        /// <summary>-msfun 1 -msshots folder</summary>
        IEnumerator Funny()
        {
            Session.Host(true); yield return In(60); me.Bot = () => default; g.ServerClockIn(); me.SafeUntil = Time.time + 9999f; var s1 = new WaitForSecondsRealtime(1.1f); yield return s1;
            var old = Camera.main; var cam = new GameObject("Picture camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.CopyFrom(old); cam.fieldOfView = 60f; var d = cam.GetUniversalAdditionalCameraData(); var od = old.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = od.antialiasing; d.dithering = true; d.stopNaN = true; d.volumeLayerMask = od.volumeLayerMask; d.volumeTrigger = cam.transform; old.enabled = false;
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include)) c.enabled = false; foreach (var u in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsInactive.Include)) if (u.rootVisualElement != null) u.rootVisualElement.style.display = UnityEngine.UIElements.DisplayStyle.None; foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) foreach (var r in h.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
            if (!g.Power.Value) g.first.ServerFinishForTest(); yield return new WaitForSecondsRealtime(3f); void See() { foreach (var r in me.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; r.renderingLayerMask = uint.MaxValue & ~Map.Own; } } void Look(Vector3 from, Vector3 at) { cam.transform.position = from; cam.transform.LookAt(at); }
            // Hats, made of golden buttons.
            me.MoveRpc(new Vector3(-6.4f, 0.1f, 0.4f), 180f); yield return s1; See(); me.enabled = false; for (int i = 0; i < me.wears.Length; i++) { for (int k = 0; k < me.wears.Length; k++) me.wears[k].SetActive(k == i); foreach (var side in new[] { 0.35f, 1.1f }) { Look(me.transform.TransformPoint(side, 1.72f, side > 1 ? 0.25f : 1.15f), me.transform.position + Vector3.up * 1.6f); yield return new WaitForSecondsRealtime(0.5f); Picture("wear" + (i + 1) + (side > 1 ? "_side" : "")); yield return new WaitForSecondsRealtime(0.3f); } } foreach (var w in me.wears) w.SetActive(false); me.enabled = true;
            // The dancer.
            var dancer = FindAnyObjectByType<Dancer>(FindObjectsInactive.Include); if (dancer != null) { me.MoveRpc(new Vector3(-2f, 0.1f, 2f), 90f); dancer.ServerNow(); float t = 0; while (dancer.Doing.Value != 1 && (t += Time.unscaledDeltaTime) < 14f) yield return null; Log("dancer " + dancer.Doing.Value + " at " + dancer.transform.position.ToString("0.0")); yield return new WaitForSecondsRealtime(1.4f); for (int i = 0; i < 3; i++) { Look(dancer.transform.TransformPoint(0.8f - i * 0.8f, 1.5f, 2.5f), dancer.transform.position + Vector3.up * 0.95f); yield return new WaitForSecondsRealtime(0.5f); Picture("dancer" + i); yield return new WaitForSecondsRealtime(0.4f); } }
            // A ride on the rail, and what happens when a costume kicks.
            var strap = FindObjectsByType<Strap>(FindObjectsInactive.Include).OrderBy(q => q.transform.position.z).FirstOrDefault(); if (strap != null)
            {
                me.MoveRpc(strap.outside.position, 0); yield return s1; me.SendUseForTest(strap); yield return new WaitForSecondsRealtime(0.4f); Log("strap without a suit: " + (me.HiddenIn == null ? "refused" : "WRONG")); me.Suit.Value = true; yield return s1; See(); me.SendUseForTest(strap);
                for (int i = 0; i < 5; i++) { for (float t = 0; t < 1.5f; t += Time.unscaledDeltaTime) { strap.Rider(out var way); var right = Vector3.Cross(Vector3.up, way); Look(me.transform.position + way * 3.1f + right * (i % 2 == 0 ? 1.1f : -1.1f) + Vector3.up * 1.2f, me.transform.position + Vector3.up * 1.2f); yield return null; } Picture("ride" + i); Log("ride at " + me.transform.position.ToString("0.00") + " along " + strap.At.ToString("0.0") + " hidden " + (me.HiddenIn == strap)); }
                me.SendUseForTest(strap); yield return s1; Log("let go at " + me.transform.position.ToString("0.00") + " hidden " + (me.HiddenIn != null) + " walks " + me.GetComponent<CharacterController>().enabled);
            }
            me.Suit.Value = false;
            // The events.
            var n = Nonsense.Me; for (int e = 1; e <= 4 && n != null; e++)
            {
                if (e == 3) me.MoveRpc(new Vector3(-5.6f, 0.1f, -1.6f), 0); else if (e == 4) me.MoveRpc(new Vector3(39f, 0.1f, 27f), 0); else me.MoveRpc(new Vector3(-3f, 0.1f, -2f), 0); yield return s1; See(); n.ServerNow((Nonsense.What)e); yield return new WaitForSecondsRealtime(e == 4 ? 14f : 3.2f);
                for (int i = 0; i < 3; i++)
                {
                    if (e == 3) { var it = n.things.OrderBy(q => Map.Far(q.transform.position, me.transform.position)).First(); var way = (me.transform.position - it.transform.position).normalized; Look(it.transform.position + Vector3.Cross(Vector3.up, way) * 2.2f + Vector3.up * 1.4f, it.transform.position + way * 0.7f + Vector3.up * 0.6f); Log("alive " + it.name + " at " + it.transform.position.ToString("0.0")); }
                    else if (e == 4) { if (!OpenAir.On) { OpenAir.Show(true); OpenAir.Set(cam, true); } var p = FindAnyObjectByType<Parade>(); var f = p.transform.GetComponentsInChildren<Puppet>().FirstOrDefault(); var at = f != null ? f.transform.position : p.transform.position; Look(at + (f != null ? f.transform.forward * 3.4f + f.transform.right * 1.6f : Vector3.back * 4) + Vector3.up * 1.7f, at + Vector3.up * 0.9f); Log("parade at " + at.ToString("0.0")); }
                    else Look(new Vector3(-6.5f + i * 5f, 1.7f, -6.5f), new Vector3(-0.5f, 1.4f, 3f)); yield return new WaitForSecondsRealtime(0.6f); Picture("event" + e + "_" + i); yield return new WaitForSecondsRealtime(e == 4 ? 3f : 0.9f);
                }
                float wait = 0; while (n.Now_.Value != Nonsense.What.Nothing && (wait += Time.unscaledDeltaTime) < (e == 4 ? 4f : 16f)) yield return null; if (e == 4) { OpenAir.Show(false); OpenAir.Set(cam, false); }
            }
            // The show, from the seats, from the stage and from the back row.
            var show = Show.Me; if (show != null)
            {
                if (Audience.Instance != null) Audience.Instance.ServerSeat(40, Audience.Instance.Seated.Value, 0); show.ServerStart(); me.MoveRpc(new Vector3(0, 1.1f, 44f), 180f); yield return new WaitForSecondsRealtime(3f); See(); var views = new[] { (new Vector3(0.8f, 2.3f, 33.4f), new Vector3(0, 2.2f, 44f)), (new Vector3(-3.4f, 2.7f, 47.4f), new Vector3(1f, 1.6f, 36f)), (new Vector3(8.6f, 2.6f, 38.6f), new Vector3(-2f, 2f, 44f)), (new Vector3(-1.2f, 1.7f, 42.2f), new Vector3(0, 1.4f, 34f)) };
                for (int round = 0; round < 3; round++) { for (int i = 0; i < views.Length; i++) { Look(views[i].Item1, views[i].Item2); yield return new WaitForSecondsRealtime(0.6f); Picture("show" + round + "_" + i); yield return new WaitForSecondsRealtime(0.4f); } yield return new WaitForSecondsRealtime(round == 0 ? 20f : 8f); }
            }
            // The bus stop on the way home, when nobody but you is left.
            { OpenAir.Show(true); OpenAir.Set(cam, true); if (Arrival.Instance != null) Arrival.Instance.enabled = false; yield return s1; var b = FindAnyObjectByType<BusStop>(); if (b != null) { b.enabled = false; for (int i = 0; i < 2; i++) { Look(b.waiting[1].transform.position + new Vector3(4.2f - i * 1.6f, 1.6f, -1.6f + i * 1.8f), b.waiting[1].transform.position + Vector3.up * 0.95f); if (i == 1) for (int k = 0; k < b.late.Length; k++) { b.late[k].gameObject.SetActive(true); b.names[k].Text = new[] { "RED", "BLUE", "GREEN", "YELLOW" }[k]; } yield return s1; Picture("bus" + i); yield return new WaitForSecondsRealtime(0.4f); } } OpenAir.Show(false); OpenAir.Set(cam, false); }
            // The head on the hill, with open and with shut eyes.
            { OpenAir.Show(true); OpenAir.Set(cam, true); var w = FindAnyObjectByType<Wink>(); if (w != null) { w.enabled = false; Look(w.transform.position + w.transform.forward * 8f + Vector3.up * 3f, w.transform.position); for (int i = 0; i < 2; i++) { foreach (var l in w.lids) { l.gameObject.SetActive(i == 1); l.localScale = Vector3.one; } yield return s1; Picture("wink" + i); yield return new WaitForSecondsRealtime(0.4f); } } OpenAir.Show(false); OpenAir.Set(cam, false); }
            // Autographs.
            { var f = FindAnyObjectByType<Fans>(); if (f != null) { me.MoveRpc(new Vector3(-8.6f, 0.1f, -16.4f), 0); Look(new Vector3(-16f, 2.1f, -19f), new Vector3(-7f, 1f, -13f)); yield return s1; See(); f.exit.Since.Value = g.Now; g.State.Value = Phase.Escape; yield return new WaitForSecondsRealtime(24f); for (int i = 0; i < 3; i++) { Look(i == 0 ? new Vector3(-8.6f, 1.75f, -17.6f) : i == 1 ? new Vector3(-13.6f, 1.9f, -18.4f) : new Vector3(-4.6f, 1.8f, -18f), new Vector3(-8.2f, 1.15f, -13.6f)); yield return s1; Picture("fans" + i); yield return new WaitForSecondsRealtime(0.4f); } Log("fans " + string.Join(" ", f.fans.Select(q => q.gameObject.activeSelf ? q.transform.position.ToString("0.0") : "missing"))); } }
            // A costume hangs still and he walks by. A costume that kicks is none.
            if (strap != null) { me.enabled = true; me.SafeUntil = Time.time + 999f; if (Him.Away) Him.ServerCome(strap.outside.position, 3f); for (float t = 0; t < 45f && (Him.State.Value == Mood.Away || Him.State.Value == Mood.Ride); t += Time.deltaTime) yield return null; me.Suit.Value = true; me.MoveRpc(strap.outside.position, 0); yield return s1; me.SendUseForTest(strap); yield return s1; me.SafeUntil = 0; strap.Rider(out var way); Him.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(Map.Ground(me.transform.position + way * 7f)); yield return new WaitForSecondsRealtime(1.2f); Log("he stands " + Map.Far(Him.transform.position, me.transform.position).ToString("0.0") + " m away, limp: " + (Him.Hunts(me) ? "WRONG, he hunts" : "he walks by") + ", hangs " + (me.HiddenIn == strap)); me.Bot = () => new Controls { move = Vector2.right }; yield return new WaitForSecondsRealtime(1.2f); Log("kicked: " + (Him.Hunts(me) || me.Gone ? "he hunts" : "WRONG, nothing") + ", hangs " + (me.HiddenIn == strap)); me.Bot = () => default; me.SafeUntil = Time.time + 999f; }
            // Nobody got out.
            g.State.Value = Phase.Lost; yield return new WaitForSecondsRealtime(4f); Picture("lost"); yield return new WaitForSecondsRealtime(0.5f); Log("FUN END");
        }
    }
}
