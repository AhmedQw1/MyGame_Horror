import fs from 'fs'; let s,F; const open=f=>{F=f;s=fs.readFileSync(F,'utf8')},save=()=>fs.writeFileSync(F,s);
const r=(a,b,n=1)=>{const c=s.split(a).length-1; if(c!==n) console.log('!!',c,'x',a.slice(0,90)); s=s.split(a).join(b)};
const S='proj/Assets/MonsterSuit/Scripts/', E='proj/Assets/MonsterSuit/Editor/';
open('art2/person_tex/p.html'); r('font-size:68px;line-height:104px;margin-top:8px','font-size:76px;line-height:84px;margin-top:4px'); r('font:bold 42px Arial','font:bold 38px Arial'); save();
open('art2/person_gear.py'); r('if abs(m.x) < .315','if abs(m.x) < .27'); save();
open(S+'Map.cs'); r('        /// <summary>Lamps only light their own room, so nothing shines through a wall.</summary>\n',''); r('        public static uint Layer(int room)','        /// <summary>Lamps only light their own room, so nothing shines through a wall.</summary>\n        public static uint Layer(int room)'); save();
open('draft/Session.cs'); r('yield return null; net.Shutdown(); while (net.ShutdownInProgress)','yield return null; if (net != null) net.Shutdown(); while (net != null && net.ShutdownInProgress)'); save();
open(E+'Works.cs');
const i=s.indexOf('            h.torch = Part("Flashlight", g.transform, () =>'), j=s.indexOf('            }); h.board = Part(', i); if(i<0||j<0) console.log('!! torch');
const body=s.slice(i,j).replace('            h.torch = Part("Flashlight", g.transform, () =>','');
s=s.slice(0,i)+'            h.torch = Flashlight(g.transform); h.board = Part('+s.slice(j+'            }); h.board = Part('.length);
r('        static GameObject Arms()\n','        /// <summary>The same flashlight for your own hands and for the bodies that others see.</summary>\n        static Transform Flashlight(Transform parent) => Part("Flashlight", parent, () =>'+body.replace(/\n            /g,'\n        ')+'        });\n\n        static GameObject Arms()\n');
r('            me.armsPrefab = Arms();','            me.torchModel = Flashlight(p); me.torchModel.gameObject.SetActive(false); me.armsPrefab = Arms();'); save();
open('draft/AutoTest.cs');
r('if (Arg("-msclimb") != null) {','if (Arg("-msbody") != null) { yield return Body(); yield break; } if (Arg("-msclimb") != null) {');
r('        /// <summary>Walks up and down both stairs',`        /// <summary>A second camera looks at a body from outside. Alone it is your own body, else that of a friend.</summary>
        IEnumerator Body()
        {
            bool alone = PlayerAvatar.Players.Count < 2, watcher = alone || g.IsServer; float aim = 0; Vector3 goal = me.transform.position; bool go = false, run = false, sneak = false, light = false, face = false; float yaw = 0;
            me.Bot = () => { c = default; if (go) Go(goal, 0.6f, run); c.run = go && run; c.crouch = sneak; c.light = light; light = false; if (!go || aim != 0) c.look = new Vector2(face ? Mathf.DeltaAngle(me.transform.eulerAngles.y, yaw) * 0.2f : c.look.x, Mathf.DeltaAngle(aim, me.Cam.transform.eulerAngles.x) * 0.2f); return c; };
            if (g.IsServer && Arg("-msbody") != "dark") { g.ServerClockIn(); yield return new WaitForSeconds(0.5f); g.first.ServerFinishForTest(); } me.SafeUntil = Time.time + 9999f; PlayerAvatar it = me; if (!alone) foreach (var q in PlayerAvatar.Players) if (q != me) it = q; if (watcher && !alone) me.MoveRpc(new Vector3(-10.5f, 0, -8f), 0); if (alone) foreach (var r in me.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            Camera spy = null; Light fill = null; if (watcher) { spy = new GameObject("Spy").AddComponent<Camera>(); spy.depth = 50; spy.nearClipPlane = 0.05f; spy.fieldOfView = 42; if (alone) { fill = spy.gameObject.AddComponent<Light>(); fill.type = LightType.Point; fill.intensity = 5; fill.range = 9; } }
            Vector3 a = new Vector3(0.2f, 0, -7.5f), b = new Vector3(0.2f, 0, 5f); if (it == me) me.MoveRpc(a, 0); yield return new WaitForSeconds(alone ? 6f : 8f); if (it == me) light = true;
            // Every step lasts equally long on both computers, so they do not have to talk to each other.
            foreach (var step in new[] { "stand", "up", "down", "walk", "run", "sneak", "sneak_walk", "off", "suit", "suit_walk", "suit_run", "suit_sneak" })
            {
                if (it == me) { bool move = step.Contains("walk") || step.Contains("run"); go = false; aim = step == "up" ? -38f : step == "down" ? 38f : 0f; run = step.Contains("run"); sneak = step.Contains("sneak"); if (step == "off") { light = true; } if (step == "suit") { me.Suit.Value = true; yield return null; light = !me.Torch.Value; } if (move) { me.MoveRpc(a, 0); yield return new WaitForSeconds(0.4f); goal = b; go = true; face = false; } else { yaw = 0; face = true; yield return new WaitForSeconds(0.4f); } } else yield return new WaitForSeconds(0.4f);
                if (g.IsServer && it.Suit.Value != step.StartsWith("suit")) it.Suit.Value = step.StartsWith("suit"); yield return new WaitForSeconds(1.1f);
                if (spy != null) foreach (var (n, off) in new[] { ("front", new Vector3(-1.1f, 1.5f, 2.1f)), ("side", new Vector3(2.2f, 1.3f, 0.5f)), ("back", new Vector3(0.9f, 1.75f, -2.2f)) }) { for (int i = 0; i < 3; i++) { spy.transform.position = it.transform.TransformPoint(off); spy.transform.LookAt(it.transform.position + Vector3.up * (it.Crouched.Value ? 0.75f : 1.1f)); yield return new WaitForEndOfFrame(); } Picture("body_" + step + "_" + n); yield return null; spy.transform.position = it.transform.TransformPoint(off); spy.transform.LookAt(it.transform.position + Vector3.up * (it.Crouched.Value ? 0.75f : 1.1f)); yield return null; }
                else yield return new WaitForSeconds(0.25f);
            }
            if (alone)
            {
                // And now with your own eyes: a lamp behind you throws your shadow in front of you.
                me.Suit.Value = false; foreach (var r in me.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; spy.enabled = false; fill.type = LightType.Spot; fill.spotAngle = 70; fill.shadows = LightShadows.Soft; fill.intensity = 60; fill.range = 16; if (!me.Torch.Value) light = true; me.MoveRpc(a, 0); aim = 24; go = false; yield return new WaitForSeconds(1f);
                for (int k = 0; k < 2; k++) { goal = b; run = k > 0; go = run; for (float t = 0; t < 1.6f; t += Time.deltaTime) { spy.transform.position = me.transform.TransformPoint(0.7f, 2.5f, -2.6f); spy.transform.LookAt(me.transform.position + Vector3.up * 0.7f); yield return null; } Picture("shadow_" + (run ? "run" : "stand")); for (int i = 0; i < 3; i++) yield return null; }
            }
            yield return new WaitForSeconds(1f);
        }

        /// <summary>Walks up and down both stairs`); save();
