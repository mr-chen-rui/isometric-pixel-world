Shader "Custom/IndirectBillboardGrass"
{
    Properties
    {
        _MainTex ("Grass Albedo (RGBA)", 2D) = "white" {}
        _Cutoff ("Alpha Cutoff", Range(0.0, 1.0)) = 0.5
        _WindSpeed ("Wind Speed", Float) = 1.5
        _WindStrength ("Wind Strength", Float) = 0.25
        _WindFrequency ("Wind Frequency", Float) = 0.4
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "TransparentCutout" 
            "Queue" = "AlphaTest" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        Cull Off

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RealtimeLights.hlsl"

            struct GrassInstance
            {
                float3 position;
                float rotationY;
                float3 normal;
                float2 scale;
                float modulate;
            };

            StructuredBuffer<GrassInstance> _GrassInstances;

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float _Cutoff;
                float4 _BaseColor;
                float4 _TipColor;
                float _WindSpeed;
                float _WindStrength;
                float _WindFrequency;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                uint instanceID : SV_InstanceID;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                uint instanceID : SV_InstanceID;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                GrassInstance inst = _GrassInstances[input.instanceID];

                // Scale quad locally
                float3 pos = input.positionOS.xyz;
                pos.x *= inst.scale.x;
                pos.y *= inst.scale.y;
                
                // Billboard the quad
                float3 forward = normalize(_WorldSpaceCameraPos - inst.position);

                float3 camera_up = UNITY_MATRIX_V[1].xyz;

                float3 right = normalize(cross(camera_up, forward));

                // Transform local quad vertex into camera-facing world space
                float3 worldPos = inst.position + (right * pos.x) + (camera_up * pos.y) + (forward * pos.z);

                // 3. Apply world-space wind AFTER billboarding (weighted by uv.y^2 so roots stay planted)
                float windPhase = _Time.y * _WindSpeed + (inst.position.x + inst.position.z) * _WindFrequency;
                float windWave = sin(windPhase) * cos(windPhase * 0.7);
                float bendFactor = input.uv.y * input.uv.y * _WindStrength;
                worldPos.xz += float2(windWave, windWave * 0.5) * bendFactor;

                output.positionWS = worldPos;
                output.positionCS = TransformWorldToHClip(worldPos);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.normalWS = normalize(inst.normal);
                output.instanceID = input.instanceID;

                return output;
            }

            float3 LightingFunction(float3 normalWS, Light light)
            {
                float NdotL = dot(normalWS, normalize(light.direction));
                NdotL = (NdotL + 1) * 0.5;
                return saturate(NdotL) * light.color * light.distanceAttenuation * light.shadowAttenuation;
            }

            // Additional light shader from Unity's documentation
            float3 LightLoop(float3 color, InputData inputData)
            {
                float3 lighting = 0;
                half4 shadowMask = CalculateShadowMask(inputData);
                
                // Get the main light
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(inputData.positionWS));
                lighting += LightingFunction(inputData.normalWS, mainLight);
                
                // Get additional lights
                #if defined(_ADDITIONAL_LIGHTS)

                // Additional light loop for non-main directional lights. This block is specific to Forward+.
                #if USE_CLUSTER_LIGHT_LOOP
                UNITY_LOOP for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
                {
                    Light additionalLight = GetAdditionalLight(lightIndex, inputData.positionWS, shadowMask);
                    lighting += LightingFunction(inputData.normalWS, additionalLight);
                }
                #endif

                // Additional light loop.
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light additionalLight = GetAdditionalLight(lightIndex, inputData.positionWS, shadowMask);
                    lighting += LightingFunction(inputData.normalWS, additionalLight);
                LIGHT_LOOP_END
                
                #endif
                
                return color * clamp(lighting, 0.2, 1);
            }

            half4 frag(Varyings input) : SV_Target
            {
                

                GrassInstance inst = _GrassInstances[input.instanceID];
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                clip(texColor.a - _Cutoff);

                half c = 0.5;
                half d = 1; // Lower and upper bounds to map modulate to

                half3 albedo = texColor.rgb * (c + (inst.modulate)*(d-c)); // Map from 0-1 to 0.6-1

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalWS = input.normalWS;
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

                half3 total_color = LightLoop(albedo, inputData);
                half3 snapped_color = half3(total_color);
                return half4(snapped_color, 1.0);
            }
            ENDHLSL
        }
    }
}
