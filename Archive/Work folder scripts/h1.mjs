import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b] of list){const n=s.split(a).length-1;if(n!==1)throw new Error(f+': '+n+' times: '+a.slice(0,90));s=s.replace(a,()=>b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Scripts/Map.cs',[
[`public int index; public string name, title; public float x0, z0, x1, z1, y, h;`,`public int index; public string name, title; public float x0, z0, x1, z1, y, h;
            /// <summary>Under the sky: no roof, and the lamps out there light everything that is outside.</summary>
            public bool open;
            /// <summary>Nobody walks in here by chance.</summary>
            public bool secret;`],
[`static Room R(int i, string name, string title, float x0, float z0, float x1, float z1, float y, float h) => new Room { index = i, name = name, title = title, x0 = x0, z0 = z0, x1 = x1, z1 = z1, y = y, h = h };`,
`static Room R(int i, string name, string title, float x0, float z0, float x1, float z1, float y, float h, bool open = false, bool secret = false) => new Room { index = i, name = name, title = title, x0 = x0, z0 = z0, x1 = x1, z1 = z1, y = y, h = h, open = open, secret = secret };`],
[`if (r.y < 0.5f && r.name != "Yard" && r.name != "Entry") return r.Center; }`,`if (r.y < 1.5f && !r.open && !r.secret && r.name != "Yard" && r.name != "Entry") return r.Center; }`],
[`R(13, "Yard", "Outside", -24, -36, 6, -21, 0, 14f), R(14, "Entry", "Staff entrance", -22, -21, -20, -9, 0, 3f),`,
`R(13, "Yard", "Outside", -24, -36, 6, -21, 0, 14f, true), R(14, "Entry", "Staff entrance", -22, -21, -20, -9, 0, 3f, false, true),
            R(15, "Theater", "Theater", -12, 29, 12, 41, 0, 8f), R(16, "Stage", "Stage", -12, 41, 12, 49, 1, 8f), R(17, "Backstage", "Backstage", 12, 29, 22, 49, 0, 6f), R(18, "Foyer", "Foyer", -12, 23, 12, 29, 0, 3.6f), R(19, "Heads", "Heads department", 12, 13, 26, 29, 0, 5.5f),
            R(20, "Laundry", "Laundry", -22, 9, -12, 27, 0, 3.6f), R(21, "Film", "Film corridor", -15, 9, -12, 32, 4, 2.9f), R(22, "Booth", "Projection booth", -5, 23, 5, 29, 4, 3f), R(23, "Machines", "Under the stage", -8, 38, 12, 49, -3, 2.7f), R(24, "Hidden", "The room of the two sons", 12, 40, 20, 47, -3, 2.7f, false, true),
            R(25, "Cellar", "Cellar stairs", 12, 32, 14, 40, -3, 2.7f, false, true), R(26, "Throat", "Merry's throat", -3, 3.4f, 3, 38, -4f, 3.4f, false, true), R(27, "Cloak", "Cloakroom", 2, 19, 12, 23, 0, 4.6f),
            // The two places under the sky come last: where a building stands in them, the building counts.
            R(28, "Scrap", "Head scrapyard", -52, 1, 5, 62, 0, 14f, true), R(29, "Floats", "Float graveyard", 5, 1, 56, 62, 0, 14f, true),`],
[`public static uint Layer(int room) => room == 14 ? 1u << 4 : room > 0 ? 1u << room : 1u; // the entrance shares its lamps with the washroom, which is far away`,
`public static uint Layer(int room) => room == 14 ? 1u << 4 : room > 14 ? 1u << (room + 1) : room > 0 ? 1u << room : 1u; // the entrance shares its lamps with the washroom, which is far away. Bits 14 and 15 are taken, so the rooms after it move up by one`],
[`new Vector2(7, 11), new Vector2(7, 14), new Vector2(-7, 14) };`,`new Vector2(7, 11), new Vector2(7, 39.5f), new Vector2(-7, 39.5f) };`],
]);
edit('Editor/Setup.cs',[
[`if (list.arraySize < 16) list.arraySize = 16;`,`if (list.arraySize < 31) list.arraySize = 31;`],
[`for (int i = 1; i < list.arraySize && i <= 13; i++) list.GetArrayElementAtIndex(i).stringValue = "Room " + Map.rooms[i - 1].name;`,`list.GetArrayElementAtIndex(15).stringValue = "Own body"; foreach (var r in Map.rooms) if (r.index != 14) list.GetArrayElementAtIndex(r.index > 14 ? r.index + 1 : r.index).stringValue = "Room " + r.name;`],
]);
