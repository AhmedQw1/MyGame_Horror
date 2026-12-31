// after the first look: lights softer, visors slimmer, arms steady, tub closed
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',A=S+'st2/Assets/MonsterSuit/',E=A+'Editor/',C=A+'Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(C+'PlayerAvatar.cs',[['Mathf.Max(0.006f, 0.085f * far * far)','Mathf.Max(0.0015f, 0.048f * far * far)']]);
ed(C+'Van.cs',[['Mathf.Clamp(best * best / 42f, 0.012f, 1f)','Mathf.Clamp(best * best / 120f, 0.008f, 1f)'],
 ['Physics.Raycast(at, way, out var hit, 9f, ~(1 << 2)','Physics.Raycast(at, way, out var hit, 12f, ~(1 << 2)'],['if (x * x + z * z > 90f) continue; float ahead','if (x * x + z * z > 150f) continue; float ahead']]);
ed(E+'Works.Van.cs',[
 ['l.intensity = 1400;','l.intensity = 1200;'],['Headlight_low.png','Headlight_near.png'],['Mathf.Lerp(0.8f, 0.22f, Mathf.Pow(Mathf.Clamp01(-v / 0.7f), 0.6f))','Mathf.Lerp(0.8f, 0.07f, Mathf.Pow(Mathf.Clamp01(-v / 0.55f), 0.5f))'],
 ['var q = Quaternion.Euler(-85f, 0, 0); var line = new List<Vector2>(); const float w = 0.215f, h = 0.075f, r = 0.028f;','var q = Quaternion.Euler(-86f, 0, 0); var line = new List<Vector2>(); const float w = 0.205f, h = 0.065f, r = 0.026f;'],
 ['Board("leather", "leather", new Vector3(s * 0.47f, 1.936f, 1.505f), q, line, 0.018f, 0); Tube("chrome", new[] { new Vector3(s * 0.25f, 1.942f, 1.585f), new Vector3(s * 0.69f, 1.942f, 1.585f) }, 0.006f, 8, 0); foreach (var x in new[] { 0.25f, 0.69f }) Beam("chrome", new Vector3(s * x, 1.952f, 1.585f), new Vector3(0.022f, 0.03f, 0.022f), null, 0);',
  'Board("leather", "leather", new Vector3(s * 0.46f, 1.958f, 1.53f), q, line, 0.012f, 0); Tube("chrome", new[] { new Vector3(s * 0.25f, 1.955f, 1.6f), new Vector3(s * 0.67f, 1.955f, 1.6f) }, 0.004f, 8, 0); foreach (var x in new[] { 0.25f, 0.67f }) Beam("chrome", new Vector3(s * x, 1.965f, 1.6f), new Vector3(0.018f, 0.026f, 0.018f), null, 0);'],
]);
ed(E+'Works.cs',[['Line2(0.84f, 0.755f, 0.2f, 0.735f)','Line2(0.835f, 0.774f, 0.2f, 0.752f)'],['Disc("vat", c + Vector3.up * 0.2f, 0.75f, 26, 0); Disc("water", c + Vector3.up * 0.34f, 0.745f, 26, 0);','Disc("vat", c + Vector3.up * 0.2f, 0.754f, 26, 0); Disc("water", c + Vector3.up * 0.34f, 0.758f, 26, 0);']]);
ed(C+'SeatPose.cs',[
 ['bool ready;\n','bool ready; Quaternion spineIn, chestIn, spineOut, chestOut;\n'],
 ['var s = seat.rotation; var q = s','// Nobody moves a body that no camera sees. Then the turns from the frame before are still in the back, and must not be added again.\n            if (spine.localRotation == spineOut) spine.localRotation = spineIn; else spineIn = spine.localRotation; if (chest.localRotation == chestOut) chest.localRotation = chestIn; else chestIn = chest.localRotation;\n            var s = seat.rotation; var q = s'],
 ['            foreach (var h in hands)\n            {\n                Vector3 at','            spineOut = spine.localRotation; chestOut = chest.localRotation;\n            foreach (var h in hands)\n            {\n                Vector3 at'],
]);
ed(C+'AutoTest.Scout.cs',[
 ['foreach (var (name, x) in new[] { ("torch_4m", -19.9f), ("torch_2m", -21.8f), ("torch_1m", -22.8f), ("torch_close", -23.3f) }) { me.MoveRpc(new Vector3(x, 0.1f, -17.5f), 270);','me.MoveRpc(new Vector3(-20f, 0.1f, -17.5f), 270); yield return new WaitForSecondsRealtime(1f); Physics.Raycast(new Vector3(-20f, 1.5f, -17.5f), Vector3.left, out var wall, 9f, 1, QueryTriggerInteraction.Ignore); Log("SEAT wall " + wall.distance.ToString("0.00") + " m away, " + (wall.collider != null ? wall.collider.name : "none")); me.Torch.Value = true; foreach (var (name, d) in new[] { ("torch_far", 2.6f), ("torch_2m", 1.8f), ("torch_1m", 1f), ("torch_close", 0.5f) }) { me.MoveRpc(new Vector3(wall.point.x + d, 0.1f, -17.5f), 270);'],
 ['            me.Torch.Value = true; me.MoveRpc','            me.MoveRpc'],
 ['if (deep > 0.35f) { inside++;','if (deep > 0.45f) { inside++;'],
]);
