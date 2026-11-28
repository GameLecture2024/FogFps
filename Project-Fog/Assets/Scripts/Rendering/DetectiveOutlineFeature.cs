using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.Rendering
{
    public sealed class DetectiveOutlineFeature : ScriptableRendererFeature
    {
        [Serializable]
        public sealed class Settings
        {
            public Color outlineColor = new Color(0.15f, 0.85f, 1f, 1f);
            [Range(0f, 0.08f)]
            public float outlineWidth = 0.022f;
        }

        public Settings settings = new Settings();

        private DetectiveOutlinePass pass;
        private Material outlineMaterial;

        public override void Create()
        {
            Shader shader = Shader.Find("StoryIsWrong/DetectiveOutline");
            if (shader != null)
                outlineMaterial = CoreUtils.CreateEngineMaterial(shader);

            pass = new DetectiveOutlinePass(outlineMaterial);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (DetectableObject.ActiveSet.Count == 0) return;
            pass.UpdateSettings(settings.outlineColor, settings.outlineWidth);
            renderer.EnqueuePass(pass);
        }

        protected override void Dispose(bool disposing)
        {
            CoreUtils.Destroy(outlineMaterial);
        }
    }
}
