import fs from 'fs';
const M=process.argv[2];
const ed=(p,rs)=>{p=M+'/'+p;let s=fs.readFileSync(p,'utf8');for(const[a,b]of rs){if(!s.includes(a))throw p+': '+a;s=s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Scripts/Hush.cs',[
["            if (Time.time < holdUntil) { agent.isStopped = true; return; }","            if (holdUntil > 0)\n            {\n                // He takes whoever he caught and is gone for a while. That is the friends' chance.\n                agent.isStopped = true;\n                if (Time.time > holdUntil) gd.Set(Phase.Quiet);\n                return;\n            }"],
["                    menace += 12f;\n",""]]);
ed('Scripts/PlayerAvatar.cs',[
["            heart.PlayOneShot(Synth.Scream, 1f);\n            // His open face, close enough to fill the screen and coming closer.\n            for (float t = 0; t < 1.25f; t += Time.deltaTime)",
"            var flash = new GameObject(\"Catch light\").AddComponent<Light>();\n            flash.type = LightType.Point;\n            flash.range = 2.5f;\n            flash.color = new Color(0.85f, 0.92f, 1f);\n            // One still, silent beat face to face. Then he lunges.\n            const float still = 0.45f, total = 1.6f;\n            bool screamed = false;\n            for (float t = 0; t < total; t += Time.deltaTime)"],
["                if (Cam != null)\n                {\n                    var at = hush.head.position;\n                    var from = at + hush.transform.forward * Mathf.Lerp(1.0f, 0.55f, t / 1.25f) + Random.insideUnitSphere * 0.02f;",
"                bool lunge = t > still;\n                if (lunge && !screamed) { screamed = true; heart.PlayOneShot(Synth.Scream, 1f); }\n                if (Cam != null)\n                {\n                    var at = hush.head.position;\n                    float near = lunge ? Mathf.Lerp(0.4f, 0.27f, (t - still) / (total - still)) : 0.85f;\n                    var from = at + hush.transform.forward * near + (lunge ? Random.insideUnitSphere * 0.016f : Vector3.zero);\n                    flash.transform.position = from - Vector3.up * 0.22f;\n                    flash.intensity = lunge ? Random.Range(0.25f, 0.8f) : 0.22f;"],
["Quaternion.Euler(0, 0, Random.Range(-3f, 3f)));\n                    Cam.fieldOfView = 62f;","Quaternion.Euler(0, 0, lunge ? Random.Range(-5f, 5f) : 0f));\n                    Cam.fieldOfView = 62f;"],
["            Black = 1f;\n            Teleport(cabinet","            Destroy(flash.gameObject);\n            Black = 1f;\n            Teleport(cabinet"]]);
ed('Scripts/AutoTest.cs',[
["path) && path.corners.Length > 1) next = path.corners[1];","path))\n                foreach (var corner in path.corners)\n                {\n                    var step = corner - me.position; step.y = 0;\n                    next = corner;\n                    if (step.magnitude > 0.35f) break;\n                }"],
["yield return new WaitForSeconds(0.7f); Shot(\"3_caught\");\n            yield return new WaitForSeconds(5f);","yield return new WaitForSeconds(0.2f); Shot(\"3_caught_still\");\n            yield return new WaitForSeconds(0.8f); Shot(\"3_caught_lunge\");\n            yield return new WaitForSeconds(4.6f);"]]);
ed('Editor/GrayTestBuilder.cs',[
["new Color(0.74f, 0.7f, 0.66f));\n            var flesh = Mat(\"Hush Flesh\", new Color(0.2f, 0.015f, 0.02f), new Color(0.05f, 0.002f, 0.003f));\n            var bone = Mat(\"Hush Teeth\", new Color(0.8f, 0.74f, 0.58f), new Color(0.05f, 0.045f, 0.03f));",
"new Color(0.74f, 0.7f, 0.66f), new Color(0.022f, 0.022f, 0.026f));\n            var flesh = Mat(\"Hush Flesh\", new Color(0.13f, 0.018f, 0.02f), new Color(0.004f, 0f, 0f));\n            var bone = Mat(\"Hush Teeth\", new Color(0.62f, 0.55f, 0.4f), new Color(0.008f, 0.007f, 0.005f));"],
["for (int ring = 0; ring < 2; ring++)\n                for (int i = 0; i < 18 - ring * 4; i++)","for (int ring = 0; ring < 3; ring++)\n                for (int i = 0; i < 26 - ring * 5; i++)"],
["i * Mathf.PI * 2 / (18 - ring * 4);","(i + ring * 0.4f) * Mathf.PI * 2 / (26 - ring * 5);"],
["float rx = ring == 0 ? 0.095f : 0.062f, ry = ring == 0 ? 0.155f : 0.115f;","float rx = 0.1f - ring * 0.022f, ry = 0.158f - ring * 0.028f;"],
["0.075f + ring * 0.018f);","0.07f + ring * 0.014f);"],
["new Vector3(-Mathf.Cos(a), -Mathf.Sin(a), 0.75f)","new Vector3(-Mathf.Cos(a), -Mathf.Sin(a), 1.1f + 0.5f * Mathf.Sin(i * 2.3f))"],
["float len = 0.05f + 0.022f * Mathf.PerlinNoise(i * 1.7f, ring * 3f);\n                    t.localScale = new Vector3(0.011f, len, 0.011f);","// Thin, uneven needles, not neat triangles.\n                    float len = 0.045f + 0.06f * Mathf.PerlinNoise(i * 1.73f, ring * 3.1f);\n                    t.localScale = new Vector3(0.0055f, len, 0.0055f);"]]);
