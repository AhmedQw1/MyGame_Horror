import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }
// 1. Surfaces that had no picture, and a warning for every look nobody has described.
sub('Editor/Art.cs',[
 ['            { "hazard red", T("rusty_painted_metal", 1.3f, "9a1d12", 0.8f) },','            { "hazard red", T("rusty_painted_metal", 1.3f, "9a1d12", 0.8f) }, { "door green", T("green_metal_rust", 1.9f, "42605a", 0.7f) }, { "door red", T("green_metal_rust", 1.9f, "74302c", 0.7f) }, { "door wood", T("wood_floor_worn", 1.7f, "5a3f29", 0.6f) }, { "felt red", T("curly_teddy_natural", 0.9f, "9a2a2c") }, { "Sheet", T("rough_linen", 0.6f, "a79d88", 0.2f) }, { "CoffeeCart_01_2", C("bdb5a2", 0.4f) },'],
 ['            bool pic = look == null || look.tex != null;','            bool pic = look == null || look.tex != null; if (look == null && !Is("Signs/") && !Is("Characters/") && !Is("Props/")) unknown.Add(key);'],
 ['        public static Material Mat(string key)\n','        /// <summary>Looks that nobody described. They come out as one flat color.</summary>\n        public static readonly SortedSet<string> unknown = new SortedSet<string>();\n        public static Material Mat(string key)\n'],
]);
// 2. Doors with a frame, sunken fields and a real window.
sub('Editor/Works.cs',[
 [`                var holder = Art.Body("Door parts", all); var t = Part("Door " + look + " " + Mathf.RoundToInt(w * 100), holder, () =>
                {
                    float x = w / 2; Beam(look, new Vector3(x, h / 2, 0), new Vector3(w - 0.02f, h - 0.02f, 0.045f)); foreach (var s in new[] { -1f, 1f }) { Beam("iron", new Vector3(x, 0.16f, s * 0.026f), new Vector3(w - 0.08f, 0.26f, 0.008f), null, 0); Beam("iron", new Vector3(x, h - 0.09f, s * 0.026f), new Vector3(w - 0.08f, 0.05f, 0.01f), null, 0); Beam("iron", new Vector3(x, 0.98f, s * 0.026f), new Vector3(w - 0.08f, 0.05f, 0.01f), null, 0); }
                    foreach (var s in new[] { -1f, 1f }) { Beam("black", new Vector3(x, h * 0.76f, s * 0.024f), new Vector3(w * 0.42f, 0.42f, 0.006f), null, 0); for (int i = -2; i <= 2; i++) Beam("iron", new Vector3(x + i * w * 0.08f, h * 0.76f, s * 0.028f), new Vector3(0.008f, 0.42f, 0.006f), null, 0); Tube("brass", new[] { new Vector3(w - 0.11f, 1.04f, s * 0.03f), new Vector3(w - 0.11f, 1.04f, s * 0.08f), new Vector3(w - 0.24f, 1.04f, s * 0.08f) }, 0.011f, 7, 0.01f); Beam("brass", new Vector3(w - 0.11f, 1.02f, s * 0.027f), new Vector3(0.05f, 0.18f, 0.006f), null, 0); }
`,
`                var holder = Art.Body("Door parts", all); var t = Part("Door " + look + " " + Mathf.RoundToInt(w * 100) + " x " + Mathf.RoundToInt(h * 100), holder, () =>
                {
                    // A frame with sunken fields, so that light finds edges on it. The grain of wood runs along each piece.
                    bool timber = look == "door wood"; float x = w / 2, stile = timber ? 0.13f : 0.1f, low = 0.3f, mid = 0.98f, bar = 0.13f, top = 0.13f, in_ = w - 0.02f - stile * 2; var up = Quaternion.Euler(0, 0, 90);
                    foreach (float at in new[] { 0.01f + stile / 2, w - 0.01f - stile / 2 }) Beam(look, new Vector3(at, h / 2, 0), new Vector3(h - 0.02f, stile, 0.05f), up);
                    foreach (var (y, high) in new[] { (0.01f + low / 2, low), (mid, bar), (h - 0.01f - top / 2, top) }) Beam(look, new Vector3(x, y, 0), new Vector3(in_ + 0.02f, high, 0.049f));
                    float f0 = 0.01f + low, f1 = mid - bar / 2, f2 = mid + bar / 2, f3 = h - 0.01f - top; Beam(look, new Vector3(x, (f0 + f1) / 2, 0), new Vector3(f1 - f0 + 0.04f, in_ + 0.02f, 0.028f), up); Beam(look, new Vector3(x, (f2 + f3) / 2, 0), new Vector3(f3 - f2 + 0.04f, in_ + 0.02f, 0.028f), up);
                    // The window: dark wired glass in a frame of its own.
                    float gw = Mathf.Min(w * 0.44f, in_ - 0.1f), gh = Mathf.Min(0.46f, f3 - f2 - 0.16f), gy = (f2 + f3) / 2; Beam("night glass", new Vector3(x, gy, 0), new Vector3(gw, gh, 0.034f), null, 0); foreach (var u in new[] { -1f, 1f }) { Beam("iron", new Vector3(x + u * gw / 2, gy, 0), new Vector3(0.035f, gh + 0.035f, 0.046f)); Beam("iron", new Vector3(x, gy + u * gh / 2, 0), new Vector3(gw + 0.035f, 0.035f, 0.045f)); }
                    foreach (var s in new[] { -1f, 1f })
                    {
                        for (int i = -1; i <= 1; i++) Tube("iron", new[] { new Vector3(x + i * gw * 0.25f, gy - gh / 2, s * 0.02f), new Vector3(x + i * gw * 0.25f, gy + gh / 2, s * 0.02f) }, 0.005f, 6, 0, 0);
                        // A plate where everybody kicks it open, a plate and a lever for the hand.
                        Beam("steel", new Vector3(x, 0.17f, s * 0.027f), new Vector3(w - 0.1f, 0.25f, 0.005f), null, 0); foreach (var u in new[] { -1f, 1f }) foreach (var v in new[] { 0.075f, 0.265f }) Lathe("iron", new Vector3(x + u * (w / 2 - 0.075f), v, s * 0.029f), Vector3.forward * s, Line(0, 0.009f, 0.004f, 0.006f, 0.005f, 0), 7, 0);
                        float k = w - 0.01f - stile / 2; Beam("brass", new Vector3(k, 1.02f, s * 0.0275f), new Vector3(0.052f, 0.21f, 0.006f), null, 0); Tube("brass", new[] { new Vector3(k, 1.055f, s * 0.028f), new Vector3(k, 1.055f, s * 0.082f), new Vector3(k - 0.135f, 1.055f, s * 0.082f) }, 0.0115f, 8, 0.014f); Lathe("black", new Vector3(k, 0.965f, s * 0.0302f), Vector3.forward * s, Line(0, 0.009f, 0.001f, 0.009f, 0.001f, 0), 10, 0);
                    }
`],
]);
// 3. The cellar: the wall is 12 cm nearer than its line.
sub('Editor/Furnish.Cellar.cs',[
 ['Table(-7.52f, 41.4f, 2.1f','Table(-7.47f, 41.4f, 2.1f'],
 ['Beam("wall ply", V(-7.965f, y + 1.52f, 41.4f)','Beam("wall ply", V(-7.866f, y + 1.52f, 41.4f)'],
 ['Put("industrial_pipe_lamp", V(-7.72f, y + 0.86f, 41.28f), 64, 1)','Put("industrial_pipe_lamp", V(-7.66f, y + 0.86f, 41.28f), 64, 1)'],
 ['("sledgehammer_01", 42.02f, 1.42f)','("sledgehammer_01", 42.02f, 1.58f)'],
 ['OnWall(n, -7.948f, y + h, z, 90); Tube("iron", new[] { V(-7.95f, y + h + 0.05f, z - 0.03f), V(-7.915f, y + h + 0.05f, z - 0.03f) }','OnWall(n, -7.849f, y + h, z, 90); Tube("iron", new[] { V(-7.852f, y + h + 0.05f, z - 0.03f), V(-7.815f, y + h + 0.05f, z - 0.03f) }'],
 ['P("metal_tool_chest", -7.66f, 43.1f, 90, y)','P("metal_tool_chest", -7.64f, 43.1f, 90, y)'],
 ['P("utility_box_02", 10.2f, 48.7f, 180, y); Tube("iron", new[] { V(10.2f, y + 1.1f, 48.9f), V(10.2f, top, 48.9f) }','P("utility_box_02", 10.2f, 48.62f, 180, y); Tube("iron", new[] { V(10.2f, y + 1.1f, 48.84f), V(10.2f, top, 48.84f) }'],
 ['P("Barrel_01", -7.6f, 47.0f, 0, y); P("Barrel_02", -7.0f, 47.1f, 40, y)','P("Barrel_01", -7.55f, 47.0f, 0, y); P("Barrel_02", -6.94f, 47.1f, 40, y)'],
 ['P("ladder_sectioned_01", 11.86f, 45.6f, 270, y, 1.05f)','P("ladder_sectioned_01", 11.745f, 45.6f, 270, y, 1.05f)'],
 ['V(-6.3f, y + 1.1f, 48.96f), V(-6.3f, top - 0.02f, 48.96f)','V(-6.3f, y + 1.1f, 48.855f), V(-6.3f, top - 0.02f, 48.855f)'],
 ['foot + q * V(0.035f, 0.78f, 0), foot + q * V(0.05f, 0.98f, 0)','foot + q * V(0.018f, 0.78f, 0), foot + q * V(0.05f, 0.98f, 0)'],
 ['Rope(0.011f, V(x, t + 0.02f, z), V(x, top - 0.02f, z)); if (up[i] > 0.15f) Rope(0.011f, V(x, b - 0.02f, z), V(x, y + 0.02f, z));','Rope(0.011f, V(x, t - 0.01f, z), V(x, top - 0.02f, z)); if (up[i] > 0.15f) Rope(0.011f, V(x, b + 0.01f, z), V(x, y + 0.02f, z));'],
 ['(1, 1.2f, -0.24f, 4f, 0.92f) }) Put(suits[kind] + "_Head", c + V(x, 0.42f, z), yaw, size);','(1, 1.2f, -0.24f, 4f, 0.92f) }) using (Track("swimmer")) Put(suits[kind] + "_Head", c + V(x, 0.42f, z), yaw, size);'],
]);
// 4. Outside: the yard wall from the forest and from the alley, the band's wagon, the moon, the crane's sign, stacked containers.
sub('Editor/Grounds.cs',[
 ['            Outer(red, false, -24.4f, -1, -21.1f, -11.4f, 1, 10.4f, true);','            Outer(red, false, -24, -1, -36.3f, -21.1f, 0, 4.2f, false); Outer(red, false, 6, 1, -36.3f, -21.1f, 0, 4.2f, false); // The yard wall as the path in the forest and the windows of the boiler house see it.\n            Outer(red, false, -24.4f, -1, -21.1f, -11.4f, 1, 10.4f, true);'],
 ['c + V(0, 0.92f, 0), q, Vector3.one * 4, true, At.Origin); Block("Moon"','c + V(0, 0.975f, 0), q, Vector3.one * 4, true, At.Origin); Block("Moon"'],
 ['c + q * V(x, 3.1f, z) }, 0.05f, 8, 0); using (Track("band roof"))','c + q * V(x, 3.185f, z) }, 0.05f, 8, 0); using (Track("band roof"))'],
 ['c + q * V(-0.4f + i * 0.4f, 0.86f, -1.5f + i * 1.4f), 82 + i * 30, 1).center','c + q * new[] { V(-0.4f, 0.86f, -1.5f), V(0, 0.86f, -0.1f), V(-0.55f, 0.86f, 1.2f) }[i], 82 + i * 30, 1).center'],
 ['Furnish.Sign("Sign_Crane", c.x + 0.64f,','Furnish.Sign("Sign_Crane", c.x + 0.62f,'],
]);
sub('Editor/Outside.cs',[['low + i * 2.59f, z + i * 0.2f','low + i * 2.583f, z + i * 0.2f'],['(-25f, 2.588f, -124.6f, 93f, "band green")','(-25f, 2.583f, -124.6f, 93f, "band green")']]);
// 5. Lamps out of the way of the ladder and the curtain.
sub('Editor/Furnish.Show.cs',[['(11.88f, 36.2f, 0f)','(11.88f, 35.0f, 0f)']]);
sub('Editor/Works.Quests.cs',[['(6.6f, -2f, 48.2f)','(2.7f, -2f, 48.3f)'],['On(-1.25f, 1.12f, 1.95f)','On(-1.32f, 1.12f, 2.03f)']]);
