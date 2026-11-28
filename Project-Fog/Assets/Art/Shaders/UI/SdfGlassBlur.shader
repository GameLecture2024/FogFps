Shader "StoryIsWrong/UI/SDF Glass Blur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _GlassTint ("Glass Tint", Color) = (0.65,0.85,1,0.34)
        _BorderColor ("Border Color", Color) = (0.85,0.95,1,0.72)
        _HighlightColor ("Highlight Color", Color) = (1,1,1,0.42)
        _ShadowColor ("Shadow Color", Color) = (0,0,0,0.18)

        _Aspect ("Aspect", Float) = 1
        _Padding ("Padding", Range(0,0.45)) = 0.05
        _CornerRadius ("Corner Radius", Range(0,0.75)) = 0.18
        _BorderWidth ("Border Width", Range(0.002,0.2)) = 0.02
        _BlurRadius ("Blur Radius", Range(0,24)) = 8
        _FrostAmount ("Frost Amount", Range(0,1)) = 0.28
        _Brightness ("Brightness", Range(0,2)) = 1.08
        _Saturation ("Saturation", Range(0,2)) = 0.85
        _HighlightStrength ("Highlight Strength", Range(0,2)) = 0.75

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
                float4 screenPosition : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            sampler2D _CameraOpaqueTexture;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;

            fixed4 _GlassTint;
            fixed4 _BorderColor;
            fixed4 _HighlightColor;
            fixed4 _ShadowColor;
            float _Aspect;
            float _Padding;
            float _CornerRadius;
            float _BorderWidth;
            float _BlurRadius;
            float _FrostAmount;
            float _Brightness;
            float _Saturation;
            float _HighlightStrength;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.screenPosition = ComputeScreenPos(OUT.vertex);
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                OUT.color = v.color * _Color;
                return OUT;
            }

            float RoundedRectSdf(float2 p, float2 halfSize, float radius)
            {
                float2 q = abs(p) - halfSize + radius;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
            }

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            fixed4 Over(fixed4 bottom, fixed4 top)
            {
                bottom.rgb = lerp(bottom.rgb, top.rgb, top.a);
                bottom.a = max(bottom.a, top.a);
                return bottom;
            }

            float3 AdjustSaturation(float3 color, float saturation)
            {
                float gray = dot(color, float3(0.299, 0.587, 0.114));
                return lerp(gray.xxx, color, saturation);
            }

            float3 SampleBlur(float2 screenUv, float2 texel)
            {
                float2 radius = texel * _BlurRadius;
                float3 color = tex2D(_CameraOpaqueTexture, screenUv).rgb * 0.18;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(1.0, 0.0)).rgb * 0.09;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(-1.0, 0.0)).rgb * 0.09;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(0.0, 1.0)).rgb * 0.09;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(0.0, -1.0)).rgb * 0.09;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(0.707, 0.707)).rgb * 0.08;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(-0.707, 0.707)).rgb * 0.08;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(0.707, -0.707)).rgb * 0.08;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(-0.707, -0.707)).rgb * 0.08;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(1.45, 0.55)).rgb * 0.06;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(-1.45, -0.55)).rgb * 0.06;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(0.55, -1.45)).rgb * 0.06;
                color += tex2D(_CameraOpaqueTexture, screenUv + radius * float2(-0.55, 1.45)).rgb * 0.06;
                return color;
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

                float2 screenUv = IN.screenPosition.xy / IN.screenPosition.w;
                float2 texel = 1.0 / max(_ScreenParams.xy, 1.0);
                float noise = Hash21(floor(IN.texcoord * 180.0) + floor(_Time.y * 12.0));
                screenUv += (noise - 0.5) * texel * _BlurRadius * _FrostAmount;

                float3 blurColor = SampleBlur(screenUv, texel);
                blurColor = AdjustSaturation(blurColor, _Saturation) * _Brightness;
                float verticalHighlight = smoothstep(0.2, 1.0, IN.texcoord.y) * _HighlightStrength;
                float diagonal = 1.0 - smoothstep(0.0, 0.45, abs((IN.texcoord.x + IN.texcoord.y) - 1.25));

                fixed4 color = fixed4(0, 0, 0, 0);
                fixed4 shadow = _ShadowColor * saturate((1.0 - smoothstep(0.0, 0.22, max(sd, 0.0))) * 0.55);
                color = Over(color, shadow);

                fixed4 glass = _GlassTint * body;
                glass.rgb = lerp(blurColor, _GlassTint.rgb, _GlassTint.a);
                glass.a = body * saturate(_GlassTint.a + 0.18);
                color = Over(color, glass);

                fixed4 highlight = _HighlightColor * body * saturate(verticalHighlight + diagonal * 0.35);
                color = Over(color, highlight);
                color = Over(color, _BorderColor * border);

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
