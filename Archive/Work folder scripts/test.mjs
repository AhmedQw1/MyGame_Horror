import fs from 'fs';
const p='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Scripts/AutoTest.cs';
let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');
const cut=(a,b,t)=>{const i=s.indexOf(a),j=s.indexOf(b,i);if(i<0||j<0)throw a+' / '+b;s=s.slice(0,i)+t+s.slice(j)};
const r=(a,b)=>{if(!s.includes(a))throw a;s=s.replace(a,()=>b)};
cut('        /// <summary>One copy alone','        /// <summary>Walks to something and holds E',`        /// <summary>One copy alone: can every place be reached, does every rule work, and what do the rooms look like.</summary>
        IEnumerator Solo()
        {
            GameHud.Connect(true, "127.0.0.1", 7792, true);
            yield return new WaitForSeconds(3f);
            var me = PlayerAvatar.Local;
            var gd = GameDirector.Instance;
            me.Bot = Drive;

            int bad = 0, good = 0;
            void Reach(string what, Vector3 at, float near)
            {
                NavMesh.SamplePosition(gd.spawns[0].position, out var a, 2f, NavMesh.AllAreas);
                bool ok = NavMesh.SamplePosition(at, out var b, near, NavMesh.AllAreas) && Mathf.Abs(b.position.y - at.y) < 1.6f && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
                if (ok) good++; else { bad++; Log("UNREACHABLE " + what + " " + V(at)); }
            }
            foreach (var t in gd.haunts) Reach(t.name, t.position, 1f);
            foreach (var t in gd.jarSpots) Reach(t.name, t.position - Vector3.up, 1.3f);
            foreach (var t in gd.cabinets) Reach(t.name, t.position + Vector3.back * 1.3f, 0.8f);
            foreach (var it in Interactable.Everything)
            {
                if (it is Wardrobe w) Reach("wardrobe", w.outside.position, 0.8f);
                if (it is Crawlway c) Reach("passage", c.outside.position, 0.8f);
                if (it is JarCase || it is Crank || it is ExitDoor || it is VanKey || it is Door || it is TreatPlate) Reach(it.name, Map.Ground(it.transform.position + it.transform.forward * 0.3f), 1.6f);
            }
            Log("reachable " + good + " unreachable " + bad);

            Room(me, "r01_ballroom", new Vector3(-10f, 2f, -8.5f), new Vector3(5, 2.5f, 6));
            Room(me, "r02_gallery", new Vector3(-9f, 7.9f, 11f), new Vector3(4, 0, -7));
            Room(me, "r03_hall", new Vector3(3f, 1.8f, -11f), new Vector3(0, 1.4f, -24));
            Room(me, "r04_throne", new Vector3(-7f, 1.9f, 12.8f), new Vector3(3, 1.2f, 23));
            Room(me, "r05_dining", new Vector3(-19.5f, 2f, 7f), new Vector3(-30, 0.8f, -4));
            Room(me, "r06_kitchen", new Vector3(-19.5f, 2f, 9.5f), new Vector3(-33, 0.4f, 17));
            Room(me, "r07_portraits", new Vector3(19.5f, 1.8f, -22.5f), new Vector3(32, 1.2f, -10));
            Room(me, "r08_greenhouse", new Vector3(19.5f, 2.2f, 7.5f), new Vector3(30, 1f, 20));
            Room(me, "r09_library", new Vector3(-20f, 7.9f, 3f), new Vector3(-30, 7, 14));
            Room(me, "r10_corridor", new Vector3(-16f, 1.7f, -23f), new Vector3(-16, 1.4f, 10));
            Room(me, "r11_cellar", new Vector3(-17f, -2.7f, 5.5f), new Vector3(-28, -3.6f, 23));
            Room(me, "r12_tunnel", new Vector3(-12f, -2.8f, 20f), new Vector3(16, -3.4f, 20));
            foreach (var g in gd.guests)
                if (g.kind != GuestKind.Drape || g == gd.guests[0]) Room(me, "g_" + g.kind, g.transform.position + g.transform.forward * 2.6f + Vector3.up * 1.5f, g.transform.position + Vector3.up * 1.1f);

            // Hiding and the servants' passages.
            foreach (var it in Interactable.Everything)
            {
                if (!(it is Wardrobe w)) continue;
                yield return StandAt(me, w.outside); useNow = true; yield return new WaitForSeconds(0.6f);
                bool inside = me.Hiding.Value;
                if (good-- > 0 && inside) { yield return new WaitForSeconds(0.3f); Shot("h_from_wardrobe"); }
                useNow = true; yield return new WaitForSeconds(0.6f);
                Log("wardrobe in=" + inside + " out=" + !me.Hiding.Value);
                break;
            }
            foreach (var it in Interactable.Everything)
            {
                if (!(it is Crawlway c)) continue;
                yield return StandAt(me, c.outside); hold = true; yield return new WaitForSeconds(1.5f); hold = false;
                bool blocked = Vector3.Distance(me.transform.position, c.outside.position) < 1f;
                me.Suit.Value = 0f; yield return new WaitForSeconds(0.2f);
                hold = true; yield return new WaitForSeconds(1.4f); hold = false;
                Log("passage blocks a suit=" + blocked + " lets a person through=" + (Vector3.Distance(me.transform.position, c.other.outside.position) < 1f));
                break;
            }

            // A good suit passes, a torn one gets a question, then a scream.
            var drape = gd.guests[0];
            me.Suit.Value = 1f; me.ServerDoubt(-9f);
            yield return StandNear(me, drape); yield return new WaitForSeconds(6f);
            Log("good suit doubt=" + N(me.Doubt.Value) + " alarms=" + gd.Alarms.Value);
            me.Suit.Value = 0.2f; yield return StandNear(me, drape);
            float time = 0;
            bool asked = false;
            while (gd.Alarms.Value == 0 && (time += Time.deltaTime) < 60f)
            {
                foreach (var g in gd.guests)
                    if (g.Feeling.Value == Mood.Asking && !asked) { asked = true; Log("asked after " + N(time) + " by " + g.kind + ", prompt: " + g.Prompt(me)); }
                yield return null;
            }
            Log("torn suit alarm=" + gd.Alarms.Value + " after " + N(time));

            // The fourth scream starts the hunt. This one happens upstairs, so he has to use the stairs.
            me.Suit.Value = 1f; me.ServerDoubt(-9f);
            yield return StandAt(me, gd.cabinets[0]);
            crouch = true;
            gd.Alarms.Value = 3;
            var upstairs = gd.haunts[20].position;
            gd.ServerAlarm(upstairs);
            time = 0;
            float closest = 99f;
            while ((time += Time.deltaTime) < 60f && closest > 3f) { if (gd.State.Value == Phase.Hunt) closest = Mathf.Min(closest, Vector3.Distance(gd.hush.transform.position, upstairs)); yield return null; }
            Log("hunt reached the noise upstairs in " + N(time) + " s, distance " + N(closest));
            gd.dummy.ServerPlace(gd.hush.transform.position + gd.hush.transform.forward * 2f, 0f);
            time = 0;
            while (gd.dummy.Up.Value && (time += Time.deltaTime) < 25f) yield return null;
            Log("stand-in fooled him=" + !gd.dummy.Up.Value);

            // A quarter to twelve: doors lock. Then out through the front door.
            gd.Set(Phase.Party); crouch = false;
            gd.ServerSkipTo(11.76f);
            yield return new WaitForSeconds(18f);
            int locked = 0;
            foreach (var it in Interactable.Everything) if (it is Door d && d.Locked.Value) locked++;
            Log("doors locked=" + locked + " clock=" + gd.ClockText);
            yield return Leave(me, gd, "no jars", 0, false);
            yield return Leave(me, gd, "no key", 3, false);
            me.Suit.Value = 0.5f;
            yield return Leave(me, gd, "loose suit", 3, true);
            me.Suit.Value = 1f;
            yield return Leave(me, gd, "all good", 3, true);
            Shot("e_van");
            yield return new WaitForSeconds(3f);
            Log("ended=" + (gd.State.Value == Phase.Ended) + " saved=" + gd.Saved.Value);
            yield return new WaitForSeconds(GameDirector.EndLength);
            Log("new night=" + (gd.State.Value == Phase.Party) + " clock=" + gd.ClockText + " jars=" + gd.Delivered.Value + " escaped=" + me.Escaped.Value);

            gd.ServerSkipTo(12f);
            yield return new WaitForSeconds(3f);
            Log("unmasking=" + (gd.State.Value == Phase.Unmasking));
            ShotOf(gd.hush.transform, "m_midnight");
            yield return new WaitForSeconds(GameDirector.UnmaskingLength + 4f);
            Log("ended=" + (gd.State.Value == Phase.Ended) + " saved=" + gd.Saved.Value + " caught=" + me.Caught.Value);
            Application.Quit(0);
        }

        IEnumerator Leave(PlayerAvatar me, GameDirector gd, string why, int jars, bool key)
        {
            gd.Delivered.Value = jars;
            gd.key.Taken.Value = key;
            me.TeleportRpc(gd.exits[0].transform.position + new Vector3(0, -1.1f, 1.4f), 180f);
            yield return new WaitForSeconds(0.5f);
            string prompt = me.Target != null ? me.Target.Prompt(me) : "nothing";
            hold = true; yield return new WaitForSeconds(2f); hold = false;
            Log("exit with " + why + ": escaped=" + me.Escaped.Value + ", prompt: " + prompt);
        }

        IEnumerator StandAt(PlayerAvatar me, Transform t) { me.TeleportRpc(t.position, t.eulerAngles.y + 180f); yield return new WaitForSeconds(0.5f); }
        IEnumerator StandNear(PlayerAvatar me, Guest g) { me.TeleportRpc(g.transform.position + g.transform.forward * 2.5f, 0f); yield return new WaitForSeconds(0.3f); }
        static string N(float f) => f.ToString("0.0", CultureInfo.InvariantCulture);

        void Room(PlayerAvatar me, string name, Vector3 from, Vector3 at)
        {
            me.Cam.transform.SetPositionAndRotation(from, Quaternion.LookRotation(at - from));
            // The director picks lights by where the camera is, so let it look first.
            GameDirector.Instance.SendMessage("UpdateLights");
            Shot(name);
        }

        // ---------- four players, one night ----------

        IEnumerator Runner(PlayerAvatar me)
        {
            var gd = GameDirector.Instance;
            yield return new WaitForSeconds(3f);
            power = true;
            yield return new WaitForSeconds(0.5f);
            Log("dash on=" + me.PowerOn);
            yield return Fetch(me, gd.jars[1], 100f);
            yield return Until(() => gd.Delivered.Value >= 3, 120f);
            Log("jars out=" + gd.Delivered.Value);

            // Make noise until he hunts, then let him come.
            float t = 0;
            while (gd.State.Value == Phase.Party && (t += Time.deltaTime) < 60f)
            {
                sprint = true;
                Go(gd.hush.transform.position + new Vector3(Mathf.Sin(t * 1.5f) * 3f, 0, Mathf.Cos(t * 1.5f) * 3f));
                yield return null;
            }
            go = sprint = false;
            Log("hunt started=" + (gd.State.Value != Phase.Party) + " after " + N(t));
            yield return new WaitForSeconds(5.8f);
            t = 0;
            while (!me.Caught.Value && (t += Time.deltaTime) < 60f) { Go(gd.hush.transform.position); yield return null; }
            go = false;
            Log("runner caught: " + me.Caught.Value);
            yield return new WaitForSeconds(1f); Shot("3_caught_lunge");
            yield return new WaitForSeconds(4.6f); Shot("4_cabinet");
            yield return Until(() => !me.Caught.Value, 100f);
            Log("runner freed: " + !me.Caught.Value);
            yield return Out(me, gd, gd.exits[0]);
        }

        IEnumerator Thief(PlayerAvatar me)
        {
            var gd = GameDirector.Instance;
            yield return HoldOn(me, gd.key, () => gd.key.Taken.Value, 60f);
            Log("van key=" + gd.key.Taken.Value);
            yield return HoldOn(me, gd.cases[2].cranks[0], () => gd.cases[2].Open.Value, 90f);
            Log("two-player case open=" + gd.cases[2].Open.Value);
            yield return HoldOn(me, gd.cases[0], () => gd.cases[0].Open.Value, 60f);
            Log("lock upstairs picked=" + gd.cases[0].Open.Value);
            crouch = true;
            PlayerAvatar friend = null;
            yield return Until(() => { foreach (var p in PlayerAvatar.Players) if (p != me && p.Caught.Value) friend = p; return friend != null; }, 200f);
            if (friend == null) { Log("FAIL nobody caught"); yield break; }
            crouch = false;
            yield return new WaitForSeconds(7f);
            float t = Time.time;
            yield return HoldOn(me, friend, () => !friend.Caught.Value, 90f);
            Log("rescue from the cellar=" + !friend.Caught.Value + " took " + N(Time.time - t));
            yield return Out(me, gd, gd.exits[0]);
        }

        IEnumerator Talker(PlayerAvatar me)
        {
            var gd = GameDirector.Instance;
            yield return Fetch(me, gd.jars[0], 120f);
            yield return Until(() => gd.State.Value == Phase.Hunt, 240f);
            power = true;
            yield return new WaitForSeconds(1f);
            Log("voice used=" + (me.PowerCooldown > 0));
            yield return Until(() => gd.State.Value == Phase.Quiet, 90f);
            yield return Until(() => { foreach (var p in PlayerAvatar.Players) if (p.Caught.Value) return false; return true; }, 120f);
            yield return Out(me, gd, gd.exits[2]);
        }

        IEnumerator Tailor(PlayerAvatar me)
        {
            var gd = GameDirector.Instance;
            yield return HoldOn(me, gd.cases[2].cranks[1], () => gd.cases[2].Open.Value, 100f);
            yield return Fetch(me, gd.jars[5], 100f);
            yield return Until(() => gd.State.Value == Phase.Quiet, 240f);
            yield return Until(() => { foreach (var p in PlayerAvatar.Players) if (p.Caught.Value) return false; return true; }, 120f);
            // The kitchen chute takes no suits.
            yield return HoldOn(me, gd.exits[1], () => false, 25f);
            suitOff = true;
            yield return Out(me, gd, gd.exits[1]);
        }

        /// <summary>Walks to a jar, picks it up and carries it to the front door.</summary>
        IEnumerator Fetch(PlayerAvatar me, Jar jar, float limit)
        {
            float t = 0;
            while (me.CarriedJar == null && (t += Time.deltaTime) < limit)
            {
                Go(jar.transform.position);
                if (me.Target == jar) useNow = true;
                yield return null;
            }
            float got = t;
            while (me.CarriedJar != null && (t += Time.deltaTime) < limit)
            {
                Go(GameDirector.Instance.exitZones[0].center);
                if (GameDirector.Instance.InExit(me.transform.position + me.transform.forward * 0.6f)) dropNow = true;
                yield return null;
            }
            go = false;
            Log("jar from " + Map.RoomName(jar.transform.position) + " delivered=" + jar.Delivered.Value + " picked up after " + N(got) + " total " + N(t));
        }

        IEnumerator Out(PlayerAvatar me, GameDirector gd, ExitDoor by)
        {
            yield return new WaitForSeconds(1f);
            if (me.IsServer) foreach (var p in PlayerAvatar.Players) if (p.Suit.Value > 0) p.Suit.Value = 1f;
            float t = Time.time;
            yield return HoldOn(me, by, () => me.Escaped.Value, 100f);
            Log("left by " + by.kind + ": " + me.Escaped.Value + " took " + N(Time.time - t) + (me.Escaped.Value ? "" : " " + by.Prompt(me)));
            yield return Until(() => gd.State.Value == Phase.Ended, 60f);
            Log("night ended=" + (gd.State.Value == Phase.Ended) + " saved=" + gd.Saved.Value);
        }

        static IEnumerator Until(Func<bool> done, float limit) { float t = 0; while (!done() && (t += Time.deltaTime) < limit) yield return null; }

`);
r("                Go(what.Point);\n                if (there) go = false;","                Go(what is ExitDoor || what is Crank ? what.transform.position + what.transform.forward * 0.8f : what.Point);\n                if (there) go = false;");
r("                hold = there;\n","                hold = there || me.Target is Guest;\n");
r("start < 160f","start < 420f && !finished");
r("            Log(\"script done\");","            Log(\"script done\");\n            yield return new WaitForSeconds(4f);\n            finished = true;");
r("crouch, hold, power, suitOff;","crouch, hold, power, suitOff, finished;");
r("            StartCoroutine(Report());","            StartCoroutine(Report());");
r("NavMesh.SamplePosition(goal, out var end, 3f,","NavMesh.SamplePosition(goal, out var end, 2.2f,");
fs.writeFileSync(p,s);
