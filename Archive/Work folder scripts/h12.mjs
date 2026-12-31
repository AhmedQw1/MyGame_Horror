import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k){console.log('!!',f+': '+n+' times: '+a.slice(0,110));continue;}s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
fs.writeFileSync(d+'Scripts/AutoTest.Tour.cs',`using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>Two tests of the building itself: is anything missing on the screen because of <see cref="Sight"/>, and can a player walk into every room.</summary>
    public partial class AutoTest
    {
        /// <summary>-mssight folder: looks around in every room, once with everything drawn and once with only what Sight leaves, and compares. Doors shut first, then open.</summary>
        IEnumerator SightTest()
        {
            Session.Host(true); yield return In(60); me.Bot = () => default; g.ServerClockIn(); me.SafeUntil = Time.time + 9999f; yield return new WaitForSecondsRealtime(1f); if (Arg("-mspower") != "off") g.first.ServerFinishForTest(); yield return new WaitForSecondsRealtime(5f);
            foreach (var l in FindObjectsByType<Lamp>(FindObjectsInactive.Include)) { l.broken = 0; if (l.kind == Lamp.Kind.Emergency) l.kind = Lamp.Kind.Always; }
            var old = Camera.main; var cam = new GameObject("Test camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.CopyFrom(old); cam.fieldOfView = 72f; old.enabled = false; var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.antialiasing = AntialiasingMode.None; d.volumeLayerMask = 0; const int W = 192, H = 108; var small = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32); cam.targetTexture = small; var read = new Texture2D(W, H, TextureFormat.RGB24, false);
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include)) c.enabled = false; foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) h.gameObject.SetActive(false); foreach (var p in FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include)) p.gameObject.SetActive(false);
            if (Arrival.Instance != null) Arrival.Instance.enabled = false; Him.gameObject.SetActive(false); Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; Lamp.shadows = 0; Time.timeScale = 0.0001f;
            var spots = new List<Vector3>(); foreach (var r in Map.rooms) { if (r.name == "Throat") continue; var mine = new List<Vector3>(); float step = r.open ? 11f : 4.5f; for (float x = r.x0 + 0.8f; x < r.x1; x += step) for (float z = r.z0 + 0.8f; z < r.z1; z += step) if (NavMesh.SamplePosition(new Vector3(x, r.y + 0.1f, z), out var hit, 1.2f, NavMesh.AllAreas) && Map.At(hit.position + Vector3.up * 0.3f) == r) mine.Add(hit.position + Vector3.up * 1.62f); spots.AddRange(mine.OrderBy(q => (q * 7.13f).sqrMagnitude % 1f).Take(r.open ? 9 : 7)); } spots.Add(new Vector3(-9, 1.6f, -44)); spots.Add(new Vector3(0, 1.4f, 2.2f)); spots.Add(new Vector3(0, -2f, 40));
            int seen = 0, wrong = 0; float drawn = 0; Color32[] Shoot() { RenderTexture.active = small; read.ReadPixels(new Rect(0, 0, W, H), 0, 0); RenderTexture.active = null; return read.GetPixels32(); }
            foreach (bool open in new[] { false, true })
            {
                if (open) { foreach (var q in Door.All) { q.hinge.localRotation = Quaternion.Euler(0, 96, 0); q.enabled = false; q.StayOpen = true; } }
                foreach (var spot in spots) for (int k = 0; k < 4; k++)
                {
                    cam.transform.SetPositionAndRotation(spot, Quaternion.Euler(k == 3 ? 12 : k == 1 ? -8 : 2, k * 90 + (open ? 20 : 45), 0)); Sight.off = false; yield return null; OpenAir.Show((Sight.Seen & 1) != 0); if (OpenAir.On) OpenAir.Set(cam, true); yield return null; yield return new WaitForEndOfFrame(); uint rooms = Sight.Seen; var a = Shoot(); int n = 0; for (int i = 0; i < 32; i++) n += (int)(rooms >> i & 1); drawn += n;
                    Sight.off = true; OpenAir.Show(true); OpenAir.Set(cam, true); yield return null; yield return null; yield return new WaitForEndOfFrame(); var b = Shoot(); seen++; int bad = 0; for (int i = 0; i < a.Length; i++) if (Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b) > 24) bad++;
                    if (bad > 40) { wrong++; string name = (open ? "open" : "shut") + "_" + (Map.At(spot)?.name ?? "street") + "_" + wrong; Log("SIGHT " + name + " at " + spot.ToString("0.0") + " yaw " + cam.transform.eulerAngles.y.ToString("0") + ": " + bad * 100 / a.Length + "% differs, rooms " + string.Join(" ", Map.rooms.Where(r => (rooms >> r.index & 1) != 0).Select(r => r.name)) + ((rooms & 1) != 0 ? " +outside" : "")); if (wrong < 25) { var both = new Texture2D(W * 2, H, TextureFormat.RGB24, false); both.SetPixels32(0, 0, W, H, a); both.SetPixels32(W, 0, W, H, b); File.WriteAllBytes(Path.Combine(dir, name + ".png"), both.EncodeToPNG()); Destroy(both); } }
                }
            }
            Time.timeScale = 1; Sight.off = false; Log("SIGHT END " + seen + " looks, " + wrong + " wrong, on average " + N(drawn / seen) + " rooms drawn");
        }

        /// <summary>-mswalk folder: walks through every room by itself, slides down the throat and rides the lift.</summary>
        IEnumerator Tour()
        {
            Session.Host(true); yield return In(60); g.ServerClockIn(); me.SafeUntil = Time.time + 9999f; yield return new WaitForSecondsRealtime(1f); g.first.ServerFinishForTest(); foreach (var q in Door.All) if (q.Locked.Value) q.Locked.Value = false; Him.gameObject.SetActive(false); Time.timeScale = float.Parse(Arg("-msfast") ?? "2", CultureInfo.InvariantCulture); int bad = 0;
            IEnumerator Walk(string name, Vector3 to, float limit = 60f) { float t = 0; doing = "walk to " + name; bool there = false; me.Bot = () => { c = default; Go(to, 0.6f, true); if (Time.time < sideUntil) return c; c.run = true; return c; }; while (!there && t < limit) { t += Time.deltaTime; there = Map.Far(me.transform.position, Map.Ground(to)) < 0.7f; yield return null; } me.Bot = () => default; var at = Map.At(me.transform.position + Vector3.up * 0.3f); if (!there) bad++; Log("WALK " + (there ? "ok " : "FAIL ") + name + " in " + N(t) + " s, standing in " + (at != null ? at.name : "no room") + " " + me.transform.position.ToString("0.0")); if (!there) { Picture("fail_" + name); yield return null; me.MoveRpc(Map.Ground(to), 0); yield return new WaitForSeconds(0.5f); } else { yield return new WaitForSeconds(0.1f); Picture(name); } }
            IEnumerator Use(string name, WorkOrder o, int id, float limit = 25f) { float t = 0; bool done = false; string prompt = null; var j = JobOf(o, id); me.Bot = () => { c = default; if (!done) { Do(j); if (c.use || c.useHeld) { done = true; prompt = me.Target != null ? me.Target.name : ""; } } return c; }; while (!done && t < limit) { t += Time.deltaTime; yield return null; } if (!done) bad++; Log("USE " + (done ? "ok " : "FAIL ") + name + " " + prompt); yield return new WaitForSeconds(0.2f); me.Bot = () => default; }
            var tour = new (string, Vector3)[] { ("Break", new Vector3(-17, 0, -5)), ("Wash", new Vector3(-17, 0, 6)), ("Laundry", new Vector3(-17, 0, 14)), ("Laundry_north", new Vector3(-17, 0, 24)), ("Scrap", new Vector3(-25, 0, 16.5f)), ("Scrap_hill", new Vector3(-28, 0, 24)), ("Scrap_north", new Vector3(-22, 0, 48)), ("Lane", new Vector3(0, 0, 55)), ("Floats_north", new Vector3(26, 0, 52)), ("Floats", new Vector3(38, 0, 26)), ("Floats_south", new Vector3(30, 0, 8)), ("Heads", new Vector3(20, 0, 20)), ("Heads_north", new Vector3(16, 0, 27)), ("Backstage", new Vector3(17, 0, 38)), ("Stage", new Vector3(6, 1, 45)), ("Machines", new Vector3(4, -3, 44)), ("Hidden", new Vector3(16, -3, 44)), ("Cellar", new Vector3(13, -3, 39)), ("Theater", new Vector3(0, 0, 39.6f)), ("Theater_west", new Vector3(-10.8f, 0, 35)), ("Foyer", new Vector3(-9, 0, 26)), ("Cloak", new Vector3(7, 0, 21)), ("Fitting", new Vector3(7, 0, 12)), ("Dye", new Vector3(19, 0, 5)), ("Boiler", new Vector3(18, 0, -8)), ("Pattern", new Vector3(7, 0, -14)), ("Dock", new Vector3(-9, 0, -14)), ("Hall", new Vector3(-6, 0, 0)), ("Office", new Vector3(-17, 4, -4)), ("Records", new Vector3(-17, 4, 4)), ("Film", new Vector3(-13.5f, 4, 24)), ("Booth", new Vector3(-3.5f, 4, 27.5f)), ("Balcony", new Vector3(-6, 4, 30.4f)), ("Store", new Vector3(-5, 0, 16)) };
            string only = Arg("-mspart"); int from = 0, to_ = tour.Length; if (only != null) { var w = only.Split('/'); int part = int.Parse(w[0]), of = int.Parse(w[1]); from = tour.Length * (part - 1) / of; to_ = tour.Length * part / of; if (part == of) only = null; }
            for (int i = from; i < to_; i++) { var (n, p) = tour[i]; if (Map.Get(n) != null && !NavMesh.SamplePosition(p, out _, 1.5f, NavMesh.AllAreas)) Log("NO FLOOR near " + n); yield return Walk(n, p); }
            if (only == null)
            {
                yield return Walk("Mouth", new Vector3(0, 0, 1.9f)); yield return Use("the slide", Slide.Instance, 0); float t = 0; while (t < 14f && me.transform.position.y > -2.5f) { t += Time.deltaTime; if (Time.frameCount % 60 == 0) Picture("slide_" + (int)(t * 2)); yield return null; } yield return new WaitForSeconds(1.5f / 1f); var r = Map.At(me.transform.position + Vector3.up * 0.3f); if (r == null || r.name != "Machines") bad++; Log("SLIDE ends in " + (r != null ? r.name : "nothing") + " at " + me.transform.position.ToString("0.0") + " after " + N(t)); Picture("slide_end");
                var lift = Lift.Instance; yield return Walk("Lift_down", new Vector3(1.9f, -3, 46)); if (lift.Up.Value) { yield return Use("call the lift", lift, 1); t = 0; while (t < 20f && (lift.Up.Value || lift.Moves)) { t += Time.deltaTime; yield return null; } } Log("LIFT is down after " + N(t)); me.MoveRpc(new Vector3(0, -2.95f, 46), 90); yield return new WaitForSeconds(0.8f); yield return Use("lift up", lift, 0); t = 0; while (t < 20f && (!lift.Up.Value || lift.Moves)) { t += Time.deltaTime; yield return null; } yield return new WaitForSeconds(0.4f); r = Map.At(me.transform.position + Vector3.up * 0.3f); bool ok = r != null && r.name == "Stage"; if (!ok) bad++; Log("LIFT " + (ok ? "ok " : "FAIL ") + "ends in " + (r != null ? r.name : "nothing") + " at " + me.transform.position.ToString("0.0") + " after " + N(t)); Picture("lift_end");
            }
            yield return new WaitForSecondsRealtime(0.5f); Log("TOUR END, " + bad + " wrong");
        }
    }
}
`);
edit('Scripts/AutoTest.cs',[
[`Arg("-msdo") != null || Arg("-msviews") != null;`,`Arg("-msdo") != null || Arg("-msviews") != null || Arg("-mssight") != null || Arg("-mswalk") != null;`],
[`dir = Arg("-msshots") ??`,`dir = Arg("-msshots") ?? Arg("-mssight") ?? Arg("-mswalk") ??`],
[`else if (Arg("-msviews") != null) yield return Views();`,`else if (Arg("-msviews") != null) yield return Views(); else if (Arg("-mssight") != null) yield return SightTest(); else if (Arg("-mswalk") != null) yield return Tour();`],
[`new Vector3(-17f, 0.1f, -5f), new Vector3(-17f, 4.1f, -4f) };`,`new Vector3(-17f, 0.1f, -5f), new Vector3(-17f, 4.1f, -4f), new Vector3(0, 0.1f, 39.6f), new Vector3(-6f, 1.1f, 45f), new Vector3(17f, 0.1f, 38f), new Vector3(20f, 0.1f, 21f), new Vector3(-17f, 0.1f, 20f), new Vector3(-9f, 0.1f, 26f), new Vector3(4f, -2.9f, 44f), new Vector3(-24f, 0.1f, 18f), new Vector3(30f, 0.1f, 22f), new Vector3(-9f, 0.1f, -26f) };`],
]);
edit('Scripts/Door.cs',[[`public bool Tight => Closed && angle == 0f;`,`public bool Tight => Closed && angle == 0f && !StayOpen; [System.NonSerialized] public bool StayOpen;`]]);
edit('Scripts/Lamp.cs',[[`        void Update()
        {
            bool burns`,`        void Update() => Burn();
        /// <summary>Also called the moment its room comes into view, so nobody sees it dark for a frame.</summary>
        public void Burn()
        {
            bool burns`]]);
edit('Scripts/Sight.cs',[[`if (l != null) l.hidden = (bit & now) == 0;`,`if (l != null) { bool hide = (bit & now) == 0; if (hide != l.hidden) { l.hidden = hide; if (l.isActiveAndEnabled) l.Burn(); } }`]]);
