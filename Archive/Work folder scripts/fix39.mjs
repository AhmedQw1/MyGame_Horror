import fs from 'fs'; let s,F; const open=f=>{F=f;s=fs.readFileSync(F,'utf8')},save=()=>fs.writeFileSync(F,s);
const r=(a,b,n=1)=>{const c=s.split(a).length-1; if(c!==n) console.log('!!',c,'x',a.slice(0,90)); s=s.split(a).join(b)};
const E='proj/Assets/MonsterSuit/Editor/';
open(E+'Works.cs'); r('static Transform Flashlight(Transform parent) => Part("Flashlight", parent,','static Transform Flashlight(Transform parent, string name) => Part(name, parent,'); r('Flashlight(g.transform)','Flashlight(g.transform, "Flashlight")'); r('Flashlight(p)','Flashlight(p, "Flashlight body")'); save();
open(E+'Furnish.cs'); r('P("plastic_crate_01", -8.1f, -9.5f','P("plastic_crate_01", -8.02f, -10.05f'); save();
open('draft/AutoTest.cs'); r('Vector3 a = new Vector3(0.2f, 0, -7.5f), b = new Vector3(0.2f, 0, 5f);','Vector3 a = new Vector3(-15f, 0, -13f), b = new Vector3(-2f, 0, -13f);'); r('me.MoveRpc(a, 0)','me.MoveRpc(a, 90)',3); r('yaw = 0; face = true;','yaw = 90; face = true;'); save();
