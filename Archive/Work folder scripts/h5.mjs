import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k)throw new Error(f+': '+n+' times: '+a.slice(0,90));s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Scripts/Slide.cs',[[`new Vector3(0, 0.55f, 3.1f), new Vector3(0, 0.2f, 4.5f), new Vector3(0, -1.75f, 6.6f), new Vector3(0.3f, -2.4f, 8.6f), new Vector3(1.6f, -2.5f, 13f),`,`new Vector3(0, 0.55f, 3.1f), new Vector3(0, 0.38f, 3.95f), new Vector3(0, -1.9f, 5.6f), new Vector3(0.25f, -2.42f, 7.6f), new Vector3(1.6f, -2.52f, 13f),`]]);
edit('Editor/Shell.cs',[[`("Hall", false, -0.9f, 0.9f, 3.9f, 7.6f)`,`("Hall", false, -0.9f, 0.9f, 3.9f, 6.1f)`]]);
edit('Editor/Shell.Show.cs',[[`Shaft("black", -0.9f, 0.9f, 3.9f, 7.6f, -0.3f, 0f, V(0, 0.5f, 3));`,`Shaft("black", -0.9f, 0.9f, 3.9f, 6.1f, -0.3f, 0f, V(0, 0.5f, 3));`],
[`foreach (var s in new[] { -1, 1 }) { for (int i = 0; i < 5; i++) Beam("wood", V(s * 9f, 0.1f * (i + 1), 39.2f + 0.33f * (i + 0.5f)), V(1.6f, 0.2f * (i + 1), 0.33f), null, 1, front); Slope(V(s * 9f, 0, 39.1f), V(s * 9f, 1f, 40.86f), 1.6f); }`,`foreach (var s in new[] { -1, 1 }) { for (int i = 0; i < 5; i++) Beam("wood", V(s * 9f, 0.1f * (i + 1), 39.2f + 0.33f * (i + 0.5f)), V(1.6f, 0.2f * (i + 1), 0.33f), null, 1, front); Slope(V(s * 9f, 0, 39.1f), V(s * 9f, 1f, 40.86f), 1.6f); }`],
[`{ Drape("cloth red", V(s * 9.95f, 0, 41.35f), V(s * 7.7f, 0, 41.35f), 1.02f, 6.3f, 0.2f, 0.1f, room); foreach (var z in new[] { 43.2f, 45.0f, 46.9f })`,`{ Drape("cloth red", V(s * 11.8f, 0, 42.3f), V(s * 7.9f, 0, 42.3f), 1.02f, 7.5f, 0.2f, 0.1f, room); foreach (var z in new[] { 43.6f, 47.2f })`],
[`foreach (var z in new[] { 41.35f, 43.2f, 45.0f, 46.9f, 48.55f })`,`foreach (var z in new[] { 42.3f, 43.6f, 45.4f, 47.2f, 48.55f })`],
]);
edit('Editor/Furnish.cs',[
[`public static class Furnish
`,`public static partial class Furnish
`],
[`if (y != 0 && y != 4) y = Rest(`,`if (y != 0 && y != 4 && y != 1 && y != -3) y = Rest(`],
[`Office(); Records(); Yard(); RoomSigns(); Dirt(); Entry();`,`Office(); Records(); Yard(); RoomSigns(); Dirt(); Entry();
            Merry(); Theater(); Stage(); Backstage(); Foyer(); Heads(); Laundry(); Film(); Booth(); Cloak(); Machines(); Hidden(); Throat(); NewSigns();`],
[`{ -4.6f, -2.2f, 0f, 2.2f, 4.6f, 6.8f }) Station(`,`{ -4.6f, 4.6f, 6.8f }) Station(`],
[`{ -4.4f, -2.2f, 1.4f, 4.4f, 6.6f }) Station(`,`{ -4.4f, 4.4f, 6.6f }) Station(`],
[`foreach (var x in new[] { -3.4f, 1.1f, 5.7f }) Hang(x, 3.8f,`,`foreach (var x in new[] { -4.4f, 5.7f }) Hang(x, 3.8f,`],
[`P("plastic_broom", -12.6f, 8.57f, 180, 0, 1, false); P("dustpan", -13.2f, 8.4f, 40, 0, 1, false);`,`P("plastic_broom", -14.72f, 8.57f, 180, 0, 1, false); P("dustpan", -14.36f, 8.3f, 40, 0, 1, false);`],
[`(-7.6f, 20.2f, 0f)`,`(-8.8f, 20.2f, 0f)`],[`-4.6f, -7.6f }[k]`,`-4.6f, -8.8f }[k]`],[`P("throw_pillows_01", -5.8f, 22.3f`,`P("throw_pillows_01", -4.9f, 22.3f`],[`Hang(-6.2f, 18.8f, 4.6f, 1.7f`,`Hang(-4.9f, 18.8f, 4.6f, 1.7f`],
[`new Vector3(5f, 0, 16.4f), new Vector3(5f, 0.22f, 16.4f)`,`new Vector3(4.2f, 0, 16.4f), new Vector3(4.2f, 0.22f, 16.4f)`],[`Disc("cloth red", new Vector3(5f, 0.222f, 16.4f)`,`Disc("cloth red", new Vector3(4.2f, 0.222f, 16.4f)`],[`Solid("Stage", new Vector3(5, 0.11f, 16.4f)`,`Solid("Stage", new Vector3(4.2f, 0.11f, 16.4f)`],[`new Vector3(5 + k * 1.15f, 1.3f,`,`new Vector3(4.2f + k * 1.15f, 1.3f,`],
[`Curtain(new Vector3(6.6f, 0, 18.7f), new Vector3(11.7f, 0, 18.7f)`,`Curtain(new Vector3(8.5f, 0, 18.7f), new Vector3(11.7f, 0, 18.7f)`],[`Hang(5f, 16f, 4.6f, 1.6f, 14, true);`,`Hang(4.2f, 16f, 4.6f, 1.6f, 14, true);`],
[`foreach (var r in Map.rooms) { int n = Mathf`,`foreach (var r in Map.rooms) { if (r.open && r.name != "Yard" || r.name == "Throat") continue; int n = Mathf`],
]);
edit('Editor/Works.cs',[
[`(0.75f, 0.79f, 5f), (-4.7f, 0.79f, 2.6f)`,`(5.95f, 0.79f, 5f), (-4.7f, 0.79f, 2.6f)`],
[`new Vector3(5f, 0.55f, 16.4f), 200)`,`new Vector3(4.2f, 0.55f, 16.4f), 200)`],
[`foreach (var x in new[] { -4.4f, 1.4f, 6.6f }) S(x, 5.95f, 180);`,`foreach (var x in new[] { -4.4f, 6.6f }) S(x, 5.95f, 180);`],
[`S(5f, 14.6f, 0);`,`S(4.2f, 14.4f, 0);`],
[`UnityEngine.Object.DestroyImmediate(wall.gameObject);
        }`,`UnityEngine.Object.DestroyImmediate(wall.gameObject); UnityEngine.Object.DestroyImmediate(deck.gameObject);
        }`],
[`Walkable("Walkable floor", new Bounds(new Vector3(2, 3, -4), new Vector3(60, 14, 70)));`,`var deck = Solid("Deck", new Vector3(0, 0.85f, 46), new Vector3(2.4f, 0.3f, 2.4f)); Walkable("Walkable floor", new Bounds(new Vector3(1, 3, 12), new Vector3(114, 16, 104)));`],
[`i < 17; i++) { var s = Art.Body("Suit "`,`i < 27; i++) { var s = Art.Body("Suit "`],
]);
