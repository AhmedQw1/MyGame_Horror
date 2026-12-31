import fs from 'fs';let p,f;const open=n=>{f='proj/Assets/MonsterSuit/'+n;p=fs.readFileSync(f,'utf8')},save=()=>fs.writeFileSync(f,p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
open('Editor/ArtImport.cs');
r('GetVersion() => 3','GetVersion() => 4');
r('            var c = t.GetPixels32();\n            for (int i = 0; i < c.Length; i++) { c[i].r = (byte)(c[i].r * 0.4f);',`            var c = t.GetPixels32();
            // Some packs only have a picture of the roughness in here. Read as metal and shade it turns marble into steel and fur into soot.
            long metal = 0, shade = 0, apart = 0; int n = 0;
            for (int i = 0; i < c.Length; i += 31) { metal += c[i].r; shade += c[i].g; apart += Mathf.Abs(c[i].r - c[i].g); n++; }
            bool gray = apart < n * 3 && metal > n * 8;
            bool noMetal = gray || assetPath.Contains("/Surfaces/"), noShade = gray || shade < n * 20;
            for (int i = 0; i < c.Length; i++) { c[i].r = noMetal ? (byte)0 : (byte)(c[i].r * 0.4f); if (noShade) c[i].g = 255;`);save();
open('Scripts/AutoTest.cs');
r('            foreach (var at in new[] { new Vector3(-9f, 0.1f, -8f)','            foreach (var scale in new[] { 1f, 0.77f, 0.5f }) { Sharpness.Use(scale); Log("--- picture scale " + scale);\n            foreach (var at in new[] { new Vector3(-9f, 0.1f, -8f)');
r('Screen.width + "x" + Screen.height);\n            }','Screen.width + "x" + Screen.height);\n            }\n            }');save();
open('Scripts/GameHud.cs');
r('            pick = PlayerPrefs.GetInt(GameDirector.SaveKey);\n        }',`            pick = PlayerPrefs.GetInt(GameDirector.SaveKey);
            Sharpness.Full = Sharpness.Full;
        }

        void OnDestroy() => Sharpness.Restore();`);
r('            Text(new Rect(0, y + 60, w, 30), message','            if (GUI.Button(new Rect(x, y + 62, 380, 34), Sharpness.Full ? "Picture: full sharpness" : "Picture: smooth and fast", tiny)) Sharpness.Full = !Sharpness.Full;\n            Text(new Rect(rx, y + 64, 460, 30), message');
r('button, field;','button, field, tiny;');
r('            field = new GUIStyle(button)','            tiny = new GUIStyle(button) { fontSize = 16 };\n            field = new GUIStyle(button)');
r('hover = { background = lit, textColor = Gold }','hover = { background = warm, textColor = Gold }');
r('            button = new GUIStyle(mid)','            var warm = new Texture2D(1, 1); warm.SetPixel(0, 0, new Color(0.2f, 0.11f, 0.09f, 0.92f)); warm.Apply();\n            button = new GUIStyle(mid)');save();
open('Editor/Palace.cs');r('L(-27, Up + 3.4f, -12f, cool, 20f, 15f)','L(-27, Up + 3.4f, -12f, new Color(1f, 0.74f, 0.62f), 15f, 15f)');save();
