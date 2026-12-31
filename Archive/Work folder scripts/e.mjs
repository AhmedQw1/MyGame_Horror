import fs from 'fs';
const ed=(p,rs)=>{let s=fs.readFileSync(p,'utf8');for(const[a,b]of rs){if(!s.includes(a))throw p+': '+a;s=s.replace(a,()=>b)}fs.writeFileSync(p,s)};
ed('Scripts/Door.cs',[
["public Transform hinge;","public Transform hinge;\n        public float openAngle = 95f;\n        Collider panel;"],
["void Awake() => sound = Synth.Source(gameObject, 14f, 0.8f);","void Awake()\n        {\n            sound = Synth.Source(gameObject, 14f, 0.8f);\n            panel = hinge.GetComponentInChildren<Collider>();\n        }"],
["Open.Value ? 95f : 0f","Open.Value ? openAngle : 0f"],
["            if (IsSpawned) hinge.localRotation","            if (!IsSpawned) return;\n            // An open door never blocks anyone, so nobody gets stuck on it in a chase.\n            panel.enabled = !Open.Value;\n            hinge.localRotation"]]);
ed('Editor/GrayTestBuilder.cs',[
["            d.hinge.localRotation = Quaternion.Euler(0, 95, 0);","            // Doors swing into the rooms and leave the corridor clear.\n            d.openAngle = 95f * (Mathf.Abs(at.x) > 10f ? -Mathf.Sign(at.x) : Mathf.Sign(at.x + at.z));\n            d.hinge.localRotation = Quaternion.Euler(0, d.openAngle, 0);"],
["new Vector3(-4.5f + i * 3f, 0.05f, -7.2f)","new Vector3(i % 2 == 0 ? -0.6f : 0.6f, 0.05f, i < 2 ? -7.3f : -8.3f)"]]);
ed('Scripts/GameDirector.cs',[["            BuildNavMesh();\n        }","            Synth.Prepare();\n            BuildNavMesh();\n        }"]]);
ed('Scripts/Synth.cs',[["        static void WaltzFill","        /// <summary>Makes every sound up front, so the first scare does not stutter.</summary>\n        public static void Prepare()\n        {\n            _ = Waltz; _ = Thud; _ = Step; _ = Drone; _ = Scream; _ = Tear; _ = Heart; _ = Creak;\n        }\n\n        static void WaltzFill"]]);
