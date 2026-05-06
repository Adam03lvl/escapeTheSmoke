Shader "Custom/Liquid"
{
    Properties
    {
        _LiquidColor  ("Liquid Color",  Color)  = (0.1, 0.6, 0.4, 1)
        _GlassColor   ("Glass Color",   Color)  = (0.8, 0.9, 1.0, 0.15)
        _FillAmount   ("Fill Amount",   Range(0,1)) = 0.5
        _SurfaceFoam  ("Surface Foam Width", Float) = 0.005
    }

    SubShader
    {
        Tags
        {
            "RenderType"      = "Transparent"
            "RenderPipeline"  = "UniversalPipeline"
            "Queue"           = "Transparent"
        }

        Pass
        {
            Name "Liquid"
            Cull Off 
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _LiquidColor;
                float4 _GlassColor;
                float  _FillAmount;
                float  _SurfaceFoam;
                float4 _BoundsMin;   // set from C# — world-space bottom of container
                float4 _BoundsMax;   // set from C# — world-space top of container
            CBUFFER_END

            struct Attributes { float4 posOS : POSITION; };
            struct Varyings   { float4 posCS : SV_POSITION; float3 posWS : TEXCOORD0; };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posWS  = TransformObjectToWorld(IN.posOS.xyz);
                OUT.posCS     = TransformWorldToHClip(posWS);
                OUT.posWS     = posWS;
                return OUT;
            }

            float4 frag(Varyings IN, half facing : VFACE) : SV_Target
            {
                // Derive fill threshold in world space
                float height = _BoundsMax.y - _BoundsMin.y;
                float threshold = _BoundsMin.y + height * _FillAmount;

                float isLiquid = (IN.posWS.y < threshold)? 1.0 :0.0;

                float foam = smoothstep(_SurfaceFoam, 0.0, abs(IN.posWS.y - threshold));

                float4 col = lerp(_GlassColor, _LiquidColor, isLiquid);
                if (facing < 0) col.rgb *= 0.75;
                return col;
            }
            ENDHLSL
        }
    }
}