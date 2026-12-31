import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const ed=(p,rs)=>{p=M+p;let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(!s.includes(a))throw p+': '+a;s=s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Scripts/GameDirector.cs',[
["settings.agentSlope = 40f;","settings.agentSlope = 40f;\n            // Players cannot climb onto the side of a staircase, so nobody else may either.\n            settings.agentClimb = 0.3f;"],
["        public bool InExit(Vector3 p)\n        {","        /// <summary>Slack makes up for the server seeing a walking player a little behind where they are.</summary>\n        public bool InExit(Vector3 p, float slack = 0f)\n        {"],
["&& z.Contains(new Vector3(p.x, z.center.y, p.z))) return true;","&& Mathf.Abs(p.x - z.center.x) < z.extents.x + slack && Mathf.Abs(p.z - z.center.z) < z.extents.z + slack) return true;"]]);
ed('Scripts/Jar.cs',[["InExit(at) &&","InExit(at, 1.3f) &&"]]);
ed('Editor/Palace.cs',[
["            Furnish(prop, wood, leaf, stone);","            Furnish(prop, wood, leaf, stone);\n            Dress(wood);"],
["        static void StairFloor(",`        /// <summary>Carpets, windows, paintings and chandeliers. Nothing here blocks anyone.</summary>
        static void Dress(Material wood)
        {
            void Soft(string name, Vector3 at, Vector3 size, Material m)
            {
                var g = Prim(PrimitiveType.Cube, name, level, at, size, m);
                Object.DestroyImmediate(g.GetComponent<Collider>());
                GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.BatchingStatic);
            }
            var carpet = Mat("Carpet", new Color(0.42f, 0.09f, 0.11f));
            var trim = Mat("Carpet trim", new Color(0.62f, 0.46f, 0.2f));
            var tile = Mat("Dance floor", new Color(0.2f, 0.17f, 0.17f));
            var moon = Mat("Window", new Color(0.1f, 0.14f, 0.25f), new Color(0.07f, 0.11f, 0.24f));
            void Carpet(float x0, float x1, float z0, float z1, float y)
            {
                Soft("Carpet trim", new Vector3((x0 + x1) / 2, y + 0.006f, (z0 + z1) / 2), new Vector3(x1 - x0 + 0.24f, 0.012f, z1 - z0 + 0.24f), trim);
                Soft("Carpet", new Vector3((x0 + x1) / 2, y + 0.012f, (z0 + z1) / 2), new Vector3(x1 - x0, 0.012f, z1 - z0), carpet);
            }
            // The red carpet always leads back to the ballroom and the front door.
            Carpet(-1.3f, 1.3f, -21f, -8.6f, 0); Carpet(-1.3f, 1.3f, 12.6f, 19f, 0);
            foreach (var s in new[] { -1, 1 })
            {
                Carpet(s * 16f - 0.9f, s * 16f + 0.9f, -23f, 23f, 0); Carpet(s * 16f - 0.9f, s * 16f + 0.9f, -23f, 23f, Up);
                Carpet(s * 27f - 4f, s * 27f + 4f, 4f - s * 3f, 8f - s * 3f, Up);
            }
            // Checkered dance floor.
            for (int x = -4; x < 4; x++) for (int z = -4; z < 4; z++)
                if (((x + z) & 1) == 0) Soft("Tile", new Vector3(x * 1.5f + 0.75f, 0.007f, z * 1.5f - 0.25f), new Vector3(1.5f, 0.014f, 1.5f), tile);

            // Tall moonlit windows along the outside walls.
            void Window(Vector3 at, bool alongX, float h)
            {
                Vector3 S(float w, float hh, float d) => alongX ? new Vector3(w, hh, d) : new Vector3(d, hh, w);
                Soft("Window", at, S(1.3f, h, 0.04f), moon);
                Soft("Window bar", at, S(0.07f, h, 0.09f), wood);
                foreach (var y in new[] { -0.5f, 0f, 0.5f }) Soft("Window bar", at + Vector3.up * h * y, S(1.5f, 0.09f, 0.1f), wood);
            }
            foreach (var y in new[] { 0f, Up })
            {
                float h = y > 0 ? 2f : 2.8f, mid = y + (y > 0 ? 2.1f : 2.9f);
                foreach (var s in new[] { -1, 1 })
                {
                    foreach (var z in new[] { -20f, -14f, -4f, 1.5f, 9f, 21f }) Window(new Vector3(s * 35.83f, mid, z), false, h);
                    foreach (var x in new[] { -31f, -21f, 20.5f, 32f }) Window(new Vector3(x, mid, s * 23.83f), true, h);
                }
            }

            // Crooked paintings in the corridors and the portrait gallery. Their eyes are part of the frame.
            int n = 0;
            void Painting(Vector3 at, float yaw)
            {
                n++;
                var g = Body("Painting", level);
                g.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, n % 3 == 0 ? 4f : n % 4 == 0 ? -3f : 0f));
                var paint = Mat("Painting " + n % 3, new[] { new Color(0.16f, 0.2f, 0.17f), new Color(0.24f, 0.13f, 0.12f), new Color(0.13f, 0.14f, 0.22f) }[n % 3]);
                Prim(PrimitiveType.Cube, "Frame", g, Vector3.zero, new Vector3(1.1f, 1.45f, 0.06f), Mat("Carpet trim", new Color(0.62f, 0.46f, 0.2f)));
                Prim(PrimitiveType.Cube, "Canvas", g, new Vector3(0, 0, 0.02f), new Vector3(0.92f, 1.27f, 0.06f), paint);
                var face = Mat("Hush Skin", new Color(0.74f, 0.7f, 0.66f), new Color(0.022f, 0.022f, 0.026f));
                Prim(PrimitiveType.Sphere, "Face", g, new Vector3(0, 0.15f, 0.045f), new Vector3(0.3f, 0.42f, 0.03f), n % 5 == 0 ? face : wood);
                if (n % 5 != 0) foreach (var s in new[] { -1, 1 }) Prim(PrimitiveType.Sphere, "Eye", g, new Vector3(s * 0.07f, 0.19f, 0.062f), new Vector3(0.06f, 0.06f, 0.02f), Mat("Eye", new Color(0.9f, 0.88f, 0.82f)));
                foreach (var c in g.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                foreach (Transform t in g) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
            }
            foreach (var y in new[] { 0f, Up })
                foreach (var s in new[] { -1, 1 })
                    foreach (var z in new[] { -21f, -9f, 6f, 10f, 20f }) Painting(new Vector3(s * 17.82f, y + 1.95f, z), -90f * s);
            foreach (var z in new[] { -19.5f, -17f, -14.5f }) { Painting(new Vector3(23.77f, 1.8f, z), -90f); Painting(new Vector3(24.23f, 1.8f, z), 90f); }
            foreach (var z in new[] { -15.5f, -13f, -10.5f }) { Painting(new Vector3(29.77f, 1.8f, z), -90f); Painting(new Vector3(30.23f, 1.8f, z), 90f); }
        }

        static void StairFloor(`],
["            director.roomLights = all.ToArray();",`            // Every lamp hangs on something you can see.
            var brass = Mat("Brass", new Color(0.55f, 0.4f, 0.16f), new Color(0.05f, 0.032f, 0.008f));
            foreach (var l in all)
            {
                l.intensity *= 1.45f;
                bool big = l.range > 13f;
                float r = l.range > 20f ? 1.7f : big ? 0.8f : 0.3f;
                var p = l.transform.position;
                float roof = p.y < 0 ? -Slab : p.y > Up || l.range > 20f ? Up + 4f : Up - Slab;
                Object.DestroyImmediate(Prim(PrimitiveType.Cylinder, "Chain", level, new Vector3(p.x, (p.y + 0.35f + roof) / 2, p.z), new Vector3(0.04f, (roof - p.y - 0.35f) / 2, 0.04f), brass).GetComponent<Collider>());
                Object.DestroyImmediate(Prim(PrimitiveType.Cylinder, "Lamp ring", level, p + Vector3.up * 0.32f, new Vector3(r * 2, 0.03f, r * 2), brass).GetComponent<Collider>());
                for (int i = 0; i < (big ? 8 : 3); i++)
                    Object.DestroyImmediate(Prim(PrimitiveType.Capsule, "Candle", level, p + Vector3.up * 0.44f + Quaternion.Euler(0, i * 360f / (big ? 8 : 3), 0) * Vector3.forward * r * 0.9f, new Vector3(0.07f, 0.11f, 0.07f), Mat("Shirt", new Color(0.86f, 0.83f, 0.76f))).GetComponent<Collider>());
            }
            director.roomLights = all.ToArray();`]]);
