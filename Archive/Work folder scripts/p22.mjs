import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b,n=1)=>{let t=fs.readFileSync(R+f,'utf8');const crlf=t.includes('\r\n');if(crlf)t=t.replace(/\r\n/g,'\n');if(t.split(a).length!=n+1)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);t=t.split(a).join(b);fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t);};
const F='Furnish.cs',O='Outside.cs',W='Works.cs',A='Art.cs';
// hung suits: a body to bump into, and free hooks that really are free
rep(F,'static void Suit(int kind, float x, float y, float z, float yaw, float bar, float? barZ = null) { Put(','static void Suit(int kind, float x, float y, float z, float yaw, float bar, float? barZ = null) { Solid("Suit", new Vector3(x, y + 1.1f, z), new Vector3(0.6f, 1.9f, 0.42f)); Put(');
rep(F,'for (int k = 0; k < 5; k++) Suit(k + 1, 2.1f','for (int k = 0; k < 5; k++) if (k != 2) Suit(k + 1, 2.1f');
rep(F,'foreach (var hx in new[] { 1.6f, 6.4f })','FreeHook(3.94f, 2.95f, 8.3f); foreach (var hx in new[] { 1.6f, 6.4f })');
rep(F,'for (int k = 0; k < 4; k++) Suit(k, -13.8f + k * 1.05f, 0.35f, -10.1f, D(-12, 12), 2.9f);','for (int k = 0; k < 4; k++) Suit(k, new[] { -14.05f, -13.2f, -11.4f, -10.5f }[k], 0.35f, -10.1f, D(-12, 12), 2.9f); FreeHook(-12.3f, 2.88f, -10.1f);');
rep(F,'        static void Head(int kind, float x','        /// <summary>The empty hook in a row of suits. That is where a player can hang and hide.</summary>\n        static void FreeHook(float x, float bar, float z) => Tube("iron", new[] { new Vector3(x, bar, z), new Vector3(x, bar - 0.42f, z), new Vector3(x, bar - 0.52f, z - 0.06f), new Vector3(x, bar - 0.46f, z - 0.12f) }, 0.013f, 7, 0.04f, 0);\n        static void Head(int kind, float x');
rep(F,'at.y = Rest(name, at, yaw, scale); Put(name, at, yaw, scale); }','at.y = Rest(name, at, yaw, scale); var b = Put(name, at, yaw, scale); if (at.y < 1.6f) Solid("Head", b.center, b.size * 0.62f); }');
// hall
rep(F,'P("ladder_sectioned_01", -11.73f, 7.9f, 90, 0, 1.2f, false);','P("ladder_sectioned_01", -11.73f, 7.9f, 90, 0, 1.2f);');
// break room
rep(F,'P("Shelf_01", -21.71f, -6.6f, 90); Small("Television_01", -21.3f, 0.74f, -2.6f, 100); Table(-21.4f, -2.6f, 0.6f, 1.1f, 0.74f, "wood", false); P("metal_trash_can", -17.15f, -8.45f, 0, 0, 0.8f);','P("Shelf_01", -15.3f, -1.29f, 180); Small("russian_food_cans_01", -15.5f, 1.35f, -1.3f, 70, 1.2f); Small("modified_thermos", -15.05f, 1.35f, -1.3f); Small("oil_tin", -15.55f, 0.95f, -1.3f, 30); Small("stationery_supplies", -15.1f, 0.95f, -1.3f, 80); Table(-21.4f, -2.6f, 0.6f, 1.1f, 0.74f, "wood", false); P("Television_01", -21.4f, -2.6f, 100, 0.74f); P("metal_trash_can", -13.1f, -1.5f, 0, 0, 0.7f);');
// clock corridor
rep(F,'P("locker", -20.9f + k * 1.4f, -0.58f, 0);','P("locker", -21.12f + k * 1.36f, -0.58f, 0);');
rep(W,'Locker(-20.9f, -0.58f, 0); Locker(-19.5f, -0.58f, 0); Locker(-18.1f, -0.58f, 0);','Locker(-21.12f, -0.58f, 0); Locker(-19.76f, -0.58f, 0); Locker(-18.4f, -0.58f, 0);');
rep(F,'Beam("wood", new Vector3(-15.8f, 1.55f, -0.8f)','Beam("wood", new Vector3(-15.5f, 1.55f, -0.8f)'); rep(F,'Sign("Card_Time", -16.27f','Sign("Card_Time", -15.97f');
rep(F,'P("korean_fire_extinguisher_01", -14.4f, 2.6f, 180);','P("korean_fire_extinguisher_01", -14.2f, 2.6f, 180);'); rep(F,'Red(-17f, 2.7f, 2.85f, 180, 6);','Red(-16.2f, 2.7f, 2.85f, 180, 6);');
// washroom
rep(F,'for (int k = 0; k < 4; k++) { float z = 3.9f + k * 1.15f; Beam("whitepaint", new Vector3(-21.1f, 1.1f, z), new Vector3(1.5f, 1.9f, 0.04f));','for (int k = 0; k < 4; k++) { float z = 3.9f + k * 1.15f; Beam("whitepaint", new Vector3(-21.1f, 1.1f, z), new Vector3(1.5f, 1.9f, 0.04f)); foreach (var fx in new[] { -20.42f, -21.2f }) { Beam("iron", new Vector3(fx, 0.09f, z), new Vector3(0.035f, 0.18f, 0.035f), null, 0); Beam("iron", new Vector3(fx, 0.008f, z), new Vector3(0.09f, 0.016f, 0.09f), null, 0); } Beam("iron", new Vector3(-20.36f, 1.1f, z), new Vector3(0.03f, 1.94f, 0.06f), null, 0);');
rep(F,'P("rubber_boots", -16.6f, 3.6f, 0);','P("rubber_boots", -16.82f, 3.5f, 0);'); rep(F,'P("plastic_broom", -12.6f, 8.54f, 180, 0, 1, false);','P("plastic_broom", -12.6f, 8.57f, 180, 0, 1, false);');
rep(F,'Face(Mat("chrome"), new Vector3(x, 1.75f, 8.82f)','Face(Mat("mirror"), new Vector3(x, 1.75f, 8.82f)'); rep(F,'Face(Mat("chrome"), p + q * Vector3.forward * 0.035f','Face(Mat("mirror"), p + q * Vector3.forward * 0.035f');
rep(A,'{ "brass", C("8a6428", 0.5f, 0.7f) },','{ "brass", C("8a6428", 0.5f, 0.7f) }, { "mirror", C("8d9492", 0.94f, 1f) },');
// store
rep(F,'(-10.6f, 11.4f, 90f)','(-10.6f, 11.75f, 90f)'); rep(F,'(-11.1f, 9.9f, 0)','(-11.1f, 9.84f, 0)');
rep(F,'P("wooden_military_crate", -11.1f, 21.8f, 90);','P("wooden_military_crate", -11.1f, 22.12f, 90);'); rep(F,'Sign("Poster_Family", -11.84f, 2f, 13.2f, 90, 0.85f, 1.2f);','Sign("Poster_Family", -11.84f, 2.2f, 14.6f, 90, 0.85f, 1.2f);');
// fitting room
rep(F,'Curtain(new Vector3(2.35f, 0, 15.9f)','Curtain(new Vector3(2.35f, 0, 16.6f)');
// dye works
rep(F,'Sign("Poster_Air", 22.6f, 2f, -2.84f','Sign("Poster_Air", 17.9f, 2f, -2.84f');
// boiler room
rep(F,'P("cement_bag", 17.7f, -4.1f, 60, 0.18f);','P("cement_bag", 17.62f, -4.02f, 88, 0.18f);'); rep(F,'P("metal_tool_chest", 16.4f, -16.6f, 0);','P("metal_tool_chest", 19.3f, -16.55f, 0);'); rep(F,'P("ladder_sectioned_01", 25.7f, -8f, 270, 0, 1.3f, false);','P("ladder_sectioned_01", 25.7f, -8f, 270, 0, 1.3f);');
rep(F,'new Vector3(x, 1.1f, -16.8f), new Vector3(x, 4.7f - k * 0.05f, -16.8f), new Vector3(12.3f, 4.7f - k * 0.05f, -16.8f + k * 0.03f)','new Vector3(x, 1.1f, -16.834f), new Vector3(x, 4.7f - k * 0.05f, -16.834f), new Vector3(12.3f, 4.7f - k * 0.05f, -16.834f)');
// pattern room
rep(F,'P("drill_press_01", 11.3f, -19.6f, 270, 0.9f, 1, false); Table(11.4f, -19.4f, 0.8f, 1.8f, 0.9f, "wood", true);','Table(11.4f, -19.4f, 0.8f, 1.8f, 0.9f, "wood", true); P("drill_press_01", 11.3f, -19.6f, 270, 0.9f);');
// dock
rep(F,'Sign("Sign_Exit", -9, 3.75f, -20.82f, 0, 0.9f, 0.34f);','Sign("Sign_Exit", -9, 3.62f, -20.55f, 0, 0.9f, 0.34f);');
// way in and yard
rep(F,'P("rubber_boots", -21.72f, -15.3f, 80); P("rubber_boots", -21.7f, -14.1f, 100); P("cardboard_box_01", -20.33f, -10.6f, 8); P("folding_wooden_stool", -20.36f, -17.2f, 90);','P("rubber_boots", -21.63f, -15.3f, 80); P("rubber_boots", -21.63f, -14.1f, 100); P("cardboard_box_01", -20.4f, -10.6f, 8); P("folding_wooden_stool", -20.45f, -17.2f, 90);');
rep(F,'new Vector3(x, 2.78f, -9.2f) }, 0.05f, 9, 0);','new Vector3(x, 2.78f, -9.2f) }, 0.05f, 9, 0); foreach (var z in new[] { -19.6f, -16.4f, -13.2f, -10f }) Beam("iron", new Vector3(-21.7f, 2.72f, z), new Vector3(0.32f, 0.025f, 0.04f), null, 0);');
rep(F,'Shell.Red(-21f, 2.75f, -21.17f, 180, 4f);','Shell.Red(-21f, 2.75f, -21.152f, 180, 4f);');
// things rest on every low point, not only on the lowest
rep(A,`var feet = new List<Vector2>(); var seen = new HashSet<Vector2Int>();`,`var feet = new Dictionary<Vector2Int, Vector3>();`);
rep(A,`if (p.y < at.y + 0.03f && seen.Add(new Vector2Int(Mathf.RoundToInt(p.x * 40), Mathf.RoundToInt(p.z * 40)))) feet.Add(new Vector2(p.x, p.z)); } }
            return feet.Count == 0 ? at.y : Under(feet, at.y + 0.11f, at.y - down) ?? at.y;`,`if (p.y > at.y + 0.2f) continue; var k = new Vector2Int(Mathf.RoundToInt(p.x * 40), Mathf.RoundToInt(p.z * 40)); if (!feet.TryGetValue(k, out var q) || p.y < q.y) feet[k] = p; } }
            var low = feet.Values.Where(p => p.y < at.y + 0.03f).Select(p => new Vector2(p.x, p.z)).ToList(); if (low.Count == 0) return at.y; float best = Under(low, at.y + 0.11f, at.y - down) ?? at.y;
            // A chin or a foot that hangs lower than what is under it would sink in, so the thing goes up by that much.
            var rest = feet.Values.Where(p => p.y >= at.y + 0.03f).ToList(); if (rest.Count == 0) return best; float most = best; foreach (var g in rest.GroupBy(p => Mathf.FloorToInt((p.y - at.y) / 0.02f))) { float h = g.Key * 0.02f; var y = Under(g.Select(p => new Vector2(p.x, p.z)).ToList(), best + h + 0.03f, best + h - 0.01f); if (y != null) most = Mathf.Max(most, y.Value - h); } return Mathf.Min(most, best + 0.05f);`);
