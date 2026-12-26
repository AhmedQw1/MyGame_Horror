using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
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
            if (Arg("-msmoonshade") == "0" && RenderSettings.sun != null) RenderSettings.sun.shadows = LightShadows.None;
            if (RenderSettings.sun is { } s0) { var u = UniversalRenderPipeline.asset; Log("MOON " + s0.name + " on " + s0.isActiveAndEnabled + " power " + s0.intensity + " color " + s0.color + " shadows " + s0.shadows + " baked " + s0.bakingOutput.isBaked + " " + s0.bakingOutput.lightmapBakeType + " " + s0.bakingOutput.mixedLightingMode + " layers " + s0.GetUniversalAdditionalLightData().renderingLayers + " culling " + s0.cullingMask + " turn " + s0.transform.eulerAngles + " main " + u.mainLightRenderingMode + " shadow distance " + u.shadowDistance + " outside " + OpenAir.On); }
            if (Arg("-mslamp") is { } torch) { var l = new GameObject("Picture lamp").AddComponent<Light>(); l.transform.SetParent(cam.transform, false); l.transform.localPosition = new Vector3(0.35f, 0.3f, 0); l.type = LightType.Spot; l.spotAngle = 100; l.innerSpotAngle = 60; l.range = 9; l.intensity = F(torch); l.color = new Color(1f, 0.93f, 0.84f); }
            { var v = ProbeReferenceVolume.instance; for (float w = 0; w < 12f && !v.DataHasBeenLoaded(); w += Time.unscaledDeltaTime) yield return null; Log("BOUNCE " + (v.DataHasBeenLoaded() ? "loaded, " : "not reported (normal while two states are blended; compare -msbounce 0 and 3), ") + v.lightingScenario); }
            if (Arg("-msbounce") is { } bounce) foreach (var v in FindObjectsByType<Volume>(FindObjectsInactive.Include)) if (v.sharedProfile != null && v.sharedProfile.Has<StyleVolume>()) { if (!v.profile.TryGet<ProbeVolumesOptions>(out var b)) b = v.profile.Add<ProbeVolumesOptions>(); b.intensityMultiplier.Override(F(bounce)); }
            if (Arg("-msnight") is { } night) foreach (var v in FindObjectsByType<Volume>(FindObjectsInactive.Include)) if (v.sharedProfile != null && v.sharedProfile.Has<StyleVolume>() && v.profile.TryGet<StyleVolume>(out var style)) style.night.Override(F(night));
            foreach (string state in (Arg("-mspower") ?? "off").Split(','))
            {
                if (state != "start" && g.State.Value == Phase.Lobby) { g.ServerClockIn(); yield return new WaitForSecondsRealtime(1f); } if (state == "on" && !g.Power.Value) { g.first.ServerFinishForTest(); yield return new WaitForSecondsRealtime(6f); }
                if (Arg("-msdone") is { } done) { foreach (var q in FindObjectsByType<WorkOrder>(FindObjectsInactive.Exclude)) if (q.IsSpawned && done.Split(',').Any(d => q.title != null && q.title.Contains(d))) { q.Done.Value = true; Log("DONE " + q.title); } yield return new WaitForSecondsRealtime(6f); } string mode = Arg("-msmode") ?? "see"; if (mode == "see") yield return SeeAll(cam, state); else if (mode == "roam") yield return RoamAll(state); else yield return CheckAll(cam, state);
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
        /// <summary>Does this look go through one of the roof windows? There the sky is what you should see.</summary>
        static bool Roof(Vector3 eye, Vector3 dir)
        {
            if (dir.y < 0.02f) return false; foreach (var (name, z0, z1, x0, x1) in Map.Skylights) { var r = Map.Get(name); foreach (float up in new[] { 0f, 0.5f }) { float k = (r.y + r.h + up - eye.y) / dir.y; if (k <= 0) continue; var p = eye + dir * k; if (p.x > x0 - 0.1f && p.x < x1 + 0.1f && p.z > z0 - 0.1f && p.z < z1 + 0.1f) return true; } } return false;
        }
        static Vector3 Turn(Found f) { var q = Quaternion.LookRotation(f.at - f.from).eulerAngles; return new Vector3(q.x > 180 ? q.x - 360 : q.x, q.y, 0); }
    }
}
