// a test mode that sits down in the car: hands on the wheel, headlights and flashlight up close, the job paper
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',C=S+'st2/Assets/MonsterSuit/Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(C+'Van.cs',[
 ['public float SteerAngle => turnNow;','public float SteerAngle => turnNow; /* only for the tests: how far the front wheels stand to the side */ public static float? TestTurn; public void TestPlace(Vector3 at, float facing) { PlaceRpc(at, facing, 0); transform.SetPositionAndRotation(at, Quaternion.Euler(0, facing, 0)); }'],
 ['            turnNow = Mathf.Lerp(turnNow, steer.Value / 3f, 1f - Mathf.Exp(-14f * dt));','            turnNow = TestTurn ?? Mathf.Lerp(turnNow, steer.Value / 3f, 1f - Mathf.Exp(-14f * dt));'],
]);
ed(C+'PlayerAvatar.Ride.cs',[['        public bool Riding => sat >= 0;','        /// <summary>How far the worse hand is from its place on the steering wheel. For the tests.</summary>\n        public float HandGap => pose != null ? pose.Gap : 0;\n        public bool Riding => sat >= 0;']]);
ed(C+'AutoTest.Scout.cs',[
 ['else if (mode == "bank") Bank();','else if (mode == "bank") Bank(); else if (mode == "seat") yield return SeatTest(cam, old);'],
 ['        /// <summary>Drives at the railway bank from both sides,',`        /// <summary>The flashlight in front of a wall, the hands on the wheel at every turn, and the headlights in front of a tree, a wall and the free road.</summary>
        IEnumerator SeatTest(Camera cam, Camera eyes)
        {
            var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); scout.picture = rt;
            IEnumerator Shot(string name, Vector3? at = null, Quaternion? turn = null)
            {
                for (int i = 0; i < 12; i++) { cam.transform.SetPositionAndRotation(at ?? eyes.transform.position, turn ?? eyes.transform.rotation); yield return null; } scout.Look(9); while (!scout.Ready) yield return null;
                RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); RenderTexture.active = null; var px = tex.GetPixels32(); float sum = 0; int burnt = 0, n = 0; for (int i = 0; i < px.Length; i += 7) { float l = px[i].r * 0.3f + px[i].g * 0.59f + px[i].b * 0.11f; sum += l; n++; if (l > 235) burnt++; } Log("SEAT " + name + " light " + N(sum / n) + " burnt " + N(burnt * 100f / n) + "%"); File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(88));
            }
            me.Torch.Value = true; foreach (var (name, x) in new[] { ("torch_4m", -19.9f), ("torch_2m", -21.8f), ("torch_1m", -22.8f), ("torch_close", -23.3f) }) { me.MoveRpc(new Vector3(x, 0.1f, -17.5f), 270); yield return new WaitForSecondsRealtime(1.2f); yield return Shot(name); } me.Torch.Value = false;
            var van = FindAnyObjectByType<Van>(); if (Arrival.Instance != null) Arrival.Instance.enabled = false; me.transform.position = van.transform.position; van.ServerSeat(me, 0); yield return new WaitForSecondsRealtime(1.5f); float worst = 0;
            foreach (float turn in new[] { 0f, -4, 4, -10, 10, -20, 20, -31, 31 })
            {
                Van.TestTurn = turn; yield return new WaitForSecondsRealtime(0.4f); float gap = 0; for (int i = 0; i < 10; i++) { yield return null; gap = Mathf.Max(gap, me.HandGap); } worst = Mathf.Max(worst, gap); Log("SEAT wheel " + turn + ": hands " + (gap * 100).ToString("0.0") + " cm from the rim"); if (turn < 0 || turn == 4) continue; var q = van.transform.rotation; yield return Shot("wheel_" + turn, eyes.transform.position, eyes.transform.rotation * Quaternion.Euler(14, 0, 0)); if (turn != 10) yield return Shot("driver_" + turn, van.transform.TransformPoint(new Vector3(0.62f, 1.72f, 1.62f)), q * Quaternion.Euler(14, 256, 0));
            }
            Van.TestTurn = 0; Log("SEAT worst hand " + (worst * 100).ToString("0.0") + " cm"); yield return Shot("visor", van.transform.TransformPoint(new Vector3(0, 1.66f, 0.55f)), van.transform.rotation * Quaternion.Euler(-16, 8, 0)); yield return Shot("roof", van.transform.TransformPoint(new Vector3(-2.2f, 2.5f, 3.2f)), van.transform.rotation * Quaternion.Euler(20, 142, 0));
            var road = Road.At(480, -1.4f, out var t0); var tree = OpenAir.Instance.woods.trunks.Where(q => Mathf.Abs(Road.Near(q) - 500) < 40 && Mathf.Abs(Road.Side(q, Road.Near(q))) < 14).OrderBy(q => Mathf.Abs(Road.Side(q, Road.Near(q)))).First(); float s1 = Road.Near(tree), side1 = Road.Side(tree, s1);
            var places = new List<(string, Vector3, float)>(); places.Add(("lamp_road", road, t0.eulerAngles.y)); foreach (float d in new[] { 9f, 5f, 3.4f }) { var p = Road.At(s1 - d, side1 * 0.98f, out var t1); var to = tree - p; places.Add(("lamp_tree_" + d, p, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)); } foreach (var (s, side) in new[] { (648f, -1.4f), (658f, 10f), (660.5f, -11f) }) places.Add(("lamp_bank_" + s, Road.At(s, side, out var t2), t2.eulerAngles.y));
            van.ServerLook(true, true, false); foreach (var (name, p, facing) in places) { van.TestPlace(p, facing); yield return new WaitForSecondsRealtime(1.6f); yield return Shot(name); } Van.TestTurn = null;
        }

        /// <summary>Drives at the railway bank from both sides,`],
]);
