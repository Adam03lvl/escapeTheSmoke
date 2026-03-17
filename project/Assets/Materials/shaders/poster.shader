Shader "Custom/poster"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _WaveFrequency ("Wave Frequency", Vector) = (1.0, 1.0, 0, 0)
        _WaveSpeed     ("Wave Speed",     Float) = 1.0
        _WaveAmplitude ("Wave Amplitude", Float) = 0.01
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

            float2 _WaveFrequency;
            float _WaveSpeed;
            float _WaveAmplitude;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal: NORMAL;
            };

            struct v2f 
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : POSITION_WS;
                float2 uv : TEXCOORD0;
                float3 normal: NORMAL;
                float3 normalWS: NORMAL_WS;
                float3 viewDir: VIEW_DIR;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            v2f vert(Attributes IN)
            {
              v2f OUT;

              float waveX = sin(_Time.y * _WaveSpeed + IN.positionOS.x * _WaveFrequency.x);
              float waveZ = sin(_Time.y * _WaveSpeed + IN.positionOS.y * _WaveFrequency.y);
              IN.positionOS.z += _WaveAmplitude * (waveX + waveZ);

              float3 positionWS = TransformObjectToWorld(IN.positionOS);
              OUT.positionWS = positionWS;
              OUT.viewDir = normalize(_WorldSpaceCameraPos.xyz - positionWS.xyz);
              OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
              OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
              OUT.normal = IN.normal;
              OUT.normalWS = TransformObjectToWorldNormal(IN.normal);

              return OUT;
            }

            half4 frag(v2f IN) : SV_Target
            {
              half3 totalLighting = half3(.0, .0, .0);

              for(int i=0; i < 3; i++){
                Light light = GetAdditionalLight(i, IN.positionWS);
                half3 specular = LightingSpecular(
                  light.color, light.direction, 
                  IN.normalWS, IN.viewDir, 
                  half4(.01, .01, .01, 1.0), .1);
                half3 diffuse = LightingLambert(light.color, light.direction, IN.normalWS);
                totalLighting += (diffuse + specular) * light.distanceAttenuation * light.shadowAttenuation;
              }

              totalLighting += 1.5 * SampleSH(IN.normalWS);

              half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
              return half4(totalLighting * texColor.rgb, texColor.a);
            }
            ENDHLSL
        }
    }
}
