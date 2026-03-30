Shader "Custom/poster"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [BackColor] _BackColor("Back Color", Color) = (.7, .7, .7, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [NoiseTexture] _NoiseMap("Noise Map", 2D) = "white" {}
        _WaveFrequency ("Wave Frequency", Vector) = (1.0, 1.0, 0, 0)
        _WaveSpeed     ("Wave Speed",     Float) = 1.0
        _WaveAmplitude ("Wave Amplitude", Float) = 0.01
        _IsGrabbed ("Is Grabbed", Int) = 0
        _IsGazedAt ("Is Gazed At", Int) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
          Cull Off
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float2 _WaveFrequency;
            float _WaveSpeed;
            float _WaveAmplitude;
            half4 _BackColor;
            sampler2D _NoiseMap;
            int _IsGrabbed;
            int _IsGazedAt;

            struct Attributes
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

            v2f vert(Attributes IN)
            {
              v2f OUT;

              if(_IsGazedAt){
                IN.positionOS += normalize(IN.positionOS) * .2;
              }

              if(_IsGrabbed>0){
                float2 noiseVal = tex2Dlod(_NoiseMap, IN.uv.xyyy);

                float waveX = sin(noiseVal.x * _WaveFrequency.x);
                float waveZ = sin(noiseVal.y * _WaveFrequency.y);

                IN.positionOS.z += _WaveAmplitude * (waveX + waveZ);
              }

              float3 positionWS = TransformObjectToWorld(IN.positionOS);
              OUT.positionWS = positionWS;
              OUT.viewDir = normalize(_WorldSpaceCameraPos.xyz - positionWS.xyz);
              OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
              OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
              OUT.normalWS = TransformObjectToWorldNormal(IN.normal);

              return OUT;
            }

            half4 frag(v2f IN, half facing: VFACE) : SV_Target
            {
              IN.normalWS *= (facing > 0 ? 1 : -1);

              half3 totalLighting = SampleSH(IN.normalWS);

              Light light = GetAdditionalLight(0, IN.positionWS);
              half3 specular = LightingSpecular(
                light.color, light.direction, 
                IN.normalWS, IN.viewDir, 
                half4(.5, .5, .5, 1.0), .5);
              half3 diffuse = LightingLambert(light.color, light.direction, IN.normalWS);
              totalLighting += (.1*diffuse + .1*specular) * light.shadowAttenuation;

              half4 texColor;
              if(facing>0){
                texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
              }else{
                texColor = _BackColor;
              }

              return half4(totalLighting * texColor.rgb, texColor.a);
            }
            ENDHLSL
        }
    }
}
