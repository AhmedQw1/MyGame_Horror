import fs from 'fs';const f='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Scripts/AutoTest.Views.cs';let t=fs.readFileSync(f,'utf8');
const rep=(a,b)=>{if(t.split(a).length!=2)throw a;t=t.replace(a,()=>b)};
rep(`                foreach (var q in views)
                {`,`                foreach (var q in views)
                {
                    if (q[0] == "player" || q[0] == "hush") { yield return Portrait(q[0], cam, power); continue; }
                    bool open = q[0].StartsWith("out"); if (Arrival.Instance != null) Arrival.Instance.enabled = !open; if (OpenAir.On != open) { OpenAir.Show(open); yield return new WaitForSecondsRealtime(0.5f); } OpenAir.Set(cam, open);`);
rep(`        }
    }
}`,`        }

        /// <summary>The player or Mr. Hush from close by, in the light of the hall.</summary>
        IEnumerator Portrait(string who, Camera cam, string power)
        {
            if (OpenAir.On) { OpenAir.Show(false); OpenAir.Set(cam, false); } if (Arrival.Instance != null) Arrival.Instance.enabled = true;
            foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) foreach (var r in h.GetComponentsInChildren<Renderer>(true)) r.enabled = false; var wait = new WaitForSecondsRealtime(1.2f); cam.fieldOfView = 46f; Transform it = me.transform;
            if (who == "player") { me.MoveRpc(new Vector3(-6.4f, 0.1f, 0.4f), 180f); yield return wait; bool lit = false; me.Bot = () => { var k = new Controls { light = !lit && !me.Torch.Value }; lit = true; return k; }; foreach (var r in me.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; r.renderingLayerMask = Map.Lit; } yield return wait; }
            else
            {
                var h = Him; me.MoveRpc(new Vector3(-21f, 0.1f, -19f), 0); it = h.transform; float t = 0; h.ServerCome(new Vector3(-4f, 0, 0f), 4f); while ((h.State.Value == Mood.Away || h.State.Value == Mood.Ride) && (t += Time.unscaledDeltaTime) < 40f) yield return null; yield return wait; var agent = h.GetComponent<NavMeshAgent>(); if (agent.isOnNavMesh) agent.Warp(new Vector3(-4f, 0, 0.2f)); h.transform.rotation = Quaternion.Euler(0, 180, 0); agent.speed = 0; h.enabled = false; yield return wait; Log("he is " + h.State.Value + " at " + it.position.ToString("0.0"));
            }
            float tall = who == "player" ? 1.75f : 2.2f; foreach (var (n, off, look) in new[] { ("", new Vector3(0.75f, tall * 0.86f, tall * 1.25f), tall * 0.58f), ("_face", new Vector3(0.3f, tall * 0.92f, tall * 0.62f), tall * 0.86f) }) { cam.transform.position = it.TransformPoint(off); cam.transform.LookAt(it.position + Vector3.up * look); yield return new WaitForSecondsRealtime(0.8f); Picture(who + n + "_" + power); yield return new WaitForSecondsRealtime(0.4f); }
            cam.fieldOfView = 72f; me.Bot = () => default;
        }
    }
}`);
rep('using UnityEngine;\n','using UnityEngine;\nusing UnityEngine.AI;\n');
fs.writeFileSync(f,t);
