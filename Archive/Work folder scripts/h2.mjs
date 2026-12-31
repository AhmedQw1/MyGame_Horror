import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b] of list){const n=s.split(a).length-1;if(n!==1)throw new Error(f+': '+n+' times: '+a.slice(0,90));s=s.replace(a,()=>b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Editor/Shell.cs',[
[`public static class Shell
    {`,`public static partial class Shell
    {`],
[`X("door", -21, -9, 1.2f), X("staff", -21, -21, 1.2f), X("open", -9, -36, 5f, 4.2f),
        };`,`X("door", -21, -9, 1.2f), X("staff", -21, -21, 1.2f), X("open", -9, -36, 5f, 4.2f),
            // North of the old rooms: the foyer, the theater and everything around it. The rail runs through the five gates.
            X("gate", -7, 23, 2.4f, 3.4f), X("gate", -7, 29, 2.4f, 3.4f), X("gate", 7, 19, 2.4f, 3.6f), X("gate", 7, 23, 2.4f, 3.4f), X("gate", 7, 29, 2.4f, 3.4f),
            X("door", -13.4f, 9, 1.2f), Z("door", -12, 25), X("gate", 22.8f, 13, 2f, 3f), X("gate", 16, 29, 2.4f, 3.2f), Z("door", 12, 26), Z("gate", 12, 45.5f, 2.4f, 3f, 1),
            X("door", -13.5f, 9, 1.2f, 2.2f, 4), Z("door", -12, 30.6f, 1.2f, 2.2f, 4), X("door", -3.5f, 29, 1.2f, 2.2f, 4), X("window", 0, 29, 3f, 1.1f, 5.2f), X("open", 0, 41, 20f, 5.2f, 1),
            // Under the stage.
            Z("arch", 12, 39, 1.5f, 2.2f, -3), Z("door", 12, 44, 1.2f, 2.1f, -3), X("mouth", 0, 38, 1.8f, 1.8f, -2.9f),
            // Out to the scrapyard in the west and the floats in the east.
            Z("door", -22, 16.5f), Z("door", -12, 35), Z("door", 26, 17.5f), Z("door", 22, 45.5f),
        };`],
[`{ "Entry", S("floor tiles", "wall green brick", 1.3f, "wall peeling", "ceiling") },`,`{ "Entry", S("floor tiles", "wall green brick", 1.3f, "wall peeling", "ceiling") },
            { "Theater", S("floor wood", "wall red", 2.6f, "wall peeling", "ceiling concrete", "wood") }, { "Stage", S("floor wood", "wall old brick", 0, "wall old brick", "ceiling sheet") }, { "Backstage", S("floor worn", "wall wood", 1.4f, "wall old brick", "ceiling sheet") }, { "Foyer", S("floor tiles", "wall red", 1.3f, "wall plaster", "ceiling", "wood") },
            { "Heads", S("floor painted", "wall yellow", 1.4f, "wall factory", "ceiling sheet") }, { "Laundry", S("floor wash", "wall tile", 1.9f, "wall plaster", "ceiling concrete") }, { "Film", S("floor lino", "wall wood", 1.1f, "wall plaster", "ceiling", "wood") }, { "Booth", S("floor wood", "wall wood", 1.1f, "wall peeling", "ceiling", "wood") },
            { "Machines", S("floor worn", "wall concrete", 0, "wall concrete", "ceiling concrete") }, { "Hidden", S("floor wood", "wall wood", 1.1f, "wall plaster", "ceiling concrete", "wood") }, { "Cellar", S("floor worn", "wall old brick", 0, "wall old brick", "ceiling concrete") }, { "Cloak", S("floor wood", "wall red", 1.4f, "wall plaster", "ceiling concrete", "wood") },`],
[`("Dye", 4f, 6.4f, 14f, 24f), ("Store", 15f, 17f, -9.6f, -0.4f) };`,`("Dye", 4f, 6.4f, 14f, 24f), ("Store", 15f, 17f, -9.6f, -0.4f), ("Heads", 19.6f, 22f, 14f, 24f), ("Backstage", 36.6f, 38.4f, 15f, 20f), ("Laundry", 16f, 17.6f, -20f, -16f) };
        /// <summary>Holes in floors, and in roofs that lie under a floor: room, true for the roof, from and to on x, from and to on z.</summary>
        static readonly (string room, bool roof, float x0, float x1, float z0, float z1)[] holes = { ("Hall", false, -0.9f, 0.9f, 3.9f, 7.6f), ("Backstage", false, 12.15f, 13.85f, 32.6f, 37.8f), ("Cellar", true, 12.15f, 13.85f, 32.6f, 37.8f), ("Stage", false, -1.2f, 1.2f, 44.8f, 47.2f), ("Machines", true, -1.2f, 1.2f, 44.8f, 47.2f) };
        /// <summary>What is left of a floor or a roof around its hole.</summary>
        static IEnumerable<(float x0, float x1, float z0, float z1)> Left(Map.Room r, bool roof)
        {
            var h = holes.FirstOrDefault(q => q.room == r.name && q.roof == roof); if (h.room == null) { yield return (r.x0, r.x1, r.z0, r.z1); yield break; }
            yield return (r.x0, r.x1, r.z0, h.z0); yield return (r.x0, r.x1, h.z1, r.z1); yield return (r.x0, h.x0, h.z0, h.z1); yield return (h.x1, r.x1, h.z0, h.z1);
        }
        /// <summary>Under the sky, but not in the yard, which has walls of its own.</summary>
        static bool Out(Vector3 p) { var r = Map.At(p); return r == null || r.open && r.name != "Yard"; }`],
[`foreach (var r in Map.rooms) Room(r, skins[r.name]);
            foreach (var g in gaps) if (g.kind != "open") Frame(g);
            Hall(); Rail();`,`foreach (var r in Map.rooms) if (skins.TryGetValue(r.name, out var s)) Room(r, s);
            foreach (var g in gaps) if (g.kind != "open" && g.kind != "mouth") Frame(g);
            Hall(); Rail(); Theater(); Stage(); Backstage(); Under(); Throat(); Film();`],
[`Face(Mat(s.floor), r.Center, Vector3.right * w, Vector3.forward * d, mid, 2);
            Solid("Floor " + r.name, r.Center + Vector3.down * 0.15f, new Vector3(w, 0.3f, d));`,`foreach (var (x0, x1, z0, z1) in Left(r, false)) if (x1 - x0 > 0.01f && z1 - z0 > 0.01f) { var c = new Vector3((x0 + x1) / 2, r.y, (z0 + z1) / 2); Face(Mat(s.floor), c, Vector3.right * (x1 - x0), Vector3.forward * (z1 - z0), mid, 2); Solid("Floor " + r.name, c + Vector3.down * 0.15f, new Vector3(x1 - x0, 0.3f, z1 - z0)); }`],
[`foreach (var (_, a, b, x0, x1) in holes)
            {`,`if (Shell.holes.Any(q => q.room == r.name && q.roof)) { foreach (var (x0, x1, z0, z1) in Left(r, true)) Part(x0, x1, z0, z1); return; }
            foreach (var (_, a, b, x0, x1) in holes)
            {`],
[`bool Open(float u) => Map.At(P(u, (y0 + y1) / 2, -Half)) == null;`,`bool Open(float u) => Out(P(u, (y0 + y1) / 2, -Half));`],
[`float deep = Open(c) && Map.At(P(c, (y0 + y1) / 2, -0.6f)) == null ? 0.4f : 0.19f`,`float deep = Open(c) && Out(P(c, (y0 + y1) / 2, -0.6f)) ? 0.4f : 0.19f`],
[`static void Stairs(Vector3 a, Vector3 b, float w)
        {`,`static void Stairs(Vector3 a, Vector3 b, float w, bool rails = true)
        {`],
[`if (Map.At(a + o * 1.4f + Vector3.up) != null) Handrail(`,`if (rails && Map.At(a + o * 1.4f + Vector3.up) != null) Handrail(`],
[`if (r.name == "Hall" && (at.z > 6.8f)) top = 3.9f;`,`if (r.name == "Hall" && (at.z > 6.8f)) top = 3.9f; if (r.name == "Theater" && at.z < 32f) top = 3.84f;`],
[`if (r.name == "Yard") continue; var l = Body(r.name, all)`,`if (r.open || r.name == "Throat") continue; var l = Body(r.name, all)`],
]);
