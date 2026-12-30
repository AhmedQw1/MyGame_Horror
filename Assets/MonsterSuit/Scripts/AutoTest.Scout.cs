using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>
    /// Looks at the finished game through the eyes of a player, without a window. "see" takes pictures of every room, the grounds and the road. "check" looks around
    /// from hundreds of places and finds what a list of positions cannot tell: faces you see from behind, holes, pieces that vanish, and two faces in one place.
    /// </summary>
    public partial class AutoTest
    {
        Scout scout; static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture); static string At(Vector3 v) => N2(v.x) + "," + N2(v.y) + "," + N2(v.z); static string N2(float f) => f.ToString("0.00", CultureInfo.InvariantCulture);

        /// <summary>-msscout folder -msmode see|check -mspower start,off,on -msrooms Hall,Yard -look "name,x,y,z,pitch,yaw;..."</summary>
        IEnumerator Scouting()
        {
            Session.Host(true); yield return In(60); me.Bot = () => default; me.SafeUntil = Time.time + 9999f; Application.targetFrameRate = 60; QualitySettings.vSyncCount = 0; yield return new WaitForSecondsRealtime(1f);
            var old = Camera.main; var cam = new GameObject("Picture camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.CopyFrom(old); cam.fieldOfView = 72f; cam.aspect = 16f / 9f; var d = cam.GetUniversalAdditionalCameraData(); var od = old.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = od.antialiasing; d.antialiasingQuality = od.antialiasingQuality; d.dithering = true; d.stopNaN = true; d.volumeLayerMask = od.volumeLayerMask; d.volumeTrigger = cam.transform; old.enabled = false;
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include)) c.enabled = false; foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) h.gameObject.SetActive(false); foreach (var u in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsInactive.Include)) if (u.rootVisualElement != null) u.rootVisualElement.style.display = UnityEngine.UIElements.DisplayStyle.None;
            scout = cam.gameObject.AddComponent<Scout>(); scout.cam = cam;
            // To try light without building anything: -msmoon pitch,yaw,power -msair 1.5 -msnight 0.03 -msearth 1.6
            if (Arg("-msmoon") is { } moon) { var q = moon.Split(',').Select(F).ToArray(); OpenAir.moonTurn = Quaternion.Euler(q[0], q[1], 0); OpenAir.moonlight = q[2]; if (OpenAir.On) { OpenAir.Show(false); OpenAir.Show(true); } } if (Arg("-msair") is { } air) OpenAir.more = F(air); if (Arg("-msearth") is { } earth) Shader.SetGlobalFloat("_EarthTest", F(earth) - 1);
            if (Arg("-msdoors") is { } doors) GateDoors.test = F(doors);
            if (Arg("-msmoonshade") == "0" && RenderSettings.sun != null) RenderSettings.sun.shadows = LightShadows.None;
            if (RenderSettings.sun is { } s0) { var u = UniversalRenderPipeline.asset; Log("MOON " + s0.name + " on " + s0.isActiveAndEnabled + " power " + s0.intensity + " color " + s0.color + " shadows " + s0.shadows + " baked " + s0.bakingOutput.isBaked + " " + s0.bakingOutput.lightmapBakeType + " " + s0.bakingOutput.mixedLightingMode + " layers " + s0.GetUniversalAdditionalLightData().renderingLayers + " culling " + s0.cullingMask + " turn " + s0.transform.eulerAngles + " main " + u.mainLightRenderingMode + " shadow distance " + u.shadowDistance + " outside " + OpenAir.On); }
            if (Arg("-mslamp") is { } torch) { var l = new GameObject("Picture lamp").AddComponent<Light>(); l.transform.SetParent(cam.transform, false); l.transform.localPosition = new Vector3(0.35f, 0.3f, 0); l.type = LightType.Spot; l.spotAngle = 100; l.innerSpotAngle = 60; l.range = 9; l.intensity = F(torch); l.color = new Color(1f, 0.93f, 0.84f); }
            { var v = ProbeReferenceVolume.instance; for (float w = 0; w < 12f && !v.DataHasBeenLoaded(); w += Time.unscaledDeltaTime) yield return null; Log("BOUNCE " + (v.DataHasBeenLoaded() ? "loaded, " : "not reported (normal while two states are blended; compare -msbounce 0 and 3), ") + v.lightingScenario); }
            if (Arg("-msbounce") is { } bounce) foreach (var v in FindObjectsByType<Volume>(FindObjectsInactive.Include)) if (v.sharedProfile != null && v.sharedProfile.Has<StyleVolume>()) { if (!v.profile.TryGet<ProbeVolumesOptions>(out var b)) b = v.profile.Add<ProbeVolumesOptions>(); b.intensityMultiplier.Override(F(bounce)); }
            if (Arg("-msnight") is { } night) foreach (var v in FindObjectsByType<Volume>(FindObjectsInactive.Include)) if (v.sharedProfile != null && v.sharedProfile.Has<StyleVolume>() && v.profile.TryGet<StyleVolume>(out var style)) style.night.Override(F(night));
            foreach (string state in (Arg("-mspower") ?? "off").Split(','))
            {
                if (state != "start" && g.State.Value == Phase.Lobby) { g.ServerClockIn(); yield return new WaitForSecondsRealtime(1f); } if (state == "on" && !g.Power.Value) { g.first.ServerFinishForTest(); yield return new WaitForSecondsRealtime(6f); }
                if (Arg("-msdone") is { } done) { foreach (var q in FindObjectsByType<WorkOrder>(FindObjectsInactive.Exclude)) if (q.IsSpawned && done.Split(',').Any(d => q.title != null && q.title.Contains(d))) { q.Done.Value = true; Log("DONE " + q.title); } yield return new WaitForSecondsRealtime(6f); } string mode = Arg("-msmode") ?? "see"; if (mode == "things") { yield return Things(); continue; } if (mode == "sheet") { foreach (var q in Camera.allCameras) q.cullingMask = 0; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; yield return new WaitForSecondsRealtime(1f); yield return BoardView.Me.Prove((Arg("-mssheets") ?? "").Split(';').Where(File.Exists).ToArray(), dir, Log); } else if (mode == "paper") yield return PaperTest(); else if (mode == "omen") yield return OmenTest(cam, old); else if (mode == "odd") yield return OddTest(cam); else if (mode == "apron") yield return ApronTest(cam); else if (mode == "bank") Bank(); else if (mode == "seat") yield return SeatTest(cam, old); else if (mode == "see") yield return SeeAll(cam, state); else if (mode == "roam") yield return RoamAll(state); else yield return CheckAll(cam, state);
            }
        }

        // ---------- pictures ----------

        IEnumerator SeeAll(Camera cam, string state)
        {
            var size = (Arg("-msres") ?? "1280x720").Split('x').Select(int.Parse).ToArray(); var rt = new RenderTexture(size[0], size[1], 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var tex = new Texture2D(size[0], size[1], TextureFormat.RGB24, false); scout.picture = rt; string rooms = Arg("-msrooms");
            string wanted = Arg("-look") ?? (Arg("-lookfile") is { } lf ? File.ReadAllText(lf).Trim() : null); var looks = wanted != null ? wanted.Split(';').Select(q => q.Split(',')).Select(q => (name: q[0], at: new Vector3(F(q[1]), F(q[2]), F(q[3])), turn: new Vector3(F(q[4]), F(q[5]), 0))).ToList() : Looks(rooms?.Split(','));
            if (Arg("-msopen") != null) foreach (var q in Door.All.ToArray()) { q.hinge.localRotation = Quaternion.Euler(0, 96, 0); q.enabled = false; q.StayOpen = true; }
            foreach (var (name, at, turn) in looks)
            {
                var hide = name.StartsWith("Entry") ? new Vector3(-17, 0.1f, 6) : new Vector3(-21f, 0.1f, -19f); if ((me.transform.position - hide).sqrMagnitude > 9) me.MoveRpc(hide, 0); cam.transform.SetPositionAndRotation(at, Quaternion.Euler(turn)); for (int i = 0; i < 4; i++) yield return null; scout.Look(9); while (!scout.Ready) yield return null;
                RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, size[0], size[1]), 0, 0); RenderTexture.active = null; var px = tex.GetPixels32(); float sum = 0; int dark = 0, burnt = 0, n = 0; for (int i = 0; i < px.Length; i += 7) { float l = px[i].r * 0.3f + px[i].g * 0.59f + px[i].b * 0.11f; sum += l; n++; if (l < 6) dark++; if (l > 250) burnt++; }
                Log("LOOK " + state + " " + name + " light " + N(sum / n) + " dark " + dark * 100 / n + "% burnt " + burnt * 100 / n + "% at " + At(at) + " turn " + N(turn.x) + "," + N(turn.y)); File.WriteAllBytes(Path.Combine(dir, name + "_" + state + ".jpg"), tex.EncodeToJPG(88));
            }
        }

        /// <summary>A free place to stand there, or nothing.</summary>
        static bool Stand(float x, float z, float y, float h, out Vector3 feet) { feet = default; if (!Physics.Raycast(new Vector3(x, y + Mathf.Min(h - 0.2f, 2.4f), z), Vector3.down, out var hit, h + 1f, ~0, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.7f || hit.point.y > y + 1.2f) return false; feet = hit.point; return !Physics.CheckCapsule(feet + Vector3.up * 0.42f, feet + Vector3.up * 1.4f, 0.3f, ~0, QueryTriggerInteraction.Ignore); }

        /// <summary>From every corner of every room to its middle, all over the grounds, and along the road.</summary>
        List<(string name, Vector3 at, Vector3 turn)> Looks(string[] only)
        {
            var list = new List<(string, Vector3, Vector3)>();
            foreach (var r in Map.rooms)
            {
                if (r.name == "Throat" || only != null && !only.Contains(r.name)) continue; var c = r.Center; var free = new List<Vector3>(); float step = r.open ? 2.5f : 0.7f; for (float x = r.x0 + 0.6f; x < r.x1; x += step) for (float z = r.z0 + 0.6f; z < r.z1; z += step) if (Stand(x, z, r.y, r.h, out var p) && Map.At(p + Vector3.up * 0.5f) == r) free.Add(p); if (free.Count == 0) { Log("LOOK nobody can stand in " + r.name); continue; }
                if (!r.open || r.name == "Yard") { int k = 0; foreach (var corner in new[] { new Vector3(r.x0, r.y, r.z0), new Vector3(r.x0, r.y, r.z1), new Vector3(r.x1, r.y, r.z1), new Vector3(r.x1, r.y, r.z0) }) { var p = free.OrderBy(q => (q - corner).sqrMagnitude).First(); var to = Vector3.Lerp(c, new Vector3(r.x0 + r.x1 - corner.x, r.y, r.z0 + r.z1 - corner.z), 0.25f) - p; list.Add((r.name + ++k, p + Vector3.up * 1.62f, new Vector3(5, Quaternion.LookRotation(new Vector3(to.x, 0, to.z)).eulerAngles.y, 0))); } }
                else { int k = 0; for (float x = r.x0 + 7; x < r.x1; x += 12.5f) for (float z = r.z0 + 7; z < r.z1; z += 15f) { var at = new Vector3(x, r.y, z); var p = free.OrderBy(q => (q - at).sqrMagnitude).First(); if ((p - at).magnitude > 9) continue; k++; for (int s = 0; s < 2; s++) list.Add((r.name + k + (s == 0 ? "a" : "b"), p + Vector3.up * 1.62f, new Vector3(3, (k * 67 + s * 180) % 360, 0))); } }
            }
            if (only == null || only.Contains("Road")) for (int s = -20; s <= 890; s += 35) { var at = Road.At(s, Road.Lane, out var turn); float yaw = turn.eulerAngles.y; foreach (var (n, a) in new[] { ("f", 0f), ("r", 75f), ("l", -75f), ("b", 180f) }) if (n == "f" || (s + 20) / 35 % 2 == (n == "b" ? 0 : 1)) list.Add(("Road" + (s + 1000) + n, at + Vector3.up * 1.9f, new Vector3(1, yaw + a, 0))); }
            return list;
        }

        // ---------- what a player really sees ----------

        class Found { public int px; public Vector3 at, from; public float pitch, yaw; public string kind, name; public int looks; }

        /// <summary>The flashlight in front of a wall, the hands on the wheel at every turn, and the headlights in front of a tree, a wall and the free road.</summary>
        IEnumerator SeatTest(Camera cam, Camera eyes)
        {
            var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); scout.picture = rt;
            IEnumerator Shot(string name, Vector3? at = null, Quaternion? turn = null)
            {
                for (int i = 0; i < 12; i++) { cam.transform.SetPositionAndRotation(at ?? eyes.transform.position, turn ?? eyes.transform.rotation); yield return null; } scout.Look(9); while (!scout.Ready) yield return null;
                RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); RenderTexture.active = null; var px = tex.GetPixels32(); float sum = 0; int burnt = 0, n = 0; for (int i = 0; i < px.Length; i += 7) { float l = px[i].r * 0.3f + px[i].g * 0.59f + px[i].b * 0.11f; sum += l; n++; if (l > 235) burnt++; } Log("SEAT " + name + " light " + N(sum / n) + " burnt " + N(burnt * 100f / n) + "%"); File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(88));
            }
            me.MoveRpc(new Vector3(-20f, 0.1f, -17.5f), 270); yield return new WaitForSecondsRealtime(1f); Physics.Raycast(new Vector3(-20f, 1.5f, -17.5f), Vector3.left, out var wall, 9f, 1, QueryTriggerInteraction.Ignore); Log("SEAT wall " + wall.distance.ToString("0.00") + " m away, " + (wall.collider != null ? wall.collider.name : "none")); me.Torch.Value = true; foreach (var (name, d) in new[] { ("torch_far", 2.6f), ("torch_2m", 1.8f), ("torch_1m", 1f), ("torch_close", 0.5f) }) { me.MoveRpc(new Vector3(wall.point.x + d, 0.1f, -17.5f), 270); yield return new WaitForSecondsRealtime(1.2f); yield return Shot(name); } me.Torch.Value = false;
            var van = FindAnyObjectByType<Van>(); if (Arrival.Instance != null) Arrival.Instance.enabled = false; me.transform.position = van.transform.position; van.ServerSeat(me, 0); yield return new WaitForSecondsRealtime(1.5f); float worst = 0;
            foreach (float turn in new[] { 0f, -4, 4, -10, 10, -20, 20, -31, 31 })
            {
                Van.TestTurn = turn; yield return new WaitForSecondsRealtime(0.4f); float gap = 0; for (int i = 0; i < 10; i++) { yield return null; gap = Mathf.Max(gap, me.HandGap); } worst = Mathf.Max(worst, gap); Log("SEAT wheel " + turn + ": hands " + (gap * 100).ToString("0.0") + " cm from the rim"); if (turn < 0 || turn == 4) continue; var q = van.transform.rotation; yield return Shot("wheel_" + turn, eyes.transform.position, eyes.transform.rotation * Quaternion.Euler(14, 0, 0)); if (turn != 10) yield return Shot("driver_" + turn, van.transform.TransformPoint(new Vector3(0.62f, 1.72f, 1.62f)), q * Quaternion.Euler(14, 256, 0));
            }
            Van.TestTurn = 0; Log("SEAT worst hand " + (worst * 100).ToString("0.0") + " cm"); yield return Shot("visor", van.transform.TransformPoint(new Vector3(0, 1.66f, 0.55f)), van.transform.rotation * Quaternion.Euler(-16, 8, 0)); yield return Shot("roof", van.transform.TransformPoint(new Vector3(-2.2f, 2.5f, 3.2f)), van.transform.rotation * Quaternion.Euler(20, 142, 0));
            var road = Road.At(480, -1.4f, out var t0); var tree = OpenAir.Instance.woods.trunks.Where(q => Mathf.Abs(Road.Near(q) - 500) < 40 && Mathf.Abs(Road.Side(q, Road.Near(q))) < 14).OrderBy(q => Mathf.Abs(Road.Side(q, Road.Near(q)))).First(); float s1 = Road.Near(tree), side1 = Road.Side(tree, s1);
            var places = new List<(string, Vector3, float)>(); places.Add(("lamp_road", road, t0.eulerAngles.y)); foreach (float d in new[] { 9f, 5f, 3.4f }) { var p = Road.At(s1 - d, side1 * 0.98f, out var t1); var to = tree - p; places.Add(("lamp_tree_" + d, p, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)); } foreach (var (s, side) in new[] { (648f, -1.4f), (658f, 10f), (660.5f, -11f) }) places.Add(("lamp_bank_" + s, Road.At(s, side, out var t2), t2.eulerAngles.y));
            van.ServerLook(true, true, false); foreach (var (name, p, facing) in places) { van.TestPlace(p, facing); yield return new WaitForSecondsRealtime(1.6f); yield return Shot(name); } Van.TestTurn = null;
        }

        /// <summary>He walks up to a player who stands still, and away again: what is heard and seen at every distance. Then doors with him right behind, and the hints of every level.</summary>
        IEnumerator OmenTest(Camera cam, Camera eyes)
        {
            var h = (Hush)g.hush; int wrong = 0; void Must(string what, bool good) { Log("OMEN " + what + ": " + (good ? "good" : "WRONG")); if (!good) wrong++; } string N1(float f) => f.ToString("0.0", CultureInfo.InvariantCulture); Options.Now.taught = true; Options.Now.marks = true; Options.Now.calmLights = false; me.SafeUntil = Time.time + 9999f; Application.targetFrameRate = 60;
            var panel = Resources.Load<UnityEngine.UIElements.PanelSettings>("Panel"); foreach (var u in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsInactive.Include)) if (u.rootVisualElement != null) u.rootVisualElement.style.display = UnityEngine.UIElements.DisplayStyle.Flex;
            // The factory as he comes closer: a straight way with nothing in between.
            Vector3 from = default, way = Vector3.forward; float room = 0; foreach (var r in Map.rooms) { if (r.name != "Hall") continue; for (float x = r.x0 + 1.5f; x < r.x1 - 1; x += 1.5f) for (float z = r.z0 + 1.5f; z < r.z1 - 1; z += 1.5f) { if (!Stand(x, z, r.y, r.h, out var q)) continue; foreach (var w in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right }) { float far = Physics.CapsuleCast(q + Vector3.up * 0.7f, q + Vector3.up * 2f, 0.4f, w, out var hit, 40f, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : 40f; if (far > room) { room = far; from = q; way = w; } } } }
            Log("OMEN way " + N1(room) + " m from " + At(from) + " to " + way); me.MoveRpc(from, Quaternion.LookRotation(way).eulerAngles.y); yield return new WaitForSecondsRealtime(1f); Must("no mark and no nearness while he is away", h.Away && me.Near == 0 && me.Mark == 0); int none = me.Marks; float last = -1; int lastMarks = -1;
            foreach (float d in new[] { 30f, 22f, 16f, 11f, 7f, 4.5f }) { var at = d <= room - 0.6f ? from + way * d : Map.Ground(from + way * d); h.ServerStand(at, 0); yield return new WaitForSecondsRealtime(2.4f); int a = me.Marks; float t0 = Time.time; yield return new WaitForSecondsRealtime(9f); float rate = (me.Marks - a) / (Time.time - t0); Log("OMEN at " + N1(Vector3.Distance(h.transform.position, me.transform.position)) + " m, he has to walk " + N1(me.Path) + " m: near " + me.Near.ToString("0.00") + ", a mark every " + (rate > 0 ? N1(1f / rate) + " s" : "never")); if (me.Path < 23f) { Must("nearer is quicker", me.Near >= last - 0.02f); last = me.Near; } else Must("too far away for a mark", me.Marks - a <= 1); lastMarks = me.Marks; }
            Must("marks came", lastMarks > none + 5);
            // What it looks like.
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false); scout.picture = rt; panel.targetTexture = rt; panel.clearColor = false; cam.transform.SetPositionAndRotation(eyes.transform.position, eyes.transform.rotation); scout.Look(9); while (!scout.Ready) yield return null;
            for (int k = 0; k < 3; k++) { int a = me.Marks; for (float t = 0; t < 8 && (me.Marks == a || me.Mark < 0.5f); t += Time.deltaTime) yield return null; scout.Look(1); yield return null; yield return new WaitForEndOfFrame(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, "mark_" + k + ".jpg"), tex.EncodeToJPG(92)); }
            // Doors: he stands right behind one that is shut.
            int doors = 0, heard = 0; float soonest = 99f; me.SafeUntil = 0; foreach (var d in Door.All.ToArray())
            {
                if (doors >= 6 || !d.Tight || d.Locked.Value) continue; var f = d.transform.forward; Vector3 mine = Map.Ground(d.transform.position + f * 1.5f), his = Map.Ground(d.transform.position - f * 1.7f); if (Mathf.Abs(mine.y - d.transform.position.y) > 0.6f || Mathf.Abs(his.y - d.transform.position.y) > 0.6f || Vector3.Distance(mine, d.transform.position) > 2.2f || Vector3.Distance(his, d.transform.position) > 2.4f || Vector3.Dot(mine - d.transform.position, f) < 0.8f || Vector3.Dot(his - d.transform.position, f) > -0.8f) continue;
                doors++; me.SafeUntil = Time.time + 30f; me.MoveRpc(mine, Quaternion.LookRotation(-f).eulerAngles.y); h.ServerStand(his, Quaternion.LookRotation(f).eulerAngles.y); int sniffs = 0; for (float t = 0; t < 3f; t += Time.unscaledDeltaTime) { if (d.Trembles) sniffs = 1; yield return null; } if (sniffs > 0) heard++; if (h.State.Value != Mood.Patrol) { Log("OMEN door " + At(d.transform.position) + " he went " + h.State.Value + " before it opened"); continue; }
                me.SafeUntil = 0; float t0 = Time.time; d.ServerUse(me); while (Time.time - t0 < 6f && h.State.Value != Mood.Chase) yield return null; float took = Time.time - t0; Log("OMEN door " + At(d.transform.position) + " sniffs " + sniffs + ", he needs " + (took < 6f ? took.ToString("0.00") + " s" : "over 6 s") + " to come after you"); soonest = Mathf.Min(soonest, took); me.SafeUntil = Time.time + 30f; h.ServerStand(his, 0); if (!d.Shut) d.ServerUse(me); yield return new WaitForSecondsRealtime(0.8f);
            }
            Must("tried doors", doors >= 3); Must("heard him behind them, " + heard + " of " + doors, heard == doors); Must("time to react, at least " + soonest.ToString("0.00") + " s", soonest > 1.2f);
            // Hints
            foreach (var (level, wanted, want) in new[] { (Level.Calm, false, true), (Level.Calm, true, true), (Level.Normal, false, false), (Level.Normal, true, true), (Level.Hard, false, false), (Level.Hard, true, false) }) { Crew.Me.Set(s => s.level = level); Options.Now.help = wanted; yield return null; Must(Rules.Name(level) + ", switch " + (wanted ? "on" : "off") + ": hints " + (want ? "yes" : "no"), Rules.Help == want); }
            Log("OMEN done, " + wrong + " wrong");
        }

        /// <summary>Mr. Hush goes through everything he does, in front of the camera. Counts the parts of his legs that come through the apron and measures how far it swings.</summary>
        IEnumerator ApronTest(Camera cam)
        {
            var body = Arrival.Instance != null ? Arrival.Instance.stranger : null; if (body == null) { Log("APRON nobody there"); yield break; } Arrival.Instance.enabled = false; me.MoveRpc(new Vector3(-21f, 0.1f, -19f), 0); bool shots = Arg("-mspics") != null; Apron.Always = true; Puppet.NoApron = Arg("-msapron") == "off"; Time.captureFramerate = (int)F(Arg("-msrate") ?? "60");
            var rt = new RenderTexture(960, 960, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var tex = new Texture2D(960, 960, TextureFormat.RGB24, false); scout.picture = rt; cam.aspect = 1; cam.fieldOfView = 42;
            // The longest free way through the hall.
            Vector3 from = default, way = Vector3.forward; float room = 0; foreach (var r in Map.rooms) { if (r.name != "Hall" && r.name != "Dock" && r.name != "Yard") continue; for (float x = r.x0 + 1.5f; x < r.x1 - 1; x += 1.5f) for (float z = r.z0 + 1.5f; z < r.z1 - 1; z += 1.5f) { if (!Stand(x, z, r.y, r.h, out var q)) continue; foreach (var w in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right }) { float far = Physics.CapsuleCast(q + Vector3.up * 0.7f, q + Vector3.up * 2f, 0.6f, w, out var hit, 40f, ~0, QueryTriggerInteraction.Ignore) ? hit.distance : 40f; if (far > room) { room = far; from = q; way = w; } } } }
            Log("APRON way " + N(room) + " m from " + At(from) + " to " + way); var t = body.transform; t.SetParent(null, true); t.SetPositionAndRotation(from, Quaternion.LookRotation(way)); body.gameObject.SetActive(true); body.Body.cullingMode = AnimatorCullingMode.AlwaysAnimate; body.walkPace = 2f; body.runPace = 5.6f; body.runFrom = 3.3f; body.run = "sprint"; body.idle = "idle-subtle"; yield return null;
            var check = new ApronCheck(t); Log("APRON " + (body.Leather != null ? "with its net" : "as before") + ", " + check + ", weights " + QualitySettings.skinWeights);
            var acts = new (string name, string hold, float speed, string walk, float turn)[] { ("still", null, 0, "walk-formal", 0), ("walk", null, 1.9f, "walk-formal", 0), ("search", null, 2.7f, "walk-formal", 0), ("stride", null, 3.1f, "walk-large", 0), ("chase", null, 4.4f, "walk-large", 0), ("sprint", null, 5.2f, "walk-large", 0), ("circle", null, 2.3f, "walk-formal", 120), ("spin", null, 0, "walk-formal", 260), ("inspect", "tired-hunched", 0, "walk-formal", 0), ("grab", "zombie-idle", 0, "walk-formal", 0), ("rail", "rope-hang", 3.6f, "walk-formal", 0), ("listen", "idle-listening", 0, "walk-formal", 0), ("yell", "zombie-yell", 0, "walk-formal", 0) };
            int bad = 0; float worst = 0; var knee = body.Body.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var clock = new System.Diagnostics.Stopwatch(); foreach (var a in acts)
            {
                if (a.hold != null) body.Hold(a.hold, a.name == "inspect" ? 0.35f : a.name == "rail" ? 0.7f : 1f); else body.Release(); body.walk = a.walk; t.SetPositionAndRotation(from, Quaternion.LookRotation(way)); float gone = 0, high = 0, swing = 0, jump = 0; int hits = 0, seen = 0, most = 0, sunk = 0, sunkMost = 0; float deep = 0; if (a.speed == 0) t.position = from + way * room * 0.5f; string when = ""; float kneeLow = 9, kneeHigh = -9; int frames = (int)(Time.captureFramerate * (shots ? 1.6f : 3f));
                for (int i = 0; i < frames; i++)
                {
                    float step = a.speed * Time.deltaTime; if (gone + step > room - 1.5f) { gone = 0; t.position = from; } gone += step; if (a.turn != 0) t.Rotate(0, a.turn * Time.deltaTime, 0); t.position += t.forward * (a.turn != 0 ? step : 0) + (a.turn == 0 ? way * step : Vector3.zero); yield return null;
                    if (i < 25) continue; { float z = Vector3.Dot(knee.position - t.position, t.forward); kneeLow = Mathf.Min(kneeLow, z); kneeHigh = Mathf.Max(kneeHigh, z); } if (body.Leather != null) { swing = Mathf.Max(swing, body.Leather.Swing); jump = Mathf.Max(jump, body.Leather.Quick); }
                    if (i % 3 == 0) { var (n, far, _) = check.Look(); var (sn, sf, _) = check.Sunk(); if (sn > 0) sunk++; sunkMost = Mathf.Max(sunkMost, sn); deep = Mathf.Max(deep, sf); seen++; if (n > 0) hits++; if (n > most) { most = n; when = i.ToString(); } high = Mathf.Max(high, far); }
                    if (shots && i >= 40 && (i - 40) % 9 == 0 && (i - 40) / 9 < 6) { var side = Quaternion.AngleAxis(38, Vector3.up) * t.forward; var eye = t.position + side * 3.1f + Vector3.up * 1.15f; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(t.position + Vector3.up * 1.0f - eye)); scout.Look(1); yield return null; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 960, 960), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, a.name + "_" + (i - 40) / 9 + ".jpg"), tex.EncodeToJPG(86)); }
                }
                if (a.speed > 0 && a.hold == null && kneeHigh - kneeLow < 0.15f) Log("APRON FAILED, he does not walk: the knee moves " + ((kneeHigh - kneeLow) * 100).ToString("0") + " cm"); bad += hits; worst = Mathf.Max(worst, high); Log("APRON " + a.name + ": legs through it in " + hits + " of " + seen + " pictures, at most " + most + " points " + (high * 100).ToString("0.0") + " cm" + (most > 0 ? " (picture " + when + ")" : "") + ", leather in a leg in " + sunk + ", " + sunkMost + " points " + (deep * 100).ToString("0.0") + " cm" + ", swings " + (swing * 100).ToString("0") + " cm, quickest " + (jump * 100).ToString("0.0") + " cm per picture");
            }
            if (body.Leather != null) { clock.Start(); for (int i = 0; i < 600; i++) body.Leather.Follow(1f / 60f); clock.Stop(); Log("APRON takes " + (clock.Elapsed.TotalMilliseconds / 600).ToString("0.000") + " ms"); } Log("APRON done, through in " + bad + " pictures, worst " + (worst * 100).ToString("0.0") + " cm"); Time.captureFramerate = 0;
        }

        /// <summary>Takes the job off the door, shows it as clear text and puts it back, with real presses of the keys. One press must never do two things.</summary>
        IEnumerator PaperTest()
        {
            var trip = Arrival.Instance; if (trip == null) { Log("PAPER no arrival"); yield break; } trip.Stage.Value = Trip.Out; trip.Geared.Value = 15; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; var keys = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); int wrong = 0;
            var panel = Resources.Load<UnityEngine.UIElements.PanelSettings>("Panel"); var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32); panel.targetTexture = rt; panel.clearColor = true; panel.colorClearValue = new Color(0.12f, 0.13f, 0.17f); foreach (var u in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsInactive.Include)) if (u.rootVisualElement != null) u.rootVisualElement.style.display = UnityEngine.UIElements.DisplayStyle.Flex;
            var at = trip.clip.position; at.y = 0.1f; me.MoveRpc(at + Vector3.back * 1.2f, 0); yield return new WaitForSecondsRealtime(1.5f); bool Open() => trip.PaperUntil > Time.time;
            IEnumerator Press(Key k, bool use) { InputSystem.QueueStateEvent(keys, new KeyboardState(k)); for (int i = 0; i < 8; i++) { if (use) trip.JobUse(1, me); yield return null; } InputSystem.QueueStateEvent(keys, new KeyboardState()); yield return null; }
            void Must(string what, bool good) { Log("PAPER " + what + ": " + (good ? "good" : "WRONG")); if (!good) wrong++; }
            IEnumerator Shot(string name) { yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForEndOfFrame(); var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(88)); Destroy(tex); }
            yield return Press(Key.E, true); yield return new WaitForSecondsRealtime(0.5f); Must("E takes it off the door", Open()); yield return Shot("paper"); yield return Press(Key.Tab, false); yield return Shot("paper_text"); Must("still open after Tab", Open());
            float t = Time.time; yield return Press(Key.E, true); Must("E puts it back at once", !Open()); yield return new WaitForSecondsRealtime(1f); Must("it stays there", !Open()); yield return Press(Key.E, true); yield return new WaitForSecondsRealtime(0.5f); Must("E takes it again", Open()); yield return Press(Key.E, true); yield return new WaitForSecondsRealtime(0.5f); Must("and back again", !Open()); Log("PAPER done, " + wrong + " wrong"); panel.targetTexture = null;
        }

        /// <summary>Drives at the railway bank from both sides, beside the tunnel and through it. Nobody may get into the earth, and the tunnel must stay open.</summary>
        void Bank()
        {
            var van = FindAnyObjectByType<Van>(); int runs = 0, inside = 0, through = 0, ways = 0; foreach (int way in new[] { 1, -1 }) for (float side = -14.5f; side <= 14.6f; side += 0.5f) foreach (float aim in new[] { -35f, -15f, 0f, 15f, 35f })
            {
                float deep = van.TryDrive(Road.Tunnel - way * 22f, side, way, aim, out float far); runs++; if (deep > 0.45f) { inside++; if (inside < 12) Log("BANK in the earth " + N(deep) + " m, side " + N(side) + " way " + way + " aim " + aim); } if (Mathf.Abs(side) < 2.6f && aim == 0) { ways++; if (far > 40) through++; }
            }
            Log("BANK " + runs + " drives, in the earth " + inside + ", through the tunnel " + through + " of " + ways);
        }

        IEnumerator CheckAll(Camera cam, string state)
        {
            const int W = 112; const float Near = 0.0006f; var rt = new RenderTexture(W, W, 32, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear); var tex = new Texture2D(W, W, TextureFormat.RGBAFloat, false); var second = new RenderTexture(W, W, 32, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear); var m = new Material(Resources.Load<Shader>("Numbers")); var b = new CommandBuffer { name = "Numbers" };
            me.MoveRpc(new Vector3(-21f, 0.1f, -19f), 0); if (Arrival.Instance != null) Arrival.Instance.enabled = false; OpenAir.Show(true); yield return null; yield return null; cam.fieldOfView = 90; cam.aspect = 1; Sight.byHand = true; string[] only = Arg("-msrooms")?.Split(',');
            var spots = new List<(string room, Vector3 eye)>(); foreach (var r in Map.rooms)
            {
                if (r.name == "Throat" || only != null && !only.Contains(r.name)) continue; float step = r.open ? 5f : r.name == "Hall" || r.name == "Theater" ? 2.6f : 2f; for (float x = r.x0 + 0.5f; x < r.x1; x += step) for (float z = r.z0 + 0.5f; z < r.z1; z += step) if (Stand(x, z, r.y, r.h, out var p) && Map.At(p + Vector3.up * 0.5f) == r) { spots.Add((r.name, p + Vector3.up * 1.62f)); if (r.open) spots.Add((r.name, p + Vector3.up * 2.75f)); }
            }
            if (only == null || only.Contains("Road")) for (float s = -20; s < 899; s += 18) foreach (float side in new[] { -2.6f, 2.6f }) spots.Add(("Road", Road.At(s, side, out _) + Vector3.up * 1.9f));
            // The street before the gate and the path through the forest belong to no room.
            if (only == null || only.Contains("Street")) for (float x = -42f; x < 0f; x += 2.6f) for (float z = -51f; z < 2f; z += 2.6f) if (Map.At(new Vector3(x, 1, z)) == null && (z < -36.3f || x < -25.3f) && Stand(x, z, 1f, 4f, out var p)) spots.Add(("Street", p + Vector3.up * 1.62f));
            // Every place the scripted walk has reached, high ones included: -msspots <the .bin of the walk>
            if (Arg("-msspots") is { } walked && File.Exists(walked)) { var taken = new HashSet<Vector3Int>(spots.Select(q => Vector3Int.RoundToInt(new Vector3(q.eye.x / 2.4f, (q.eye.y - 1.62f) / 0.9f, q.eye.z / 2.4f)))); using var f = new BinaryReader(File.OpenRead(walked)); int before = spots.Count; while (f.BaseStream.Position + 16 <= f.BaseStream.Length) { var p = new Vector3(f.ReadSingle(), f.ReadSingle(), f.ReadSingle()); if (((int)f.ReadSingle() & 2) != 0) continue; if (taken.Add(Vector3Int.RoundToInt(new Vector3(p.x / 2.4f, p.y / 0.9f, p.z / 2.4f)))) spots.Add(("Walked", p + Vector3.up * (RoamFree(p, RoamTall) ? 1.62f : 0.92f))); } /* where nobody can stand up they look from lower down */ Log("CHECK " + (spots.Count - before) + " more places from the walk"); }
            // A place in the middle of a heap looks free from inside, but nobody ever gets there. Only what lies close to a step of the walk counts.
            if (Arg("-msspots") is { } steps && File.Exists(steps)) { var near = new HashSet<Vector3Int>(); using (var f = new BinaryReader(File.OpenRead(steps))) while (f.BaseStream.Position + 16 <= f.BaseStream.Length) { var p = new Vector3(f.ReadSingle(), f.ReadSingle(), f.ReadSingle()); f.ReadSingle(); near.Add(Vector3Int.RoundToInt(p)); } int had = spots.Count; spots.RemoveAll(q => { if (q.room == "Road" || q.room == "Walked") return false; var c = Vector3Int.RoundToInt(q.eye - Vector3.up * 1.62f); for (int x = -1; x < 2; x++) for (int y = -2; y < 2; y++) for (int z = -1; z < 2; z++) if (near.Contains(c + new Vector3Int(x, y, z))) return false; return true; }); Log("CHECK " + (had - spots.Count) + " places left out, nobody can get there"); }
            var found = new Dictionary<(string, string, Vector3Int), Found>(); int looks = 0; bool turnedOver = false, inside = false, known = false; float began = Time.realtimeSinceStartup;
            // One line for each piece and kind, the biggest first. Written after both rounds, so a check that is stopped halfway still tells something.
            void Write()
            {
                var lines = found.Values.GroupBy(f => (f.kind, f.name)).Select(q => { var top = q.OrderByDescending(f => f.px).First(); return (q.Key.kind, sum: q.Sum(f => f.px), text: q.Key.kind + " " + q.Key.name + " px " + q.Sum(f => f.px) + " places " + q.Count() + " at " + At(top.at) + " from " + At(top.from) + " turn " + N(Turn(top).x) + "," + N(Turn(top).y)); }).OrderBy(q => q.kind).ThenByDescending(q => q.sum).ToList();
                File.WriteAllLines(Path.Combine(dir, "check_" + state + ".txt"), lines.Select(q => q.text)); Log("CHECK " + state + " done after " + N(Time.realtimeSinceStartup - began) + " s, " + looks + " looks: " + string.Join(", ", lines.GroupBy(q => q.kind).Select(q => q.Key + " " + q.Count() + " (" + q.Sum(e => e.sum) + ")")));
            }
            foreach (bool open in new[] { false, true })
            {
                if (open) foreach (var q in Door.All.ToArray()) { q.hinge.localRotation = Quaternion.Euler(0, 96, 0); q.enabled = false; q.StayOpen = true; } yield return null;
                var all = Scout.Everything(r => r.transform.IsChildOf(me.transform) || r.GetComponentInParent<PlayerAvatar>() != null || r.GetComponentInParent<Hush>() != null); var by = new Scout.Part[all.Count + 1]; foreach (var p in all) by[p.id] = p; Log("CHECK " + spots.Count + " places, " + all.Count + " pieces, doors " + (open ? "open" : "shut"));
                for (int n = 0; n < spots.Count; n++)
                {
                    var (room, eye) = spots[n]; if (open && n % 2 == 1) continue; if (room == "Walked" && Physics.CheckSphere(eye, 0.08f, ~0, QueryTriggerInteraction.Ignore)) continue; /* inside a shut door */ cam.transform.position = eye;
                    for (int k = 0; k < 6; k++)
                    {
                        float pitch = k == 4 ? 89.9f : k == 5 ? -89.9f : 0, yaw = k * 90 + 13; var turn = Quaternion.Euler(pitch, yaw, 0); cam.transform.rotation = turn; Sight.Look(cam); uint seen = Sight.Seen; looks++;
                        Scout.Numbers(b, rt, cam, all, m, false); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, W, W), 0, 0); RenderTexture.active = null; var px = tex.GetRawTextureData<Vector4>();
                        Vector3 Dir(int i) { int x = i % W, y = i / W; if (turnedOver) y = W - 1 - y; return turn * new Vector3((x + 0.5f) / W * 2 - 1, (y + 0.5f) / W * 2 - 1, 1).normalized; }
                        if (!known && k < 4)
                        {
                            // Which way up the numbers come out, and which side counts as the front, is asked once.
                            int good = 0, bad = 0, front = 0, back = 0; for (int i = 0; i < px.Length; i += 5) { int id = Mathf.RoundToInt(px[i].x); if (id == 0) continue; if (px[i].z > 0.5f) front++; else back++; var box = by[id].r.bounds; box.Expand(0.1f); if (box.Contains(eye + Dir(i) * px[i].y)) good++; else bad++; }
                            if (good + bad > 300) { turnedOver = bad > good; inside = back > front; known = true; m.SetFloat("_First_", inside ? 2 : 1); m.SetFloat("_Then_", inside ? 1 : 2); Log("CHECK picture " + (turnedOver ? "upside down" : "upright") + ", front " + front + " back " + back + ", in place " + Mathf.Max(good, bad) + " of " + (good + bad)); }
                        }
                        void Add(string kind, string name, Vector3 at) { var key = (kind, name, Vector3Int.RoundToInt(at / 0.8f)); if (!found.TryGetValue(key, out var f)) found[key] = f = new Found { kind = kind, name = name, at = at }; f.px++; if (f.looks != looks) { f.looks = looks; f.from = eye; f.pitch = pitch; f.yaw = yaw; } }
                        for (int i = 0; i < px.Length; i++)
                        {
                            int id = Mathf.RoundToInt(px[i].x); float far = px[i].y, side = px[i].z; var dir = Dir(i);
                            if (id == 0) { if ((seen & 1) == 0) { if (!Roof(eye, dir)) Add("HOLE", room, eye + dir * 3); } else if (dir.y < -0.07f) Add("EDGE", room, eye + dir * 6); continue; }
                            var p = by[id]; if (k < 4 && i % W % 6 == 2 && i / W % 6 == 2 && far > 1.6f && Physics.Raycast(eye, dir, out var wall, far - 0.8f, ~(1 << 2), QueryTriggerInteraction.Ignore) && Mathf.Max(wall.collider.bounds.size.x, wall.collider.bounds.size.y, wall.collider.bounds.size.z) > 2.2f) Add("CLEAR", wall.collider.name + " (" + wall.collider.transform.root.name + ")", wall.point); // something solid that is not drawn
                            bool back = side < 1.5f && side > 0.5f == inside; if (back) { Add("BACK", p.name, eye + dir * far); continue; } if (p.r.forceRenderingOff || p.air && (seen & 1) == 0) Add("GONE", p.name, eye + dir * far);
                        }
                        // A narrow strip between two pieces, as tall as a hand or more, and what you see in it is far behind them: a slit in a wall.
                        if (k < 4) for (int x = 1; x < W - 6; x++)
                        {
                            int row = 0, first = 0; for (int y = 0; y <= W; y++)
                            {
                                bool slit = false; if (y < W) { int i = y * W + x; float left = px[i - 1].y, own = px[i].x < 0.5f ? 99f : px[i].y; if (px[i - 1].x > 0.5f && own > left + 2.5f && left < 14f) for (int wide = 1; wide <= 4; wide++) { var q = px[i + wide]; if (q.x > 0.5f && q.y < own - 2.4f) { slit = Mathf.Abs(q.y - left) < 0.5f + 0.1f * left && wide * left * 2f / W < 0.42f && Big(by[Mathf.RoundToInt(px[i - 1].x)]) && Big(by[Mathf.RoundToInt(q.x)]); break; } if (wide == 4) break; } }
                                if (slit) { if (row++ == 0) first = y; continue; } if (row > 0) { int i = (first + row / 2) * W + x; float d = px[i - 1].y; if (row * d * 2f / W > 0.7f && row > 7) for (int c = 0; c < row; c++) Add("SLIT", by[Mathf.RoundToInt(px[i - 1].x)].name, eye + Dir(i) * d); } row = 0;
                            }
                        }
                        if (n % 2 == 0 && !open)
                        {
                            m.SetTexture("_First", rt); Scout.Numbers(b, second, cam, all, m, true, Near); RenderTexture.active = second; tex.ReadPixels(new Rect(0, 0, W, W), 0, 0); RenderTexture.active = null; px = tex.GetRawTextureData<Vector4>();
                            for (int i = 0; i < px.Length; i++) { int id = Mathf.RoundToInt(px[i].x); if (id == 0) continue; int one = Mathf.RoundToInt(px[i].w); if (one <= 0 || one > all.Count) continue; Add("TWIN", by[Mathf.Min(id, one)].name + " + " + by[Mathf.Max(id, one)].name, eye + Dir(i) * px[i].y); }
                        }
                    }
                    if (n % 12 == 0) yield return null;
                }
                Write();
            }
            Sight.byHand = false;
        }
        static bool Big(Scout.Part p) { var s = p.r.bounds.size; return Mathf.Max(s.x, s.z) > 1.2f && s.y > 1.5f; }
        /// <summary>Does this look go through one of the roof windows? There the sky is what you should see.</summary>
        static bool Roof(Vector3 eye, Vector3 dir)
        {
            if (dir.y < 0.02f) return false; foreach (var (name, z0, z1, x0, x1) in Map.Skylights) { var r = Map.Get(name); foreach (float up in new[] { 0f, 0.5f }) { float k = (r.y + r.h + up - eye.y) / dir.y; if (k <= 0) continue; var p = eye + dir * k; if (p.x > x0 - 0.1f && p.x < x1 + 0.1f && p.z > z0 - 0.1f && p.z < z1 + 0.1f) return true; } } return false;
        }
        static Vector3 Turn(Found f) { var q = Quaternion.LookRotation(f.at - f.from).eulerAngles; return new Vector3(q.x > 180 ? q.x - 360 : q.x, q.y, 0); }
    }
}
