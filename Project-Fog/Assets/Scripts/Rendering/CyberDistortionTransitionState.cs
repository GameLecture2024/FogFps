using UnityEngine;

namespace StoryIsWrong.Rendering
{
    public enum CyberDistortionTransitionMode
    {
        Glitch = 0,
        Lens = 1,
        Swirl = 2
    }

    public static class CyberDistortionTransitionState
    {
        public static float Progress { get; set; }
        public static CyberDistortionTransitionMode Mode { get; set; }
        public static float DistortionStrength { get; set; } = 0.08f;
        public static float GlitchStrength { get; set; } = 0.08f;
        public static float SwirlStrength { get; set; } = 5f;
        public static float LensStrength { get; set; } = 0.25f;
        public static float ChromaticOffset { get; set; } = 0.008f;
        public static float NoiseScale { get; set; } = 48f;
        public static Color OverlayColor { get; set; } = new Color(0.015f, 0.01f, 0.03f, 1f);
        public static Color AccentColor { get; set; } = new Color(0f, 0.9f, 1f, 1f);
        public static float OverlayStrength { get; set; } = 0.45f;

        public static void ApplyGlobals()
        {
            Shader.SetGlobalFloat(ShaderIds.Progress, Mathf.Clamp01(Progress));
            Shader.SetGlobalFloat(ShaderIds.Mode, (float)Mode);
            Shader.SetGlobalFloat(ShaderIds.Time, Time.time);
            Shader.SetGlobalFloat(ShaderIds.DistortionStrength, Mathf.Clamp(DistortionStrength, 0f, 0.25f));
            Shader.SetGlobalFloat(ShaderIds.GlitchStrength, Mathf.Clamp(GlitchStrength, 0f, 0.25f));
            Shader.SetGlobalFloat(ShaderIds.SwirlStrength, Mathf.Clamp(SwirlStrength, -12f, 12f));
            Shader.SetGlobalFloat(ShaderIds.LensStrength, Mathf.Clamp(LensStrength, -1f, 1f));
            Shader.SetGlobalFloat(ShaderIds.ChromaticOffset, Mathf.Clamp(ChromaticOffset, 0f, 0.03f));
            Shader.SetGlobalFloat(ShaderIds.NoiseScale, Mathf.Clamp(NoiseScale, 1f, 120f));
            Shader.SetGlobalColor(ShaderIds.OverlayColor, OverlayColor);
            Shader.SetGlobalColor(ShaderIds.AccentColor, AccentColor);
            Shader.SetGlobalFloat(ShaderIds.OverlayStrength, Mathf.Clamp01(OverlayStrength));
        }

        private static class ShaderIds
        {
            internal static readonly int Progress = Shader.PropertyToID("_SIW_CyberDistortionProgress");
            internal static readonly int Mode = Shader.PropertyToID("_SIW_CyberDistortionMode");
            internal static readonly int Time = Shader.PropertyToID("_SIW_CyberDistortionTime");
            internal static readonly int DistortionStrength = Shader.PropertyToID("_SIW_CyberDistortionDistortionStrength");
            internal static readonly int GlitchStrength = Shader.PropertyToID("_SIW_CyberDistortionGlitchStrength");
            internal static readonly int SwirlStrength = Shader.PropertyToID("_SIW_CyberDistortionSwirlStrength");
            internal static readonly int LensStrength = Shader.PropertyToID("_SIW_CyberDistortionLensStrength");
            internal static readonly int ChromaticOffset = Shader.PropertyToID("_SIW_CyberDistortionChromaticOffset");
            internal static readonly int NoiseScale = Shader.PropertyToID("_SIW_CyberDistortionNoiseScale");
            internal static readonly int OverlayColor = Shader.PropertyToID("_SIW_CyberDistortionOverlayColor");
            internal static readonly int AccentColor = Shader.PropertyToID("_SIW_CyberDistortionAccentColor");
            internal static readonly int OverlayStrength = Shader.PropertyToID("_SIW_CyberDistortionOverlayStrength");
        }
    }
}
