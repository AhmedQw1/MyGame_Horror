import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',R=S+'st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(R+'Scripts/AutoTest.cs',[
['            places.Clear(); o.Places(places); if (places.Count == 0)','            if (o is LostOrder lost && g.IsServer && !wronged && Arg("-mswrong") != null) { wronged = true; foreach (var w in lost.coats) if ((lost.Asked.Value >> w.variant & 1) == 0 && w.variant != lost.Alive.Value && me.Pocket < 4) w.Holder.Value = me.NetworkObjectId; Log("WRONG COATS in the pockets: " + me.Pocket); }\n            places.Clear(); o.Places(places); if (places.Count == 0)'],
['        void Do(Interactable it)\n','        bool wronged;\n        void Do(Interactable it)\n'],
['            if (me.Target == it && me.Big != null && it.Blocked(me) != null) {','            if (me.Target == it && me.Big == null && it is Item { big: false } && me.Pocket >= 4) { useSince = Time.time; c.drop = Time.frameCount % 40 == 0; if (c.drop) Log("puts down " + me.Spare.name + ", pockets are full"); } else if (me.Target == it && me.Big != null && it.Blocked(me) != null) {']]);
