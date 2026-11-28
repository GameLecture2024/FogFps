Shader "StoryIsWrong/DetectiveOutline"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (0.15, 0.85, 1.0, 1.0)
        _OutlineWidth ("Outline Width", Range(0.0, 0.08)) = 0.02
        _PulseSpeed  ("Pulse Speed",   Range(0.0, 8.0))  = 3.0
    }
    SubShader
    {
        Tags
        {
            "RenderType"     = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue"          = "Geometry+1"
        }

        Pass
        {
            Name "DetectiveOutline"
            Cull  Front
            ZWrite On
            ZTest LessEqual

            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float  _OutlineWidth;
                float  _PulseSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs posInputs  = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs   normInputs = GetVertexNormalInputs(input.normalOS);

                float3 posWS = posInputs.positionWS + normalize(normInputs.normalWS) * _OutlineWidth;
                output.positionCS = TransformWorldToHClip(posWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float pulse = sin(_Time.y * _PulseSpeed) * 0.25 + 0.75;
                return half4(_OutlineColor.rgb * pulse, 1.0);
            }
            ENDHLSL
        }
    }
}
