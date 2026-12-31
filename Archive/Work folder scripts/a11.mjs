import fs from 'fs';let p,f;const open=n=>{f='proj/Assets/MonsterSuit/'+n;p=fs.readFileSync(f,'utf8')},save=()=>fs.writeFileSync(f,p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
open('Editor/PalaceArt.cs');
r('        /// <summary>Carpets, windows and pictures. Nothing here blocks anyone.</summary>',`        /// <summary>Big rooms feel dead when only the middle is furnished.</summary>
        static void Fill()
        {
            // Museum and gallery.
            foreach (var x in new[] { 29.8f, 32f }) { Stand("Pedestal", x, 0, -5.1f); On(x < 30 ? "marble_bust_01" : "lion_head", x, 0.9f, -5.1f, 0, 1.2f); }
            Stand("Pedestal", 31.6f, 0, 5.2f); On("concrete_cat_statue", 31.6f, 0.9f, 5.2f, 180, 1.6f);
            foreach (var (x, z) in new[] { (22f, -10.4f), (25.6f, -7.2f), (34.6f, -21f) }) { Stand("Pedestal", x, 0, z); On(x > 30 ? "bull_head" : "marble_bust_01", x, 0.9f, z, x * 40, 1.2f); }
            Stand("Ottoman_01", 32.8f, 0, -13f, 0, 1.1f);
            // The nursery tea party. Nobody remembers who invited the bears.
            Stand("round_wooden_table_01", -24.6f, Up, -11.4f, 0, 0.85f); On("tea_set_01", -24.6f, Up + 0.85f, -11.4f, 40);
            for (int i = 0; i < 4; i++) { float a = i * 90 + 20; var o = Quaternion.Euler(0, a, 0) * Vector3.back * 1.05f; Stand("dining_chair_02", -24.6f + o.x, Up, -11.4f + o.z, a, 0.95f); if (i < 3) On("ItemTeddy", -24.6f + o.x * 0.95f, Up + 0.5f, -11.4f + o.z * 0.95f, a, 1.1f); }
            Stand("wooden_crate_02", -35.2f, Up, -9.4f, 90); Stand("GothicCabinet_01", -20.2f, Up, -0.6f, 180, 0.95f);
            // Observatory and map room.
            for (int i = 0; i < 3; i++) Put("Bookshelf", new Vector3(18.6f, Up, 15f + i * 1.5f), i % 2 * 180);
            Block(18.6f, Up, 16.5f, 0.76f, 2.6f, 4.5f);
            Stand("round_wooden_table_01", 31.5f, Up, 6f, 0, 0.9f); On("book_encyclopedia_set_01", 31.5f, Up + 0.9f, 6f, 30); Stand("ArmChair_01", 33f, Up, 6.6f, -110);
            Stand("sofa_03", -5f, Up, -10.8f, 180); foreach (var x in new[] { -5.4f, 5.4f }) { Put("Bookshelf", new Vector3(x - 0.75f, Up, -23.45f), 90); Put("Bookshelf", new Vector3(x + 0.75f, Up, -23.45f), 90); Block(x, Up, -23.45f, 3f, 2.6f, 0.76f); }
            // Kitchen and dining hall.
            Stand("round_wooden_table_01", -21.2f, 0, 12.6f, 0, 0.95f); On("wicker_basket_01", -21.2f, 0.95f, 12.6f, 30, 1.3f); foreach (var (x, z) in new[] { (-22.4f, 12.9f), (-20.6f, 13.8f) }) Stand("wooden_stool_01", x, 0, z);
            foreach (var z in new[] { 20.4f, 21.3f }) Stand("wine_barrel_01", -35.3f, 0, z); Stand("wooden_crate_02", -35f, 0, 22.8f);
            Stand("Fireplace", -25f, 0, -9.85f, 0, 1f, 0.9f); On("mantel_clock_01", -25f, 1.78f, -9.55f, 0, 1.6f); foreach (var s in new[] { -1, 1 }) Candles(-25f + s * 2.2f, 0, -9.3f);
            // Washroom.
            Stand("Pedestal", -27f, 0, -16.8f, 0, 1.1f); On("concrete_cat_statue", -27f, 1f, -16.8f, 0, 2f); foreach (var x in new[] { -35.3f, -18.7f }) Stand("potted_plant_02", x, 0, -20f, x * 30, 1.6f, 0.5f);
            // Throne room, ballroom and music room.
            foreach (var s in new[] { -1, 1 }) { foreach (var z in new[] { 13.4f, 19.2f }) Candles(s * 2.3f, 0, z, 1.1f); Stand("round_wooden_table_01", s * 10.6f, 0, -7.7f, 0, 0.9f); On("brass_goblets", s * 10.6f, 0.9f, -7.7f, s * 40, 1.1f); On("wine_bottles_01", s * 10.4f, 0.9f, -7.4f, 20); }
            foreach (var z in new[] { -13.4f, -15.4f }) Stand("GreenChair_01", 20.8f, Up, z, 90); Stand("vintage_cabinet_01", 30.4f, Up, -0.7f, 180); Stand("vintage_grandfather_clock_01", 19f, Up, -9f, 90, 1.3f);
            foreach (var x in new[] { 24f, 26f, 28f }) Put("Frame", new Vector3(x, 2.3f, -23.84f), Quaternion.identity, Vector3.one * 1.15f, false, "portrait_" + ((int)x / 2) % 6);
            foreach (var z in new[] { -17f, -11f }) Put("Frame", new Vector3(35.84f, 2.3f, z), Quaternion.Euler(0, -90, 0), Vector3.one * 1.15f, false, "portrait_" + (z < -12 ? 4 : 1));
        }

        /// <summary>Carpets, windows and pictures. Nothing here blocks anyone.</summary>`);
r('Carpet(-4f, 4f, -20f, -14f, Up, "carpet blue");','Carpet(-4f, 4f, -20f, -14f, Up, "carpet blue"); Carpet(24f, 30f, 11f, 17.4f, Up, "carpet blue"); Carpet(-30.4f, -23.6f, -19f, -13f, 0, "carpet blue"); Carpet(24.4f, 29.2f, -21.4f, -16.4f, 0);');
r('            if (roof - top > 0.02f)','            // The light itself hangs a little lower, or the ceiling gets a burnt spot.\n            l.transform.position += Vector3.down * (p.y < 0 ? 0.3f : 0.75f);\n            if (roof - top > 0.02f)');save();
open('Editor/Palace.cs');r('            Dress();','            Fill();\n            Dress();');
r('            director.roomLights = all','            // Fireplaces die with the lamps.\n            foreach (var at in new[] { new Vector3(-11f, 0.8f, -22.9f), new Vector3(-12.9f, Up + 0.8f, 21.4f), new Vector3(-25f, 0.8f, -8.9f) }) L(at.x, at.y, at.z, new Color(1f, 0.45f, 0.16f), 9f, 7f);\n            director.roomLights = all');save();
open('Editor/Art.cs');
r('            m.doubleSidedGI = false;','            m.SetFloat("_BumpScale", key == "ceiling" ? 0.3f : 1f);\n            m.doubleSidedGI = false;');
p=p.replace(/\{ "wainscot pale", T\([^)]*\) \}/,'{ "wainscot pale", T("wood_table_001", 1.5f, "8e8270") }').replace(/("paper blue", T\("[^"]+", [\d.]+f, ")[0-9a-f]{6}/,'$14a5664');save();
