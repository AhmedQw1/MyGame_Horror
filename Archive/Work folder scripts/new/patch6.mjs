// Stage 2 corrections after the first map check, and the places that stage 3 needs.
import fs from 'fs'; const R = process.argv[2] + '/Assets/MonsterSuit/'; let bad = 0;
function edit(file, ...pairs) { let s = fs.readFileSync(R + file, 'utf8').replace(/\r\n/g, '\n'); for (const [a, b] of pairs) { const n = s.split(a).length - 1; if (n !== 1) { console.log('NOT ' + n + 'x in ' + file + ': ' + a.slice(0, 110)); bad++; continue } s = s.replace(a, () => b) } fs.writeFileSync(R + file, s) }
edit('Editor/Works.Quests.cs',
  ['(V(-8f, 1.85f, 28.86f), 180f), (V(-13.3f, 1.8f, -1.14f), 180f), (V(12.14f, 1.85f, 31.2f), 90f), (V(-12.14f, 5.7f, -5.6f), 270f), (V(11.86f, 1.85f, 22.3f), 270f)', '(V(-8.84f, 1.85f, 28.825f), 180f), (V(-13.3f, 1.8f, -1.175f), 180f), (V(12.175f, 1.85f, 31.2f), 90f), (V(-12.175f, 5.7f, -2.75f), 270f), (V(11.825f, 1.85f, 20.9f), 270f)'],
  ['(-14.7f, 4.95f, 14f), (10.9f, 0.95f, 19.9f)', '(-13.2f, 4f, 15.4f), (9.7f, 0.95f, 19.9f)'], ['(17.2f, 0.86f, 17.5f), (-8.1f', '(17.02f, 0.86f, 18.0f), (-8.1f'],
  ['Places("Hat places", (21.4f, 0.76f, 31.5f)', 'Places("Hat places", (21.35f, 0.76f, 31.95f)'], ['(25.2f, 0f, 11.6f), (-0.3f, 0.7f, -20f)', '(25.5f, 0f, 10.3f), (1.2f, 0f, -18.7f)'], ['(-21f, 0f, 22.6f), (4.9f, 0f, -19.6f), (-5.4f, 0f, 12.2f)', '(-21f, 0f, 22.6f), (4.9f, 0f, -19.6f), (-4.6f, 0f, 9.9f)'],
  ['V(14.4f, -3f, 46.7f)', 'V(14.4f, -3f, 46.6f)'], ['V(-4.2f, 3.52f, 32.14f)', 'V(-4.2f, 3.52f, 32.112f)'], ['On(-0.96f + i * 0.64f, 2.2f, 1.5f)', 'On(-0.96f + i * 0.64f, 2.2f, 1.44f)'],
  ['V(R(-3.6f, 3.6f), 0, R(-2.1f, 2.1f))', 'V(R(-3.45f, 3.45f), 0, R(-2.1f, 2.1f))'],
  ['0.006f, 5, 0.1f); for (int i = 0; i < 6; i++) { float x = -1.38f + i * 0.552f; Beam("paper"', '0.006f, 5, 0.1f); foreach (var s in new[] { -1.72f, 1.72f }) Tube("brass", new[] { V(s, 1.06f, 26.05f), V(s, 2.74f, 26.05f) }, 0.018f, 8, 0); Beam("wood", V(0, 2.6f, 26.062f), V(3.44f, 0.26f, 0.02f)); for (int i = 0; i < 6; i++) { float x = -1.38f + i * 0.552f; Beam("paper"']);
edit('Editor/Check.cs', ['            ("^WALL .*Time clock body", "let into the wall"),', `            ("^CUT .*Order face/.*(cloth red|merry|Tongue|Tooth)", "teeth, tongue and gums of one face"), ("^CUT .*Audience/Guest", "they sit in their seats"), ("^(CUT|REST|FLOAT) .*(Gerald's arm)", "his arm comes out of his sleeve"), ("^CUT .*(Order spin/Drum inside|Order float/Cake panel)", "built into it"), ("^FLOAT .*Works/Coat 0/", "coats hang on hooks when the night begins"), ("^(CUT|SOLID|FLOAT|REST|HIDDEN|WALL) .*(On the belt|/Loose |Side seat|Lost crew|Passenger|Birthday hat|Parade|Head of a friend|Toy |Wear )", "moves or is only there sometimes"), ("^(CUT|FLOAT) .*Barrels .*Barrel|^(CUT|FLOAT) .*Boxes .*Box", "a pile"),
            ("^WALL .*Time clock body", "let into the wall"),`]);
