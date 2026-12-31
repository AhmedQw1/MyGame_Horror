import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const ed=(p,rs)=>{p=M+p;let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(!s.includes(a))throw p+': '+a;s=s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Scripts/Hush.cs',[
["SuitState.Off ? 1.1f : 0.22f","SuitState.Off ? 0.6f : 0.22f"],
["            breath.volume = Mathf.MoveTowards(breath.volume, FaceOpen.Value && !Hidden.Value ? 0.9f : 0f, Time.deltaTime);","            // At the party it is only just there, so you notice him behind you before you see him.\n            breath.volume = Mathf.MoveTowards(breath.volume, Hidden.Value ? 0f : FaceOpen.Value ? 0.9f : 0.22f, Time.deltaTime);"]]);
ed('Scripts/GameDirector.cs',[
["        AudioSource music;","        AudioSource music;\n        AudioLowPassFilter muffle;"],
["            music.loop = true;","            music.loop = true;\n            muffle = gameObject.AddComponent<AudioLowPassFilter>();"],
["            music.volume = quiet ? 0.2f : 0.55f;",`            music.volume = quiet ? 0.2f : 0.55f;
            // Near him the party sounds far away, as if someone closed a door on it.
            float near = 0f;
            var me = PlayerAvatar.Local;
            if (me != null && !hush.Hidden.Value) near = Mathf.Clamp01(1.25f - Vector3.Distance(me.transform.position, hush.transform.position) / 6f);
            muffle.cutoffFrequency = Mathf.Lerp(muffle.cutoffFrequency, Mathf.Lerp(16000f, 600f, near), Time.deltaTime * 3f);`]]);
ed('Scripts/AutoTest.cs',[
["            if (mode == \"client\") yield",`            if (mode == "solo") { yield return Solo(); yield break; }
            if (mode == "client") yield`],
["        IEnumerator Runner(",`        /// <summary>One copy alone: pictures of the suits, and whether the stand-in and the thrown voice fool him.</summary>
        IEnumerator Solo()
        {
            GameHud.Connect(true, "127.0.0.1", 7792, true);
            yield return new WaitForSeconds(3f);
            var me = PlayerAvatar.Local;
            var gd = GameDirector.Instance;
            me.Bot = Drive;
            crouch = true;
            me.TeleportRpc(gd.cabinets[0].position, 180f);
            yield return new WaitForSeconds(1f);

            var stage = new GameObject("Stage").transform;
            var lamp = new GameObject("Photo light").AddComponent<Light>();
            lamp.transform.position = new Vector3(0, 2.6f, -3.5f);
            lamp.range = 12f; lamp.intensity = 6f;
            float[] wear = { 0f, 0.5f, 0.75f, 0.95f };
            for (int i = 0; i < 4; i++)
            {
                var suit = Instantiate(me.bodies[i], new Vector3(-2.4f + i * 1.6f, 0, 0), Quaternion.identity, stage);
                var zip = suit.transform.Find("Zip");
                zip.GetChild(0).localScale = new Vector3(Mathf.Lerp(0.02f, 0.24f, wear[i] * wear[i]), 1f, 1f);
                zip.GetChild(1).localPosition = new Vector3(0, Mathf.Lerp(0.5f, -0.5f, wear[i]), zip.GetChild(1).localPosition.z);
                Show(suit);
            }
            yield return null;
            Look(me, new Vector3(0, 1.5f, -4.6f), new Vector3(0, 1f, 0)); Shot("s1_zips");
            Destroy(stage.gameObject);
            stage = new GameObject("Stage").transform;
            for (int i = 0; i < 4; i++) Show(Instantiate(me.people[i], new Vector3(-2.4f + i * 1.6f, 0, 0), Quaternion.Euler(0, 180f, 0), stage));
            yield return null;
            Look(me, new Vector3(0, 1.5f, -4.2f), new Vector3(0, 0.9f, 0)); Shot("s2_people");
            Destroy(stage.gameObject);
            var box = gd.cases[1].transform.position;
            lamp.transform.position = box + new Vector3(-1.5f, 2.2f, 2f);
            Look(me, box + new Vector3(-2.2f, 1.7f, 2.6f), box + Vector3.up * 0.4f); Shot("s3_case");
            Destroy(lamp.gameObject);

            gd.Set(Phase.Hunt);
            yield return new WaitForSeconds(0.5f);
            var hush = gd.hush.transform;
            gd.dummy.ServerPlace(hush.position + hush.forward * 3f, 0f);
            float t = 0;
            while (gd.dummy.Up.Value && (t += Time.deltaTime) < 20f) yield return null;
            Log("stand-in fooled him=" + !gd.dummy.Up.Value + " after " + t.ToString("0.0", CultureInfo.InvariantCulture));
            var spot = Vector3.Distance(hush.position, new Vector3(-13f, 0, 4f)) < 24f ? new Vector3(-13f, 0, 4f) : Vector3.zero;
            float far = Vector3.Distance(hush.position, spot);
            gd.hush.ServerLure(spot);
            yield return new WaitForSeconds(4f);
            Log("lure distance " + far.ToString("0.0", CultureInfo.InvariantCulture) + " to " + Vector3.Distance(hush.position, spot).ToString("0.0", CultureInfo.InvariantCulture));
            Application.Quit(0);
        }

        static void Show(GameObject g)
        {
            g.SetActive(true);
            foreach (var r in g.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        }

        static void Look(PlayerAvatar me, Vector3 from, Vector3 at) => me.Cam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(at - from));

        IEnumerator Runner(`],
["                worst = Mathf.Max(worst,","                if (Time.unscaledDeltaTime > 0.25f) Log(\"slow frame \" + Time.unscaledDeltaTime.ToString(\"0.00\", CultureInfo.InvariantCulture) + \" in \" + GameDirector.Instance.State.Value + \" after \" + (Time.realtimeSinceStartup - start).ToString(\"0.0\", CultureInfo.InvariantCulture));\n                worst = Mathf.Max(worst,"],
["            Log(\"freed=\" + !me.Caught.Value);","            Log(\"freed (nobody comes the second time)=\" + !me.Caught.Value);"]]);
