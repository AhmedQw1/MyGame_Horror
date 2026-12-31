// the old visors really go, hands stay on the wheel, the job paper is sharp and nothing is written over it
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/',C=S+'st2/Assets/MonsterSuit/Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Works.Van.cs',[
 ['z.z < 0.24f && c.y > 1.78f && c.y < 1.96f && c.z > 1.4f','z.z < 0.26f && c.y > 1.85f && c.y < 2.03f && c.z > 1.4f'],
 ['if (gone < 24 || gone > 80)','if (gone < 40 || gone > 130)'],
 ['new Vector3(s * 0.46f, 1.958f, 1.53f), q','new Vector3(s * 0.493f, 1.958f, 1.54f), q'],
 ['new Vector3(s * 0.25f, 1.955f, 1.6f), new Vector3(s * 0.67f, 1.955f, 1.6f) }','new Vector3(s * 0.28f, 1.958f, 1.612f), new Vector3(s * 0.706f, 1.958f, 1.612f) }'],
 [' foreach (var x in new[] { 0.25f, 0.67f }) Beam("chrome", new Vector3(s * x, 1.965f, 1.6f), new Vector3(0.018f, 0.026f, 0.018f), null, 0);',' foreach (var x in new[] { 0.286f, 0.7f }) Beam("chrome", new Vector3(s * x, 1.966f, 1.618f), new Vector3(0.018f, 0.026f, 0.03f), null, 0);'],
 ['a.contract = AssetDatabase','if (AssetImporter.GetAtPath(Root + "/Art/Signs/Contract_color.png") is TextureImporter paper && paper.npotScale != TextureImporterNPOTScale.None) paper.SaveAndReimport(); a.contract = AssetDatabase'],
]);
ed(E+'ArtImport.cs',[['            if (assetPath.Contains("/Decals/") || assetPath','            // The job is read on the screen, as large as the screen. There it has to be sharp at every setting, and keep its shape.\n            if (Name.StartsWith("Contract_")) { t.npotScale = TextureImporterNPOTScale.None; t.streamingMipmaps = false; t.ignoreMipmapLimit = true; }\n            if (assetPath.Contains("/Decals/") || assetPath']]);
ed(E+'Outside.cs',[['Beam("wall brick", V(x, 2.4f, -36), new Vector3(0.8f, 4.8f, 0.8f)','Beam("wall brick", V(x, 2.4f, -36), new Vector3(0.86f, 4.8f, 0.8f)']]);
ed(C+'HudView.cs',[['call.style.visibility = menu ? Visibility.Hidden','call.style.visibility = menu || paperShown ? Visibility.Hidden']]);
{ // one place says where a hand holds the wheel; the lean and the arm both ask it
 const p=C+'SeatPose.cs'; let t=fs.readFileSync(p,'utf8'); const r=(a,b)=>{ if(t.split(a).length!==2) throw 'seat '+t.split(a).length+' '+a.slice(0,90); t=t.replace(a,()=>b); };
 r('float a = (h.side * 66f + turn * Wheel) * Mathf.Deg2Rad; var on_ = column.position + column.rotation * new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * (rim + 0.03f); need = Mathf.Max(need, Vector3.Distance(h.arm.top.position, on_) - (h.arm.a + h.arm.b) * 0.95f);','need = Mathf.Max(need, Vector3.Distance(h.arm.top.position, Grip(h, out _, out _)) - (h.arm.a + h.arm.b) * 0.97f);');
 r('for (int step = 0; step < 3; step++)','for (int step = 0; step < 6; step++)');
 r('need * 1.15f / high','need * 1.3f / high');
 r('{ float a = h.side * 66f + turn * Wheel; var r = column.rotation * new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0, Mathf.Cos(a * Mathf.Deg2Rad)); var ax = column.rotation * Vector3.up; point = (-ax * 0.75f + Vector3.Cross(ax, r) * -h.side * 0.5f - r * 0.1f).normalized; palm = (-r + ax * -0.15f).normalized; at = column.position + r * (rim + 0.036f) - point * 0.082f; curl = 1f; }','{ at = Grip(h, out point, out palm); curl = 1f; }');
 r('        /// <summary>Runs right after the recorded movement','        /// <summary>Where the wrist belongs when this hand holds the wheel. In a sharp turn the hands let the rim slide through, so the arms never cross.</summary>\n        Vector3 Grip(Hand h, out Vector3 point, out Vector3 palm)\n        {\n            float with = turn * Wheel, a = (h.side * 66f + 52f * (float)System.Math.Tanh(with / 52f)) * Mathf.Deg2Rad; var r = column.rotation * new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); var ax = column.rotation * Vector3.up;\n            point = (-ax * 0.75f + Vector3.Cross(ax, r) * -h.side * 0.5f - r * 0.1f).normalized; palm = (-r + ax * -0.15f).normalized; return column.position + r * (rim + 0.036f) - point * 0.082f;\n        }\n\n        /// <summary>Runs right after the recorded movement');
 fs.writeFileSync(p,t);
}
