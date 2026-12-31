import fs from 'fs'; import {ed} from './ed.mjs'
const f='st2/Assets/MonsterSuit/Scripts/AutoTest.cs'; let s=fs.readFileSync(f,'utf8'); const a=s.indexOf('            // A hidden game has no screen to copy'), b=s.indexOf('        IEnumerator Start()'); if(a<0||b<0) throw 1;
s=s.slice(0,a)+`            // A hidden game has no screen to copy, so for one picture the camera draws into a texture. Only when somebody asks, it costs time.
            if (Arg("-mspics") != null && !taking) StartCoroutine(Take(name));
        }
        bool taking;
        IEnumerator Take(string name)
        {
            var cam = Camera.main; if (cam == null) yield break; taking = true; var size = (Arg("-msres") ?? "1280x720").Split('x').Select(int.Parse).ToArray(); var rt = RenderTexture.GetTemporary(size[0], size[1], 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var was = cam.targetTexture; cam.targetTexture = rt; yield return null; yield return new WaitForEndOfFrame(); if (cam != null) cam.targetTexture = was;
            var tex = new Texture2D(size[0], size[1], TextureFormat.RGB24, false); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, size[0], size[1]), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(90)); Destroy(tex); RenderTexture.ReleaseTemporary(rt); taking = false;
        }

`+s.slice(b); fs.writeFileSync(f,s);
ed('Editor/Outside.Gas.cs',[['P(xb - 0.02f, 1.27f, 1.6f)','P(xb - 0.004f, 1.09f, 1.6f)']])
ed('Editor/Outside.Gate.cs',[['G(x + 0.12f, lo, -0.03f), 60','G(x + 0.02f, lo, -0.03f), 60']])
