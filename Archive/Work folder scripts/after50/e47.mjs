import {ed} from './ed.mjs'
ed('Scripts/AutoTest.Cost.cs',[
['foreach (string look in new[] { "gate", "old enamel", "decal", "ivy", "ground slab" })','if (Arg("-mslooks") != null) parts.Clear(); foreach (string look in (Arg("-mslooks") ?? "gate,old enamel,decal,ivy,ground slab").Split(\',\'))'],
['parts.Add(("woods", on => woods.enabled = on));','parts.Add(("woods", on => woods.enabled = on)); if (Arg("-mslooks") != null) foreach (var grp in woods.kinds.GroupBy(k => new string(k.name.TakeWhile(char.IsLetter).ToArray()))) { var these = grp.ToArray(); var far = these.Select(k => k.until).ToArray(); parts.Add(("kind " + grp.Key, on => { for (int i = 0; i < these.Length; i++) these[i].until = on ? far[i] : new float[far[i].Length]; })); parts.Add(("shadow of " + grp.Key, on => { foreach (var k in these) k.still = !on; })); }'],
])
ed('Scripts/Woods.cs',[
['public bool shadow; [NonSerialized]','public bool shadow; [NonSerialized] public bool still; [NonSerialized]'],
['kinds[i].shadow ? 1 : 0); }','kinds[i].shadow && !kinds[i].still ? 1 : 0); }'],
])
