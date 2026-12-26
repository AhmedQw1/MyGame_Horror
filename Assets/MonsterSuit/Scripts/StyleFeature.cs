using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>Draws the style over the picture, before glow and film grain. Costs nothing while no volume asks for it.</summary>
    public class StyleFeature : ScriptableRendererFeature
    {
        public Shader shader; Material material; Pass pass;
        public override void Create() { pass = new Pass { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing }; }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            var kind = data.cameraData.cameraType; if (shader == null || kind != CameraType.Game && kind != CameraType.SceneView || !data.cameraData.postProcessEnabled) return;
            var style = VolumeManager.instance.stack.GetComponent<StyleVolume>(); if (style == null || !style.Any) return;
            if (material == null) material = CoreUtils.CreateEngineMaterial(shader); pass.material = material; pass.requiresIntermediateTexture = true; renderer.EnqueuePass(pass);
        }
        protected override void Dispose(bool all) { CoreUtils.Destroy(material); material = null; }

        class Pass : ScriptableRenderPass
        {
            public Material material;
            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                // The volumes are worked out per camera, so the settings are read here and not a step earlier.
                var style = VolumeManager.instance.stack.GetComponent<StyleVolume>(); if (style == null || !style.Any) return; style.Fill(material);
                var all = frame.Get<UniversalResourceData>(); if (all.isActiveTargetBackBuffer) return; var from = all.activeColorTexture; var d = graph.GetTextureDesc(from); d.name = "_Styled"; d.clearBuffer = false; d.depthBufferBits = DepthBits.None; var to = graph.CreateTexture(d);
                graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(from, to, material, 0), "Style"); all.cameraColor = to;
            }
        }
    }
}