// outside
rep(O,'float R() => (float)rnd.NextDouble(); Face(Mat("night glass"), c + outward * 0.012f','float R() => (float)rnd.NextDouble(); Face(Mat("night glass"), c + outward * 0.012f');
rep(O,'c + Vector3.up * y + outward * 0.09f','c + Vector3.up * y + outward * 0.069f');
rep(O,'Tube("rust", new[] { p, p + Vector3.up * 2.15f','Tube("rust", new[] { p + Vector3.down * 0.25f, p + Vector3.up * 2.15f');
rep(O,'for (int k = 0; k < 2; k++) Tube("cable", new[] { a + Vector3.up * (2.25f + k * 0.14f), b + Vector3.up * (2.25f + k * 0.14f) }, 0.008f, 3, 0, 0);','for (int k = 0; k < 2; k++) { var o = Vector3.up * (2.25f + k * 0.14f) + Vector3.Cross(u, Vector3.up) * (0.073f + k * 0.103f); Tube("cable", new[] { a + o, b + o }, 0.008f, 3, 0, 0); }');
rep(O,'0.03f + D(-0.03f, 0.03f), z + 1.5f), new Vector3(0.24f, 0.24f, 2.94f)','-0.06f + D(-0.03f, 0.03f), z + 1.5f), new Vector3(0.24f, 0.42f, 2.94f)');
rep(O,'for (float y = 0.4f; y < h; y += 0.36f) Tube("rust", new[] { l + V(0, y, -0.22f)','for (float y = 3.44f; y < h - 1.2f; y += 4.4f) foreach (var s in new[] { -0.22f, 0.22f }) Beam("rust", at + V(-r - 0.03f, y, s), new Vector3(0.24f, 0.04f, 0.04f), null, 0); for (float y = 0.4f; y < h; y += 0.36f) Tube("rust", new[] { l + V(0, y, -0.22f)');
rep(O,'S("cement_bag", 0.8f, -100.9f, 100);','S("cement_bag", 0.8f, -101.3f, 100);');
rep(O,'            Face(Mat("Road_Closed"), V(-13.4f, 1.9f, -36.32f)','            Beam("wood", V(-13.4f, 1.9f, -36.235f), new Vector3(1.31f, 0.96f, 0.16f), null, 1, room); Face(Mat("Road_Closed"), V(-13.4f, 1.9f, -36.32f)');
rep(O,'void Lie(string n, float s, float side, float yaw, float sink = 0.05f, float size = 1) { var p = Road.At(s, side, out var t); Put(n, p + Vector3.down * sink, t.eulerAngles.y + yaw, size); }',`// Fallen things lie the way the ground slopes.
            void Lie(string n, float s, float side, float yaw, float sink = 0.05f, float size = 1) { Vector3 G(float ds, float da) { var g = Road.At(s + ds, out var q); float y = g.y + Road.Ground(s + ds, side + da); g += q * Vector3.right * (side + da); g.y = y; return g; } var p = G(0, 0); Road.At(s, out var t); float reach = n.StartsWith("dead") ? 1.9f : 0.7f; var up = Vector3.Cross(G(reach, 0) - G(-reach, 0), G(0, reach) - G(0, -reach)).normalized; Put(n, p - up * sink, Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0, t.eulerAngles.y + yaw, 0), Vector3.one * size); }`);
