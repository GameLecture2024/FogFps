Shader "Hidden/StoryIsWrong/URP/Wipe Dissolve Transition"
{
    Properties
    {
        _Progress ("Progress", Range(0,1)) = 0
        _Mode ("Mode", Float) = 2
        _Direction ("Direction", Vector) = (1,0,0,0)
        _Softness ("Softness", Range(0.001,0.5)) = 0.08
        _NoiseScale ("Noise Scale", Range(1,120)) = 38
        _NoiseStrength ("Noise Strength", Range(0,1)) = 0.28
        _EdgeWidth ("Edge Width", Range(0.001,0.35)) = 0.08
        _Distortion ("Distortion", Range(0,0.08)) = 0.018
        _PixelNoise ("Pixel Noise", Range(0,1)) = 0.18
        _OverlayColor ("Overlay Color", Color) = (0.015,0.01,0.025,1)
        _EdgeColor ("Edge Color", Color) = (0.45,0.95,1,1)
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
            Name "WipeDissolveTransition"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _SIW_WipeDissolveProgress;
            float _SIW_WipeDissolveMode;
            float4 _SIW_WipeDissolveDirection;
            float _SIW_WipeDissolveSoftness;
            float _SIW_WipeDissolveNoiseScale;
            float _SIW_WipeDissolveNoiseStrength;
            float _SIW_WipeDissolveEdgeWidth;
            float _SIW_WipeDissolveDistortion;
            float _SIW_WipeDissolvePixelNoise;
            float4 _SIW_WipeDissolveOverlayColor;
            float4 _SIW_WipeDissolveEdgeColor;

            #define _Progress _SIW_WipeDissolveProgress
            #define _Mode _SIW_WipeDissolveMode
            #define _Direction _SIW_WipeDissolveDirection
            #define _Softness _SIW_WipeDissolveSoftness
            #define _NoiseScale _SIW_WipeDissolveNoiseScale
            #define _NoiseStrength _SIW_WipeDissolveNoiseStrength
            #define _EdgeWidth _SIW_WipeDissolveEdgeWidth
            #define _Distortion _SIW_WipeDissolveDistortion
            #define _PixelNoise _SIW_WipeDissolvePixelNoise
            #define _OverlayColor _SIW_WipeDissolveOverlayColor
            #define _EdgeColor _SIW_WipeDissolveEdgeColor

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);
                float a = Hash21(i);
                float b = Hash21(i + float2(1, 0));
                float c = Hash21(i + float2(0, 1));
                float d = Hash21(i + float2(1, 1));
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm(float2 uv)
            {
                float value = 0.0;
                float amp = 0.5;
                float freq = 1.0;
                [unroll]
                for (int i = 0; i < 4; i++)
                {
                    value += ValueNoise(uv * freq) * amp;
                    amp *= 0.5;
                    freq *= 2.03;
                }
                return value;
            }

            float ComputeWipe(float2 uv, float noise)
            {
                float2 dir = normalize(_Direction.xy + float2(0.0001, 0.0));
                float axis = dot(uv - 0.5, dir) + 0.5;
                axis += (noise - 0.5) * _NoiseStrength;
                float threshold = lerp(-_Softness, 1.0 + _Softness, _Progress);
                return smoothstep(threshold - _Softness, threshold + _Softness, axis);
            }

            float ComputeDissolve(float noise)
            {
                float threshold = lerp(-_Softness, 1.0 + _Softness, _Progress);
                return smoothstep(threshold - _Softness, threshold + _Softness, noise);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float noise = Fbm(uv * _NoiseScale + _Time.y * 0.37);
                float glitch = Hash21(floor(float2(uv.y * 42.0, _Time.y * 24.0)));
                float blockGate = step(1.0 - saturate(_Progress) * 0.35, glitch);
                float2 distortedUv = uv;
                distortedUv.x += (glitch - 0.5) * blockGate * _Distortion;
                distortedUv += (noise - 0.5) * _Distortion * saturate(_Progress);

                float4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, distortedUv);
                float wipe = ComputeWipe(uv, noise);
                float dissolve = ComputeDissolve(noise);
                float mask = lerp(wipe, dissolve, saturate(_Mode));
                mask = lerp(mask, min(wipe, dissolve), saturate(_Mode - 1.0));

                float edge = 1.0 - smoothstep(_EdgeWidth, _EdgeWidth + 0.01, abs(mask - 0.5));
                edge *= saturate(_Progress) * saturate(1.0 - _Progress + 0.35);

                float pixelNoise = step(1.0 - _PixelNoise * saturate(_Progress), Hash21(floor(uv * float2(180, 96)) + floor(_Time.y * 32.0)));
                float3 overlay = _OverlayColor.rgb;
                overlay += _EdgeColor.rgb * edge * _EdgeColor.a;
                overlay += _EdgeColor.rgb * pixelNoise * 0.45;

                float alpha = saturate(1.0 - mask);
                alpha *= smoothstep(0.001, 0.035, _Progress);
                alpha = lerp(alpha, 1.0, smoothstep(0.965, 1.0, _Progress));
                float3 color = lerp(source.rgb, overlay, alpha);
                return float4(color, source.a);
            }
            ENDHLSL
        }
    }
}
