Shader "Custom/lung"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
    }

    SubShader
    {
        Tags { 
          "RenderType" = "Opaque" 
          "RenderPipeline" = "UniversalPipeline" 
        }
        
        Pass
        {

          HLSLPROGRAM

          #pragma vertex vert
          #pragma fragment frag
          #pragma enable_d3d11_debug_symbols

          #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
          #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
          #pragma multi_compile _ _SHADOWS_SOFT

          #pragma multi_compile_instancing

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
              float3 positionWS : WS_POSITION;
              float2 uv : TEXCOORD0;
              float3 normalWS: NORMAL_WS;
              float3 viewDir: VIEW_DIR;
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

            float breath = sin(_Time.y * 2) * 0.5 + 0.5;
            float3 positionOS = IN.positionOS.xyz;

            float breathScale = lerp(-0.1, 0.4, breath);
            float directionToOrigin = dot(normalize(positionOS), IN.normal);
            positionOS += directionToOrigin * IN.normal * breathScale * .01 ;

            float3 positionWS = TransformObjectToWorld(positionOS);
            OUT.positionWS = positionWS;
            OUT.viewDir = normalize(_WorldSpaceCameraPos.xyz - positionWS.xyz);
            OUT.positionHCS = TransformObjectToHClip(positionOS.xyz);
            OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
            OUT.normalWS = TransformObjectToWorldNormal(IN.normal);

            return OUT;
          }

          half4 frag(v2f IN) : SV_Target
          {
            half3 totalLighting = SampleSH(IN.normalWS);

            Light light = GetAdditionalLight(0, IN.positionWS);
            half3 specular = LightingSpecular(
              light.color, light.direction, 
              IN.normalWS, IN.viewDir, 
              half4(.5, .5, .5, 1.0), .5);
            half3 diffuse = LightingLambert(light.color, light.direction, IN.normalWS);
            totalLighting += (.1*diffuse + .1*specular) * light.distanceAttenuation * light.shadowAttenuation;

            half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
            return half4(totalLighting * texColor.rgb, texColor.a);
          }
          ENDHLSL
        }
    }
}
