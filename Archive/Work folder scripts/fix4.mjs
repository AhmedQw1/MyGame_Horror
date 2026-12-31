import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.replace(a,()=>b);}fs.writeFileSync(f,s);};
const M='proj/Assets/MonsterSuit/Editor/';
rep(M+'Furnish.cs',[
["foreach (var (x, z) in new[] { (-9.2f, 18.6f), (-5.2f, 12.4f) }) { Beam(\"cloth white\", new Vector3(x, 0.95f, z), new Vector3(0.62f, 1.9f, 0.5f), Quaternion.Euler(0, 24, 0)); Solid(\"Sheet\", new Vector3(x, 1, z), new Vector3(0.7f, 2, 0.6f)); }",
 "foreach (var (x, z, k) in new[] { (-9.2f, 18.6f, 0), (-5.2f, 12.2f, 1), (-2.2f, 21f, 2), (-11.1f, 9.9f, 0) }) { Put(\"Sheet_\" + k, new Vector3(x, 0, z), Quaternion.Euler(0, x * 37, 0), Vector3.one, true, At.Floor, k == 1 ? \"cloth gray\" : \"cloth white\"); Solid(\"Sheet\", new Vector3(x, 1, z), new Vector3(0.7f, 2, 0.6f)); }"],
["float w = D(0.9f, 1.4f), h = D(1.1f, 1.9f), x = x0 + j * 1.8f + D(-0.3f, 0.3f); var look = cloths[(k * 3 + j) % 5]; var c = new Vector3(x, 4.7f - h / 2, z); Face(Mat(look), c, Vector3.right * w, Vector3.up * h, new Vector3(x, 1, z), 2); Face(Mat(look), c, Vector3.left * w, Vector3.up * h, new Vector3(x, 1, z), 0);",
 "Put(\"Wet_\" + (k + j) % 3, new Vector3(x0 + j * 1.9f + D(-0.3f, 0.3f), 4.7f, z), Quaternion.Euler(0, dice.Next(2) * 180, 0), Vector3.one, true, At.Top, cloths[(k * 3 + j) % 5] + \" thin\");"],
["Tube(\"steel\", new[] { p, p + Vector3.up * 1.05f }, 1.25f, 28, 0);","Tube(\"vat\", new[] { p, p + Vector3.up * 1.05f }, 1.25f, 28, 0); for (int s = 0; s < 14; s++) { var q = Quaternion.Euler(0, s * 360f / 14, 0); Beam(\"rust\", p + q * new Vector3(0, 0.52f, 1.265f), new Vector3(0.05f, 1.02f, 0.03f), q, 0); }"],
]);
rep(M+'Factory.cs',[["l.color = new Color(0.56f, 0.71f, 1f); l.intensity = 1.5f;","l.color = new Color(0.66f, 0.76f, 0.93f); l.intensity = 1.35f;"]]);
rep(M+'Art.cs',[['{ "rust", T(','{ "vat", T("rusty_metal_04", 1.6f, "4a5450", 0.8f) }, { "rust", T(']]);
rep('draft/Hush.cs',[["        /// <summary>The director has had enough of him","        /// <summary>A new rough area to walk around in.</summary>\n        public void ServerArea(Vector3 at, float size) { if (State.Value == Mood.Patrol || State.Value == Mood.Search) { area = at; areaSize = size; } }\n        /// <summary>The director has had enough of him"]]);
rep('draft/PlayerAvatar.cs',[["        [Rpc(SendTo.Owner)] public void MoveRpc(","        /// <summary>A figure got hold of you: no running for a while.</summary>\n        [Rpc(SendTo.Owner)] public void GrabbedRpc(Vector3 from) { Stamina = 0; winded = true; jolt = 2.5f; Keys.Rumble(0.8f, 0.8f, 0.5f); var to = from - transform.position; yaw = Quaternion.LookRotation(new Vector3(to.x, 0, to.z)).eulerAngles.y; }\n        [Rpc(SendTo.Owner)] public void MoveRpc("]]);
