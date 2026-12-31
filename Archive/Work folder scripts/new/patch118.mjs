import fs from 'fs';
const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(R+'LostOrder.cs',[['if (Given.Value == Asked.Value) Finish(); }','if (Given.Value != Asked.Value) return; foreach (var left in coats) if (left.Holder.Value != ulong.MaxValue) left.ServerRemove(); /* a wrong coat does not fill a pocket for the rest of the night */ Finish(); }']]);
ed(R+'AutoTest.cs',[['if (pick == null && me.Big == null && me.Pocket >= 4 && Map.Far(at, me.transform.position) < 2f && (o is LostOrder || o is SewOrder))','if (pick == null && me.Pocket >= 4 && Map.Far(at, me.transform.position) < 2f && Item.All.Exists(i => !i.big && i.IsSpawned && !i.Gone.Value && i.Holder.Value == ulong.MaxValue && Vector3.Distance(i.Point, at) < 0.9f))'],
['if (c.drop) Log("puts down " + me.Spare.name + ", pockets are full"); return; } if (pick','if (c.drop) Log("puts something down, pockets are full"); return; } if (pick']]);
