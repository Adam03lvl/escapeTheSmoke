Shader "Custom/lung"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct appdata
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal: NORMAL;
            };

            struct v2f
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float3 lightDir : LIGHTDIR;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            v2f vert(appdata IN)
            {
                v2f OUT;

                float3 positionWS = TransformObjectToWorld(IN.positionOS);
                Light light = GetAdditionalLight(0, positionWS);
                OUT.lightDir = light.direction;

                float breath = sin(_Time.y * 2) * 0.5 + 0.5;
                float breathScale = lerp(0.92, 1.08, breath);
                IN.positionOS.xz *= breathScale;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.normal = IN.normal;
                return OUT;
            }

            half4 frag(v2f IN) : SV_Target
            {
              float light = dot(IN.lightDir, IN.normal);
              half4 color = light * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
              return color;
            }
            ENDHLSL
        }
    }
}
