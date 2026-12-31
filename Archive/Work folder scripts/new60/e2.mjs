import {ed} from '../after50/ed.mjs'
ed('Scripts/LostOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Read the tickets in the foyer, fetch those coats from the cloakroom, and hand them in.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); int need = 0, done = 0; var open = new List<int>(); for (int i = 0; i < coats.Length; i++) if (Bit(Asked, i)) { need++; if (Bit(Given, i)) done++; else if (coats[i].Holder.Value == ulong.MaxValue) open.Add(i); }
            var c = CoatOf(me); if (c != null && Bit(Asked, c.variant)) { s.Do("Hand in the " + Names[c.variant] + " coat", "Hold " + use + " at the ticket counter.", "counter", "carries the " + Names[c.variant] + " coat").In("Foyer"); return; }
            if (open.Count == 0) { s.Do("Go to the ticket counter", "Your friends carry the last coats.", "counter", "goes to the counter").In("Foyer"); return; } int k = open[Todo.Rank(me) % open.Count];
            s.Do("Take the coat " + Names[k] + "  (" + (done + 1) + " of " + need + ")", (c != null ? "Nobody asked for the coat you have. " + Keys.Show(Keys.Drop) + " puts it down. " : "") + "The tag has a color and a number. One coat breathes. Leave that one alone.", "coat", "looks for the " + Names[k] + " coat").At(coats[k].transform.position);
        }
        public override void Lines(`],
[`"Bring the coats from the cloakroom to the ticket counter  " + done`,`"Bring these coats to the ticket counter  " + done`],[`"Tickets:  " + left`,`"Still missing:  " + left`],[`"You have no coat"`,`"This needs a coat from the cloakroom (20)"`]])
ed('Scripts/RehearsalOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Put on the right giant head, stand on the stage, and copy three poses in the spotlight.";
        /// <summary>The key for the pose that is wanted now, the player's own one.</summary>
        string PoseKey => Keys.Pad ? "the left stick " + new[] { "up", "left", "right", "down" }[Mathf.Clamp(Cue - 1, 0, 3)] : Keys.Show(Keys.Move, new[] { 1, 3, 4, 2 }[Mathf.Clamp(Cue - 1, 0, 3)]);
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use), head = Wardrobe.Names[Want.Value], pose = PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)], count = "  (" + Mathf.Min(3, Step.Value + 1) + " of 3)"; var c = Head.Carrier;
            if (c == null) { s.Do("Find the giant head of " + head + " and put it on", (me.Worn != null ? "Yours is the wrong one. " + Keys.Show(Keys.Drop) + " takes it off. " : "") + "You see little with it, and you have to crouch at doors.", "mask" + Want.Value, "looks for the head of " + head).Search(Head.transform.position, Wardrobe.Instance.inside, 13); return; }
            if (c != me) { if (Helper.Value == me.NetworkObjectId || Helper.Value == ulong.MaxValue && PlayerAvatar.Players.Count > 1) s.Do("Hold the spotlight on " + c.Called, "Hold " + use + " at the lamp in the projection room. Alone they have to wait for the light.", "lamp", "holds the spotlight").In("Booth"); else s.Guard(c, "is on the stage", "mark").In("Stage"); return; }
            if (Actor.Value == me.NetworkObjectId) { s.Do("Pose: " + pose + count, "Keep holding " + use + " and press " + PoseKey + ". It counts while the light is on you.", "mark", "poses on the stage").In("Stage"); return; }
            s.Do("Stand on the mark on the stage and hold " + use + count, "The board on the balcony shows the pose. Your walking keys are the poses.", "mark", "goes to the stage").In("Stage");
        }
        public override void Lines(`],
