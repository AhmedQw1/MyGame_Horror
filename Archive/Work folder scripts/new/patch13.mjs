import fs from 'fs';
let f='st2/Assets/MonsterSuit/Editor/Works.Fun.cs', t=fs.readFileSync(f,'utf8'); const R=(a,b)=>{ if(t.split(a).length!==2) throw a.slice(0,80); t=t.replace(a,()=>b); };
R('t.gameObject.SetActive(false); return t; }\n            return new[]\n            {\n                Put_(PartyHat("Wear hat", head), V(0, 0.25f, 0.02f), V(-8, 0, 9)), Put_(Part("Wear nose", head, () => Ball("hazard red", Vector3.zero, V(0.056f, 0.056f, 0.056f), 13, 9)), V(0, 0.085f, 0.135f), Vector3.zero),',
`t.gameObject.SetActive(false); return t; }
            // The mask, the goggles and the cap decide where a thing sits, so they are measured.
            var skin = new List<Vector3>(); foreach (var r in person.GetComponentsInChildren<SkinnedMeshRenderer>()) { var m = new Mesh(); r.BakeMesh(m, true); foreach (var v in m.vertices) skin.Add(r.transform.TransformPoint(v) - p); UnityEngine.Object.DestroyImmediate(m); } foreach (var r in person.GetComponentsInChildren<MeshFilter>()) foreach (var v in r.sharedMesh.vertices) skin.Add(r.transform.TransformPoint(v) - p);
            float Top_() => skin.Where(v => v.x * v.x + (v.z - 0.02f) * (v.z - 0.02f) < 0.0036f && v.y < 0.5f).Select(v => v.y).DefaultIfEmpty(0.22f).Max(); float Front(float a, float b, float wide) => skin.Where(v => v.y > a && v.y < b && Mathf.Abs(v.x) < wide && v.z < 0.5f).Select(v => v.z).DefaultIfEmpty(0.12f).Max(); float top = Top_(), nose = Front(0.02f, 0.09f, 0.05f), eyes = Front(0.1f, 0.15f, 0.08f); Debug.Log("[MonsterSuit] head: top " + top + " nose " + nose + " eyes " + eyes + " from " + skin.Count);
            return new[]
            {
                Put_(PartyHat("Wear hat", head), V(0, top - 0.03f, 0.015f), V(-8, 0, 9)), Put_(Part("Wear nose", head, () => Ball("hazard red", Vector3.zero, V(0.078f, 0.078f, 0.078f), 15, 10)), V(0, 0.06f, nose + 0.012f), Vector3.zero),`);
R('V(0, 0.115f, 0.13f), Vector3.zero),','V(0, 0.125f, eyes + 0.006f), Vector3.zero),');
R('V(s * 0.038f, 0, 0), 0.031f, 0.0045f','V(s * 0.046f, 0, 0), 0.038f, 0.006f'); R('V(s * 0.038f, 0, -0.002f), Vector3.forward, Line2(0, 0.029f','V(s * 0.046f, 0, -0.002f), Vector3.forward, Line2(0, 0.036f'); R('V(s * 0.069f, 0, 0), V(s * 0.079f, 0, -0.1f)','V(s * 0.084f, 0, 0), V(s * 0.092f, 0, -0.12f)');
fs.writeFileSync(f,t);
f='st2/Assets/MonsterSuit/Scripts/Screens.cs'; t=fs.readFileSync(f,'utf8');
R('First comes the power, then more orders. They change every night.','First Merry wants his face back, then he lights the place. The other jobs change every night.');
fs.writeFileSync(f,t);
