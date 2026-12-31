import fs from 'fs';const F='proj/Assets/MonsterSuit/Scripts/AutoTest.cs';let p=fs.readFileSync(F,'utf8');
const r=(x,y)=>{if(!p.includes(x))throw 'miss '+x;p=p.replace(x,()=>y)};
r('t > 75f && gd.State','t > 22f && gd.State');
r('ScreenCapture.CaptureScreenshot(Path.Combine(folder, "game.png"));\n            yield return new WaitForSeconds(1f);',`ScreenCapture.CaptureScreenshot(Path.Combine(folder, "game.png"));
            yield return new WaitForSeconds(1f);
            // How fast it really draws, with nothing holding it back.
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
            var me = PlayerAvatar.Local; var gd = GameDirector.Instance;
            me.Bot = () => new Controls { look = new Vector2(1.5f, 0) };
            gd.ServerLevel(4);
            foreach (var at in new[] { new Vector3(-9f, 0.1f, -8f), new Vector3(0, 6.1f, 10f), new Vector3(0, 0.1f, -18f), new Vector3(-20f, 0.1f, 6f), new Vector3(20f, 0.1f, 8f), new Vector3(-20f, 6.1f, 3f), new Vector3(-16f, 0.1f, -22f), new Vector3(-17f, -4.4f, 6f) })
            {
                me.TeleportRpc(at, 0f);
                yield return new WaitForSeconds(0.7f);
                float t = 0, worst = 0; int n = 0;
                while (t < 3f) { yield return null; t += Time.unscaledDeltaTime; worst = Mathf.Max(worst, Time.unscaledDeltaTime); n++; }
                Log("draws " + Map.RoomName(at) + " at " + (n / t).ToString("0") + " FPS, slowest frame " + (worst * 1000f).ToString("0") + " ms, " + Screen.width + "x" + Screen.height);
            }`);
fs.writeFileSync(F,p);
