import fs from 'fs';let p,f;const open=n=>{f='proj/Assets/MonsterSuit/'+n;p=fs.readFileSync(f,'utf8')},save=()=>fs.writeFileSync(f,p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
open('Scripts/Crank.cs');
r('        PlayerAvatar holder;','        /// <summary>Who turns it, so everyone else is sent to the other crank.</summary>\n        readonly NetworkVariable<ulong> by = new NetworkVariable<ulong>();\n        PlayerAvatar holder;');
r('Turning.Value && holder != null && holder != who ? null','Turning.Value && by.Value != who.OwnerClientId ? null');
r('            Turning.Value = on;','            if (on) by.Value = who.OwnerClientId;\n            Turning.Value = on;');save();
open('Scripts/AutoTest.cs');
r('void Case(JarCase c) { if (c.cranks.Length > 0) jobs.AddRange(c.cranks); else jobs.Add(c); }','void Case(JarCase c) { if (c.cranks.Length == 0) jobs.Add(c); else foreach (var k in c.cranks) if (k.Prompt(me) != null) jobs.Add(k); }');save();