[`"Put on " + Wardrobe.Names[Want.Value], c`,`"Find the giant head of " + Wardrobe.Names[Want.Value] + " and put it on", c`],[`"Step on the mark on the stage and hold E"`,`"Stand on the mark on the stage and hold " + Keys.Show(Keys.Use)`],[`"Copy the pose on the board while the light is on you  "`,`"Copy the poses on the board while the light is on you  "`],
[`"Somebody can hold the light, in the projection booth" : "The light comes by on its own"`,`"A friend can hold the light, in the projection room" : "Wait for the light. It comes by on its own"`],[`if (Actor.Value != ulong.MaxValue && !Done.Value) l.Add(new Line("Your walking keys are the poses", false));`,``],
[`"You need a head for this: " + Wardrobe.Names[Want.Value]`,`"This needs the giant head of " + Wardrobe.Names[Want.Value]`],[`"Strike a pose: " + PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)] : null`,`"Pose: " + PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)] + ". Press " + PoseKey : null`],
[`SoundRpc("boo", mark.position + Vector3.back * 7f, 0.9f);`,`SoundRpc("boo", mark.position + Vector3.back * 7f, 0.9f); G.ServerSay("Wrong pose. The board shows: " + PlayerAvatar.PoseNames[Mathf.Max(0, Cue - 1)]);`]])
ed('Scripts/SenderOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Read the customer's letter, find that giant head outside, and wear it to the counter.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string letter = "The letter says: \\"" + Wardrobe.Letters[Want.Value] + "\\""; var c = Head.Carrier; if (c == me) { s.Do("Wear the head to the counter", "Hold " + Keys.Show(Keys.Use) + " at the counter. Crouch at the doors.", "counter2", "brings the head back").In("Heads"); return; }
            if (c != null) { s.Guard(c, "wears the right head", "counter2").In("Heads"); return; } if (me.Worn != null) { s.Do("Take this head off, it is the wrong one", Keys.Show(Keys.Drop) + " takes it off. " + letter, "letter", "has the wrong head").At(me.transform.position); return; }
            s.Do("Find the head from the letter", letter + " A wrong head screams.", "letter", "looks for the head from the letter").At(Head.transform.position);
        }
        public override void Lines(`],
[`"Find that head on the hill outside, west of the laundry"`,`"Find that head on the hill outside and put it on"`],[`"Wear it to the counter of the heads department"`,`"Wear it to the counter in the heads department"`],[`"You have no head to give back"`,`"This needs the head from the customer's letter"`]])
ed('Scripts/SpinOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Stop the washing drums, find the key inside, and open the crate at the loading dock.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); var c = key.Carrier; if (c == me) { s.Do("Open the crate with the key", "The crate has a chain and a padlock. Hold " + use + ".", "crate", "carries the key").In("Dock"); return; }
            if (c != null) { s.Guard(c, "carries the key to the crate", "crate").In("Dock"); return; } if (!key.Gone.Value) { s.Do("Pick up the key", "Somebody has put it down here.", "key", "fetches the key").At(key.transform.position); return; }
            int seen = 0; for (int i = 0; i < 3; i++) if (Searched(i)) seen++; for (int i = 0; i < 3; i++) if (Stands(i) && !Searched(i)) { s.Do("Reach into the open drum", "Hold " + use + " at the drum that stands still.", "drum", "reaches into a drum").In("Laundry"); return; }
            if (On.Value >= 0 && at != me && Todo.Rank(me) > 0) { s.Do("Keep watch at the drums", "A friend holds the brake.", "drum", "keeps watch").In("Laundry"); return; }
            s.Do("Stop a drum and look for the key  (" + (seen + 1) + " of 3)", "Listen: the drum with the key rattles. Hold " + use + " on the brake, slow and quiet. Or tear the door open, fast and loud.", "drum", "stops the drums").In("Laundry");
        }
        public override void Lines(`],
