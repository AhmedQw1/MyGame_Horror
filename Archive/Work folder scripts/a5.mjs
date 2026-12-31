import fs from 'fs';const F='proj/Assets/MonsterSuit/Scripts/AutoTest.cs';let p=fs.readFileSync(F,'utf8');
const r=(x,y)=>{if(!p.includes(x))throw 'miss '+x;p=p.replace(x,()=>y)};
const cut=(a,b,by)=>{const i=p.indexOf(a),j=p.indexOf(b,i+1);if(i<0||j<0)throw 'cut '+a;p=p.slice(0,i)+by+p.slice(j)};
r('            shots = Arg("-msshots");','            shots = Arg("-msshots");\n            GameDirector.Chosen = int.Parse(Arg("-mslevel") ?? "1") - 1;');
cut('            switch (me.Role.Value)','            Log("script done");','            yield return Play(me, GameDirector.Instance);\n');
r('ScreenCapture.CaptureScreenshot(Path.Combine(folder, "game.png"));\n            yield return new WaitForSeconds(1f);','ScreenCapture.CaptureScreenshot(Path.Combine(folder, "intro.png"));\n            yield return new WaitForSeconds(8f);\n            ScreenCapture.CaptureScreenshot(Path.Combine(folder, "game.png"));\n            yield return new WaitForSeconds(1f);');
r('NavMesh.SamplePosition(gd.spawns[0].position','NavMesh.SamplePosition(gd.Now.spawn');
cut('            foreach (var t in gd.haunts) Reach','            Log("reachable "',`            for (int n = 0; n < gd.levels.Length; n++)
            {
                gd.ServerLevel(n);
                yield return new WaitForSeconds(0.6f);
                var l = gd.Now;
                foreach (var v in gd.OpenHaunts) Reach("haunt", v, 1f);
                foreach (var t in gd.jarSpots) if (l.Open(Map.RoomName(t.position))) Reach("jar stand", t.position - Vector3.up, 1.3f);
                for (int i = 0; i < 4; i++) Reach("cabinet", gd.Cabinet(i) + Vector3.back * 1.3f, 0.8f);
                foreach (var it in Interactable.Everything)
                {
                    if (it.OutOfPlay || it is PlayerAvatar || it is Guest || it is JarCase pair && pair.together != "") continue;
                    if (it is Wardrobe w) Reach("wardrobe", w.outside.position, 0.8f);
                    else if (it is Crawlway c) Reach("passage", c.outside.position, 0.8f);
                    else if (it is TreatPlate) continue;
                    else Reach(it.name, Map.Ground(it.transform.position + (it is Jar ? Vector3.zero : it.transform.forward * 0.3f)), 1.9f);
                    if (it is Jar j && j.place != null) Reach("goal of " + it.name, Map.Ground(j.place.position + Vector3.up * 0.3f), 2.2f);
                }
                // Nobody may walk out of the open part.
                foreach (var t in gd.haunts)
                    if (!l.Open(Map.RoomName(t.position)) && NavMesh.SamplePosition(l.spawn, out var a, 2f, NavMesh.AllAreas) && NavMesh.SamplePosition(t.position, out var b, 1f, NavMesh.AllAreas)
                        && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete) { bad++; Log("OPEN WAY to " + Map.RoomName(t.position)); }
                Log("level " + (n + 1) + " so far: reachable " + good + " bad " + bad + ", things " + l.things.Length);
                if (n == 0) Room(me, "l1_photo", new Vector3(-3f, 1.7f, -9f), new Vector3(1, 1.2f, -3));
                if (n == 1) { Room(me, "l2_pot", new Vector3(-28.5f, 1.8f, 14.5f), new Vector3(-31.6f, 0.7f, 17.4f)); Room(me, "l2_boards", new Vector3(-3f, 1.7f, 7f), new Vector3(0, 1.6f, 12)); }
                if (n == 2) { Room(me, "l3_crown", new Vector3(22.5f, 1.8f, 1.6f), new Vector3(25.5f, 1f, 4.6f)); Room(me, "l3_crypt", new Vector3(19.5f, -2.8f, 20.5f), new Vector3(27, -3.8f, 14)); }
                if (n == 3) { Room(me, "l4_bells", new Vector3(27f, 7.7f, -18.5f), new Vector3(28.4f, 6.9f, -23)); Room(me, "l4_board", new Vector3(-30.2f, 7.7f, 2.4f), new Vector3(-31.2f, 7.5f, 0)); }
            }
`);
r('            Log("reachable "','            Log("ALL LEVELS reachable "');
r('            foreach (var g in gd.guests)\n                if (g.kind','            Room(me, "r13_nursery", new Vector3(-20f, 7.9f, -9f), new Vector3(-30, 6.6f, -21));\n            Room(me, "r14_museum", new Vector3(19.5f, 1.9f, -4.8f), new Vector3(30, 0.9f, 2));\n            Room(me, "r15_music", new Vector3(20f, 7.9f, -8f), new Vector3(29, 6.7f, -18));\n            Room(me, "r16_bedroom", new Vector3(6f, 7.9f, 13f), new Vector3(-3, 6.7f, 22));\n            Room(me, "r17_washroom", new Vector3(-20f, 1.8f, -12.5f), new Vector3(-29, 1f, -22));\n            Room(me, "r18_stairs", new Vector3(8f, 1.7f, -6f), new Vector3(13, 2.6f, 3));\n            Room(me, "r19_observatory", new Vector3(20f, 7.9f, 3f), new Vector3(28, 6.8f, 15));\n            Room(me, "r20_parlor", new Vector3(-8.6f, 1.7f, -14f), new Vector3(-11.5f, 1f, -22));\n            Room(me, "r21_maproom", new Vector3(-7f, 7.9f, -11.5f), new Vector3(2, 6.8f, -19));\n            Room(me, "c_hush", gd.hush.transform.position + gd.hush.transform.forward * 1.9f + Vector3.up * 1.9f, gd.hush.transform.position + Vector3.up * 1.6f);\n            foreach (var g in gd.guests)\n                if (g.kind');
r('gd.haunts[20].position;','new Vector3(-27, 6, 2.2f);');
// leaving
cut('            yield return Leave(me, gd, "no jars"','            Shot("e_van");',`            yield return Leave(me, gd, "open quests", true);
            gd.ServerLevel(1); yield return new WaitForSeconds(1f);
            Finish(gd);
            gd.ServerLevel(4); yield return new WaitForSeconds(1f);
            Finish(gd);
            me.Suit.Value = 0.5f;
            yield return Leave(me, gd, "loose suit", true);
            me.Suit.Value = 1f;
            yield return Leave(me, gd, "all good", true);
`);
r('" jars=" + gd.Delivered.Value + "','" level=" + (gd.LevelIndex.Value + 1) + " quests left=" + gd.QuestsLeft + "');
cut('        IEnumerator Leave(','        IEnumerator StandAt',`        /// <summary>Marks every quest of the level as done.</summary>
        static void Finish(GameDirector gd)
        {
            foreach (var t in gd.Now.things)
            {
                if (t is Jar j) j.Delivered.Value = true;
                if (t is QuestSpot q) q.Did.Value = true;
                if (t is JarCase c) c.Open.Value = true;
                if (t is PhotoSpot p) p.Taken.Value = true;
                if (t is VanKey k) k.Taken.Value = true;
                if (t is Bells b) b.Step.Value = 4;
            }
            Log("finished by hand, quests left=" + gd.QuestsLeft);
        }

        IEnumerator Leave(PlayerAvatar me, GameDirector gd, string why, bool _)
        {
            me.TeleportRpc(gd.exits[0].transform.position + new Vector3(0, -1.1f, 1.4f), 180f);
            yield return new WaitForSeconds(0.5f);
            string prompt = me.Target != null ? me.Target.Prompt(me) : "nothing";
            hold = true; yield return new WaitForSeconds(2f); hold = false;
            Log("exit with " + why + ": escaped=" + me.Escaped.Value + ", prompt: " + prompt);
        }

`);
cut('        IEnumerator Runner(','        static IEnumerator Until',`        /// <summary>Plays whatever level is on: takes a job from the quest list, does it, helps caught friends and leaves.</summary>
        IEnumerator Play(PlayerAvatar me, GameDirector gd)
        {
            int level = gd.LevelIndex.Value;
            float start = Time.time, care = 0;
            bool scared = false, pictured = false;
            string last = "";
            int left = gd.QuestsLeft;
            Interactable job = null;
            while (gd.State.Value != Phase.Ended && Time.time - start < 780f)
            {
                float t = Time.time - start;
                if (gd.QuestsLeft != left) { left = gd.QuestsLeft; Log("quests left " + left + " after " + N(t)); }
                if (me.IsServer)
                {
                    // Suits are fixed by hand here, so the test is about the quests. One hunt is started on purpose.
                    if ((care -= Time.deltaTime) < 0) { care = 15f; foreach (var p in PlayerAvatar.Players) if (p.Suit.Value > 0) p.Suit.Value = 1f; }
                    if (!scared && t > 75f && gd.State.Value == Phase.Party) { scared = true; gd.StartHunt(PlayerAvatar.Players[1].transform.position); }
                }
                if (!pictured && gd.State.Value == Phase.Hunt && gd.Elapsed > 12f) { pictured = true; ShotOf(gd.hush.transform, "l" + (level + 1) + "_hunt_role" + me.Role.Value); }
                if (me.Gone) { go = hold = false; if (me.Caught.Value && last != "caught") { last = "caught"; Log("caught at " + N(t)); } yield return null; continue; }

                PlayerAvatar friend = null;
                int rank = 0;
                foreach (var p in PlayerAvatar.Players) { if (p.Caught.Value) friend = p; else if (!p.Gone && p.Role.Value < me.Role.Value) rank++; }
                if (friend != null && rank == 0 && gd.State.Value != Phase.Hunt)
                {
                    float at = Time.time;
                    yield return HoldOn(me, friend, () => !friend.Caught.Value, 90f);
                    Log("rescued role" + friend.Role.Value + "=" + !friend.Caught.Value + " in " + N(Time.time - at));
                    continue;
                }
                if (me.CarriedJar != null)
                {
                    var j = me.CarriedJar;
                    Go(j.place != null ? j.place.position : Mat(gd, me));
                    if (j.Fits(me.transform.position + me.transform.forward * 0.6f)) dropNow = true;
                    yield return null;
                    continue;
                }
                if (left == 0)
                {
                    ExitDoor by = null;
                    foreach (var x in gd.Now.things) if (x is ExitDoor e && (by == null || Map.Far(e.transform.position, me.transform.position) < Map.Far(by.transform.position, me.transform.position))) by = e;
                    if (by.kind == ExitKind.Chute && me.Suit.Value > 0) suitOff = true;
                    if (last != "leave") { last = "leave"; Log("leaving by " + by.kind + " at " + N(t)); }
                    yield return HoldOn(me, by, () => me.Escaped.Value || gd.State.Value == Phase.Ended, 20f);
                    continue;
                }
                var jobs = Jobs(gd, me);
                if (jobs.Count == 0) { go = hold = false; yield return null; continue; }
                if (job == null || !jobs.Contains(job)) job = jobs[me.Role.Value % jobs.Count];
                if (last != job.name) { last = job.name; Log("job: " + job.name + " at " + N(t)); }
                yield return One(me, gd, job);
            }
            go = hold = false;
            Log("LEVEL " + (level + 1) + " ended=" + (gd.State.Value == Phase.Ended) + " saved=" + gd.Saved.Value + " quests left=" + gd.QuestsLeft + " screams=" + gd.Alarms.Value + " clock=" + gd.ClockText + " after " + N(Time.time - start));
            yield return new WaitForSeconds(GameDirector.EndLength + 3f);
            Log("next level is " + (gd.LevelIndex.Value + 1) + ", quests left " + gd.QuestsLeft + ", me at " + V(me.transform.position) + " state " + gd.State.Value);
            Shot("next_role" + me.Role.Value);
        }

        static Vector3 Mat(GameDirector gd, PlayerAvatar me)
        {
            var best = gd.exitZones[0].center; float d = 999f;
            foreach (var z in gd.exitZones) if (gd.Now.Open(Map.RoomName(z.center)) && Map.Far(z.center, me.transform.position) < d) { d = Map.Far(z.center, me.transform.position); best = z.center; }
            return best;
        }

        /// <summary>Everything that still has to be done and can be started now, in the order of the quest list.</summary>
        static System.Collections.Generic.List<Interactable> Jobs(GameDirector gd, PlayerAvatar me)
        {
            var jobs = new System.Collections.Generic.List<Interactable>();
            PhotoSpot photo = null;
            bool ringer = true;
            foreach (var p in PlayerAvatar.Players) if (!p.Gone && p.Role.Value < me.Role.Value) ringer = false;
            foreach (var q in gd.Now.quests)
                foreach (var x in q.things)
                {
                    if (x.Done) continue;
                    if (x is Jar j) { if (j.Held.Value) continue; if (j.cage != null && !j.cage.Open.Value) Case(j.cage); else jobs.Add(j); }
                    else if (x is JarCase c) Case(c);
                    else if (x is PhotoSpot s) photo = s;
                    else if (x is Bells b) { if (ringer) jobs.Add(b); }
                    else jobs.Add(x);
                }
            void Case(JarCase c) { if (c.cranks.Length > 0) jobs.AddRange(c.cranks); else jobs.Add(c); }
            if (jobs.Count == 0 && photo != null) jobs.Add(photo);
            return jobs;
        }

        /// <summary>A moment of work on one job. The loop above looks again afterwards.</summary>
        IEnumerator One(PlayerAvatar me, GameDirector gd, Interactable job)
        {
            if (job is Jar jar)
            {
                float t = 0;
                while (me.CarriedJar == null && !jar.Held.Value && !me.Gone && (t += Time.deltaTime) < 6f)
                {
                    Go(jar.transform.position);
                    hold = me.Target is Guest;
                    if (me.Target == jar) useNow = true;
                    yield return null;
                }
                hold = false;
            }
            else if (job is PhotoSpot photo)
            {
                Go(photo.center + new Vector3(me.Role.Value * 0.9f - 1.35f, 0, 0.3f));
                hold = me.Target is Guest;
                if (photo.In(me) && Vector3.Distance(me.transform.position, goal) < 0.7f) go = false;
                yield return new WaitForSeconds(0.1f);
            }
            else if (job is Bells bells)
            {
                var next = bells.bells[bells.At(Mathf.Min(3, bells.Step.Value))];
                Go(next.transform.position);
                if (me.Target == next) { go = false; useNow = true; yield return new WaitForSeconds(0.9f); }
                yield return null;
            }
            else yield return HoldOn(me, job, () => job.Done || job is Crank c && !Jobs(gd, me).Contains(c), 8f);
        }

`);
r('while (!done() && !me.Caught.Value','while (!done() && !me.Gone');
r('< 420f && !finished','< 860f && !finished');
r('" jar" + V(GameDirector.Instance.jars[0].transform.position)','" fps " + (1f / Mathf.Max(0.001f, Time.smoothDeltaTime)).ToString("0")');
fs.writeFileSync(F,p);
