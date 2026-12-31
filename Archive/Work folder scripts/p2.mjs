import fs from 'fs';
const M='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/';
const ed=(p,rs)=>{p=M+p;let s=fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of rs){if(!s.includes(a))throw p+': '+a;s=s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Editor/GrayTestBuilder.cs',[
["            director.hush = MakeHush(","            director.cases = new[]\n            {\n                MakeCase(director.jars[1], 180f, glass, prop),\n                MakeCase(director.jars[2], 180f, glass, prop, new Vector3(12f, 1.2f, -8.72f), new Vector3(17.72f, 1.2f, -2f)),\n            };\n            director.dummy = MakeDummy();\n            director.hush = MakeHush("],
["            var lamp = new GameObject(\"Lantern\")",`            // The zipper is on the back, where only friends can see it.
            var shirt = Mat("Shirt", new Color(0.86f, 0.83f, 0.76f));
            p.zips = new[] { Zip(p.bodies[0], 0.82f, -0.375f, 0.5f, shirt), Zip(p.bodies[1], 1.05f, -0.315f, 0.6f, shirt), Zip(p.bodies[2], 0.98f, -0.205f, 0.5f, shirt), Zip(p.bodies[3], 0.92f, -0.49f, 0.34f, shirt) };
            p.people = new[]
            {
                Person(go.transform, "Runner person", 0.86f, 0.34f, new Color(0.75f, 0.6f, 0.15f), 0), Person(go.transform, "Thief person", 1f, 0.46f, new Color(0.6f, 0.2f, 0.14f), 1),
                Person(go.transform, "Talker person", 1.1f, 0.32f, new Color(0.08f, 0.09f, 0.13f), 2), Person(go.transform, "Tailor person", 0.82f, 0.38f, new Color(0.45f, 0.3f, 0.5f), 3),
            };
            var lamp = new GameObject("Lantern")`],
["new Vector3(0, 0.78f, -0.56f), new Vector3(0.55f, 0.6f, 0.3f)","new Vector3(0, 0.42f, -0.55f), new Vector3(0.5f, 0.38f, 0.28f)"],
["        static Hush MakeHush(",`        /// <summary>Child 0 is the gap that opens, child 1 is the slider that creeps down.</summary>
        static Transform Zip(GameObject suit, float y, float z, float height, Material shirt)
        {
            var zip = Body("Zip", suit.transform);
            zip.localPosition = new Vector3(0, y, z);
            zip.localScale = new Vector3(1, height, 1);
            Prim(PrimitiveType.Cube, "Gap", zip, Vector3.zero, new Vector3(0.02f, 1f, 1f), shirt).transform.localScale = new Vector3(0.02f, 1f, 1f);
            var gap = zip.GetChild(0);
            Object.DestroyImmediate(gap.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(gap.GetComponent<MeshFilter>());
            Prim(PrimitiveType.Cube, "Shirt", gap, Vector3.zero, new Vector3(1f, 0.96f, 0.05f), shirt);
            Prim(PrimitiveType.Cube, "Slider", zip, new Vector3(0, 0.5f, -0.035f), new Vector3(0.055f, 0.13f, 0.03f), Mat("Zipper", new Color(0.8f, 0.8f, 0.78f)));
            foreach (var s in new[] { -1, 1 })
                Prim(PrimitiveType.Cube, "Seam", zip, new Vector3(s * 0.02f, 0, -0.01f), new Vector3(0.012f, 1f, 0.05f), Mat("Ink", new Color(0.03f, 0.03f, 0.04f)));
            return zip;
        }

        static GameObject Person(Transform parent, string name, float size, float wide, Color cloth, int role)
        {
            var b = Body(name, parent);
            var inner = Body("Shape", b);
            inner.localScale = Vector3.one * size;
            var skin = Mat("Skin", new Color(0.72f, 0.5f, 0.37f));
            var hair = Mat("Hair", new Color(0.1f, 0.07f, 0.05f));
            var m = Mat("Cloth " + role, cloth);
            var white = Mat("Shirt", new Color(0.86f, 0.83f, 0.76f));
            Prim(PrimitiveType.Capsule, "Torso", inner, new Vector3(0, 0.98f, 0), new Vector3(wide, 0.36f, 0.26f), m);
            Prim(PrimitiveType.Sphere, "Head", inner, new Vector3(0, 1.5f, 0), new Vector3(0.24f, 0.29f, 0.26f), skin);
            Prim(PrimitiveType.Sphere, "Hair", inner, new Vector3(0, 1.56f, -0.03f), new Vector3(0.27f, 0.24f, 0.27f), role == 0 ? Mat("Helmet", new Color(0.75f, 0.12f, 0.1f)) : hair);
            foreach (var s in new[] { -1, 1 })
            {
                Prim(PrimitiveType.Sphere, "Eye", inner, new Vector3(s * 0.05f, 1.5f, 0.115f), Vector3.one * 0.03f, hair);
                Prim(PrimitiveType.Capsule, "Arm", inner, new Vector3(s * (wide * 0.5f + 0.06f), 0.95f, 0.02f), new Vector3(0.1f, 0.3f, 0.1f), m);
                Prim(PrimitiveType.Sphere, "Hand", inner, new Vector3(s * (wide * 0.5f + 0.06f), 0.64f, 0.03f), Vector3.one * (role == 1 ? 0.14f : 0.1f), role == 1 ? Mat("Zipper", new Color(0.8f, 0.8f, 0.78f)) : skin);
                Prim(PrimitiveType.Capsule, "Leg", inner, new Vector3(s * 0.1f, 0.36f, 0), new Vector3(0.14f, 0.33f, 0.14f), Mat("Jeans", new Color(0.16f, 0.2f, 0.3f)));
                Prim(PrimitiveType.Cube, "Shoe", inner, new Vector3(s * 0.1f, 0.05f, 0.05f), new Vector3(0.12f, 0.1f, 0.27f), white);
            }
            if (role == 2)
            {
                Prim(PrimitiveType.Cube, "Shirt front", inner, new Vector3(0, 1.08f, 0.12f), new Vector3(0.12f, 0.26f, 0.04f), white);
                Prim(PrimitiveType.Cube, "Bow tie", inner, new Vector3(0, 1.23f, 0.14f), new Vector3(0.14f, 0.05f, 0.03f), Mat("Helmet", new Color(0.75f, 0.12f, 0.1f)));
            }
            if (role == 3)
                for (int i = 0; i < 3; i++) Prim(PrimitiveType.Cube, "Patch", inner, new Vector3(-0.09f + i * 0.09f, 0.86f + (i % 2) * 0.16f, 0.13f), new Vector3(0.09f, 0.09f, 0.02f), Mat("Suit " + PlayerAvatar.RoleNames[i], Color.gray, null, true));
            return b.gameObject;
        }

        static JarCase MakeCase(Jar jar, float yaw, Material glass, Material frame, params Vector3[] cranks)
        {
            var go = new GameObject(cranks.Length > 0 ? "Two-player case" : "Locked box");
            var at = jar.transform.position; at.y = 0;
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
            go.AddComponent<NetworkObject>();
            var c = go.AddComponent<JarCase>();
            c.jar = jar;
            // The sides belong to the level, so Mr. Hush walks around them.
            foreach (var s in new[] { -1, 1 })
            {
                Panel(level, at + new Vector3(s * 0.35f, 0.3f, 0), new Vector3(0.04f, 0.6f, 0.7f), glass);
                Panel(level, at + new Vector3(0, 0.3f, s * 0.35f), new Vector3(0.7f, 0.6f, 0.04f), glass);
            }
            c.lid = Body("Lid", go.transform);
            c.lid.localPosition = new Vector3(0, 0.63f, 0.37f);
            Object.DestroyImmediate(Prim(PrimitiveType.Cube, "Top", c.lid, new Vector3(0, 0, -0.37f), new Vector3(0.78f, 0.05f, 0.78f), frame).GetComponent<Collider>());
            Object.DestroyImmediate(Prim(PrimitiveType.Cube, "Lock", c.lid, new Vector3(0, -0.06f, -0.77f), new Vector3(0.14f, 0.14f, 0.05f), Mat("Zipper", new Color(0.8f, 0.8f, 0.78f))).GetComponent<Collider>());
            c.cranks = cranks.Select(MakeCrank).ToArray();
            return c;
        }

        static Crank MakeCrank(Vector3 at)
        {
            var go = new GameObject("Crank");
            // Cranks hang on the nearest outside wall and face the room.
            bool side = Mathf.Abs(at.x) > 17f;
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0, side ? -90f * Mathf.Sign(at.x) : at.z > 0 ? 180f : 0f, 0));
            go.AddComponent<NetworkObject>();
            var c = go.AddComponent<Crank>();
            var brass = Mat("Brass", new Color(0.55f, 0.4f, 0.16f), new Color(0.05f, 0.032f, 0.008f));
            c.wheel = Body("Wheel", go.transform);
            c.wheel.localPosition = new Vector3(0, 0, 0.12f);
            for (int i = 0; i < 3; i++) Prim(PrimitiveType.Cube, "Spoke", c.wheel, Vector3.zero, new Vector3(0.52f, 0.06f, 0.05f), brass).transform.localRotation = Quaternion.Euler(0, 0, i * 60f);
            Prim(PrimitiveType.Sphere, "Handle", c.wheel, new Vector3(0.25f, 0, 0.09f), Vector3.one * 0.1f, brass);
            Prim(PrimitiveType.Cube, "Plate", go.transform, new Vector3(0, 0, 0.03f), new Vector3(0.3f, 0.3f, 0.06f), Mat("Prop", new Color(0.4f, 0.38f, 0.38f)));
            foreach (var k in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(k);
            return c;
        }

        static Dummy MakeDummy()
        {
            var go = new GameObject("Stand-in suit");
            go.AddComponent<NetworkObject>();
            var d = go.AddComponent<Dummy>();
            d.visual = Tailor(go.transform, Mat("Ink", new Color(0.03f, 0.03f, 0.04f)), Mat("Eye", new Color(0.9f, 0.88f, 0.82f)));
            foreach (var k in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(k);
            return d;
        }

        static Hush MakeHush(`],
["static Material Mat(string name, Color c, Color? glow = null)","static Material Mat(string name, Color c, Color? glow = null, bool keep = false)"],
["AssetDatabase.CreateAsset(m, path); }\n            m.SetColor(\"_BaseColor\", c);","AssetDatabase.CreateAsset(m, path); }\n            else if (keep) return m;\n            m.SetColor(\"_BaseColor\", c);"]]);
ed('Scripts/AutoTest.cs',[
["useNow, dropNow, crouch;","useNow, dropNow, crouch, hold, power, suitOff;"],
["use = useNow, drop = dropNow };\n            useNow = dropNow = false;","use = useNow, useHeld = useNow || hold, drop = dropNow, power = power, suitOff = suitOff };\n            useNow = dropNow = power = suitOff = false;"],
["            yield return new WaitForSeconds(12f);\n            float t = 0;",`            yield return new WaitForSeconds(3f);
            float before = me.Suit.Value;
            power = true;
            yield return new WaitForSeconds(0.5f);
            Log("dash on=" + me.PowerOn + " strained=" + (me.Suit.Value < before));
            yield return new WaitForSeconds(52f);
            float t = 0;`],
["            crouch = true;\n            PlayerAvatar friend = null;\n            float t = 0;",`            var gd = GameDirector.Instance;
            power = true;
            yield return HoldOn(me, gd.cases[0], () => gd.cases[0].Open.Value, 40f);
            Log("lock picked=" + gd.cases[0].Open.Value + " silent used=" + (me.PowerCooldown > 0));
            yield return HoldOn(me, gd.cases[1].cranks[0], () => gd.cases[1].Open.Value, 45f);
            Log("two-player case open=" + gd.cases[1].Open.Value);
            Shot("5_case");
            crouch = true;
            PlayerAvatar friend = null;
            float t = 0;`],
["                Go(friend.transform.position);\n                if (me.Target == friend) useNow = true;\n                yield return null;\n            }\n            go = false;","                Go(friend.transform.position);\n                hold = me.Target == friend;\n                yield return null;\n            }\n            go = hold = false;"],
["            Log(\"delivered=\" + gd.Delivered.Value);\n",`            Log("delivered=" + gd.Delivered.Value);
            suitOff = true;
            yield return new WaitForSeconds(1f);
            Log("suit off=" + (me.SuitNow == SuitState.Off));
            t = 0;
            while (me.SuitNow != SuitState.Tight && (t += Time.deltaTime) < 60f) yield return null;
            Log("zipped up by a friend=" + (me.SuitNow == SuitState.Tight));
            t = 0;
            while (gd.State.Value != Phase.Hunt && (t += Time.deltaTime) < 80f) yield return null;
            power = true;
            yield return new WaitForSeconds(1f);
            Log("voice used=" + (me.PowerCooldown > 0));
`],
["            crouch = true;\n        }\n\n        void Go(",`            var gd = GameDirector.Instance;
            PlayerAvatar talker = null;
            foreach (var p in PlayerAvatar.Players) if (p.Role.Value == 2) talker = p;
            t = 0;
            while (talker.SuitNow != SuitState.Off && (t += Time.deltaTime) < 40f) yield return null;
            Go(talker.transform.position + Vector3.forward * 1.5f);
            yield return new WaitForSeconds(1f);
            Shot("6_no_suit");
            yield return HoldOn(me, talker, () => talker.SuitNow == SuitState.Tight, 20f);
            Log("zipped talker=" + (talker.SuitNow == SuitState.Tight));
            yield return HoldOn(me, gd.cases[1].cranks[1], () => gd.cases[1].Open.Value, 45f);
            Log("two-player case open=" + gd.cases[1].Open.Value);
            t = 0;
            while (gd.State.Value == Phase.Party && (t += Time.deltaTime) < 80f) yield return null;
            Go(gd.exitZone.center);
            yield return new WaitForSeconds(5f);
            go = false;
            power = true;
            yield return new WaitForSeconds(1f);
            Log("stand-in placed=" + gd.dummy.Up.Value);
            Shot("7_stand_in");
            crouch = true;
        }

        /// <summary>Walks to something and holds E on it until the goal is met.</summary>
        IEnumerator HoldOn(PlayerAvatar me, Interactable what, Func<bool> done, float limit)
        {
            float t = 0;
            while (!done() && !me.Caught.Value && (t += Time.deltaTime) < limit)
            {
                bool there = me.Target == what;
                Go(what.Point);
                if (there) go = false;
                hold = there;
                yield return null;
            }
            go = hold = false;
        }

        void Go(`],
["start < 100f","start < 160f"]]);
