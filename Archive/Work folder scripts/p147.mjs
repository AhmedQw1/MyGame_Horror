import fs from 'fs'; const B='st2/Assets/MonsterSuit/';
const ed=(f,rs)=>{let s=fs.readFileSync(B+f,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(s.split(a).length!==2)throw f+' '+(s.split(a).length-1)+'x: '+a.slice(0,110);s=s.replace(a,()=>b)}fs.writeFileSync(B+f,s)};
ed('Scripts/Apron.cs',[
["var front = m.MultiplyVector(Vector3.forward); front.y = 0; if (front.sqrMagnitude < 0.04f) front = root.forward;","var front = Vector3.Cross(m.MultiplyVector(Vector3.right), Vector3.up); if (front.sqrMagnitude < 0.04f) front = root.forward; // Taken from his side, because when he bends down his front looks at the floor.\n           "],
["if (o.z < far * 0.35f || far > 0.2f) continue;","if (o.z < far * -0.2f || far > 0.2f) continue;"],
["for (int k = 0; k < 8; k++)","for (int k = 0; k < 7; k++)"],
["                    for (int n = Cols; n < All; n++) { bool right = n % Cols < Cols - 1; if (right) Push(n, n + 1);","                    if (k >= 5) for (int n = Cols; n < All; n++) { bool right = n % Cols < Cols - 1; if (right) Push(n, n + 1);"],
["var q = p[n]; q.y = math.max(q.y, floor); p[n] = q;","var q = p[n]; q.y = math.max(q.y, floor); q.z = math.max(q.z, aim[n % Cols].z + made[n].z - made[n % Cols].z - 0.04f - 0.14f * firm); p[n] = q;"]]);
ed('Scripts/Door.cs',[["public void Listen() => shiver = 1f; float shiver;","public void Listen() => shiver = 1f; float shiver; public bool Trembles => shiver > 0;"]]);
ed('Scripts/AutoTest.Scout.cs',[["int sniffs = 0; void Count(string s, Vector3? at, bool m) { if (s == \"Sniffing\") sniffs++; } Sfx.Caption += Count; yield return new WaitForSecondsRealtime(3f); Sfx.Caption -= Count;","int sniffs = 0; for (float t = 0; t < 3f; t += Time.unscaledDeltaTime) { if (d.Trembles) sniffs = 1; yield return null; }"]]);
ed('Scripts/HudView.cs',[["float r = h * 0.0235f;","float r = h * 0.021f;"],
["for (int i = 0; i < 26; i++) { float a = i / 26f * Mathf.PI * 2f, d = r * size * (1f + (Rough(seed + salt, i) - 0.5f) * rough);","for (int i = 0; i < 52; i++) { float a = i / 52f * Mathf.PI * 2f, d = r * size * (1f + ((Rough(seed + salt, i / 2) + Rough(seed + salt, (i + 1) / 2 % 26)) * 0.5f - 0.5f) * rough);"],
["Blot(2.1f, 0.05f, new Color(1f, 0.55f, 0.2f, 0.07f), 0); Blot(1.62f, 0.08f, new Color(1f, 0.55f, 0.2f, 0.13f), 1);","for (int k = 0; k < 14; k++) Blot(3f - k * 0.13f, 0.03f, new Color(1f, 0.55f, 0.2f, 0.012f + 0.0022f * k), 0);"]]);
// the bench comes from standing, as he does in the game
ed('Editor/ApronLab.cs',[
["AnimationPlayableOutput.Create(graph, \"Body\", animator).SetSourcePlayable(play);","var stand = AnimationClipPlayable.Create(graph, body.book.Get(\"idle-subtle\")); var mix = AnimationMixerPlayable.Create(graph, 2); graph.Connect(stand, 0, mix, 0); graph.Connect(play, 0, mix, 1); mix.SetInputWeight(0, 1); AnimationPlayableOutput.Create(graph, \"Body\", animator).SetSourcePlayable(mix);"],
["graph.Evaluate(dt); if (clip","float w = Mathf.InverseLerp(rate * 0.5f, rate * 0.8f, i); mix.SetInputWeight(0, 1 - w); mix.SetInputWeight(1, w); graph.Evaluate(dt); if (clip"],
["if (i < rate * 0.4f) continue;","if (i < rate * 0.7f) continue;"],["i >= rate * 0.8f + shot * rate * 0.13f","i >= rate * 0.78f + shot * rate * 0.17f"],["(int)(rate * 2.6f)","(int)(rate * 3f)"]]);
