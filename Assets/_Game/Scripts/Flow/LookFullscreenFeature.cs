using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Flow
{
    /// <summary>
    /// Fullscreen URP pass used by contact shadows and volumetric rays.
    /// </summary>
    public abstract class LookFullscreenFeature : ScriptableRendererFeature
    {
        public Material material;
        public RenderPassEvent passEvent = RenderPassEvent.BeforeRenderingPostProcessing;

        LookPass _pass;

        public override void Create()
        {
            _pass = new LookPass(name);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (material == null || renderingData.cameraData.cameraType != CameraType.Game)
                return;
            _pass.renderPassEvent = passEvent;
            _pass.Setup(material);
            renderer.EnqueuePass(_pass);
        }

        sealed class LookPass : ScriptableRenderPass
        {
            readonly string _name;
            Material _material;

            public LookPass(string name)
            {
                _name = name;
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            public void Setup(Material material)
            {
                _material = material;
            }

            class PassData
            {
                public TextureHandle source;
                public Material material;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (_material == null)
                    return;
                var resources = frameData.Get<UniversalResourceData>();
                var cameraData = frameData.Get<UniversalCameraData>();
                var desc = cameraData.cameraTargetDescriptor;
                desc.depthBufferBits = 0;
                desc.msaaSamples = 1;
                TextureHandle destination = UniversalRenderer.CreateRenderGraphTexture(renderGraph, desc, _name, false);

                using (var builder = renderGraph.AddRasterRenderPass<PassData>(_name, out var passData))
                {
                    passData.source = resources.activeColorTexture;
                    passData.material = _material;
                    builder.UseTexture(passData.source);
                    builder.UseTexture(resources.cameraDepthTexture);
                    builder.SetRenderAttachment(destination, 0);
                    builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
                    {
                        Blitter.BlitTexture(context.cmd, data.source, new Vector4(1f, 1f, 0f, 0f), data.material, 0);
                    });
                }

                using (var builder = renderGraph.AddRasterRenderPass<PassData>(_name + " Copy", out var passData))
                {
                    passData.source = destination;
                    passData.material = null;
                    builder.UseTexture(passData.source);
                    builder.SetRenderAttachment(resources.activeColorTexture, 0);
                    builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
                    {
                        Blitter.BlitTexture(context.cmd, data.source, new Vector4(1f, 1f, 0f, 0f), 0, false);
                    });
                }
            }
        }
    }
}
