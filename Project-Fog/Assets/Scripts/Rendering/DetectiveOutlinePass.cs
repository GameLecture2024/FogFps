using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.Rendering
{
    public sealed class DetectiveOutlinePass : ScriptableRenderPass
    {
        private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
        private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");

        private readonly Material outlineMaterial;

        public DetectiveOutlinePass(Material outlineMaterial)
        {
            this.outlineMaterial = outlineMaterial;
            renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
        }

        public void UpdateSettings(Color color, float width)
        {
            if (outlineMaterial == null) return;
            outlineMaterial.SetColor(OutlineColorId, color);
            outlineMaterial.SetFloat(OutlineWidthId, width);
        }

        public void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (outlineMaterial == null || DetectableObject.ActiveSet.Count == 0) return;

            CommandBuffer cmd = CommandBufferPool.Get("DetectiveOutline");

            foreach (Renderer renderer in DetectableObject.ActiveSet)
            {
                if (renderer == null || !renderer.isVisible) continue;
                int count = renderer.sharedMaterials.Length;
                for (int i = 0; i < count; i++)
                    cmd.DrawRenderer(renderer, outlineMaterial, i);
            }

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
    }
}
