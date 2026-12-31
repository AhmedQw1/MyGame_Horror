import fs from 'fs'; import {ed} from '../after50/ed.mjs'
ed('Scripts/AutoTest.Scout.cs',[[`string mode = Arg("-msmode") ?? "see"; `,`string mode = Arg("-msmode") ?? "see"; if (mode == "things") { yield return Things(); continue; } `]])
ed('Scripts/AutoTest.Drawn.cs',[[`readonly Queue<string> wanted = new Queue<string>();`,`readonly Queue<string> wanted = new Queue<string>(); RenderTexture words; int wordsAt = -1;`],
[`        void LateUpdate()
        {
`,`        /// <summary>A hidden game has no screen, so everything that is written on it goes to a picture of its own, and is laid over the picture of the camera.</summary>
        void Words(Texture2D tex)
        {
            var over = new Texture2D(picture.width, picture.height, TextureFormat.RGBA32, false); RenderTexture.active = words; over.ReadPixels(new Rect(0, 0, picture.width, picture.height), 0, 0); RenderTexture.active = null; var a = tex.GetPixels32(); var b = over.GetPixels32();
            byte Mix(byte under, byte on, float clear) => (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.LinearToGammaSpace(Mathf.GammaToLinearSpace(on / 255f) + Mathf.GammaToLinearSpace(under / 255f) * clear) * 255f), 0, 255);
            for (int i = 0; i < a.Length; i++) { if (b[i].a == 0) continue; float c = 1f - b[i].a / 255f; a[i] = new Color32(Mix(a[i].r, b[i].r, c), Mix(a[i].g, b[i].g, c), Mix(a[i].b, b[i].b, c), 255); } tex.SetPixels32(a); Destroy(over);
        }
        void LateUpdate()
        {
            if (wanted.Count > 0 && words == null && !always) { words = new RenderTexture(picture.width, picture.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var p = Resources.Load<UnityEngine.UIElements.PanelSettings>("Panel"); p.targetTexture = words; p.clearColor = true; p.colorClearValue = Color.clear; wordsAt = Time.frameCount + 4; }
            if (words != null && Time.frameCount < wordsAt) return;
`],[`RenderTexture.active = null; File.WriteAllBytes(wanted.Dequeue(), tex.EncodeToJPG(90));`,`RenderTexture.active = null; if (words != null) Words(tex); File.WriteAllBytes(wanted.Dequeue(), tex.EncodeToJPG(90));`]])
ed('Scripts/Item.cs',[[`(kind == ItemKind.Mask ? "Put on " : "Take ") + title;`,`(kind == ItemKind.Mask ? "Put on " : "Take ") + title + Use;
        /// <summary>What it is good for. Things without this are only there to play with.</summary>
        string Use => kind switch { ItemKind.Fuse => "  (Merry needs it)", ItemKind.Head or ItemKind.Hide or ItemKind.Claws => "  (for the sewing table)", ItemKind.Tape => "  (for the projector)", ItemKind.Pattern => "  (burn it in the furnace)", ItemKind.Battery => "  (for the cake float)", ItemKind.Key => "  (for the crate)", ItemKind.Coat => "  (for the ticket counter)", ItemKind.Hat => "  (Gerald wants it)", _ => "" };`]])