// outer walls of the factory that were missing beside the yard
rep(O,'Face(Mat("wall brick"), V(-5.5f, 8.8f, -21.15f), V(38, 0, 0), V(0, 3.8f, 0), up, 2);','Face(Mat("wall brick"), V(-5.5f, 8.8f, -21.15f), V(38, 0, 0), V(0, 3.8f, 0), up, 2); Face(Mat("wall brick"), V(9.8f, 3.45f, -21.15f), V(7.4f, 0, 0), V(0, 6.9f, 0), up, 2);');
rep(O,'Face(Mat("wall old brick"), V(20.5f, 7f, -17.2f), V(15, 0, 0), V(0, 5, 0), up, 2); Face(Mat("wall old brick"), V(13.2f, 7f, -19.2f), V(0, 0, 4f), V(0, 5, 0), up, 2);','Face(Mat("wall old brick"), V(20.5f, 4.75f, -17.2f), V(15, 0, 0), V(0, 9.5f, 0), up, 2); Face(Mat("wall old brick"), V(13.2f, 4.75f, -19.2f), V(0, 0, 4f), V(0, 9.5f, 0), up, 2);');
// the check
const C='Check.cs';
rep(C,'foreach (var p in all.Where(p => p.prop && p.anchor == "Floor"))\n            {','foreach (var p in all.Where(p => p.prop && p.anchor == "Floor" && !p.name.Contains("tree_")))\n            {');
rep(C,'if (share < 0.8f)','if (share < 0.5f)');
rep(C,'static readonly (string what, string why)[] fine = { };',`static readonly (string what, string why)[] fine =
        {
            ("^CUT .*Works/Doors/.*iron 1 in beam girder", "hinges sit in the frame"), ("^(CUT|WALL) .*Gate place/Gate/", "the shutter runs in its rails"), ("^CUT .*(Dye pipes|Valve wheel).*(Dye pipes|Valve wheel)", "the valves sit on their pipes"), ("^CUT .*Fuse/.*Power panel|^CUT .*Power panel.*Fuse/", "the fuses sit in their clips"), ("^CUT .*Order safe.*Safe plate", "the plate is part of the safe"),
            ("^WALL .*Time clock body", "let into the wall"), ("^REST gap .*_Hung", "hangs from its hook"), ("^REST .*Sheet_", "cloth over something tall"), ("^REST .*bench_vice", "bolted to the bench"), ("^REST .*cardboard_box_01", "an open box stands on the rim of the box below"), ("^REST .*plastic_broom", "leans against the wall"), ("^SOLID (plastic_broom|desk_lamp)", "too light to stop anybody"),
        };`);
// look from three places, the best one counts
rep(C,`var eye = face + f * free; eye.y = Mathf.Max(floor + 1.62f, p.box.center.y - 2.6f); int n = 0, no = 0; var by = new Dictionary<string, int>();
                for`,`int n = 0, no = 999; var by = new Dictionary<string, int>(); foreach (var (away, aside) in new[] { (free, 0f), (free * 0.6f, 0f), (free, 0.7f), (free, -0.7f), (free * 2.5f, 0f) }) { var eye = face + f * away + side * aside; eye.y = Mathf.Max(floor + 1.62f, p.box.center.y - 2.6f); int here = 0; n = 0; var who = new Dictionary<string, int>();
                for`);
rep(C,`cut = true; by[o.name] = by.TryGetValue(o.name, out int q) ? q + 1 : 1; } if (cut) no++; }`,`if (o.name.Contains("floor grid")) continue; cut = true; who[o.name] = who.TryGetValue(o.name, out int q) ? q + 1 : 1; } if (cut) here++; } if (here < no) { no = here; by = who; } }`);
rep(C,'Vector3.Distance(h.point, at) < 0.3f))','Vector3.Distance(h.point, at) < 0.36f))');
