using UnityEngine;

namespace StoryIsWrong.Rendering
{
    public static class BlurMosaicTransitionState
    {
        public static float Progress { get; set; }
        public static float MaxBlurRadius { get; set; } = 10f;
        public static float MaxMosaicSize { get; set; } = 36f;
        public static float VignetteStrength { get; set; } = 0.35f;
        public static Color OverlayColor { get; set; } = new Color(0.02f, 0.015f, 0.035f, 1f);
        public static float OverlayStrength { get; set; } = 0.35f;

        public static void ApplyGlobals()
        {
            Shader.SetGlobalFloat(ShaderIds.Progress, Mathf.Clamp01(Progress));
            Shader.SetGlobalFloat(ShaderIds.MaxBlurRadius, Mathf.Max(0f, MaxBlurRadius));
            Shader.SetGlobalFloat(ShaderIds.MaxMosaicSize, Mathf.Max(1f, MaxMosaicSize));
            Shader.SetGlobalFloat(ShaderIds.VignetteStrength, Mathf.Clamp01(VignetteStrength));
            Shader.SetGlobalColor(ShaderIds.OverlayColor, OverlayColor);
            Shader.SetGlobalFloat(ShaderIds.OverlayStrength, Mathf.Clamp01(OverlayStrength));
        }

        private static class ShaderIds
        {
            internal static readonly int Progress = Shader.PropertyToID("_SIW_BlurMosaicProgress");
            internal static readonly int MaxBlurRadius = Shader.PropertyToID("_SIW_BlurMosaicMaxBlurRadius");
            internal static readonly int MaxMosaicSize = Shader.PropertyToID("_SIW_BlurMosaicMaxMosaicSize");
            internal static readonly int VignetteStrength = Shader.PropertyToID("_SIW_BlurMosaicVignetteStrength");
            internal static readonly int OverlayColor = Shader.PropertyToID("_SIW_BlurMosaicOverlayColor");
            internal static readonly int OverlayStrength = Shader.PropertyToID("_SIW_BlurMosaicOverlayStrength");
        }
    }
}
