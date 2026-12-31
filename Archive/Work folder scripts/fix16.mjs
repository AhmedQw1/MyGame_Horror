import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,90));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const P='proj/Assets/MonsterSuit/';
// body: a face that can be aimed, a mouth that opens
rep(P+'Scripts/Puppet.cs',[
['public float neck = 65f;','public float neck = 65f;\n        /// <summary>For the scare: the whole face points here, rolled to the side by "roll", no matter what the body does.</summary>\n        [System.NonSerialized] public Vector3? stare; [System.NonSerialized] public float roll;\n        /// <summary>0 is a mouth that is sewn shut, 1 is torn wide open. Only for bodies that have such a mouth.</summary>\n        [System.NonSerialized] public float mouth; SkinnedMeshRenderer jaw; int jawShape = -1; float mouthNow; Quaternion faceRest = Quaternion.identity;'],
['            graph = PlayableGraph.Create(name);','            if (head != null) faceRest = Quaternion.Inverse(transform.rotation) * head.rotation; foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true)) { int n = r.sharedMesh != null ? r.sharedMesh.GetBlendShapeIndex("Scream") : -1; if (n >= 0) { jaw = r; jawShape = n; } }\n            graph = PlayableGraph.Create(name);'],
['            Watch();\n        }','            Watch();\n            if (stare.HasValue && head != null) head.rotation = Quaternion.LookRotation(stare.Value - Face) * Quaternion.Euler(0, 0, roll) * faceRest;\n            if (jaw != null && !Mathf.Approximately(mouthNow, mouth)) { mouthNow = mouth; jaw.SetBlendShapeWeight(jawShape, mouth * 100f); }\n        }\n        /// <summary>The middle of the face, between eyes and mouth.</summary>\n        public Vector3 Face => head == null ? transform.position + Vector3.up * 1.6f : head.position + head.rotation * Quaternion.Inverse(faceRest) * new Vector3(0, 0.1f, 0.12f);'],
]);
// the scare
let a=fs.readFileSync('draft/PlayerAvatar.cs','utf8'); const i0=a.indexOf('            // One silent beat face to face with him.'), i1=a.indexOf('            Destroy(glow.gameObject); Black = 1f;'); if(i0<0||i1<0)throw new Error('scare');
a=a.slice(0,i0)+`            // One silent beat face to face with him, close enough to see the stitches. Then they tear.
            const float still = 0.95f, total = 2.15f; bool loud = false; var start = Cam.transform.position; var startTurn = Cam.transform.rotation; var him = hush.Puppet; var side = Random.value < 0.5f ? -1f : 1f; var way = hush.transform.forward; way.y = 0; way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward; var seat = him.Face; seat.y = Mathf.Clamp(seat.y, transform.position.y + 1.3f, transform.position.y + 2.1f);
            for (float t = 0; t < total; t += Time.deltaTime)
            {
                bool lunge = t > still; float k = Mathf.Clamp01((t - still) / 0.16f); if (lunge && !loud) { loud = true; Sfx.Here("scare", soft ? 0.35f : 1f); Keys.Rumble(1f, 1f, 1.1f); him.Act("zombie-yell", 1.5f); }
                if (Cam != null && him.Head != null)
                {
                    seat = Vector3.Lerp(seat, him.Face, 1f - Mathf.Exp(-(lunge ? 26f : 9f) * Time.deltaTime)); float near = Mathf.Lerp(Mathf.Lerp(0.95f, 0.72f, t / still), Mathf.Lerp(0.36f, 0.27f, (t - still) / (total - still)), k * k); var from = seat + way * near + Vector3.down * Mathf.Lerp(0.1f, 0.05f, k) + (lunge ? Random.insideUnitSphere * (soft ? 0.002f : 0.011f) : Vector3.zero);
                    him.stare = from; him.roll = lunge ? side * 14f + (soft ? 0 : Random.Range(-3f, 3f)) : side * Mathf.SmoothStep(0, 24f, t / still); him.mouth = lunge ? Mathf.Clamp01(k * 1.1f) * (soft ? 0.5f : Random.Range(0.88f, 1f)) : 0f; var turn = Quaternion.LookRotation(seat + Vector3.down * 0.03f * k - from) * Quaternion.Euler(0, 0, lunge && !soft ? Random.Range(-3.5f, 3.5f) : 0f);
                    float ease = Mathf.SmoothStep(0, 1, t / 0.2f); Cam.transform.SetPositionAndRotation(Vector3.Lerp(start, from, ease), Quaternion.Slerp(startTurn, turn, ease)); Cam.fieldOfView = Mathf.Lerp(view, lunge ? 66f : 50f, ease);
                    glow.transform.position = from + Vector3.down * 0.22f + hush.transform.right * 0.16f * side; glow.intensity = lunge ? (Options.Now.calmLights ? 0.09f : Random.Range(0.05f, 0.14f)) : 0.13f * ease;
                }
                yield return null;
            }
            him.stare = null; him.mouth = 0;
`+a.slice(i1);
a=a.replace("torch.intensity = Mathf.MoveTowards(torch.intensity, torchPower * (dip ? 0.25f : 1f - near * 0.2f), dt * torchPower * 9f);","// Eyes get used to a bright wall. So the beam is weaker on things right in front of you, and reaches far in an open hall.\n            float far = Physics.Raycast(torchPivot.position, torchPivot.forward, out var wall, 9f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? wall.distance : 9f; torchReach = Mathf.Lerp(torchReach, Mathf.Lerp(0.07f, 1f, Mathf.Clamp01(far / 8f)), 1f - Mathf.Exp(-6f * dt)); torch.intensity = Mathf.MoveTowards(torch.intensity, torchPower * torchReach * (dip ? 0.25f : 1f - near * 0.2f), dt * torchPower * 9f);").replace('torchPower, coughIn,','torchPower, torchReach = 0.5f, coughIn,');
if(!a.includes('torchReach = Mathf'))throw new Error('torch'); fs.writeFileSync('draft/PlayerAvatar.cs',a);
rep('draft/Lettering.cs',[['k.AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 });','k.AddRange(new[] { b, b + 2, b + 1, b, b + 3, b + 2 });']]);
rep('draft/Hands.cs',[['            if (owner == null || left == null) return; float dt','            if (owner == null || left == null) return; if (BoardView.Page != null && paper != null && paper.sharedMaterial.mainTexture != BoardView.Page) { var pm = paper.material; pm.mainTexture = BoardView.Page; pm.SetTexture("_EmissionMap", BoardView.Page); pm.SetColor("_EmissionColor", Color.white * 0.07f); } float dt']]);
rep('draft/HudView.cs',[
['            Aim(play && !menu);','            foreach (var e in new[] { job, teach, team, captions, call, prompt, marks, air, struggle, stitches }) e.style.visibility = me.Scared ? Visibility.Hidden : StyleKeyword.Null;\n            Aim(play && !menu);'],
['act.style.opacity = cap.style.opacity = reason == null ? 1f : 0.45f;','act.style.opacity = cap.style.opacity = reason == null ? 1f : 0.6f;'],
['            if (tipUntil > 0) { if (Time.time < tipUntil) return;','            if (tipUntil > 0) { bool done = me.Torch.Value && teachTitle.text.EndsWith("flashlight"); if (Time.time < tipUntil && !done) return;'],
]);
rep('draft_ui/Style.uss',[
['.prline { flex-direction: row; align-items: center; }','.prline { flex-direction: row; align-items: center; padding: 14px 70px; margin-top: -14px; background-image: resource("Pictures/Band"); -unity-background-scale-mode: stretch-to-fill; }'],
['.call { position: absolute; left: 0; right: 0; top: 23%; align-items: center; }','.call { position: absolute; left: 12%; right: 12%; top: 20%; padding: 44px 0; align-items: center; background-image: resource("Pictures/Band"); -unity-background-scale-mode: stretch-to-fill; }'],
['.captions { position: absolute; left: 0; right: 0; bottom: 120px; align-items: center; }','.captions { position: absolute; left: 56px; bottom: 120px; align-items: flex-start; }'],
['.teach { position: absolute; left: 0; right: 0; bottom: 210px;','.teach { position: absolute; left: 0; right: 0; bottom: 124px;'],
]);
rep('draft/HudView.cs',[['captions.style.transformOrigin = teach.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));','captions.style.transformOrigin = new TransformOrigin(0, Length.Percent(100)); teach.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));']]);
rep(P+'Editor/Art.cs',[
['            int w = sides + 1;\n','            foreach (var end in radius > 0.012f ? new[] { 0, path.Count - 1 } : new int[0])\n            {\n                var d = (end == 0 ? path[0] - path[1] : path[end] - path[end - 1]).normalized; int c = b.v.Count; b.v.Add(path[end]); b.n.Add(d); b.t.Add(new Vector4(side.x, side.y, side.z, 1)); b.uv.Add(Vector2.zero);\n                for (int k = 0; k <= sides; k++) { var p = b.v[start + end * (sides + 1) + k]; float a = k * Mathf.PI * 2 / sides; b.v.Add(p); b.n.Add(d); b.t.Add(new Vector4(side.x, side.y, side.z, 1)); b.uv.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius); }\n                for (int k = 0; k < sides; k++) b.tri.AddRange(end == 0 ? new[] { c, c + k + 1, c + k + 2 } : new[] { c, c + k + 2, c + k + 1 });\n            }\n            int w = sides + 1;\n'],
['{ "floor painted", T("concrete_floor_painted", 3.4f, "4f5e58") }','{ "floor painted", T("hangar_concrete_floor", 3f, "48554f") }'],
['{ "ceiling", T("ceiling_interior", 3f, "7e786c") }','{ "ceiling", T("ceiling_interior", 3f, "7e786c", 0.6f, 0.3f) }'],
['{ "pipe", T("rusty_painted_metal", 1.2f, "5d625c", 0.9f) }','{ "pipe", T("green_metal_rust", 1.5f, "5d625c", 0.8f) }'],
['{ "HushTape", C("a08838", 0.2f) },','{ "HushTape", C("a08838", 0.2f) }, { "HushMouth", C("1c0406", 0.62f) }, { "HushThread", C("1a1210", 0.2f) }, { "torch body", C("1b1c1e", 0.42f) }, { "torch glass", G("fff4dc", "ffe0b0", 5f) },'],
['m.SetFloat("Normal_Blend", 0f);','m.SetFloat("Normal_Blend", wet ? 0.94f : 0f);'],
]);
rep(P+'Editor/Works.cs',[
['Tube("iron", new[] { P(0.05f, 1.95f, 0.04f), P(0.05f, 1.95f, 0.1f) }, 0.2f, 26, 0); Disc("paper", P(0.05f, 1.95f, 0.1f), 0);','Tube("iron", new[] { P(0.05f, 1.95f, 0.04f), P(0.05f, 1.95f, 0.1f) }, 0.2f, 30, 0); Tube("paper", new[] { P(0.05f, 1.95f, 0.095f), P(0.05f, 1.95f, 0.103f) }, 0.178f, 30, 0); Tube("iron", new[] { P(0.05f, 1.95f, 0.1f), P(0.05f, 1.95f, 0.118f) }, 0.018f, 14, 0); for (int i = -5; i <= 5; i++) { var q = Quaternion.Euler(0, 0, i * 20f); Beam(i <= -4 ? "hazard red" : "black", P(0.05f, 1.95f, 0.104f) + q * P(0, 0.152f, 0), P(i % 5 == 0 ? 0.01f : 0.006f, i % 5 == 0 ? 0.036f : 0.022f, 0.004f), q, 0); }'],
['Beam("paper", P(0.05f, 1.95f, 0.103f), P(0.3f, 0.24f, 0.006f), null, 0); Beam("lamp red", P(0.05f, 2.06f, 0.108f), P(0.014f, 0.05f, 0.004f), null, 0);',''],
['pin.localPosition = new Vector3(0.05f, 1.88f, 0.112f);','pin.localPosition = new Vector3(0.05f, 1.95f, 0.112f);'],
['new Vector3(0, 0.075f, 0), new Vector3(0.009f, 0.15f, 0.004f), null, 0)','new Vector3(0, 0.055f, 0), new Vector3(0.008f, 0.17f, 0.004f), null, 0)'],
['r.renderingLayerMask = 1u; } h.rig = m.transform;','r.renderingLayerMask = 1u; if (r is SkinnedMeshRenderer s) s.updateWhenOffscreen = true; } h.rig = m.transform;'],
['ld.affectsVolumetricFog = true;','ld.affectsVolumetricFog = true; ld.volumetricMultiplier = 0.16f;'],
]);
let w=fs.readFileSync(P+'Editor/Works.cs','utf8'); const j0=w.indexOf('h.torch = Part("Flashlight"'), j1=w.indexOf('h.board = Part("Clipboard"'); w=w.slice(0,j0)+`h.torch = Part("Flashlight", g.transform, () =>
            {
                Vector3 Z(float z) => new Vector3(0, 0, z); void Ringed(string look, float a, float b, float r) => Tube(look, new[] { Z(a), Z(b) }, r, 22, 0, 0);
                Ringed("torch body", -0.115f, 0.05f, 0.0165f); Ringed("torch body", -0.128f, -0.108f, 0.0185f); for (int i = 0; i < 9; i++) Ringed("rubber", -0.095f + i * 0.0125f, -0.0885f + i * 0.0125f, 0.0178f); Ringed("torch body", 0.045f, 0.062f, 0.0205f); Ringed("torch body", 0.06f, 0.078f, 0.0245f); Ringed("torch body", 0.076f, 0.112f, 0.0285f); Ringed("chrome", 0.108f, 0.117f, 0.0302f); Ringed("torch glass", 0.11f, 0.1175f, 0.026f); Tube("hazard red", new[] { new Vector3(0, 0.014f, 0.032f), new Vector3(0, 0.0235f, 0.032f) }, 0.0065f, 12, 0, 0);
            }); `+w.slice(j1); fs.writeFileSync(P+'Editor/Works.cs',w);
