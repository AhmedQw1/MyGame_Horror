import fs from 'fs';
let f='st2/Assets/MonsterSuit/Scripts/AutoTest.Crew.cs', t=fs.readFileSync(f,'utf8'); const R=(a,b)=>{ if(t.split(a).length!==2) throw a.slice(0,80); t=t.replace(a,()=>b); };
R('b.Append(" trip=" + Arrival.Instance.Stage.Value); return b.ToString();','b.Append(" trip=" + Arrival.Instance.Stage.Value); b.Append(News_(ps)); return b.ToString();');
R('        /// <summary>One line every second of the shared clock.',`        /// <summary>The show, the nonsense, the side quests, the audience and what everybody wears on the head.</summary>
        string News_(List<PlayerAvatar> ps)
        {
            var b = new StringBuilder(); if (Show.Me != null && Show.Me.IsSpawned) b.Append(" show=" + Show.Me.Now_.Value + "," + Show.Me.Slips.Value); var n = Nonsense.Me; if (n != null && n.IsSpawned) b.Append(" fun=" + n.Now_.Value + "," + n.Tonight.Value);
            int toys = 17; foreach (var d in Sorted<Dancer>()) toys = toys * 31 + d.Doing.Value; foreach (var d in Sorted<Vending>()) toys = toys * 31 + d.Sold.Value; foreach (var d in Sorted<Popcorn>()) toys = toys * 31 + (d.Since.Value < 0 ? 0 : 1); foreach (var d in Sorted<Cannon>()) toys = toys * 31 + (d.Empty.Value ? 1 : 0); foreach (var d in Sorted<Tumble>()) toys = toys * 31 + (d.Fell.Value ? 1 : 0); foreach (var d in Sorted<Stroller>()) toys = toys * 31 + (d.Alive.Value ? 1 : 0); b.Append(" toys=" + (toys & 0xffff));
            var side = new List<SideQuest>(SideQuest.All); side.Sort((x, y) => string.CompareOrdinal(x.name, y.name)); b.Append(" side="); foreach (var q in side) { var l = new List<Line>(); if (q.Active.Value) q.Lines(l); b.Append(q.Active.Value ? "a" : "o"); foreach (var x in l) b.Append(x.done ? "x" : "-"); }
            if (Audience.Instance != null) b.Append(" seats=" + Audience.Instance.Seated.Value.ToString("x")); b.Append(" worn="); foreach (var p in ps) b.Append((p.Worn != null ? p.Worn.variant : -1) + ":" + p.Wear.Value + ":" + p.Pose.Value + ";"); return b.ToString();
        }
        static T[] Sorted<T>() where T : Component { var a = FindObjectsByType<T>(FindObjectsInactive.Include); Array.Sort(a, (x, y) => string.CompareOrdinal(x.transform.parent?.name + x.name, y.transform.parent?.name + y.name)); return a; }
        /// <summary>One line every second of the shared clock.`);
fs.writeFileSync(f,t);
f='ct/crew.mjs'; t=fs.readFileSync(f,'utf8'); R("'items','workers','trip']","'items','workers','trip','show','fun','toys','side','seats','worn']"); fs.writeFileSync(f,t);
