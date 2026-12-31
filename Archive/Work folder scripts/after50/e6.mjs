import {ed} from './ed.mjs'
ed('Scripts/AutoTest.cs',[['void Picture(string name) { if (dir != null) ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png")); }',
`void Picture(string name)
        {
            if (dir == null) return; if (!Application.isBatchMode) { ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png")); return; }
            // A hidden game has no screen to copy, so the camera draws once more into a picture of its own. Only when somebody asks, it costs time.
            var cam = Camera.main; if (cam == null || Arg("-mspics") == null) return; var size = (Arg("-msres") ?? "1280x720").Split('x').Select(int.Parse).ToArray(); var rt = RenderTexture.GetTemporary(size[0], size[1], 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = was;
            var tex = new Texture2D(size[0], size[1], TextureFormat.RGB24, false); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, size[0], size[1]), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(90)); Destroy(tex); RenderTexture.ReleaseTemporary(rt);
        }`]])
ed('Editor/Outside.Gas.cs',[['P(xb - 0.02f, 1.29f, 1.6f)','P(xb - 0.02f, 1.27f, 1.6f)'],['Put("old_tyre", P(12.35f, 0.052f, -6.9f)','Put("old_tyre", P(12.62f, 0.075f, -7.3f)']])
ed('Editor/Outside.Gate.cs',[['lo + 0.03f, -0.08f), 24','lo, -0.03f), 60']])
ed('Editor/Outside.Drive.cs',[['Block("Trash can", P(-0.35f, 0.4f, 2.62f)','Block("Trash can", P(-0.35f, 0.4f, 2.74f)']])
console.log('ok')
