Shader "StoryIsWrong/UI/SDF Dissolve Hologram"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _FillColor ("Fill Color", Color) = (0.055,0.075,0.095,0.9)
        _BorderColor ("Border Color", Color) = (0.2,0.8,1,0.95)
        _EdgeColor ("Dissolve Edge Color", Color) = (0.5,1,1,1)
        _NoiseColor ("Digital Noise Color", Color) = (0.1,0.9,1,1)

        _Aspect ("Aspect", Float) = 1
        _Padding ("Padding", Range(0,0.45)) = 0.06
        _CornerRadius ("Corner Radius", Range(0,0.75)) = 0.16
        _BorderWidth ("Border Width", Range(0.002,0.2)) = 0.025
        _Dissolve ("Dissolve", Range(0,1)) = 0
        _EdgeWidth ("Edge Width", Range(0.001,0.35)) = 0.09
        _NoiseScale ("Noise Scale", Range(2,120)) = 34
        _NoiseSpeed ("Noise Speed", Range(0,8)) = 1.4
        _ScanlineCount ("Scanline Count", Range(4,180)) = 58
        _ScanlineIntensity ("Scanline Intensity", Range(0,1)) = 0.28
        _GlitchIntensity ("Glitch Intensity", Range(0,1)) = 0
        _GlitchBlockCount ("Glitch Block Count", Range(4,80)) = 26
        _HologramIntensity ("Hologram Intensity", Range(0,3)) = 1.2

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
            fixed4 _EdgeColor;
            fixed4 _NoiseColor;
            float _Aspect;
            float _Padding;
            float _CornerRadius;
            float _BorderWidth;
            float _Dissolve;
            float _EdgeWidth;
            float _NoiseScale;
            float _NoiseSpeed;
            float _ScanlineCount;
            float _ScanlineIntensity;
            float _GlitchIntensity;
            float _GlitchBlockCount;
            float _HologramIntensity;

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
                p = frac(p * float2(123.34, 345.45));
                p += dot(p, p + 34.345);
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
                float2 uv = IN.texcoord;
                float block = floor(uv.y * _GlitchBlockCount);
                float blockNoise = Hash21(float2(block, floor(_Time.y * 18.0)));
                float glitchGate = step(1.0 - _GlitchIntensity * 0.65, blockNoise);
                uv.x += (blockNoise - 0.5) * _GlitchIntensity * 0.09 * glitchGate;

                float2 p = uv * 2.0 - 1.0;
                p.x *= aspect;

                float2 halfSize = float2(aspect, 1.0) - _Padding;
                float radius = min(_CornerRadius, min(halfSize.x, halfSize.y));
                float sd = RoundedRectSdf(p, halfSize, radius);
                float aa = max(fwidth(sd), 0.0015);
                float body = 1.0 - smoothstep(0.0, aa, sd);
                float inner = 1.0 - smoothstep(0.0, aa, sd + _BorderWidth);
                float border = saturate(body - inner);

                float n1 = ValueNoise(uv * _NoiseScale + _Time.y * _NoiseSpeed);
                float n2 = ValueNoise(uv * (_NoiseScale * 0.37) - _Time.y * (_NoiseSpeed * 0.63));
                float noise = saturate(n1 * 0.72 + n2 * 0.38);

                float threshold = saturate(_Dissolve);
                float visible = body * step(threshold, noise);
                float edge = body * (1.0 - smoothstep(_EdgeWidth, _EdgeWidth + aa, abs(noise - threshold)));
                edge *= saturate(_Dissolve) * saturate(1.0 - _Dissolve + 0.35);

                float scan = 0.5 + 0.5 * sin((uv.y + _Time.y * 0.9) * _ScanlineCount * 6.2831853);
                scan = lerp(1.0, scan, _ScanlineIntensity);
                float digitalNoise = step(0.965 - _GlitchIntensity * 0.08, Hash21(floor(uv * float2(90, 52)) + floor(_Time.y * 24.0)));

                fixed4 color = fixed4(0, 0, 0, 0);
                fixed4 fill = _FillColor * visible;
                fill.rgb *= scan;
                color = Over(color, fill);
                color = Over(color, _BorderColor * border * visible);

                fixed4 edgeColor = _EdgeColor * edge;
                edgeColor.rgb *= _HologramIntensity;
                color = Over(color, edgeColor);

                fixed4 noiseColor = _NoiseColor * digitalNoise * body * saturate(_GlitchIntensity + _Dissolve * 0.5);
                color = Over(color, noiseColor);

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
