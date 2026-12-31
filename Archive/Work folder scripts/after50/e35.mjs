import {ed} from './ed.mjs'
ed('Scripts/Places.cs',[
['public Vector3 tunnel; AudioSource','public Vector3 tunnel; /** <summary>Where the siding crosses the street. The wheels tell you so.</summary> */ public float rails = float.NaN; float drove = float.NaN; AudioSource'],
['            if (!on || quiet > 0) return;','            var van = Van.Instance; if (van != null && van.IsSpawned) { float z = van.transform.position.z; if (on && !float.IsNaN(drove) && (drove - rails) * (z - rails) < 0f && Mathf.Abs(z - drove) < 3f) Sfx.At("rail_bump", van.transform.position, Mathf.Clamp01(Mathf.Abs(van.Speed) / 7f)); drove = z; }\n            if (!on || quiet > 0) return;'],
])
ed('Editor/Outside.Living.cs',[['places.tunnel = T(0, 0, 2f);','places.tunnel = T(0, 0, 2f); { float best = 99f; for (float t = 0; t < 4.99f; t += 0.01f) { var p = Siding(t, out _); if (Mathf.Abs(p.x + 9f) < best) { best = Mathf.Abs(p.x + 9f); places.rails = p.z; } } }']])
