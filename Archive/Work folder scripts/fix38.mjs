import fs from 'fs'; let s,F; const open=f=>{F=f;s=fs.readFileSync(F,'utf8')},save=()=>fs.writeFileSync(F,s);
const r=(a,b,n=1)=>{const c=s.split(a).length-1; if(c!==n) console.log('!!',c,'x',a.slice(0,90)); s=s.split(a).join(b)};
const S='proj/Assets/MonsterSuit/Scripts/', E='proj/Assets/MonsterSuit/Editor/';
open('draft/AutoTest.cs');
r('                if (spy != null) foreach (var (n, off)','                if (alone) { foreach (var r in me.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }\n                if (spy != null) foreach (var (n, off)');
r('Picture("body_" + step + "_" + n); yield return null; spy.transform','Picture("body_" + step + "_" + n); yield return new WaitForEndOfFrame(); spy.transform');
r('spy.fieldOfView = 42;','spy.fieldOfView = 42; foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) foreach (var r in h.GetComponentsInChildren<Renderer>(true)) { r.gameObject.layer = 31; } spy.cullingMask = ~(1 << 31);'); save();
open(S+'TorchArm.cs'); r('thumb ? 24f : ','thumb ? (joint == 0 ? 20f : 42f) : '); save();
open(E+'Works.cs'); r('GetBoneTransform(HumanBodyBones.UpperChest); if (chest == null) chest = me.person.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Chest);','GetBoneTransform(HumanBodyBones.Spine);'); r('p.TransformPoint(0.05f, 1.05f, -0.34f)','p.TransformPoint(0.03f, 1.0f, -0.33f)'); save();
