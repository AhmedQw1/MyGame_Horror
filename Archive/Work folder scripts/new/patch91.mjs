import fs from 'fs';
const S = 'C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function edit(file, pairs) {
  let t = fs.readFileSync(S + file, 'utf8'); const crlf = t.includes('\r\n'); if (crlf) t = t.replace(/\r\n/g, '\n');
  for (const [a, b] of pairs) { const n = t.split(a).length - 1; if (n !== 1) { console.log(file, 'FOUND', n, 'TIMES:', a.slice(0, 90)); process.exitCode = 1; continue; } t = t.replace(a, () => b); }
  fs.writeFileSync(S + file, crlf ? t.replace(/\n/g, '\r\n') : t); console.log(file, 'ok');
}

// 1. Both power states have to be stored for exactly the same points. The second bake placed its points anew (a lit bulb counts as a thing, a dark one does not),
//    and the light of the first state was then read at the wrong places: colored squares on walls and floors with the power off.
edit('Editor/Factory.cs', [
  [`foreach (var on in new[] { false, true })
                {
                    Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff; bool ok = Lightmapping.Bake();`,
   `var keep = typeof(UnityEngine.Rendering.AdaptiveProbeVolumes).GetField("s_IsFreezingPlacement", BindingFlags.NonPublic | BindingFlags.Static);
            foreach (var on in new[] { false, true })
                {
                    // The second state must use exactly the points of the first. Placed anew, they came out different (a lit bulb counts as a thing, a dark one does not), and the first state was read at the wrong places: colored squares on every wall.
                    keep.SetValue(null, on); Power(on); ProbeReferenceVolume.instance.lightingScenario = on ? PowerOn : PowerOff; bool ok = Lightmapping.Bake();`],
  [`            Say(Calm.Smooth(set));
`, `            keep.SetValue(null, false); long Size(string state) => new FileInfo(LightDir + "/Bounce-" + state + ".CellData.bytes").Length; if (Size(PowerOff) != Size(PowerOn)) Debug.LogError("[MonsterSuit] LIGHT: the two power states are stored for different points: " + Size(PowerOff) + " and " + Size(PowerOn) + " bytes");
            Say(Calm.Smooth(set));
`],
]);

// 2. The evening-out never passes on a broken number, and says how many there were.
edit('Editor/Calm.cs', [
  [`int a = start + i * 8, g = start + count * 8 + i * 4, b = start + count * 12 + i * 4; var c = new Vector3(Mathf.HalfToFloat(Half(a)), Mathf.HalfToFloat(Half(a + 2)), Mathf.HalfToFloat(Half(a + 4)));`,
   `int a = start + i * 8, g = start + count * 8 + i * 4, b = start + count * 12 + i * 4; var c = new Vector3(Mathf.HalfToFloat(Half(a)), Mathf.HalfToFloat(Half(a + 2)), Mathf.HalfToFloat(Half(a + 4))); if (!(c.x >= 0 && c.y >= 0 && c.z >= 0 && c.x < 50 && c.y < 50 && c.z < 50)) { broken++; continue; }`],
  [`var bytes = System.IO.File.ReadAllBytes(path); var dots = new Dictionary<Vector3Int, Dot>();`,
   `var bytes = System.IO.File.ReadAllBytes(path); var dots = new Dictionary<Vector3Int, Dot>(); int broken = 0;`],
  [`said += "Most uneven rooms: " + Rooms() + ". ";`, `if (broken > 0) { said += "BROKEN NUMBERS: " + broken + ". "; Debug.LogError("[MonsterSuit] LIGHT: " + broken + " points of " + name + " hold numbers that cannot be light"); } said += "Most uneven rooms: " + Rooms() + ". ";`],
]);

// 3. Viewpoints: the floor to stand on has to be loaded first.
edit('Editor/Check.cs', [
  [`Physics.SyncTransforms(); all = new List<P>(); var kinds = new Dictionary<string, List<Bounds>>();`,
   `Physics.SyncTransforms(); UnityEngine.AI.NavMesh.RemoveAllNavMeshData(); var walk = Object.FindAnyObjectByType<WalkFloor>(); if (walk != null) UnityEngine.AI.NavMesh.AddNavMeshData(walk.data); all = new List<P>(); var kinds = new Dictionary<string, List<Bounds>>();`],
]);

// 4. Soap foam: fine bubbles on top of the large shapes.
edit('Editor/Art.cs', [
  [`cloth = key == "Merry" || heads || key.StartsWith("Float_"); Key(m, "_DETAIL_MULX2", cloth);`,
   `cloth = key == "Merry" || heads || key.StartsWith("Float_"), foam = key == "Foam_floor"; Key(m, "_DETAIL_MULX2", cloth || foam);
            if (foam) { m.SetTexture("_DetailAlbedoMap", Tex("Props/Foam_bubbles_detail")); m.SetTexture("_DetailNormalMap", Tex("Props/Foam_bubbles_normal")); m.SetTextureScale("_DetailAlbedoMap", new Vector2(18, 10.7f)); m.SetFloat("_DetailAlbedoMapScale", 1f); m.SetFloat("_DetailNormalMapScale", 1f); }`],
]);
