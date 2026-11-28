Shader "StoryIsWrong/UI/Magic Portal Swirl"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _BaseColor ("Base Color", Color) = (0.035,0.025,0.07,0.95)
        _EnergyColorA ("Energy Color A", Color) = (0.25,0.85,1,1)
        _EnergyColorB ("Energy Color B", Color) = (0.95,0.35,1,1)
        _RuneColor ("Rune Color", Color) = (0.8,0.95,1,1)

        _Aspect ("Aspect", Float) = 1
        _Radius ("Radius", Range(0.1,1.5)) = 0.88
        _SoftEdge ("Soft Edge", Range(0.001,0.5)) = 0.18
        _SwirlStrength ("Swirl Strength", Range(-8,8)) = 2.8
        _DistortionStrength ("Distortion Strength", Range(0,1)) = 0.18
        _RotationSpeedA ("Rotation Speed A", Range(-4,4)) = 0.28
        _RotationSpeedB ("Rotation Speed B", Range(-4,4)) = -0.36
        _NoiseScaleA ("Noise Scale A", Range(1,80)) = 18
        _NoiseScaleB ("Noise Scale B", Range(1,80)) = 34
        _RingCount ("Ring Count", Range(1,24)) = 9
        _RuneCount ("Rune Count", Range(4,64)) = 28
        _RuneIntensity ("Rune Intensity", Range(0,4)) = 1.5
        _EnergyIntensity ("Energy Intensity", Range(0,4)) = 1.6
        _PulseSpeed ("Pulse Speed", Range(0,8)) = 1.2

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [HideInInspector] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;

            fixed4 _BaseColor;
            fixed4 _EnergyColorA;
            fixed4 _EnergyColorB;
            fixed4 _RuneColor;
            float _Aspect;
            float _Radius;
            float _SoftEdge;
            float _SwirlStrength;
            float _DistortionStrength;
            float _RotationSpeedA;
            float _RotationSpeedB;
            float _NoiseScaleA;
            float _NoiseScaleB;
            float _RingCount;
            float _RuneCount;
            float _RuneIntensity;
            float _EnergyIntensity;
            float _PulseSpeed;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                OUT.color = v.color * _Color;
                return OUT;
            }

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
                float v = 0.0;
                float amp = 0.5;
                float freq = 1.0;
                [unroll]
                for (int i = 0; i < 4; i++)
                {
                    v += ValueNoise(uv * freq) * amp;
                    freq *= 2.03;
                    amp *= 0.5;
                }
                return v;
            }

            float2 Rotate(float2 p, float angle)
            {
                float s = sin(angle);
                float c = cos(angle);
                return float2(c * p.x - s * p.y, s * p.x + c * p.y);
            }

            float Line(float value, float width)
            {
                float d = abs(frac(value) - 0.5);
                return 1.0 - smoothstep(width, width + 0.015, d);
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float aspect = max(_Aspect, 0.001);
                float2 p = IN.texcoord * 2.0 - 1.0;
                p.x *= aspect;

                float r = length(p);
                float angle = atan2(p.y, p.x);
                float portalMask = 1.0 - smoothstep(_Radius, _Radius + _SoftEdge, r);
                float centerGlow = 1.0 - smoothstep(0.0, _Radius, r);
                float pulse = 0.75 + 0.25 * sin(_Time.y * _PulseSpeed * 6.2831853);

                float swirl = _SwirlStrength * (1.0 - saturate(r / max(_Radius, 0.001)));
                float2 swirlA = Rotate(p, _Time.y * _RotationSpeedA + swirl);
                float2 swirlB = Rotate(p, _Time.y * _RotationSpeedB - swirl * 0.72);

                float distortA = Fbm(swirlB * 2.2 + _Time.y * 0.33) - 0.5;
                float distortB = Fbm(swirlA * 2.7 - _Time.y * 0.27) - 0.5;
                swirlA += normalize(p + 0.0001) * distortA * _DistortionStrength;
                swirlB += float2(-p.y, p.x) * distortB * _DistortionStrength;

                float noiseA = Fbm(swirlA * _NoiseScaleA);
                float noiseB = Fbm(swirlB * _NoiseScaleB);
                float energyA = smoothstep(0.42, 0.86, noiseA) * portalMask;
                float energyB = smoothstep(0.48, 0.9, noiseB) * portalMask;

                float radialRings = Line(r * _RingCount - _Time.y * 0.55, 0.045) * portalMask;
                float angularRunes = Line((angle / 6.2831853 + 0.5) * _RuneCount + _Time.y * 0.18, 0.07);
                float runeBand = 1.0 - smoothstep(0.045, 0.13, abs(r - _Radius * 0.72));
                float runeMask = angularRunes * runeBand * portalMask;

                float innerCircle = Line(r * 3.2 + _Time.y * 0.12, 0.035) * (1.0 - smoothstep(_Radius * 0.42, _Radius * 0.5, r));
                float outerCircle = Line(r * 2.1 - _Time.y * 0.08, 0.025) * (1.0 - smoothstep(0.04, 0.11, abs(r - _Radius * 0.88)));

                fixed4 color = _BaseColor * portalMask;
                color.rgb += _EnergyColorA.rgb * energyA * _EnergyIntensity;
                color.rgb += _EnergyColorB.rgb * energyB * _EnergyIntensity * 0.75;
                color.rgb += _RuneColor.rgb * (radialRings * 0.35 + runeMask * _RuneIntensity + innerCircle + outerCircle) * pulse;
                color.rgb += lerp(_EnergyColorB.rgb, _EnergyColorA.rgb, centerGlow) * centerGlow * centerGlow * 0.55 * _EnergyIntensity;
                color.a *= saturate(portalMask + runeMask * 0.25);

                fixed4 spriteColor = (tex2D(_MainTex, IN.texcoord) + _TextureSampleAdd) * IN.color;
                color.rgb *= spriteColor.rgb;
                color.a *= spriteColor.a;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDCG
        }
    }
}
