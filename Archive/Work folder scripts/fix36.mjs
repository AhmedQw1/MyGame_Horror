import fs from 'fs'; let s,F; const open=f=>{F=f;s=fs.readFileSync(F,'utf8')},save=()=>fs.writeFileSync(F,s);
const r=(a,b,n=1)=>{const c=s.split(a).length-1; if(c!==n) console.log('!!',c,'x',a.slice(0,90)); s=s.split(a).join(b)};
const S='proj/Assets/MonsterSuit/Scripts/', E='proj/Assets/MonsterSuit/Editor/';
open(S+'Puppet.cs'); r('        public Transform Head => head;\n','        public Transform Head => head;\n        public TorchArm Arm { get; private set; }\n');
r('            graph = PlayableGraph.Create(name);','            Arm = GetComponent<TorchArm>(); if (Arm != null) Arm.Learn(body);\n            graph = PlayableGraph.Create(name);');
r('            Watch();\n            if (stare','            Watch(); if (Arm != null) Arm.Hold(Time.deltaTime);\n            if (stare'); save();
open(S+'Map.cs'); r('        public static uint Layer(int room)','        /// <summary>Your own body. Your own flashlight does not see it, or your hand would block the light.</summary>\n        public static uint Own => 1u << (rooms.Length + 2);\n        public static uint Layer(int room)'); save();
open(E+'Setup.cs'); s=s.replace('list.arraySize < Map.rooms.Length + 2) list.arraySize = Map.rooms.Length + 2;','list.arraySize < Map.rooms.Length + 3) list.arraySize = Map.rooms.Length + 3;'); save();
open('draft/PlayerAvatar.cs');
r('public Transform torchPivot; public GameObject armsPrefab;','public Transform torchPivot, torchModel; public GameObject armsPrefab; public Material[] tags;');
r('            person.SetActive(!Suit.Value && InPlay); puppet = Suit.Value ? puppets[kind] : puppets[3];\n            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = IsOwner ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On;',
`            person.SetActive(!Suit.Value && InPlay); puppet = Suit.Value ? puppets[kind] : puppets[3];
            // Cap and arm bands have a color for each player, so you know who runs past you.
            foreach (var r in person.GetComponentsInChildren<Renderer>(true)) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) if (System.Array.IndexOf(tags, m[i]) >= 0) m[i] = tags[Number.Value % tags.Length]; r.sharedMaterials = m; }
            foreach (var r in GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = IsOwner ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On; if (IsOwner) r.renderingLayerMask = 1u | Map.Own; }`);
r('            Local = this; Frozen = false; Cam = Camera.main;','            var beam = torch.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(); beam.customShadowLayers = true; beam.shadowRenderingLayers = beam.renderingLayers & ~Map.Own;\n            Local = this; Frozen = false; Cam = Camera.main;');
r('            puppet.crouch = Crouched.Value; var g = GameDirector.Instance;','            puppet.crouch = Crouched.Value; var g = GameDirector.Instance; var arm = puppet.Arm; if (arm != null) { arm.lit = Torch.Value && !Gone; arm.free = Big == null && !Dressing.Value; arm.pitch = Pitch.Value; }');
r('            if (!IsOwner) torchPivot.localRotation = Quaternion.Euler(Pitch.Value, 0, 0);\n','');
r('        void TorchLight(float dt)\n',`        /// <summary>The flashlight goes where the hand is, after the body has moved. For friends the light itself shines from there too.</summary>
        [DefaultExecutionOrder(0)] void LateUpdate()
        {
            if (!IsSpawned || puppet == null || torchModel == null) return; var arm = puppet.Arm; bool on = Torch.Value && !Gone && arm != null; if (torchModel.gameObject.activeSelf != on) torchModel.gameObject.SetActive(on); if (!on) return;
            torchModel.SetPositionAndRotation(arm.Tip, arm.Aim); if (!IsOwner) torchPivot.SetPositionAndRotation(arm.Tip + arm.Aim * Vector3.forward * 0.16f, transform.rotation * Quaternion.Euler(Pitch.Value, 0, 0));
        }

        void TorchLight(float dt)
`); s=s.replace('[DefaultExecutionOrder(0)] void LateUpdate','void LateUpdate'); s=s.replace('    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]\n    public partial class PlayerAvatar','    [DefaultExecutionOrder(50)]\n    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]\n    public partial class PlayerAvatar'); save();
open(E+'Works.cs');
r('me.person = Person("Person", p).gameObject;','me.person = Person("Person", p).gameObject; me.person.AddComponent<TorchArm>(); me.tags = new[] { Mat("PersonTag"), Mat("PersonTag blue"), Mat("PersonTag green"), Mat("PersonTag red") };');
r('me.suits = kinds.Select(q => Person(q, p).gameObject).ToArray();','me.suits = kinds.Select(q => { var sg = Person(q, p).gameObject; sg.AddComponent<TorchArm>().hand = 1.9f; return sg; }).ToArray();'); save();
open(E+'Art.cs'); r('            { "HushApron", T(','            { "PersonTag", T("denim_fabric_03", 0.3f, "a8761e", 0.6f) }, { "PersonTag blue", T("denim_fabric_03", 0.3f, "2c6f8c", 0.6f) }, { "PersonTag green", T("denim_fabric_03", 0.3f, "4d7a2c", 0.6f) }, { "PersonTag red", T("denim_fabric_03", 0.3f, "8f2f28", 0.6f) },\n            { "HushApron", T('); save();