edit('Editor/Works.cs', ['PaintSheet(); Exit(); TimeClock(); Ways(); People(); Car();', 'Belts(); PaintSheet(); Exit(); TimeClock(); Ways(); People(); Car(); Fun();'],
  ['k.suits = kinds.Select(q => Person(q, w)).ToArray();', 'k.suits = kinds.Select(q => { var b = Person(q, w); b.gameObject.AddComponent<Dance>(); return b; }).ToArray();'],
  ['me.person.AddComponent<SeatPose>();', 'me.person.AddComponent<SeatPose>(); me.wears = Wears(me.person.transform);']);
edit('Editor/Shell.cs', ['X("gate", 22.8f, 13, 2f, 3f),', 'X("gate", 22.8f, 13, 2f, 3f), X("window", 19.75f, 13, 2.8f, 1.2f, 1.2f),']);
edit('Editor/Furnish.Show.cs',
  ['for (int k = 0; k < 4; k++) Head(k, 24.9f, 0.82f, 20.6f + k * 1.9f, 270 + D(-30, 30), 0.95f);', `foreach (var z in new[] { 19.72f, 27.58f }) Chute(V(24.9f, 0, z), z < 23 ? 0 : 180, 0.8f);
            // A second one, behind the window to the dye works. Whoever works there sees them pass.
            for (int k = 0; k < 7; k++) { float x = 13.9f + k * 1.13f; Tube("steel", new[] { V(x, 1.245f, 13.32f), V(x, 1.245f, 14.12f) }, 0.055f, 12, 0); if (k % 2 == 0) foreach (var z in new[] { 13.32f, 14.12f }) Beam("iron", V(x, 0.62f, z), V(0.06f, 1.24f, 0.06f)); } Beam("strip", V(17.3f, 1.31f, 13.72f), V(7.6f, 0.02f, 0.62f)); Beam("strip", V(17.3f, 1.185f, 13.72f), V(7.6f, 0.012f, 0.62f)); foreach (var z in new[] { 13.32f, 14.12f }) Beam("yellow", V(17.3f, 1.26f, z), V(7.7f, 0.15f, 0.05f)); Solid("Belt", V(17.3f, 0.68f, 13.72f), V(8.1f, 1.36f, 0.9f)); foreach (var x in new[] { 13.46f, 21.14f }) Chute(V(x, 0, 13.72f), x < 17 ? 90 : 270, 1.32f);`],
  ['Sign("Poster_Family", 14f, 2f, 13.16f, 0, 0.85f, 1.2f);', 'Sign("Poster_Family", 25.84f, 2.1f, 21.4f, 270, 0.85f, 1.2f);'],
  ['        static void Laundry()\n', `        /// <summary>The box in which a belt ends. Rubber strips hang in front of it, and nobody has looked behind them.</summary>
        static void Chute(Vector3 at, float yaw, float top) { var q = Turn(yaw); foreach (var s in new[] { -1, 1 }) Beam("panel", at + q * V(s * 0.45f, top + 0.42f, -0.1f), V(0.05f, 0.9f, 0.62f), q); Beam("panel", at + q * V(0, top + 0.88f, -0.1f), V(0.95f, 0.05f, 0.62f), q); Beam("panel", at + q * V(0, top + 0.42f, -0.42f), V(0.95f, 0.95f, 0.04f), q); for (int i = 0; i < 6; i++) Beam("strip", at + q * V(-0.36f + i * 0.144f, top + 0.52f, 0.19f), V(0.13f, 0.68f, 0.008f), q); foreach (var s in new[] { -1, 1 }) Beam("iron", at + q * V(s * 0.45f, top / 2, -0.38f), V(0.06f, top, 0.06f), q); Solid("Chute", at + q * V(0, top + 0.42f, -0.1f), V(0.96f, 0.96f, 0.64f), q); }

        static void Laundry()
`],
  ['            // The balcony, where nobody has sat for a long time.\n', '            foreach (var p in SideSeats()) { P("plastic_monobloc_chair_01", p.x, p.z, p.x < 0 ? 12 : -12); }\n            // The balcony, where nobody has sat for a long time.\n'],
  ['        static void Theater()\n', '        /// <summary>Loose chairs next to the side aisles.</summary>\n        public static IEnumerable<Vector3> SideSeats() { foreach (var z in new[] { 32.8f, 34.1f, 35.4f, 36.7f, 38f }) foreach (var s in new[] { -1, 1 }) yield return V(s * 9.6f, 0, z); }\n        static void Theater()\n']);
