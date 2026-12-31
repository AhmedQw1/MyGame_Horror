import fs from 'fs';
const P=(f,...rs)=>{ let t=fs.readFileSync(f,'utf8'); for(const [a,b] of rs){ if(t.split(a).length!==2) throw f+': '+a.slice(0,80); t=t.replace(a,()=>b); } fs.writeFileSync(f,t); };
P('st2/Assets/MonsterSuit/Scripts/AutoTest.Crew.cs',['                case "safe":',`                case "show": Show.Me.ServerStart(); break;
                case "event": Nonsense.Me.ServerNow((Nonsense.What)Whole(A(1), 1)); break;
                case "mess":
                    // Everything somebody may have left behind before a late friend comes in.
                    foreach (var x in FindObjectsByType<Tumble>(FindObjectsInactive.Include)) x.Fell.Value = true; foreach (var x in FindObjectsByType<Popcorn>(FindObjectsInactive.Include)) x.Since.Value = g.Now - 20; foreach (var x in FindObjectsByType<Cannon>(FindObjectsInactive.Include)) x.Empty.Value = true; foreach (var x in FindObjectsByType<Vending>(FindObjectsInactive.Include)) x.Sold.Value = 2; foreach (var q in SideQuest.All) { if (q is PortraitQuest o) o.Straight.Value = 5; if (q is ButtonQuest u) u.Here.Value &= u.Here.Value - 1; }
                    foreach (var p in PlayerAvatar.Players) if (p.Number.Value == 1 && Wardrobe.Instance != null) Wardrobe.Instance.masks[3].Holder.Value = p.NetworkObjectId; break;
                case "safe":`]);
P('ct/scenarios.mjs',['  nolate:S(',`  late2:S('in the factory: somebody comes in during the show, with toys, side quests and a giant head already in use',[
    H('open lan cap 3; wait players 2; inside; start; wait night; wait all; safe; clockin; wait 3; skip 1; wait 2; mess; wait 2; show; wait 14; mark late; wait crew 3; wait all; safe; wait 14; dump; wait 64; safe; event 1; wait 8; event 4; wait 12; dump; crew; leave'),
    F('ali','join; ready; wait night; still; wait ending'),F('bea','wait file late; join; wait night; still; wait 10; dump; wait ending')],{limit:300,same:0.95}),
  nolate:S(`]);
