import {ed} from '../after50/ed.mjs'
ed('Scripts/Map.cs',[[`        public static Room Get(string name)`,`        /// <summary>The numbers on the door signs of the first map.</summary>
        static readonly Dictionary<string, int> numbers = new Dictionary<string, int> { { "Hall", 1 }, { "Break", 2 }, { "Wash", 3 }, { "Store", 4 }, { "Fitting", 5 }, { "Dye", 6 }, { "Boiler", 7 }, { "Pattern", 8 }, { "Dock", 9 }, { "Office", 10 }, { "Records", 11 }, { "Foyer", 12 }, { "Theater", 14 }, { "Backstage", 15 }, { "Stage", 16 }, { "Heads", 17 }, { "Laundry", 18 }, { "Booth", 19 }, { "Cloak", 20 }, { "Machines", 21 }, { "Scrap", 22 }, { "Floats", 23 } };
        static readonly Dictionary<string, string> ways = new Dictionary<string, string> { { "Office", "Upstairs. The stairs are in the sewing hall (1)" }, { "Records", "Upstairs. The stairs are in the sewing hall (1)" }, { "Booth", "Upstairs, through the records (11)" }, { "Film", "Upstairs, through the records (11)" }, { "Machines", "Downstairs. The stairs are backstage (15)" }, { "Scrap", "Outside. The door is in the laundry (18)" }, { "Floats", "Outside. The door is in the heads department (17)" } };
        /// <summary>The number on the sign over the door, or 0 for a room that has none.</summary>
        public static int No(string room) => plan == null && room != null && numbers.TryGetValue(room, out int n) ? n : 0;
        /// <summary>Exactly what stands on the door sign: "5  Fitting room".</summary>
        public static string Label(string room) { var r = Get(room); if (r == null) return ""; int n = No(room); return n > 0 ? n + "  " + r.title : r.title; }
        /// <summary>How to get to a room that is not on the ground floor.</summary>
        public static string Way(string room) => plan == null && room != null && ways.TryGetValue(room, out var s) ? s : "";
        public static Room Get(string name)`]])
