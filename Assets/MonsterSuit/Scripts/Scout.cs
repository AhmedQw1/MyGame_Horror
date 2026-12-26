using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>The camera of the tests. It draws into memory after everything else has moved, so it needs no window and nobody at the computer is disturbed.</summary>
    [DefaultExecutionOrder(32000)]
    public class Scout : MonoBehaviour
    {
        [NonSerialized] public Camera cam; [NonSerialized] public RenderTexture picture; int left;
        /// <summary>True as soon as the picture is ready.</summary>
        public bool Ready => left == 0;
        public void Look(int frames) => left = frames;
        void LateUpdate()
        {
            if (left <= 0 || cam == null) return; left--; var q = new RenderPipeline.StandardRequest { destination = picture }; // This kind of request works out the volumes, the other one leaves the style away.
            if (RenderPipeline.SupportsRenderRequest(cam, q)) RenderPipeline.SubmitRenderRequest(cam, q); else { var was = cam.targetTexture; cam.targetTexture = picture; cam.Render(); cam.targetTexture = was; }
        }

        // ---------- which piece is on every pixel ----------

        /// <summary>One thing to draw, with a number of its own.</summary>
        public class Part { public Renderer r; public Material[] mats; public bool air; public int id; public string name; }
        /// <summary>Everything solid in the world. Glass, leaves and light are left out, you can see through them anyway.</summary>
        public static List<Part> Everything(Func<Renderer, bool> skip)
        {
            var list = new List<Part>(); var air = OpenAir.Find(); int id = 0;
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                if (r is not MeshRenderer && r is not SkinnedMeshRenderer || !r.enabled || skip != null && skip(r)) continue; bool outside = air != null && r.transform.IsChildOf(air.transform); if (!r.gameObject.activeInHierarchy && !outside) continue;
                if (outside && !r.gameObject.activeInHierarchy) { bool off = false; for (var t = r.transform; t != null && t != air.transform; t = t.parent) off |= !t.gameObject.activeSelf; if (off) continue; }
                if (r is MeshRenderer && (!r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null)) continue; if (r.shadowCastingMode == ShadowCastingMode.ShadowsOnly) continue; var up = r.transform.parent; list.Add(new Part { r = r, mats = r.sharedMaterials, air = outside, id = ++id, name = (up != null ? up.name + "/" : "") + r.name });
            }
            return list;
        }
        static readonly int Id = Shader.PropertyToID("_Id"), Both = Shader.PropertyToID("_Both"); static readonly Plane[] sides = new Plane[6];
        static bool Solid(Material m) => m != null && m.renderQueue < 2450 && !m.IsKeywordEnabled("_ALPHATEST_ON") && !m.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT");
        /// <summary>Red: number of the piece. Green: how far. Blue: 1 seen from the front, 0 from behind, 2 both sides count. Order turned round: for finding two faces in the same place.</summary>
        public static void Numbers(CommandBuffer b, RenderTexture into, Camera cam, List<Part> all, Material m, bool turned, float near = 0)
        {
            b.Clear(); b.SetGlobalFloat("_Peel", near); b.SetRenderTarget(into); b.ClearRenderTarget(true, true, Color.clear); b.SetViewProjectionMatrices(cam.worldToCameraMatrix, cam.projectionMatrix); GeometryUtility.CalculateFrustumPlanes(cam, sides);
            for (int k = 0; k < all.Count; k++)
            {
                var p = all[turned ? all.Count - 1 - k : k]; if (p.r == null || !GeometryUtility.TestPlanesAABB(sides, p.r.bounds)) continue;
                for (int s = 0; s < p.mats.Length; s++) { var q = p.mats[s]; if (!Solid(q)) continue; b.SetGlobalFloat(Id, p.id); b.SetGlobalFloat(Both, q.HasProperty("_Cull") && q.GetFloat("_Cull") < 0.5f ? 1 : 0); if (turned) b.DrawRenderer(p.r, m, s, 2); else { b.DrawRenderer(p.r, m, s, 0); b.DrawRenderer(p.r, m, s, 1); } }
            }
            Graphics.ExecuteCommandBuffer(b);
        }
    }
}
