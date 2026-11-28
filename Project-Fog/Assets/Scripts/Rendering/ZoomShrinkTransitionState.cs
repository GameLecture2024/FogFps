using UnityEngine;

namespace StoryIsWrong.Rendering
{
    public enum ZoomShrinkTransitionMode
    {
        ZoomIn = 0,
        Shrink = 1
    }

    public static class ZoomShrinkTransitionState
    {
        public static float Progress { get; set; }
        public static ZoomShrinkTransitionMode Mode { get; set; }
        public static float ZoomStrength { get; set; } = 1.8f;
        public static float TwistStrength { get; set; } = 1.2f;
        public static float ShrinkScale { get; set; } = 0.18f;
        public static float EdgeSoftness { get; set; } = 0.06f;
        public static Color OverlayColor { get; set; } = new Color(0.015f, 0.01f, 0.025f, 1f);
        public static Color EdgeColor { get; set; } = new Color(0.45f, 0.9f, 1f, 1f);
        public static float EdgeIntensity { get; set; } = 1.4f;

        public static void ApplyGlobals()
        {
            Shader.SetGlobalFloat(ShaderIds.Progress, Mathf.Clamp01(Progress));
            Shader.SetGlobalFloat(ShaderIds.Mode, (float)Mode);
            Shader.SetGlobalFloat(ShaderIds.ZoomStrength, Mathf.Max(0f, ZoomStrength));
            Shader.SetGlobalFloat(ShaderIds.TwistStrength, TwistStrength);
            Shader.SetGlobalFloat(ShaderIds.ShrinkScale, Mathf.Clamp(ShrinkScale, 0.001f, 1f));
            Shader.SetGlobalFloat(ShaderIds.EdgeSoftness, Mathf.Clamp(EdgeSoftness, 0.001f, 0.3f));
            Shader.SetGlobalColor(ShaderIds.OverlayColor, OverlayColor);
            Shader.SetGlobalColor(ShaderIds.EdgeColor, EdgeColor);
            Shader.SetGlobalFloat(ShaderIds.EdgeIntensity, Mathf.Max(0f, EdgeIntensity));
        }

        private static class ShaderIds
        {
            internal static readonly int Progress = Shader.PropertyToID("_SIW_ZoomShrinkProgress");
            internal static readonly int Mode = Shader.PropertyToID("_SIW_ZoomShrinkMode");
            internal static readonly int ZoomStrength = Shader.PropertyToID("_SIW_ZoomShrinkZoomStrength");
            internal static readonly int TwistStrength = Shader.PropertyToID("_SIW_ZoomShrinkTwistStrength");
            internal static readonly int ShrinkScale = Shader.PropertyToID("_SIW_ZoomShrinkShrinkScale");
            internal static readonly int EdgeSoftness = Shader.PropertyToID("_SIW_ZoomShrinkEdgeSoftness");
            internal static readonly int OverlayColor = Shader.PropertyToID("_SIW_ZoomShrinkOverlayColor");
            internal static readonly int EdgeColor = Shader.PropertyToID("_SIW_ZoomShrinkEdgeColor");
            internal static readonly int EdgeIntensity = Shader.PropertyToID("_SIW_ZoomShrinkEdgeIntensity");
        }
    }
}
