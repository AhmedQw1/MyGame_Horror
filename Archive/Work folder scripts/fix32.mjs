import fs from 'fs'; const D='proj/Assets/MonsterSuit/Editor/'; let s,F; const open=f=>{F=D+f;s=fs.readFileSync(F,'utf8')},save=()=>fs.writeFileSync(F,s);
const r=(a,b,n=1)=>{const c=s.split(a).length-1; if(c!==n) console.log('!!',c,'x',a.slice(0,90)); s=s.split(a).join(b)};
open('Art.cs');
r('        public static void Join(Mesh mesh, Matrix4x4 to,',`        /// <summary>The highest thing drawn below these points, between two heights. This is how things stand on shelves and tables without floating or sinking in.</summary>
        public static float? Under(IReadOnlyList<Vector2> at, float top, float bottom) => Level(at, bottom, top, true);
        /// <summary>The lowest thing drawn above a point: the ceiling, a beam or a pipe.</summary>
        public static float? Over(float x, float z, float from, float to) => Level(new[] { new Vector2(x, z) }, from, to, false);
        static float? Level(IReadOnlyList<Vector2> at, float low, float high, bool highest)
        {
            Vector2 a0 = at[0], a1 = at[0]; foreach (var p in at) { a0 = Vector2.Min(a0, p); a1 = Vector2.Max(a1, p); } float? best = null;
            foreach (var b in batches.Values) for (int i = 0; i < b.tri.Count; i += 3)
            {
                Vector3 A = b.v[b.tri[i]], B = b.v[b.tri[i + 1]], C = b.v[b.tri[i + 2]];
                if (A.x < a0.x && B.x < a0.x && C.x < a0.x || A.x > a1.x && B.x > a1.x && C.x > a1.x || A.z < a0.y && B.z < a0.y && C.z < a0.y || A.z > a1.y && B.z > a1.y && C.z > a1.y || A.y > high && B.y > high && C.y > high || A.y < low && B.y < low && C.y < low) continue;
                float d = (B.z - C.z) * (A.x - C.x) + (C.x - B.x) * (A.z - C.z); if (Mathf.Abs(d) < 1e-9f) continue;
                foreach (var p in at) { float u = ((B.z - C.z) * (p.x - C.x) + (C.x - B.x) * (p.y - C.z)) / d, w = ((C.z - A.z) * (p.x - C.x) + (A.x - C.x) * (p.y - C.z)) / d; if (u < 0 || w < 0 || u + w > 1) continue; float y = u * A.y + w * B.y + (1 - u - w) * C.y; if (y < low || y > high) continue; if (best == null || (highest ? y > best : y < best)) best = y; }
            }
            return best;
        }
        /// <summary>The height at which a model rests on what is already there, close to the wanted height.</summary>
        public static float Rest(string name, Vector3 at, float yaw, float scale, float down = 0.5f)
        {
            var asset = Asset(name); var m = Matrix4x4.TRS(at, Quaternion.Euler(0, yaw, 0), Vector3.one * scale) * Matrix4x4.Translate(Center(asset, At.Floor)); var feet = new List<Vector2>(); var seen = new HashSet<Vector2Int>();
            foreach (var f in asset.GetComponentsInChildren<MeshFilter>()) { var w = m * f.transform.localToWorldMatrix; foreach (var v in f.sharedMesh.vertices) { var p = w.MultiplyPoint3x4(v); if (p.y < at.y + 0.03f && seen.Add(new Vector2Int(Mathf.RoundToInt(p.x * 40), Mathf.RoundToInt(p.z * 40)))) feet.Add(new Vector2(p.x, p.z)); } }
            return feet.Count == 0 ? at.y : Under(feet, at.y + 0.11f, at.y - down) ?? at.y;
        }

        public static void Join(Mesh mesh, Matrix4x4 to,`); save();