ed('Scripts/Options.cs',[[`now.dyeNames = true;`,`now.dyeNames = true; now.captions = true;`],[`captions = false`,`captions = true`]])
ed('Scripts/SettingsView.cs',[[`Switch("Hints on Normal", "The next step on the screen, marks that show the way, and tips. Easy always has them, Hard never does."`,`Switch("Hints on Normal", "How to do a job when you see it for the first time, tips on two nights, and help when the crew is lost. Easy always has them, Hard never does. The goal, the work order and the map are always there."`],
[`Choice("First lesson", "Shows the short lesson in the break room again.", () => O.taught ? 0 : 1, i => O.taught = i == 0, "Seen", "Show again");`,`Choice("First lesson", "Shows the short lesson and all tips again, as on your first night.", () => O.taught ? 0 : 1, i => { if (i == 0) O.taught = true; else O.Forget(); }, "Seen", "Show again");`]])
ed('Scripts/RoomView.cs',[[`levelText.Put(Rules.About(getLevel()));`,`levelText.Put((!Options.Now.taught && getLevel() != Level.Easy ? "First time here? Choose Easy.  " : "") + Rules.About(getLevel()));`]])
ed('Scripts/Screens.cs',[[`Tonight it is a costume factory. Finish the work orders and get back to the car before six in the morning.", "para");`,`Tonight it is a costume factory. Finish all work orders and drive away before six in the morning.", "para");`],
[`Card(1, "Work", "Hold up your order to see what to do and where. First Merry wants his face back, then he lights the place. The other jobs change every night."); Card(2, "Listen", "Work makes noise, and Mr. Hush hears it. When the lights shiver, he is close."); Card(3, "Wear the suit", "He leaves suits alone, as long as they stand still. You have a minute of air, and you cannot work in it."); Card(4, "Get out", "Caught means hanging in the fitting room. You can tear loose, but not every time. Start the big door at the dock, and run."); var f = Ui.Box(how, "foot"); Ui.Small(f, "Back", Back);`,`Card(1, "Do the jobs", "Your work order says what to do now, and where. The numbers are on the door signs. First you repair Merry, the giant head, and he turns on the lights."); Card(2, "Fool Mr. Hush", "He hunts people, not suits. When he is close: suit on, stand still, and he believes you. Move or run out of air, and he knows."); Card(3, "Or hide", "Get into a locker before he sees you, or run out of his sight. A flashing mark in the corner means he is coming."); Card(4, "If he catches you", "You hang in the fitting room, room 5. Break free, that costs one stitch. A friend can cut you down for free. No stitches left: you are out."); Card(5, "Get out", "After the last job, pull the lever at the loading dock, room 9. Hide while the big door opens. Then everybody into the car."); var f = Ui.Box(how, "foot"); Ui.Small(f, "Back", Back); replay = Ui.Small(f, "Show me the first lesson again", () => { Options.Now.Forget(); Options.Save(); replay.text = "The lesson comes on your next night"; });`],
[`        void How()
`,`        Button replay;
        void How()
`],[`"Mr. Hush never runs unless he sees you move.", "Noise carries.`,`"Suit on and standing still: Mr. Hush believes you. Suit on and walking: he does not.", "The number on your work order is the number on the door sign.", "Hold up your work order whenever you are lost. It shows a map.", "Mr. Hush never runs unless he sees you move.", "Noise carries.`]])
ed('Scripts/HudView.cs',[[`foreach (var e in new[] { prompt, captions, teach, job })`,`foreach (var e in new[] { prompt, captions, teach, job, sense, sign })`]])
ed('Editor/Furnish.Notes.cs',[[`Note("Note_Gerald", -21.85f, 1.7f, -3.1f, 90,`,`Note("Note_Gerald", -21.85f, 1.7f, -7.35f, 90,`]])
ed('Editor/Works.cs',[[`        static void TimeClock()
        {
`,`        /// <summary>The factory map next to the time clock. The sheet itself is drawn by the game, so the room of the job is always the right one.</summary>
        static void Plan()
        {
            var t = Art.Body("Factory map", root); t.SetPositionAndRotation(new Vector3(-21.86f, 2.02f, -2.55f), Yaw(90)); Part("Factory map frame", t, () => { foreach (var s in new[] { -1, 1 }) { Beam("wood", V(s * 0.83f, 0, 0.01f), V(0.05f, 1.55f, 0.05f)); Beam("wood", V(0, s * 0.75f, 0.01f), V(1.71f, 0.05f, 0.05f)); } Beam("wood", V(0, 0, -0.008f), V(1.66f, 1.5f, 0.02f)); });
            var sheet = GameObject.CreatePrimitive(PrimitiveType.Quad); sheet.name = "Factory map sheet"; UnityEngine.Object.DestroyImmediate(sheet.GetComponent<Collider>()); sheet.transform.SetParent(t, false); sheet.transform.localPosition = V(0, 0, 0.012f); sheet.transform.localRotation = Yaw(180); sheet.transform.localScale = V(1.62f, 1.458f, 1); var r = sheet.GetComponent<MeshRenderer>(); r.sharedMaterial = Mat("Paper_Plan"); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; t.gameObject.AddComponent<WallMap>().paper = r;
        }
        static void TimeClock()
        {
            Plan(); `]])
