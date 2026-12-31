import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b,k=1] of list){const n=s.split(a).length-1;if(n!==k)throw new Error(f+': '+n+' times: '+a.slice(0,90));s=s.split(a).join(b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Editor/Factory.cs',[
[`pv.transform.position = new Vector3(2, 3.6f, 1); pv.size = new Vector3(50, 9f, 46);`,`pv.transform.position = new Vector3(2, 3f, 14); pv.size = new Vector3(50, 13f, 72);`],
[`foreach (var r in Map.rooms)
            {
                var p = new GameObject("Mirror "`,`foreach (var r in Map.rooms)
            {
                if (r.open && r.name != "Yard" || r.name == "Throat") continue;
                var p = new GameObject("Mirror "`],
[`static readonly (string, Vector3, Vector3)[] views =
        {
`,`static readonly (string, Vector3, Vector3)[] views =
        {
            ("merry", new Vector3(-0.6f, 1.65f, -1.6f), new Vector3(-6, 5, 0)), ("mouth", new Vector3(0.2f, 1.5f, 1.4f), new Vector3(8, 0, 0)), ("foyer", new Vector3(-11.2f, 1.65f, 23.6f), new Vector3(3, 66, 0)), ("theater", new Vector3(-7f, 1.65f, 29.6f), new Vector3(-3, 28, 0)), ("theater_balcony", new Vector3(-8f, 5.65f, 30.6f), new Vector3(12, 32, 0)), ("theater_stage", new Vector3(3f, 2.65f, 47.6f), new Vector3(2, 196, 0)), ("backstage", new Vector3(13.2f, 2.6f, 46.4f), new Vector3(8, 150, 0)), ("backstage_in", new Vector3(16f, 1.65f, 29.7f), new Vector3(3, 20, 0)),
            ("heads", new Vector3(12.9f, 1.7f, 28.2f), new Vector3(5, 140, 0)), ("laundry", new Vector3(-12.8f, 1.65f, 22.4f), new Vector3(4, 282, 0)), ("laundry_lines", new Vector3(-13f, 1.65f, 9.8f), new Vector3(2, 310, 0)), ("film", new Vector3(-13.4f, 5.65f, 10.2f), new Vector3(3, 2, 0)), ("booth", new Vector3(-4.2f, 5.65f, 23.8f), new Vector3(8, 52, 0)), ("cloak", new Vector3(2.8f, 1.65f, 22.4f), new Vector3(3, 104, 0)), ("machines", new Vector3(10.4f, -1.4f, 39f), new Vector3(3, 304, 0)), ("machines_mouth", new Vector3(-2.6f, -1.4f, 42.4f), new Vector3(2, 148, 0)), ("hidden", new Vector3(12.8f, -1.4f, 41f), new Vector3(6, 58, 0)), ("cellar", new Vector3(13f, 1.5f, 31.6f), new Vector3(28, 0, 0)),
`],
]);
edit('Scripts/Works.Dummy.none'.replace('Scripts/Works.Dummy.none','Editor/Check.cs'),[
[`r.bounds.center.z < -38 ||`,`Outer(r.bounds.center) ||`],
[`if (p.box.center.z < -52) continue; var r = Map.At(p.box.center);`,`if (Outer(p.box.center) && p.box.center.z < -52) continue; var r = Map.At(p.box.center);`],
[`static P Add(string name, Mesh m,`,`/// <summary>The road and what lies beside it, which is checked by other means.</summary>
        static bool Outer(Vector3 p) => p.z < -38;
        static P Add(string name, Mesh m,`],
]);
