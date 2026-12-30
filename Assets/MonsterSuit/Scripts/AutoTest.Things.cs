using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Takes the small pictures of the work order: every item alone in front of a dark wall, and every machine where it stands. They are pictures of the
    /// game itself, so they always look like the real thing. After a change of a model, run it again: -msscout folder -msmode things -mspower start.
    /// </summary>
    public partial class AutoTest
    {
        IEnumerator Things()
        {
            foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) h.gameObject.SetActive(false); const int size = 640; var cam = Camera.main; var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var tex = new Texture2D(size, size, TextureFormat.RGB24, false); scout.picture = rt; cam.fieldOfView = 40; cam.aspect = 1f;
            Light L(string n, float power, Color c, Vector3 at) { var l = new GameObject(n).AddComponent<Light>(); l.transform.SetParent(cam.transform, false); l.transform.localPosition = at; l.type = LightType.Spot; l.spotAngle = 110; l.innerSpotAngle = 70; l.range = 14; l.intensity = power; l.color = c; return l; }
            var main = L("Picture lamp", 6, new Color(1f, 0.92f, 0.8f), new Vector3(0.7f, 0.8f, 0)); L("Picture lamp 2", 1.6f, new Color(0.65f, 0.78f, 1f), new Vector3(-1f, 0.1f, 0));
            IEnumerator Take(string name, Vector3 from, Vector3 to, float power)
            {
                main.intensity = power; cam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from)); for (int i = 0; i < 4; i++) yield return null; scout.Look(9); while (!scout.Ready) yield return null; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, size, size), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(90)); Log("THING " + name + " from " + At(from));
            }
            var all = Resources.FindObjectsOfTypeAll<WorkOrder>().Where(q => q.gameObject.scene.IsValid()).ToList(); T Of<T>() where T : WorkOrder => all.OfType<T>().First(); me.MoveRpc(new Vector3(-21f, 0.1f, -19f), 0);

            // Items, alone.
            var alone = new List<(string name, GameObject look, float yaw)>(); var power = Of<PowerOrder>(); alone.Add(("eye", power.fuses[0].body, 200)); alone.Add(("nose", power.fuses[2].body, 200)); var sew = Of<SewOrder>(); foreach (var p in sew.parts) alone.Add(((p.kind == ItemKind.Head ? "head" : p.kind == ItemKind.Hide ? "fur" : "claws") + p.variant, p.body, 200));
            alone.Add(("suit", sew.suit.puppet.gameObject, 200)); alone.Add(("pattern", Of<BurnOrder>().pattern.body, 180)); alone.Add(("battery", Of<FloatOrder>().battery.body, 215)); alone.Add(("reel", Of<SafeOrder>().tapes[0].body, 200)); alone.Add(("key", Of<SpinOrder>().key.body, 200)); alone.Add(("pin", Of<PinOrder>().pins[0], 180)); alone.Add(("coat", Of<LostOrder>().coats[0].body, 200)); for (int i = 0; i < Wardrobe.Instance.masks.Length; i++) alone.Add(("mask" + i, Wardrobe.Instance.masks[i].body, 200));
            foreach (var (name, look, yaw) in alone)
            {
                var c = Instantiate(look); c.SetActive(true); foreach (var m in c.GetComponentsInChildren<MonoBehaviour>(true)) if (m is not Puppet) m.enabled = false; var at = new Vector3(0, -70, 0); c.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0)); foreach (var r in c.GetComponentsInChildren<Renderer>(true)) { r.enabled = true; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; } yield return null; yield return null;
                Bounds b = default; bool any = false; foreach (var r in c.GetComponentsInChildren<Renderer>()) { if (r is ParticleSystemRenderer) continue; if (!any) b = r.bounds; else b.Encapsulate(r.bounds); any = true; } if (!any) { Log("THING " + name + " has nothing to show"); Destroy(c); continue; }
                float far = Mathf.Max(b.size.x, b.size.y, b.size.z * 0.6f) * (name.StartsWith("claws") || name is "key" or "reel" ? 0.8f : 1f) * 0.5f / Mathf.Tan(20 * Mathf.Deg2Rad) * 1.12f + b.extents.z * 0.5f; yield return Take(name, b.center + new Vector3(0.28f, 0.34f, -1f).normalized * far, b.center, Mathf.Clamp(far * far * (name.StartsWith("claws") || name is "key" or "reel" ? 12f : 4f), 1.4f, 90f)); Destroy(c); yield return null;
            }

            // Machines, where they stand: from the side that is free and shows the front.
            var dye = Of<DyeOrder>(); var burn = Of<BurnOrder>(); var fl = Of<FloatOrder>(); var safe = Of<SafeOrder>(); var spin = Of<SpinOrder>(); var way = Of<ExitOrder>(); var act = Of<RehearsalOrder>(); var pin = Of<PinOrder>(); var trip = Arrival.Instance; foreach (var m in act.marks_) m.SetActive(true); yield return null; yield return Take("mark_f", act.mark.position + new Vector3(0.5f, 1.7f, -1.7f), act.mark.position, 24); yield return Take("merry_f", new Vector3(0, 2f, -3.4f), new Vector3(0, 2.4f, 5f), 40); yield return Take("teeth_f", new Vector3(0, 1.7f, 0.5f), new Vector3(0, 1.6f, 3.2f), 9); var clock = FindAnyObjectByType<TimeClock>();
            var there = new (string, Vector3, float)[] { ("sewing", sew.table.position, 2.1f), ("tub", dye.tub.position, 2.6f), ("valve", dye.wheels[0].position, 1.3f), ("furnace", burn.furnace.position, 2.6f), ("bellows", burn.bellows.position, 1.9f), ("cake", fl.organ.position + Vector3.up, 4.6f), ("counter", Of<LostOrder>().counter.position, 2.4f), ("counter2", Of<SenderOrder>().counter.position, 2.4f), ("letter", Of<SenderOrder>().counter.position + Vector3.left * 0.35f, 0.9f), ("drum", spin.drums[0].position, 2f), ("crate", spin.crate.position + Vector3.up * 0.4f, 2.2f), ("projector", safe.deck.position, 1.7f), ("safe", safe.safe.position, 1.5f), ("lamp", act.desk.position, 1.8f), ("mark", act.mark.position, 1.9f), ("lever", way.lever.position, 1.5f), ("door", way.gate.position + Vector3.up * 0.2f, 5f), ("car", trip.van.transform.position + Vector3.up, 6f), ("staffdoor", trip.door.Point, 4f), ("clock", clock.transform.position, 1.2f) };
            foreach (var (name, to, d) in there)
            {
                int n = 0; for (int i = 0; i < 12 && n < 3; i++) { var dir_ = Quaternion.Euler(0, i * 30, 0) * Vector3.forward; var from = to + dir_ * d + Vector3.up * Mathf.Min(0.7f, d * 0.3f); if (Physics.CheckSphere(from, 0.15f) || Physics.Linecast(from, to - (to - from).normalized * (d > 4 ? 2.6f : Mathf.Min(0.6f, d * 0.35f)))) continue; n++; yield return Take(name + "_" + i, from, to, Mathf.Clamp(d * d * (name is "sewing" or "projector" or "lamp" or "mark" ? 6f : 2.4f), 1.5f, 60f)); } if (n == 0) Log("THING " + name + " is hidden from every side");
            }
        }

        /// <summary>Every step that a player was shown during a test night, with its room, its explanation and its picture. An empty field is a question that nobody answered.</summary>
        IEnumerator StepDiary()
        {
            var seen = new HashSet<string>(); var s = new Todo(); string to = Arg("-mscrew"); if (to == null) yield break; Directory.CreateDirectory(to); string file = Path.Combine(to, "steps_" + (Arg("-msname") ?? Arg("-msid") ?? "me") + ".txt"); while (true)
            {
                yield return new WaitForSeconds(0.2f); var p = PlayerAvatar.Local; var q = GameDirector.Instance; if (p == null || q == null || !q.IsSpawned || q.Order == null || q.State.Value == Phase.Lobby && q.Order is not Arrival) continue; s.Clear(); q.Order.Next(p, s); if (!seen.Add(q.Order.title + s.text + s.Where + s.how)) continue;
                bool pic = s.pic.Length > 0 && Resources.Load<Texture2D>("Pictures/Things/" + s.pic) != null; string bad = (s.text.Length == 0 ? " NO-TEXT" : "") + (s.rooms.Count == 0 ? " NO-ROOM" : "") + (s.how.Length == 0 ? " NO-HOW" : "") + (pic ? "" : " NO-PICTURE(" + s.pic + ")") + (s.brief.Length == 0 ? " NO-BRIEF" : "") + (q.Order.Task.Length == 0 ? " NO-TASK" : ""); File.AppendAllText(file, string.Join("\t", q.Order.title, s.Text, s.Where, s.Way, s.how, s.brief, s.note, bad) + "\n");
            }
        }
    }
}
