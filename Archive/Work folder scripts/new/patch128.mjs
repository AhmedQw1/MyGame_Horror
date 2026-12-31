// a test that reads the job paper with real key presses
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',C=S+'st2/Assets/MonsterSuit/Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(C+'AutoTest.Scout.cs',[
 ['else if (mode == "bank") Bank();','else if (mode == "paper") yield return PaperTest(); else if (mode == "bank") Bank();'],
 ['        /// <summary>Drives at the railway bank from both sides,',`        /// <summary>Takes the job off the door, shows it as clear text and puts it back, with real presses of the keys. One press must never do two things.</summary>
        IEnumerator PaperTest()
        {
            var trip = Arrival.Instance; if (trip == null) { Log("PAPER no arrival"); yield break; } trip.Stage.Value = Trip.Out; trip.Geared.Value = 15; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; var keys = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); int wrong = 0;
            var panel = Resources.Load<UnityEngine.UIElements.PanelSettings>("Panel"); var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32); panel.targetTexture = rt; panel.clearColor = true; panel.colorClearValue = new Color(0.12f, 0.13f, 0.17f); foreach (var u in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsInactive.Include)) if (u.rootVisualElement != null) u.rootVisualElement.style.display = UnityEngine.UIElements.DisplayStyle.Flex;
            var at = trip.clip.position; at.y = 0.1f; me.MoveRpc(at + Vector3.back * 1.2f, 0); yield return new WaitForSecondsRealtime(1.5f); bool Open() => trip.PaperUntil > Time.time;
            IEnumerator Press(Key k, bool use) { InputSystem.QueueStateEvent(keys, new KeyboardState(k)); for (int i = 0; i < 8; i++) { if (use) trip.JobUse(1, me); yield return null; } InputSystem.QueueStateEvent(keys, new KeyboardState()); yield return null; }
            void Must(string what, bool good) { Log("PAPER " + what + ": " + (good ? "good" : "WRONG")); if (!good) wrong++; }
            IEnumerator Shot(string name) { yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForEndOfFrame(); var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(88)); Destroy(tex); }
            yield return Press(Key.E, true); yield return new WaitForSecondsRealtime(0.5f); Must("E takes it off the door", Open()); yield return Shot("paper"); yield return Press(Key.Tab, false); yield return Shot("paper_text"); Must("still open after Tab", Open());
            float t = Time.time; yield return Press(Key.E, true); Must("E puts it back at once", !Open()); yield return new WaitForSecondsRealtime(1f); Must("it stays there", !Open()); yield return Press(Key.E, true); yield return new WaitForSecondsRealtime(0.5f); Must("E takes it again", Open()); yield return Press(Key.E, true); yield return new WaitForSecondsRealtime(0.5f); Must("and back again", !Open()); Log("PAPER done, " + wrong + " wrong"); panel.targetTexture = null;
        }

        /// <summary>Drives at the railway bank from both sides,`],
]);
{ const p=C+'AutoTest.Scout.cs'; let t=fs.readFileSync(p,'utf8'); if(!t.includes('using UnityEngine.InputSystem;')) t=t.replace('using UnityEngine;\n','using UnityEngine;\nusing UnityEngine.InputSystem;\nusing UnityEngine.InputSystem.LowLevel;\n'); fs.writeFileSync(p,t); }
