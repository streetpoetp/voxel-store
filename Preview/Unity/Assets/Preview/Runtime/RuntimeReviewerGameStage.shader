Shader "VoxelStore/ReviewerGameStage"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.28, 0.30, 0.33, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float4 shadowCoord : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS =
                    TransformObjectToWorldNormal(input.normalOS);
                output.positionHCS =
                    TransformWorldToHClip(output.positionWS);
                output.shadowCoord =
                    TransformWorldToShadowCoord(output.positionWS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                Light mainLight = GetMainLight(input.shadowCoord);
                half ndotl =
                    saturate(dot(normalWS, mainLight.direction));
                half3 ambient =
                    SampleSH(normalWS) * 0.55h;
                half3 direct =
                    mainLight.color *
                    ndotl *
                    mainLight.shadowAttenuation;
                half3 lighting =
                    max(half3(0.08h, 0.08h, 0.08h),
                        ambient + direct);
                return half4(
                    _BaseColor.rgb * lighting,
                    _BaseColor.a);
            }
            ENDHLSL
        }
    }
}
