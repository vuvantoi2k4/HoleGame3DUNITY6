
Shader "HoleGame/SH_HoleGroundCutout"
{
    Properties
    {
        _BaseMap("Ground Texture", 2D) = "white" {}
        _BaseColor("Ground Color", Color) = (1,1,1,1)

        _HolePosition("Hole Position", Vector) = (0,0,0,0)
        _HoleRadius("Hole Radius", Float) = 1.2
        _EdgeSoftness("Edge Softness", Float) = 0.05
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "HoleGroundCutout"

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _HolePosition;
                float _HoleRadius;
                float _EdgeSoftness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(input.positionOS.xyz);

                output.positionHCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 groundPosition = input.positionWS.xz;
                float2 holePosition = _HolePosition.xz;

                float distanceToHole =
                    distance(groundPosition, holePosition);

                // Cut out the ground inside the hole.
                clip(distanceToHole - _HoleRadius);

                half4 groundColor = SAMPLE_TEXTURE2D(
                    _BaseMap,
                    sampler_BaseMap,
                    input.uv
                );

                return groundColor * _BaseColor;
            }

            ENDHLSL
        }
    }
}
