Shader "Hidden/StoryIsWrong/URP/Zoom Shrink Transition"
{
    Properties
    {
        _Progress ("Progress", Range(0,1)) = 0
        _Mode ("Mode", Float) = 0
        _ZoomStrength ("Zoom Strength", Range(0,4)) = 1.8
        _TwistStrength ("Twist Strength", Range(-8,8)) = 1.2
        _ShrinkScale ("Shrink Scale", Range(0,1)) = 0.18
        _EdgeSoftness ("Edge Softness", Range(0.001,0.3)) = 0.06
        _OverlayColor ("Overlay Color", Color) = (0.015,0.01,0.025,1)
        _EdgeColor ("Edge Color", Color) = (0.45,0.9,1,1)
        _EdgeIntensity ("Edge Intensity", Range(0,4)) = 1.4
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "ZoomShrinkTransition"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            float _SIW_ZoomShrinkProgress;
            float _SIW_ZoomShrinkMode;
            float _SIW_ZoomShrinkZoomStrength;
            float _SIW_ZoomShrinkTwistStrength;
            float _SIW_ZoomShrinkShrinkScale;
            float _SIW_ZoomShrinkEdgeSoftness;
            float4 _SIW_ZoomShrinkOverlayColor;
            float4 _SIW_ZoomShrinkEdgeColor;
            float _SIW_ZoomShrinkEdgeIntensity;

            float EaseInOut(float t)
            {
                return t * t * (3.0 - 2.0 * t);
            }

            float2 Rotate(float2 p, float angle)
            {
                float s = sin(angle);
                float c = cos(angle);
                return float2(c * p.x - s * p.y, s * p.x + c * p.y);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float progress = saturate(_SIW_ZoomShrinkProgress);
                float eased = EaseInOut(progress);
                float2 uv = input.texcoord.xy;
                float2 centered = uv - 0.5;
                float distanceFromCenter = length(centered);

                float zoom = 1.0 + eased * _SIW_ZoomShrinkZoomStrength;
                float twist = eased * _SIW_ZoomShrinkTwistStrength * (1.0 - saturate(distanceFromCenter * 1.8));
                float2 zoomUv = Rotate(centered / zoom, twist) + 0.5;
                float4 zoomColor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, zoomUv);

                float scale = lerp(1.0, max(0.001, _SIW_ZoomShrinkShrinkScale), eased);
                float2 shrinkUv = centered / scale + 0.5;
                float inBounds = step(0.0, shrinkUv.x) * step(shrinkUv.x, 1.0) * step(0.0, shrinkUv.y) * step(shrinkUv.y, 1.0);
                float4 shrinkColor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, shrinkUv);

                float2 boxDistance = abs(centered) - 0.5 * scale;
                float outsideDistance = length(max(boxDistance, 0.0)) + min(max(boxDistance.x, boxDistance.y), 0.0);
                float edge = 1.0 - smoothstep(0.0, _SIW_ZoomShrinkEdgeSoftness, abs(outsideDistance));
                edge *= saturate(progress) * saturate(1.0 - progress + 0.25);

                float4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float4 zoomMode = lerp(source, zoomColor, eased);
                zoomMode.rgb = lerp(zoomMode.rgb, _SIW_ZoomShrinkOverlayColor.rgb, smoothstep(0.65, 1.0, progress));

                float4 shrinkMode = lerp(_SIW_ZoomShrinkOverlayColor, shrinkColor, inBounds);
                shrinkMode.rgb += _SIW_ZoomShrinkEdgeColor.rgb * edge * _SIW_ZoomShrinkEdgeIntensity;
                shrinkMode = lerp(source, shrinkMode, eased);

                return lerp(zoomMode, shrinkMode, saturate(_SIW_ZoomShrinkMode));
            }
            ENDHLSL
        }
    }
}
