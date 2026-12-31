import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Art.cs',[['{ "floor wood", T("wood_floor_worn", 2.4f, "6a4e36") },','{ "floor wood", T("wood_floor_worn", 2.4f, "6a4e36") }, { "floor rubbed", T("concrete_floor_painted", 3.8f, "59524a") }, { "floor wood old", T("old_planks_02", 2.3f, "5c4a3a") },']]);
let p=E+'Shell.cs',t=fs.readFileSync(p,'utf8');for(const[r,f]of[['Store','floor rubbed'],['Boiler','floor rubbed'],['Backstage','floor wood old'],['Machines','floor rubbed'],['Cellar','floor rubbed']]){const a=`{ "${r}", S("floor worn",`;if(t.split(a).length!==2)throw r;t=t.replace(a,`{ "${r}", S("${f}",`)}fs.writeFileSync(p,t);
ed(E+'Furnish.cs',[
['Red(-17f, y + 2.6f, 8.85f, 180, 5);\n',`Red(-17f, y + 2.6f, 8.85f, 180, 5);
            // An island of drawers, back to back, and what somebody pulled out of them in a hurry.
            foreach (var z in new[] { 4.4f, 5.52f }) { Cabinet(-16.36f, z, 90, y); Cabinet(-16.84f, z, 270, y); } P("cardboard_box_01", -17.75f, 5.7f, 24, y, 0.85f);
            foreach (var (x, z, a) in new[] { (-17.62f, 4.62f, 12f), (-17.85f, 4.86f, 71f), (-18.12f, 4.4f, 140f), (-17.5f, 5.02f, 38f), (-18.3f, 5.1f, 8f), (-17.95f, 4.12f, 95f), (-15.62f, 5.3f, 52f), (-15.4f, 4.9f, 160f) }) Beam("paper", new Vector3(x, y + 0.0035f, z), new Vector3(0.21f, 0.0014f, 0.297f), Quaternion.Euler(0, a, 0), 0);
`],
['            // Someone was dragged from the hall to the fitting room.\n',`            // Old paint on the floor: where the trucks were loaded, where one walked, and where one kept away from the machines.
            void Mark(float x0, float z0, float x1, float z1, float y = 0) { var a = new Vector3(x0, y + 0.2f, z0); var b = new Vector3(x1, y + 0.2f, z1); float len = Vector3.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(len / 3.3f)); float spin = -Mathf.Atan2(x1 - x0, z1 - z0) * Mathf.Rad2Deg; for (int i = 0; i < n; i++) Decal("Line0", Vector3.Lerp(a, b, (i + 0.5f) / n), Vector3.down, 0.11f, len / n, spin + (i % 2) * 180, 0.95f); }
            void Frame(float x0, float z0, float x1, float z1, float y = 0) { Mark(x0, z0, x1, z0, y); Mark(x0, z1, x1, z1, y); Mark(x0, z0, x0, z1, y); Mark(x1, z0, x1, z1, y); }
            Mark(-10.95f, -20.5f, -10.95f, -17.1f); Mark(-7.05f, -20.5f, -7.05f, -17.1f); Mark(-10.95f, -17.1f, -7.05f, -17.1f); Mark(-10.95f, -19.6f, -8.5f, -17.1f); Mark(-10.2f, -20.5f, -7.05f, -17.35f); Mark(-17.3f, -11.35f, 0.4f, -11.35f); Frame(-6.65f, -17.2f, -4.55f, -15.2f); Frame(-15.25f, -18.3f, -13.15f, -16.5f);
            Frame(15.05f, -11.55f, 18.95f, -9.25f); Frame(-1.62f, 44.38f, 1.62f, 47.62f, -3);
            // Someone was dragged from the hall to the fitting room.
`]]);
