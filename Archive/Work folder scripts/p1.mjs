import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const ed=(p,rs)=>{p=M+p;let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(!s.includes(a))throw p+': '+a;s=s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Scripts/Interactable.cs',[["        public abstract void ServerUse(PlayerAvatar who);",
`        public abstract void ServerUse(PlayerAvatar who);

        /// <summary>Seconds this player must hold E. Zero means a single press.</summary>
        public virtual float HoldTime(PlayerAvatar who) => 0f;
        /// <summary>True for things that work only while E stays down.</summary>
        public virtual bool KeepHeld => false;
        public virtual void ServerHold(PlayerAvatar who, bool on) { }`]]);
ed('Scripts/Jar.cs',[
["        Vector3 home;","        Vector3 home;\n        [System.NonSerialized] public JarCase cage;"],
["Delivered.Value || Held.Value ||","Delivered.Value || Held.Value || (cage != null && !cage.Open.Value) ||"]]);
ed('Scripts/GameDirector.cs',[
["        public Jar[] jars;","        public Jar[] jars;\n        public JarCase[] cases;\n        public Dummy dummy;"],
["                foreach (var j in jars) j.ServerReset();","                foreach (var p in PlayerAvatar.Players) p.Suit.Value = 1f;\n                foreach (var j in jars) j.ServerReset();\n                foreach (var c in cases) c.ServerReset();\n                dummy.Up.Value = false;"],
["            music.pitch = quiet ? 0.82f : 1f;","            // The band slows down and sours while Mr. Hush is getting suspicious.\n            float unease = State.Value == Phase.Party ? hush.Unease.Value : 0f;\n            music.pitch = quiet ? 0.82f : 1f - unease * 0.22f + unease * 0.02f * Mathf.Sin(Time.time * 5f);"]]);
ed('Scripts/PlayerAvatar.cs',[
["jump, use, lantern, drop; }","jump, use, useHeld, lantern, drop, power, suitOff; }"],
["            Role.OnValueChanged += (_, __) => ShowBody();","            Role.OnValueChanged += (_, __) => ShowBody();\n            SuitSpawn();"],
["                bodies[i].SetActive(i == Role.Value);","                bool off = Suit.Value <= 0f;\n                bodies[i].SetActive(i == Role.Value && !off);\n                people[i].SetActive(i == Role.Value && off);"],
[`                foreach (var r in bodies[i].GetComponentsInChildren<Renderer>(true))
                    r.shadowCastingMode = IsOwner ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On;`,
`                foreach (var shape in new[] { bodies[i], people[i] })
                    foreach (var r in shape.GetComponentsInChildren<Renderer>(true))
                        r.shadowCastingMode = IsOwner ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On;`],
[`                return (ServerSpeed < 4.4f ? 4f : 10f) * (Role.Value == 0 ? 1.35f : 1f);`,
`                if (Role.Value == 1 && PowerOn) return 0.8f;
                float suit = SuitNow == SuitState.Off ? 0.6f : SuitNow == SuitState.Tight ? 1f : 1.25f;
                return (ServerSpeed < 4.4f ? 4f : 10f) * (Role.Value == 0 ? 1.35f : 1f) * suit;`],
["1f - Mathf.Exp(-6f * dt));\n            }","1f - Mathf.Exp(-6f * dt));\n                ServerSuit(dt);\n            }"],
["            lamp.enabled = Lantern.Value;\n            var shape = bodies[Role.Value].transform;",
`            lamp.enabled = Lantern.Value;
            // Every lantern gutters when he is close to it, so friends see the warning too.
            float near = Closeness();
            float gutter = near > 0.25f ? Mathf.PerlinNoise(Time.time * 17f, Role.Value * 9f) : 1f;
            lamp.intensity = lampPower * Mathf.Lerp(1f, gutter * 0.55f, near);
            ShowSuit();
            var shape = (Suit.Value > 0 ? bodies : people)[Role.Value].transform;`],
["        bool winded, scared;","        bool winded, scared, holdDone;\n        float holdFor, lampPower, jolt;\n        Interactable held;"],
["            feet = Synth.Source(gameObject, 14f, 0.7f);","            feet = Synth.Source(gameObject, 14f, 0.7f);\n            lampPower = lamp.intensity;"],
["            c.use = k.eKey.wasPressedThisFrame;","            c.use = k.eKey.wasPressedThisFrame;\n            c.useHeld = k.eKey.isPressed;\n            c.power = k.rKey.wasPressedThisFrame;\n            c.suitOff = k.gKey.wasPressedThisFrame;"],
["            if (jar != null && Role.Value != 3) speed *= 0.82f;","            if (Role.Value == 0 && PowerOn && !crouch) speed = 9.5f;\n            if (SuitNow == SuitState.Off) speed *= 1.1f;\n            if (jar != null && Role.Value != 3) speed *= 0.82f;"],
["            if (c.use && Target != null) UseRpc(Target);","            Interact(c, dt);\n            if (c.power && !Caught.Value && PowerCooldown <= 0) UsePower();\n            if (c.suitOff && !Caught.Value && Suit.Value > 0) SuitOffRpc();"],
["        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]\n        void UseRpc",
`        /// <summary>How full the hold ring is, from 0 to 1.</summary>
        public float HoldFraction => Target == null || Target.KeepHeld || holdFor <= 0 ? 0f : Mathf.Clamp01(holdFor / Target.HoldTime(this));

        void Interact(Controls c, float dt)
        {
            if (held != null && (Target != held || !c.useHeld)) { if (held.KeepHeld && held.IsSpawned) HoldRpc(held, false); held = null; holdFor = 0; }
            if (!c.useHeld) holdDone = false;
            if (Target == null || !c.useHeld) return;
            if (held == null) { held = Target; holdFor = 0; if (held.KeepHeld) HoldRpc(held, true); }
            if (held.KeepHeld || holdDone) return;
            float need = held.HoldTime(this);
            if (need <= 0) { if (c.use) UseRpc(held); return; }
            holdFor += dt;
            if (holdFor >= need) { holdDone = true; holdFor = 0; UseRpc(held); }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void HoldRpc(NetworkBehaviourReference what, bool on)
        {
            if (!what.TryGet(out Interactable it)) return;
            if (on && (Caught.Value || Vector3.Distance(it.Point, transform.position + Vector3.up * 1.2f) > Range + 1f)) return;
            it.ServerHold(this, on);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void UseRpc`],
["        // Being rescued: a friend presses E on a caught player.","        // A friend holds E on you: to let you out of the cabinet, or to fix your suit."],
["Caught.Value ? \"Free \" + RoleNames[Role.Value] : null;","Caught.Value ? \"Free \" + RoleNames[Role.Value]\n            : SuitNow == SuitState.Tight ? null : (SuitNow == SuitState.Off ? \"Help \" + RoleNames[Role.Value] + \" back into the suit\" : \"Zip up \" + RoleNames[Role.Value]);\n        public override float HoldTime(PlayerAvatar who) => (Caught.Value ? 1.5f : SuitNow == SuitState.Off ? 4f : 2.5f) * (who.Role.Value == 3 ? 0.4f : 1f);"],
["            Caught.Value = false;\n            TeleportRpc(who.transform.position, 180f);","            if (!Caught.Value) { Suit.Value = 1f; return; }\n            Caught.Value = false;\n            Suit.Value = Mathf.Min(Suit.Value, 0.3f);\n            TeleportRpc(who.transform.position, 180f);"],
["            float bob = moving","            jolt = Mathf.MoveTowards(jolt, 0, dt * 7f);\n            float bob = -0.05f * jolt + (moving"],
["(sprint ? 0.045f : 0.02f) : 0;","(sprint ? 0.045f : 0.02f) : 0);"],
["Quaternion.Euler(pitch + jitter.y,","Quaternion.Euler(pitch + jitter.y + jolt * 0.9f,"],
["        /// <summary>Fear you hear",`        /// <summary>0 when he is far away, 1 when he is on top of you. Always 0 outside the hunt.</summary>
        public float Closeness()
        {
            var h = GameDirector.Instance.hush;
            if (GameDirector.Instance.State.Value != Phase.Hunt || h.Hidden.Value || Caught.Value) return 0f;
            return Mathf.Clamp01(1f - Vector3.Distance(h.transform.position, transform.position) / 15f);
        }

        /// <summary>His weight comes through the floor. Called each time he puts a foot down.</summary>
        public void FeelStep(Vector3 from, bool running)
        {
            float d = Vector3.Distance(from, transform.position);
            if (d < 9f) jolt = Mathf.Max(jolt, (1f - d / 9f) * (running ? 1f : 0.7f));
        }

        /// <summary>Fear you hear`],
["        [Rpc(SendTo.Owner)] void CaughtRpc","        [Rpc(SendTo.Owner)] void CaughtRpc"]]);
ed('Scripts/Hush.cs',[
["        public readonly NetworkVariable<bool> Hidden = new NetworkVariable<bool>();","        public readonly NetworkVariable<bool> Hidden = new NetworkVariable<bool>();\n        /// <summary>How suspicious he is at the party, from 0 to 1, in steps.</summary>\n        public readonly NetworkVariable<float> Unease = new NetworkVariable<float>();"],
["        AudioSource steps, voice;","        AudioSource steps, voice, breath;\n        float lureUntil, tearUntil;\n        bool staring;"],
["            home = lastPos","            breath = Synth.Source(gameObject, 9f, 0f);\n            breath.clip = Synth.Breath;\n            breath.loop = true;\n            home = lastPos"],
["            FaceOpen.OnValueChanged +=","            breath.Play();\n            FaceOpen.OnValueChanged +="],
["huntTime = 0; holdUntil = 0;","huntTime = 0; holdUntil = 0; lureUntil = 0; tearUntil = 0; staring = false;\n            Unease.Value = 0;"],
[`                if (p.Caught.Value || p.ServerSpeed < 4.4f) continue;
                if (Vector3.Distance(p.transform.position, transform.position) < p.NoiseRange * 1.3f) suspicion += 0.4f * Time.deltaTime;
            }`,
`                if (p.Caught.Value) continue;
                float d = Vector3.Distance(p.transform.position, transform.position), add = 0;
                if (p.ServerSpeed > 4.4f && d < p.NoiseRange * 1.3f) add += 0.4f;
                // A torn suit is a question. A human with no suit is an answer.
                if (p.SuitNow >= SuitState.Torn && d < 11f && CanSee(p, d)) add += p.SuitNow == SuitState.Off ? 1.1f : 0.22f;
                if (add <= worst) continue;
                worst = add; suspect = p;
            }
            suspicion += worst * Time.deltaTime;
            float step = Mathf.Round(Mathf.Clamp01(suspicion) * 10f) / 10f;
            if (!Mathf.Approximately(step, Unease.Value)) Unease.Value = step;
            // Before he acts, he stops and stares. That is the last warning.
            if (suspicion > 0.5f && suspect != null) staring = true;
            else if (suspicion < 0.35f) staring = false;
            agent.isStopped = staring;
            if (staring && suspect != null)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(Flat(suspect.transform.position - transform.position) + transform.forward * 0.001f), 70f * Time.deltaTime);`],
["            foreach (var p in PlayerAvatar.Players)\n            {\n                if (p.Caught.Value) continue;\n                float d","            float worst = 0;\n            PlayerAvatar suspect = null;\n            foreach (var p in PlayerAvatar.Players)\n            {\n                if (p.Caught.Value) continue;\n                float d"],
["            Running.Value = false;\n            agent.speed = WalkSpeed;\n            if (heard != null) Hear","            Running.Value = false;\n            agent.speed = WalkSpeed;\n            if (StandIn(gd)) return;\n            if (Time.time < lureUntil) { agent.speed = WalkSpeed * 1.5f; heard = null; }\n            if (heard != null) Hear"],
["        void Hint()",`        /// <summary>A voice in another room. It fools him only while he has nobody in sight.</summary>
        public void ServerLure(Vector3 where)
        {
            suspicion = Mathf.Max(0, suspicion - 0.5f);
            if (GameDirector.Instance.State.Value != Phase.Hunt || prey != null || Vector3.Distance(where, transform.position) > 24f) return;
            where.y = 0;
            lureUntil = Time.time + 6f;
            hintIn = Mathf.Max(hintIn, 9f);
            Hear(where);
            Debug.Log("[MonsterSuit] lured by a voice");
        }

        /// <summary>He goes for Tailor's stand-in like he would for a person, and wastes time tearing it up.</summary>
        bool StandIn(GameDirector gd)
        {
            if (!gd.dummy.Up.Value) { tearUntil = 0; return false; }
            var at = gd.dummy.transform.position;
            float d = Vector3.Distance(at, transform.position);
            if (tearUntil > 0)
            {
                agent.isStopped = true;
                if (Time.time > tearUntil) { gd.dummy.Up.Value = false; tearUntil = 0; Debug.Log("[MonsterSuit] fooled by the stand-in"); }
                return true;
            }
            if (d > 13f || !Clear(at + Vector3.up * 1.1f)) return false;
            Running.Value = true;
            agent.speed = RunSpeed;
            agent.SetDestination(at);
            if (d < 1.5f) { tearUntil = Time.time + 3f; Running.Value = false; SpottedRpc(); }
            return true;
        }

        void Hint()`],
[`            foreach (var hit in Physics.RaycastAll(eye, aim - eye, Vector3.Distance(eye, aim), ~0, QueryTriggerInteraction.Ignore))
                if (`,`            return Clear(aim);
        }

        bool Clear(Vector3 aim)
        {
            var eye = transform.position + Vector3.up * 2f;
            foreach (var hit in Physics.RaycastAll(eye, aim - eye, Vector3.Distance(eye, aim), ~0, QueryTriggerInteraction.Ignore))
                if (`],
["Phase.Party ? 0.12f : 1f);","Phase.Party ? 0.12f : 1f);\n                if (!Hidden.Value && FaceOpen.Value && PlayerAvatar.Local != null) PlayerAvatar.Local.FeelStep(transform.position, Running.Value);"],
["            open = Mathf.MoveTowards","            // Wet, slow breathing that only carries a few meters. You hear which side it comes from.\n            breath.volume = Mathf.MoveTowards(breath.volume, FaceOpen.Value && !Hidden.Value ? 0.9f : 0f, Time.deltaTime);\n            breath.pitch = Running.Value ? 1.5f : 1f;\n\n            open = Mathf.MoveTowards"]]);
ed('Scripts/Synth.cs',[
["tear, heart, creak;","tear, heart, creak, breath, zip, mumble, clunk, ratchet;"],
["_ = Creak;","_ = Creak;\n            _ = Breath; _ = Zip; _ = Mumble; _ = Clunk; _ = Ratchet;"],
["        static void WaltzFill",`        public static AudioClip Breath => breath ? breath : breath = Make("Breath", 3.2f, (d, r) =>
        {
            float low = 0, lower = 0;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                bool inward = t < 1.3f;
                float env = inward ? Mathf.Sin(Mathf.PI * t / 1.3f) : t < 3f ? Mathf.Sin(Mathf.PI * (t - 1.3f) / 1.7f) * 0.8f : 0f;
                low = Mathf.Lerp(low, Noise(r), inward ? 0.2f : 0.1f);
                lower = Mathf.Lerp(lower, low, 0.3f);
                // A slow rattle in the throat.
                float rattle = 0.55f + 0.45f * Mathf.Sign(Mathf.Sin(2 * Mathf.PI * (inward ? 31f : 23f) * t));
                d[i] = (lower * 1.6f + low * rattle * 1.1f) * env;
            }
        });

        public static AudioClip Zip => zip ? zip : zip = Make("Zip", 0.55f, (d, r) =>
        {
            float p = 0;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                p += (240f + 900f * t) / Rate;
                d[i] = Saw(p) * Noise(r) * 0.6f * Mathf.Sin(Mathf.PI * t / 0.55f);
            }
        });

        public static AudioClip Mumble => mumble ? mumble : mumble = Make("Mumble", 1.7f, (d, r) =>
        {
            // Speech-like nonsense: a voice going through a cardboard jaw.
            float p = 0;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                float word = Mathf.Abs(Mathf.Sin(t * 11f)) * Mathf.Abs(Mathf.Sin(t * 3.7f + 0.6f));
                float f = 135f + 35f * Mathf.Sin(t * 6.3f) + 20f * Mathf.Sin(t * 17f);
                p += f / Rate;
                float vowel = 3f + 2f * Mathf.Sin(t * 9f);
                float s = Mathf.Sin(2 * Mathf.PI * p) + 0.6f * Mathf.Sin(2 * Mathf.PI * p * 2f) + 0.5f * Mathf.Sin(2 * Mathf.PI * p * Mathf.Round(vowel));
                d[i] = s * word * 0.4f * Mathf.Clamp01((1.7f - t) * 6f);
            }
        });

        public static AudioClip Clunk => clunk ? clunk : clunk = Make("Clunk", 0.5f, (d, r) =>
        {
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Rate;
                d[i] = (Mathf.Sin(2 * Mathf.PI * 310f * t) * 0.4f + Mathf.Sin(2 * Mathf.PI * 733f * t) * 0.25f + Noise(r) * Mathf.Exp(-t * 60f) * 0.5f) * Mathf.Exp(-t * 14f);
            }
        });

        public static AudioClip Ratchet => ratchet ? ratchet : ratchet = Make("Ratchet", 0.6f, (d, r) =>
        {
            for (int i = 0; i < d.Length; i++)
            {
                float t = (i / (float)Rate) % 0.12f;
                d[i] = (Noise(r) * 0.5f + Mathf.Sin(2 * Mathf.PI * 480f * t) * 0.4f) * Mathf.Exp(-t * 70f);
            }
        });

        static void WaltzFill`]]);
