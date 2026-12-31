import fs from 'fs';const D='proj/Assets/MonsterSuit/Editor/',C='proj/Assets/MonsterSuit/Scripts/';
let p=fs.readFileSync(D+'Palace.cs','utf8');
const r=(x,y)=>{if(!p.includes(x))throw 'miss '+x;p=p.replace(x,()=>y)};
const cut=(from,to,by)=>{const i=p.indexOf(from),j=to===null?p.length:p.indexOf(to,i+1);if(i<0||j<0)throw 'cut '+from;p=p.slice(0,i)+by+p.slice(j)};
r('Gameplay(GameDirector director, Material prop, Material wood)','Gameplay(GameDirector director)');
r('Panel(cabinets, c + new Vector3(0, 2.32f, 0), new Vector3(1.35f, 0.08f, 1.4f), prop);','Put("Vitrine", c);\n                Solid("Cabinet back", c + new Vector3(0, 1.2f, 0.72f), new Vector3(1.4f, 2.4f, 0.06f));');
r('            var doorMat = Mat("Door", new Color(0.3f, 0.24f, 0.2f));\n','');r('doorAlongX[i], doorMat);','doorAlongX[i]);');
r('Box("Jar stand", p + Vector3.up * 0.45f, new Vector3(0.5f, 0.9f, 0.5f), wood);','Put("Pedestal", p); Solid("Jar stand", p + Vector3.up * 0.45f, new Vector3(0.5f, 0.9f, 0.5f));');
cut('            var jarMat = ','            director.looseJars','');
p=p.replace(/, jarMat\)/g,')');
r('new Vector3(11.5f, Up + 0.25f, 22f)','new Vector3(11.5f, Up + 1.05f, 22f)');r('new Vector3(31f, Down + 0.25f, 22f)','new Vector3(31f, Down + 1.05f, 22f)');r('new Vector3(0, 0.25f, 20.4f)','new Vector3(0, 1.05f, 20.2f)');
p=p.replace(/glass, prop/g,'glass');
cut('                MakeExit(ExitKind.Front','            };',`                MakeExit(ExitKind.Front, new Vector3(0, 0, -23.8f), 0f), MakeExit(ExitKind.Chute, new Vector3(-29f, 0, 23.8f), 180f), MakeExit(ExitKind.Gate, new Vector3(23.5f, 0, 23.8f), 180f),
`);
p=p.replace(/(MakeWardrobe\([^\n]*?), wood\)/g,'$1)').replace(/(MakeWardrobe\([^;]*?), wood\)/g,'$1)');
cut('            Box("Van yard"','            director.van =',`            Beam("floor cobble", van - Vector3.up * 0.1f, new Vector3(12, 0.2f, 10)); Block(0, -0.2f, -36f, 12, 0.2f, 10);
            foreach (var s in new[] { -1, 1 }) { Beam("brick wall", van + new Vector3(s * 6, 1.6f, 0), new Vector3(0.2f, 3.4f, 10)); Block(s * 6, -0.1f, -36f, 0.2f, 3.4f, 10); Beam("brick wall", van + new Vector3(0, 1.6f, s * 5), new Vector3(12, 3.4f, 0.2f)); Block(0, -0.1f, -36f + s * 5, 12, 3.4f, 0.2f); }
            Put("Van", van + new Vector3(0, 0, 3), 0); Block(0, 0, -33f, 5f, 2.2f, 2f);
`);
cut('            var brass = Mat("Brass"','            director.roomLights','            foreach (var l in all) { l.intensity *= 1.45f; LampModel(l); }\n');
cut('        static Bounds ExitMat(',null,'    }\n}\n');
fs.writeFileSync(D+'Palace.cs',p);

p=fs.readFileSync(D+'GrayTestBuilder.cs','utf8');
cut('        static GameObject MakePlayer()','        static Transform Body(','');
cut('        static void Eye(','        static Mesh SaveMesh(','');cut('        static Mesh SaveMesh(','        // ---------- house','');
cut('        static void WallX(','        static void Box(','');cut('        static void Box(','        static void Panel(','');
r('            foreach (var f in new[] { "Scenes", "Materials", "Prefabs" })','            artMats.Clear(); batches.Clear(); sizes.Clear();\n            foreach (var f in new[] { "Scenes", "Materials", "Prefabs" })');
cut('        /// <summary>Pure black','        static Material Glass()','');
r('new Vector3(0, 1.5f, 9f);','new Vector3(-8f, 1.5f, 10f);');
fs.writeFileSync(D+'GrayTestBuilder.cs',p);

p=fs.readFileSync(C+'Map.cs','utf8');p=p.replace('struct Room','public struct Room').replace('static readonly Room[] rooms','public static readonly Room[] Rooms').replace('in rooms)','in Rooms)');fs.writeFileSync(C+'Map.cs',p);
p=fs.readFileSync(C+'Door.cs','utf8');r('public Transform hinge;','public Transform hinge, hinge2;');r('openAngle = 95f','openAngle = 84f');r('hinge.GetComponentInChildren<Collider>()','GetComponent<Collider>()');
r('            hinge.localRotation = Target;','            hinge.localRotation = Target; hinge2.localRotation = Quaternion.Inverse(Target);');r('Target, 320f * Time.deltaTime);','Target, 320f * Time.deltaTime);\n            hinge2.localRotation = Quaternion.Inverse(hinge.localRotation);');fs.writeFileSync(C+'Door.cs',p);
p=fs.readFileSync(C+'Guest.cs','utf8');r('public Transform visual;','public Transform visual;\n        public Puppet puppet;');r('            visual.localPosition = Vector3.up * Mathf.Abs(Mathf.Sin(bob)) * 0.06f;','            visual.localPosition = Vector3.up * Mathf.Abs(Mathf.Sin(bob)) * (kind == GuestKind.Drape || kind == GuestKind.Aunt ? 0.05f : 0f);\n            puppet.dance = GameDirector.Instance.State.Value == Phase.Party && Feeling.Value == Mood.Calm && kind != GuestKind.Knuckles ? 1f : 0f;\n            // A scared guest throws up their hands. An asking one points.\n            puppet.reach = Feeling.Value == Mood.Alarmed ? 1f : Feeling.Value == Mood.Asking ? 0.45f : 0f;');fs.writeFileSync(C+'Guest.cs',p);
p=fs.readFileSync(C+'Hush.cs','utf8');r('maw, armLeft, armRight;','maw;\n        public Puppet puppet;');cut('            float swing = Mathf','\n            // Wet','');cut('            float reach = Running','        }\n','            puppet.reach = Running.Value ? 1f : 0f;\n');fs.writeFileSync(C+'Hush.cs',p);
p=fs.readFileSync(C+'PlayerAvatar.cs','utf8');r('Crouched.Value ? 0.6f : 1f, dt * 4f), 1);','Crouched.Value ? 0.8f : 1f, dt * 2f), 1);\n            var puppet = puppets[Role.Value + (Suit.Value > 0 ? 0 : 4)];\n            puppet.crouch = Crouched.Value ? 1f : 0f;\n            puppet.carry = CarriedJar != null ? 1f : 0f;');
r('        CharacterController body;','        CharacterController body;\n        readonly Puppet[] puppets = new Puppet[8];');r('            lampPower = lamp.intensity;','            lampPower = lamp.intensity;\n            for (int i = 0; i < 4; i++) { puppets[i] = bodies[i].GetComponent<Puppet>(); puppets[i + 4] = people[i].GetComponent<Puppet>(); }');fs.writeFileSync(C+'PlayerAvatar.cs',p);
