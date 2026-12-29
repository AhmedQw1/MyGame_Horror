using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>Pictures from fixed places in the running game, so the built game can be held next to the editor.</summary>
    public partial class AutoTest
    {
        /// <summary>-msviews "name,x,y,z,pitch,yaw;..." -msshots folder -mspower off,on. Writes the frame rate of every place too.</summary>
        IEnumerator Views()
        {
            Session.Host(true); yield return In(60); float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            me.Bot = () => default; g.ServerClockIn(); me.SafeUntil = Time.time + 9999f; yield return new WaitForSecondsRealtime(1f);
            var old = Camera.main; var cam = new GameObject("Picture camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.CopyFrom(old); cam.fieldOfView = 72f;
            var d = cam.GetUniversalAdditionalCameraData(); var od = old.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = od.antialiasing; d.antialiasingQuality = od.antialiasingQuality; d.dithering = true; d.stopNaN = true; d.volumeLayerMask = od.volumeLayerMask; d.volumeTrigger = cam.transform; old.enabled = false;
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include)) c.enabled = false; foreach (var u in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsInactive.Include)) if (u.rootVisualElement != null) u.rootVisualElement.style.display = UnityEngine.UIElements.DisplayStyle.None;
            me.MoveRpc(new Vector3(-21f, 0.1f, -19f), 0); Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; var views = Arg("-msviews").Split(';').Select(q => q.Split(',')).ToArray();
            foreach (string power in (Arg("-mspower") ?? "off,on").Split(','))
            {
                if (power == "on" && !g.Power.Value) g.first.ServerFinishForTest(); yield return new WaitForSecondsRealtime(4f);
                foreach (var q in views)
                {
                    if (q[0] == "player" || q[0] == "hush") { yield return Portrait(q[0], cam, power); continue; }
                    bool open = q[0].StartsWith("out"); if (Arrival.Instance != null) Arrival.Instance.enabled = !open; if (OpenAir.On != open) { OpenAir.Show(open); yield return new WaitForSecondsRealtime(0.5f); } OpenAir.Set(cam, open);
                    cam.transform.SetPositionAndRotation(new Vector3(F(q[1]), F(q[2]), F(q[3])), Quaternion.Euler(F(q[4]), F(q[5]), 0)); yield return new WaitForSecondsRealtime(1.1f);
                    int n = 0; float t = 0; while (t < 1.2f) { t += Time.unscaledDeltaTime; n++; yield return null; } Log("VIEW " + q[0] + " " + power + " fps " + N(n / t)); Picture(q[0] + "_" + power); yield return new WaitForSecondsRealtime(0.35f); if (Arg("-mscost") != null) yield return Cost(q[0]); if (Arg("-mshear") != null) yield return Hear(cam, q[0]);
                }
            }
        }

        /// <summary>-mshear 40: stands there for so long, writes down what you hear and names every single sound.</summary>
        IEnumerator Hear(Camera cam, string name)
        {
            var ear = cam.GetComponent<Ear>(); if (ear == null) { foreach (var l in FindObjectsByType<AudioListener>()) l.enabled = false; cam.gameObject.AddComponent<AudioListener>(); ear = cam.gameObject.AddComponent<Ear>(); } yield return new WaitForSecondsRealtime(2.5f); var said = new System.Collections.Generic.List<string>(); float secs = float.Parse(Arg("-mshear"), CultureInfo.InvariantCulture), began = Time.realtimeSinceStartup;
            void Note(string n) => said.Add((Time.realtimeSinceStartup - began).ToString("0") + "s " + n); Sfx.Played += Note; Log("LOOPS " + name + ": " + string.Join(", ", FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude).Where(a => a.isPlaying && a.volume > 0.005f && a.clip != null && !a.mute).Select(a => (a, d: Vector3.Distance(a.transform.position, cam.transform.position))).Where(q => q.a.spatialBlend < 0.5f || q.d < q.a.maxDistance).OrderByDescending(q => q.a.volume).Select(q => q.a.clip.name + " " + q.a.volume.ToString("0.00") + (q.a.spatialBlend < 0.5f ? "" : " at " + q.d.ToString("0") + " of " + q.a.maxDistance.ToString("0") + " m")))); ear.Listen(secs); while (ear.Heard < secs - 0.1f && Time.realtimeSinceStartup - began < secs + 15f) yield return null; Sfx.Played -= Note; ear.Save(Path.Combine(Arg("-msshots"), name + ".wav")); Log("HEAR " + name + ": " + (said.Count == 0 ? "no single sound" : string.Join(", ", said)));
        }

        /// <summary>The player or Mr. Hush from close by, in the light of the hall.</summary>
        IEnumerator Portrait(string who, Camera cam, string power)
        {
            if (OpenAir.On) { OpenAir.Show(false); OpenAir.Set(cam, false); } if (Arrival.Instance != null) Arrival.Instance.enabled = true;
            foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) foreach (var r in h.GetComponentsInChildren<Renderer>(true)) r.enabled = false; var wait = new WaitForSecondsRealtime(1.2f); cam.fieldOfView = 46f; Transform it = me.transform;
            if (who == "player") { me.MoveRpc(new Vector3(-6.4f, 0.1f, 0.4f), 180f); yield return wait; bool lit = false; me.Bot = () => { var k = new Controls { light = !lit && me.Torch.Value }; lit = true; return k; }; foreach (var r in me.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; r.renderingLayerMask = uint.MaxValue & ~Map.Own; } yield return wait; }
            else
            {
                var h = Him; me.MoveRpc(new Vector3(-21f, 0.1f, -19f), 0); it = h.transform; float t = 0; h.ServerCome(new Vector3(-4f, 0, 0f), 4f); while ((h.State.Value == Mood.Away || h.State.Value == Mood.Ride) && (t += Time.unscaledDeltaTime) < 40f) yield return null; yield return wait; var agent = h.GetComponent<NavMeshAgent>(); if (!agent.enabled) { h.transform.position = new Vector3(-4f, 0, 0.2f); agent.enabled = true; } if (agent.isOnNavMesh) agent.Warp(new Vector3(-4f, 0, 0.2f)); h.transform.rotation = Quaternion.Euler(0, 180, 0); agent.speed = 0; h.enabled = false; yield return wait; Log("he is " + h.State.Value + " at " + it.position.ToString("0.0"));
            }
            float tall = who == "player" ? 1.75f : 2.62f; foreach (var (n, off, look) in new[] { ("", new Vector3(0.75f, tall * 0.86f, tall * 1.25f), tall * 0.58f), ("_face", new Vector3(0.3f, tall * 0.92f, tall * 0.62f), tall * 0.86f) }) { cam.transform.position = it.TransformPoint(off); cam.transform.LookAt(it.position + Vector3.up * look); yield return new WaitForSecondsRealtime(0.8f); Picture(who + n + "_" + power); yield return new WaitForSecondsRealtime(0.4f); }
            cam.fieldOfView = 72f; me.Bot = () => default; if (who == "hush") { it.GetComponent<NavMeshAgent>().enabled = false; it.position = new Vector3(0, -60, 0); }
        }
    }
}
