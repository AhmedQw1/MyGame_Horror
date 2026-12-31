import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k){console.log('!!',f+': '+n+' times: '+a.slice(0,110));continue;}s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Editor/Shell.cs',[[`Beam("black", P(at, top + 0.2f, 0.1f), alongX ? new Vector3(long_, 0.36f, 0.5f) : new Vector3(0.5f, 0.36f, long_), null, 3, mid);`,`{ float thick = r.y < 0 ? 0.18f : 0.36f; Beam("black", P(at, top + 0.02f + thick / 2, 0.1f), alongX ? new Vector3(long_, thick, 0.5f) : new Vector3(0.5f, thick, long_), null, 3, mid); }`]]);
edit('Editor/Shell.Show.cs',[[`Tube("iron", new[] { p, p + V(-0.09f, -0.03f, 0) }, 0.012f, 5, 0); }`,`Tube("iron", new[] { p, p + V(-0.12f, -0.03f, 0) }, 0.012f, 5, 0); }`]]);
edit('Editor/Furnish.cs',[[`Small("stationery_supplies", 7.9f, 1f, -12.8f, 10)`,`Small("stationery_supplies", 7.9f, 0.99f, -12.8f, 10)`]]);
edit('Editor/Furnish.Show.cs',[
[`static Lamp Beamer(Vector3 at, Vector3 aim, Color c, float power, float angle, bool shadow = true, Lamp.Kind kind = Lamp.Kind.Main)`,`static Lamp Beamer(Vector3 at, Vector3 aim, Color c, float power, float angle, bool shadow = true, Lamp.Kind kind = Lamp.Kind.Main, float up = 0.24f)`],
[`V(at.x, at.y + 0.24f, at.z) }, 0.012f, 6, 0, 0);`,`V(at.x, at.y + up, at.z) }, 0.012f, 6, 0, 0);`],
[`Beamer(V(-2.2f, 6.1f, -1.4f), V(-0.4f, 2.9f, 3.6f), Styles.Lamp, 60, 46); Beamer(V(2.6f, 6.1f, -1.1f), V(0.6f, 2.2f, 3.6f), Styles.Lamp, 34, 46, false);`,`Beamer(V(-3.1f, 5.7f, -0.2f), V(-0.2f, 2.7f, 3.8f), Styles.Lamp, 95, 62, true, Lamp.Kind.Main, 1.2f); Beamer(V(3.3f, 5.7f, -0.1f), V(0.4f, 2.3f, 3.8f), Styles.Lamp, 55, 62, false, Lamp.Kind.Main, 1.2f); Beamer(V(0, 5.9f, 1.1f), V(0, 1.6f, 3.4f), Styles.Emergency, 34, 74, false, Lamp.Kind.Emergency, 1f);`],
[`Glow("Throat glow", V(0, 1.15f, 4.3f), new Color(1f, 0.16f, 0.1f), 3.4f, 5f, Lamp.Kind.Always);`,`Glow("Throat glow", V(0, 1.15f, 4.3f), new Color(1f, 0.13f, 0.08f), 1.5f, 4.4f, Lamp.Kind.Always);`],
[`Red(5.5f, 4.6f, 48.42f, 180, 5);`,`Red(11.85f, 4.9f, 45.5f, 270, 6);`],
[`Beam("iron", V(x, 0.05f, z), V(0.06f, 0.05f, 0.9f)); for (int k = 0; k < 4; k++) Suit(`,`Beam("iron", V(x, 0.03f, z), V(0.06f, 0.06f, 0.9f)); for (int k = 0; k < 4; k++) Suit(`],
[`new[] { V(24.5f, 0.72f, z), V(25.3f, 0.72f, z) }`,`new[] { V(24.44f, 0.72f, z), V(25.36f, 0.72f, z) }`],
[`(13.5f, 0.74f, 24.02f, 0.44f)`,`(13.5f, 0.72f, 24.02f, 0.44f)`],
[`Put("Wet_" + (k + j) % 3,`,`Put("Wet_" + (k + j) % 2,`],
[`Sign("Paper_Pattern", x, y + h, 40.17f, 0, 0.8f, 0.6f, false)`,`Sign("Paper_Pattern", x, y + h, 40.15f, 0, 0.8f, 0.6f, false)`],
[`S("Cloak", 8.9f, 18.62f, 180, 3.2f);`,`S("Cloak", 5.1f, 18.85f, 180, 2.7f);`],
[`S("Machines", 11.7f, 40.85f, 180, 2.4f); S("Machines", 14.6f, 31.9f, 180, 2f);`,`S("Machines", 12.15f, 34.4f, 90, 2.1f);`],
[`P("ladder_sectioned_01", 12.36f, 39.4f, 90, 0, 1.2f);`,`P("ladder_sectioned_01", 12.36f, 39.2f, 90, 0, 1.2f);`],
[`foreach (var x in new[] { -9.6f, 0f, 9.6f }) Hang(x, 25.9f, 3.6f, 1.36f,`,`foreach (var x in new[] { -9.6f, 0f, 9.6f }) Hang(x, x == 0 ? 24.9f : 25.9f, 3.6f, 1.36f,`],
[`Red(-14f, 2.9f, 9.15f, 0, 5);`,`Red(-14.7f, 2.9f, 9.15f, 0, 5);`],
[`Cabinet(19.7f, 42f, 270, y);`,`Cabinet(19.59f, 42f, 270, y);`],[`P("utility_box_02", 3.4f, 48.7f, 180, y);`,`P("utility_box_02", 3.4f, 48.6f, 180, y);`],[`P("cardboard_box_01", -14.6f, 17.6f, 80, y);`,`P("cardboard_box_01", -14.55f, 17.6f, 80, y);`],
[`Red(-6.6f, 6.4f, 29.15f, 0, 6);`,`Red(-11.85f, 6.3f, 30.6f, 90, 6);`],
[`P("CashRegister_01", -0.9f, 26.4f, 180, 1.1f);`,`P("CashRegister_01", -0.9f, 26.4f, 180, 1.1f, 0.9f);`],
[`y + 0.86f, 1.5f, false);`,`y + 0.86f, 1.1f, false);`],
[`for (int i = 0; i < 3; i++) { float z = 15.2f + i * 2.7f; P("steel_frame_shelves_03", 12.6f, z, 90); for (int k = 0; k < 4; k++) Head(k + i, 12.62f, k < 2 ? 1.18f : 0.55f, z + (k % 2 == 0 ? -0.55f : 0.55f), 90 + D(-20, 20), 0.86f); }`,`// A whole wall of heads that look at whoever comes in.
            foreach (var y in new[] { 0.3f, 1.3f, 2.3f }) { Beam("wood", V(12.52f, y, 19.1f), V(0.7f, 0.05f, 10f)); for (int k = 0; k < 10; k++) if ((k * 5 + (int)(y * 3)) % 7 != 2) Head(k + (int)y, 12.56f, y + 0.12f, 14.6f + k, 90 + D(-14, 14), 0.88f); } foreach (var z in new[] { 14.12f, 17.1f, 20.1f, 22.1f, 24.08f }) foreach (var x in new[] { 12.2f, 12.84f }) Beam("wood", V(x, 1.5f, z), V(0.07f, 3f, 0.07f)); Solid("Shelf", V(12.52f, 1.5f, 19.1f), V(0.72f, 3f, 10f));`],
]);
edit('Editor/Works.Ways.cs',[[`lift.post.localPosition = new Vector3(0, -3f, 0);`,`lift.post.localPosition = new Vector3(0, -3f, 0); lift.post.localScale = new Vector3(1, 3.84f, 1);`]]);
edit('Editor/Check.cs',[[`("^CUT .*Works/Doors/.*iron 1 in beam girder", "hinges sit in the frame"),`,`("^CUT .*Works/Doors/.*iron 1 in beam girder", "hinges sit in the frame"), ("^WALL .*Works/Stage lift/", "the lift goes through the stage floor"),`],
[`n++; var from = Map.Ground(at); if (UnityEngine.AI.NavMesh.SamplePosition(from, out var g, 2.5f, -1)) { UnityEngine.AI.NavMesh.CalculatePath(g.position, home, -1, path); if (path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete) continue; } Found(`,`n++; if (name == "Throat") continue; bool way = false; foreach (var (x, z) in new[] { (0f, 0f), (1.8f, 0f), (-1.8f, 0f), (0f, 1.8f), (0f, -1.8f) }) { if (way) break; if (UnityEngine.AI.NavMesh.SamplePosition(Map.Ground(at + new Vector3(x, 0, z)), out var g, 2.5f, -1)) { UnityEngine.AI.NavMesh.CalculatePath(g.position, home, -1, path); way = path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete; } } if (way) continue; Found(`]]);
