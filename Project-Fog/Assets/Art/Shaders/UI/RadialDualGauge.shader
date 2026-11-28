Shader "StoryIsWrong/UI/Radial Dual Gauge"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _HpFill ("HP Fill", Range(0,1)) = 1
        _HpTrailFill ("HP Trail Fill", Range(0,1)) = 1
        _MpFill ("MP Fill", Range(0,1)) = 1
        _MpTrailFill ("MP Trail Fill", Range(0,1)) = 1

        _HpColor ("HP Color", Color) = (0.95,0.12,0.12,1)
        _HpTrailColor ("HP Trail Color", Color) = (1,0.78,0.18,0.72)
        _MpColor ("MP Color", Color) = (0.2,0.55,1,1)
        _MpTrailColor ("MP Trail Color", Color) = (0.65,0.9,1,0.65)
        _BackColor ("Background Ring Color", Color) = (0.05,0.06,0.08,0.72)

        _RingThickness ("Ring Thickness", Range(0.01,0.25)) = 0.08
        _RingGap ("Ring Gap", Range(0,0.25)) = 0.035
        _GlowIntensity ("Glow Intensity", Range(0,2)) = 0
        _StartAngle ("Start Angle", Range(-360,360)) = 90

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

            float _HpFill;
            float _HpTrailFill;
            float _MpFill;
            float _MpTrailFill;
            fixed4 _HpColor;
            fixed4 _HpTrailColor;
            fixed4 _MpColor;
            fixed4 _MpTrailColor;
            fixed4 _BackColor;
            float _RingThickness;
            float _RingGap;
            float _GlowIntensity;
            float _StartAngle;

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

            float RingMask(float radius, float center, float thickness)
            {
                float halfThickness = max(thickness * 0.5, 0.001);
                float edge = max(fwidth(radius) * 1.5, 0.0015);
                return 1.0 - smoothstep(halfThickness, halfThickness + edge, abs(radius - center));
            }

            float ArcMask(float progress, float fill)
            {
                fill = saturate(fill);
                return step(progress, fill);
            }

            fixed4 Over(fixed4 bottom, fixed4 top)
            {
                bottom.rgb = lerp(bottom.rgb, top.rgb, top.a);
                bottom.a = max(bottom.a, top.a);
                return bottom;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;
                float2 centered = uv - 0.5;
                float radius = length(centered);
                float angle = atan2(centered.y, centered.x) * 57.2957795;

                float hpProgress = frac((_StartAngle - angle) / 360.0);
                float mpProgress = frac((angle - _StartAngle) / 360.0);

                float hpCenter = 0.42;
                float mpCenter = hpCenter - _RingThickness - _RingGap;
                float hpRing = RingMask(radius, hpCenter, _RingThickness);
                float mpRing = RingMask(radius, mpCenter, _RingThickness);

                float hpCurrent = hpRing * ArcMask(hpProgress, _HpFill);
                float hpTrail = hpRing * ArcMask(hpProgress, _HpTrailFill) * (1.0 - hpCurrent);
                float mpCurrent = mpRing * ArcMask(mpProgress, _MpFill);
                float mpTrail = mpRing * ArcMask(mpProgress, _MpTrailFill) * (1.0 - mpCurrent);

                fixed4 color = fixed4(0, 0, 0, 0);
                color = Over(color, _BackColor * max(hpRing, mpRing));
                color = Over(color, _HpTrailColor * hpTrail);
                color = Over(color, _MpTrailColor * mpTrail);
                color = Over(color, _HpColor * hpCurrent);
                color = Over(color, _MpColor * mpCurrent);

                float glowMask = saturate(hpCurrent + mpCurrent + hpTrail * 0.5 + mpTrail * 0.5);
                color.rgb += color.rgb * glowMask * _GlowIntensity;

                fixed4 spriteColor = (tex2D(_MainTex, uv) + _TextureSampleAdd) * IN.color;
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
