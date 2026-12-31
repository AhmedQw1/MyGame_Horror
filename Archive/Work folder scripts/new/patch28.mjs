import fs from 'fs';
const P=(f,...rs)=>{ f='st2/Assets/MonsterSuit/Scripts/'+f; let t=fs.readFileSync(f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+': '+a.slice(0,80); t=t.replace(a,()=>b); } fs.writeFileSync(f,t); };
P('PowerOrder.cs',['need.Text = Active.Value && In >= 3','need.Text = Done.Value ? "THANK YOU" : Active.Value && In >= 3'],['now.Text = Active.Value && In >= 3 ?','now.Text = Done.Value ? "NOW SMILE" : Active.Value && In >= 3 ?']);
P('AutoTest.Fun.cs',['w.transform.forward * 7f + Vector3.down * 1.2f','w.transform.forward * 8f + Vector3.up * 3f']);
