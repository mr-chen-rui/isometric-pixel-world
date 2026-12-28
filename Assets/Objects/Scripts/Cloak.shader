Shader "Custom/Cloak"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _DeformMap("Deform Map", 2D) = "white" {}
        _WindDirection("Wind", Vector) = (0,0,0,0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_DeformMap);
            SAMPLER(sampler_DeformMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _WindDirection;
                float4 _DeformMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float2 uv = TRANSFORM_TEX(IN.uv, _DeformMap);
                float texColor = SAMPLE_TEXTURE2D_LOD(_DeformMap, sampler_DeformMap, uv,0).x; // It's greyscale anyways so might as well go with red
                texColor = texColor ? texColor > 0.1 : 0;
                float3 modifiedPosition = IN.positionOS.xyz;
                float3 windDirection = _WindDirection.xyz * abs(sin(IN.positionOS.x) * cos(IN.positionOS.z) * sin(_Time.y) * sin(_Time.y * PI/2)) * texColor; // _Time is actually a vector4 containing (time/20, time, time*2, time*3)
                OUT.positionHCS = TransformObjectToHClip(modifiedPosition + windDirection);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                return color;
            }
            ENDHLSL
        }
    }
}
