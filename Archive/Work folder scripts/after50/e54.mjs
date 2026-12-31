import {ed} from './ed.mjs'
ed('Scripts/AutoTest.Cost.cs',[
['            if (Arg("-mscost") == "list")','            { var rooms = new List<string>(); for (int i = 0; i < 32; i++) if ((Sight.Seen >> i & 1) != 0) { string n = i == 0 ? "sky" : null; foreach (var r in Map.rooms) if (r.index == i) n = r.name; rooms.Add(n ?? i.ToString()); } Log("ROOMS " + spot + " " + (Sight.All ? "ALL " : "") + string.Join(", ", rooms)); }\n            if (Arg("-mscost") == "list")'],
])