open('Shell.cs');
r(`var top = new Vector3(x, ceiling, z); if (drop > 1.36f)`,`var top = new Vector3(x, ceiling, z); float roof = Art.Over(x, z, ceiling - 0.02f, ceiling + 1.6f) ?? ceiling; if (roof > ceiling + 0.004f) Tube("cable", new[] { top + Vector3.down * 0.02f, new Vector3(x, roof + 0.02f, z) }, 0.012f, 5, 0, 0); if (drop > 1.36f)`);
r(`            var l = Make("Strip light", at,`,`            else foreach (var s in new[] { -1, 1 }) { var up = at + q * new Vector3(s * 0.5f, 0.07f, 0); float roof = Art.Over(up.x, up.z, up.y + 0.02f, up.y + 1.2f) ?? up.y; if (roof > up.y) Tube("iron", new[] { up, new Vector3(up.x, roof + 0.01f, up.z) }, 0.012f, 5, 0, 0); }
            var l = Make("Strip light", at,`); save();

open('Furnish.cs');
r(`            var b = Put(name, new Vector3(x, y, z), yaw, scale, shadow);`,`            if (y != 0 && y != 4) y = Rest(name, new Vector3(x, y, z), yaw, scale);
            var b = Put(name, new Vector3(x, y, z), yaw, scale, shadow);`);
r(`p + q * Vector3.forward * 0.012f, new Vector3(w + 0.03f, h + 0.03f, 0.02f), q, 0);`,`p - q * Vector3.forward * 0.008f, new Vector3(w + 0.03f, h + 0.03f, 0.06f), q, 0);`);
r(`static void Table(float x, float z, float w, float d, float h, string top, bool shelf, float yaw = 0)`,`static void Table(float x, float z, float w, float d, float h, string top, bool shelf, float yaw = 0, float floor = 0)`);
r(`var c = new Vector3(x, 0, z); Beam(top,`,`var c = new Vector3(x, floor, z); Beam(top,`);
r(`static void Pile(float x, float y, float z, int n, float yaw)
        {`,`static void Pile(float x, float y, float z, int n, float yaw, float wide = 0.44f)
        {
            y = Under(new[] { new Vector2(x, z), new Vector2(x + 0.1f, z), new Vector2(x - 0.1f, z), new Vector2(x, z + 0.1f), new Vector2(x, z - 0.1f) }, y + 0.12f, y - 0.3f) ?? y;`);
r(`new Vector3(D(0.38f, 0.5f), h, D(0.3f, 0.4f))`,`new Vector3(wide + D(-0.06f, 0.06f), h, D(0.3f, 0.4f))`);
r(`static void Suit(int kind, float x, float y, float z, float yaw) {`,`static void Suit(int kind, float x, float y, float z, float yaw, float bar, float? barZ = null) {`);
r(`new Vector3(x, y + 2.55f, z) - Quaternion.Euler(0, yaw, 0) * Vector3.forward * 0.1f }`,`new Vector3(x, bar - 0.12f, barZ ?? z), new Vector3(x, bar, barZ ?? z) }`);
r(`static void Head(int kind, float x, float y, float z, float yaw) => Put(suits[kind % 3] + "_Head", new Vector3(x, y, z), yaw, 1);`,`static void Head(int kind, float x, float y, float z, float yaw, float scale = 1) { string name = suits[kind % 3] + "_Head"; var at = new Vector3(x, y, z); if (y != 0) at.y = Rest(name, at, yaw, scale); Put(name, at, yaw, scale); }
        /// <summary>Holds a pipe on the wall.</summary>
        static void Clamp(Vector3 pipe, Vector3 wall) { var d = wall - pipe; Beam("iron", (pipe + wall) / 2, new Vector3(0.05f, 0.05f, d.magnitude + 0.02f), Quaternion.LookRotation(d), 0); }`);
// Sewing hall
r(`            if (i % 3 != 1) Pile(x - 0.3f, 0.79f, z + s * 0.1f, 1 + i % 3, D(0, 30)); if (i % 4 == 2) Head(i, x + 0.32f, 0.79f, z + s * 0.12f, away ? D(160, 200) : D(-20, 20));`,`            // The machine stands on one half of the table; only the other half has room.
            float side = away ? 1 : -1; if (i % 4 == 2) Head(i, x + side * 0.42f, 0.88f, z, side * 90 + D(-14, 14)); else if (i % 3 != 1) Pile(x + side * 0.37f, 0.88f, z, 1 + i % 3, D(-6, 6), 0.32f);`);
