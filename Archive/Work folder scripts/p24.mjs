import fs from 'fs';const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b,n=1)=>{let t=fs.readFileSync(R+f,'utf8');const crlf=t.includes('\r\n');if(crlf)t=t.replace(/\r\n/g,'\n');if(t.split(a).length!=n+1)throw f+': '+(t.split(a).length-1)+' '+a.slice(0,90);t=t.split(a).join(b);fs.writeFileSync(R+f,crlf?t.replace(/\n/g,'\r\n'):t);};
const F='Furnish.cs',O='Outside.cs',W='Works.cs',A='Art.cs',C='Check.cs',H='Shell.cs';
rep(F,'at.y = Rest(name, at, yaw, scale); var b','at.y = Rest(name, at, yaw, scale) + 0.012f; var b');
rep(F,'Pile(11.2f, 0.36f, -4.4f, 3, 20);','Pile(11.2f, 0.36f, -4.4f, 3, 95, 0.36f);'); rep(F,'Small("stationery_supplies", -15.1f, 0.95f, -1.3f, 80);','Small("stationery_supplies", -15.1f, 0.95f, -1.29f, 0);');
rep(F,'Head(2, 2.7f, 1.11f, -17.7f, 90, 0.9f);','Head(2, 2.7f, 1.11f, -17.7f, 90, 0.7f);'); rep(F,'Head(2, 3.7f, 0.7f, 11.7f, 120);','Head(2, 4.35f, 0, 12.3f, 150);');
rep(F,'(-10.6f, 11.75f, 90f)','(-10.6f, 11.62f, 90f)'); rep(F,'(-11.1f, 9.84f, 0)','(-11.1f, 9.78f, 0)'); rep(W,'(-10.2f, 13.2f, 120f)','(-10.1f, 13.4f, 120f)');
rep(F,'P("CashRegister_01", -19.6f, -8.5f, 0, y + 0.74f, 0.8f, false);','P("CashRegister_01", -19.6f, -8.5f, 0, y + 0.74f, 0.8f);');
// the frame of the drawer cabinets had lost its legs
rep(F,'        static void Small(string name','        /// <summary>Drawers in an iron frame. The model came without legs that anybody could see.</summary>\n        static void Cabinet(float x, float z, float yaw, float y) { P("drawer_cabinet", x, z, yaw, y); var q = Quaternion.Euler(0, yaw, 0); foreach (var a in new[] { -0.545f, 0.545f }) foreach (var b in new[] { -0.21f, 0.21f }) Beam("iron", new Vector3(x, y + 0.93f, z) + q * new Vector3(a, 0, b), new Vector3(0.03f, 1.86f, 0.03f), q); }\n        static void Small(string name');
rep(F,'P("drawer_cabinet", -21.5f, -3.6f, 90, y);','Cabinet(-21.5f, -3.6f, 90, y);'); rep(F,'P("drawer_cabinet", -15.2f, 8.6f, 180, y); P("drawer_cabinet", -16.4f, 8.6f, 180, y);','Cabinet(-15.2f, 8.6f, 180, y); Cabinet(-16.4f, 8.6f, 180, y);');
// the bulb of the desk lamp hung in the air beside the lamp
rep(F,'Desk(new Vector3(-15f, y + 1.35f, -5.1f), new Vector3(-0.1f, -1, -0.2f), 3);','Desk(new Vector3(-14.545f, y + 1.345f, -4.88f), new Vector3(-0.25f, -1, -0.3f), 3);');
rep(F,'P("Shelf_01", -16.4f, -8.71f, 0, y);','P("Shelf_01", -16.4f, -8.71f, 0, y); Pile(-16.6f, y + 0.95f, -8.71f, 2, 0, 0.3f); Small("oil_tin", -16.15f, y + 1.35f, -8.7f, 20); Small("vintage_telephone_wall_clock", -16.6f, y + 0.5f, -8.7f, 0, 0.8f); Small("clipboard", -16.2f, y + 0.95f, -8.71f, 84, 0.6f);');
rep(F,'OnWall("hanging_picture_frame_03"','Face(Mat("Paper_Pattern"), new Vector3(-19.7f, y + 1.9f, -8.816f), Vector3.left * 0.8f, Vector3.up * 0.49f, new Vector3(-19.7f, y + 1.9f, -8), 0, true); OnWall("hanging_picture_frame_03"');
// a fire extinguisher with a stand belongs on the floor
rep(F,'OnWall("korean_fire_extinguisher_01", -21.86f, 0.9f, -17.3f, 90);','P("korean_fire_extinguisher_01", -21.62f, -17.4f, 90);');
rep(F,'Quaternion.Euler(0, dice.Next(2) * 180, 0), Vector3.one, true, At.Top, cloths[(k * 3 + j) % 5] + " thin"); }','Quaternion.Euler(0, dice.Next(2) * 180, 0), Vector3.one, true, At.Top, cloths[(k * 3 + j) % 5] + " thin"); if ((k + j) % 3 == 2) Beam("wood", new Vector3(wx, 4.7f, z), new Vector3(0.84f, 0.03f, 0.17f), null, 0); }');
rep(W,'Tube("iron", new[] { Vector3.zero, new Vector3(0, 0, 0.06f) }, 0.025f, 12, 0); }); handle','Tube("iron", new[] { new Vector3(0, 0, -0.03f), new Vector3(0, 0, 0.06f) }, 0.025f, 12, 0); }); handle');
// moonlight came through the walls along their edges: what blocks it now sits deeper
rep(H,'Beam("black", P(at, (y0 - under + y1) / 2, -Half * 0.55f), alongX ? new Vector3(long_, y1 - y0 + under, Half * 0.85f) : new Vector3(Half * 0.85f, y1 - y0 + under, long_), null, 3, mid);','float deep = Open(c) && Map.At(P(c, (y0 + y1) / 2, -0.6f)) == null ? 0.4f : 0.19f, back = -0.08f - deep / 2; Beam("black", P(at, (y0 - under + y1) / 2, back), alongX ? new Vector3(long_, y1 - y0 + under, deep) : new Vector3(deep, y1 - y0 + under, long_), null, 3, mid);');
// outside
rep(O,'t * new Vector3(0.14f, 0, 0)','t * new Vector3(0.122f, 0, 0)');
rep(O,'Chimney(V(20.5f, 5.2f, -12f), 24, 1.7f);','Chimney(V(20.5f, 5.0f, -12f), 24, 1.7f);');
rep(O,'string[] looks = { "band red", "band blue", "band green", "rust" };','string[] looks = { "band red", "band blue", "band green", "rust" }; float low = 9; foreach (var (dx, dz) in new[] { (-2.9f, -1.2f), (2.9f, -1.2f), (-2.9f, 1.2f), (2.9f, 1.2f) }) low = Mathf.Min(low, Under(x + dx, z + dz)); low = Mathf.Min(0, low + 0.03f);'); rep(O,'i * 2.6f, z + i * 0.2f)','low + i * 2.59f, z + i * 0.2f)');
rep(O,'        static void Gaps()\n        {\n','        static void Gaps()\n        {\n            float Under(float x, float z) { var p = V(x, 0, z); float s = Road.Near(p), side = Road.Side(p, s); return Road.At(s, out _).y + Road.Ground(s, side); }\n');
rep(C,'("^REST .*bench_vice", "bolted to the bench")','("^REST .*bench_vice", "bolted to the bench"), ("^REST .*drawer_cabinet", "stands in an iron frame")');
