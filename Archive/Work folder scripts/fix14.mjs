import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
let s=fs.readFileSync('draft/AutoTest.cs','utf8'); s=s.split('new WaitForSeconds(').join('new WaitForSecondsRealtime(');
s=s.replace('// ---------- how fast ----------',`// ---------- which effect is broken ----------

        IEnumerator Pink()
        {
            yield return new WaitForSecondsRealtime(1f); var cam = Camera.main; var d = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam); var asset = (UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
            IEnumerator See(string n) { yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForEndOfFrame(); var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); int pink = 0; var c = t.GetPixels32(); foreach (var q in c) if (q.r > 240 && q.b > 240 && q.g < 15) pink++; Log("PINK " + n + " " + pink * 100 / c.Length + "%"); File.WriteAllBytes(Path.Combine(dir, n + ".jpg"), t.EncodeToJPG(80)); Destroy(t); }
            yield return See("all"); d.renderPostProcessing = false; yield return See("no_post"); d.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.None; yield return See("no_aa"); asset.renderScale = 1f; yield return See("scale_1"); asset.supportsHDR = false; yield return See("no_hdr");
            foreach (var f in asset.rendererDataList[0].rendererFeatures) { if (f == null) { Log("PINK empty feature"); continue; } f.SetActive(false); yield return See("no_" + f.name); } d.requiresColorTexture = false; d.requiresDepthTexture = false; yield return See("no_copies"); cam.cullingMask = 0; yield return See("nothing"); d.renderShadows = false; yield return See("no_shadows");
        }

        // ---------- how fast ----------`);
s=s.replace('if (Arg("-msmenu") != null) yield return Menus();','if (Arg("-mspink") != null) yield return Pink(); else if (Arg("-msmenu") != null) yield return Menus();').replace('dir = Arg("-msshots") ?? Arg("-msmenu")','dir = Arg("-msshots") ?? Arg("-mspink") ?? Arg("-msmenu")').replace('|| Arg("-msspeed") != null;','|| Arg("-msspeed") != null || Arg("-mspink") != null;');
fs.writeFileSync('draft/AutoTest.cs',s);
let q=fs.readFileSync('draft/Screens.cs','utf8'); const m=q.match(/.{0,160}BoardView>.{0,60}/); console.log(m[0]);