ed('Scripts/WorkOrder.cs',[[`        /// <summary>What is still to do and what is done, as on a real order sheet.</summary>`,`        /// <summary>The whole job in one plain sentence, for the moment it begins. The title may be strange, this may not.</summary>
        public virtual string Task => "";
        /// <summary>
        /// What this player should do now, where, and how. With friends everybody gets their own part when there is enough to do.
        /// An order that does not answer this itself shows its first open line and the room of its first place.
        /// </summary>
        public virtual void Next(PlayerAvatar me, Step s)
        {
            lines.Clear(); Lines(lines); foreach (var l in lines) if (!l.done) { s.Do(l.text, tip ?? "", "", ""); break; } spots.Clear(); Places(spots); if (spots.Count > 0) s.At(spots[0]);
        }
        static readonly List<Line> lines = new List<Line>(); static readonly List<Vector3> spots = new List<Vector3>();

        /// <summary>What is still to do and what is done, as on a real order sheet.</summary>`],
[`    public abstract class WorkOrder : NetworkBehaviour`,`    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public abstract class WorkOrder : NetworkBehaviour`]])
ed('Scripts/PowerOrder.cs',[[`        public override void Places(`,`        public override string Task => "Find Merry's two eyes and his nose, put them back, and the lights come on.";
        public override void Next(PlayerAvatar me, Step s)
        {
            string use = Keys.Show(Keys.Use); if (In >= 3) { if (Sum == Need.Value) s.Do("Press Merry's nose", "Hold " + use + " on his big nose.", "nose", "presses Merry's nose"); else s.Do("Push in teeth until they add up to " + Need.Value, "Press " + use + " on a tooth to push it in or pull it out. Some teeth stay out. A wrong sum makes him sneeze.", "teeth", "counts Merry's teeth"); if (Sum != Need.Value) s.live = "(now " + Sum + ")"; s.In("Hall"); return; }
            var have = me.Has(ItemKind.Fuse); if (have != null) { s.Do("Bring " + names[have.variant] + " to Merry", "Merry is the giant head. Hold " + use + " at his face.", "merry", "carries " + names[have.variant]).In("Hall"); return; }
            var open = new List<int>(); for (int i = 0; i < 3; i++) if ((Face.Value >> i & 1) == 0 && fuses[i].Holder.Value == ulong.MaxValue && !fuses[i].Gone.Value) open.Add(i); int k = Step.Share(open, me);
            if (k < 0) { s.Do("Meet your friends at Merry", "They carry the last parts of his face. Merry is the giant head.", "merry", "goes to Merry").In("Hall"); return; }
            s.Do("Find Merry's " + (k == 0 ? "left eye" : k == 1 ? "right eye" : "nose") + "  (" + (In + 1) + " of 3)", "It lies in the open and glows a little. It is dark, so use your flashlight: " + Keys.Show(Keys.Light) + ".", k == 2 ? "nose" : "eye", "looks for " + names[k]).Search(fuses[k].transform.position, places, k + 1);
        }
        public override void Places(`],
[`new Line("Give Merry " + names[i] + " back", (Face.Value >> i & 1) != 0)`,`new Line("Find " + names[i] + " and put it in", (Face.Value >> i & 1) != 0)`],
[`"Push in the teeth that add up to exactly " + Need.Value : "Set his teeth"`,`"Push in teeth that add up to exactly " + Need.Value : "Set his teeth to the right number"`],
[`new Line("Honk his nose", Done.Value)`,`new Line("Press his nose", Done.Value)`],[`? "Honk his nose" :`,`? "Press his nose" :`]])
ed('Scripts/SewOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Find the head, fur and claws of one suit, sew them together, and lead it to the stage.";
        public override void Next(PlayerAvatar me, Step s)
        {
            string use = Keys.Show(Keys.Use); if (Up.Value)
            {
                if (suit.Doing.Value > 2) { s.Do("Watch it bow", "It has found its place.", "suit", "watches").In("Stage"); return; } var led = suit.Doing.Value == 2 ? suit.Led : null;
                if (led == me) s.Do("Lead the suit to its mark on the stage", "Walk. When you run, it stops.", "mark", "leads the new suit").In("Stage"); else if (led != null) { s.Guard(led, "leads the new suit by the hand", "suit").In("Stage"); } else s.Do("Take the new suit by the hand", "It stands and waits. Hold " + use + " at it. Your own suit has to be off.", "suit", "goes to the new suit").At(suit.transform.position); return;
            }
            if (Laid.Value == 7) { if (Running.Value && at != me && Step.Rank(me) > 0) s.Do("Keep watch at the sewing table", "The machine is loud and he can hear it.", "sewing", "keeps watch"); else s.Do("Sew the parts together", "Hold " + use + " at the table. It is loud. You can stop and go on later.", "sewing", "sews"); if (Sewn.Value > 0) s.live = "(" + Mathf.RoundToInt(Sewn.Value * 100) + "%)"; s.In("Fitting"); return; }
            for (int i = 0; i < 3; i++) if ((Laid.Value >> i & 1) == 0 && me.Has((ItemKind)(i + 1), WantOf(i)) != null) { s.Do("Lay " + NameOf(i) + " on the sewing table", "Hold " + use + " at the table with the machine.", "sewing", "carries " + NameOf(i)).In("Fitting"); return; }
            var open = new List<int>(); for (int i = 0; i < 3; i++) if ((Laid.Value >> i & 1) == 0 && Part(i) is { } p && p.Holder.Value == ulong.MaxValue) open.Add(i); int k = Step.Share(open, me); if (k < 0) { s.Do("Meet your friends at the sewing table", "They carry the last parts.", "sewing", "goes to the sewing table").In("Fitting"); return; }
            int laid = 0; for (int i = 0; i < 3; i++) laid += Laid.Value >> i & 1; s.Do("Find " + NameOf(k) + "  (" + (laid + 1) + " of 3)", "There are wrong ones too. Look at it and read its name before you take it.", (k == 0 ? "head" : k == 1 ? "fur" : "claws") + WantOf(k), "looks for " + NameOf(k)).Search(Part(k).transform.position, places, k + 5);
        }
        Item Part(int kind) { foreach (var p in parts) if (KindOf(p) == kind && p.variant == WantOf(kind)) return p; return null; }
        public override void Lines(`],
[`new[] { "Head: ", "Fur: ", "Claws: " }[i] + NameOf(i)`,`"Find " + NameOf(i) + " and lay it on the sewing table"`],[`"Sew it together in the fitting room"`,`"Sew the parts together"`],[`"It stops when you run"`,`"Do not run, or it stops"`],
[`"That is not on the order. "`,`"This part is not on your work order. "`],[`"You have no part for this suit"`,`"This needs the head, fur and claws from your work order"`]])
ed('Scripts/DyeOrder.cs',[[`        public override void Lines(`,`        public override string Task => "The curtain needs a new color. Mix three parts of dye in the tub, as the work order says.";
        string Tub() { string t = ""; for (int c = 0; c < 4; c++) { int n = Count(Mix.Value, Parts.Value, c); if (n > 0) t += (t.Length > 0 ? ", " : "") + n + " " + Names[c]; } return t.Length > 0 ? t : "nothing"; }
        string Wanted() { string t = ""; for (int c = 0; c < 4; c++) { int n = Count(Recipe.Value, 3, c); if (n > 0) t += (t.Length > 0 ? ", " : "") + n + " " + Names[c]; } return t; }
        public override void Next(PlayerAvatar me, Step s)
        {
            string use = Keys.Show(Keys.Use), mix = "You need " + Wanted() + ". In the tub: " + Tub() + "."; if (Parts.Value >= 3) { s.Do("Check the mix, then dye the curtain", mix + " Hold " + use + " at the tub to dye, or at the drain to empty it.", "tub", "goes to the tub").At(tub.position); return; }
            var open = new List<int>(); for (int c = 0; c < 4; c++) if (Count(Mix.Value, Parts.Value, c) < Count(Recipe.Value, 3, c)) open.Add(c); if (open.Count == 0) { s.Do("Empty the tub and mix again", mix + " Hold " + use + " at the drain.", "tub", "goes to the tub").At(tub.position); return; }
            int k = open[Step.Rank(me) % open.Count]; s.Do("Open the " + Names[k] + " valve  (" + (Parts.Value + 1) + " of 3 parts)", mix + " Follow the " + Names[k] + " pipe to its valve and hold " + use + ".", "valve", "goes to the " + Names[k] + " valve").At(wheels[k].position);
        }
        public override void Lines(`],
[`need + (need == 1 ? " part " : " parts ") + Names[c] + "  (follow the " + Names[c] + " pipe)"`,`"Let " + need + (need == 1 ? " part " : " parts ") + Names[c] + " into the tub"`],[`new Line("Dye the curtain in the tub", Done.Value)`,`new Line("Dye the curtain at the tub", Done.Value)`],[`"In the tub now: " + Parts.Value + " of 3 parts"`,`"In the tub now: " + Tub()`],
[`G.ServerSay("Wrong color. Now it is on you.");`,`G.ServerSay("Wrong mix. The tub is empty now, start again.");`],[`"The tub is full"`,`"The tub is full: " + Tub()`],[`"It needs three parts of dye"`,`"The tub needs three parts of dye first"`],[`Options.Now.dyeNames ? Names[i] : "NO " + (i + 1)`,`Options.Now.dyeNames ? Names[i].ToUpperInvariant() : "NO " + (i + 1)`]])
ed('Scripts/BurnOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Heat the furnace, then burn the first pattern in it. He comes for whoever carries it.";
        public override void Next(PlayerAvatar me, Step s)
        {
            string use = Keys.Show(Keys.Use); int hot = Mathf.RoundToInt(Heat.Value * 100); bool ready = Heat.Value >= 1f; var who = pattern.Carrier;
            if (who == me && ready) { s.Do("Burn the pattern in the furnace", "Hold " + use + " at the fire. Your suit does not fool him now, so stay out of his sight.", "furnace", "carries the pattern").At(furnace.position); return; }
            if (!ready && (Step.Rank(me) == 0 || who != null)) { s.Do(who == me ? "Put the pattern down and heat the furnace" : "Pump the bellows to heat the furnace", (who == me ? Keys.Show(Keys.Drop) + " puts it down. " : "") + "Hold " + use + " at the bellows next to the fire. It is loud.", "bellows", "heats the furnace").At(bellows.position); s.live = "(" + hot + "%)"; return; }
            if (who != null) { s.Guard(who, "carries the pattern to the furnace, and he can see through their suit", "furnace").At(furnace.position); return; }
            if (!ready) { s.Do("Wait next to the first pattern", "Do not take it before the furnace is hot. A friend is heating it. The suit does not help whoever carries it.", "pattern", "waits for the fire").At(pattern.transform.position); s.live = "(" + hot + "%)"; return; }
            s.Do("Take the first pattern", "It is a large sheet of paper. While you carry it, your suit does not fool him.", "pattern", "fetches the pattern").At(pattern.transform.position);
        }
        public override void Lines(`],
[`l.Add(new Line("Take the first pattern from the pattern room", held || Done.Value)); l.Add(new Line("Heat the furnace with the bellows  " + Mathf.RoundToInt(Heat.Value * 100) + "%", Heat.Value >= 1f)); l.Add(new Line("Burn it, whatever it says", Done.Value));`,`l.Add(new Line("Pump the bellows until the furnace is hot  " + Mathf.RoundToInt(Heat.Value * 100) + "%", Heat.Value >= 1f)); l.Add(new Line("Take the first pattern from the pattern room", held || Done.Value)); l.Add(new Line("Burn it in the furnace, whatever it says", Done.Value));`],
[`"He knows what you are holding. The suit does not help now."`,`"The suit does not help whoever carries it"`],[`"You do not have the pattern"`,`"This needs the first pattern from the pattern room (8)"`],[`"The fire is not hot enough"`,`"The fire is not hot enough. Pump the bellows first"`]])
ed('Scripts/FloatOrder.cs',[[`        public override void Lines(`,`        public override string Task => "Find a battery, carry it to the cake float outside, and press its buttons in the right order.";
        public override void Next(PlayerAvatar me, Step s)
        {
            string use = Keys.Show(Keys.Use); if (Power.Value) { s.Do("Watch the lamps, then press the same order  (" + (Step.Value + 1) + " of 4)", "Four lamps light up one after another. Press their buttons in that order. A wrong one starts it again.", "cake", "presses the buttons").In("Floats"); return; }
            if (battery.Carrier == me) { s.Do("Carry the battery to the cake float", "The cake is the biggest float, with a candle on top. Hold " + use + " at its battery box.", "cake", "carries the battery").In("Floats"); return; }
            if (battery.Carrier is { } who) { s.Guard(who, "carries the battery to the cake float", "cake").In("Floats"); return; } s.Do("Find the battery", "It is heavy and fills both hands.", "battery", "looks for the battery").Search(battery.transform.position, places, 11);
        }
        public override void Lines(`],
[`"Carry it to the cake in the float graveyard, east of the heads department"`,`"Carry it to the cake float outside"`],[`"Press the buttons in the order the lamps show"`,`"Press the buttons in the order of the lamps"`],[`new Line("When it plays, hide", false)`,`new Line("Then hide. It plays loud music", false)`],[`"It needs a battery"`,`"This needs the battery from your work order"`],
[`public readonly NetworkVariable<int> Song = new NetworkVariable<int>(), Step = `,`public readonly NetworkVariable<int> Song = new NetworkVariable<int>(), Pressed = `],[`Step.Value = 0; Since.Value = G.Now + 1.6; WrongRpc();`,`Pressed.Value = 0; Since.Value = G.Now + 1.6; WrongRpc(); G.ServerSay("Wrong button. Watch the lamps and start again.");`]])
import fs from 'fs'
{ const f='st2/Assets/MonsterSuit/Scripts/FloatOrder.cs'; let t=fs.readFileSync(f,'utf8'); t=t.replace(/\bStep\.Value\b/g,'Pressed.Value'); fs.writeFileSync(f,t) }
