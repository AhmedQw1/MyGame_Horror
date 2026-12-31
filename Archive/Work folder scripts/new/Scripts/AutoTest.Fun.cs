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
            // The events.
            var n = Nonsense.Me; for (int e = 1; e <= 4 && n != null; e++)
            {
                if (e == 3) me.MoveRpc(new Vector3(-9.2f, 0.1f, -3.4f), 0); else if (e == 4) me.MoveRpc(new Vector3(39f, 0.1f, 27f), 0); else me.MoveRpc(new Vector3(-3f, 0.1f, -2f), 0); yield return s1; See(); n.ServerNow((Nonsense.What)e); yield return new WaitForSecondsRealtime(e == 4 ? 14f : 3.2f);
                for (int i = 0; i < 3; i++)
                {
                    if (e == 3) { var it = n.things.OrderBy(q => Map.Far(q.transform.position, me.transform.position)).First(); Look(it.transform.position + new Vector3(1.4f, 1.3f, 1.8f), it.transform.position + Vector3.up * 0.5f); Log("alive " + it.name + " at " + it.transform.position.ToString("0.0")); }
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
            // Nobody got out.
            g.State.Value = Phase.Lost; yield return new WaitForSecondsRealtime(4f); Picture("lost"); yield return new WaitForSecondsRealtime(0.5f); Log("FUN END");
        }
    }
}
