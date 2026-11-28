Shader "StoryIsWrong/UI/SDF Rim Glow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _FillColor ("Fill Color", Color) = (0.075,0.08,0.095,0.92)
        _RimColor ("Rim Color", Color) = (0.72,0.9,1,1)
        _GlowColor ("Glow Color", Color) = (0.2,0.7,1,1)
        _SpecularColor ("Specular Color", Color) = (1,1,1,0.75)

        _Aspect ("Aspect", Float) = 1
        _Padding ("Padding", Range(0,0.45)) = 0.07
        _CornerRadius ("Corner Radius", Range(0,0.75)) = 0.18
        _RimWidth ("Rim Width", Range(0.005,0.35)) = 0.12
        _RimPower ("Rim Power", Range(0.25,8)) = 2.2
        _GlowWidth ("Glow Width", Range(0.01,0.65)) = 0.2
        _GlowIntensity ("Glow Intensity", Range(0,4)) = 1.4
        _LightAngle ("Light Angle", Range(-180,180)) = 45
        _SpecularSize ("Specular Size", Range(0.02,0.8)) = 0.18
        _PulseSpeed ("Pulse Speed", Range(0,4)) = 0.8
        _PulseAmount ("Pulse Amount", Range(0,1)) = 0.25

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
            fixed4 _RimColor;
            fixed4 _GlowColor;
            fixed4 _SpecularColor;
            float _Aspect;
            float _Padding;
            float _CornerRadius;
            float _RimWidth;
            float _RimPower;
            float _GlowWidth;
            float _GlowIntensity;
            float _LightAngle;
            float _SpecularSize;
            float _PulseSpeed;
            float _PulseAmount;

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

                float2 halfSize = float2(aspect, 1.0) - _Padding - _GlowWidth * 0.25;
                float radius = min(_CornerRadius, min(halfSize.x, halfSize.y));
                float sd = RoundedRectSdf(p, halfSize, radius);
                float aa = max(fwidth(sd), 0.0015);

                float body = 1.0 - smoothstep(0.0, aa, sd);
                float insideDistance = max(-sd, 0.0);
                float rim = 1.0 - smoothstep(0.0, _RimWidth, insideDistance);
                rim = pow(saturate(rim), _RimPower) * body;

                float outside = smoothstep(-aa, aa, sd);
                float glow = (1.0 - smoothstep(0.0, _GlowWidth, sd)) * outside;
                float pulse = 1.0 + sin(_Time.y * 6.2831853 * _PulseSpeed) * _PulseAmount;

                float lightRad = radians(_LightAngle);
                float2 lightDir = normalize(float2(cos(lightRad), sin(lightRad)));
                float edgeFacing = saturate(dot(normalize(p + 0.0001), lightDir) * 0.5 + 0.5);
                float directionalRim = rim * lerp(0.35, 1.0, edgeFacing);

                float specPhase = saturate(dot(normalize(p + 0.0001), lightDir));
                float specular = pow(specPhase, max(4.0, 48.0 * (1.0 - _SpecularSize))) * rim;

                fixed4 color = fixed4(0, 0, 0, 0);
                color = Over(color, _GlowColor * saturate(glow * _GlowIntensity * pulse));
                color = Over(color, _FillColor * body);
                color = Over(color, _RimColor * directionalRim);
                color = Over(color, _SpecularColor * specular);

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
