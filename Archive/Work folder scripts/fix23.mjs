import fs from 'fs';const rep=(f,a,b)=>{let s=fs.readFileSync(f,'utf8');if(!s.includes(a))throw new Error(f+' '+a);fs.writeFileSync(f,s.replace(a,b))};const E='proj/Assets/MonsterSuit/Editor/';
rep(E+'Art.cs','{ "bone", C("b9ab8c", 0.3f) }','{ "bone", C("b9ab8c", 0.3f) }, { "claw red", C("7c1412", 0.35f) }');
rep(E+'Works.cs','new Vector3(-0.62f, 0.02f, 0.1f), 160)','new Vector3(-0.02f, 0.02f, 0.46f), 100)');
rep(E+'Works.cs','new Vector3(-0.12f, 0.8f, 0.05f), Yaw(20))','new Vector3(0.0f, 0.8f, 0.14f), Yaw(5))');
rep(E+'Factory.cs','("boiler", new Vector3(13.2f','("sewing", new Vector3(4.1f, 1.75f, 11.5f), new Vector3(38, 272, 0)), ("sewtop", new Vector3(3.2f, 2.5f, 11.6f), new Vector3(85, 270, 0)), ("boiler", new Vector3(13.2f');
rep(E+'Factory.cs','var cam = Camera.main; var rt','if (only != null && only.Contains("sew")) { var sew = Object.FindAnyObjectByType<SewOrder>(); foreach (var i in new[] { 1, 3, 8 }) sew.onTable[i].SetActive(true); } var cam = Camera.main; var rt');
// Pointing straight at something counts for more than being a little closer.
rep('draft/PlayerAvatar.cs','d + off * 0.045f + it.Bias','d + off * 0.08f + it.Bias');
// The test player lets go of the key before it starts a job that has to be held.
rep('draft/AutoTest.cs','return; } c.useHeld = true; c.use =','return; } c.useHeld = !keep || me.Busy.Value || Time.frameCount % 10 < 8; c.use =');
