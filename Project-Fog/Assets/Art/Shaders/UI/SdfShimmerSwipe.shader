Shader "StoryIsWrong/UI/SDF Shimmer Swipe"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _FillColor ("Fill Color", Color) = (0.075,0.08,0.095,0.92)
        _BorderColor ("Border Color", Color) = (0.32,0.42,0.52,1)
        _ShimmerColor ("Shimmer Color", Color) = (1,1,1,1)
        _GlowColor ("Glow Color", Color) = (0.35,0.8,1,0.9)

        _Aspect ("Aspect", Float) = 1
        _Padding ("Padding", Range(0,0.45)) = 0.07
        _CornerRadius ("Corner Radius", Range(0,0.75)) = 0.18
        _BorderWidth ("Border Width", Range(0.002,0.2)) = 0.025
        _SwipeWidth ("Swipe Width", Range(0.02,0.6)) = 0.16
        _SwipeSoftness ("Swipe Softness", Range(0.001,0.4)) = 0.11
        _SwipeAngle ("Swipe Angle", Range(-180,180)) = 28
        _SwipeSpeed ("Swipe Speed", Range(-4,4)) = 0.75
        _ShimmerIntensity ("Shimmer Intensity", Range(0,4)) = 2.2
        _GlowIntensity ("Glow Intensity", Range(0,4)) = 0.9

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

            fixed4 _FillColor;
            fixed4 _BorderColor;
            fixed4 _ShimmerColor;
            fixed4 _GlowColor;
            float _Aspect;
            float _Padding;
            float _CornerRadius;
            float _BorderWidth;
            float _SwipeWidth;
            float _SwipeSoftness;
            float _SwipeAngle;
            float _SwipeSpeed;
            float _ShimmerIntensity;
            float _GlowIntensity;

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

            float RoundedRectSdf(float2 p, float2 halfSize, float radius)
            {
                float2 q = abs(p) - halfSize + radius;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
            }

            fixed4 Over(fixed4 bottom, fixed4 top)
            {
                bottom.rgb = lerp(bottom.rgb, top.rgb, top.a);
                bottom.a = max(bottom.a, top.a);
                return bottom;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float aspect = max(_Aspect, 0.001);
                float2 p = IN.texcoord * 2.0 - 1.0;
                p.x *= aspect;

                float2 halfSize = float2(aspect, 1.0) - _Padding;
                float radius = min(_CornerRadius, min(halfSize.x, halfSize.y));
                float sd = RoundedRectSdf(p, halfSize, radius);
                float aa = max(fwidth(sd), 0.0015);

                float body = 1.0 - smoothstep(0.0, aa, sd);
                float inner = 1.0 - smoothstep(0.0, aa, sd + _BorderWidth);
                float border = saturate(body - inner);

                float rad = radians(_SwipeAngle);
                float2 dir = normalize(float2(cos(rad), sin(rad)));
                float travel = dot(p, dir);
                float bandCenter = lerp(-aspect - 1.25, aspect + 1.25, frac(_Time.y * _SwipeSpeed));
                float bandDistance = abs(travel - bandCenter);
                float shimmer = 1.0 - smoothstep(_SwipeWidth, _SwipeWidth + _SwipeSoftness, bandDistance);
                float core = 1.0 - smoothstep(_SwipeWidth * 0.22, _SwipeWidth * 0.22 + _SwipeSoftness * 0.35, bandDistance);
                shimmer = saturate(shimmer + core);
                shimmer *= body;

                float edgeBoost = saturate(border + (1.0 - smoothstep(0.0, _SwipeWidth * 1.2, abs(sd))) * 0.35);

                fixed4 color = fixed4(0, 0, 0, 0);
                color = Over(color, _FillColor * body);
                color = Over(color, _BorderColor * border);

                fixed4 glow = _GlowColor * saturate(shimmer * edgeBoost * _GlowIntensity);
                glow.rgb *= _GlowIntensity;
                color = Over(color, glow);

                fixed4 highlight = _ShimmerColor * saturate(shimmer * _ShimmerIntensity);
                highlight.rgb *= _ShimmerIntensity;
                color = Over(color, highlight);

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
