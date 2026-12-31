// play test of 2026-12-26, part 2: visor, lights up close, steering, tunnel bank, job paper
import fs from 'fs';
const A='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/',E=A+'Editor/',C=A+'Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
// ---- the road knows its tunnel, so the car does too
ed(C+'Road.cs',[['public const float Before = -300f,','/// <summary>The clown tunnel through the old railway bank: where it is, half its length, half the width of its wall, and how far the foot of the bank reaches.</summary>\n        public const float Tunnel = 674f, TunnelDeep = 6f, TunnelWall = 7.6f, BankFoot = 11.8f;\n        public const float Before = -300f,']]);
ed(E+'Outside.Drive.cs',[['tunnel = 674f,','tunnel = Road.Tunnel,'],['wallHalf = 7.6f,','wallHalf = Road.TunnelWall,'],['deep = 6f;','deep = Road.TunnelDeep;']]);
// ---- the car
ed(C+'Van.cs',[
 // lights
 ['yardly = 1f, headPower','yardly = 1f, headReach = 1f, headPower'],
 ['head.intensity = headPower * power * yardly * (Running ? 1f : 0.72f);','if (lit) { float see = HeadReach(); headReach = Mathf.Lerp(headReach, see, 1f - Mathf.Exp(-(see < headReach ? 16f : 4f) * dt)); } head.intensity = headPower * power * yardly * headReach * (Running ? 1f : 0.72f);'],
 ['        /// <summary>Trees, posts and walls. The car is three circles in a row.</summary>',`        /// <summary>
        /// How strong the headlights may be, from 0 to 1. Light gets four times as strong at half the way, so a post right in front of the car was
        /// a white hole in the picture. The eyes get used to it: the closest thing in the beam says how much is left.
        /// </summary>
        float HeadReach()
        {
            Vector3 at = head.transform.position, f = head.transform.forward; f.y = 0; f.Normalize(); var r = new Vector3(f.z, 0, -f.x); float best = 99f;
            for (int i = -2; i <= 2; i++) { var way = Quaternion.AngleAxis(i * 15f, Vector3.up) * f; if (Physics.Raycast(at, way, out var hit, 9f, ~(1 << 2), QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(transform)) best = Mathf.Min(best, hit.distance * (1f + 0.22f * i * i)); }
            if (OpenAir.Instance != null && at.z < Road.Gate.z + 4f) foreach (var t in OpenAir.Instance.woods.trunks) { float x = t.x - at.x, z = t.z - at.z; if (x * x + z * z > 90f) continue; float ahead = x * f.x + z * f.z, aside = Mathf.Abs(x * r.x + z * r.z) - t.y; if (ahead < 0.05f) continue; aside = Mathf.Max(0, aside) / ahead; if (aside < 1.1f) best = Mathf.Min(best, ahead * (1f + aside * aside * 2.2f)); }
            float s = Along + 2.5f, d = Road.Tunnel - s; if (d > 0 && d < 24f && Mathf.Abs(Road.Side(transform.position, Along)) > Road.TunnelWall - 1f) best = Mathf.Min(best, Mathf.Max(0.3f, d - Road.BankFoot + 2f));
            best = Mathf.Max(0.35f, best); return Mathf.Clamp(best * best / 42f, 0.012f, 1f);
        }

        /// <summary>Trees, posts and walls. The car is three circles in a row.</summary>`],
 // the bank with the tunnel
 ['            if (pos.z < Road.Gate.z - 3f) { var c = Road.At(Along, out var turn);',`            // The railway bank: one way leads through it, and that is the tunnel. Beside it the car stops at the foot of the hill.
            if (Mathf.Abs(Along - Road.Tunnel) < 22f) { Road.At(Along, out var way); Vector3 on = way * Vector3.forward, right = way * Vector3.right; float here = Road.Side(pos, Along); for (int i = -1; i <= 1; i++) { float ds = Along - Road.Tunnel + Vector3.Dot(f, on) * i * 1.32f, side = here + Vector3.Dot(f, right) * i * 1.32f, along = Road.BankFoot + 0.6f - Mathf.Abs(ds), across = Mathf.Abs(side) - (Road.TunnelWall - 0.6f); if (along <= 0 || across <= 0) continue; if (along < across + 1.5f) Out(on * Mathf.Sign(ds), along); else Out(-right * Mathf.Sign(side), across); } }
            if (pos.z < Road.Gate.z - 3f) { var c = Road.At(Along, out var turn);`],
 // steering: calmer, softer at the end, and it comes back to the middle by itself
 ['want = pedals.x * Mathf.Lerp(33f, 6.5f, Mathf.Pow(Mathf.Clamp01(Mathf.Abs(v) / Top), 0.7f));','want = Mathf.Sign(pedals.x) * Mathf.Pow(Mathf.Abs(pedals.x), 1.4f) * Mathf.Lerp(31f, 4.6f, Mathf.Pow(Mathf.Clamp01(Mathf.Abs(v) / Top), 0.6f));'],
 ['angle = Mathf.MoveTowards(angle, want, dt * Mathf.Lerp(85f, 40f, Mathf.Abs(v) / Top));','{ float gap = Mathf.Abs(want - angle), quick = Mathf.Lerp(62f, 20f, Mathf.Clamp01(Mathf.Abs(v) / Top)); angle = Mathf.MoveTowards(angle, want, dt * (mode == Gear.Drive && wheelMan ? quick * Mathf.Clamp(gap / 6f, 0.25f, 1f) : Mathf.Lerp(85f, 40f, Mathf.Abs(v) / Top))); }'],
 // the body on its springs: half as wild
 ['swayV += ((-Pull.y * -0.55f - sway) * 46f - swayV * 6.5f) * dt;','swayV += ((-Pull.y * -0.36f - sway) * 46f - swayV * 8f) * dt;'],['leanV += ((Pull.x * -0.62f - lean) * 42f - leanV * 5.5f) * dt;','leanV += ((Pull.x * -0.38f - lean) * 42f - leanV * 7.5f) * dt;'],
 ['Mathf.Clamp(sway, -7, 7) + n1 * shakeBy * 3.4f, 0, Mathf.Clamp(lean, -9, 9) + n2 * shakeBy * 4f)','Mathf.Clamp(sway, -4.5f, 4.5f) + n1 * shakeBy * 2f, 0, Mathf.Clamp(lean, -5.5f, 5.5f) + n2 * shakeBy * 2.3f)'],['n3 * shakeBy * 0.075f','n3 * shakeBy * 0.05f'],
 ['swayV += hard * 26f; leanV += (Random.value - 0.5f) * hard * 40f;','swayV += hard * 20f; leanV += (Random.value - 0.5f) * hard * 28f;'],
 ['Quaternion.Euler(0, turnNow * 6.2f, 0);','Quaternion.Euler(0, turnNow * SeatPose.Wheel, 0);'],
]);
// ---- the hands hold the wheel and turn with it
ed(C+'SeatPose.cs',[
 ['public const float Up = 0.11f;','public const float Up = 0.11f;\n        /// <summary>How far the steering wheel turns for each degree of the front wheels. The hands go the whole way with it.</summary>\n        public const float Wheel = 2.6f;\n        /// <summary>How far the worse of the two hands is from where it should hold, in meters. For the tests.</summary>\n        public float Gap { get; private set; }'],
 ['float a = h.side * 66f + Mathf.Clamp(turn * 6.2f, -48f, 48f);','float a = h.side * 66f + turn * Wheel;'],
 ['            foreach (var h in hands)\n            {',`            Gap = 0; if (drives && column != null)
            {
                // Arms that are too short for the wheel ended in the air in front of it. So the driver leans in as far as the farther hand needs.
                for (int step = 0; step < 3; step++)
                {
                    float need = 0; foreach (var h in hands) { float a = (h.side * 66f + turn * Wheel) * Mathf.Deg2Rad; var on_ = column.position + column.rotation * new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * (rim + 0.03f); need = Mathf.Max(need, Vector3.Distance(h.arm.top.position, on_) - (h.arm.a + h.arm.b) * 0.95f); }
                    if (need < 0.004f) break; float high = Mathf.Max(0.25f, Vector3.Dot(hands[0].arm.top.position - spine.position, q * Vector3.up)); spine.rotation = Quaternion.AngleAxis(Mathf.Min(16f, need * 1.15f / high * Mathf.Rad2Deg), q * Vector3.right) * spine.rotation;
                }
            }
            foreach (var h in hands)
            {`],
 ['h.arm.end.rotation = Quaternion.LookRotation(point, palm)','if (drives && column != null) Gap = Mathf.Max(Gap, Vector3.Distance(h.arm.end.position, at)); h.arm.end.rotation = Quaternion.LookRotation(point, palm)'],
]);
// ---- the flashlight: a wall in front of your nose is not a lamp
ed(C+'PlayerAvatar.cs',[
 ['if (Riding) far = CabinReach(far); torchReach = Mathf.Lerp(torchReach, Mathf.Lerp(0.07f, 1f, Mathf.Clamp01(far / 8f)), 1f - Mathf.Exp(-6f * dt));','for (int i = 0; i < 4; i++) if (Physics.Raycast(torchPivot.position, torchPivot.rotation * Quaternion.Euler(i < 2 ? i * 18 - 9 : 0, i < 2 ? 0 : i * 18 - 45, 0) * Vector3.forward, out var beside, 4f, ~(1 << 2), QueryTriggerInteraction.Ignore)) far = Mathf.Min(far, beside.distance * 1.25f); if (Riding) far = CabinReach(far); float see = Mathf.Min(Mathf.Lerp(0.07f, 1f, Mathf.Clamp01(far / 8f)), Mathf.Max(0.006f, 0.085f * far * far)); torchReach = Mathf.Lerp(torchReach, see, 1f - Mathf.Exp(-(see < torchReach ? 16f : 6f) * dt));'],
 ['c.order = Keys.Order.IsPressed();','c.order = Keys.Order.IsPressed(); if (Arrival.Instance != null && Arrival.Instance.Reading) c.use = c.useHeld = c.order = c.light = c.drop = false; /* the keys belong to the paper now */'],
]);
// ---- the job paper
ed(C+'Arrival.cs',[
 ['public float PaperUntil { get; set; }','public float PaperUntil { get; set; }\n        /// <summary>True while you hold the job in your hands, and for a moment after you put it back. Otherwise the same press of the key would take it down again.</summary>\n        public bool Reading => PaperUntil > Time.time || Time.time < PaperShut + 0.25f; public float PaperShut { get; set; } = -9f;\n        /// <summary>What the paper says, in plain words.</summary>\n        [TextArea] public string words;'],
 ['PaperUntil = Time.time + 25f; Sfx.Here("paper"); return;','if (!Reading) { PaperUntil = Time.time + 90f; Sfx.Here("paper"); } return;'],
]);
ed(C+'AutoTest.cs',[['if (trip.PaperUntil > Time.time && trip.PaperUntil - Time.time > 22f) return c;','if (trip.PaperUntil > Time.time) { if (trip.PaperUntil - Time.time > 87f) return c; trip.PaperUntil = 0; trip.PaperShut = Time.time; }']]);
ed(E+'Works.Van.cs',[
 ['a.van = van; a.door = staff;','a.words = "PLACE|Hollow & Sons, costume works. Closed for nine years. The lights still come on.|CLIENT|Asked not to be named. Paid before we said yes.|TASK|Go in as the night shift. Finish the open work orders. Be out before six.|EQUIPMENT|Suits supplied by the client. One for each of you.|IN RED, BY HAND|He gave me your sizes. I never sent them."; a.van = van; a.door = staff;'],
 ['van.doors = new[] { "Door front L"',`Visors(van);
            van.doors = new[] { "Door front L"`],
 ['        static void Car()\n        {',`        /// <summary>The sun visors of the model stood with their upper edge in the frame above the windshield. They are taken out and drawn again, folded up flat below the roof.</summary>
        static void Visors(Van van)
        {
            var f = van.body.GetComponent<MeshFilter>(); var mesh = UnityEngine.Object.Instantiate(f.sharedMesh); mesh.name = "Van body"; var p = mesh.vertices; var m = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one) * van.shell.worldToLocalMatrix * f.transform.localToWorldMatrix; int gone = 0;
            bool Visor(int i) { var v = m.MultiplyPoint3x4(p[i]); float x = Mathf.Abs(v.x); return x > 0.25f && x < 0.74f && v.y > 1.778f && v.y < 1.962f && v.z > 1.606f && v.z < 1.768f; }
            for (int s = 0; s < mesh.subMeshCount; s++) { if (van.body.sharedMaterials[s].name != "VanIn") continue; var was = mesh.GetTriangles(s); var keep = new List<int>(); for (int i = 0; i < was.Length; i += 3) if (Visor(was[i]) && Visor(was[i + 1]) && Visor(was[i + 2])) gone++; else { keep.Add(was[i]); keep.Add(was[i + 1]); keep.Add(was[i + 2]); } mesh.SetTriangles(keep, s); }
            const string path = Root + "/Prefabs/Van body.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(mesh, path); f.sharedMesh = mesh; Debug.Log("[MonsterSuit] sun visors: " + gone + " old faces taken out"); if (gone < 24 || gone > 80) Debug.LogError("[MonsterSuit] the sun visors of the car were not found, " + gone + " faces");
            var all = Part("Sun visors", van.shell, () =>
            {
                foreach (var s in new[] { -1, 1 })
                {
                    var q = Quaternion.Euler(-85f, 0, 0); var line = new List<Vector2>(); const float w = 0.215f, h = 0.075f, r = 0.028f; foreach (var (cx, cy, a0) in new[] { (w - r, h - r, 0), (-w + r, h - r, 90), (-w + r, -h + r, 180), (w - r, -h + r, 270) }) for (int k = 0; k <= 4; k++) { float a = (a0 + k * 22.5f) * Mathf.Deg2Rad; line.Add(new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r)); }
                    Board("leather", "leather", new Vector3(s * 0.47f, 1.936f, 1.505f), q, line, 0.018f, 0); Tube("chrome", new[] { new Vector3(s * 0.25f, 1.942f, 1.585f), new Vector3(s * 0.69f, 1.942f, 1.585f) }, 0.006f, 8, 0); foreach (var x in new[] { 0.25f, 0.69f }) Beam("chrome", new Vector3(s * x, 1.952f, 1.585f), new Vector3(0.022f, 0.03f, 0.022f), null, 0);
                }
            });
            foreach (var r in all.GetComponentsInChildren<MeshRenderer>()) { r.renderingLayerMask = Moving; r.lightProbeUsage = LightProbeUsage.BlendProbes; r.shadowCastingMode = ShadowCastingMode.Off; }
        }

        static void Car()
        {`],
]);
