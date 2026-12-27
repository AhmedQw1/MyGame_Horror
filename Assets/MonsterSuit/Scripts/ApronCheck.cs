using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>For the tests: seen from the front, which parts of the legs lie in front of the apron although the apron should cover them.</summary>
    public class ApronCheck
    {
        const int W = 120, H = 170; readonly Transform root; readonly SkinnedMeshRenderer skin; readonly int[] tris, legs, skinned, hide; readonly float[] front = new float[W * H], back = new float[W * H]; readonly Mesh baked = new Mesh(); readonly List<Vector3> spots = new List<Vector3>(); readonly float[] map = new float[W * H];
        public ApronCheck(Transform root)
        {
            this.root = root; skin = root.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(q => q.sharedMesh.vertexCount).First(); tris = skin.sharedMesh.GetTriangles(Array.FindIndex(skin.sharedMaterials, q => q.name.StartsWith("HushApron"))); var names = skin.bones.Select(q => q.name).ToArray(); var weights = skin.sharedMesh.boneWeights; var leather = new HashSet<int>(tris);
            legs = Enumerable.Range(0, weights.Length).Where(i => !leather.Contains(i) && names[weights[i].boneIndex0] is var n && (n.StartsWith("thigh") || n.StartsWith("calf") || n.StartsWith("foot"))).ToArray();
            var mine = new HashSet<int>(legs); var all = skin.sharedMesh.triangles; var some = new List<int>(); for (int k = 0; k < all.Length; k += 3) if (mine.Contains(all[k]) && mine.Contains(all[k + 1]) && mine.Contains(all[k + 2])) { some.Add(all[k]); some.Add(all[k + 1]); some.Add(all[k + 2]); } skinned = some.ToArray(); hide = leather.ToArray();
        }

        /// <summary>After Look: how many points of the leather are inside a leg, and how deep the worst one is below the skin. This also finds an edge that disappears in a thigh.</summary>
        public (int n, float far, Vector3 at) Sunk()
        {
            Array.Fill(front, -9f); Array.Fill(back, 9f); for (int k = 0; k < skinned.Length; k += 3) Fill(skinned[k], skinned[k + 1], skinned[k + 2]); int n = 0; float far = 0; Vector3 worst = default;
            foreach (int i in hide) { var q = spots[i]; int x = Mathf.RoundToInt((q.x + 0.6f) * 100), y = Mathf.RoundToInt(q.y * 100); if (x < 0 || y < 0 || x >= W || y >= H) continue; float f = front[y * W + x]; if (f < -5 || q.z > f - 0.003f || q.z < back[y * W + x]) continue; n++; if (f - q.z > far) { far = f - q.z; worst = q; } } return (n, far, worst);
        }
        void Fill(int i, int j, int l)
        {
            Vector3 a = spots[i], b = spots[j], c = spots[l]; float area = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y); if (Mathf.Abs(area) < 1e-7f) return; int x0 = Mathf.Max(0, (int)((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) + 0.6f) * 100)), x1 = Mathf.Min(W - 1, (int)((Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 0.6f) * 100) + 1), y0 = Mathf.Max(0, (int)(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) * 100)), y1 = Mathf.Min(H - 1, (int)(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) * 100) + 1);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float px = x * 0.01f - 0.6f, py = y * 0.01f, u = ((b.x - px) * (c.y - py) - (c.x - px) * (b.y - py)) / area, w = ((c.x - px) * (a.y - py) - (a.x - px) * (c.y - py)) / area, s = 1 - u - w; if (u < 0 || w < 0 || s < 0) continue; int at = y * W + x; float z = a.z * u + b.z * w + c.z * s; front[at] = Mathf.Max(front[at], z); back[at] = Mathf.Min(back[at], z); }
        }
        public override string ToString() => legs.Length + " points of the legs, " + tris.Length / 3 + " faces of leather";

        /// <summary>How many points come through, how far the worst one, and where it is: to the side, up, to the front.</summary>
        public (int n, float far, Vector3 at) Look()
        {
            skin.BakeMesh(baked, true); baked.GetVertices(spots); var m = root.worldToLocalMatrix * skin.transform.localToWorldMatrix; for (int i = 0; i < spots.Count; i++) spots[i] = m.MultiplyPoint3x4(spots[i]); Array.Fill(map, -9f);
            for (int k = 0; k < tris.Length; k += 3)
            {
                Vector3 a = spots[tris[k]], b = spots[tris[k + 1]], c = spots[tris[k + 2]]; float area = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y); if (Mathf.Abs(area) < 1e-7f) continue; int x0 = Mathf.Max(0, (int)((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) + 0.6f) * 100)), x1 = Mathf.Min(W - 1, (int)((Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 0.6f) * 100) + 1), y0 = Mathf.Max(0, (int)(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) * 100)), y1 = Mathf.Min(H - 1, (int)(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) * 100) + 1);
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float px = x * 0.01f - 0.6f, py = y * 0.01f, u = ((b.x - px) * (c.y - py) - (c.x - px) * (b.y - py)) / area, w = ((c.x - px) * (a.y - py) - (a.x - px) * (c.y - py)) / area, s = 1 - u - w; if (u < 0 || w < 0 || s < 0) continue; int at = y * W + x; map[at] = Mathf.Max(map[at], a.z * u + b.z * w + c.z * s); }
            }
            int n = 0; float far = 0; Vector3 worst = default; foreach (int i in legs) { var q = spots[i]; int x = Mathf.RoundToInt((q.x + 0.6f) * 100), y = Mathf.RoundToInt(q.y * 100); if (x < 3 || y < 0 || x >= W - 3 || y >= H || map[y * W + x - 3] < -5 || map[y * W + x + 3] < -5) continue; float d = map[y * W + x]; if (d < -5 || q.z < d + 0.003f) continue; n++; if (q.z - d > far) { far = q.z - d; worst = q; } } return (n, far, worst);
        }
    }
}
