import fs from 'fs';
const f='st2/Assets/MonsterSuit/Editor/Check.cs'; let t=fs.readFileSync(f,'utf8');
const a='Scripts_(scene); Reach(); Collect(roots); Solids();'; if(!t.includes(a)) throw 'a';
t=t.replace(a,'Scripts_(scene); Reach(); Ways(); Collect(roots); Solids();');
const b='        /// <summary>Everything somebody can use has a place to stand from where it is close enough and in plain sight.</summary>'; if(!t.includes(b)) throw 'b';
t=t.replace(b,`        /// <summary>The ground outside stays outside, and a grown person fits through every doorway.</summary>
        static void Ways()
        {
            Head("is in the way"); foreach (var r in Map.rooms.Where(r => !r.open && r.name != "Throat" && r.y > -0.5f && r.y < 0.5f))
            {
                int wet = 0; Vector3 where = default; for (float x = r.x0 + 0.15f; x < r.x1; x += 0.5f) for (float z = r.z0 + 0.15f; z < r.z1; z += 0.5f) foreach (var h in Physics.RaycastAll(new Vector3(x, 2.6f, z), Vector3.down, 2.57f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name.StartsWith("Floor of the grounds")) { wet++; where = h.point; }
                if (wet > 0) Found("GROUND", "the ground outside comes up in " + r.name + " at " + N(where) + ", " + wet + " places");
            }
            foreach (var g in Shell.gaps.Where(g => g.kind == "door" || g.kind == "staff" || g.kind == "arch" || g.kind == "gate"))
            {
                var over = g.alongX ? Vector3.right : Vector3.forward; var way = g.alongX ? Vector3.forward : Vector3.right; string last = ""; bool free = false; for (float side = 0; side <= g.w / 2 - 0.34f && !free; side += 0.1f) foreach (int s in new[] { 1, -1 })
                {
                    bool ok = true; for (float d = -1f; d <= 1.01f && ok; d += 0.2f) { var at = g.Center + over * side * s + way * d; foreach (var h in Physics.OverlapCapsule(at + Vector3.up * 0.62f, at + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) if (h.GetComponentInParent<Door>() == null && h.GetComponentInParent<Unity.Netcode.NetworkObject>() == null) { ok = false; last = h.name + " at " + N(at); break; } } if (ok) { free = true; break; }
                }
                if (!free) Found("WAY", "nobody fits through the " + g.kind + " at " + N(g.Center) + ", " + last);
            }
        }

`+b); fs.writeFileSync(f,t);