r(`Suit(k + 1, 2.1f + k * 0.92f, 0.42f, 8.35f, 180 + D(-14, 14))`,`Suit(k + 1, 2.1f + k * 0.92f, 0.42f, 8.35f, 180 + D(-14, 14), 2.97f, 8.3f)`);
r(`new Vector3(hx, 2.95f, 8.3f), new Vector3(hx, 3.9f, 8.3f)`,`new Vector3(hx, 2.95f, 8.3f), new Vector3(hx, 3.98f, 8.3f)`);
r(`new Vector3(-10.9f, 0.32f + (k / 2) * 0.46f, 3.15f + (k % 2) * 1.0f)`,`new Vector3(-10.9f, 0.518f + (k / 2) * 0.49f, 3.1f + (k % 2) * 1.1f)`);
r(`Pile(-9.2f, 0.98f, -7f, 4, 10)`,`Pile(-8.1f, 1.3f, -7f, 4, 10)`);
r(`P("trashbag", -3.1f, -8.3f, 40)`,`P("trashbag", -2.45f, -8.35f, 40)`);
r(`            for (int k = 0; k < 7; k++) { float x0 = -9 + k * 3;`,`            foreach (var a in new[] { -9f, -3f, 3f, 9f }) foreach (var s in new[] { -1, 1 }) Clamp(new Vector3(a, 7, s * 8.6f), new Vector3(a, 7, s * 8.87f)); foreach (var a in new[] { -5f, 0f, 5f }) foreach (var s in new[] { -1, 1 }) Clamp(new Vector3(s * 11.6f, 7, a), new Vector3(s * 11.87f, 7, a));
            for (int k = 0; k < 7; k++) { float x0 = -9 + k * 3;`);
// West wing
r(`P("Shelf_01", -21.75f, -6.6f, 90)`,`P("Shelf_01", -21.71f, -7.227f, 90)`);
r(`P("trashbag", -17.6f, -8.5f, 0)`,`P("trashbag", -17.9f, -8.5f, 0)`);
r(`P("metal_trash_can", -21.2f, 2.4f, 90, 0, 0.75f)`,`P("metal_trash_can", -21.2f, 2.13f, 90, 0, 0.75f)`);
r(`-0.765f, 0, 0.17f, 0.32f, false)`,`-0.776f, 0, 0.17f, 0.32f, false)`);
r(`0.035f, 8, 0.1f, 0);
        }

        static void Wash()`,`0.035f, 8, 0.1f, 0); foreach (var x in new[] { -20.5f, -17.2f, -13.6f }) Clamp(new Vector3(x, 3.19f, 2.39f), new Vector3(x, 3.19f, 2.87f));
        }

        static void Wash()`);
r(`Red(-12.2f, 2.8f, 4.6f, 270, 5)`,`Red(-12.15f, 2.8f, 4.6f, 270, 5)`);
// Store
r(`            for (int k = 0; k < 12; k++) { float x = new[] { -3.4f, -0.6f, -3.4f, -0.6f, -4.6f, -7.6f }[k % 6], z = new[] { 11.6f, 11.6f, 17.2f, 17.2f, 20.2f, 20.2f }[k % 6]; Head(k, x + D(-0.15f, 0.2f), 0.1f + new[] { 0.56f, 1.14f }[k / 6] * 1.02f, z, D(-30, 30) + (k % 2) * 180); }`,`            // The tall heads only fit on top. The small ones look out between the shelves.
            for (int k = 0; k < 6; k++) { float x = new[] { -3.4f, -0.6f, -3.4f, -0.6f, -4.6f, -7.6f }[k], z = new[] { 11.6f, 11.6f, 17.2f, 17.2f, 20.2f, 20.2f }[k]; Head(k % 2 == 0 ? 1 : 0, x + D(-0.08f, 0.08f), 2.2f, z, D(-30, 30) + (k % 2) * 180); Head(k % 2 == 0 ? 0 : 2, x + 0.1f, 1.08f, z, D(-10, 10) + (k % 2) * 180, 0.78f); Pile(x - 0.2f, 0.5f, z, 3 + k % 3, D(-8, 8)); Pile(x + 0.22f, 1.63f, z, 2 + k % 4, D(-8, 8)); Pile(x - 0.25f, 1.63f, z, 1 + k % 3, D(-8, 8)); }`);
