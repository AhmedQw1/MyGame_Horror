import fs from 'fs'; const D='st2/Assets/MonsterSuit/'; const E=(f,...rs)=>{ let t=fs.readFileSync(D+f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+' '+t.split(a).length+' '+a.slice(0,90); t=t.replace(a,()=>b); } fs.writeFileSync(D+f,t); };
E('Scripts/Scout.cs',
 ['left--; var q = new UniversalRenderPipeline.SingleCameraRequest { destination = picture };','left--; var q = new RenderPipeline.StandardRequest { destination = picture }; // This kind of request works out the volumes, the other one leaves the style away.'],
 ['public static void Numbers(CommandBuffer b, RenderTexture into, Camera cam, List<Part> all, Material m, bool turned)\n        {\n            b.Clear();','public static void Numbers(CommandBuffer b, RenderTexture into, Camera cam, List<Part> all, Material m, bool turned, float near = 0)\n        {\n            b.Clear(); b.SetGlobalFloat("_Peel", near);']);
E('Scripts/AutoTest.Scout.cs',
 ['b.SetGlobalFloat("_Peel", 0); Scout.Numbers(b, rt, cam, all, m, false);','Scout.Numbers(b, rt, cam, all, m, false);'],
 ['b.SetGlobalFloat("_Peel", Near); Scout.Numbers(b, second, cam, all, m, true);','Scout.Numbers(b, second, cam, all, m, true, Near);']);
