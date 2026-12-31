import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,90));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
const P='proj/Assets/MonsterSuit/';
rep('draft/Hands.cs',[
['Solve(right, new Vector3(0.23f, -0.22f, 0.4f) + bob, new Vector3(-0.85f, 0.25f, 0.35f), new Vector3(0.1f, 1f, 0f), 0.95f, dt);','Solve(right, new Vector3(0.21f, -0.205f, 0.42f) + bob, new Vector3(-0.2f, -0.56f, 0.7f), new Vector3(-1f, 0.2f, 0f), 0.97f, dt, 11f, new Vector3(-0.03f, 0.06f, 1f));'],
['Solve(left, new Vector3(-0.16f, -0.19f, 0.36f) + bob, new Vector3(0.35f, 0.75f, 0.35f), new Vector3(0.15f, 0.2f, -1f), 0.25f, dt);','Solve(left, new Vector3(-0.2f, -0.175f, 0.37f) + bob, new Vector3(0.7f, 0.65f, 0.15f), new Vector3(0.25f, 0.1f, -1f), 0.02f, dt, 11f, new Vector3(0.45f, 0.6f, -0.65f));'],
['BoardAt = new Vector3(0.11f, 0.115f, 0.01f)','BoardAt = new Vector3(0.165f, 0.115f, -0.054f)'],
['Color.white * 0.07f','Color.white * 0.16f'],
['Arm left, right; Renderer skin;','Arm left, right; Light spill; Renderer skin;'],
['skin = r; bare = skin.sharedMaterial;','skin = r; bare = skin.sharedMaterial; spill = new GameObject("Spill").AddComponent<Light>(); spill.transform.SetParent(torch, false); spill.transform.localPosition = new Vector3(-0.05f, 0.16f, 0.05f); spill.type = LightType.Point; spill.range = 0.75f; spill.intensity = 0.018f; spill.color = new Color(1f, 0.93f, 0.82f); spill.shadows = LightShadows.None;'],
]);
let b=fs.readFileSync(P+'Scripts/Puppet.cs','utf8'); b=b.replace('float mouthNow;','float mouthNow = -1f;').replace('Quaternion.LookRotation(stare.Value - Face)','Quaternion.LookRotation(stare.Value - head.position - Vector3.up * 0.11f)'); fs.writeFileSync(P+'Scripts/Puppet.cs',b);
rep('draft/PlayerAvatar.cs',[
['Mathf.Lerp(0.36f, 0.27f, (t - still) / (total - still))','Mathf.Lerp(0.46f, 0.34f, (t - still) / (total - still))'],
['lunge ? 66f : 50f','lunge ? 64f : 50f'],
['side * 14f + (soft','side * 10f + (soft'],
['Vector3.down * Mathf.Lerp(0.1f, 0.05f, k)','Vector3.down * Mathf.Lerp(0.08f, 0.01f, k)'],
]);
rep('draft/AutoTest.cs',[['start = Time.time; path = new NavMeshPath();','start = Time.time; path = new NavMeshPath(); Application.wantsToQuit += () => { Log("the game is closing"); return true; };']]);
let y=fs.readFileSync('draft_ui/Style.uss','utf8'); const i=y.indexOf('.board {'), j=y.indexOf('/* ---- the end'); y=y.slice(0,i)+y.slice(i,j).replace(/font-size: (\d+)px/g,(m,n)=>`font-size: ${Math.round(n*(n>50?1.12:1.3))}px`).replace('padding: 46px 52px','padding: 40px 44px').replace('letter-spacing: 3px','letter-spacing: 2px').replace('.bbox { width: 32px; height: 32px;','.bbox { width: 38px; height: 38px;')+y.slice(j); fs.writeFileSync('draft_ui/Style.uss',y);
rep('draft/BoardView.cs',[['foot.style.fontSize = 26','foot.style.fontSize = 34'],['"HOLLOW & SONS   " + ','"" + ']]);
rep(P+'Editor/Art.cs',[['radius > 0.012f ? new','radius > 0.012f && radius < 0.25f ? new'],['wet ? 0.94f : 0f','wet ? 1f : 0f'],['C("1c0406", 0.62f)','C("1a0305", 0.24f)']]);
let h=fs.readFileSync('art2/people.py','utf8'); h=h.replace('((15, .012), (11, .022))','((15, .015), (11, .026))').replace('+ .004 + .006 * math.sin(t * math.pi)','+ .013 + .004 * math.sin(t * math.pi)').replace("k = mesh.shape_key_add(name='Scream', from_mix=False)","k = mesh.shape_key_add(name='Scream', from_mix=False); k.value = 0"); fs.writeFileSync('art2/people.py',h);
