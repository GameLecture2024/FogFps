Shader "Hidden/StoryIsWrong/URP/Cyber Distortion Transition"
{
    Properties
    {
        _Progress ("Progress", Range(0,1)) = 0
        _Mode ("Mode", Float) = 0
        _DistortionStrength ("Distortion Strength", Range(0,0.25)) = 0.08
        _GlitchStrength ("Glitch Strength", Range(0,0.25)) = 0.08
        _SwirlStrength ("Swirl Strength", Range(-12,12)) = 5
        _LensStrength ("Lens Strength", Range(-1,1)) = 0.25
        _ChromaticOffset ("Chromatic Offset", Range(0,0.03)) = 0.008
        _NoiseScale ("Noise Scale", Range(1,120)) = 48
        _OverlayColor ("Overlay Color", Color) = (0.015,0.01,0.03,1)
        _AccentColor ("Accent Color", Color) = (0.0,0.9,1.0,1)
        _OverlayStrength ("Overlay Strength", Range(0,1)) = 0.45
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "CyberDistortionTransition"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            float _SIW_CyberDistortionProgress;
            float _SIW_CyberDistortionMode;
            float _SIW_CyberDistortionTime;
            float _SIW_CyberDistortionDistortionStrength;
            float _SIW_CyberDistortionGlitchStrength;
            float _SIW_CyberDistortionSwirlStrength;
            float _SIW_CyberDistortionLensStrength;
            float _SIW_CyberDistortionChromaticOffset;
            float _SIW_CyberDistortionNoiseScale;
            float4 _SIW_CyberDistortionOverlayColor;
            float4 _SIW_CyberDistortionAccentColor;
            float _SIW_CyberDistortionOverlayStrength;

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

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

            float4 SampleChromatic(float2 uv, float2 direction, float amount)
            {
                float2 redUv = uv + direction * amount;
                float2 blueUv = uv - direction * amount;
                float red = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, redUv).r;
                float green = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).g;
                float blue = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, blueUv).b;
                return float4(red, green, blue, 1.0);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float progress = saturate(_SIW_CyberDistortionProgress);
                float eased = EaseInOut(progress);
                float pulse = sin(_SIW_CyberDistortionTime * 37.0) * 0.5 + 0.5;
                float intensity = eased * (0.75 + pulse * 0.25);

                float2 uv = input.texcoord.xy;
                float2 centered = uv - 0.5;
                float radius = length(centered);
                float2 radialDir = radius > 0.0001 ? centered / radius : float2(0.0, 0.0);

                float scanNoise = Noise(float2(floor(uv.y * _SIW_CyberDistortionNoiseScale), floor(_SIW_CyberDistortionTime * 24.0)));
                float rowJitter = (scanNoise - 0.5) * _SIW_CyberDistortionGlitchStrength * intensity;
                float burst = step(0.78, Hash21(float2(floor(uv.y * 80.0), floor(_SIW_CyberDistortionTime * 16.0))));
                float2 glitchUv = uv + float2(rowJitter * burst, 0.0);
                glitchUv.y += sin(uv.x * 60.0 + _SIW_CyberDistortionTime * 16.0) * _SIW_CyberDistortionDistortionStrength * intensity * 0.08;

                float lens = radius * radius * _SIW_CyberDistortionLensStrength * intensity;
                float wave = sin((radius * 32.0) - _SIW_CyberDistortionTime * 12.0) * _SIW_CyberDistortionDistortionStrength * intensity;
                float2 lensUv = uv + radialDir * (lens + wave * 0.45);

                float swirlAngle = (1.0 - saturate(radius * 1.35)) * _SIW_CyberDistortionSwirlStrength * intensity;
                float2 swirlUv = Rotate(centered, swirlAngle) + 0.5;
                swirlUv += float2(
                    sin(uv.y * 42.0 + _SIW_CyberDistortionTime * 9.0),
                    cos(uv.x * 36.0 - _SIW_CyberDistortionTime * 7.0)
                ) * _SIW_CyberDistortionDistortionStrength * intensity * 0.15;

                float mode = saturate(_SIW_CyberDistortionMode * 0.5);
                float4 glitchColor = SampleChromatic(glitchUv, float2(1.0, 0.0), _SIW_CyberDistortionChromaticOffset * intensity);
                float4 lensColor = SampleChromatic(lensUv, radialDir, _SIW_CyberDistortionChromaticOffset * intensity);
                float4 swirlColor = SampleChromatic(swirlUv, radialDir.yx, _SIW_CyberDistortionChromaticOffset * intensity);
                float4 distorted = lerp(lerp(glitchColor, lensColor, smoothstep(0.0, 0.5, mode)), swirlColor, smoothstep(0.5, 1.0, mode));

                float scanline = sin(uv.y * 900.0 + _SIW_CyberDistortionTime * 30.0) * 0.5 + 0.5;
                float2 grid = abs(frac(uv * float2(36.0, 20.0)) - 0.5);
                float hudLine = 1.0 - smoothstep(0.46, 0.5, min(grid.x, grid.y));
                float noiseMask = step(0.965, Noise(uv * _SIW_CyberDistortionNoiseScale + _SIW_CyberDistortionTime * 8.0));
                float accent = (scanline * 0.08 + hudLine * 0.2 + noiseMask * 0.8) * intensity;
                distorted.rgb += _SIW_CyberDistortionAccentColor.rgb * accent;

                float cover = smoothstep(0.58, 1.0, progress) * _SIW_CyberDistortionOverlayStrength;
                distorted.rgb = lerp(distorted.rgb, _SIW_CyberDistortionOverlayColor.rgb, cover);

                return distorted;
            }
            ENDHLSL
        }
    }
}
