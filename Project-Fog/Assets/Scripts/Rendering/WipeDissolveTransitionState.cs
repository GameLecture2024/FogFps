using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.Rendering
{
    public enum WipeDissolveTransitionMode
    {
        Wipe = 0,
        Dissolve = 1,
        WipeAndDissolve = 2
    }

    public static class WipeDissolveTransitionState
    {
        public static bool Enabled { get; set; }
        public static float Progress { get; set; }
        public static WipeDissolveTransitionMode Mode { get; set; } = WipeDissolveTransitionMode.WipeAndDissolve;
        public static Vector2 Direction { get; set; } = Vector2.right;
        public static float Softness { get; set; } = 0.08f;
        public static float NoiseScale { get; set; } = 38f;
        public static float NoiseStrength { get; set; } = 0.28f;
        public static float EdgeWidth { get; set; } = 0.08f;
        public static float Distortion { get; set; } = 0.018f;
        public static float PixelNoise { get; set; } = 0.18f;
        public static Color OverlayColor { get; set; } = new Color(0.015f, 0.01f, 0.025f, 1f);
        public static Color EdgeColor { get; set; } = new Color(0.45f, 0.95f, 1f, 1f);

        public static bool ShouldRender => Enabled || Progress > 0.0001f;

        public static void ApplyTo(Material material)
        {
            if (material == null)
            {
                return;
            }

            material.SetFloat(ShaderIds.Progress, Mathf.Clamp01(Progress));
            material.SetFloat(ShaderIds.Mode, (float)Mode);
            material.SetVector(ShaderIds.Direction, Direction.sqrMagnitude > 0.0001f ? Direction.normalized : Vector2.right);
            material.SetFloat(ShaderIds.Softness, Mathf.Max(0.001f, Softness));
            material.SetFloat(ShaderIds.NoiseScale, Mathf.Max(1f, NoiseScale));
            material.SetFloat(ShaderIds.NoiseStrength, Mathf.Clamp01(NoiseStrength));
            material.SetFloat(ShaderIds.EdgeWidth, Mathf.Max(0.001f, EdgeWidth));
            material.SetFloat(ShaderIds.Distortion, Mathf.Max(0f, Distortion));
            material.SetFloat(ShaderIds.PixelNoise, Mathf.Clamp01(PixelNoise));
            material.SetColor(ShaderIds.OverlayColor, OverlayColor);
            material.SetColor(ShaderIds.EdgeColor, EdgeColor);
        }

        public static void ApplyGlobals()
        {
            Shader.SetGlobalFloat(ShaderIds.Progress, Mathf.Clamp01(Progress));
            Shader.SetGlobalFloat(ShaderIds.Mode, (float)Mode);
            Shader.SetGlobalVector(ShaderIds.Direction, Direction.sqrMagnitude > 0.0001f ? Direction.normalized : Vector2.right);
            Shader.SetGlobalFloat(ShaderIds.Softness, Mathf.Max(0.001f, Softness));
            Shader.SetGlobalFloat(ShaderIds.NoiseScale, Mathf.Max(1f, NoiseScale));
            Shader.SetGlobalFloat(ShaderIds.NoiseStrength, Mathf.Clamp01(NoiseStrength));
            Shader.SetGlobalFloat(ShaderIds.EdgeWidth, Mathf.Max(0.001f, EdgeWidth));
            Shader.SetGlobalFloat(ShaderIds.Distortion, Mathf.Max(0f, Distortion));
            Shader.SetGlobalFloat(ShaderIds.PixelNoise, Mathf.Clamp01(PixelNoise));
            Shader.SetGlobalColor(ShaderIds.OverlayColor, OverlayColor);
            Shader.SetGlobalColor(ShaderIds.EdgeColor, EdgeColor);
        }

        private static class ShaderIds
        {
            internal static readonly int Progress = Shader.PropertyToID("_SIW_WipeDissolveProgress");
            internal static readonly int Mode = Shader.PropertyToID("_SIW_WipeDissolveMode");
            internal static readonly int Direction = Shader.PropertyToID("_SIW_WipeDissolveDirection");
            internal static readonly int Softness = Shader.PropertyToID("_SIW_WipeDissolveSoftness");
            internal static readonly int NoiseScale = Shader.PropertyToID("_SIW_WipeDissolveNoiseScale");
            internal static readonly int NoiseStrength = Shader.PropertyToID("_SIW_WipeDissolveNoiseStrength");
            internal static readonly int EdgeWidth = Shader.PropertyToID("_SIW_WipeDissolveEdgeWidth");
            internal static readonly int Distortion = Shader.PropertyToID("_SIW_WipeDissolveDistortion");
            internal static readonly int PixelNoise = Shader.PropertyToID("_SIW_WipeDissolvePixelNoise");
            internal static readonly int OverlayColor = Shader.PropertyToID("_SIW_WipeDissolveOverlayColor");
            internal static readonly int EdgeColor = Shader.PropertyToID("_SIW_WipeDissolveEdgeColor");
        }
    }
}
