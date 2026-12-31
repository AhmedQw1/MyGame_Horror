import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Scripts/AutoTest.Scout.cs',[[`var looks = Arg("-look") != null ? Arg("-look").Split(';')`,`string wanted = Arg("-look") ?? (Arg("-lookfile") is { } lf ? File.ReadAllText(lf).Trim() : null); var looks = wanted != null ? wanted.Split(';')`],[`            { var v = ProbeReferenceVolume.instance; for (float w = 0;`,`            if (Arg("-mslamp") is { } torch) { var l = new GameObject("Picture lamp").AddComponent<Light>(); l.transform.SetParent(cam.transform, false); l.transform.localPosition = new Vector3(0.35f, 0.3f, 0); l.type = LightType.Spot; l.spotAngle = 100; l.innerSpotAngle = 60; l.range = 9; l.intensity = F(torch); l.color = new Color(1f, 0.93f, 0.84f); }
            { var v = ProbeReferenceVolume.instance; for (float w = 0;`]]);
ed('Editor/Check.cs',[[`        /// <summary>The road and what lies beside it, which is checked by other means.</summary>`,`        /// <summary>Finds a good place to look at every kind of thing that was built from shapes, one of each kind. The test camera then takes a picture from there. To see which things still look unfinished.</summary>
        public static void Views()
        {
            var args = System.Environment.GetCommandLineArgs().ToList(); int o = args.IndexOf("-out"); string file = o >= 0 ? args[o + 1] : "Library/Views.txt"; EditorSceneManager.OpenScene(Factory.ScenePath); var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects(); foreach (var r in roots) if (r.GetComponent<OpenAir>() != null) r.SetActive(true); Physics.SyncTransforms(); all = new List<P>(); var kinds = new Dictionary<string, List<Bounds>>(); void Kind(string n, Bounds b) { if (b.center.z < -45 || b.size.magnitude < 0.25f || b.size.magnitude > 9f) return; if (!kinds.TryGetValue(n, out var l)) kinds[n] = l = new List<Bounds>(); l.Add(b); }
            try { Collect(roots); } finally { Art.pieces = null; Art.Fresh(); }
            foreach (var p in all) if (!p.shell && !p.prop && !p.moving) Kind(p.name, p.box);
            foreach (var r in roots) if (r.name == "Works") foreach (Transform t in r.transform) foreach (var part in t.GetComponentsInChildren<Renderer>().Select(q => { var h = q.transform; while (h.parent != t && h.parent != r.transform) h = h.parent; return (h, q); }).GroupBy(q => q.h)) { Bounds b = part.First().q.bounds; foreach (var q in part) b.Encapsulate(q.q.bounds); Kind(System.Text.RegularExpressions.Regex.Replace(t.name + " " + part.Key.name, "[0-9]+", ""), b); }
            var list = new List<string>(); int none = 0;
            foreach (var (name, boxes) in kinds.OrderBy(k => k.Key))
            {
                (float score, Vector3 eye, Bounds box) best = (1e9f, default, default);
                foreach (var b in boxes.OrderByDescending(b => b.size.magnitude).Take(6))
                {
                    float want = Mathf.Clamp(b.size.magnitude * 0.95f + 0.6f, 1.1f, 7f);
                    for (int i = 0; i < 32; i++) foreach (float k in new[] { 1f, 1.35f, 0.75f })
                    {
                        var dir = Quaternion.Euler(0, i * 11.25f, 0) * Vector3.forward; var at = b.center + dir * (want * k); if (!UnityEngine.AI.NavMesh.SamplePosition(new Vector3(at.x, Mathf.Min(b.min.y, b.center.y - 1f), at.z), out var hit, 1.6f, -1)) continue; var eye = hit.position + Vector3.up * 1.55f; if (b.SqrDistance(eye) < 0.36f) continue; var to = b.center - eye; float d = to.magnitude; if (Mathf.Abs(Mathf.Asin(to.normalized.y)) > 1.15f) continue;
                        var near = b; near.Expand(0.3f); if (Physics.Raycast(eye, to / d, out var wall, d, ~0, QueryTriggerInteraction.Ignore) && !near.Contains(wall.point)) continue; float skew = Mathf.Abs(Mathf.Sin(2 * Mathf.Atan2(to.x, to.z))); float score = Mathf.Abs(d - want) - skew * 0.5f; if (score < best.score) best = (score, eye, b);
                    }
                }
                if (best.score > 1e8f) { none++; continue; } var a = Quaternion.LookRotation(best.box.center - best.eye).eulerAngles; string id = System.Text.RegularExpressions.Regex.Replace(name, "[^A-Za-z0-9]+", "_").Trim('_'); if (id.Length > 46) id = id.Substring(id.Length - 46); list.Add(id + "," + string.Join(",", new[] { best.eye.x, best.eye.y, best.eye.z, a.x > 180 ? a.x - 360 : a.x, a.y }.Select(v => v.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture))));
            }
            File.WriteAllText(file, string.Join(";", list)); Debug.Log("[MonsterSuit] " + list.Count + " kinds of things to look at, " + none + " without a free place to stand");
        }
        /// <summary>The road and what lies beside it, which is checked by other means.</summary>`]]);