ed('Scripts/GameHud.cs',[
["            GUI.DrawTexture(new Rect(0, 0, w, h), vignette);","            GUI.DrawTexture(new Rect(0, 0, w, h), vignette);\n            // The dark closes in from the edges as he gets near.\n            float close = me.Closeness();\n            if (close > 0.2f) { Fill(new Rect(0, 0, w, h), vignette, close); Fill(new Rect(-w * 0.1f * (1 - close), -h * 0.1f * (1 - close), w * (1.2f - 0.2f * close), h * (1.2f - 0.2f * close)), vignette, close * close); }"],
["Q drop   F lantern   Esc free mouse","Q drop   F lantern   R power   G take suit off   Esc free mouse"],
["\"E   \" + me.Target.Prompt(me), mid);","(me.Target.KeepHeld || me.Target.HoldTime(me) > 0 ? \"Hold E   \" : \"E   \") + me.Target.Prompt(me), mid);\n            if (me.HoldFraction > 0 && me.Target.HoldTime(me) < 100f) Fill(new Rect(w / 2 - 80, h * 0.58f + 34, 160 * me.HoldFraction, 4), Texture2D.whiteTexture, 0.9f);"],
["            else if (me.CarriedJar","            if (me.Target == null && me.CarriedJar"],
["            if (me.Caught.Value && me.Black","            GUI.Label(new Rect(w - 320, h - 34, 300, 24), \"R   \" + me.PowerName + (me.PowerOn ? \"   on\" : me.PowerCooldown > 0 ? \"   \" + Mathf.CeilToInt(me.PowerCooldown) : \"   ready\"), right);\n            if (me.SuitHint.Length > 0) GUI.Label(new Rect(0, h * 0.8f, w, 30), me.SuitHint, mid);\n            if (me.Caught.Value && me.Black"],
["GUIStyle big, mid, small;","GUIStyle big, mid, small, right;"],
["                small = new GUIStyle(GUI.skin.label) { fontSize = 15 };","                small = new GUIStyle(GUI.skin.label) { fontSize = 15 };\n                right = new GUIStyle(small) { alignment = TextAnchor.UpperRight };"]]);
