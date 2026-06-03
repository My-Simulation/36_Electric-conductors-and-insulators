Shader "Custom/HeatedShader"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.2, 0.2, 0.2, 1) // Dark gray for unheated wire
        _Metallic ("Metallic", Range(0, 1)) = 0.8
        _Smoothness ("Smoothness", Range(0, 1)) = 0.6
        _EmissionColor ("Emission Color", Color) = (1, 0.2, 0.2, 1) // Reddish glow
        _EmissionIntensity ("Emission Intensity", Float) = 2.0 // Glow strength
        _FlickerSpeed ("Flicker Speed", Float) = 5.0 // Speed of flickering effect
        _FlickerAmount ("Flicker Amount", Range(0, 1)) = 0.2 // Flicker intensity
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        LOD 100

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _ADDITIONAL_LIGHTS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float2 uv : TEXCOORD0;
            };

            // Properties
            float4 _BaseColor;
            float _Metallic;
            float _Smoothness;
            float4 _EmissionColor;
            float _EmissionIntensity;
            float _FlickerSpeed;
            float _FlickerAmount;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Lighting setup
                float3 normalWS = normalize(input.normalWS);
                float3 positionWS = input.positionWS;

                // Main light
                Light mainLight = GetMainLight();
                float3 lightDir = mainLight.direction;
                float3 lightColor = mainLight.color;
                float shadow = mainLight.distanceAttenuation * mainLight.shadowAttenuation;

                // Diffuse lighting
                float NdotL = max(0, dot(normalWS, lightDir));
                float3 diffuse = NdotL * lightColor * shadow;

                // Specular lighting (Blinn-Phong)
                float3 viewDir = normalize(GetWorldSpaceViewDir(positionWS));
                float3 halfwayDir = normalize(lightDir + viewDir);
                float NdotH = max(0, dot(normalWS, halfwayDir));
                float specular = pow(NdotH, _Smoothness * 128.0) * _Metallic;
                float3 specularColor = specular * lightColor * shadow;

                // Base color
                float3 baseColor = _BaseColor.rgb;

                // Emission with flicker
                float flicker = sin(_Time.y * _FlickerSpeed) * _FlickerAmount + 1.0;
                float3 emission = _EmissionColor.rgb * _EmissionIntensity * flicker;

                // Final color
                float3 finalColor = (baseColor * (diffuse + specularColor)) + emission;
                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback "Universal Render Pipeline/Lit"
}