[`"Stop the drums in the laundry and find the key. One of them rattles"`,`"Stop the drums and find the key. One of them rattles"`],[`"Hold the brake: slow and quiet. Tear it open: quick and loud"`,`"Brake: slow and quiet. Tear open: fast and loud"`],[`"It has a padlock"`,`"The padlock needs the key from the laundry (18)"`]])
ed('Scripts/PinOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Some guests in the theater wear a red pin. Pull out all of them.";
        public override void Next(PlayerAvatar me, Todo s) => s.Do("Pull out the red pins  (" + Mathf.Min(Pins.Value, Got.Value + 1) + " of " + Pins.Value + ")", "Look for a red pin on the chest of a guest and hold " + Keys.Show(Keys.Use) + ". Keep your eyes on the figures in the aisles: they come closer when nobody looks.", "pin", "looks for red pins").In("Theater");
        public override void Lines(`],[`"Do not turn your back on the figures in the aisles"`,`"Watch the figures in the aisles. They move when nobody looks"`]])
ed('Scripts/SafeOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Find three film reels and show them. Count how often he says HUSH: that is the code of the safe.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); const string code = "First number: reel 1. Second: reel 2. Third: reel 3."; if (Heard.Value == 7) { s.Do("Open the safe with the three numbers", code + " Each one is how often he said HUSH. Not sure? Show the reel again.", "safe", "opens the safe").In("Office"); return; }
            if (Playing.Value > 0) { s.Do("Count how often he says HUSH", "This is reel " + Playing.Value + ", so it is number " + Playing.Value + " of the code. Remember it.", "projector", "watches reel " + Playing.Value).In("Booth"); return; }
            var next = NextTape(me); if (next != null) { s.Do("Show reel " + next.variant + " in the projector", "Hold " + use + " at the projector. Then count how often he says HUSH.", "projector", "carries reel " + next.variant).In("Booth"); return; }
            var open = new List<int>(); int have = 0; for (int i = 0; i < 3; i++) if ((Heard.Value >> i & 1) != 0) have++; else foreach (var t in tapes) if (t.variant == i + 1) { if (t.Holder.Value == ulong.MaxValue && !t.Gone.Value) open.Add(i); else have++; } int k = Todo.Share(open, me);
            if (k < 0) { s.Do("Meet your friends at the projector", "They carry the last reels. Count how often he says HUSH.", "projector", "goes to the projector").In("Booth"); return; } Item tape = null; foreach (var t in tapes) if (t.variant == k + 1) tape = t;
            s.Do("Find film reel " + (k + 1) + "  (" + Mathf.Min(3, have + 1) + " of 3)", "A flat, round metal reel. It glows a little.", "reel", "looks for reel " + (k + 1)).Search(tape.transform.position, places, k + 17);
        }
        public override void Lines(`],
[`"Show them in the projection booth and count how often he says hush  "`,`"Show them in the projector and count how often he says HUSH  "`],[`"Reel 1, 2 and 3 are the code of the safe in his office"`,`"Open the safe. Reel 1, 2 and 3 are its three numbers"`],[`"You have no reel"`,`"This needs one of the three film reels"`],
[`G.ServerNoise(safe.position, 20f); }`,`G.ServerNoise(safe.position, 20f); G.ServerSay("Wrong code. Show a reel again if you are not sure."); }`]])
ed('Scripts/ExitOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Pull the lever at the big door, hide while it opens, get to the car and drive out of the gate.";
        /// <summary>Everybody who still has to get to the car.</summary>
        static string Missing(PlayerAvatar me) { string s = ""; foreach (var p in PlayerAvatar.Players) if (p != me && p.InPlay && !p.Riding) s += (s.Length > 0 ? ", " : "") + p.Called; return s; }
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use), miss = Missing(me); if (miss.Length > 0) s.note = "Not in the car yet: " + miss;
            if (me.Riding) { if (Started) { s.Do(me.Seat == Van.Driver ? "Drive out of the gate" : "Hold on", me.Seat == Van.Driver ? Keys.Show(Keys.Move) + ": gas, brake and steering." : "The car drives out of the gate.", "car", me.Seat == Van.Driver ? "drives" : "sits in the car").In("Yard"); return; }
                if (me.Seat == Van.Driver) s.Do("Start the engine", "Hold " + Keys.Show(Keys.Move, 1) + ". Whoever is not in the car stays here.", "car", "starts the car"); else if (van.At(Van.Driver) == null) s.Do("Somebody has to drive", use + " gets you out again. The wheel is on the left side.", "car", "sits in the car"); else s.Do("Wait for the driver", "The car starts when the driver steps on the gas.", "car", "sits in the car"); s.In("Yard"); return; }
            if (Since.Value < 0) { s.Do("Pull the big lever next to the door", "Hold " + use + ". The big door then opens slowly and very loudly, and he comes.", "lever", "goes to the lever").In("Dock"); return; }
            if (Rise < 0.5f) { s.Do("Hide until the big door is open", "Stand still in your suit or get into a locker. Your car is right behind the door.", "door", "hides").In("Dock"); s.live = "(" + Mathf.RoundToInt(Rise * 200) + "%)"; return; }
            s.Do("Get into the car", "Out through the big door. Hold " + use + " at a car door.", "car", "runs to the car").In("Yard");
        }
        public override void Lines(`],
[`"Start the main line at the loading dock"`,`"Pull the big lever at the loading dock"`],[`"Wait for the big door" + (Rise > 0 && Rise < 1 ? "  " + Mathf.RoundToInt(Rise * 100) + "%" : ""), Rise >= 0.5f`,`"Hide while the big door opens", Rise >= 0.5f`],[`"Get to the car"`,`"Get into the car"`],[`: "Drive", Done.Value`,`: "Drive out of the gate before 6 AM", Done.Value`],[`"Start the main line" : null`,`"Pull the lever: open the big door" : null`]])
ed('Scripts/Arrival.cs',[[`        public override void Places(List<Vector3> into) { var me`,`        public override string Task => "Take a suit, read the job, and go in through the staff door.";
        public override void Next(PlayerAvatar me, Todo s)
        {
            string use = Keys.Show(Keys.Use); s.In("Yard"); if (!Has(me)) { s.Do("Take your suit from the back of the car", "Hold " + use + " at the open back doors.", "suit", "takes a suit"); return; } if (!Read.Value) { s.Do("Read the job on the back door of the car", "Look at the paper and press " + use + ".", "letter", "reads the job"); return; }
            string wait = ""; foreach (var p in PlayerAvatar.Players) if (!Has(p)) wait += (wait.Length > 0 ? ", " : "") + p.Called; if (door.Locked.Value && wait.Length > 0) s.note = "No suit yet: " + wait; s.Do("Go in through the staff door", "It is on the left side of the building, with a lamp over it.", "staffdoor", "goes to the staff door");
        }
        public override void Places(List<Vector3> into) { var me`]])