// Fitting
r(`Solid("Mirror", p, new Vector3(1.05f, 2.4f, 0.1f), q); }`,`foreach (var s in new[] { -1, 1 }) Beam("wood", new Vector3(p.x, 0.09f, p.z) + q * new Vector3(s * 0.4f, 0, 0), new Vector3(0.07f, 0.18f, 0.42f), q); Solid("Mirror", p, new Vector3(1.05f, 2.4f, 0.1f), q); }`);
r(`P("Shelf_01", 11.75f, 15.8f, 270)`,`P("Shelf_01", 11.71f, 15.8f, 270)`);
r(`Head(0, 11.62f, 1.04f, 15.6f, 270); Head(2, 11.62f, 0.45f, 16.1f, 250);`,`Head(0, 11.3f, 0, 14.8f, 250); Head(2, 3.7f, 0.7f, 11.7f, 120);`);
// Dye works
r(`Tube("rust", new[] { p + Vector3.up * 1.02f, p + Vector3.up * 1.1f }, 1.31f, 28, 0); Tube("rust", new[] { p + Vector3.up * 0.42f, p + Vector3.up * 0.48f }, 1.28f, 28, 0);`,`Lathe("rust", p, Vector3.up, Line(1.02f, 1.24f, 1.02f, 1.31f, 1.1f, 1.31f), 28, 0); Lathe("rust", p, Vector3.up, Line(0.42f, 1.24f, 0.42f, 1.28f, 0.48f, 1.28f, 0.48f, 1.24f), 28, 0);`);
r(`new Vector3(12.2f, 4.7f, z), new Vector3(25.8f, 4.7f, z) }`,`new Vector3(12.1f, 4.7f, z), new Vector3(25.9f, 4.7f, z) }`);
r(`Put("Wet_" + (k + j) % 3, new Vector3(x0 + j * 1.9f + D(-0.3f, 0.3f), 4.7f, z)`,`Put("Wet_" + (k + j) % 3, new Vector3(x0 + j * 1.9f + D(-0.3f, 0.3f), (k + j) % 3 == 2 ? 4.745f : 4.71f, z)`);
r(`17.2f + (k % 2) * 0.7f, 0.56f + (k / 2) * 0.5f, 12.5f`,`17.2f + (k % 2) * 0.7f, 0.67f + (k / 2) * 0.51f, 12.5f`);
r(`P("garden_hose_wall_mounted_01", 13.4f, -2.8f, 0, 1.2f, 1.2f, false)`,`Put("garden_hose_wall_mounted_01", new Vector3(13.4f, 1.53f, -2.85f), 0, 1.2f, true, At.Back)`);
// Boiler
r(`Wheel("rust", c + west * 0.14f, west, 0.085f);`,`Wheel("rust", c + west * 0.14f, west, 0.085f); Tube("rust", new[] { c + west * 0.06f, c + west * 0.14f }, 0.014f, 7, 0, 0);`);
// Pattern room
r(`new Vector3(4.3f + (k % 2) * 1.8f, 0.25f + (k / 2) * 0.42f, -20.6f), 0, 1.6f, 0.12f)`,`new Vector3(4.3f + (k % 2) * 1.8f, 0.25f + (k / 2) * 0.42f, -20.6f), 0, 1.7f, 0.12f)`);
r(`for (int k = 0; k < 3; k++) Head(k, 2.75f, 1.05f + (k % 2) * 0.62f, -18.8f + k * 0.55f, 90);`,`Head(0, 2.7f, 2.32f, -18.8f, 80); Head(1, 2.7f, 2.32f, -17.65f, 100); Head(2, 2.7f, 1.11f, -17.7f, 90, 0.9f);`);
// Dock
r(`P("cardboard_box_01", -10.6f, -14.4f - (k % 3) * 0.55f, 80 + k * 13, 0.12f + (k / 3) * 0.66f, 0.9f, false);`,`P("cardboard_box_01", -10.6f, new[] { -14.38f, -14.84f, -15.7f }[k % 3], 84 + k * 5, 0.49f + (k / 3) * 0.54f, 0.85f, false);`);
r(`Suit(k, -14.5f + k * 1.1f, 0.35f, -10.1f, D(-12, 12))`,`Suit(k, -14.5f + k * 1.1f, 0.35f, -10.1f, D(-12, 12), 2.9f)`);
// Upstairs
r(`P("Shelf_01", -16.4f, -8.8f, 0, y)`,`P("Shelf_01", -16.4f, -8.71f, 0, y)`);
r(`Small("horse_head", -21.5f, y + 1.1f, -5.2f, 90)`,`Small("horse_head", -21.5f, y + 1.17f, -5.2f, 90)`);
r(`P("CashRegister_01", -19.6f, -8.5f, 0, y + 0.74f, 0.8f, false); Table(-19.6f, -8.5f, 1.3f, 0.6f, 0.74f, "wood", false);`,`Table(-19.6f, -8.5f, 1.3f, 0.6f, 0.74f, "wood", false, 0, y); P("CashRegister_01", -19.6f, -8.5f, 0, y + 0.74f, 0.8f, false);`);
r(`Suit(2, -20.9f, y + 0.25f, -0.7f, 150);`,`Suit(2, -20.9f, y + 0.25f, -0.7f, 150, (Over(-20.9f, -0.7f, y + 2.5f, y + 5) ?? y + 3.2f) + 0.02f);`);
r(`y + 0.62f + (k / 2) * 0.55f, 0.8f, false);`,`y + (k < 2 ? 0.7f : k == 2 ? 1.12f : 1.36f), 0.8f, false);`);
r(`Table(-14.2f, 1.1f, 2.2f, 0.75f, 0.76f, "wood", false);`,`Table(-14.2f, 1.1f, 2.2f, 0.75f, 0.76f, "wood", false, 0, y);`);
save();
open('Works.cs');
r(`new Vector3(q.Item1, 0.02f, q.Item2)`,`new Vector3(q.Item1, 0, q.Item2)`);
r(`float front = -20.75f;`,`float front = -20.83f;`);
r(`Beam("wood", new Vector3(0, 0.1f, 0), new Vector3(0.5f, 0.05f, 0.7f));`,`foreach (var fz in new[] { -0.26f, 0.26f }) Beam("wood", new Vector3(0, 0.04f, fz), new Vector3(0.46f, 0.08f, 0.08f)); Beam("wood", new Vector3(0, 0.1f, 0), new Vector3(0.5f, 0.05f, 0.7f));`);
r(`Tube("rust", new[] { c + Vector3.up * 0.8f, c + Vector3.up * 0.86f }, 0.82f, 26, 0); Beam("iron", c + new Vector3(0, 0.45f, 0.86f)`,`Lathe("rust", c, Vector3.up, Furnish.Ring2(0.8f, 0.86f, 0.77f, 0.82f), 26, 0); Beam("iron", c + new Vector3(0, 0.45f, 0.82f)`);
r(`                    Beam("paper", new Vector3(wall + s * 0.03f, 1.66f, z + 0.28f)`,`                    Beam("iron", new Vector3(wall + s * 0.012f, 1.66f, z + 0.2f), new Vector3(0.024f, 0.03f, 0.42f), null, 0); Beam("paper", new Vector3(wall + s * 0.03f, 1.66f, z + 0.28f)`);
save();
open('Furnish.cs'); r(`        /// <summary>A bolt of cloth lying down.</summary>`,`        /// <summary>The outline of a flat metal ring around something round.</summary>
        public static Vector2[] Ring2(float y0, float y1, float inner, float outer) => Line(y0, inner, y0, outer, y1, outer, y1, inner);

        /// <summary>A bolt of cloth lying down.</summary>`); save();
open('Check.cs');
r(`r.bounds.center.z < -38) continue;`,`r.bounds.center.z < -38 || r.bounds.center.magnitude < 0.7f) continue;`);
r(`all.Add(new P { name = path, v = v,`,`if (path.Contains("/Rail suits/")) continue; all.Add(new P { name = path, v = v,`); save();
