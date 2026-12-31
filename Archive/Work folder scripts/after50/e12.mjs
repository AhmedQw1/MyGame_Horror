import {ed} from './ed.mjs'
ed('Scripts/AutoTest.Cost.cs',[['if (Arg("-mscost") == "count") yield break;',`if (Arg("-mscost") == "list")
            {
                var planes = GeometryUtility.CalculateFrustumPlanes(Camera.main); foreach (var grp in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(r => r.enabled && !r.forceRenderingOff && GeometryUtility.TestPlanesAABB(planes, r.bounds)).GroupBy(r => r.sharedMaterial != null ? r.sharedMaterial.name : "-").OrderByDescending(q => q.Count()))
                    Log("LIST " + spot + " " + grp.Key + " x" + grp.Count() + " tris " + grp.Sum(r => r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null ? (int)(f.sharedMesh.GetIndexCount(0) / 3) : 0) + " passes " + grp.First().sharedMaterial?.passCount + " casts " + grp.Count(r => r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) + " at " + (int)grp.Min(r => Mathf.Sqrt(r.bounds.SqrDistance(cam))) + ".." + (int)grp.Max(r => Mathf.Sqrt(r.bounds.SqrDistance(cam))));
                yield break;
            }
            if (Arg("-mscost") == "count") yield break;`]])