edit('Editor/Grounds.cs', ['            // Bunting between poles.\n', '            Block("Cannon", V(40.6f, 0.6f, 43.4f), V(1.0f, 1.2f, 1.3f), Quaternion.Euler(0, 215, 0));\n            // Bunting between poles.\n']);
edit('Scripts/Audience.cs', ['public void ServerSeat(int count, ulong must = 0) { ulong s = must;', 'public void ServerSeat(int count, ulong must = 0, ulong free = 0) { ulong s = must & ~free;'], ['if ((s >> k & 1) != 0) continue; s |= 1ul << k;', 'if (((s | free) >> k & 1) != 0) continue; s |= 1ul << k;']);
edit('Scripts/Gadgets.cs', ['Audience.Instance.ServerSeat(52, Audience.Instance.Seated.Value);', 'Audience.Instance.ServerSeat(52, Audience.Instance.Seated.Value, 1ul << 48 | 1ul << 49 | 1ul << 54 | 1ul << 55);'],
  ['    /// <summary>A lever, a barrel and four kilos of confetti.', `    /// <summary>Toys lie somewhere else every night. Most of them exactly where you put your foot.</summary>
    public class Toybox : NetworkBehaviour
    {
        public Item[] toys; public Transform[] spots; bool done;
        void Update() { if (done || !IsSpawned || !IsServer || GameDirector.Instance == null || !GameDirector.Instance.IsSpawned) return; done = true; var bag = new List<Transform>(spots); foreach (var t in toys) { int k = Random.Range(0, bag.Count); t.ServerPlace(bag[k].position, Random.value * 360f); bag.RemoveAt(k); } }
    }

    /// <summary>A lever, a barrel and four kilos of confetti.`],
  ['if (Mathf.Abs(d.y) < 1f && new Vector2(d.x, d.z).magnitude < wide) { Fell.Value = true; G.ServerNoise(transform.position, 15f); break; } }', 'if (Mathf.Abs(d.y) < 1f && new Vector2(d.x, d.z).magnitude < wide) { Fell.Value = true; G.ServerNoise(transform.position, 15f); break; } } if (IsServer && !Fell.Value) foreach (var m in Monster.All) if (m.IsSpawned && !m.Away && Vector3.Distance(m.transform.position, transform.position) < 0.8f) { Fell.Value = true; break; }']);
edit('Scripts/Nonsense.cs', [' bool up; NetworkVariable<byte> dummy;', ''],
  ['drum = Sfx.Endless(band[0].gameObject, "drum", 0f, 40f); organ = Sfx.Endless(band[3].gameObject, "organ", 0f, 46f); foreach (var b in band) b.gameObject.SetActive(true); Hide(); }', 'music = new GameObject("Band music").transform; music.SetParent(transform, false); drum = Sfx.Endless(music.gameObject, "drum", 0f, 40f); organ = Sfx.Endless(music.gameObject, "organ", 0f, 46f); Hide(); } Transform music;'],
  ['void Hide() { foreach (var b in band) foreach (var r in b.GetComponentsInChildren<Renderer>(true)) r.enabled = false; shown = false; }', 'void Hide() { foreach (var b in band) b.gameObject.SetActive(false); shown = false; }'],
  ['shown = true; angry = -1; foreach (var b in band) foreach (var r in b.GetComponentsInChildren<Renderer>(true)) r.enabled = true; if', 'shown = true; angry = -1; if'],
  ['band[i].transform.position = p; if (dir', 'band[i].transform.position = p; if (i == 0 || i == 3 && !band[0].gameObject.activeSelf) music.position = p + Vector3.up * 1.4f; if (dir']);
console.log(bad ? bad + ' PROBLEMS' : 'all changes made');
