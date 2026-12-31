import fs from 'fs';
const f='st2/Assets/MonsterSuit/Scripts/AutoTest.cs'; let t=fs.readFileSync(f,'utf8'); const R=(a,b)=>{ if(t.split(a).length!==2) throw t.split(a).length+' '+a.slice(0,80); t=t.replace(a,()=>b); };
R('bool hunted = h.Hunts(me);\n','bool hunted = h.Hunts(me); if (sees) lastSaw = Time.time; if (!hunted) seenAt.Clear();\n');
R('if (hunted) { doing = "run"; Flee(h, d); return c; }','if (hunted) { doing = "run"; Flee(h, d); if (me.Suit.Value) c.suit = true; else if (me.Big != null) c.drop = Time.frameCount % 20 == 0; return c; }');
R('        void Flee(Hush h, float d)\n','        // Whoever climbs into a cupboard while he looks gets pulled out again. So: run past it to the next one until he has lost sight.\n        readonly HashSet<Hide> seenAt = new HashSet<Hide>(); float lastSaw = -9;\n        void Flee(Hush h, float d)\n');
R('if (q.hook || q.Who.Value != ulong.MaxValue) continue;','if (q.hook || q is Strap || seenAt.Contains(q) || q.Who.Value != ulong.MaxValue) continue;');
R('bool sees = Map.Clear(h.transform.position + Vector3.up * 2.2f, me.Chest); if (sees && d < 6f) { hide = null; return; } Look(hide.Point);','if (Time.time - lastSaw < 1.9f) { seenAt.Add(hide); hide = null; if (seenAt.Count > 6) seenAt.Clear(); return; } Look(hide.Point);');
fs.writeFileSync(f,t);
