import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Scripts/';
const rep=(f,a,b)=>{let t=fs.readFileSync(R+f,'utf8');if(t.split(a).length!=2)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);fs.writeFileSync(R+f,t.replace(a,()=>b));};
rep('AutoTest.cs','|| Arg("-msdo") != null;','|| Arg("-msdo") != null || Arg("-msviews") != null;');
rep('AutoTest.cs','if (Arg("-mspink") != null) yield return Pink(); else','if (Arg("-mspink") != null) yield return Pink(); else if (Arg("-msviews") != null) yield return Views(); else');
fs.writeFileSync(R+'AutoTest.Views.cs',`using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>Pictures from fixed places in the running game, so the built game can be held next to the editor.</summary>
    public partial class AutoTest
    {
        /// <summary>-msviews "name,x,y,z,pitch,yaw;..." -msshots folder -mspower off,on. Writes the frame rate of every place too.</summary>
        IEnumerator Views()
        {
            Session.Host(true); yield return In(60); float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            me.Bot = () => default; g.ServerClockIn(); me.SafeUntil = Time.time + 9999f; yield return new WaitForSecondsRealtime(1f);
            var old = Camera.main; var cam = new GameObject("Picture camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.CopyFrom(old); cam.fieldOfView = 72f;
            var d = cam.GetUniversalAdditionalCameraData(); var od = old.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = od.antialiasing; d.antialiasingQuality = od.antialiasingQuality; d.dithering = true; d.stopNaN = true; d.volumeLayerMask = od.volumeLayerMask; d.volumeTrigger = cam.transform; old.enabled = false;
            foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include)) c.enabled = false; foreach (var u in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsInactive.Include)) if (u.rootVisualElement != null) u.rootVisualElement.style.display = UnityEngine.UIElements.DisplayStyle.None;
            me.MoveRpc(new Vector3(-21f, 0.1f, -19f), 0); Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; var views = Arg("-msviews").Split(';').Select(q => q.Split(',')).ToArray();
            foreach (string power in (Arg("-mspower") ?? "off,on").Split(','))
            {
                if (power == "on" && !g.Power.Value) g.first.ServerFinishForTest(); yield return new WaitForSecondsRealtime(4f);
                foreach (var q in views)
                {
                    cam.transform.SetPositionAndRotation(new Vector3(F(q[1]), F(q[2]), F(q[3])), Quaternion.Euler(F(q[4]), F(q[5]), 0)); yield return new WaitForSecondsRealtime(1.1f);
                    int n = 0; float t = 0; while (t < 1.2f) { t += Time.unscaledDeltaTime; n++; yield return null; } Log("VIEW " + q[0] + " " + power + " fps " + N(n / t)); Picture(q[0] + "_" + power); yield return new WaitForSecondsRealtime(0.35f);
                }
            }
        }
    }
}
`);
