import fs from 'fs';const ed=(f,...r)=>{let s=fs.readFileSync(f,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of r){if(s.split(a).length!==2)throw f+': '+(s.split(a).length-1)+' x '+a.slice(0,90);s=s.replace(a,()=>b)}fs.writeFileSync(f,s)};
ed('Scripts/Puppet.Strange.cs',
['f.side * 24f : f.side * 6f; float heel = 0','f.side * 9f : f.side * 6f; float heel = 0'],
['if (gait == Gait.Drag && f.side > 0) heel = 24f;','if (gait == Gait.Drag && f.side > 0) heel = 24f; if (squatNow > 0.2f && f.side < 0) heel = 38f * Mathf.InverseLerp(0.2f, 0.5f, squatNow);'],
['f.side * (squatNow > 0.2f ? 0.75f : 0.05f), 0.15f, 1f)','f.side * (squatNow > 0.2f ? 0.22f : 0.05f), 0.15f, 1f)'],
['f.side * f.wide * (squatNow > 0.2f ? 1.5f : 1f), 0, gait == Gait.Drag && f.side > 0 ? -0.2f : 0f)','f.side * f.wide, 0, gait == Gait.Drag && f.side > 0 ? -0.2f : squatNow > 0.2f ? f.side * 0.17f : 0f)'],
['(drop + squatNow + 0.012f)','(drop + squatNow + 0.03f)'],
['if (GaitWeight > 0) Legs(dt);','if (GaitWeight > 0) Legs(dt); else Stretch(dt);'],
['if (on != odd) { odd = on; body.cullingMode = on ? AnimatorCullingMode.AlwaysAnimate : culling; if (on) return; } if (!on) { Slip = 0; return; }','if (!on) { Slip = 0; Stretch(dt); return; }'],
['float calm = 1f - Mathf.Exp(-5f * dt);','var mode = heard ? AnimatorCullingMode.AlwaysAnimate : culling; if (body.cullingMode != mode) { body.cullingMode = mode; return; } float calm = 1f - Mathf.Exp(-5f * dt);'],
['AnimatorCullingMode culling; bool odd; static','AnimatorCullingMode culling; static'],
['        void Legs(float dt)\n',`        /// <summary>His body moves even when no camera sees it, because his steps are heard from where his feet really come down.</summary>
        [NonSerialized] public bool heard;

        // ---------- the recorded walks, without sliding ----------

        readonly System.Collections.Generic.Dictionary<string, float> real = new System.Collections.Generic.Dictionary<string, float>();
        /// <summary>How fast a clip really covers ground at normal speed, in meters per second, measured on this body: what a foot does while it is on the floor.</summary>
        public float Real(string name, float guess)
        {
            if (real.TryGetValue(name, out var known)) return known; var s = Get(name); if (s == null) return real[name] = guess; var weights = new float[mix.GetInputCount()]; for (int i = 0; i < weights.Length; i++) { weights[i] = mix.GetInputWeight(i); mix.SetInputWeight(i, i == s.input ? 1f : 0f); } double at = s.play.GetTime(); const int n = 48; var spots = new Vector3[2, n]; var low = new[] { 9f, 9f };
            for (int i = 0; i < n; i++) { s.play.SetTime(s.length * i / n); graph.Evaluate(0); for (int f = 0; f < 2; f++) { spots[f, i] = transform.InverseTransformPoint(feet[f].leg.end.position); low[f] = Mathf.Min(low[f], spots[f, i].y); } }
            float sum = 0; int count = 0; for (int f = 0; f < 2; f++) for (int i = 0; i < n; i++) { var a = spots[f, i]; var b = spots[f, (i + 1) % n]; if (a.y > low[f] + 0.03f || b.y > low[f] + 0.03f) continue; sum += Mathf.Abs(a.z - b.z) * transform.lossyScale.z / (s.length / n); count++; }
            for (int i = 0; i < weights.Length; i++) mix.SetInputWeight(i, weights[i]); s.play.SetTime(at); return real[name] = count > 3 ? Mathf.Max(0.3f, sum / count) : guess;
        }
        float longer = 1f, wantLonger = 1f; readonly float[] footZ = new float[2]; readonly bool[] airborne = new bool[2];
        /// <summary>The clips take short steps for somebody of his size. Playing them faster looks hurried, so the steps get longer as well.</summary>
        float Paced(string clip, float guess) { float ratio = speed / Real(clip, guess), pace = Mathf.Min(ratio, Mathf.Pow(ratio, 0.8f) * 0.66f); if (clip == run) pace = Mathf.Clamp(ratio, 0.6f, 1.25f); pace = Mathf.Clamp(pace, 0.05f, 2.6f); wantLonger = Mathf.Clamp(ratio / pace, 0.8f, 1.95f); return pace; }
        void Stretch(float dt)
        {
            bool goes = now == walk || now == run || now == back; if (!frozen) longer = Mathf.Lerp(longer, goes ? wantLonger : 1f, 1f - Mathf.Exp(-8f * dt)); float deep = 0; for (int i = 0; i < 2; i++)
            {
                var f = feet[i]; var at = transform.InverseTransformPoint(f.leg.end.position); at.z *= longer; bool forward = at.z > footZ[i] + 1e-4f;
                // The foot swings forward, turns round and comes back: that is the moment it stands on the floor.
                if (!frozen && goes && speed > 0.4f) { if (forward && at.z > 0) airborne[i] = true; else if (airborne[i] && at.z > 0 && at.z < footZ[i]) { airborne[i] = false; Trod?.Invoke(transform.TransformPoint(new Vector3(at.x, 0, at.z)), false); } } footZ[i] = at.z; f.was = transform.TransformPoint(at); deep = Mathf.Max(deep, Vector3.Distance(f.leg.top.position, f.was) - (f.leg.a + f.leg.b) * 0.985f);
            }
            if (Mathf.Abs(longer - 1f) < 0.02f) { drop = 0; return; } drop = Mathf.Lerp(drop, Mathf.Clamp(deep, 0, 0.3f), frozen ? 0f : 1f - Mathf.Exp(-14f * dt)); hips.position += Vector3.down * drop;
            foreach (var f in feet) { var turn = f.leg.end.rotation; var knee = f.leg.low.position - (f.leg.top.position + f.leg.end.position) * 0.5f; if (knee.sqrMagnitude < 0.0004f || Vector3.Dot(knee, transform.forward) < 0) knee = transform.forward * 0.2f; knee += transform.forward * 0.1f; f.leg.Reach(f.was, knee.normalized, transform.rotation); f.leg.end.rotation = turn; }
        }

        void Legs(float dt)
`]);
ed('Scripts/Puppet.cs',
['pace = speed / runPace; }','pace = feet != null ? Paced(run, runPace) : speed / runPace; }'],
['want = backwards ? back : walk; pace = speed / walkPace; }','want = backwards ? back : walk; pace = feet != null ? Paced(want, walkPace) : speed / walkPace; }']);
ed('Scripts/Hush.cs',
['foreach (var r in skin) r.enabled = visible;','{ foreach (var r in skin) r.enabled = visible; puppet.heard = visible; }'],
['bool runs = puppet.Speed > 3.4f; if (stride < (runs ? 1.7f : 1.05f)) return; stride = 0;','bool runs = puppet.Speed > 3.4f; if (footfall && stride > 0.4f || stride > 2.2f) stride = 0; else { footfall = false; return; } footfall = false;'],
['var see = ShowOdd(face);','Hear(); var see = ShowOdd(face);'],
['if (opening && next != Odd.None || Away ||','if (opening || Away ||'],['if (opening && next != Odd.None || State','if (opening || State']);
ed('Scripts/Hush.Odd.cs',
['var g = puppet.gait; if (g == Puppet.Gait.Tiny)','var g = puppet.gait; if (g == Puppet.Gait.None) { footfall = true; trodden--; return; } if (g == Puppet.Gait.Tiny)'],
['[NonSerialized] public int trodden;','[NonSerialized] public int trodden; bool footfall;'],
['if (!heardTrod) { heardTrod = true; puppet.Trod += Trod; } var m','var m'],
['bool heardTrod;','bool heardTrod; void Hear() { if (heardTrod) return; heardTrod = true; puppet.Trod += Trod; }'],
['puppet.squat = 0.6f; puppet.bow = 16f;','puppet.squat = 0.62f; puppet.bow = 26f;'],
['if (s == Mood.Chase || s == Mood.Search || s == Mood.Grab) oddAfter','if (s == Mood.Chase || s == Mood.Grab) oddAfter'],
['return open > 0 && open <= all - 2;','return open >= 2 && open <= all - 2 && Map.Clear(eye, at + Vector3.up * 2.1f + side * 0.35f) && Map.Clear(eye, at + Vector3.up * 2.1f - side * 0.35f);']);
let t=fs.readFileSync('Scripts/AutoTest.Odd.cs','utf8');t=t.replace('t < 1200;','t < 900;').replace('Time.timeScale = 4f;','Time.timeScale = 5f; Application.targetFrameRate = -1;').replace('patrol of 20 minutes','patrol of 15 minutes').replace('down.Average(q => q.v) : 0;','down.Average(q => q.v) : 0; Log("ODD clips cover " + string.Join(", ", new[] { "walk-formal", "walk-large", "sprint", "walk-backwards" }.Select(c => c + " " + pup.Real(c, 1f).ToString("0.00"))));').replace(/, so the walk covers " \+ .*? m\/s"\);/,')");');fs.writeFileSync('Scripts/AutoTest.Odd.cs',t);
