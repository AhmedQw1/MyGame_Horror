import fs from 'fs';
const f='st2/Assets/MonsterSuit/Scripts/AutoTest.cs'; let t=fs.readFileSync(f,'utf8'); const R=(a,b)=>{ if(t.split(a).length!==2) throw a.slice(0,80); t=t.replace(a,()=>b); };
R('Interactable pick = null; doing = o.title;','Interactable pick = null; if (rank == 0 && SideJob()) return; doing = o.title;');
R('        static Interactable JobOf(WorkOrder o, int id)',`        /// <summary>-msside 1: plays the side quests first, one after the other, as soon as the light is on.</summary>
        bool SideJob()
        {
            if (Arg("-msside") == null || !g.Power.Value || me.Load != null && me.Has(ItemKind.Hat) == null) return false; foreach (var q in SideQuest.All)
            {
                if (!q.IsSpawned || !q.Active.Value) continue; bool over = q.Done.Value; Interactable it = null; if (q is GeraldQuest a && !over) it = me.Has(ItemKind.Hat) != null ? JobOf(q, 0) : a.hat; else if (q is PortraitQuest p && !over) { int k = -1; for (int i = 0; i < p.years.Length; i++) if ((p.Straight.Value >> i & 1) == 0 && (k < 0 || p.years[i] < p.years[k])) k = i; it = JobOf(q, k); } else if (q is ButtonQuest b) { float far = float.MaxValue; for (int i = 0; i < b.spots.Length; i++) if ((b.Here.Value >> i & 1) != 0) { float d = Map.Far(me.transform.position, b.spots[i].position); if (d < far) { far = d; it = JobOf(q, i); } } }
                if (it == null) { if (sides.Add(q)) Log("SIDE QUEST DONE " + q.name); continue; } doing = "side: " + q.name; Do(it); return true;
            }
            return false;
        }
        readonly HashSet<SideQuest> sides = new HashSet<SideQuest>();
        static Interactable JobOf(WorkOrder o, int id)`);
fs.writeFileSync(f,t);
