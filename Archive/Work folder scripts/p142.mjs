import fs from 'fs'; const L='st2/Assets/MonsterSuit/Editor/ApronLab.cs'; let l=fs.readFileSync(L,'utf8').replace(/\r\n/g,'\n'); const r=(a,b)=>{if(l.split(a).length!==2)throw a;l=l.replace(a,()=>b)};
const i=l.indexOf("                    if (shot < 6 && i >="),j=l.indexOf("                }\n                File.WriteAllBytes",i); if(i<0||j<0) throw 'cut';
l=l.slice(0,i)+`                    if (shot < 5 && i >= rate * 0.8f + shot * rate * 0.13f) { Shoot(shot, shot % 2 == 0 ? 34 : -34); shot++; } if (n > 0 && far >= high) Shoot(5, at.x > 0 ? 25 : -25);
                    void Shoot(int k, float side)
                    {
                        // A body that is drawn several times in one frame of the editor shows its first pose every time. So a frozen copy is drawn.
                        var skin = t.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(q => q.sharedMesh.vertexCount).First(); var mesh = new Mesh(); skin.BakeMesh(mesh, true); var copy = new GameObject("Copy"); copy.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation); copy.transform.localScale = skin.transform.lossyScale; copy.AddComponent<MeshFilter>().sharedMesh = mesh; copy.AddComponent<MeshRenderer>().sharedMaterials = skin.sharedMaterials; skin.enabled = false;
                        var eye = t.position + Quaternion.AngleAxis(side, Vector3.up) * t.forward * 4.3f + Vector3.up * 1.15f; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(t.position + t.forward * 0.1f + Vector3.up * 0.95f - eye)); cam.Render(); RenderTexture.active = rt; strip.ReadPixels(new Rect(0, 0, P, P), P * k, 0); RenderTexture.active = null; skin.enabled = true; Object.DestroyImmediate(copy); Object.DestroyImmediate(mesh);
                    }
`+l.slice(j);
fs.writeFileSync(L,l);
