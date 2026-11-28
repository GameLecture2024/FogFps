Shader "Hidden/StoryIsWrong/URP/Blur Mosaic Transition"
{
    Properties
    {
        _Progress ("Progress", Range(0,1)) = 0
        _MaxBlurRadius ("Max Blur Radius", Range(0,24)) = 10
        _MaxMosaicSize ("Max Mosaic Size", Range(1,96)) = 36
        _VignetteStrength ("Vignette Strength", Range(0,1)) = 0.35
        _OverlayColor ("Overlay Color", Color) = (0.02,0.015,0.035,1)
        _OverlayStrength ("Overlay Strength", Range(0,1)) = 0.35
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Opaque"
        }

        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "BlurMosaicTransition"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            float _SIW_BlurMosaicProgress;
            float _SIW_BlurMosaicMaxBlurRadius;
            float _SIW_BlurMosaicMaxMosaicSize;
            float _SIW_BlurMosaicVignetteStrength;
            float4 _SIW_BlurMosaicOverlayColor;
            float _SIW_BlurMosaicOverlayStrength;

            float EaseInOut(float t)
            {
                return t * t * (3.0 - 2.0 * t);
            }

            float4 SampleBlur(float2 uv, float radius)
            {
                float2 texel = _BlitTexture_TexelSize.xy * radius;
                float4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv) * 0.18;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(1.0, 0.0)) * 0.1;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-1.0, 0.0)) * 0.1;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(0.0, 1.0)) * 0.1;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(0.0, -1.0)) * 0.1;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(0.707, 0.707)) * 0.08;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-0.707, 0.707)) * 0.08;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(0.707, -0.707)) * 0.08;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-0.707, -0.707)) * 0.08;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(1.55, 0.45)) * 0.06;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-1.55, -0.45)) * 0.06;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(0.45, -1.55)) * 0.06;
                color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + texel * float2(-0.45, 1.55)) * 0.06;
                return color;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float progress = saturate(_SIW_BlurMosaicProgress);
                float eased = EaseInOut(progress);
                float2 uv = input.texcoord.xy;

                float mosaicSize = lerp(1.0, max(1.0, _SIW_BlurMosaicMaxMosaicSize), eased);
                float2 mosaicUv = (floor(uv * mosaicSize) + 0.5) / mosaicSize;

                float blurRadius = _SIW_BlurMosaicMaxBlurRadius * eased;
                float4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float4 blurred = SampleBlur(mosaicUv, blurRadius);

                float2 centered = uv * 2.0 - 1.0;
                float vignette = smoothstep(0.25, 1.35, length(centered));
                float overlayAmount = saturate(_SIW_BlurMosaicOverlayStrength * eased + vignette * _SIW_BlurMosaicVignetteStrength * eased);

                float4 color = lerp(source, blurred, eased);
                color.rgb = lerp(color.rgb, _SIW_BlurMosaicOverlayColor.rgb, overlayAmount);
                return color;
            }
            ENDHLSL
        }
    }
}
