import fs from 'fs';const ed=(f,...r)=>{let s=fs.readFileSync(f,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of r){if(s.split(a).length!==2)throw f+': '+(s.split(a).length-1)+' x '+a.slice(0,90);s=s.replace(a,()=>b)}fs.writeFileSync(f,s)};
ed('Scripts/Puppet.Strange.cs',
['pace = Mathf.Min(ratio, Mathf.Pow(ratio, 0.8f) * 0.66f); if (clip == run) pace = Mathf.Clamp(ratio, 0.6f, 1.25f); pace','pace = Mathf.Min(ratio, Mathf.Min(1.5f, Mathf.Pow(ratio, 0.8f) * 0.78f)); pace'],
['wantLonger = Mathf.Clamp(ratio / pace, 0.8f, 1.95f)','wantLonger = Mathf.Clamp(ratio / pace, 0.8f, 1.9f)'],
['bool goes = now == walk || now == run || now == back; if (!frozen) longer = Mathf.Lerp(longer, goes ?','bool goes = now == walk || now == run || now == back; if (!frozen) longer = Mathf.Lerp(longer, goes && now != run ?'],
['if (deep > drop + 0.05f) drop = deep;','if (deep > drop + 0.015f) drop = Mathf.Min(0.35f, deep);'],
['squatNow + 0.03f)','squatNow + (gait == Gait.Drag ? 0.05f : 0.03f))']);
ed('Scripts/Puppet.cs',['pace = feet != null ? Paced(run, runPace) : speed / runPace;','pace = speed / runPace;']);
ed('Scripts/Hush.Odd.cs',
['if (!Map.Clear(eye, at + Vector3.up * 2.15f)) return false; var side','var top = at + Vector3.up * 1.95f; var line = top - eye; if (Physics.SphereCast(eye + line.normalized * 0.6f, 0.3f, line.normalized, out _, line.magnitude - 0.9f, 1, QueryTriggerInteraction.Ignore)) return false;\n            // A display figure in between has nothing solid for a ray to hit.\n            foreach (var d in Dummy.All) { var ab = Flat(line); var ap = Flat(d.transform.position - eye); float u = Mathf.Clamp01(Vector3.Dot(ap, ab) / Mathf.Max(0.01f, ab.sqrMagnitude)); if ((ap - ab * u).sqrMagnitude < 0.3f) return false; } var side']);
ed('Scripts/HushHabits.cs',['chance = 0.5f','chance = 0.6f'],['restMin = 12f','restMin = 10f'],['restMax = 26f','restMax = 24f']);
let t=fs.readFileSync('Scripts/AutoTest.Odd.cs','utf8').replace(/\r\n/g,'\n');const r=(a,b)=>{if(t.split(a).length!==2)throw 'test '+(t.split(a).length-1)+' '+a.slice(0,60);t=t.replace(a,()=>b)};
r('hint -= Time.deltaTime;','Time.timeScale = 5f; hint -= Time.deltaTime;');
r('                        // Somebody comes, or looks.',`                        // Can the one he watches see him at all? The same picture with and without him.
                        if (o == Odd.Watch && m.part == 1 && !compared && t > 2.8f && !AutoTest.Silent)
                        {
                            compared = true; var skin = h.GetComponentsInChildren<Renderer>(true); var from = me.transform.position + Vector3.up * 1.62f; cam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(at + Vector3.up * 1.5f - from)); cam.fieldOfView = 14f; Color32[] a = null, b = null; for (int k = 0; k < 2; k++) { foreach (var q in skin) q.forceRenderingOff = k == 1; for (int n = 0; n < 8; n++) { scout.Look(1); yield return null; } yield return new WaitForEndOfFrame(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, wide, high), 0, 0); RenderTexture.active = null; if (k == 0) { a = tex.GetPixels32(); File.WriteAllBytes(Path.Combine(dir, "eyes_" + tag + ".jpg"), tex.EncodeToJPG(88)); } else b = tex.GetPixels32(); }
                            foreach (var q in skin) q.forceRenderingOff = false; int differs = 0; for (int n = 0; n < a.Length; n++) if (Mathf.Abs(a[n].r - b[n].r) + Mathf.Abs(a[n].g - b[n].g) + Mathf.Abs(a[n].b - b[n].b) > 24) differs++; float tall = 2.4f / (Vector3.Distance(from, at) * 2 * Mathf.Tan(7 * Mathf.Deg2Rad)) * high; float part_ = differs / (tall * tall * 0.24f); note += " from " + F1(Vector3.Distance(from, at)) + " m they see " + (part_ * 100).ToString("0") + " % of him"; seenOf.Add(part_);
                        }
                        // Somebody comes, or looks.`);
r('bool began = false, disturbed = false;','bool began = false, disturbed = false, compared = false;');
r('int misses = 0;','int misses = 0; var seenOf = new List<float>();');
r('int runs = o == Odd.Watch ? 4','int runs = o == Odd.Watch ? int.Parse(Arg("-mswatch") ?? "4")');
r('string.Join(", ", new[] { "walk-formal", "walk-large", "sprint", "walk-backwards" }','string.Join(", ", new[] { "walk-formal", "walk-large", "walk-backwards" }');
fs.writeFileSync('Scripts/AutoTest.Odd.cs',t);
// what every player sees, for the online tests
ed('Scripts/Hush.Odd.cs',['partShown = m.part; puppet.Plain();','partShown = m.part; if (turned && AutoTest.Runs) Debug.Log("[Odd] " + m.what + " " + m.part + " began " + m.from.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " seen after " + (G.Now - m.from).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); puppet.Plain();']);
